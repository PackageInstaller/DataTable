namespace VGame.YIUI
{
	[EnableMethod]
	public class Item_BuffViewViewComponent : Entity, IAwake
	{
		private CanvasGroup m_W_BuffImageCanvasGroup;

		private Image m_W_BuffImageImage;

		private Image m_W_BuffBgImage;

		private Image m_W_BuffFPValueImage;

		private CanvasGroup m_W_CoverCanvasGroup;

		private Image m_W_CoverImage;

		private TextMeshProUGUI m_W_NumTextMeshProUGUI;

		private CanvasGroup m_W_NumCanvasGroup;

		private CanvasGroup m_W_FlashImgCanvasGroup;

		private Image m_W_FlashImgImage;

		public Transform uiTransform;

		public int dataIndex;

		public CanvasGroup W_BuffImageCanvasGroup
		{
			get
			{
				int num = 4;
				while (true)
				{
					switch (num)
					{
					case 1:
						m_W_BuffImageCanvasGroup = TransformFindHelper.FindDeepChild<CanvasGroup>((GameObject)(((UnityEngine.Component)(uiTransform)).gameObject), (string)("W_BuffImage"));
						goto IL_0076;
					case 3:
						if ((UnityEngine.Object)(m_W_BuffImageCanvasGroup) == (UnityEngine.Object)(null))
						{
							num = 1;
							break;
						}
						goto IL_0076;
					default:
						num = ((!(UnityEngine.Object)(uiTransform) == (UnityEngine.Object)(null)) ? 3 : 2);
						break;
					case 2:
						Log.Error((string)("uiTransform is null."));
						return null;
					case 0:
						{
							return m_W_BuffImageCanvasGroup;
						}
						IL_0076:
						num = 0;
						break;
					}
				}
			}
		}

		public Image W_BuffImageImage
		{
			get
			{
				int num = 2;
				while (true)
				{
					switch (num)
					{
					case 3:
						if ((UnityEngine.Object)(m_W_BuffImageImage) == (UnityEngine.Object)(null))
						{
							num = 0;
							break;
						}
						goto IL_0022;
					case 0:
						m_W_BuffImageImage = TransformFindHelper.FindDeepChild<Image>((GameObject)(((UnityEngine.Component)(uiTransform)).gameObject), (string)("W_BuffImage"));
						goto IL_0022;
					case 4:
						Log.Error((string)("uiTransform is null."));
						return null;
					default:
						num = ((UnityEngine.Object)(uiTransform) == (UnityEngine.Object)(null) ? 4 : 3);
						break;
					case 1:
						{
							return m_W_BuffImageImage;
						}
						IL_0022:
						num = 1;
						break;
					}
				}
			}
		}

		public Image W_BuffBgImage
		{
			get
			{
				int num = 3;
				while (true)
				{
					switch (num)
					{
					case 4:
						m_W_BuffBgImage = TransformFindHelper.FindDeepChild<Image>((GameObject)(((UnityEngine.Component)(uiTransform)).gameObject), (string)("W_BuffBg"));
						goto IL_0076;
					default:
						num = ((UnityEngine.Object)(uiTransform) == (UnityEngine.Object)(null) ? 1 : 0);
						break;
					case 1:
						Log.Error((string)("uiTransform is null."));
						return null;
					case 0:
						if ((UnityEngine.Object)(m_W_BuffBgImage) == (UnityEngine.Object)(null))
						{
							num = 4;
							break;
						}
						goto IL_0076;
					case 2:
						{
							return m_W_BuffBgImage;
						}
						IL_0076:
						num = 2;
						break;
					}
				}
			}
		}

		public Image W_BuffFPValueImage
		{
			get
			{
				int num = 4;
				while (true)
				{
					switch (num)
					{
					default:
						num = ((!(UnityEngine.Object)(uiTransform) == (UnityEngine.Object)(null)) ? 2 : 1);
						break;
					case 2:
						if ((UnityEngine.Object)(m_W_BuffFPValueImage) == (UnityEngine.Object)(null))
						{
							num = 0;
							break;
						}
						goto IL_0054;
					case 0:
						m_W_BuffFPValueImage = TransformFindHelper.FindDeepChild<Image>((GameObject)(((UnityEngine.Component)(uiTransform)).gameObject), (string)("W_BuffImage/W_BuffFPValue"));
						goto IL_0054;
					case 1:
						Log.Error((string)("uiTransform is null."));
						return null;
					case 3:
						{
							return m_W_BuffFPValueImage;
						}
						IL_0054:
						num = 3;
						break;
					}
				}
			}
		}

		public CanvasGroup W_CoverCanvasGroup
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 2:
						m_W_CoverCanvasGroup = TransformFindHelper.FindDeepChild<CanvasGroup>((GameObject)(((UnityEngine.Component)(uiTransform)).gameObject), (string)("W_BuffImage/W_Cover"));
						goto IL_00aa;
					case 4:
						if ((UnityEngine.Object)(m_W_CoverCanvasGroup) == (UnityEngine.Object)(null))
						{
							num = 2;
							break;
						}
						goto IL_00aa;
					case 3:
						Log.Error((string)("uiTransform is null."));
						return null;
					default:
						num = ((UnityEngine.Object)(uiTransform) == (UnityEngine.Object)(null) ? 3 : 4);
						break;
					case 0:
						{
							return m_W_CoverCanvasGroup;
						}
						IL_00aa:
						num = 0;
						break;
					}
				}
			}
		}

		public Image W_CoverImage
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
					case 0:
						if ((UnityEngine.Object)(m_W_CoverImage) == (UnityEngine.Object)(null))
						{
							num = 3;
							break;
						}
						goto IL_0022;
					default:
						num = ((UnityEngine.Object)(uiTransform) == (UnityEngine.Object)(null) ? 4 : 0);
						break;
					case 3:
						m_W_CoverImage = TransformFindHelper.FindDeepChild<Image>((GameObject)(((UnityEngine.Component)(uiTransform)).gameObject), (string)("W_BuffImage/W_Cover"));
						goto IL_0022;
					case 2:
						{
							return m_W_CoverImage;
						}
						IL_0022:
						num = 2;
						break;
					}
				}
			}
		}

		public TextMeshProUGUI W_NumTextMeshProUGUI
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 0:
						if ((UnityEngine.Object)(m_W_NumTextMeshProUGUI) == (UnityEngine.Object)(null))
						{
							num = 2;
							break;
						}
						goto IL_003f;
					case 4:
						Log.Error((string)("uiTransform is null."));
						return null;
					default:
						num = ((UnityEngine.Object)(uiTransform) == (UnityEngine.Object)(null) ? 4 : 0);
						break;
					case 2:
						m_W_NumTextMeshProUGUI = TransformFindHelper.FindDeepChild<TextMeshProUGUI>((GameObject)(((UnityEngine.Component)(uiTransform)).gameObject), (string)("W_BuffImage/W_Num"));
						goto IL_003f;
					case 3:
						{
							return m_W_NumTextMeshProUGUI;
						}
						IL_003f:
						num = 3;
						break;
					}
				}
			}
		}

		public CanvasGroup W_NumCanvasGroup
		{
			get
			{
				int num = 3;
				while (true)
				{
					switch (num)
					{
					case 4:
						if ((UnityEngine.Object)(m_W_NumCanvasGroup) == (UnityEngine.Object)(null))
						{
							num = 0;
							break;
						}
						goto IL_00a4;
					case 0:
						m_W_NumCanvasGroup = TransformFindHelper.FindDeepChild<CanvasGroup>((GameObject)(((UnityEngine.Component)(uiTransform)).gameObject), (string)("W_BuffImage/W_Num"));
						goto IL_00a4;
					default:
						num = ((UnityEngine.Object)(uiTransform) == (UnityEngine.Object)(null) ? 1 : 4);
						break;
					case 1:
						Log.Error((string)("uiTransform is null."));
						return null;
					case 2:
						{
							return m_W_NumCanvasGroup;
						}
						IL_00a4:
						num = 2;
						break;
					}
				}
			}
		}

		public CanvasGroup W_FlashImgCanvasGroup
		{
			get
			{
				int num = 4;
				while (true)
				{
					switch (num)
					{
					case 1:
						if ((UnityEngine.Object)(m_W_FlashImgCanvasGroup) == (UnityEngine.Object)(null))
						{
							num = 3;
							break;
						}
						goto IL_0083;
					case 3:
						m_W_FlashImgCanvasGroup = TransformFindHelper.FindDeepChild<CanvasGroup>((GameObject)(((UnityEngine.Component)(uiTransform)).gameObject), (string)("FlashImgMask/W_FlashImg"));
						goto IL_0083;
					default:
						num = ((UnityEngine.Object)(uiTransform) == (UnityEngine.Object)(null) ? 0 : 1);
						break;
					case 0:
						Log.Error((string)("uiTransform is null."));
						return null;
					case 2:
						{
							return m_W_FlashImgCanvasGroup;
						}
						IL_0083:
						num = 2;
						break;
					}
				}
			}
		}

		public Image W_FlashImgImage
		{
			get
			{
				int num = 4;
				while (true)
				{
					switch (num)
					{
					case 0:
						m_W_FlashImgImage = TransformFindHelper.FindDeepChild<Image>((GameObject)(((UnityEngine.Component)(uiTransform)).gameObject), (string)("FlashImgMask/W_FlashImg"));
						goto IL_008c;
					case 1:
						if ((UnityEngine.Object)(m_W_FlashImgImage) == (UnityEngine.Object)(null))
						{
							num = 0;
							break;
						}
						goto IL_008c;
					case 3:
						Log.Error((string)("uiTransform is null."));
						return null;
					default:
						num = ((!(UnityEngine.Object)(uiTransform) == (UnityEngine.Object)(null)) ? 1 : 3);
						break;
					case 2:
						{
							return m_W_FlashImgImage;
						}
						IL_008c:
						num = 2;
						break;
					}
				}
			}
		}

		public Item_BuffViewViewComponent BindTrans(Transform trans, int dataIndex = 0)
		{
			((Item_BuffViewViewComponent)(this)).DestroyWidget();
			uiTransform = trans;
			this.dataIndex = dataIndex;
			return this;
		}

		public void DestroyWidget()
		{
			m_W_BuffImageCanvasGroup = null;
			m_W_BuffImageImage = null;
			m_W_BuffBgImage = null;
			m_W_BuffFPValueImage = null;
			m_W_CoverCanvasGroup = null;
			m_W_CoverImage = null;
			m_W_NumTextMeshProUGUI = null;
			m_W_NumCanvasGroup = null;
			m_W_FlashImgCanvasGroup = null;
			m_W_FlashImgImage = null;
			uiTransform = null;
			dataIndex = 0;
		}
	}
}
