namespace VGame.YIUI
{
	[EnableMethod]
	public class Item_HudTeamMemberViewComponent : Entity, IAwake
	{
		private RectTransform m_RT_ItemPanelRectTransform;

		private CanvasGroup m_W_GraudCanvasGroup;

		private Slider m_W_GraudSlider;

		private Image m_W_GraudImage;

		private CanvasGroup m_W_HPFillCanvasGroup;

		private Image m_W_HPFillImage;

		private Image m_W_ItemIconImage;

		private CanvasGroup m_W_ItemIconCoverCanvasGroup;

		private Image m_W_ItemIconCoverImage;

		private Image m_W_InactiveCoverImage;

		private RectTransform m_RT_MasterPanelRectTransform;

		private Image m_W_T2BGImage;

		private Image m_W_T1BGImage;

		private Image m_W_MasterIconImage;

		private CanvasGroup m_W_MasterIconCoverCanvasGroup;

		private Image m_W_MasterIconCoverImage;

		private Image m_W_MasterInactiveCoverImage;

		private Image m_W_MasterDetailImage;

		private CanvasGroup m_W_MasterGraudCanvasGroup;

		private Slider m_W_MasterGraudSlider;

		private Image m_W_MasterGraudImage;

		private CanvasGroup m_W_MasterHPFillCanvasGroup;

		private Image m_W_MasterHPFillImage;

		private RectTransform m_RT_NameRectTransform;

		private TextMeshProUGUI m_W_MasterNameTextMeshProUGUI;

		private TextMeshProUGUI m_W_MasterConfgIDTextMeshProUGUI;

		private RectTransform m_RT_BuffContentRectTransform;

		private Image m_W_MasterIconBgImage;

		private Image m_W_MaskImage;

		private Image m_W_ProgressLine1;

		private Animator m_W_MaskAnimator;

		private Image m_W_ManaMaskImage;

		private Image m_W_ManaBgImage;

		private Image m_W_ManaProgressLine1Image;

		public Transform uiTransform;

		public int dataIndex;

		public RectTransform RT_ItemPanelRectTransform
		{
			get
			{
				int num = 3;
				while (true)
				{
					switch (num)
					{
					case 4:
						if ((UnityEngine.Object)(m_RT_ItemPanelRectTransform) == (UnityEngine.Object)(null))
						{
							num = 2;
							break;
						}
						goto IL_006e;
					case 2:
						m_RT_ItemPanelRectTransform = TransformFindHelper.FindDeepChild<RectTransform>((GameObject)(((UnityEngine.Component)(uiTransform)).gameObject), (string)("RT_ItemPanel"));
						goto IL_006e;
					default:
						num = ((UnityEngine.Object)(uiTransform) == (UnityEngine.Object)(null) ? 1 : 4);
						break;
					case 1:
						Log.Error((string)("uiTransform is null."));
						return null;
					case 0:
						{
							return m_RT_ItemPanelRectTransform;
						}
						IL_006e:
						num = 0;
						break;
					}
				}
			}
		}

		public CanvasGroup W_GraudCanvasGroup
		{
			get
			{
				int num = 4;
				while (true)
				{
					switch (num)
					{
					case 1:
						if ((UnityEngine.Object)(m_W_GraudCanvasGroup) == (UnityEngine.Object)(null))
						{
							num = 3;
							break;
						}
						goto IL_0066;
					case 3:
						m_W_GraudCanvasGroup = TransformFindHelper.FindDeepChild<CanvasGroup>((GameObject)(((UnityEngine.Component)(uiTransform)).gameObject), (string)("RT_ItemPanel/W_Graud"));
						goto IL_0066;
					case 0:
						Log.Error((string)("uiTransform is null."));
						return null;
					default:
						num = ((!(UnityEngine.Object)(uiTransform) == (UnityEngine.Object)(null)) ? 1 : 0);
						break;
					case 2:
						{
							return m_W_GraudCanvasGroup;
						}
						IL_0066:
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
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 0:
						if ((UnityEngine.Object)(m_W_GraudSlider) == (UnityEngine.Object)(null))
						{
							num = 4;
							break;
						}
						goto IL_0037;
					default:
						num = ((UnityEngine.Object)(uiTransform) == (UnityEngine.Object)(null) ? 3 : 0);
						break;
					case 4:
						m_W_GraudSlider = TransformFindHelper.FindDeepChild<Slider>((GameObject)(((UnityEngine.Component)(uiTransform)).gameObject), (string)("RT_ItemPanel/W_Graud"));
						goto IL_0037;
					case 3:
						Log.Error((string)("uiTransform is null."));
						return null;
					case 2:
						{
							return m_W_GraudSlider;
						}
						IL_0037:
						num = 2;
						break;
					}
				}
			}
		}

