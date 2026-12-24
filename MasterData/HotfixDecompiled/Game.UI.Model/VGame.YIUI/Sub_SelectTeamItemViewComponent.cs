namespace VGame.YIUI
{
	[EnableMethod]
	public class Sub_SelectTeamItemViewComponent : Entity, IAwake
	{
		private Image m_W_SelectTeamTglImage;

		private Image m_W_SelectImage;

		private TextMeshProUGUI m_W_SelectSceneNameTextMeshProUGUI;

		private Image m_W_IconImage;

		public Transform uiTransform;

		public Image W_SelectTeamTglImage
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 3:
						m_W_SelectTeamTglImage = TransformFindHelper.FindDeepChild<Image>((GameObject)(((UnityEngine.Component)(uiTransform)).gameObject), (string)("W_SelectTeamTgl"));
						goto IL_0049;
					case 0:
						Log.Error((string)("uiTransform is null."));
						return null;
					case 2:
						if ((UnityEngine.Object)(m_W_SelectTeamTglImage) == (UnityEngine.Object)(null))
						{
							num = 3;
							break;
						}
						goto IL_0049;
					default:
						num = ((UnityEngine.Object)(uiTransform) == (UnityEngine.Object)(null) ? 0 : 2);
						break;
					case 4:
						{
							return m_W_SelectTeamTglImage;
						}
						IL_0049:
						num = 4;
						break;
					}
				}
			}
		}

		public Image W_SelectImage
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 4:
						if ((UnityEngine.Object)(m_W_SelectImage) == (UnityEngine.Object)(null))
						{
							num = 2;
							break;
						}
						goto IL_00aa;
					case 2:
						m_W_SelectImage = TransformFindHelper.FindDeepChild<Image>((GameObject)(((UnityEngine.Component)(uiTransform)).gameObject), (string)("W_SelectTeamTgl/W_Select"));
						goto IL_00aa;
					case 3:
						Log.Error((string)("uiTransform is null."));
						return null;
					default:
						num = ((!(UnityEngine.Object)(uiTransform) == (UnityEngine.Object)(null)) ? 4 : 3);
						break;
					case 0:
						{
							return m_W_SelectImage;
						}
						IL_00aa:
						num = 0;
						break;
					}
				}
			}
		}

		public TextMeshProUGUI W_SelectSceneNameTextMeshProUGUI
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 0:
						if ((UnityEngine.Object)(m_W_SelectSceneNameTextMeshProUGUI) == (UnityEngine.Object)(null))
						{
							num = 3;
							break;
						}
						goto IL_00aa;
					case 4:
						Log.Error((string)("uiTransform is null."));
						return null;
					default:
						num = ((UnityEngine.Object)(uiTransform) == (UnityEngine.Object)(null) ? 4 : 0);
						break;
					case 3:
						m_W_SelectSceneNameTextMeshProUGUI = TransformFindHelper.FindDeepChild<TextMeshProUGUI>((GameObject)(((UnityEngine.Component)(uiTransform)).gameObject), (string)("W_SelectTeamTgl/W_SelectSceneName"));
						goto IL_00aa;
					case 2:
						{
							return m_W_SelectSceneNameTextMeshProUGUI;
						}
						IL_00aa:
						num = 2;
						break;
					}
				}
			}
		}

		public Image W_IconImage
		{
			get
			{
				int num = 3;
				while (true)
				{
					switch (num)
					{
					default:
						num = ((UnityEngine.Object)(uiTransform) == (UnityEngine.Object)(null) ? 1 : 0);
						break;
					case 0:
						if ((UnityEngine.Object)(m_W_IconImage) == (UnityEngine.Object)(null))
						{
							num = 2;
							break;
						}
						goto IL_0075;
					case 1:
						Log.Error((string)("uiTransform is null."));
						return null;
					case 2:
						m_W_IconImage = TransformFindHelper.FindDeepChild<Image>((GameObject)(((UnityEngine.Component)(uiTransform)).gameObject), (string)("W_SelectTeamTgl/W_Icon"));
						goto IL_0075;
					case 4:
						{
							return m_W_IconImage;
						}
						IL_0075:
						num = 4;
						break;
					}
				}
			}
		}

		public void DestroyWidget()
		{
			m_W_SelectTeamTglImage = null;
			m_W_SelectImage = null;
			m_W_SelectSceneNameTextMeshProUGUI = null;
			m_W_IconImage = null;
			uiTransform = null;
		}
	}
}
