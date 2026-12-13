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

public class BotGameBattleDamageRewardGotUIController : UIControllerBase
{
	public Action ActionOnQuitBtnClick;

	private BotGameDamageAchievementController m_damageAchievementCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainState;

	[AutoBind("./BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_quitBtn;

	[AutoBind("./DamagePanel", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_damagePanelGo;

	[AutoBind("./Detail/CharImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_headIcon;

	[AutoBind("./Detail/CharImage/HeadFrameDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_headframeDummy;

	[AutoBind("./Detail/NameTagDunmmy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_nameTagDummy;

	[AutoBind("./Detail/NameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_playerName;

	[AutoBind("./Detail/LevelImage/LevelText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_level;

	[AutoBind("./Detail/NumState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_rankState;

	[AutoBind("./Detail/NumState/Num", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_rankNum;

	[AutoBind("./Detail/NumState/NumSelf", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_selfRankNum;

	[AutoBind("./Detail/Force/ForceNum", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_botNum;

	[AutoBind("./Detail/Force", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_botTag;

	[AutoBind("./Tip/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_tip;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_damageAchievementCtrl = GameObjectUtility.AddControllerToGameObject<BotGameDamageAchievementController>(m_damagePanelGo);
		m_quitBtn.AddClickListener(() =>
		{
			ActionOnQuitBtnClick?.Invoke();
		});
	}

	public void ShowUI(List<BotBattleRewardInfo> _1, long _1 = 0L, UserSummary _1 = null, long _1 = 0L, long _1 = 0L, bool _1 = false)
	{
		m_mainState.SetToUIStateExtra("Show");
		m_damageAchievementCtrl.FillItems(_1, _1);
		m_tip.SetTextSafely(_1 ? StringTableId.StringTableId_BotGameDamageRewardTip2.GetString() : StringTableId.StringTableId_BotGameDamageRewardTip1.GetString());
		if (_1 != null)
		{
			UIUtility.SetPlayerHead(_1, m_headIcon, null, m_headframeDummy.transform, _1: false);
			UIUtility.SetPlayerNameplate(m_nameTagDummy.transform, _1.EquipTitleId);
			m_playerName.SetTextSafely(_1.Name);
			m_level.SetTextSafely(_1.Level);
			m_rankNum.SetTextSafely(_1.ToString());
			m_selfRankNum.SetTextSafely(_1.ToString());
			m_botNum.SetTextSafely(_1.ToString());
			m_botTag.SetActiveSafely(_1 > 0);
			m_rankState.SetToUIStateExtra(_1 switch
			{
				3L => "three", 
				2L => "two", 
				1L => "one", 
				0L => "selfnothing", 
				_ => _1 ? "NumSelf" : "Num", 
			});
		}
		else
		{
			Debug.LogError("BotGameBattleDamageRewardGotUIController userSummary is null");
		}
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
