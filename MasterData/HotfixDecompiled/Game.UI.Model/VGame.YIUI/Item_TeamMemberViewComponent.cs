namespace VGame.YIUI
{
	[EnableMethod]
	public class Item_TeamMemberViewComponent : Entity, IAwake
	{
		private RectTransform m_RT_RootRectTransform;

		private Image m_W_OnStageBGImage;

		private Image m_W_BGImage;

		private Image m_W_ItemPanelImage;

		private CanvasGroup m_W_GraudCanvasGroup;

		private Slider m_W_GraudSlider;

		private Image m_W_GraudImage;

		private Image m_W_InactiveCoverImage;

		public Transform uiTransform;

		public int dataIndex;

		public RectTransform RT_RootRectTransform
		{
			get
			{
				int num = 2;
				while (true)
				{
					switch (num)
					{
					case 4:
						m_RT_RootRectTransform = TransformFindHelper.FindDeepChild<RectTransform>((GameObject)(((UnityEngine.Component)(uiTransform)).gameObject), (string)("RT_Root"));
						goto IL_0051;
					case 1:
						Log.Error((string)("uiTransform is null."));
						return null;
					case 3:
						if ((UnityEngine.Object)(m_RT_RootRectTransform) == (UnityEngine.Object)(null))
						{
							num = 4;
							break;
						}
						goto IL_0051;
					default:
						num = ((UnityEngine.Object)(uiTransform) == (UnityEngine.Object)(null) ? 1 : 3);
						break;
					case 0:
						{
							return m_RT_RootRectTransform;
						}
						IL_0051:
						num = 0;
						break;
					}
				}
			}
		}

		public Image W_OnStageBGImage
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 0:
						m_W_OnStageBGImage = TransformFindHelper.FindDeepChild<Image>((GameObject)(((UnityEngine.Component)(uiTransform)).gameObject), (string)("RT_Root/W_OnStageBG"));
						goto IL_0022;
					default:
						num = ((UnityEngine.Object)(uiTransform) == (UnityEngine.Object)(null) ? 3 : 2);
						break;
					case 3:
						Log.Error((string)("uiTransform is null."));
						return null;
					case 2:
						if ((UnityEngine.Object)(m_W_OnStageBGImage) == (UnityEngine.Object)(null))
						{
							num = 0;
							break;
						}
						goto IL_0022;
					case 4:
						{
							return m_W_OnStageBGImage;
						}
						IL_0022:
						num = 4;
						break;
					}
				}
			}
		}

		public Image W_BGImage
		{
			get
			{
				int num = 4;
				while (true)
				{
					switch (num)
					{
					default:
						num = ((UnityEngine.Object)(uiTransform) == (UnityEngine.Object)(null) ? 2 : 3);
						break;
					case 2:
						Log.Error((string)("uiTransform is null."));
						return null;
					case 1:
						m_W_BGImage = TransformFindHelper.FindDeepChild<Image>((GameObject)(((UnityEngine.Component)(uiTransform)).gameObject), (string)("RT_Root/W_BG"));
						goto IL_0060;
					case 3:
						if ((UnityEngine.Object)(m_W_BGImage) == (UnityEngine.Object)(null))
						{
							num = 1;
							break;
						}
						goto IL_0060;
					case 0:
						{
							return m_W_BGImage;
						}
						IL_0060:
						num = 0;
						break;
					}
				}
			}
		}

		public Image W_ItemPanelImage
		{
			get
			{
				int num = 4;
				while (true)
				{
					switch (num)
					{
					case 0:
						m_W_ItemPanelImage = TransformFindHelper.FindDeepChild<Image>((GameObject)(((UnityEngine.Component)(uiTransform)).gameObject), (string)("RT_Root/W_ItemPanel"));
						goto IL_00a4;
					default:
						num = ((UnityEngine.Object)(uiTransform) == (UnityEngine.Object)(null) ? 1 : 2);
						break;
					case 2:
						if ((UnityEngine.Object)(m_W_ItemPanelImage) == (UnityEngine.Object)(null))
						{
							num = 0;
							break;
						}
						goto IL_00a4;
					case 1:
						Log.Error((string)("uiTransform is null."));
						return null;
					case 3:
						{
							return m_W_ItemPanelImage;
						}
						IL_00a4:
						num = 3;
						break;
					}
				}
			}
		}

		public CanvasGroup W_GraudCanvasGroup
		{
			get
			{
				int num = 3;
				while (true)
				{
					switch (num)
					{
					case 4:
						Log.Error((string)("uiTransform is null."));
						return null;
					case 1:
						if ((UnityEngine.Object)(m_W_GraudCanvasGroup) == (UnityEngine.Object)(null))
						{
							num = 0;
							break;
						}
						goto IL_007d;
					default:
						num = ((UnityEngine.Object)(uiTransform) == (UnityEngine.Object)(null) ? 4 : 1);
						break;
					case 0:
						m_W_GraudCanvasGroup = TransformFindHelper.FindDeepChild<CanvasGroup>((GameObject)(((UnityEngine.Component)(uiTransform)).gameObject), (string)("RT_Root/W_ItemPanel/W_Graud"));
						goto IL_007d;
					case 2:
						{
							return m_W_GraudCanvasGroup;
						}
						IL_007d:
						num = 2;
						break;
					}
				}
			}
		}

		public Slider W_GraudSlider
		{
			get
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 2:
						m_W_GraudSlider = TransformFindHelper.FindDeepChild<Slider>((GameObject)(((UnityEngine.Component)(uiTransform)).gameObject), (string)("RT_Root/W_ItemPanel/W_Graud"));
						goto IL_0062;
					case 1:
						Log.Error((string)("uiTransform is null."));
						return null;
					case 3:
						if ((UnityEngine.Object)(m_W_GraudSlider) == (UnityEngine.Object)(null))
						{
							num = 2;
							break;
						}
						goto IL_0062;
					default:
						num = ((!(UnityEngine.Object)(uiTransform) == (UnityEngine.Object)(null)) ? 3 : 1);
						break;
					case 4:
						{
							return m_W_GraudSlider;
						}
						IL_0062:
						num = 4;
						break;
					}
				}
			}
		}

		public Image W_GraudImage
		{
			get
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 3:
						if ((UnityEngine.Object)(m_W_GraudImage) == (UnityEngine.Object)(null))
						{
							num = 4;
							break;
						}
						goto IL_0087;
					case 4:
						m_W_GraudImage = TransformFindHelper.FindDeepChild<Image>((GameObject)(((UnityEngine.Component)(uiTransform)).gameObject), (string)("RT_Root/W_ItemPanel/W_Graud"));
						goto IL_0087;
					case 1:
						Log.Error((string)("uiTransform is null."));
						return null;
					default:
						num = ((!(UnityEngine.Object)(uiTransform) == (UnityEngine.Object)(null)) ? 3 : 1);
						break;
					case 2:
						{
							return m_W_GraudImage;
						}
						IL_0087:
						num = 2;
						break;
					}
				}
			}
		}

		public Image W_InactiveCoverImage
		{
			get
			{
				int num = 2;
				while (true)
				{
					switch (num)
					{
					case 4:
						Log.Error((string)("uiTransform is null."));
						return null;
					default:
						num = ((!(UnityEngine.Object)(uiTransform) == (UnityEngine.Object)(null)) ? 1 : 4);
						break;
					case 1:
						if ((UnityEngine.Object)(m_W_InactiveCoverImage) == (UnityEngine.Object)(null))
						{
							num = 3;
							break;
						}
						goto IL_0060;
					case 3:
						m_W_InactiveCoverImage = TransformFindHelper.FindDeepChild<Image>((GameObject)(((UnityEngine.Component)(uiTransform)).gameObject), (string)("RT_Root/W_ItemPanel/W_InactiveCover"));
						goto IL_0060;
					case 0:
						{
							return m_W_InactiveCoverImage;
						}
						IL_0060:
						num = 0;
						break;
					}
				}
			}
		}

		public Item_TeamMemberViewComponent BindTrans(Transform trans, int dataIndex = 0)
		{
			((Item_TeamMemberViewComponent)(this)).DestroyWidget();
			uiTransform = trans;
			this.dataIndex = dataIndex;
			return this;
		}

		public void DestroyWidget()
		{
			m_RT_RootRectTransform = null;
			m_W_OnStageBGImage = null;
			m_W_BGImage = null;
			m_W_ItemPanelImage = null;
			m_W_GraudCanvasGroup = null;
			m_W_GraudSlider = null;
			m_W_GraudImage = null;
			m_W_InactiveCoverImage = null;
			uiTransform = null;
			dataIndex = ExprUtility.Multiply((-1691519837), (0));
		}
	}
}
