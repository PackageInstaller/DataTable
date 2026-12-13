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

	public void ShowSixXuanXuPanel(int _1)
	{
		gameObject.SetActiveSafely(_1: true);
		FillSixXuanXuData(_1);
	}

	public void ClosePanel()
	{
		gameObject.SetActiveSafely(_1: false);
	}

	public UIProcess GetShowOrCloseUIProcess(bool _1)
	{
		if (m_stateCtrl != null)
		{
			return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_stateCtrl, _1 ? "Show" : "Close", false, true));
		}
		return UIProcessFactory.CreateExecutorProcess(UIProcess.ProcessExecMode.Serial, (Action<bool> action) =>
		{
			gameObject.SetActiveSafely(_1);
			action(obj: true);
		});
	}

	public void FillSixXuanXuData(int _1)
	{
		FillItems(DamageAchievementDataParser.BuildSixXuanXuData(_1));
	}

	public void FillItems(IDamageAchievementData _1)
	{
		m_achievementItems.ClearItem();
		if (_1 == null)
		{
			ClearHeader();
			return;
		}
		if (!string.IsNullOrEmpty(_1.PanelStateName))
		{
			m_damagePanelState.SetToUIStateExtra(_1.PanelStateName, true);
		}
		m_lishiTag.SetActiveSafely(_1.ShowHistoryTag);
		m_maxDamageNum.SetTextSafely(_1.TopDamageText);
		UpdateTopLevelState(_1);
		UpdateItemList(_1.ItemDataList);
		m_damageScroll.verticalNormalizedPosition = _1.ScrollNormalizedPosition;
	}

	private void ClearHeader()
	{
		m_lishiTag.SetActiveSafely(_1: false);
		m_maxDamageNum.SetTextSafely(string.Empty);
		m_maxDamageLevelState.SetActiveSafely(_1: false);
		m_damageScroll.verticalNormalizedPosition = 0f;
	}

	private void UpdateTopLevelState(IDamageAchievementData _1)
	{
		bool flag = _1.ShowTopLevelState && !string.IsNullOrEmpty(_1.TopLevelStateName);
		m_maxDamageLevelState.SetActiveSafely(flag);
		if (flag)
		{
			m_maxDamageLevelState.SetToUIStateExtra(_1.TopLevelStateName, true);
		}
	}

	private void UpdateItemList(IList<IDamageAchievementItemData> _1)
	{
		if (_1 == null)
		{
			return;
		}
		foreach (IDamageAchievementItemData item in _1)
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
