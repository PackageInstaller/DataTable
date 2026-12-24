namespace VGame.YIUI
{
	[EnableMethod]
	public class Item_TacticItemViewComponent : Entity, IAwake
	{
		private RectTransform m_RT_RootRectTransform;

		private RectTransform m_RT_SimpleCardRootRectTransform;

		private RectTransform m_RT_BackUpRootRectTransform;

		private Image m_W_BGImage;

		private Image m_W_Tag1Image;

		private Image m_W_Tag2Image;

		private Image m_W_Tag3Image;

		private Image m_W_IconImage;

		private TextMeshProUGUI m_W_TitleTextMeshProUGUI;

		private Image m_W_BlackCoverImage;

		private RectTransform m_RT_DetailRectTransform;

		private TextMeshProUGUI m_W_HoldOnDescTextMeshProUGUI;

		private RectTransform m_RT_OnStageRootRectTransform;

		private TextMeshProUGUI m_W_OnStageDescTextMeshProUGUI;

		private TextMeshProUGUI m_W_OnStageTitleTextMeshProUGUI;

		private CanvasGroup m_W_OnStageIconCanvasGroup;

		private Image m_W_OnStageIconImage;

		public Transform uiTransform;

		public int dataIndex;

		public RectTransform RT_RootRectTransform
		{
			get
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 3:
						if ((UnityEngine.Object)(m_RT_RootRectTransform) == (UnityEngine.Object)(null))
						{
							num = 4;
							break;
						}
						goto IL_0092;
					case 1:
						Log.Error((string)("uiTransform is null."));
						return null;
					case 4:
						m_RT_RootRectTransform = TransformFindHelper.FindDeepChild<RectTransform>((GameObject)(((UnityEngine.Component)(uiTransform)).gameObject), (string)("RT_Root"));
						goto IL_0092;
					default:
						num = ((UnityEngine.Object)(uiTransform) == (UnityEngine.Object)(null) ? 1 : 3);
						break;
					case 2:
						{
							return m_RT_RootRectTransform;
						}
						IL_0092:
						num = 2;
						break;
					}
				}
			}
		}

		public RectTransform RT_SimpleCardRootRectTransform
		{
			get
			{
				int num = 2;
				while (true)
				{
					switch (num)
					{
					case 0:
						m_RT_SimpleCardRootRectTransform = TransformFindHelper.FindDeepChild<RectTransform>((GameObject)(((UnityEngine.Component)(uiTransform)).gameObject), (string)("RT_Root/RT_SimpleCardRoot"));
						goto IL_0051;
					case 3:
						if ((UnityEngine.Object)(m_RT_SimpleCardRootRectTransform) == (UnityEngine.Object)(null))
						{
							num = 0;
							break;
						}
						goto IL_0051;
					default:
						num = ((!(UnityEngine.Object)(uiTransform) == (UnityEngine.Object)(null)) ? 3 : 1);
						break;
					case 1:
						Log.Error((string)("uiTransform is null."));
						return null;
					case 4:
						{
							return m_RT_SimpleCardRootRectTransform;
						}
						IL_0051:
						num = 4;
						break;
					}
				}
			}
		}

		public RectTransform RT_BackUpRootRectTransform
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
					case 1:
						Log.Error((string)("uiTransform is null."));
						return null;
					case 4:
						m_RT_BackUpRootRectTransform = TransformFindHelper.FindDeepChild<RectTransform>((GameObject)(((UnityEngine.Component)(uiTransform)).gameObject), (string)("RT_Root/RT_SimpleCardRoot/RT_BackUpRoot"));
						goto IL_004f;
					case 0:
						if ((UnityEngine.Object)(m_RT_BackUpRootRectTransform) == (UnityEngine.Object)(null))
						{
							num = 4;
							break;
						}
						goto IL_004f;
					case 2:
						{
							return m_RT_BackUpRootRectTransform;
						}
						IL_004f:
						num = 2;
						break;
					}
				}
			}
		}

		public Image W_Tag1Image
		{
			get
			{
				int num = 4;
				while (true)
				{
					switch (num)
					{
					case 1:
						if ((UnityEngine.Object)(m_W_Tag1Image) == (UnityEngine.Object)(null))
						{
							num = 0;
							break;
						}
						goto IL_0022;
					case 0:
						m_W_Tag1Image = TransformFindHelper.FindDeepChild<Image>((GameObject)(((UnityEngine.Component)(uiTransform)).gameObject), (string)("RT_Root/RT_SimpleCardRoot/RT_BackUpRoot/TipRoot/Tag1"));
						goto IL_0022;
					case 2:
						Log.Error((string)("uiTransform is null."));
						return null;
					default:
						num = ((UnityEngine.Object)(uiTransform) == (UnityEngine.Object)(null) ? 2 : 1);
						break;
					case 3:
						{
							return m_W_Tag1Image;
						}
						IL_0022:
						num = 3;
						break;
					}
				}
			}
		}

		public Image W_Tag2Image
		{
			get
			{
				int num = 4;
				while (true)
				{
					switch (num)
					{
					case 0:
						Log.Error((string)("uiTransform is null."));
						return null;
					case 2:
						if ((UnityEngine.Object)(m_W_Tag2Image) == (UnityEngine.Object)(null))
						{
							num = 3;
							break;
						}
						goto IL_0065;
					default:
						num = ((UnityEngine.Object)(uiTransform) == (UnityEngine.Object)(null) ? 0 : 2);
						break;
					case 3:
						m_W_Tag2Image = TransformFindHelper.FindDeepChild<Image>((GameObject)(((UnityEngine.Component)(uiTransform)).gameObject), (string)("RT_Root/RT_SimpleCardRoot/RT_BackUpRoot/TipRoot/Tag2"));
						goto IL_0065;
					case 1:
						{
							return m_W_Tag2Image;
						}
						IL_0065:
						num = 1;
						break;
					}
				}
			}
		}

		public Image W_Tag3Image
		{
			get
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 1:
						Log.Error((string)("uiTransform is null."));
						return null;
					case 4:
						if ((UnityEngine.Object)(m_W_Tag3Image) == (UnityEngine.Object)(null))
						{
							num = 2;
							break;
						}
						goto IL_0022;
					default:
						num = ((!(UnityEngine.Object)(uiTransform) == (UnityEngine.Object)(null)) ? 4 : 1);
						break;
					case 2:
						m_W_Tag3Image = TransformFindHelper.FindDeepChild<Image>((GameObject)(((UnityEngine.Component)(uiTransform)).gameObject), (string)("RT_Root/RT_SimpleCardRoot/RT_BackUpRoot/TipRoot/Tag3"));
						goto IL_0022;
					case 3:
						{
							return m_W_Tag3Image;
						}
						IL_0022:
						num = 3;
						break;
					}
				}
			}
		}

		public Image W_BGImage
		{
			get
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 2:
						Log.Error((string)("uiTransform is null."));
						return null;
					case 3:
						if ((UnityEngine.Object)(m_W_BGImage) == (UnityEngine.Object)(null))
						{
							num = 4;
							break;
						}
						goto IL_0092;
					case 4:
						m_W_BGImage = TransformFindHelper.FindDeepChild<Image>((GameObject)(((UnityEngine.Component)(uiTransform)).gameObject), (string)("RT_Root/RT_SimpleCardRoot/RT_BackUpRoot/W_BG"));
						goto IL_0092;
					default:
						num = ((!(UnityEngine.Object)(uiTransform) == (UnityEngine.Object)(null)) ? 3 : 2);
						break;
					case 1:
						{
							return m_W_BGImage;
						}
						IL_0092:
						num = 1;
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
						num = ((!(UnityEngine.Object)(uiTransform) == (UnityEngine.Object)(null)) ? 4 : 2);
						break;
					case 4:
						if ((UnityEngine.Object)(m_W_IconImage) == (UnityEngine.Object)(null))
						{
							num = 0;
							break;
						}
						goto IL_007d;
					case 2:
						Log.Error((string)("uiTransform is null."));
						return null;
					case 0:
						m_W_IconImage = TransformFindHelper.FindDeepChild<Image>((GameObject)(((UnityEngine.Component)(uiTransform)).gameObject), (string)("RT_Root/RT_SimpleCardRoot/RT_BackUpRoot/W_Icon"));
						goto IL_007d;
					case 1:
						{
							return m_W_IconImage;
						}
						IL_007d:
						num = 1;
						break;
					}
				}
			}
		}

		public TextMeshProUGUI W_TitleTextMeshProUGUI
		{
			get
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 2:
						m_W_TitleTextMeshProUGUI = TransformFindHelper.FindDeepChild<TextMeshProUGUI>((GameObject)(((UnityEngine.Component)(uiTransform)).gameObject), (string)("RT_Root/RT_SimpleCardRoot/RT_BackUpRoot/W_Title"));
						goto IL_0032;
					case 3:
						if ((UnityEngine.Object)(m_W_TitleTextMeshProUGUI) == (UnityEngine.Object)(null))
						{
							num = 2;
							break;
						}
						goto IL_0032;
					default:
						num = ((UnityEngine.Object)(uiTransform) == (UnityEngine.Object)(null) ? 1 : 3);
						break;
					case 1:
						Log.Error((string)("uiTransform is null."));
						return null;
					case 4:
						{
							return m_W_TitleTextMeshProUGUI;
						}
						IL_0032:
						num = 4;
						break;
					}
				}
			}
		}

		public Image W_BlackCoverImage
		{
			get
			{
				int num = 2;
				while (true)
				{
					switch (num)
					{
					case 4:
						m_W_BlackCoverImage = TransformFindHelper.FindDeepChild<Image>((GameObject)(((UnityEngine.Component)(uiTransform)).gameObject), (string)("RT_Root/RT_SimpleCardRoot/RT_BackUpRoot/W_BlackCover"));
						goto IL_005a;
					case 0:
						Log.Error((string)("uiTransform is null."));
						return null;
					default:
						num = ((UnityEngine.Object)(uiTransform) == (UnityEngine.Object)(null) ? 0 : 1);
						break;
					case 1:
						if ((UnityEngine.Object)(m_W_BlackCoverImage) == (UnityEngine.Object)(null))
						{
							num = 4;
							break;
						}
						goto IL_005a;
					case 3:
						{
							return m_W_BlackCoverImage;
						}
						IL_005a:
						num = 3;
						break;
					}
				}
			}
		}

		public RectTransform RT_DetailRectTransform
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 4:
						if ((UnityEngine.Object)(m_RT_DetailRectTransform) == (UnityEngine.Object)(null))
						{
							num = 3;
							break;
						}
						goto IL_002a;
					default:
						num = ((!(UnityEngine.Object)(uiTransform) == (UnityEngine.Object)(null)) ? 4 : 0);
						break;
					case 3:
						m_RT_DetailRectTransform = TransformFindHelper.FindDeepChild<RectTransform>((GameObject)(((UnityEngine.Component)(uiTransform)).gameObject), (string)("RT_Root/RT_SimpleCardRoot/DetailRoot/RT_Detail"));
						goto IL_002a;
					case 0:
						Log.Error((string)("uiTransform is null."));
						return null;
					case 2:
						{
							return m_RT_DetailRectTransform;
						}
						IL_002a:
						num = 2;
						break;
					}
				}
			}
		}

		public TextMeshProUGUI W_HoldOnDescTextMeshProUGUI
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 2:
						if ((UnityEngine.Object)(m_W_HoldOnDescTextMeshProUGUI) == (UnityEngine.Object)(null))
						{
							num = 4;
							break;
						}
						goto IL_00ad;
					default:
						num = ((!(UnityEngine.Object)(uiTransform) == (UnityEngine.Object)(null)) ? 2 : 3);
						break;
					case 3:
						Log.Error((string)("uiTransform is null."));
						return null;
					case 4:
						m_W_HoldOnDescTextMeshProUGUI = TransformFindHelper.FindDeepChild<TextMeshProUGUI>((GameObject)(((UnityEngine.Component)(uiTransform)).gameObject), (string)("RT_Root/RT_SimpleCardRoot/DetailRoot/RT_Detail/W_HoldOnDesc"));
						goto IL_00ad;
					case 0:
						{
							return m_W_HoldOnDescTextMeshProUGUI;
						}
						IL_00ad:
						num = 0;
						break;
					}
				}
			}
		}

		public RectTransform RT_OnStageRootRectTransform
		{
			get
			{
				int num = 4;
				while (true)
				{
					switch (num)
					{
					default:
						num = ((UnityEngine.Object)(uiTransform) == (UnityEngine.Object)(null) ? 3 : 2);
						break;
					case 2:
						if ((UnityEngine.Object)(m_RT_OnStageRootRectTransform) == (UnityEngine.Object)(null))
						{
							num = 0;
							break;
						}
						goto IL_003f;
					case 3:
						Log.Error((string)("uiTransform is null."));
						return null;
					case 0:
						m_RT_OnStageRootRectTransform = TransformFindHelper.FindDeepChild<RectTransform>((GameObject)(((UnityEngine.Component)(uiTransform)).gameObject), (string)("RT_Root/RT_OnStageRoot"));
						goto IL_003f;
					case 1:
						{
							return m_RT_OnStageRootRectTransform;
						}
						IL_003f:
						num = 1;
						break;
					}
				}
			}
		}

		public TextMeshProUGUI W_OnStageDescTextMeshProUGUI
		{
			get
			{
				int num = 3;
				while (true)
				{
					switch (num)
					{
					default:
						num = ((!(UnityEngine.Object)(uiTransform) == (UnityEngine.Object)(null)) ? 1 : 2);
						break;
					case 1:
						if ((UnityEngine.Object)(m_W_OnStageDescTextMeshProUGUI) == (UnityEngine.Object)(null))
						{
							num = 4;
							break;
						}
						goto IL_005c;
					case 2:
						Log.Error((string)("uiTransform is null."));
						return null;
					case 4:
						m_W_OnStageDescTextMeshProUGUI = TransformFindHelper.FindDeepChild<TextMeshProUGUI>((GameObject)(((UnityEngine.Component)(uiTransform)).gameObject), (string)("RT_Root/RT_OnStageRoot/SkillRoot/TextRoot/W_OnStageDesc"));
						goto IL_005c;
					case 0:
						{
							return m_W_OnStageDescTextMeshProUGUI;
						}
						IL_005c:
						num = 0;
						break;
					}
				}
			}
		}

		public TextMeshProUGUI W_OnStageTitleTextMeshProUGUI
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 2:
						Log.Error((string)("uiTransform is null."));
						return null;
					default:
						num = ((!(UnityEngine.Object)(uiTransform) == (UnityEngine.Object)(null)) ? 0 : 2);
						break;
					case 4:
						m_W_OnStageTitleTextMeshProUGUI = TransformFindHelper.FindDeepChild<TextMeshProUGUI>((GameObject)(((UnityEngine.Component)(uiTransform)).gameObject), (string)("RT_Root/RT_OnStageRoot/SkillRoot/TextRoot/W_OnStageTitle"));
						goto IL_0022;
					case 0:
						if ((UnityEngine.Object)(m_W_OnStageTitleTextMeshProUGUI) == (UnityEngine.Object)(null))
						{
							num = 4;
							break;
						}
						goto IL_0022;
					case 3:
						{
							return m_W_OnStageTitleTextMeshProUGUI;
						}
						IL_0022:
						num = 3;
						break;
					}
				}
			}
		}

		public CanvasGroup W_OnStageIconCanvasGroup
		{
			get
			{
				int num = 2;
				while (true)
				{
					switch (num)
					{
					case 4:
						m_W_OnStageIconCanvasGroup = TransformFindHelper.FindDeepChild<CanvasGroup>((GameObject)(((UnityEngine.Component)(uiTransform)).gameObject), (string)("RT_Root/RT_OnStageRoot/SkillRoot/W_OnStageIcon"));
						goto IL_0062;
					case 0:
						Log.Error((string)("uiTransform is null."));
						return null;
					case 1:
						if ((UnityEngine.Object)(m_W_OnStageIconCanvasGroup) == (UnityEngine.Object)(null))
						{
							num = 4;
							break;
						}
						goto IL_0062;
					default:
						num = ((!(UnityEngine.Object)(uiTransform) == (UnityEngine.Object)(null)) ? 1 : 0);
						break;
					case 3:
						{
							return m_W_OnStageIconCanvasGroup;
						}
						IL_0062:
						num = 3;
						break;
					}
				}
			}
		}

		public Image W_OnStageIconImage
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						num = ((!(UnityEngine.Object)(uiTransform) == (UnityEngine.Object)(null)) ? 2 : 0);
						break;
					case 3:
						m_W_OnStageIconImage = TransformFindHelper.FindDeepChild<Image>((GameObject)(((UnityEngine.Component)(uiTransform)).gameObject), (string)("RT_Root/RT_OnStageRoot/SkillRoot/W_OnStageIcon"));
						goto IL_004f;
					case 2:
						if ((UnityEngine.Object)(m_W_OnStageIconImage) == (UnityEngine.Object)(null))
						{
							num = 3;
							break;
						}
						goto IL_004f;
					case 0:
						Log.Error((string)("uiTransform is null."));
						return null;
					case 4:
						{
							return m_W_OnStageIconImage;
						}
						IL_004f:
						num = 4;
						break;
					}
				}
			}
		}

		public Item_TacticItemViewComponent BindTrans(Transform trans, int dataIndex = 0)
		{
			((Item_TacticItemViewComponent)(this)).DestroyWidget();
			uiTransform = trans;
			this.dataIndex = dataIndex;
			return this;
		}

		public void DestroyWidget()
		{
			m_RT_RootRectTransform = null;
			m_RT_SimpleCardRootRectTransform = null;
			m_RT_BackUpRootRectTransform = null;
			m_W_BGImage = null;
			m_W_IconImage = null;
			m_W_TitleTextMeshProUGUI = null;
			m_W_BlackCoverImage = null;
			m_RT_DetailRectTransform = null;
			m_W_HoldOnDescTextMeshProUGUI = null;
			m_RT_OnStageRootRectTransform = null;
			m_W_OnStageDescTextMeshProUGUI = null;
			m_W_OnStageTitleTextMeshProUGUI = null;
			m_W_OnStageIconCanvasGroup = null;
			m_W_OnStageIconImage = null;
			uiTransform = null;
			dataIndex = ExprUtility.Multiply((-1691519837), (0));
		}
	}
}
