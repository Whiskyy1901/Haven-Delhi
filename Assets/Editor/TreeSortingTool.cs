using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;

public class TreeSortingTool : EditorWindow
{
    string nameFilter = "tree";
    int multiplier = 100;
    bool useBoundsBottom = true;
    bool selectionOnly = false;
    string sortingLayerName = "";

    [MenuItem("Tools/Tree Y-Sorting")]
    static void Open() => GetWindow<TreeSortingTool>("Tree Y-Sorting");

    void OnGUI()
    {
        nameFilter = EditorGUILayout.TextField("Name contains", nameFilter);
        multiplier = EditorGUILayout.IntField("Multiplier", multiplier);
        useBoundsBottom = EditorGUILayout.Toggle("Use sprite bottom", useBoundsBottom);
        selectionOnly = EditorGUILayout.Toggle("Selection only", selectionOnly);
        sortingLayerName = EditorGUILayout.TextField("Sorting Layer (optional)", sortingLayerName);

        if (GUILayout.Button("Apply Sorting Orders"))
            Apply();
    }

    void Apply()
    {
        SpriteRenderer[] renderers;

        if (selectionOnly)
        {
            var list = new System.Collections.Generic.List<SpriteRenderer>();
            foreach (var go in Selection.gameObjects)
                list.AddRange(go.GetComponentsInChildren<SpriteRenderer>());
            renderers = list.ToArray();
        }
        else
        {
            renderers = FindObjectsByType<SpriteRenderer>(FindObjectsSortMode.None);
        }

        int count = 0;
        foreach (var sr in renderers)
        {
            bool match = string.IsNullOrEmpty(nameFilter)
                || sr.name.ToLower().Contains(nameFilter.ToLower())
                || (sr.sprite != null && sr.sprite.name.ToLower().Contains(nameFilter.ToLower()));
            if (!match) continue;

            float y = useBoundsBottom ? sr.bounds.min.y : sr.transform.position.y;

            Undo.RecordObject(sr, "Tree Y-Sorting");
            sr.sortingOrder = -Mathf.RoundToInt(y * multiplier);
            if (!string.IsNullOrEmpty(sortingLayerName))
                sr.sortingLayerName = sortingLayerName;

            EditorUtility.SetDirty(sr);
            count++;
        }

        EditorSceneManager.MarkAllScenesDirty();
        Debug.Log($"Tree Y-Sorting: updated {count} sprites.");
    }
}