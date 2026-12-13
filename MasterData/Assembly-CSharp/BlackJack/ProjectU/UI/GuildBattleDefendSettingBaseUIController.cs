using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using MarchingBytes;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class GuildBattleDefendSettingBaseUIController : UIControllerBase
{
	protected bool m_isInit;

	protected int m_selectIndex;

	protected List<GuildBattleDefFormationSimpleInfo> m_formationInfoList;

	protected const string DefendItemPoolName = "GuildBattleDefendSettingItem";

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateController;

	[AutoBind("./Detail/Prefab/InfoGroup1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemObj;

	[AutoBind("./Detail/CenterScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public EasyObjectPool m_easyObjectPool;

	[AutoBind("./Detail/CenterScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public LoopVerticalScrollRect m_scrollRect;

	[AutoBind("./BlackImage", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backBGButton;

	public int SelectIndex => m_selectIndex;

	protected virtual Text DefendCountText => null;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_itemObj.SetActiveSafely(_1: false);
		GameObjectUtility.AddControllerToGameObject<ScrollItemBaseUIController>(m_itemObj);
		GameObjectUtility.AddControllerToGameObject<GuildBattleDefendSettingItemUIController>(m_itemObj);
		m_easyObjectPool.GetPoolInfoByName("GuildBattleDefendSettingItem").prefab = m_itemObj;
		m_easyObjectPool.EventOnPoolObjectCreated += OnPoolObjectCreated;
		m_easyObjectPool.CreatePools();
	}

	protected virtual void OnPoolObjectCreated(string _1, GameObject _1)
	{
		if (!("GuildBattleDefendSettingItem" != _1))
		{
			GuildBattleDefendSettingItemUIController component = _1.GetComponent<GuildBattleDefendSettingItemUIController>();
			component.Init();
			component.RegisterItemNeedFillEvent(OnRewardItemFill);
			component.EventOnSelectButtonClick += OnSelectButtonClick;
		}
	}

	public virtual UIProcess GetShowOrCloseUIProcess(bool _1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateController, _1 ? "Show" : "Close"));
	}

	public void SetPanelClose()
	{
		m_mainStateController.SetToUIStateExtra("Close", true);
	}

	public virtual void UpdatePanel(List<GuildBattleDefFormationSimpleInfo> _1, bool _1)
	{
		m_formationInfoList = _1;
		GuildBattleAttackIndexInfo guildBattleAttackIndexInfo = GuildBattleUtil.GetGuildBattleAttackIndexInfo(0uL);
		int num = 0;
		foreach (GuildBattleDefFormationSimpleInfo formationInfo in m_formationInfoList)
		{
			if (formationInfo != null && (guildBattleAttackIndexInfo == null || guildBattleAttackIndexInfo.AttackIdx <= formationInfo.Index))
			{
				num++;
			}
		}
		if (DefendCountText != null)
		{
			DefendCountText.text = $"{num}/{m_formationInfoList.Count}";
		}
		RefreshScrollView(_1);
	}

	private void RefreshScrollView(bool _1 = true)
	{
		int startItemIndex = m_scrollRect.StartItemIndex;
		m_scrollRect.totalCount = m_formationInfoList.Count;
		m_scrollRect.RefillCells(_1 ? GetStartIndex() : startItemIndex, _1);
	}

	private void RefreshSelectedState()
	{
		GuildBattleDefendSettingItemUIController[] componentsInChildren = m_scrollRect.content.GetComponentsInChildren<GuildBattleDefendSettingItemUIController>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].RefreshItem(m_selectIndex, _1: false);
		}
	}

	protected virtual int GetStartIndex()
	{
		int num = -1;
		int num2 = -1;
		for (int i = 0; i < m_formationInfoList.Count; i++)
		{
			if (m_formationInfoList.get_Item(i) == null)
			{
				if (num < 0)
				{
					num = i;
				}
			}
			else if (m_formationInfoList.get_Item(i).DeployerSummary.UserId == GameStaticVar.gamePlayer._0024PeD() && num2 < 0)
			{
				num2 = i;
			}
		}
		if (num2 >= 0)
		{
			m_selectIndex = num2;
			return num2;
		}
		if (num >= 0)
		{
			m_selectIndex = num;
			return num;
		}
		m_selectIndex = 0;
		return 0;
	}

	protected virtual void OnRewardItemFill(UIControllerBase _1)
	{
		GuildBattleDefendSettingItemUIController guildBattleDefendSettingItemUIController = _1 as GuildBattleDefendSettingItemUIController;
		if (!(guildBattleDefendSettingItemUIController == null) && m_formationInfoList.Count > guildBattleDefendSettingItemUIController.Index)
		{
			guildBattleDefendSettingItemUIController.UpdateItem(m_formationInfoList.get_Item(guildBattleDefendSettingItemUIController.Index), false, m_selectIndex == guildBattleDefendSettingItemUIController.Index, true, true);
		}
	}

	protected void OnSelectButtonClick(int _1)
	{
		if (_1 != m_selectIndex)
		{
			m_selectIndex = _1;
			RefreshSelectedState();
		}
	}
}
