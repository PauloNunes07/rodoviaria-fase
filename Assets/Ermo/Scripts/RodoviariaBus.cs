using UnityEngine;

namespace Ermo
{
    // One of the five buses that actually run the night schedule. The model is
    // placed by the world builder and this component owns only the bay
    // behaviour: slide in when the departure is announced, wait with the doors
    // open, then either leave with the player or leave empty and come back on
    // the next cycle. The abandoned buses never receive this component.
    public sealed class RodoviariaBus : MonoBehaviour
    {
        public int Index { get; private set; }
        public int Gate { get; private set; }
        public string Destination { get; private set; }
        public bool Present { get; private set; }
        public bool Leaving { get; private set; }
        public bool Departed { get; private set; }

        private Vector3 home;
        private float arrivalStarted = -100f;
        private float departureStarted = -100f;
        private const float ArrivalSeconds = 3.2f;

        // Door-side point, local to the bus. The models face the hall, so this
        // sits on the passenger side of the front door.
        private static readonly Vector3 LocalDoor = new Vector3(2.7f, .9f, 1.4f);

        public Vector3 Door => transform.TransformPoint(LocalDoor);

        public void Setup(int index, int gate, string destination)
        {
            Index = index;
            Gate = gate;
            Destination = destination;
            home = transform.position;
            Present = false;
            Leaving = false;
            Departed = false;
            gameObject.SetActive(false);
        }

        // The bus rolls in from the lane instead of popping into the bay.
        public void Show()
        {
            gameObject.SetActive(true);
            transform.position = home + Vector3.back * 26f;
            Present = true;
            Leaving = false;
            Departed = false;
            arrivalStarted = Time.time;
            departureStarted = -100f;
        }

        public void Depart()
        {
            if (!Present) return;
            Present = false;
            Leaving = true;
            Departed = true;
            departureStarted = Time.time;
        }

        public void Hide()
        {
            Present = false;
            Leaving = false;
            transform.position = home;
            gameObject.SetActive(false);
        }

        private void Update()
        {
            if (Present && arrivalStarted > 0f)
            {
                float t = Mathf.Clamp01((Time.time - arrivalStarted) / ArrivalSeconds);
                float eased = 1f - (1f - t) * (1f - t);
                transform.position = Vector3.Lerp(home + Vector3.back * 26f, home, eased);
                if (t >= 1f) arrivalStarted = -100f;
            }
            else if (Leaving)
            {
                float age = Time.time - departureStarted;
                // Ease out of the bay, then pull away steadily into the fog.
                float distance = age < 2f
                    ? 7f * age * age * .5f
                    : 14f + 16f * (age - 2f);
                transform.position = home + Vector3.forward * distance;
                if (distance > 175f) Hide();
            }
        }
    }
}
