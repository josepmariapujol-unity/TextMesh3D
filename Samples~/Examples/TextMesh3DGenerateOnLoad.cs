using Softgraph.TextMesh3D.Runtime;
using UnityEngine;

namespace Softgraph.TextMesh3D.Samples
{
    /// <summary>
    /// Generates the TextMesh3D text on this object when it has no output yet, so a scene shows its text
    /// as soon as it is opened (in the editor) or played, before anyone selects or edits it.
    /// Once generated and saved with the scene, the text is kept and this does nothing.
    /// </summary>
    [ExecuteAlways]
    [RequireComponent(typeof(TextMesh3DContainer))]
    public class TextMesh3DGenerateOnLoad : MonoBehaviour
    {
        void OnEnable()
        {
#if UNITY_EDITOR
            if (!Application.isPlaying)
            {
                // Not during scene loading: generating creates objects and undo records.
                UnityEditor.EditorApplication.delayCall += GenerateIfEmpty;
                return;
            }
#endif
            GenerateIfEmpty();
        }

        void GenerateIfEmpty()
        {
            if (this == null) return; // destroyed before the delayed call ran

            var container = GetComponent<TextMesh3DContainer>();
            bool hasOutput = container.GeneratedRoot != null
                || (TryGetComponent<MeshFilter>(out var filter) && filter.sharedMesh != null);
            if (!hasOutput) container.Generate();
        }
    }
}
