namespace VGame.YIUI.VtuberBlessMain
{
	public sealed class Item_Festival_Resource : Item_Festival_ResourceBase
	{
		private int iconItemId;

		protected override void OnEnable()
		{
			((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).RegisterEvent((Action<Evt_UI_VtuberBlessRefreshResource>)(new Action<Evt_UI_VtuberBlessRefreshResource>(OnRefreshResource)), (((byte)(0))) != 0);
			((Item_Festival_Resource)(this)).Refresh();
		}

		protected override void OnDisable()
		{
			((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).UnRegisterEvent((Action<Evt_UI_VtuberBlessRefreshResource>)(new Action<Evt_UI_VtuberBlessRefreshResource>(OnRefreshResource)));
		}

		protected override void OnEventClickIconAction()
		{
			UITipsPanelHelper.ShowItemTips((RectTransform)(((Graphic)(((Item_Festival_ResourceBase)(this)).u_ComImg_IconImage)).rectTransform), (FestivalBlessContentHelper.GetBlessItemId()), (TipsAlignCorner)(ExprUtility.Xor((-2097817526), (-2097817525))), (TipsAlignDir)(0), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (default));
		}

		private void OnRefreshResource(Evt_UI_VtuberBlessRefreshResource evt)
		{
			((Item_Festival_Resource)(this)).Refresh();
		}

		private void Refresh()
		{
			long num2 = default;
			BackpackComponent backpackComponent = default;
			int num3 = default;
			CItemConf cItemConf = default;
						goto __obf_state_154_default;
			__obf_state_154_3:
				num2 = 0;
				backpackComponent = ((Entity)(YIUIComponent.ClientScene)).BackpackComp();
				if (backpackComponent != null)
				{
					goto __obf_state_154_6;
				}
				goto IL_0057;
			__obf_state_154_default:
				num3 = FestivalBlessContentHelper.GetBlessItemId();
				cItemConf = ((TbItemConf)(((Tables)(CfgManager.tables)).TbItemConf)).GetOrDefault((num3));
				if (cItemConf != null)
				{
					goto __obf_state_154_4;
				}
				goto IL_00e6;
			__obf_state_154_4:
				if (iconItemId == num3)
				{
					goto __obf_state_154_2;
				}
				goto IL_014d;
			__obf_state_154_2:
				if (!(UnityEngine.Object)(((Image)(((Item_Festival_ResourceBase)(this)).u_ComImg_IconImage)).sprite) == (UnityEngine.Object)(null))
				{
					goto IL_00e6;
				}
				goto IL_014d;
			__obf_state_154_5:
				iconItemId = num3;
				((ETTask)(((Image)(((Item_Festival_ResourceBase)(this)).u_ComImg_IconImage)).SetImageSpriteByIconStr((string)(((CItemConf)(cItemConf)).ItemIconName), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0))).Coroutine();
				goto IL_00e6;
			__obf_state_154_6:
				num2 = ((BackpackComponent)(backpackComponent)).GetBagItemCountByItemID((num3));
				goto IL_0057;
			__obf_state_154_0:
				{
					((TMP_Text)(((Item_Festival_ResourceBase)(this)).u_ComTxt_NumTextMeshProUGUI)).text = (string)(ZString.Format((string)(Lang.GetText((1443134493 ^ 0x56129FD7), (((byte)(0))) != 0)), (num2)));
					return;
				}
			IL_014d:
				goto __obf_state_154_5;
			IL_0057:
				goto __obf_state_154_0;
			IL_00e6:
				goto __obf_state_154_3;


		}
	}
}
