using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class BotGameBattleDamageRewardPreviewUIController : UIControllerBase
{
	public Action ActionOnQuitBtnClick;

	public Action ActionOnDetailBtnClick;

	private BotGameDamageAchievementController m_damageAchievementCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainState;

	[AutoBind("./BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_quitBtn;

	[AutoBind("./DamagePanel", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_damagePanelGo;

	[AutoBind("./ConfirmButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_jumpBtn;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_damageAchievementCtrl = GameObjectUtility.AddControllerToGameObject<BotGameDamageAchievementController>(m_damagePanelGo);
		m_quitBtn.AddClickListener(() =>
		{
			ActionOnQuitBtnClick?.Invoke();
		});
		m_jumpBtn.AddClickListener(() =>
		{
			ActionOnDetailBtnClick?.Invoke();
		});
	}

	public void ShowUI(List<BotBattleRewardInfo> _1, long _1 = 0L)
	{
		m_damageAchievementCtrl.FillItems(_1, _1);
		m_mainState.SetToUIStateExtra("Show");
	}

	public void Close(Action _1 = null)
	{
		m_mainState.SetToUIStateExtra("Close", _1: false, _1: true, (bool flag) =>
		{
			if (flag)
			{
				_1?.Invoke();
			}
		});
	}
}
