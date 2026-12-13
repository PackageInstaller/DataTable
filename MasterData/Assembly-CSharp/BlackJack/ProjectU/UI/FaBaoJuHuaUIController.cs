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

public class FaBaoJuHuaUIController : UIControllerBase
{
	public Action<FaBaoActor, ConfigDataFaBaoForgeSlotInfo> EventOnLingJiSlotClick;

	public Action<FaBaoActor> EventOnJuHuaBtnClick;

	private int m_fabaoMaxLevel;

	private FaBaoActor m_faBaoActor;

	private List<ConfigDataFaBaoForgeSlotInfo> m_lingJiDatas = new List<ConfigDataFaBaoForgeSlotInfo>(6);

	private List<FaBaoJuHuaLingJiUIController> m_lingJiCtrls = new List<FaBaoJuHuaLingJiUIController>(6);

	[AutoBind("./Button/ItemBig", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_juHuaBtn;

	[AutoBind("./Button/ItemBig", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_juHuaBtnStateCtrl;

	[AutoBind("./ItemGroup/Dummy1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemDummy1;

	[AutoBind("./ItemGroup/Dummy2", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemDummy2;

	[AutoBind("./ItemGroup/Dummy3", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemDummy3;

	[AutoBind("./ItemGroup/Dummy4", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemDummy4;

	[AutoBind("./ItemGroup/Dummy5", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemDummy5;

	[AutoBind("./ItemGroup/Dummy6", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemDummy6;

	[AutoBind("./ItemGroup/Dummy1/ItemHua", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_lingJiPrefab;

	[AutoBind("./Button/ItemBig/EmptyGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_lvCondGroup;

	[AutoBind("./Button/ItemBig/EmptyGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_lvCondText;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_lingJiCtrls.Clear();
		m_lingJiCtrls.Add(CreateLingJi(m_itemDummy1));
		m_lingJiCtrls.Add(CreateLingJi(m_itemDummy2));
		m_lingJiCtrls.Add(CreateLingJi(m_itemDummy3));
		m_lingJiCtrls.Add(CreateLingJi(m_itemDummy4));
		m_lingJiCtrls.Add(CreateLingJi(m_itemDummy5));
		m_lingJiCtrls.Add(CreateLingJi(m_itemDummy6));
		m_lingJiPrefab.SetActiveSafely(_1: false);
		SetButtonClickListener("m_juHuaBtn", OnJuHuaBtnClick);
	}

	public override void Clear()
	{
		base.Clear();
		EventOnLingJiSlotClick = null;
		EventOnJuHuaBtnClick = null;
		m_faBaoActor = null;
		m_lingJiDatas.Clear();
		for (int i = 0; i < m_lingJiCtrls.Count; i++)
		{
			if (m_lingJiCtrls.get_Item(i) != null)
			{
				m_lingJiCtrls.get_Item(i).Clear();
			}
		}
	}

	public void RefreshView(FaBaoActor _1)
	{
		m_faBaoActor = _1;
		UpdateData();
		RefreshLingJi();
		RefreshJuHuaBtn();
	}

	public void PlayLingJiActiveAnim(int _1, int _1)
	{
		if (m_faBaoActor == null || _1 != m_faBaoActor._0024vjC())
		{
			return;
		}
		for (int i = 0; i < m_lingJiCtrls.Count && i < m_lingJiDatas.Count; i++)
		{
			if (m_lingJiCtrls.get_Item(i).forgeCfg != null && m_lingJiCtrls.get_Item(i).forgeCfg.ID == _1)
			{
				m_lingJiCtrls.get_Item(i).m_rootStateCtrl.SetToUIStateExtra("Active");
				break;
			}
		}
	}

	private void RefreshLingJi()
	{
		for (int i = 0; i < m_lingJiCtrls.Count; i++)
		{
			m_lingJiCtrls.get_Item(i).SetActiveSafely(i < m_lingJiDatas.Count);
			if (i < m_lingJiDatas.Count)
			{
				m_lingJiCtrls.get_Item(i).Refresh(m_faBaoActor, m_lingJiDatas.get_Item(i));
			}
		}
	}

	private void RefreshJuHuaBtn()
	{
		bool flag = m_faBaoActor != null && m_faBaoActor._0024VjC() < m_fabaoMaxLevel;
		bool flag2 = flag && m_faBaoActor._0024Xrb();
		m_juHuaBtn.SetActiveSafely(flag);
		m_lvCondGroup.SetActiveSafely(_1: false);
		if (!flag)
		{
			return;
		}
		m_juHuaBtnStateCtrl.SetToUIStateExtra(flag2 ? "Normal" : "Gray", false, false);
		ConfigDataFaBaoLevelInfo faBaoLevelConfig = FaBaoUtility.GetFaBaoLevelConfig(m_faBaoActor._0024vjC(), m_faBaoActor._0024VjC());
		if (faBaoLevelConfig != null)
		{
			int  = 0;
			FaBaoCondInfo _2 = null;
			if (!FaBaoUtility.IsFaBaoCondMatch(m_faBaoActor, faBaoLevelConfig.ForgeUnlockCondInfoList, FaBaoConditionType.FaBaoConditionType_PlayerLevel, out , out _2) && _2 != null)
			{
				m_juHuaBtnStateCtrl.SetToUIStateExtra("Lock", false, false);
				m_lvCondGroup.SetActiveSafely(_1: true);
				string format = ConfigDataUtils._0024KGb(StringTableId.StringTableId_HuanShouTip3);
				m_lvCondText.text = string.Format(format, _2.P1);
			}
		}
	}

	private void OnEventLingJiClick(FaBaoJuHuaLingJiUIController _1)
	{
		if (EventOnLingJiSlotClick != null)
		{
			EventOnLingJiSlotClick(m_faBaoActor, _1.forgeCfg);
		}
	}

	private void OnJuHuaBtnClick(UIControllerBase _1)
	{
		ConfigDataFaBaoLevelInfo faBaoLevelConfig = FaBaoUtility.GetFaBaoLevelConfig(m_faBaoActor._0024vjC(), m_faBaoActor._0024VjC());
		int _2 = 0;
		FaBaoCondInfo _3 = null;
		if (faBaoLevelConfig != null && !FaBaoUtility.IsFaBaoCondMatch(m_faBaoActor, faBaoLevelConfig.ForgeUnlockCondInfoList, FaBaoConditionType.FaBaoConditionType_PlayerLevel, out _2, out _3) && _3 != null)
		{
			TipWindowUITask.ShowTipWindow(string.Format(ConfigDataUtils._0024KGb(StringTableId.StringTableId_HuanShouTip3), _3.P1));
		}
		else if (EventOnJuHuaBtnClick != null)
		{
			EventOnJuHuaBtnClick(m_faBaoActor);
		}
	}

	private FaBaoJuHuaLingJiUIController CreateLingJi(GameObject _1)
	{
		FaBaoJuHuaLingJiUIController faBaoJuHuaLingJiUIController = GameObjectUtility.AddControllerToGameObject<FaBaoJuHuaLingJiUIController>(GameObjectInstanteUtil.Instantiate(m_lingJiPrefab, _1.transform));
		faBaoJuHuaLingJiUIController.EventOnClick = (Action<FaBaoJuHuaLingJiUIController>)Delegate.Combine(faBaoJuHuaLingJiUIController.EventOnClick, new Action<FaBaoJuHuaLingJiUIController>(OnEventLingJiClick));
		return faBaoJuHuaLingJiUIController;
	}

	private void UpdateData()
	{
		m_fabaoMaxLevel = 1;
		m_lingJiDatas.Clear();
		if (m_faBaoActor == null)
		{
			return;
		}
		int num = m_faBaoActor._0024vjC();
		ConfigDataFaBaoLevelInfo faBaoLevelConfig = FaBaoUtility.GetFaBaoLevelConfig(num, m_faBaoActor._0024VjC());
		if (faBaoLevelConfig != null)
		{
			for (int i = 0; i < faBaoLevelConfig.SlotInfos.Count; i++)
			{
				ConfigDataFaBaoForgeSlotInfo configDataFaBaoForgeSlotInfo = ConfigDataLoader.Instance.GetConfigDataFaBaoForgeSlotInfo(faBaoLevelConfig.SlotInfos.get_Item(i));
				m_lingJiDatas.Add(configDataFaBaoForgeSlotInfo);
			}
		}
		m_lingJiDatas.Sort(OnSweepItemSort);
		foreach (KeyValuePair<int, ConfigDataFaBaoLevelInfo> item in ConfigDataLoader.Instance.GetAllConfigDataFaBaoLevelInfo())
		{
			if (item.Value.FaBaoId == num && item.Value.Level > m_fabaoMaxLevel)
			{
				m_fabaoMaxLevel = item.Value.Level;
			}
		}
	}

	private int OnSweepItemSort(ConfigDataFaBaoForgeSlotInfo _1, ConfigDataFaBaoForgeSlotInfo _1)
	{
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(_1.ActiveNeedItems.get_Item(0).ItemId);
		ConfigDataItemInfo configDataItemInfo2 = ConfigDataLoader.Instance.GetConfigDataItemInfo(_1.ActiveNeedItems.get_Item(0).ItemId);
		if (configDataItemInfo != null && configDataItemInfo2 != null && configDataItemInfo.RewardSortIndex != configDataItemInfo2.RewardSortIndex)
		{
			return configDataItemInfo2.RewardSortIndex - configDataItemInfo.RewardSortIndex;
		}
		return _1.ActiveNeedItems.get_Item(0).ItemId - _1.ActiveNeedItems.get_Item(0).ItemId;
	}

	private bool IsMaterialsOk(List<ItemInfo> _1)
	{
		if (_1 == null || _1.Count == 0)
		{
			return true;
		}
		for (int i = 0; i < _1.Count; i++)
		{
			if (BagUtilty.GetItemNum(_1.get_Item(i).ItemId, _1.get_Item(i).ItemType) < _1.get_Item(i).Count)
			{
				return false;
			}
		}
		return true;
	}

	private bool IsShowJuHuaBtn()
	{
		if (m_faBaoActor != null && m_faBaoActor._0024VjC() < m_fabaoMaxLevel)
		{
			return m_faBaoActor._0024Xrb();
		}
		return false;
	}
}
