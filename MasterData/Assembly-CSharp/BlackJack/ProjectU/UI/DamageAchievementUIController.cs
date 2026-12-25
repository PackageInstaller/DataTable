using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class DamageAchievementUIController : UIControllerBase
{
	private readonly UIItemList<DamageAchievementItemUIController> m_achievementItems = new UIItemList<DamageAchievementItemUIController>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, true)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./CloseButton", AutoBindAttribute.InitState.NotInit, true)]
	public Button m_closeButton;

	[AutoBind("./DamagePanel/TitleGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_damagePanelState;

	[AutoBind("./DamagePanel/TitleGroup/LiShi", AutoBindAttribute.InitState.NotInit, true)]
	public GameObject m_lishiTag;

	[AutoBind("./DamagePanel/TitleGroup/NumText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_maxDamageNum;

	[AutoBind("./DamagePanel/TitleGroup/LevelGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_maxDamageLevelState;

	[AutoBind("./DamagePanel/ScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollRect m_damageScroll;

	[AutoBind("./DamagePanel/ScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemPool;

	[AutoBind("./DamagePanel/ScrollView/Viewport/Content/ItemGroup1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemProto;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_achievementItems.Create(m_itemPool, m_itemPool.transform, m_itemProto, 5);
	}

	public override void Clear()
	{
		base.Clear();
	}

	public void ShowSixXuanXuPanel(int p1)
	{
		gameObject.SetActiveSafely(p2: true);
		FillSixXuanXuData(p1);
	}

	public void ClosePanel()
	{
		gameObject.SetActiveSafely(p2: false);
	}

	public UIProcess GetShowOrCloseUIProcess(bool p1)
	{
		if (m_stateCtrl != null)
		{
			return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_stateCtrl, p1 ? "Show" : "Close", p3: false, p4: true));
		}
		return UIProcessFactory.CreateExecutorProcess(UIProcess.ProcessExecMode.Serial, (Action<bool> action) =>
		{
			gameObject.SetActiveSafely(p1);
			action(obj: true);
		});
	}

	public void FillSixXuanXuData(int p1)
	{
		FillItems(DamageAchievementDataParser.BuildSixXuanXuData(p1));
	}

	public void FillItems(IDamageAchievementData p1)
	{
		m_achievementItems.ClearItem();
		if (p1 == null)
		{
			ClearHeader();
			return;
		}
		if (!string.IsNullOrEmpty(p1.PanelStateName))
		{
			m_damagePanelState.SetToUIStateExtra(p1.PanelStateName, p2: true);
		}
		m_lishiTag.SetActiveSafely(p1.ShowHistoryTag);
		m_maxDamageNum.SetTextSafely(p1.TopDamageText);
		UpdateTopLevelState(p1);
		UpdateItemList(p1.ItemDataList);
		m_damageScroll.verticalNormalizedPosition = p1.ScrollNormalizedPosition;
	}

	private void ClearHeader()
	{
		m_lishiTag.SetActiveSafely(p2: false);
		m_maxDamageNum.SetTextSafely(string.Empty);
		m_maxDamageLevelState.SetActiveSafely(p2: false);
		m_damageScroll.verticalNormalizedPosition = 0f;
	}

	private void UpdateTopLevelState(IDamageAchievementData p1)
	{
		bool flag = p1.ShowTopLevelState && !string.IsNullOrEmpty(p1.TopLevelStateName);
		m_maxDamageLevelState.SetActiveSafely(flag);
		if (flag)
		{
			m_maxDamageLevelState.SetToUIStateExtra(p1.TopLevelStateName, p2: true);
		}
	}

	private void UpdateItemList(IList<IDamageAchievementItemData> p1)
	{
		if (p1 == null)
		{
			return;
		}
		foreach (IDamageAchievementItemData item in p1)
		{
			if (item != null)
			{
				DamageAchievementItemUIController damageAchievementItemUIController = m_achievementItems.CreateItem();
				if (damageAchievementItemUIController != null)
				{
					damageAchievementItemUIController.UpdateView(item);
				}
			}
		}
	}
}
