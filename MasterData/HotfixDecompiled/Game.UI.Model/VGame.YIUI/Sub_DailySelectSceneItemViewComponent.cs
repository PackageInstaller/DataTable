namespace VGame.YIUI
{
	[EnableMethod]
	public class Sub_DailySelectSceneItemViewComponent : Entity, IAwake
	{
		private Image m_W_SelectTeamTglImage;

		private TextMeshProUGUI m_W_SelectSceneNameTextMeshProUGUI;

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
					case 2:
						m_W_SelectTeamTglImage = TransformFindHelper.FindDeepChild<Image>((GameObject)(((UnityEngine.Component)(uiTransform)).gameObject), (string)("W_SelectTeamTgl"));
						goto IL_008a;
					default:
						num = ((UnityEngine.Object)(uiTransform) == (UnityEngine.Object)(null) ? 4 : 0);
						break;
					case 4:
						Log.Error((string)("uiTransform is null."));
						return null;
					case 0:
						if ((UnityEngine.Object)(m_W_SelectTeamTglImage) == (UnityEngine.Object)(null))
						{
							num = 2;
							break;
						}
						goto IL_008a;
					case 3:
						{
							return m_W_SelectTeamTglImage;
						}
						IL_008a:
						num = 3;
						break;
					}
				}
			}
		}

		public TextMeshProUGUI W_SelectSceneNameTextMeshProUGUI
		{
			get
			{
				int num = 2;
				while (true)
				{
					switch (num)
					{
					case 0:
						m_W_SelectSceneNameTextMeshProUGUI = TransformFindHelper.FindDeepChild<TextMeshProUGUI>((GameObject)(((UnityEngine.Component)(uiTransform)).gameObject), (string)("W_SelectTeamTgl/W_SelectSceneName"));
						goto IL_002a;
					case 4:
						Log.Error((string)("uiTransform is null."));
						return null;
					case 1:
						if ((UnityEngine.Object)(m_W_SelectSceneNameTextMeshProUGUI) == (UnityEngine.Object)(null))
						{
							num = 0;
							break;
						}
						goto IL_002a;
					default:
						num = ((!(UnityEngine.Object)(uiTransform) == (UnityEngine.Object)(null)) ? 1 : 4);
						break;
					case 3:
						{
							return m_W_SelectSceneNameTextMeshProUGUI;
						}
						IL_002a:
						num = 3;
						break;
					}
				}
			}
		}

		public void DestroyWidget()
		{
			m_W_SelectTeamTglImage = null;
			m_W_SelectSceneNameTextMeshProUGUI = null;
			uiTransform = null;
		}
	}
}
