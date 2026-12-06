using Softgraph.TextMesh3D.Runtime;
using UnityEngine;

namespace Softgraph.TextMesh3D.Samples
{
    /// <summary>
    /// Updates a TextMesh3D object from code at runtime, e.g. for a score, timer or counter.
    ///
    /// Setup:
    ///  1. GameObject > 3D Object > Text - TextMesh3D (pick font, material and output in the inspector).
    ///  2. Add this component to any object and assign the TextMesh3D object to "Target".
    ///  3. Enter Play mode. Works in player builds too: the font is stored with the object in the editor.
    /// </summary>
    public class TextMesh3DCounter : MonoBehaviour
    {
        [SerializeField, Tooltip("The TextMesh3D object to update.")]
        TextMesh3DContainer m_Target;

        [SerializeField, Tooltip("Text before the number.")]
        string m_Prefix = "Score ";

        [SerializeField, Min(0.05f), Tooltip("Seconds between updates. Regenerating rebuilds the meshes, so avoid doing it every frame.")]
        float m_Interval = 1f;

        int m_Count;
        float m_NextUpdate;

        void Start()
        {
            if (m_Target == null)
            {
                Debug.LogWarning("TextMesh3DCounter: assign a TextMesh3D object to Target.", this);
                enabled = false;
                return;
            }
            UpdateText();
        }

        void Update()
        {
            if (Time.time < m_NextUpdate) return;
            m_Count++;
            UpdateText();
        }

        void UpdateText()
        {
            m_Target.Text = m_Prefix + m_Count;
            m_Target.Generate();
            m_NextUpdate = Time.time + m_Interval;
        }
    }
}
