namespace VGame.YIUI.Common
{
	public sealed class Item_IconDes : Item_IconDesBase
	{
		private float minWidth;

		private RectTransform _rectTransform;

		protected override void Initialize()
		{
			minWidth = ((LayoutElement)(((GameObject)(((UnityEngine.Component)(((Item_IconDesBase)(this)).u_ComDesTextMeshProUGUI)).gameObject)).GetComponent<LayoutElement>())).minWidth;
			_rectTransform = ((GameObject)(((UnityEngine.Component)(((Item_IconDesBase)(this)).u_ComDesTextMeshProUGUI)).gameObject)).transform as RectTransform;
		}

		public unsafe float GetExpandWidth()
		{
			int num = 1;
			float num2 = default;
			while (true)
			{
				Rect rect;
				switch (num)
				{
				case 0:
				{
					RectTransform ownerRectTransform = OwnerRectTransform;
					int num3 = 0;
					rect = ((RectTransform)(OwnerRectTransform)).rect;
					((RectTransform)(ownerRectTransform)).SetSizeWithCurrentAnchors((RectTransform.Axis)(num3), (((Rect*)((nint)(&rect)))->width + num2));
					break;
				}
				default:
					Canvas.ForceUpdateCanvases();
					LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)(_rectTransform));
					rect = ((RectTransform)(_rectTransform)).rect;
					num2 = ExprUtility.Subtract((Math.Abs(((Rect*)((nint)(&rect)))->width)), (minWidth));
					if (num2 > 1913848805)
					{
						goto IL_00b1;
					}
					break;
				}
				break;
				IL_00b1:
				num = 0;
			}
			return num2;
		}

		public void Update(string icon, string des, int statusID = -1)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					((Item_IconDes)(this)).SetData((statusID), (string)(des));
					return;
				default:
					num = ((statusID == -1) ? 2 : 1);
					break;
				case 2:
					((Item_IconDes)(this)).SetData((string)(icon), (string)(des));
					return;
				}
			}
		}

		private void SetData(string icon, string des)
		{
						goto __obf_state_1260_default;
			__obf_state_1260_default:
				((GameObject)(((UnityEngine.Component)(((Item_IconDesBase)(this)).u_ComBg_BPBuffImage)).gameObject)).SetActive((((byte)(1))) != 0);
				if (!string.IsNullOrEmpty(icon))
				{
					goto __obf_state_1260_1;
				}
				goto IL_001e;
			__obf_state_1260_3:
				((TMP_Text)(((Item_IconDesBase)(this)).u_ComDesTextMeshProUGUI)).text = (string)(des);
				return;
			__obf_state_1260_1:
				((ETTask)(((Image)(((Item_IconDesBase)(this)).u_ComImg_IconImage)).SetImageSpriteByIconStr((string)(icon), (((byte)(0))) != 0, (((byte)(1))) != 0))).Coroutine();
				goto IL_001e;
			__obf_state_1260_2:
				{
					if (!string.IsNullOrEmpty(des))
					{
						goto __obf_state_1260_3;
					}
					return;
				}
			IL_001e:
				goto __obf_state_1260_2;


		}

		private void SetData(int statusID, string des)
		{
			cfg.Cultivation.CCultivationStatus cCultivationStatus = ((cfg.Cultivation.TbCultivationStatus)(((Tables)(CfgManager.tables)).TbCultivationStatus)).GetOrDefault((statusID));
			((GameObject)(((UnityEngine.Component)(((Item_IconDesBase)(this)).u_ComBg_BPBuffImage)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
			((ETTask)(((Image)(((Item_IconDesBase)(this)).u_ComImg_IconImage)).SetImageSpriteByIconStr((string)(((cfg.Cultivation.CCultivationStatus)(cCultivationStatus)).Icon), (((byte)(0))) != 0, (((byte)(1))) != 0))).Coroutine();
			((Graphic)(((Item_IconDesBase)(this)).u_ComImg_IconImage)).color = (Color.white);
			((TMP_Text)(((Item_IconDesBase)(this)).u_ComDesTextMeshProUGUI)).text = (string)(des);
		}
	}
}
