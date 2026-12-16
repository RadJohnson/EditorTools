using System.Diagnostics;
using UnityEditor;
using UnityEngine;
using Debug = UnityEngine.Debug;

namespace RADJ_Tools
{
    public class GitWindow : EditorWindow
    {
        private static GitWindow window;
        private Vector2 scrollPos;
        private string gitText = "";
        private readonly int MaxChars = 1000;//not really necessary
        
        
        Process process;

        public static void InitialiseWindow()
        {
            window = GetWindow<GitWindow>("Git Window");
            window.Show();
        }

        void OnGUI()
        {
            GUIStyle textAreaStyle = new GUIStyle(EditorStyles.textArea) { wordWrap = true, fixedWidth = 300 };
            
            GUIStyle labelStyle = new GUIStyle(EditorStyles.label) { fontSize = 20, fontStyle = FontStyle.Bold};
            
            const float width = 300f;
            float height = Mathf.Max(100f, textAreaStyle.CalcHeight(new GUIContent(gitText), width));

            //EditorGUILayout.LabelField("Git Window", EditorStyles.boldLabel);


            scrollPos = GUILayout.BeginScrollView(scrollPos, false, true);


            //EditorGUILayout.BeginVertical();


            EditorGUILayout.BeginHorizontal(); //may not need this
            //EditorGUI.TextArea(new Rect(0, 0, 300, 100), "w", textAreaStyle);

            EditorGUILayout.BeginVertical();
            EditorGUILayout.LabelField("Commit Message:",  labelStyle);
            
            gitText = EditorGUILayout.TextArea(gitText, textAreaStyle, GUILayout.MinHeight(200), GUILayout.Height(height));
            EditorGUILayout.EndVertical();


            EditorGUILayout.LabelField($"Commit Message Limit {gitText.Length} / {MaxChars}", EditorStyles.miniLabel);

            //if (GitInfo)
            //{
            if (GUILayout.Button("Commit", GUILayout.Height(30), GUILayout.ExpandWidth(true)))
            {
                Debug.Log("commit");
            }

            if (GUILayout.Button("Push", GUILayout.Height(30), GUILayout.ExpandWidth(true)))
            {
                Debug.Log("push");
            }

            if (GUILayout.Button("Pull", GUILayout.Height(30), GUILayout.ExpandWidth(true)))
            {
                Debug.Log("pull");
            }
            //}

            EditorGUILayout.EndHorizontal(); //may not need this


            string newText = gitText;

            //Debug.Log(newText);

            if (newText.Length > MaxChars)
            {
                newText = newText.Substring(0, MaxChars);
                GUIUtility.keyboardControl = 0; // forces the control to take gitText next repaint
            }

            gitText = newText;

            //Debug.Log(gitText);

            if (window)
            {
                window.Repaint();
            }

            GUILayout.EndScrollView();
        }
    }
}