		public Image W_GraudImage
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 2:
						if ((UnityEngine.Object)(m_W_GraudImage) == (UnityEngine.Object)(null))
						{
							num = 4;
							break;
						}
						goto IL_0047;
					default:
						num = ((!(UnityEngine.Object)(uiTransform) == (UnityEngine.Object)(null)) ? 2 : 3);
						break;
					case 4:
						m_W_GraudImage = TransformFindHelper.FindDeepChild<Image>((GameObject)(((UnityEngine.Component)(uiTransform)).gameObject), (string)("RT_ItemPanel/W_Graud"));
						goto IL_0047;
					case 3:
						Log.Error((string)("uiTransform is null."));
						return null;
					case 0:
						{
							return m_W_GraudImage;
						}
						IL_0047:
						num = 0;
						break;
					}
				}
			}
		}

		public CanvasGroup W_HPFillCanvasGroup
		{
			get
			{
				int num = 2;
				while (true)
				{
					switch (num)
					{
					case 1:
						if ((UnityEngine.Object)(m_W_HPFillCanvasGroup) == (UnityEngine.Object)(null))
						{
							num = 4;
							break;
						}
						goto IL_0037;
					default:
						num = ((UnityEngine.Object)(uiTransform) == (UnityEngine.Object)(null) ? 3 : 1);
						break;
					case 3:
						Log.Error((string)("uiTransform is null."));
						return null;
					case 4:
						m_W_HPFillCanvasGroup = TransformFindHelper.FindDeepChild<CanvasGroup>((GameObject)(((UnityEngine.Component)(uiTransform)).gameObject), (string)("RT_ItemPanel/W_Graud/W_HPFill"));
						goto IL_0037;
					case 0:
						{
							return m_W_HPFillCanvasGroup;
						}
						IL_0037:
						num = 0;
						break;
					}
				}
			}
		}

		public Image W_HPFillImage
		{
			get
			{
				int num = 2;
				while (true)
				{
					switch (num)
					{
					case 1:
						if ((UnityEngine.Object)(m_W_HPFillImage) == (UnityEngine.Object)(null))
						{
							num = 3;
							break;
						}
						goto IL_0097;
					case 4:
						Log.Error((string)("uiTransform is null."));
						return null;
					default:
						num = ((UnityEngine.Object)(uiTransform) == (UnityEngine.Object)(null) ? 4 : 1);
						break;
					case 3:
						m_W_HPFillImage = TransformFindHelper.FindDeepChild<Image>((GameObject)(((UnityEngine.Component)(uiTransform)).gameObject), (string)("RT_ItemPanel/W_Graud/W_HPFill"));
						goto IL_0097;
					case 0:
						{
							return m_W_HPFillImage;
						}
						IL_0097:
						num = 0;
						break;
					}
				}
			}
		}

		public Image W_ItemIconImage
		{
			get
			{
				int num = 2;
				while (true)
				{
					switch (num)
					{
					case 1:
						Log.Error((string)("uiTransform is null."));
						return null;
					case 4:
						if ((UnityEngine.Object)(m_W_ItemIconImage) == (UnityEngine.Object)(null))
						{
							num = 0;
							break;
						}
						goto IL_0022;
					default:
						num = ((UnityEngine.Object)(uiTransform) == (UnityEngine.Object)(null) ? 1 : 4);
						break;
					case 0:
						m_W_ItemIconImage = TransformFindHelper.FindDeepChild<Image>((GameObject)(((UnityEngine.Component)(uiTransform)).gameObject), (string)("RT_ItemPanel/ItemIconRoot/W_ItemIcon"));
						goto IL_0022;
					case 3:
						{
							return m_W_ItemIconImage;
						}
						IL_0022:
						num = 3;
						break;
					}
				}
			}
		}

		public CanvasGroup W_ItemIconCoverCanvasGroup
		{
			get
			{
				int num = 4;
				while (true)
				{
					switch (num)
					{
					default:
						num = ((UnityEngine.Object)(uiTransform) == (UnityEngine.Object)(null) ? 3 : 1);
						break;
					case 1:
						if ((UnityEngine.Object)(m_W_ItemIconCoverCanvasGroup) == (UnityEngine.Object)(null))
						{
							num = 0;
							break;
						}
						goto IL_0022;
					case 0:
						m_W_ItemIconCoverCanvasGroup = TransformFindHelper.FindDeepChild<CanvasGroup>((GameObject)(((UnityEngine.Component)(uiTransform)).gameObject), (string)("RT_ItemPanel/ItemIconRoot/W_ItemIcon/W_ItemIconCover"));
						goto IL_0022;
					case 3:
						Log.Error((string)("uiTransform is null."));
						return null;
					case 2:
						{
							return m_W_ItemIconCoverCanvasGroup;
						}
						IL_0022:
						num = 2;
						break;
					}
				}
			}
		}

		public Image W_ItemIconCoverImage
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
					default:
						num = ((UnityEngine.Object)(uiTransform) == (UnityEngine.Object)(null) ? 0 : 1);
						break;
					case 1:
						if ((UnityEngine.Object)(m_W_ItemIconCoverImage) == (UnityEngine.Object)(null))
						{
							num = 3;
							break;
						}
						goto IL_002a;
					case 3:
						m_W_ItemIconCoverImage = TransformFindHelper.FindDeepChild<Image>((GameObject)(((UnityEngine.Component)(uiTransform)).gameObject), (string)("RT_ItemPanel/ItemIconRoot/W_ItemIcon/W_ItemIconCover"));
						goto IL_002a;
					case 2:
						{
							return m_W_ItemIconCoverImage;
						}
						IL_002a:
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
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 3:
						if ((UnityEngine.Object)(m_W_InactiveCoverImage) == (UnityEngine.Object)(null))
						{
							num = 1;
							break;
						}
						goto IL_0042;
					case 2:
						Log.Error((string)("uiTransform is null."));
						return null;
					default:
						num = ((UnityEngine.Object)(uiTransform) == (UnityEngine.Object)(null) ? 2 : 3);
						break;
					case 1:
						m_W_InactiveCoverImage = TransformFindHelper.FindDeepChild<Image>((GameObject)(((UnityEngine.Component)(uiTransform)).gameObject), (string)("RT_ItemPanel/W_InactiveCover"));
						goto IL_0042;
					case 4:
						{
							return m_W_InactiveCoverImage;
						}
						IL_0042:
						num = 4;
						break;
					}
				}
			}
		}

		public RectTransform RT_MasterPanelRectTransform
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 2:
						if ((UnityEngine.Object)(m_RT_MasterPanelRectTransform) == (UnityEngine.Object)(null))
						{
							num = 4;
							break;
						}
						goto IL_0073;
					default:
						num = ((UnityEngine.Object)(uiTransform) == (UnityEngine.Object)(null) ? 3 : 2);
						break;
					case 4:
						m_RT_MasterPanelRectTransform = TransformFindHelper.FindDeepChild<RectTransform>((GameObject)(((UnityEngine.Component)(uiTransform)).gameObject), (string)("RT_MasterPanel"));
						goto IL_0073;
					case 3:
						Log.Error((string)("uiTransform is null."));
						return null;
					case 0:
						{
							return m_RT_MasterPanelRectTransform;
						}
						IL_0073:
						num = 0;
						break;
					}
				}
			}
		}

		public Image W_T2BGImage
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 4:
						Log.Error((string)("uiTransform is null."));
						return null;
					default:
						num = ((!(UnityEngine.Object)(uiTransform) == (UnityEngine.Object)(null)) ? 2 : 4);
						break;
					case 2:
						if ((UnityEngine.Object)(m_W_T2BGImage) == (UnityEngine.Object)(null))
						{
							num = 3;
							break;
						}
						goto IL_006d;
					case 3:
						m_W_T2BGImage = TransformFindHelper.FindDeepChild<Image>((GameObject)(((UnityEngine.Component)(uiTransform)).gameObject), (string)("RT_MasterPanel/MasterIconRoot/W_T2BG"));
						goto IL_006d;
					case 0:
						{
							return m_W_T2BGImage;
						}
						IL_006d:
						num = 0;
						break;
					}
				}
			}
		}

		public Image W_T1BGImage
		{
			get
			{
				int num = 3;
				while (true)
				{
					switch (num)
					{
					case 2:
						m_W_T1BGImage = TransformFindHelper.FindDeepChild<Image>((GameObject)(((UnityEngine.Component)(uiTransform)).gameObject), (string)("RT_MasterPanel/MasterIconRoot/W_T1BG"));
						goto IL_0076;
					default:
						num = ((UnityEngine.Object)(uiTransform) == (UnityEngine.Object)(null) ? 1 : 0);
						break;
					case 1:
						Log.Error((string)("uiTransform is null."));
						return null;
					case 0:
						if ((UnityEngine.Object)(m_W_T1BGImage) == (UnityEngine.Object)(null))
						{
							num = 2;
							break;
						}
						goto IL_0076;
					case 4:
						{
							return m_W_T1BGImage;
						}
						IL_0076:
						num = 4;
						break;
					}
				}
			}
		}

		public Image W_MasterIconImage
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 4:
						m_W_MasterIconImage = TransformFindHelper.FindDeepChild<Image>((GameObject)(((UnityEngine.Component)(uiTransform)).gameObject), (string)("RT_MasterPanel/MasterIconRoot/W_MasterIconBg/W_MasterIcon"));
						goto IL_007f;
					case 0:
						Log.Error((string)("uiTransform is null."));
						return null;
					default:
						num = ((UnityEngine.Object)(uiTransform) == (UnityEngine.Object)(null) ? 0 : 2);
						break;
					case 2:
						if ((UnityEngine.Object)(m_W_MasterIconImage) == (UnityEngine.Object)(null))
						{
							num = 4;
							break;
						}
						goto IL_007f;
					case 3:
						{
							return m_W_MasterIconImage;
						}
						IL_007f:
						num = 3;
						break;
					}
				}
			}
		}

		public CanvasGroup W_MasterIconCoverCanvasGroup
		{
			get
			{
				int num = 3;
				while (true)
				{
					switch (num)
					{
					case 2:
						m_W_MasterIconCoverCanvasGroup = TransformFindHelper.FindDeepChild<CanvasGroup>((GameObject)(((UnityEngine.Component)(uiTransform)).gameObject), (string)("RT_MasterPanel/MasterIconRoot/W_MasterIconBg/W_MasterIcon/W_MasterIconCover"));
						goto IL_008b;
					case 0:
						if ((UnityEngine.Object)(m_W_MasterIconCoverCanvasGroup) == (UnityEngine.Object)(null))
						{
							num = 2;
							break;
						}
						goto IL_008b;
					default:
						num = ((!(UnityEngine.Object)(uiTransform) == (UnityEngine.Object)(null)) ? 0 : 4);
						break;
					case 4:
						Log.Error((string)("uiTransform is null."));
						return null;
					case 1:
						{
							return m_W_MasterIconCoverCanvasGroup;
						}
						IL_008b:
						num = 1;
						break;
					}
				}
			}
		}

		public Image W_MasterIconCoverImage
		{
			get
			{
				int num = 3;
				while (true)
				{
					switch (num)
					{
					default:
						num = ((UnityEngine.Object)(uiTransform) == (UnityEngine.Object)(null) ? 2 : 1);
						break;
					case 1:
						if ((UnityEngine.Object)(m_W_MasterIconCoverImage) == (UnityEngine.Object)(null))
						{
							num = 0;
							break;
						}
						goto IL_006c;
					case 0:
						m_W_MasterIconCoverImage = TransformFindHelper.FindDeepChild<Image>((GameObject)(((UnityEngine.Component)(uiTransform)).gameObject), (string)("RT_MasterPanel/MasterIconRoot/W_MasterIconBg/W_MasterIcon/W_MasterIconCover"));
						goto IL_006c;
					case 2:
						Log.Error((string)("uiTransform is null."));
						return null;
					case 4:
						{
							return m_W_MasterIconCoverImage;
						}
						IL_006c:
						num = 4;
						break;
					}
				}
			}
		}

		public Image W_MasterInactiveCoverImage
		{
			get
			{
				int num = 4;
				while (true)
				{
					switch (num)
					{
					default:
						num = ((!(UnityEngine.Object)(uiTransform) == (UnityEngine.Object)(null)) ? 0 : 1);
						break;
					case 1:
						Log.Error((string)("uiTransform is null."));
						return null;
					case 0:
						if ((UnityEngine.Object)(m_W_MasterInactiveCoverImage) == (UnityEngine.Object)(null))
						{
							num = 2;
							break;
						}
						goto IL_003f;
					case 2:
						m_W_MasterInactiveCoverImage = TransformFindHelper.FindDeepChild<Image>((GameObject)(((UnityEngine.Component)(uiTransform)).gameObject), (string)("RT_MasterPanel/W_MasterInactiveCover"));
						goto IL_003f;
					case 3:
						{
							return m_W_MasterInactiveCoverImage;
						}
						IL_003f:
						num = 3;
						break;
					}
				}
			}
		}

		public Image W_MasterDetailImage
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 0:
						if ((UnityEngine.Object)(m_W_MasterDetailImage) == (UnityEngine.Object)(null))
						{
							num = 4;
							break;
						}
						goto IL_0037;
					case 3:
						Log.Error((string)("uiTransform is null."));
						return null;
					case 4:
						m_W_MasterDetailImage = TransformFindHelper.FindDeepChild<Image>((GameObject)(((UnityEngine.Component)(uiTransform)).gameObject), (string)("W_MasterDetail"));
						goto IL_0037;
					default:
						num = ((UnityEngine.Object)(uiTransform) == (UnityEngine.Object)(null) ? 3 : 0);
						break;
					case 2:
						{
							return m_W_MasterDetailImage;
						}
						IL_0037:
						num = 2;
						break;
					}
				}
			}
		}

		public CanvasGroup W_MasterGraudCanvasGroup
		{
			get
			{
				int num = 4;
				while (true)
				{
					switch (num)
					{
					case 1:
						if ((UnityEngine.Object)(m_W_MasterGraudCanvasGroup) == (UnityEngine.Object)(null))
						{
							num = 3;
							break;
						}
						goto IL_008f;
					case 0:
						Log.Error((string)("uiTransform is null."));
						return null;
					case 3:
						m_W_MasterGraudCanvasGroup = TransformFindHelper.FindDeepChild<CanvasGroup>((GameObject)(((UnityEngine.Component)(uiTransform)).gameObject), (string)("W_MasterDetail/W_MasterGraud"));
						goto IL_008f;
					default:
						num = ((!(UnityEngine.Object)(uiTransform) == (UnityEngine.Object)(null)) ? 1 : 0);
						break;
					case 2:
						{
							return m_W_MasterGraudCanvasGroup;
						}
						IL_008f:
						num = 2;
						break;
					}
				}
			}
		}

		public Slider W_MasterGraudSlider
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 2:
						m_W_MasterGraudSlider = TransformFindHelper.FindDeepChild<Slider>((GameObject)(((UnityEngine.Component)(uiTransform)).gameObject), (string)("W_MasterDetail/W_MasterGraud"));
						goto IL_0097;
					default:
						num = ((UnityEngine.Object)(uiTransform) == (UnityEngine.Object)(null) ? 3 : 0);
						break;
					case 0:
						if ((UnityEngine.Object)(m_W_MasterGraudSlider) == (UnityEngine.Object)(null))
						{
							num = 2;
							break;
						}
						goto IL_0097;
					case 3:
						Log.Error((string)("uiTransform is null."));
						return null;
					case 4:
						{
							return m_W_MasterGraudSlider;
						}
						IL_0097:
						num = 4;
						break;
					}
				}
			}
		}

		public Image W_MasterGraudImage
		{
			get
			{
				int num = 2;
				while (true)
				{
					switch (num)
					{
					case 0:
						m_W_MasterGraudImage = TransformFindHelper.FindDeepChild<Image>((GameObject)(((UnityEngine.Component)(uiTransform)).gameObject), (string)("W_MasterDetail/W_MasterGraud"));
						goto IL_008a;
					case 4:
						Log.Error((string)("uiTransform is null."));
						return null;
					default:
						num = ((!(UnityEngine.Object)(uiTransform) == (UnityEngine.Object)(null)) ? 1 : 4);
						break;
					case 1:
						if ((UnityEngine.Object)(m_W_MasterGraudImage) == (UnityEngine.Object)(null))
						{
							num = 0;
							break;
						}
						goto IL_008a;
					case 3:
						{
							return m_W_MasterGraudImage;
						}
						IL_008a:
						num = 3;
						break;
					}
				}
			}
		}

		public CanvasGroup W_MasterHPFillCanvasGroup
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						num = ((!(UnityEngine.Object)(uiTransform) == (UnityEngine.Object)(null)) ? 2 : 4);
						break;
					case 0:
						m_W_MasterHPFillCanvasGroup = TransformFindHelper.FindDeepChild<CanvasGroup>((GameObject)(((UnityEngine.Component)(uiTransform)).gameObject), (string)("W_MasterDetail/W_MasterGraud/W_MasterHPFill"));
						goto IL_006e;
					case 4:
						Log.Error((string)("uiTransform is null."));
						return null;
					case 2:
						if ((UnityEngine.Object)(m_W_MasterHPFillCanvasGroup) == (UnityEngine.Object)(null))
						{
							num = 0;
							break;
						}
						goto IL_006e;
					case 3:
						{
							return m_W_MasterHPFillCanvasGroup;
						}
						IL_006e:
						num = 3;
						break;
					}
				}
			}
		}

		public Image W_MasterHPFillImage
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 0:
						if ((UnityEngine.Object)(m_W_MasterHPFillImage) == (UnityEngine.Object)(null))
						{
							num = 3;
							break;
						}
						goto IL_0037;
					default:
						num = ((!(UnityEngine.Object)(uiTransform) == (UnityEngine.Object)(null)) ? 0 : 2);
						break;
					case 3:
						m_W_MasterHPFillImage = TransformFindHelper.FindDeepChild<Image>((GameObject)(((UnityEngine.Component)(uiTransform)).gameObject), (string)("W_MasterDetail/W_MasterGraud/W_MasterHPFill"));
						goto IL_0037;
					case 2:
						Log.Error((string)("uiTransform is null."));
						return null;
					case 4:
						{
							return m_W_MasterHPFillImage;
						}
						IL_0037:
						num = 4;
						break;
					}
				}
			}
		}

		public RectTransform RT_NameRectTransform
		{
			get
			{
				int num = 3;
				while (true)
				{
					switch (num)
					{
					case 1:
						if ((UnityEngine.Object)(m_RT_NameRectTransform) == (UnityEngine.Object)(null))
						{
							num = 0;
							break;
						}
						goto IL_0022;
					default:
						num = ((UnityEngine.Object)(uiTransform) == (UnityEngine.Object)(null) ? 4 : 1);
						break;
					case 0:
						m_RT_NameRectTransform = TransformFindHelper.FindDeepChild<RectTransform>((GameObject)(((UnityEngine.Component)(uiTransform)).gameObject), (string)("W_MasterDetail/RT_Name"));
						goto IL_0022;
					case 4:
						Log.Error((string)("uiTransform is null."));
						return null;
					case 2:
						{
							return m_RT_NameRectTransform;
						}
						IL_0022:
						num = 2;
						break;
					}
				}
			}
		}

		public TextMeshProUGUI W_MasterNameTextMeshProUGUI
		{
			get
			{
				int num = 3;
				while (true)
				{
					switch (num)
					{
					default:
						num = ((UnityEngine.Object)(uiTransform) == (UnityEngine.Object)(null) ? 4 : 0);
						break;
					case 0:
						if ((UnityEngine.Object)(m_W_MasterNameTextMeshProUGUI) == (UnityEngine.Object)(null))
						{
							num = 2;
							break;
						}
						goto IL_002a;
					case 4:
						Log.Error((string)("uiTransform is null."));
						return null;
					case 2:
						m_W_MasterNameTextMeshProUGUI = TransformFindHelper.FindDeepChild<TextMeshProUGUI>((GameObject)(((UnityEngine.Component)(uiTransform)).gameObject), (string)("W_MasterDetail/RT_Name/W_MasterName"));
						goto IL_002a;
					case 1:
						{
							return m_W_MasterNameTextMeshProUGUI;
						}
						IL_002a:
						num = 1;
						break;
					}
				}
			}
		}

		public TextMeshProUGUI W_MasterConfgIDTextMeshProUGUI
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
						num = ((UnityEngine.Object)(uiTransform) == (UnityEngine.Object)(null) ? 2 : 0);
						break;
					case 0:
						if ((UnityEngine.Object)(m_W_MasterConfgIDTextMeshProUGUI) == (UnityEngine.Object)(null))
						{
							num = 3;
							break;
						}
						goto IL_006d;
					case 3:
						m_W_MasterConfgIDTextMeshProUGUI = TransformFindHelper.FindDeepChild<TextMeshProUGUI>((GameObject)(((UnityEngine.Component)(uiTransform)).gameObject), (string)("W_MasterDetail/RT_Name/W_MasterConfgID"));
						goto IL_006d;
					case 4:
						{
							return m_W_MasterConfgIDTextMeshProUGUI;
						}
						IL_006d:
						num = 4;
						break;
					}
				}
			}
		}

		public RectTransform RT_BuffContentRectTransform
		{
			get
			{
				int num = 4;
				while (true)
				{
					switch (num)
					{
					case 0:
						if ((UnityEngine.Object)(m_RT_BuffContentRectTransform) == (UnityEngine.Object)(null))
						{
							num = 3;
							break;
						}
						goto IL_0094;
					default:
						num = ((UnityEngine.Object)(uiTransform) == (UnityEngine.Object)(null) ? 2 : 0);
						break;
					case 2:
						Log.Error((string)("uiTransform is null."));
						return null;
					case 3:
						m_RT_BuffContentRectTransform = TransformFindHelper.FindDeepChild<RectTransform>((GameObject)(((UnityEngine.Component)(uiTransform)).gameObject), (string)("W_MasterDetail/BuffViewList/RT_BuffContent"));
						goto IL_0094;
					case 1:
						{
							return m_RT_BuffContentRectTransform;
						}
						IL_0094:
						num = 1;
						break;
					}
				}
			}
		}

		public Image W_MasterIconBgImage
		{
			get
			{
				int num = 3;
				while (true)
				{
					switch (num)
					{
					case 2:
						if ((UnityEngine.Object)(m_W_MasterIconBgImage) == (UnityEngine.Object)(null))
						{
							num = 0;
							break;
						}
						goto IL_00a4;
					case 0:
						m_W_MasterIconBgImage = TransformFindHelper.FindDeepChild<Image>((GameObject)(((UnityEngine.Component)(uiTransform)).gameObject), (string)("RT_MasterPanel/MasterIconRoot/W_MasterIconBg"));
						goto IL_00a4;
					default:
						num = ((UnityEngine.Object)(uiTransform) == (UnityEngine.Object)(null) ? 4 : 2);
						break;
					case 4:
						Log.Error((string)("uiTransform is null."));
						return null;
					case 1:
						{
							return m_W_MasterIconBgImage;
						}
						IL_00a4:
						num = 1;
						break;
					}
				}
			}
		}

		public Image W_MaskImage
		{
			get
			{
				int num = 3;
				while (true)
				{
					switch (num)
					{
					case 0:
						if ((UnityEngine.Object)(m_W_MaskImage) == (UnityEngine.Object)(null))
						{
							num = 2;
							break;
						}
						goto IL_0075;
					case 4:
						Log.Error((string)("uiTransform is null."));
						return null;
					default:
						num = ((UnityEngine.Object)(uiTransform) == (UnityEngine.Object)(null) ? 4 : 0);
						break;
					case 2:
						m_W_MaskImage = TransformFindHelper.FindDeepChild<Image>((GameObject)(((UnityEngine.Component)(uiTransform)).gameObject), (string)("RT_MasterPanel/MasterIconRoot/W_MasterIconBg/W_MasterIcon/W_Mask"));
						goto IL_0075;
					case 1:
						{
							return m_W_MaskImage;
						}
						IL_0075:
						num = 1;
						break;
					}
				}
			}
		}

		public Image W_ProgressLine1
		{
			get
			{
				int num = 4;
				while (true)
				{
					switch (num)
					{
					case 1:
						if ((UnityEngine.Object)(m_W_ProgressLine1) == (UnityEngine.Object)(null))
						{
							num = 0;
							break;
						}
						goto IL_00a2;
					case 0:
						m_W_ProgressLine1 = TransformFindHelper.FindDeepChild<Image>((GameObject)(((UnityEngine.Component)(uiTransform)).gameObject), (string)("RT_MasterPanel/MasterIconRoot/W_MasterIconBg/W_MasterIcon/W_Mask/W_ProgressLine/W_ProgressLine1"));
						goto IL_00a2;
					case 3:
						Log.Error((string)("uiTransform is null."));
						return null;
					default:
						num = ((UnityEngine.Object)(uiTransform) == (UnityEngine.Object)(null) ? 3 : 1);
						break;
					case 2:
						{
							return m_W_ProgressLine1;
						}
						IL_00a2:
						num = 2;
						break;
					}
				}
			}
		}

		public Animator W_MaskAnimator
		{
			get
			{
				int num = 3;
				while (true)
				{
					switch (num)
					{
					case 4:
						if ((UnityEngine.Object)(m_W_MaskAnimator) == (UnityEngine.Object)(null))
						{
							num = 2;
							break;
						}
						goto IL_0032;
					case 1:
						Log.Error((string)("uiTransform is null."));
						return null;
					case 2:
						m_W_MaskAnimator = TransformFindHelper.FindDeepChild<Animator>((GameObject)(((UnityEngine.Component)(uiTransform)).gameObject), (string)("RT_MasterPanel/MasterIconRoot/W_MasterIconBg/W_MasterIcon/W_Mask"));
						goto IL_0032;
					default:
						num = ((!(UnityEngine.Object)(uiTransform) == (UnityEngine.Object)(null)) ? 4 : 1);
						break;
					case 0:
						{
							return m_W_MaskAnimator;
						}
						IL_0032:
						num = 0;
						break;
					}
				}
			}
		}

		public Image W_ManaMaskImage
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 3:
						m_W_ManaMaskImage = TransformFindHelper.FindDeepChild<Image>((GameObject)(((UnityEngine.Component)(uiTransform)).gameObject), (string)("RT_ItemPanel/ItemIconRoot/W_ItemIcon/W_ManaBg/W_ManaMask"));
						goto IL_00ad;
					case 0:
						Log.Error((string)("uiTransform is null."));
						return null;
					default:
						num = ((!(UnityEngine.Object)(uiTransform) == (UnityEngine.Object)(null)) ? 2 : 0);
						break;
					case 2:
						if ((UnityEngine.Object)(m_W_ManaMaskImage) == (UnityEngine.Object)(null))
						{
							num = 3;
							break;
						}
						goto IL_00ad;
					case 4:
						{
							return m_W_ManaMaskImage;
						}
						IL_00ad:
						num = 4;
						break;
					}
				}
			}
		}

		public Image W_ManaBgImage
		{
			get
			{
				int num = 3;
				while (true)
				{
					switch (num)
					{
					case 0:
						if ((UnityEngine.Object)(m_W_ManaBgImage) == (UnityEngine.Object)(null))
						{
							num = 4;
							break;
						}
						goto IL_0047;
					case 4:
						m_W_ManaBgImage = TransformFindHelper.FindDeepChild<Image>((GameObject)(((UnityEngine.Component)(uiTransform)).gameObject), (string)("RT_ItemPanel/ItemIconRoot/W_ItemIcon/W_ManaBg"));
						goto IL_0047;
					default:
						num = ((UnityEngine.Object)(uiTransform) == (UnityEngine.Object)(null) ? 1 : 0);
						break;
					case 1:
						Log.Error((string)("uiTransform is null."));
						return null;
					case 2:
						{
							return m_W_ManaBgImage;
						}
						IL_0047:
						num = 2;
						break;
					}
				}
			}
		}

		public Image W_ManaProgressLine1Image
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						num = ((UnityEngine.Object)(uiTransform) == (UnityEngine.Object)(null) ? 4 : 0);
						break;
					case 4:
						Log.Error((string)("uiTransform is null."));
						return null;
					case 0:
						if ((UnityEngine.Object)(m_W_ManaProgressLine1Image) == (UnityEngine.Object)(null))
						{
							num = 2;
							break;
						}
						goto IL_003f;
					case 2:
						m_W_ManaProgressLine1Image = TransformFindHelper.FindDeepChild<Image>((GameObject)(((UnityEngine.Component)(uiTransform)).gameObject), (string)("RT_ItemPanel/ItemIconRoot/W_ItemIcon/W_ManaBg/RectMask/W_ManaProgressLine/W_ManaProgressLine1"));
						goto IL_003f;
					case 3:
						{
							return m_W_ManaProgressLine1Image;
						}
						IL_003f:
						num = 3;
						break;
					}
				}
			}
		}

		public Item_HudTeamMemberViewComponent BindTrans(Transform trans, int dataIndex = 0)
		{
			((Item_HudTeamMemberViewComponent)(this)).DestroyWidget();
			uiTransform = trans;
			this.dataIndex = dataIndex;
			return this;
		}

		public void DestroyWidget()
		{
			m_RT_ItemPanelRectTransform = null;
			m_W_GraudCanvasGroup = null;
			m_W_GraudSlider = null;
			m_W_GraudImage = null;
			m_W_HPFillCanvasGroup = null;
			m_W_HPFillImage = null;
			m_W_ItemIconImage = null;
			m_W_ItemIconCoverCanvasGroup = null;
			m_W_ItemIconCoverImage = null;
			m_W_InactiveCoverImage = null;
			m_RT_MasterPanelRectTransform = null;
			m_W_T2BGImage = null;
			m_W_T1BGImage = null;
			m_W_MasterIconImage = null;
			m_W_MasterIconCoverCanvasGroup = null;
			m_W_MasterIconCoverImage = null;
			m_W_MasterInactiveCoverImage = null;
			m_W_MasterDetailImage = null;
			m_W_MasterGraudCanvasGroup = null;
			m_W_MasterGraudSlider = null;
			m_W_MasterGraudImage = null;
			m_W_MasterHPFillCanvasGroup = null;
			m_W_MasterHPFillImage = null;
			m_RT_NameRectTransform = null;
			m_W_MasterNameTextMeshProUGUI = null;
			m_W_MasterConfgIDTextMeshProUGUI = null;
			m_RT_BuffContentRectTransform = null;
			m_W_MasterIconBgImage = null;
			m_W_ManaMaskImage = null;
			m_W_ManaBgImage = null;
			m_W_ManaProgressLine1Image = null;
			uiTransform = null;
			dataIndex = 0;
		}
	}
}
