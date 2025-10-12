#if UNITY_EDITOR
using UnityEditor;

[InitializeOnLoad]
public static class EditorConfigSourceRegistration
{
    static EditorConfigSourceRegistration()
    {
        string editorJson = "{ \"Editor:Mode\": \"DevTools\" }";

        ConfigSourceRegistry.RegisterSource(
            builder => builder.AddJson(editorJson),
            "Editor JSON (from EditorConfigSourceRegistration)"
        );
    }
}
#endif
