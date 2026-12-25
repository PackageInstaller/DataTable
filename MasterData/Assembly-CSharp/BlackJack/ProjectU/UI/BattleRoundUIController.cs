using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Tick;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class BattleRoundUIController : UIControllerBase
{
	private Action m_endAction;

	[AutoBind("./CampStartRoot", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_campRoundUIState;

	[AutoBind("./CampStartRoot/MyRoundNum", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_roundNumText;

	[AutoBind("./RoundBeginRoot", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_commonRoundBeginUIState;

	[AutoBind("./RoundBeginRoot/FontGroup/RoundText", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_roundText;

	[AutoBind("./TeamStartRoot", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_teamActionUIState;

	[AutoBind("./TeamStartRoot/ShowCtrl", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_teamActionShowUIState;

	[AutoBind("./TeamStartRoot/TextGroup/NameGroup/NumImage", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_teamNumUIState;

	[AutoBind("./TeamStartRoot/TextGroup/NameGroup/Name/NameText", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_nameText;

	[AutoBind("./TeamStartRoot/HeadImage", AutoBindAttribute.InitState.NotInit, false)]
	protected Image m_headImage;

	private BattleRuleType BattleRule => Singleton<BattleManager>.Instance.mainBattle._0024ied().BattleRule;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		Singleton<EventManager>.Instance._0024yob<BattleCamp, bool, bool, Action>(EventID.BattleMessage_CampActionStarting, EventOnCampActionStarting);
		Singleton<EventManager>.Instance._0024Xob<BattleTeamBase, bool, Action>(EventID.BattleEvent_BattleTeamActiving, BattleTeamActiving);
		gameObject.SetActiveSafely(p2: false);
		m_campRoundUIState.SetActiveSafely(p2: false);
		m_commonRoundBeginUIState.SetActiveSafely(p2: false);
		m_teamActionUIState.SetActiveSafely(p2: false);
	}

	public override void Clear()
	{
		base.Clear();
		Singleton<EventManager>.Instance._0024AOb<BattleCamp, bool, bool, Action>(EventID.BattleMessage_CampActionStarting, EventOnCampActionStarting);
		Singleton<EventManager>.Instance._0024aOb<BattleTeamBase, bool, Action>(EventID.BattleEvent_BattleTeamActiving, BattleTeamActiving);
	}

	private void EventOnCampActionStarting(BattleCamp p1, bool p2, bool p3, Action p4)
	{
		m_endAction = p4;
		if (p2)
		{
			if (BattleRule == BattleRuleType.BattleRuleType_Rotation)
			{
				if (p3)
				{
					Debug.Log($"[BattleAction] 第{BattleStaticVar.curTurnNum}回合开始");
					gameObject.SetActiveSafely(p2: true);
					m_commonRoundBeginUIState.SetActiveSafely(p2: true);
					m_roundText.text = string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_BattleTurn), (BattleStaticVar.curTurnNum > 30) ? BattleStaticVar.curTurnNum.ToString() : UIUtility.GetSingleChineseNumber(BattleStaticVar.curTurnNum));
					m_commonRoundBeginUIState.SetToUIStateExtra("Show", p2: false, p3: true, (bool flag2) =>
					{
						EndCallBack();
					});
				}
				else
				{
					EndCallBack();
				}
			}
			else
			{
				gameObject.SetActiveSafely(p2: true);
				m_campRoundUIState.SetActiveSafely(p2: true);
				m_roundNumText.text = string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_BattleTurn), (BattleStaticVar.curTurnNum > 30) ? BattleStaticVar.curTurnNum.ToString() : UIUtility.GetSingleChineseNumber(BattleStaticVar.curTurnNum));
				bool flag = TeamUtility.IsTeamCamp(TeamUtility.GetHostTeamType(), p1);
				AudioPlayUtility.PlaySoundIndependently(flag ? "UI_Combat_YangZhiZhenLogo_Show" : "UI_Combat_YinZhiZhenLogo_Show");
				m_campRoundUIState.SetToUIStateExtra(flag ? "MyRound" : "EnemyRound", p2: false, p3: true, (bool flag2) =>
				{
					EndCallBack();
				});
				Debug.Log(string.Format("[BattleAction] 第{0}回合{1}阵营开始", BattleStaticVar.curTurnNum, flag ? "友方" : "敌方"));
			}
		}
		else
		{
			EndCallBack();
		}
	}

	private void BattleTeamActiving(BattleTeamBase p1, bool p2, Action p3)
	{
		if (p2)
		{
			p3?.Invoke();
			return;
		}
		m_endAction = p3;
		if (BattleRule == BattleRuleType.BattleRuleType_Rotation || BattleHelper._0024Uvb() || (BattleStaticVar.isTeamUpMode && p1._0024ciA() == BattleStaticVar.hostTeamCamp))
		{
			gameObject.SetActiveSafely(p2: true);
			m_teamActionUIState.SetActiveSafely(p2: true);
			bool flag = true;
			ControllerId controllerId = p1._0024CiA();
			FormationPlayerInfo formationPlayerInfo = Singleton<BattleManager>.Instance.mainBattle._0024vyC(controllerId);
			if (formationPlayerInfo != null)
			{
				if (BattleStaticVar.battleType == BattleType.BattleType_GuildBattlePveHero || BattleStaticVar.battleType == BattleType.BattleType_GuildBattlePveMonster)
				{
					if (TeamUtility.IsHostTeam(p1))
					{
						m_nameText.text = formationPlayerInfo.Name;
						m_headImage.sprite = AssetUtility.GetSprite(UIUtility.GetHeadIconNameByHeadIcon(formationPlayerInfo.HeadIcon, formationPlayerInfo.BattleShowIcon));
					}
				}
				else
				{
					flag = false;
					m_nameText.text = formationPlayerInfo.Name;
					m_headImage.sprite = AssetUtility.GetSprite(UIUtility.GetHeadIconNameByHeadIcon(formationPlayerInfo.HeadIcon, formationPlayerInfo.BattleShowIcon));
				}
			}
			if (BattleRule != BattleRuleType.BattleRuleType_Rotation && !BattleHelper._0024Uvb())
			{
				SetPlayerSerialNumber(controllerId);
			}
			else
			{
				m_teamNumUIState.SetActiveSafely(p2: false);
			}
			if (TeamUtility.IsHostTeam(p1))
			{
				m_teamActionUIState.SetToUIStateExtra("MyAction");
			}
			else if (TeamUtility.IsFriendTeamType(p1._0024VHA()))
			{
				m_teamActionUIState.SetToUIStateExtra(flag ? "FriendNpcAction" : "FriendAction");
			}
			else
			{
				m_teamActionUIState.SetToUIStateExtra(flag ? "EnemyNpcAction" : "EnemyAction");
			}
			m_teamActionShowUIState.SetActiveSafely(p2: true);
			m_teamActionShowUIState.SetToUIStateExtra("Show", p2: false, p3: true, (bool flag2) =>
			{
				Singleton<TimerManager>.Instance.Start(0.5f, () =>
				{
					m_teamActionShowUIState.SetToUIStateExtra("Close", p2: false, p3: true, (bool flag3) =>
					{
						m_teamActionShowUIState.gameObject.SetActive(value: false);
						EndCallBack();
					});
				});
			});
		}
		else
		{
			EndCallBack();
		}
	}

	private void SetPlayerSerialNumber(ControllerId p1)
	{
		switch (p1)
		{
		case ControllerId.ControllerId_AttackPlayer0:
			m_teamNumUIState.SetToUIStateExtra("1");
			break;
		case ControllerId.ControllerId_AttackPlayer1:
			m_teamNumUIState.SetToUIStateExtra("2");
			break;
		case ControllerId.ControllerId_AttackPlayer2:
			m_teamNumUIState.SetToUIStateExtra("3");
			break;
		}
	}

	private void EndCallBack()
	{
		gameObject.SetActiveSafely(p2: false);
		m_campRoundUIState.SetActiveSafely(p2: false);
		m_commonRoundBeginUIState.SetActiveSafely(p2: false);
		m_teamActionUIState.SetActiveSafely(p2: false);
		if (m_endAction != null)
		{
			m_endAction();
		}
	}
}
