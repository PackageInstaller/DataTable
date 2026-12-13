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

	private BattleRuleType BattleRule => Singleton<BattleManager>.Instance.mainBattle._0024gdd().BattleRule;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		Singleton<EventManager>.Instance._0024sNb<BattleCamp, bool, bool, Action>(EventID.BattleMessage_CampActionStarting, EventOnCampActionStarting);
		Singleton<EventManager>.Instance._0024RNb<BattleTeamBase, bool, Action>(EventID.BattleEvent_BattleTeamActiving, BattleTeamActiving);
		gameObject.SetActiveSafely(_1: false);
		m_campRoundUIState.SetActiveSafely(_1: false);
		m_commonRoundBeginUIState.SetActiveSafely(_1: false);
		m_teamActionUIState.SetActiveSafely(_1: false);
	}

	public override void Clear()
	{
		base.Clear();
		Singleton<EventManager>.Instance._0024UNb<BattleCamp, bool, bool, Action>(EventID.BattleMessage_CampActionStarting, EventOnCampActionStarting);
		Singleton<EventManager>.Instance._0024uNb<BattleTeamBase, bool, Action>(EventID.BattleEvent_BattleTeamActiving, BattleTeamActiving);
	}

	private void EventOnCampActionStarting(BattleCamp _1, bool _1, bool _1, Action _1)
	{
		m_endAction = _1;
		if (_1)
		{
			if (BattleRule == BattleRuleType.BattleRuleType_Rotation)
			{
				if (_1)
				{
					Debug.Log($"[BattleAction] 第{BattleStaticVar.curTurnNum}回合开始");
					gameObject.SetActiveSafely(_1: true);
					m_commonRoundBeginUIState.SetActiveSafely(_1: true);
					m_roundText.text = string.Format(ConfigDataUtils._0024nGb(StringTableId.StringTableId_BattleTurn), (BattleStaticVar.curTurnNum > 30) ? BattleStaticVar.curTurnNum.ToString() : UIUtility.GetSingleChineseNumber(BattleStaticVar.curTurnNum));
					m_commonRoundBeginUIState.SetToUIStateExtra("Show", _1: false, _1: true, delegate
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
				gameObject.SetActiveSafely(_1: true);
				m_campRoundUIState.SetActiveSafely(_1: true);
				m_roundNumText.text = string.Format(ConfigDataUtils._0024nGb(StringTableId.StringTableId_BattleTurn), (BattleStaticVar.curTurnNum > 30) ? BattleStaticVar.curTurnNum.ToString() : UIUtility.GetSingleChineseNumber(BattleStaticVar.curTurnNum));
				bool flag = TeamUtility.IsTeamCamp(TeamUtility.GetHostTeamType(), _1);
				AudioPlayUtility.PlaySoundIndependently(flag ? "UI_Combat_YangZhiZhenLogo_Show" : "UI_Combat_YinZhiZhenLogo_Show");
				m_campRoundUIState.SetToUIStateExtra(flag ? "MyRound" : "EnemyRound", _1: false, _1: true, delegate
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

	private void BattleTeamActiving(BattleTeamBase _1, bool _1, Action _1)
	{
		if (_1)
		{
			_1?.Invoke();
			return;
		}
		m_endAction = _1;
		if (BattleRule == BattleRuleType.BattleRuleType_Rotation || BattleHelper._0024nUb() || (BattleStaticVar.isTeamUpMode && _1._0024NHA() == BattleStaticVar.hostTeamCamp))
		{
			gameObject.SetActiveSafely(_1: true);
			m_teamActionUIState.SetActiveSafely(_1: true);
			bool flag = true;
			ControllerId controllerId = _1._0024oHA();
			FormationPlayerInfo formationPlayerInfo = Singleton<BattleManager>.Instance.mainBattle._0024UxC(controllerId);
			if (formationPlayerInfo != null)
			{
				if (BattleStaticVar.battleType == BattleType.BattleType_GuildBattlePveHero || BattleStaticVar.battleType == BattleType.BattleType_GuildBattlePveMonster)
				{
					if (TeamUtility.IsHostTeam(_1))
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
			if (BattleRule != BattleRuleType.BattleRuleType_Rotation && !BattleHelper._0024nUb())
			{
				SetPlayerSerialNumber(controllerId);
			}
			else
			{
				m_teamNumUIState.SetActiveSafely(_1: false);
			}
			if (TeamUtility.IsHostTeam(_1))
			{
				m_teamActionUIState.SetToUIStateExtra("MyAction");
			}
			else if (TeamUtility.IsFriendTeamType(_1._0024hHA()))
			{
				m_teamActionUIState.SetToUIStateExtra(flag ? "FriendNpcAction" : "FriendAction");
			}
			else
			{
				m_teamActionUIState.SetToUIStateExtra(flag ? "EnemyNpcAction" : "EnemyAction");
			}
			m_teamActionShowUIState.SetActiveSafely(_1: true);
			m_teamActionShowUIState.SetToUIStateExtra("Show", _1: false, _1: true, delegate
			{
				Singleton<TimerManager>.Instance.Start(0.5f, () =>
				{
					m_teamActionShowUIState.SetToUIStateExtra("Close", _1: false, _1: true, delegate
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

	private void SetPlayerSerialNumber(ControllerId _1)
	{
		switch (_1)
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
		gameObject.SetActiveSafely(_1: false);
		m_campRoundUIState.SetActiveSafely(_1: false);
		m_commonRoundBeginUIState.SetActiveSafely(_1: false);
		m_teamActionUIState.SetActiveSafely(_1: false);
		if (m_endAction != null)
		{
			m_endAction();
		}
	}
}
