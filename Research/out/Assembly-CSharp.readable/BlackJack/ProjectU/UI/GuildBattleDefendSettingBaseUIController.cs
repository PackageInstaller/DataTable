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
		m_itemObj.SetActiveSafely(p2: false);
		GameObjectUtility.AddControllerToGameObject<ScrollItemBaseUIController>(m_itemObj);
		GameObjectUtility.AddControllerToGameObject<GuildBattleDefendSettingItemUIController>(m_itemObj);
		m_easyObjectPool.GetPoolInfoByName("GuildBattleDefendSettingItem").prefab = m_itemObj;
		m_easyObjectPool.EventOnPoolObjectCreated += OnPoolObjectCreated;
		m_easyObjectPool.CreatePools();
	}

	protected virtual void OnPoolObjectCreated(string p1, GameObject p2)
	{
		if (!("GuildBattleDefendSettingItem" != p1))
		{
			GuildBattleDefendSettingItemUIController component = p2.GetComponent<GuildBattleDefendSettingItemUIController>();
			component.Init();
			component.RegisterItemNeedFillEvent(OnRewardItemFill);
			component.EventOnSelectButtonClick += OnSelectButtonClick;
		}
	}

	public virtual UIProcess GetShowOrCloseUIProcess(bool p1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateController, p1 ? "Show" : "Close"));
	}

	public void SetPanelClose()
	{
		m_mainStateController.SetToUIStateExtra("Close", p2: true);
	}

	public virtual void UpdatePanel(List<GuildBattleDefFormationSimpleInfo> p1, bool p2)
	{
		m_formationInfoList = p1;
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
		RefreshScrollView(p2);
	}

	private void RefreshScrollView(bool p1 = true)
	{
		int startItemIndex = m_scrollRect.StartItemIndex;
		m_scrollRect.totalCount = m_formationInfoList.Count;
		m_scrollRect.RefillCells(p1 ? GetStartIndex() : startItemIndex, p1);
	}

	private void RefreshSelectedState()
	{
		GuildBattleDefendSettingItemUIController[] componentsInChildren = m_scrollRect.content.GetComponentsInChildren<GuildBattleDefendSettingItemUIController>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].RefreshItem(m_selectIndex, p2: false);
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
			else if (m_formationInfoList.get_Item(i).DeployerSummary.UserId == GameStaticVar.gamePlayer._0024qkD() && num2 < 0)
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

	protected virtual void OnRewardItemFill(UIControllerBase p1)
	{
		GuildBattleDefendSettingItemUIController guildBattleDefendSettingItemUIController = p1 as GuildBattleDefendSettingItemUIController;
		if (!(guildBattleDefendSettingItemUIController == null) && m_formationInfoList.Count > guildBattleDefendSettingItemUIController.Index)
		{
			guildBattleDefendSettingItemUIController.UpdateItem(m_formationInfoList.get_Item(guildBattleDefendSettingItemUIController.Index), p2: false, m_selectIndex == guildBattleDefendSettingItemUIController.Index, p4: true);
		}
	}

	protected void OnSelectButtonClick(int p1)
	{
		if (p1 != m_selectIndex)
		{
			m_selectIndex = p1;
			RefreshSelectedState();
		}
	}
}
