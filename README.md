# JOWM
Java on Windows Mobile. This is an early UWP wrapper project for the open-source J2meJS Java ME emulator.

## Build
Upload the contents of this folder to the root of a GitHub repository. Open Actions and run **Build JOWM**. The workflow downloads `Rosabis/J2meJS` automatically and attempts an ARM package build.

## Important limitations
- Intended for Java ME MIDlets (`.jar` / `.jad`), not desktop Java SE applications.
- Compatibility depends on the Java ME APIs used by each app.
- The J2meJS integration and Windows Mobile device behavior have not yet been tested end-to-end. Treat the build as experimental.
- The project targets UWP SDK 10.0.19041 and minimum 10.0.14393. Older Windows Mobile devices may require SDK adjustments.
