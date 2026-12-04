using System.Collections.Generic;
using CfgTable;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using NetProtocol.Client;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIN_EquipInfoReborn : UIBaseNode
{
	protected class UIB_UIN_EquipInfoReborn
	{
		public ExButton buttonRight { get; protected set; }

		public ExButton buttonLeft { get; protected set; }

		public ExText textNameNum { get; protected set; }

		public GameObject commonEquipReborn { get; protected set; }

		public GameObject commonItem { get; protected set; }

		public GameObject costMoney { get; protected set; }

		public ExButton btnRecast { get; protected set; }

		public GameObject equipBody { get; protected set; }

		public GameObject bodyStar { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExButton>("buttonRight", out var value);
			buttonRight = value;
			__binding.TryGetVariableValue<ExButton>("buttonLeft", out var value2);
			buttonLeft = value2;
			__binding.TryGetVariableValue<ExText>("textNameNum", out var value3);
			textNameNum = value3;
			__binding.TryGetVariableValue<GameObject>("commonEquipReborn", out var value4);
			commonEquipReborn = value4;
			__binding.TryGetVariableValue<GameObject>("commonItem", out var value5);
			commonItem = value5;
			__binding.TryGetVariableValue<GameObject>("costMoney", out var value6);
			costMoney = value6;
			__binding.TryGetVariableValue<ExButton>("btnRecast", out var value7);
			btnRecast = value7;
			__binding.TryGetVariableValue<GameObject>("equipBody", out var value8);
			equipBody = value8;
			__binding.TryGetVariableValue<GameObject>("bodyStar", out var value9);
			bodyStar = value9;
		}
	}

	private UIN_EquipBody equip;

	private UIN_CommonEquip equipReborn;

	private UIN_CostMoney costMoney;

	private ListScrollAdapter<UIN_OneItem> items;

	private UD_EquipInfo udEquip;

	private int equipCount;

	private int equipIndex;

	private Dictionary<int, int> dicReCost;

	private List<int> recosts = ListPool<int>.Get();

	private int cntEquip;

	private int cntItems;

	protected UIB_UIN_EquipInfoReborn ui { get; set; }

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_EquipInfoReborn();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		ui.buttonRight.onClick.AddListener(OnClickRight);
		ui.buttonLeft.onClick.AddListener(OnClickLeft);
		ui.btnRecast.onClick.AddListener(OnClickReborn);
		equip = InitChildNode<UIN_EquipBody>(ui.equipBody);
		equip.InitStarDisplay(ui.bodyStar);
		equipReborn = InitChildNode<UIN_CommonEquip>(ui.commonEquipReborn);
		equipReborn.SetViewActive(active: false);
		costMoney = InitChildNode<UIN_CostMoney>(ui.costMoney);
		items = InitListScroll<UIN_OneItem>(ui.commonItem, OnItemChanged);
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
	}

	private void OnClickRight()
	{
		GetBelongUI()?.ChangeEquip(isNext: true);
	}

	private UIEquipInfo GetBelongUI()
	{
		return belongWindow as UIEquipInfo;
	}

	private void OnClickLeft()
	{
		GetBelongUI()?.ChangeEquip(isNext: false);
	}

	private void OnClickReborn()
	{
		NoticeModule.ShowNotice(APIUIEquip.NoticeCid_Reborn, () =>
		{
			SendReborn().Forget();
		}, null, null);
	}

	private async UniTaskVoid SendReborn()
	{
		CNetEquip.RebornResultData rebornResultData = await EquipmentModule.NetCore.CS_reborn(udEquip.equipItem.id);
		if (rebornResultData.IsSuccess)
		{
			NoticeModule.ShowUIItemGet(rebornResultData.awardPods);
			CloseParentWindow();
		}
	}

	protected override void OnDispose()
	{
		equip = null;
		equipReborn = null;
		costMoney = null;
		items = null;
		udEquip = null;
		equipIndex = 0;
		equipCount = 0;
		if (recosts != null)
		{
			ListPool<int>.Put(recosts);
		}
		recosts = null;
	}

	public void Show(UD_EquipInfo udEquip)
	{
		Show();
		this.udEquip = udEquip;
		equipCount = udEquip.equipCount;
		equipIndex = udEquip.equipIndex;
		Refresh();
	}

	private void Refresh(ItemEquipmentData equipItem = null)
	{
		equipItem = ((equipItem == null) ? udEquip.equipItem : equipItem);
		udEquip.ChangeEquip(equipItem);
		equip.Refresh(equipItem);
		equipReborn.ShowOneLvOneStar(equipItem);
		CalcRebornReCosts();
		ViewBtn();
		ViewReEquips();
		ViewReItems();
		ViewCostMoney();
	}

	private void ViewBtn()
	{
		ui.buttonRight.SetActive(equipIndex < equipCount - 1);
		ui.buttonLeft.SetActive(equipIndex > 0);
	}

	private void CalcRebornReCosts()
	{
		recosts.Clear();
		cntEquip = 0;
		cntItems = 0;
		ItemEquipmentData equipItem = udEquip.equipItem;
		dicReCost = Singleton<EquipmentModule>.Instance.CalcRebornCosts(equipItem);
		if (dicReCost != null)
		{
			if (dicReCost.TryGetValue(equipItem.cid, out cntEquip))
			{
				dicReCost.Remove(equipItem.cid);
			}
			recosts.AddRange(dicReCost.Keys);
			cntItems = recosts.Count;
		}
	}

	private void ViewReEquips()
	{
		CfgItem cfgData = udEquip.equipItem.cfgData;
		ui.textNameNum.text = $"{cfgData.Name} * {cntEquip}";
	}

	private void ViewReItems()
	{
		items.RefillCells(cntItems);
	}

	private void OnItemChanged(UIN_OneItem item, int index)
	{
		int key = recosts.get_Item(index);
		int num = dicReCost.get_Item(key);
		CfgItem cfg = TableCenter.item.Get(key);
		item.Show(cfg);
		item.SetCount(num, isActive: true);
	}

	private void ViewCostMoney()
	{
		CfgEquipStar cfgStar = udEquip.equipItem.cfgStar;
		if (cfgStar.RebornCostItems.Count == 2)
		{
			costMoney.Show(cfgStar.RebornCostItems.get_Item(0), cfgStar.RebornCostItems.get_Item(1));
		}
		else
		{
			costMoney.Hide();
		}
	}
}
