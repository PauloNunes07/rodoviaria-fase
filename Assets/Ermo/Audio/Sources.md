# Audio sources

- `door_open.wav` and `door_close.wav`: Rudmer_Rotteveel, “Creaky Door Slow 01” and “Creaky Door Closing Slowly”, Freesound IDs 590947 and 590950. CC0.
- `window_open.wav` and `window_close.wav`: soundofsong, “door creak 1”, Freesound ID 647646. CC0. The close cue is the recorded creak reversed and shortened for a window.
- `Resources/Ermo/Audio/rodoviaria_pa_*.wav`: arrival, final-call and departure announcements in Brazilian Portuguese, voiced locally with the `pt-BR-FranciscaNeural` neural voice through edge-tts. They are gently compressed, limited and normalized for the terminal PA; the hall echo and low-pass are applied at runtime. No external recording.
- The bus engine, pneumatic door, air release, boarding beep, distant horn and PA chime are synthesized in `RodoviariaAudio` at runtime; no sample files are used for them.

The game clips are trimmed, leveled, and converted from the Freesound preview audio to mono PCM WAV.
