namespace UnityEngine
{
	[Serializable]
	[NativeHeader("Modules/IMGUI/GUISkin.bindings.h")]
	public sealed class GUISettings
	{
		[SerializeField]
		private bool m_DoubleClickSelectsWord = true;

		[SerializeField]
		private bool m_TripleClickSelectsLine = true;

		[SerializeField]
		private Color m_CursorColor = Color.white;

		[SerializeField]
		private float m_CursorFlashSpeed = -1f;

		[SerializeField]
		private Color m_SelectionColor = new Color(0.5f, 0.5f, 1f);

		public bool doubleClickSelectsWord => m_DoubleClickSelectsWord;

		public bool tripleClickSelectsLine => m_TripleClickSelectsLine;

		public Color cursorColor => m_CursorColor;

		public float cursorFlashSpeed
		{
			get
			{
				if (m_CursorFlashSpeed >= 0f)
				{
					return m_CursorFlashSpeed;
				}
				return Internal_GetCursorFlashSpeed();
			}
		}

		public Color selectionColor => m_SelectionColor;

		[MethodImpl((MethodImplOptions)4096)]
		private static extern float Internal_GetCursorFlashSpeed();
	}
}
