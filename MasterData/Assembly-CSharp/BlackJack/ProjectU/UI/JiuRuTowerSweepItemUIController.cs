using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class JiuRuTowerSweepItemUIController : UIControllerBase
{
	public CommonItemIconUIController m_itemCtrl;

	[AutoBind("./DetailGroup/RaidButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_buttonCtrl;

	[AutoBind("./DetailGroup/RaidButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_sweepButton;

	[AutoBind("./DetailGroup/DescText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_descText;

	[AutoBind("./DetailGroup/IconDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemContent;

	[AutoBind("./DetailGroup/EnergyCostGroup/CostValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_energyCost;

	public int ItemId { get; set; }

	public event Action<UIControllerBase> EventOnSweepItemClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		GameObject gameObject = GameObjectInstanteUtil.Instantiate(AssetUtility.GetAsset<GameObject>(ConstDefine.m_bagItemResPath), m_itemContent.transform);
		PrefabControllerCreater.CreateAllControllers(gameObject);
		m_itemCtrl = gameObject.GetComponent<CommonItemIconUIController>();
	}

	public void Init()
	{
		m_sweepButton.AddClickListener(OnItemSweepButtonClick);
		m_itemCtrl.RegisterDefaultItemClick();
	}

	public void UpdateItem(int _1, ItemInfo _1, List<int> _1)
	{
		ItemId = _1.ItemId;
		bool flag = _1 >= _1.get_Item(0);
		int num = int.MaxValue;
		foreach (int item in _1)
		{
			if (item > _1)
			{
				num = item;
				break;
			}
		}
		if (flag)
		{
			m_itemCtrl.SetItemInfo(_1);
			m_itemCtrl.ShowNorState();
			if (num == int.MaxValue)
			{
				m_descText.text = ConfigDataUtils._0024KGb(StringTableId.StringTableId_JiuRuTowerSweepMaxEfficiencyTip);
			}
			else
			{
				m_descText.text = string.Format(ConfigDataUtils._0024KGb(StringTableId.StringTableId_JiuRuTowerSweepIncreaseTip), num);
			}
		}
		else
		{
			m_itemCtrl.SetItemInfo(_1, _1: false);
			m_itemCtrl.ShowLockState();
			m_descText.text = string.Format(ConfigDataUtils._0024KGb(StringTableId.StringTableId_JiuRuTowerSweepUnlockTip), num);
		}
		m_buttonCtrl.SetToUIStateExtra(flag ? "Normal" : "Gray");
		m_energyCost.text = ConfigDataUtils._0024mGb(ConfigableConstId.ConfigableConstId_JiuruTowerSweepEnergyCost).ToString();
	}

	private void OnItemSweepButtonClick()
	{
		if (EventOnSweepItemClick != null)
		{
			EventOnSweepItemClick(this);
		}
	}
}
