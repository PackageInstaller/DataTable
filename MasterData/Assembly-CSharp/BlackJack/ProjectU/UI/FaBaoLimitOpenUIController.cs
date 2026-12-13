using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class FaBaoLimitOpenUIController : UIControllerBase
{
	public bool m_isNeedClose;

	public DateTime m_lastTickTime;

	public GameObjectPool<FaBaoLimitOpenTimeItemUI> m_activityPool;

	[AutoBind("./BGButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_bGButton;

	[AutoBind("./Detail/BGImages/BGImage/BGImage1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_contnt;

	[AutoBind("./Detail/BGImages/BGImage/BGImage1/TrxtGroup", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_textGroup;

	public const string m_resPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/MagicWeaponPrefab_ABS/LimitedTimeUIPrefab.prefab";

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_activityPool = new GameObjectPool<FaBaoLimitOpenTimeItemUI>();
		m_activityPool.Setup(m_textGroup, m_contnt);
	}

	public void RefreshUI()
	{
		m_isNeedClose = false;
		RefreshInternal();
	}

	public void TickTime()
	{
		if (GameStaticVar.playerContext.GetCurrServerTime().Second != m_lastTickTime.Second)
		{
			RefreshInternal();
		}
	}

	private void RefreshInternal()
	{
		m_activityPool.Deactive();
		DateTime dateTime = (m_lastTickTime = GameStaticVar.playerContext.GetCurrServerTime());
		IEnumerable<FaBaoModeLimitOpenInfo> enumerable = GameStaticVar.gamePlayer._0024fSD();
		foreach (FaBaoModeLimitOpenInfo item in enumerable)
		{
			if (item != null && item._0024cHb(dateTime))
			{
				m_activityPool.Allocate().RefreshUI(item);
			}
		}
		m_isNeedClose = !enumerable.Any();
	}
}
