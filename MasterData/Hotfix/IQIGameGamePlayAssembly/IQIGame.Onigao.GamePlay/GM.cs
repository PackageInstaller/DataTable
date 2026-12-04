using System;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class GM : MonoBehaviour
{
	[SerializeField]
	private bool m_ActiveGM = true;

	private Rect m_Rect;

	private int m_WindowId;

	private GUISkin m_Skin;

	private float m_WindowScale = 1f;

	private Rect m_DragRect;

	private Action m_DrawingWindowAction;

	private GUI.WindowFunction m_DrawGMWindowFunc;

	private static readonly GUIContent s_WindowTitle = new GUIContent("<b>Window</b>");

	private static readonly GUIContent s_GMButtonContent = new GUIContent("GM");

	private static readonly GUILayoutOption[] s_GMButtonOptions = new GUILayoutOption[2]
	{
		GUILayout.Width(55f),
		GUILayout.Height(30f)
	};

	private static GM Instance { get; set; }

	private void Awake()
	{
		m_WindowId = gameObject.GetInstanceID();
		int num = 60;
		int num2 = 40;
		int num3 = 10;
		int num4 = Screen.height - num2 - 25;
		m_Rect = new Rect(num3, num4, num, num2);
		m_DragRect = new Rect(0f, 0f, float.MaxValue, 25f);
		m_DrawingWindowAction = DrawingWindow;
		m_DrawGMWindowFunc = DrawGMWindow;
		Instance = this;
	}

	private void OnGUI()
	{
		if (m_ActiveGM && !(Instance == null))
		{
			DrawWindow(m_DrawingWindowAction);
		}
	}

	private void DrawWindow(Action onDraw)
	{
		GUISkin skin = GUI.skin;
		Matrix4x4 matrix = GUI.matrix;
		GUI.skin = m_Skin;
		GUI.matrix = Matrix4x4.Scale(new Vector3(m_WindowScale, m_WindowScale, 1f));
		onDraw?.Invoke();
		GUI.matrix = matrix;
		GUI.skin = skin;
	}

	private void DrawingWindow()
	{
		m_Rect = GUILayout.Window(m_WindowId, m_Rect, m_DrawGMWindowFunc, s_WindowTitle);
	}

	private void DrawGMWindow(int windowId)
	{
		if (m_WindowId == windowId)
		{
			GUI.DragWindow(m_DragRect);
			GUILayout.Space(2f);
			if (GUILayout.Button(s_GMButtonContent, s_GMButtonOptions))
			{
				ManagerCenter.UI.ShowWindow<UIGMList>();
			}
		}
	}

	public static void CloseGM()
	{
		if (Instance != null)
		{
			Instance.m_ActiveGM = false;
		}
	}

	public static void ShowGm()
	{
		if (Instance != null)
		{
			Instance.m_ActiveGM = true;
		}
	}
}
