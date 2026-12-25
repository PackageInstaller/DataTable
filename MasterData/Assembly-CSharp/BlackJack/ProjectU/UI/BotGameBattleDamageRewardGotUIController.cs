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

	public void ShowUI(List<BotBattleRewardInfo> p1, long p2 = 0L, UserSummary p3 = null, long p4 = 0L, long p5 = 0L, bool p6 = false)
	{
		m_mainState.SetToUIStateExtra("Show");
		m_damageAchievementCtrl.FillItems(p1, p2);
		m_tip.SetTextSafely(p6 ? StringTableId.StringTableId_BotGameDamageRewardTip2.GetString() : StringTableId.StringTableId_BotGameDamageRewardTip1.GetString());
		if (p3 != null)
		{
			UIUtility.SetPlayerHead(p3, m_headIcon, null, m_headframeDummy.transform, p5: false);
			UIUtility.SetPlayerNameplate(m_nameTagDummy.transform, p3.EquipTitleId);
			m_playerName.SetTextSafely(p3.Name);
			m_level.SetTextSafely(p3.Level);
			m_rankNum.SetTextSafely(p4.ToString());
			m_selfRankNum.SetTextSafely(p4.ToString());
			m_botNum.SetTextSafely(p5.ToString());
			m_botTag.SetActiveSafely(p5 > 0);
			m_rankState.SetToUIStateExtra(p4 switch
			{
				3L => "three", 
				2L => "two", 
				1L => "one", 
				0L => "selfnothing", 
				_ => p6 ? "NumSelf" : "Num", 
			});
		}
		else
		{
			Debug.LogError("BotGameBattleDamageRewardGotUIController userSummary is null");
		}
	}

	public void Close(Action p1 = null)
	{
		m_mainState.SetToUIStateExtra("Close", p2: false, p3: true, (bool flag) =>
		{
			if (flag)
			{
				p1?.Invoke();
			}
		});
	}
}
