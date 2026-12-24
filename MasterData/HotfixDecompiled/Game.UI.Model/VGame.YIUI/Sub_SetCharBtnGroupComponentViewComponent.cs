namespace VGame.YIUI
{
	[EnableMethod]
	public class Sub_SetCharBtnGroupComponentViewComponent : Entity, IAwake
	{
		private Button m_W_SelectTeamBtnButton;

		private Image m_W_SelectTeamBtnImage;

		public Transform uiTransform;

		public Button W_SelectTeamBtnButton
		{
			get
			{
				int num = 4;
				while (true)
				{
					switch (num)
					{
					case 2:
						Log.Error((string)("uiTransform is null."));
						return null;
					case 1:
						if ((UnityEngine.Object)(m_W_SelectTeamBtnButton) == (UnityEngine.Object)(null))
						{
							num = 0;
							break;
						}
						goto IL_004b;
					case 0:
						m_W_SelectTeamBtnButton = TransformFindHelper.FindDeepChild<Button>((GameObject)(((UnityEngine.Component)(uiTransform)).gameObject), (string)("W_SelectTeamBtn"));
						goto IL_004b;
					default:
						num = ((UnityEngine.Object)(uiTransform) == (UnityEngine.Object)(null) ? 2 : 1);
						break;
					case 3:
						{
							return m_W_SelectTeamBtnButton;
						}
						IL_004b:
						num = 3;
						break;
					}
				}
			}
		}

		public Image W_SelectTeamBtnImage
		{
			get
			{
				int num = 4;
				while (true)
				{
					switch (num)
					{
					case 2:
						m_W_SelectTeamBtnImage = TransformFindHelper.FindDeepChild<Image>((GameObject)(((UnityEngine.Component)(uiTransform)).gameObject), (string)("W_SelectTeamBtn"));
						goto IL_0096;
					default:
						num = ((!(UnityEngine.Object)(uiTransform) == (UnityEngine.Object)(null)) ? 0 : 1);
						break;
					case 0:
						if ((UnityEngine.Object)(m_W_SelectTeamBtnImage) == (UnityEngine.Object)(null))
						{
							num = 2;
							break;
						}
						goto IL_0096;
					case 1:
						Log.Error((string)("uiTransform is null."));
						return null;
					case 3:
						{
							return m_W_SelectTeamBtnImage;
						}
						IL_0096:
						num = 3;
						break;
					}
				}
			}
		}

		public void DestroyWidget()
		{
			m_W_SelectTeamBtnButton = null;
			m_W_SelectTeamBtnImage = null;
			uiTransform = null;
		}
	}
}
