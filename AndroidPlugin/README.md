# BZZT Android Volume Plugin — Build Steps

1. Copy `classes.jar` from your Unity Editor install into `AndroidPlugin/libs/classes.jar`:
   `<UnityEditorInstall>/Editor/Data/PlaybackEngines/AndroidPlayer/Variations/il2cpp/Release/Classes/classes.jar`
2. Open `AndroidPlugin/` directly as a project in Android Studio and let it sync — `gradle-wrapper.properties` pins Gradle 8.2 (matching AGP 8.2.2), which Android Studio downloads on its own; no local Gradle/CLI install or wrapper jar is required for an IDE sync.
3. Build via **Build > Make Module 'AndroidPlugin'**, or from the terminal with a system Gradle install (`gradle assembleRelease`, or generate a real wrapper first with `gradle wrapper --gradle-version 8.2` if you want `./gradlew`).
4. Grab the output at `AndroidPlugin/build/outputs/aar/AndroidPlugin-release.aar`, rename it to `bzzt-volumeplugin.aar`, and copy it into `Assets/Plugins/Android/`.
5. In Unity, confirm `Assets/Plugins/Android/AndroidManifest.xml` is present so `BzztPlayerActivity` becomes the launcher activity.
