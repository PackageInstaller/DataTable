namespace VGame.YIUI
{
	[EnableMethod]
	public class Item_TacticOnStageSlotViewComponent : Entity, IAwake
	{
		private RectTransform m_RT_AnimeRootRectTransform;

		private RectTransform m_RT_SizeRectTransform;

		private RectTransform m_RT_RootRectTransform;

		private Image m_W_OverBGImage;

		private TextMeshProUGUI m_W_OverRoundNumTextMeshProUGUI;

		private Image m_W_OverSFImage;

		private TextMeshProUGUI m_W_OverSFTitleTextMeshProUGUI;

		private TextMeshProUGUI m_W_OverSFDescTextMeshProUGUI;

		private Image m_W_SuccImgImage;

		private Image m_W_FailImgImage;

		private Image m_W_CurBGImage;

		private Image m_W_ErrorImage;

		private TextMeshProUGUI m_W_CurRoundNumTextMeshProUGUI;

		private Image m_W_CurSFImage;

		private TextMeshProUGUI m_W_CurSFTitleTextMeshProUGUI;

		private TextMeshProUGUI m_W_CurSFDescTextMeshProUGUI;

		private Image m_W_NextBGImage;

		private TextMeshProUGUI m_W_NextRoundNumTextMeshProUGUI;

		private Image m_W_NextSFImage;

		private TextMeshProUGUI m_W_NextSFTitleTextMeshProUGUI;

		private TextMeshProUGUI m_W_NextSFDescTextMeshProUGUI;

		public Transform uiTransform;

		public int dataIndex;

		public RectTransform RT_AnimeRootRectTransform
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
						m_RT_AnimeRootRectTransform = TransformFindHelper.FindDeepChild<RectTransform>((GameObject)(((UnityEngine.Component)(uiTransform)).gameObject), (string)("RT_AnimeRoot"));
						goto IL_0043;
					default:
						num = ((!(UnityEngine.Object)(uiTransform) == (UnityEngine.Object)(null)) ? 3 : 1);
						break;
					case 3:
						if ((UnityEngine.Object)(m_RT_AnimeRootRectTransform) == (UnityEngine.Object)(null))
						{
							num = 4;
							break;
						}
						goto IL_0043;
					case 0:
						{
							return m_RT_AnimeRootRectTransform;
						}
						IL_0043:
						num = 0;
						break;
					}
				}
			}
		}

		public RectTransform RT_SizeRectTransform
		{
			get
			{
				int num = 2;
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
						if ((UnityEngine.Object)(m_RT_SizeRectTransform) == (UnityEngine.Object)(null))
						{
							num = 4;
							break;
						}
						goto IL_0022;
					case 4:
						m_RT_SizeRectTransform = TransformFindHelper.FindDeepChild<RectTransform>((GameObject)(((UnityEngine.Component)(uiTransform)).gameObject), (string)("RT_AnimeRoot/RT_Size"));
						goto IL_0022;
					case 3:
						{
							return m_RT_SizeRectTransform;
						}
						IL_0022:
						num = 3;
						break;
					}
				}
			}
		}

		public RectTransform RT_RootRectTransform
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
					case 1:
						m_RT_RootRectTransform = TransformFindHelper.FindDeepChild<RectTransform>((GameObject)(((UnityEngine.Component)(uiTransform)).gameObject), (string)("RT_AnimeRoot/RT_Root"));
						goto IL_0022;
					default:
						num = ((!(UnityEngine.Object)(uiTransform) == (UnityEngine.Object)(null)) ? 3 : 2);
						break;
					case 3:
						if ((UnityEngine.Object)(m_RT_RootRectTransform) == (UnityEngine.Object)(null))
						{
							num = 1;
							break;
						}
						goto IL_0022;
					case 4:
						{
							return m_RT_RootRectTransform;
						}
						IL_0022:
						num = 4;
						break;
					}
				}
			}
		}

		public Image W_ErrorImage
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						num = ((!(UnityEngine.Object)(uiTransform) == (UnityEngine.Object)(null)) ? 0 : 3);
						break;
					case 2:
						m_W_ErrorImage = TransformFindHelper.FindDeepChild<Image>((GameObject)(((UnityEngine.Component)(uiTransform)).gameObject), (string)("W_Error"));
						goto IL_00aa;
					case 3:
						Log.Error((string)("uiTransform is null."));
						return null;
					case 0:
						if ((UnityEngine.Object)(m_W_ErrorImage) == (UnityEngine.Object)(null))
						{
							num = 2;
							break;
						}
						goto IL_00aa;
					case 4:
						{
							return m_W_ErrorImage;
						}
						IL_00aa:
						num = 4;
						break;
					}
				}
			}
		}

		public Image W_OverBGImage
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
						if ((UnityEngine.Object)(m_W_OverBGImage) == (UnityEngine.Object)(null))
						{
							num = 0;
							break;
						}
						goto IL_00a7;
					case 0:
						m_W_OverBGImage = TransformFindHelper.FindDeepChild<Image>((GameObject)(((UnityEngine.Component)(uiTransform)).gameObject), (string)("RT_AnimeRoot/RT_Root/W_OverBG"));
						goto IL_00a7;
					case 2:
						Log.Error((string)("uiTransform is null."));
						return null;
					case 4:
						{
							return m_W_OverBGImage;
						}
						IL_00a7:
						num = 4;
						break;
					}
				}
			}
		}

		public TextMeshProUGUI W_OverRoundNumTextMeshProUGUI
		{
			get
			{
				int num = 3;
				while (true)
				{
					switch (num)
					{
					default:
						num = ((UnityEngine.Object)(uiTransform) == (UnityEngine.Object)(null) ? 1 : 2);
						break;
					case 1:
						Log.Error((string)("uiTransform is null."));
						return null;
					case 0:
						m_W_OverRoundNumTextMeshProUGUI = TransformFindHelper.FindDeepChild<TextMeshProUGUI>((GameObject)(((UnityEngine.Component)(uiTransform)).gameObject), (string)("RT_AnimeRoot/RT_Root/W_OverBG/W_OverRoundNum"));
						goto IL_0037;
					case 2:
						if ((UnityEngine.Object)(m_W_OverRoundNumTextMeshProUGUI) == (UnityEngine.Object)(null))
						{
							num = 0;
							break;
						}
						goto IL_0037;
					case 4:
						{
							return m_W_OverRoundNumTextMeshProUGUI;
						}
						IL_0037:
						num = 4;
						break;
					}
				}
			}
		}

		public Image W_OverSFImage
		{
			get
			{
				int num = 3;
				while (true)
				{
					switch (num)
					{
					case 4:
						if ((UnityEngine.Object)(m_W_OverSFImage) == (UnityEngine.Object)(null))
						{
							num = 2;
							break;
						}
						goto IL_0037;
					case 1:
						Log.Error((string)("uiTransform is null."));
						return null;
					default:
						num = ((!(UnityEngine.Object)(uiTransform) == (UnityEngine.Object)(null)) ? 4 : 1);
						break;
					case 2:
						m_W_OverSFImage = TransformFindHelper.FindDeepChild<Image>((GameObject)(((UnityEngine.Component)(uiTransform)).gameObject), (string)("RT_AnimeRoot/RT_Root/W_OverBG/W_OverSF"));
						goto IL_0037;
					case 0:
						{
							return m_W_OverSFImage;
						}
						IL_0037:
						num = 0;
						break;
					}
				}
			}
		}

		public TextMeshProUGUI W_OverSFTitleTextMeshProUGUI
		{
			get
			{
				int num = 2;
				while (true)
				{
					switch (num)
					{
					case 4:
						if ((UnityEngine.Object)(m_W_OverSFTitleTextMeshProUGUI) == (UnityEngine.Object)(null))
						{
							num = 0;
							break;
						}
						goto IL_009f;
					default:
						num = ((UnityEngine.Object)(uiTransform) == (UnityEngine.Object)(null) ? 3 : 4);
						break;
					case 0:
						m_W_OverSFTitleTextMeshProUGUI = TransformFindHelper.FindDeepChild<TextMeshProUGUI>((GameObject)(((UnityEngine.Component)(uiTransform)).gameObject), (string)("RT_AnimeRoot/RT_Root/W_OverBG/W_OverSF/W_OverSFTitle"));
						goto IL_009f;
					case 3:
						Log.Error((string)("uiTransform is null."));
						return null;
					case 1:
						{
							return m_W_OverSFTitleTextMeshProUGUI;
						}
						IL_009f:
						num = 1;
						break;
					}
				}
			}
		}

		public TextMeshProUGUI W_OverSFDescTextMeshProUGUI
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
						if ((UnityEngine.Object)(m_W_OverSFDescTextMeshProUGUI) == (UnityEngine.Object)(null))
						{
							num = 4;
							break;
						}
						goto IL_003f;
					case 1:
						Log.Error((string)("uiTransform is null."));
						return null;
					case 4:
						m_W_OverSFDescTextMeshProUGUI = TransformFindHelper.FindDeepChild<TextMeshProUGUI>((GameObject)(((UnityEngine.Component)(uiTransform)).gameObject), (string)("RT_AnimeRoot/RT_Root/W_OverBG/W_OverSF/W_OverSFDesc"));
						goto IL_003f;
					case 2:
						{
							return m_W_OverSFDescTextMeshProUGUI;
						}
						IL_003f:
						num = 2;
						break;
					}
				}
			}
		}

		public Image W_SuccImgImage
		{
			get
			{
				int num = 4;
				while (true)
				{
					switch (num)
					{
					case 1:
						Log.Error((string)("uiTransform is null."));
						return null;
					case 2:
						m_W_SuccImgImage = TransformFindHelper.FindDeepChild<Image>((GameObject)(((UnityEngine.Component)(uiTransform)).gameObject), (string)("RT_AnimeRoot/RT_Root/W_OverBG/W_OverSF/W_SuccImg"));
						goto IL_0022;
					case 3:
						if ((UnityEngine.Object)(m_W_SuccImgImage) == (UnityEngine.Object)(null))
						{
							num = 2;
							break;
						}
						goto IL_0022;
					default:
						num = ((UnityEngine.Object)(uiTransform) == (UnityEngine.Object)(null) ? 1 : 3);
						break;
					case 0:
						{
							return m_W_SuccImgImage;
						}
						IL_0022:
						num = 0;
						break;
					}
				}
			}
		}

		public Image W_FailImgImage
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
					case 2:
						m_W_FailImgImage = TransformFindHelper.FindDeepChild<Image>((GameObject)(((UnityEngine.Component)(uiTransform)).gameObject), (string)("RT_AnimeRoot/RT_Root/W_OverBG/W_OverSF/W_FailImg"));
						goto IL_00aa;
					default:
						num = ((UnityEngine.Object)(uiTransform) == (UnityEngine.Object)(null) ? 1 : 3);
						break;
					case 3:
						if ((UnityEngine.Object)(m_W_FailImgImage) == (UnityEngine.Object)(null))
						{
							num = 2;
							break;
						}
						goto IL_00aa;
					case 4:
						{
							return m_W_FailImgImage;
						}
						IL_00aa:
						num = 4;
						break;
					}
				}
			}
		}

		public Image W_CurBGImage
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
					case 2:
						m_W_CurBGImage = TransformFindHelper.FindDeepChild<Image>((GameObject)(((UnityEngine.Component)(uiTransform)).gameObject), (string)("RT_AnimeRoot/RT_Root/W_CurBG"));
						goto IL_0062;
					case 4:
						if ((UnityEngine.Object)(m_W_CurBGImage) == (UnityEngine.Object)(null))
						{
							num = 2;
							break;
						}
						goto IL_0062;
					default:
						num = ((!(UnityEngine.Object)(uiTransform) == (UnityEngine.Object)(null)) ? 4 : 1);
						break;
					case 3:
						{
							return m_W_CurBGImage;
						}
						IL_0062:
						num = 3;
						break;
					}
				}
			}
		}

		public TextMeshProUGUI W_CurRoundNumTextMeshProUGUI
		{
			get
			{
				int num = 2;
				while (true)
				{
					switch (num)
					{
					default:
						num = ((UnityEngine.Object)(uiTransform) == (UnityEngine.Object)(null) ? 1 : 4);
						break;
					case 1:
						Log.Error((string)("uiTransform is null."));
						return null;
					case 4:
						if ((UnityEngine.Object)(m_W_CurRoundNumTextMeshProUGUI) == (UnityEngine.Object)(null))
						{
							num = 0;
							break;
						}
						goto IL_003f;
					case 0:
						m_W_CurRoundNumTextMeshProUGUI = TransformFindHelper.FindDeepChild<TextMeshProUGUI>((GameObject)(((UnityEngine.Component)(uiTransform)).gameObject), (string)("RT_AnimeRoot/RT_Root/W_CurBG/W_CurRoundNum"));
						goto IL_003f;
					case 3:
						{
							return m_W_CurRoundNumTextMeshProUGUI;
						}
						IL_003f:
						num = 3;
						break;
					}
				}
			}
		}

		public Image W_CurSFImage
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
					case 0:
						m_W_CurSFImage = TransformFindHelper.FindDeepChild<Image>((GameObject)(((UnityEngine.Component)(uiTransform)).gameObject), (string)("RT_AnimeRoot/RT_Root/W_CurBG/W_CurSF"));
						goto IL_00a4;
					default:
						num = ((!(UnityEngine.Object)(uiTransform) == (UnityEngine.Object)(null)) ? 3 : 1);
						break;
					case 3:
						if ((UnityEngine.Object)(m_W_CurSFImage) == (UnityEngine.Object)(null))
						{
							num = 0;
							break;
						}
						goto IL_00a4;
					case 4:
						{
							return m_W_CurSFImage;
						}
						IL_00a4:
						num = 4;
						break;
					}
				}
			}
		}

		public TextMeshProUGUI W_CurSFTitleTextMeshProUGUI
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
						if ((UnityEngine.Object)(m_W_CurSFTitleTextMeshProUGUI) == (UnityEngine.Object)(null))
						{
							num = 4;
							break;
						}
						goto IL_003b;
					case 4:
						m_W_CurSFTitleTextMeshProUGUI = TransformFindHelper.FindDeepChild<TextMeshProUGUI>((GameObject)(((UnityEngine.Component)(uiTransform)).gameObject), (string)("RT_AnimeRoot/RT_Root/W_CurBG/W_CurSF/W_CurSFTitle"));
						goto IL_003b;
					case 3:
						{
							return m_W_CurSFTitleTextMeshProUGUI;
						}
						IL_003b:
						num = 3;
						break;
					}
				}
			}
		}

		public TextMeshProUGUI W_CurSFDescTextMeshProUGUI
		{
			get
			{
				int num = 2;
				while (true)
				{
					switch (num)
					{
					case 4:
						m_W_CurSFDescTextMeshProUGUI = TransformFindHelper.FindDeepChild<TextMeshProUGUI>((GameObject)(((UnityEngine.Component)(uiTransform)).gameObject), (string)("RT_AnimeRoot/RT_Root/W_CurBG/W_CurSF/W_CurSFDesc"));
						goto IL_0042;
					case 1:
						Log.Error((string)("uiTransform is null."));
						return null;
					default:
						num = ((UnityEngine.Object)(uiTransform) == (UnityEngine.Object)(null) ? 1 : 3);
						break;
					case 3:
						if ((UnityEngine.Object)(m_W_CurSFDescTextMeshProUGUI) == (UnityEngine.Object)(null))
						{
							num = 4;
							break;
						}
						goto IL_0042;
					case 0:
						{
							return m_W_CurSFDescTextMeshProUGUI;
						}
						IL_0042:
						num = 0;
						break;
					}
				}
			}
		}

		public Image W_NextBGImage
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 2:
						if ((UnityEngine.Object)(m_W_NextBGImage) == (UnityEngine.Object)(null))
						{
							num = 3;
							break;
						}
						goto IL_005c;
					default:
						num = ((UnityEngine.Object)(uiTransform) == (UnityEngine.Object)(null) ? 4 : 2);
						break;
					case 3:
						m_W_NextBGImage = TransformFindHelper.FindDeepChild<Image>((GameObject)(((UnityEngine.Component)(uiTransform)).gameObject), (string)("RT_AnimeRoot/RT_Root/W_NextBG"));
						goto IL_005c;
					case 4:
						Log.Error((string)("uiTransform is null."));
						return null;
					case 0:
						{
							return m_W_NextBGImage;
						}
						IL_005c:
						num = 0;
						break;
					}
				}
			}
		}

		public TextMeshProUGUI W_NextRoundNumTextMeshProUGUI
		{
			get
			{
				int num = 2;
				while (true)
				{
					switch (num)
					{
					default:
						num = ((!(UnityEngine.Object)(uiTransform) == (UnityEngine.Object)(null)) ? 1 : 3);
						break;
					case 1:
						if ((UnityEngine.Object)(m_W_NextRoundNumTextMeshProUGUI) == (UnityEngine.Object)(null))
						{
							num = 0;
							break;
						}
						goto IL_0094;
					case 3:
						Log.Error((string)("uiTransform is null."));
						return null;
					case 0:
						m_W_NextRoundNumTextMeshProUGUI = TransformFindHelper.FindDeepChild<TextMeshProUGUI>((GameObject)(((UnityEngine.Component)(uiTransform)).gameObject), (string)("RT_AnimeRoot/RT_Root/W_NextBG/W_NextRoundNum"));
						goto IL_0094;
					case 4:
						{
							return m_W_NextRoundNumTextMeshProUGUI;
						}
						IL_0094:
						num = 4;
						break;
					}
				}
			}
		}

		public Image W_NextSFImage
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						num = ((UnityEngine.Object)(uiTransform) == (UnityEngine.Object)(null) ? 3 : 2);
						break;
					case 4:
						m_W_NextSFImage = TransformFindHelper.FindDeepChild<Image>((GameObject)(((UnityEngine.Component)(uiTransform)).gameObject), (string)("RT_AnimeRoot/RT_Root/W_NextBG/W_NextSF"));
						goto IL_0047;
					case 2:
						if ((UnityEngine.Object)(m_W_NextSFImage) == (UnityEngine.Object)(null))
						{
							num = 4;
							break;
						}
						goto IL_0047;
					case 3:
						Log.Error((string)("uiTransform is null."));
						return null;
					case 0:
						{
							return m_W_NextSFImage;
						}
						IL_0047:
						num = 0;
						break;
					}
				}
			}
		}

		public TextMeshProUGUI W_NextSFTitleTextMeshProUGUI
		{
			get
			{
				int num = 2;
				while (true)
				{
					switch (num)
					{
					case 4:
						m_W_NextSFTitleTextMeshProUGUI = TransformFindHelper.FindDeepChild<TextMeshProUGUI>((GameObject)(((UnityEngine.Component)(uiTransform)).gameObject), (string)("RT_AnimeRoot/RT_Root/W_NextBG/W_NextSF/W_NextSFTitle"));
						goto IL_00a7;
					default:
						num = ((!(UnityEngine.Object)(uiTransform) == (UnityEngine.Object)(null)) ? 3 : 1);
						break;
					case 1:
						Log.Error((string)("uiTransform is null."));
						return null;
					case 3:
						if ((UnityEngine.Object)(m_W_NextSFTitleTextMeshProUGUI) == (UnityEngine.Object)(null))
						{
							num = 4;
							break;
						}
						goto IL_00a7;
					case 0:
						{
							return m_W_NextSFTitleTextMeshProUGUI;
						}
						IL_00a7:
						num = 0;
						break;
					}
				}
			}
		}

		public TextMeshProUGUI W_NextSFDescTextMeshProUGUI
		{
			get
			{
				int num = 2;
				while (true)
				{
					switch (num)
					{
					case 1:
						if ((UnityEngine.Object)(m_W_NextSFDescTextMeshProUGUI) == (UnityEngine.Object)(null))
						{
							num = 0;
							break;
						}
						goto IL_006d;
					default:
						num = ((UnityEngine.Object)(uiTransform) == (UnityEngine.Object)(null) ? 4 : 1);
						break;
					case 4:
						Log.Error((string)("uiTransform is null."));
						return null;
					case 0:
						m_W_NextSFDescTextMeshProUGUI = TransformFindHelper.FindDeepChild<TextMeshProUGUI>((GameObject)(((UnityEngine.Component)(uiTransform)).gameObject), (string)("RT_AnimeRoot/RT_Root/W_NextBG/W_NextSF/W_NextSFDesc"));
						goto IL_006d;
					case 3:
						{
							return m_W_NextSFDescTextMeshProUGUI;
						}
						IL_006d:
						num = 3;
						break;
					}
				}
			}
		}

		public Item_TacticOnStageSlotViewComponent BindTrans(Transform trans, int dataIndex = 0)
		{
			((Item_TacticOnStageSlotViewComponent)(this)).DestroyWidget();
			uiTransform = trans;
			this.dataIndex = dataIndex;
			return this;
		}

		public void DestroyWidget()
		{
			m_RT_AnimeRootRectTransform = null;
			m_RT_SizeRectTransform = null;
			m_RT_RootRectTransform = null;
			m_W_OverBGImage = null;
			m_W_OverRoundNumTextMeshProUGUI = null;
			m_W_OverSFImage = null;
			m_W_OverSFTitleTextMeshProUGUI = null;
			m_W_OverSFDescTextMeshProUGUI = null;
			m_W_SuccImgImage = null;
			m_W_FailImgImage = null;
			m_W_CurBGImage = null;
			m_W_ErrorImage = null;
			m_W_CurRoundNumTextMeshProUGUI = null;
			m_W_CurSFImage = null;
			m_W_CurSFTitleTextMeshProUGUI = null;
			m_W_CurSFDescTextMeshProUGUI = null;
			m_W_NextBGImage = null;
			m_W_NextRoundNumTextMeshProUGUI = null;
			m_W_NextSFImage = null;
			m_W_NextSFTitleTextMeshProUGUI = null;
			m_W_NextSFDescTextMeshProUGUI = null;
			uiTransform = null;
			dataIndex = 0;
		}
	}
}
