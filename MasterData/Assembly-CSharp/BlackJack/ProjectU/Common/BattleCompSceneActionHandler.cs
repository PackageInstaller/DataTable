using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using BlackJack.ConfigData;
using FixMath.NET;
using Google.Protobuf.Collections;
using ProjectU.LogicBase.Common;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common;

public class BattleCompSceneActionHandler(IBattleCompOwner _1) : BattleCompBase(_1), IBattleCompSceneActionHandler, IBattleCompBase
{
	private static readonly List<BufCategory> _0024xu = new List<BufCategory>
	{
		BufCategory.BufCategory_Enhance,
		BufCategory.BufCategory_Weak
	};

	[CompilerGenerated]
	private Action _0024Xu;

	protected IBattleCompCutscene m_compCutscene;

	protected IBattleCompProcessQueue m_compProcessQueue;

	protected IBattleCompActorContainer m_compActorContainer;

	protected IBattleCompEventTrigger m_compEventTrigger;

	private IBattleCompMap _0024yu;

	private IBattleCompReferee _0024Yu;

	private IBattleCompSouShenCardGroup _0024zu;

	private IBattleCompExploreLevel _0024Zu;

	protected IBattleCompSelectBuf m_compSelectBuf;

	private ConfigDataBattleSceneInfo _0024aU;

	private List<ConfigDataBattleSceneActionInfo> _0024AU = new List<ConfigDataBattleSceneActionInfo>();

	protected bool m_isBlock;

	private bool _0024bU;

	private List<BattleActorFacilitie> _0024BU = new List<BattleActorFacilitie>();

	public bool HasAction
	{
		get
		{
			if (_0024AU.Count == 0)
			{
				return _0024bU;
			}
			return true;
		}
	}

	public event Action EventOnWait4ChooseConfirm
	{
		[CompilerGenerated]
		add
		{
			Action action = _0024Xu;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024Xu, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = _0024Xu;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024Xu, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public override bool _0024FqC()
	{
		if (!base._0024FqC())
		{
			return false;
		}
		_0024aU = m_owner._0024nyC()._0024hzc();
		m_compCutscene = m_owner._0024qyC();
		m_compProcessQueue = m_owner._0024oyC();
		m_compActorContainer = m_owner._0024pyC();
		_0024yu = m_owner._0024OyC();
		_0024Yu = m_owner._0024SyC();
		m_compEventTrigger = m_owner._0024QyC();
		_0024zu = m_owner._0024ZyC();
		_0024Zu = m_owner._0024dYC();
		m_compSelectBuf = m_owner._0024DYC();
		return true;
	}

	public virtual bool _0024SwC()
	{
		if (m_isBlock)
		{
			return true;
		}
		if (_0024AU.Count <= 0)
		{
			return _0024bU;
		}
		return true;
	}

	public virtual bool _0024twC()
	{
		if (m_isBlock)
		{
			return true;
		}
		if (_0024AU.Count == 0)
		{
			if (!_0024bU)
			{
				return false;
			}
			_0024TRA();
			return true;
		}
		ConfigDataBattleSceneActionInfo configDataBattleSceneActionInfo = _0024AU.get_Item(0);
		_0024AU.RemoveAt(0);
		bool flag = _0024vRA(configDataBattleSceneActionInfo);
		if (!flag)
		{
			try
			{
				if (_0024wRA(configDataBattleSceneActionInfo) && !flag && configDataBattleSceneActionInfo.ActionType == BattleSceneActionType.BattleSceneActionType_Dialog)
				{
					ConfigDataDialogueInfo dialogInfo = ConfigDataLoader.Instance.GetConfigDataDialogueInfo(configDataBattleSceneActionInfo.Param1.get_Item(0));
					if (dialogInfo.ChooseItemList.Count > 0)
					{
						_0024bU = true;
						m_isBlock = true;
						m_owner._0024wyC()._0024Ebd((int num2, int num) =>
						{
							_0024uRA(num, ChooseType.Dialogue);
							foreach (ConfigDataDialogChooseItem chooseItem in dialogInfo.ChooseItems)
							{
								if (chooseItem.ID == num)
								{
									_0024AU.InsertRange(0, chooseItem.SceneActionInfos);
									break;
								}
							}
							m_isBlock = false;
							return true;
						});
						_0024URA();
						return true;
					}
				}
			}
			catch (Exception arg)
			{
				DebugUtility._0024Pdb($"SceneAction Exec Fail sceneActionId:{configDataBattleSceneActionInfo.ID} sceneActioinType:{configDataBattleSceneActionInfo.ActionType} exception:{arg}");
			}
		}
		if (!m_isBlock && _0024AU.Count == 0)
		{
			_0024TRA();
		}
		return true;
	}

	private void _0024TRA()
	{
		_0024bU = false;
		foreach (BattleActorChar item in m_compActorContainer._0024NqC())
		{
			item._0024fEC(null, "TryExecSceneAction End");
		}
		_0024EyA(new BattleEventSceneActionEnd());
	}

	protected void _0024uRA(int _1, ChooseType _1)
	{
		FightCmd fightCmd = new FightCmd
		{
			m_cmdType = FightCmdType.Choose,
			m_param1 = _1,
			m_param2 = (int)_1,
			m_extraInfo = 
			{
				m_battleTeamType = BattleTeamType.TeamA,
				m_curTurn = m_owner._0024RyC()._0024gUC()
			}
		};
		m_owner._0024tyC()._0024wwC(fightCmd);
	}

	protected void _0024URA()
	{
		if (_0024Xu != null)
		{
			_0024Xu();
		}
	}

	private bool _0024vRA(ConfigDataBattleSceneActionInfo _1)
	{
		return _0024VRA(_1.SkipCondId);
	}

	private bool _0024VRA(int _1)
	{
		if (_1 != 0)
		{
			ConfigDataBattleSceneActionSkipCondInfo configDataBattleSceneActionSkipCondInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneActionSkipCondInfo(_1);
			switch (configDataBattleSceneActionSkipCondInfo.BattleSceneActionSkipCondType)
			{
			case BattleSceneActionSkipCondType.BattleSceneActionSkipCondType_None:
				return false;
			case BattleSceneActionSkipCondType.BattleSceneActionSkipCondType_AchievemntsComplete:
			{
				int num8 = m_owner._0024WyC()._0024GXC(configDataBattleSceneActionSkipCondInfo.Param2);
				if (configDataBattleSceneActionSkipCondInfo.Param3 == 0)
				{
					return num8 >= configDataBattleSceneActionSkipCondInfo.Param1;
				}
				return num8 < configDataBattleSceneActionSkipCondInfo.Param1;
			}
			case BattleSceneActionSkipCondType.BattleSceneActionSkipCondType_ActorAlive:
			{
				BattleActorBase battleActorBase = m_owner._0024pyC()._0024LqC(configDataBattleSceneActionSkipCondInfo.Param1);
				if (battleActorBase != null)
				{
					return !battleActorBase._0024QbC();
				}
				return false;
			}
			case BattleSceneActionSkipCondType.BattleSceneActionSkipCondType_ActorDead:
				return m_owner._0024XyC()._0024rBd(configDataBattleSceneActionSkipCondInfo.Param1);
			case BattleSceneActionSkipCondType.BattleSceneActionSkipCondType_TriggerTotalTriggerTimes:
			{
				int num7 = 0;
				foreach (int item in configDataBattleSceneActionSkipCondInfo.Param2)
				{
					num7 += m_owner._0024XyC()._0024tBd(item);
				}
				return num7 >= configDataBattleSceneActionSkipCondInfo.Param1;
			}
			case BattleSceneActionSkipCondType.BattleSceneActionSkipCondType_BattleCtxParamCompare:
			{
				int param = configDataBattleSceneActionSkipCondInfo.Param1;
				int num = configDataBattleSceneActionSkipCondInfo.Param2.get_Item(0);
				int param2 = configDataBattleSceneActionSkipCondInfo.Param3;
				int num2 = m_compBasicCtx._0024Szc(param);
				return num switch
				{
					0 => num2 == param2, 
					1 => num2 > param2, 
					2 => num2 >= param2, 
					3 => num2 < param2, 
					4 => num2 <= param2, 
					_ => false, 
				};
			}
			case BattleSceneActionSkipCondType.BattleSceneActionSkipCondType_BattleCtxTempParamCompare:
			{
				int param4 = configDataBattleSceneActionSkipCondInfo.Param1;
				int num5 = configDataBattleSceneActionSkipCondInfo.Param2.get_Item(0);
				int param5 = configDataBattleSceneActionSkipCondInfo.Param3;
				int num6 = m_compBasicCtx._0024Tzc(param4);
				return num5 switch
				{
					0 => num6 == param5, 
					1 => num6 > param5, 
					2 => num6 >= param5, 
					3 => num6 < param5, 
					4 => num6 <= param5, 
					5 => num6 != param5, 
					_ => false, 
				};
			}
			case BattleSceneActionSkipCondType.BattleSceneActionSkipCondType_BattleMoralePointCompare:
			{
				int num3 = (m_owner as IBattleActorEnv)._0024yZC();
				int param3 = configDataBattleSceneActionSkipCondInfo.Param1;
				int num4 = configDataBattleSceneActionSkipCondInfo.Param2.get_Item(0);
				return param3 switch
				{
					0 => num3 == num4, 
					1 => num3 > num4, 
					2 => num3 >= num4, 
					3 => num3 < num4, 
					4 => num3 <= num4, 
					5 => num3 != num4, 
					_ => false, 
				};
			}
			case BattleSceneActionSkipCondType.BattleSceneActionSkipCondType_And:
				if (configDataBattleSceneActionSkipCondInfo.Param1 != 0 && !_0024VRA(configDataBattleSceneActionSkipCondInfo.Param1))
				{
					return false;
				}
				if (configDataBattleSceneActionSkipCondInfo.Param2.Count > 0)
				{
					foreach (int item2 in configDataBattleSceneActionSkipCondInfo.Param2)
					{
						if (!_0024VRA(item2))
						{
							return false;
						}
					}
				}
				if (configDataBattleSceneActionSkipCondInfo.Param3 != 0 && !_0024VRA(configDataBattleSceneActionSkipCondInfo.Param3))
				{
					return false;
				}
				return true;
			case BattleSceneActionSkipCondType.BattleSceneActionSkipCondType_Or:
				if (configDataBattleSceneActionSkipCondInfo.Param1 != 0 && _0024VRA(configDataBattleSceneActionSkipCondInfo.Param1))
				{
					return true;
				}
				if (configDataBattleSceneActionSkipCondInfo.Param2.Count > 0)
				{
					foreach (int item3 in configDataBattleSceneActionSkipCondInfo.Param2)
					{
						if (_0024VRA(item3))
						{
							return true;
						}
					}
				}
				if (configDataBattleSceneActionSkipCondInfo.Param3 != 0 && _0024VRA(configDataBattleSceneActionSkipCondInfo.Param3))
				{
					return true;
				}
				return false;
			default:
				throw new ArgumentOutOfRangeException();
			}
		}
		return false;
	}

	public void _0024TwC(ConfigDataBattleSceneActionInfo _1)
	{
		_0024AU.Add(_1);
	}

	public void _0024uwC(int _1)
	{
		ConfigDataBattleSceneActionGroup configDataBattleSceneActionGroup = ConfigDataLoader.Instance.GetConfigDataBattleSceneActionGroup(_1);
		if (configDataBattleSceneActionGroup == null)
		{
			return;
		}
		foreach (ConfigDataBattleSceneActionInfo sceneAction in configDataBattleSceneActionGroup.SceneActionList)
		{
			_0024TwC(sceneAction);
		}
	}

	public void _0024UwC(List<int> _1)
	{
		foreach (int item in _1)
		{
			_0024uwC(item);
		}
	}

	public void _0024vwC()
	{
		_0024AU.Clear();
		_0024bU = false;
	}

	private bool _0024wRA(ConfigDataBattleSceneActionInfo _1)
	{
		bool flag = false;
		if (_1 != null)
		{
			if (_0024WRA(_1.ActionType))
			{
				_0024ATA();
				_0024bTA(_1);
				_0024ATA();
			}
			if (!string.IsNullOrEmpty(_1.ActionSoundName))
			{
				_0024ATA();
				_0024mtA(_1.ActionSoundName);
				_0024ATA();
			}
			switch (_1.ActionType)
			{
			case BattleSceneActionType.BattleSceneActionType_None:
				flag = false;
				break;
			case BattleSceneActionType.BattleSceneActionType_Dialog:
				flag = _0024xRA(_1);
				break;
			case BattleSceneActionType.BattleSceneActionType_AttachBuff:
				flag = _0024XRA(_1);
				break;
			case BattleSceneActionType.BattleSceneActionType_AttachCharacterBuff:
				flag = _0024yRA(_1);
				break;
			case BattleSceneActionType.BattleSceneActionType_TeamActorAttachBuf:
				flag = _0024YRA(_1);
				break;
			case BattleSceneActionType.BattleSceneActionType_Music:
				flag = _0024CsA(_1);
				break;
			case BattleSceneActionType.BattleSceneActionType_Sound:
				flag = _0024dsA(_1);
				break;
			case BattleSceneActionType.BattleSceneActionType_ChangeTerrain:
				_0024lTA(_1);
				flag = true;
				break;
			case BattleSceneActionType.BattleSceneActionType_ChangeBehavior:
			case BattleSceneActionType.BattleSceneActionType_ActorAppearance:
				throw new NotImplementedException();
			case BattleSceneActionType.BattleSceneActionType_Replace:
				flag = _0024BsA(_1);
				break;
			case BattleSceneActionType.BattleSceneActionType_DetachBuff:
				flag = _0024csA(_1);
				break;
			case BattleSceneActionType.BattleSceneActionType_ActorRetreat:
				flag = _0024DsA(_1);
				break;
			case BattleSceneActionType.BattleSceneActionType_ActorRetreatTemporary:
				flag = _0024DsA(_1, _1: true);
				break;
			case BattleSceneActionType.BattleSceneActionType_ActorRetreatByPos:
				flag = _0024esA(_1);
				break;
			case BattleSceneActionType.BattleSceneActionType_NpcChangeTeamType:
				flag = _0024GsA(_1);
				break;
			case BattleSceneActionType.BattleSceneActionType_Summon:
				flag = _0024hsA(_1);
				break;
			case BattleSceneActionType.BattleSceneActionType_SummonTemporaryActor:
				flag = _0024HsA(_1);
				break;
			case BattleSceneActionType.BattleSceneActionType_SummonNear:
				flag = _0024isA(_1);
				break;
			case BattleSceneActionType.BattleSceneActionType_SummonNearRandom:
				flag = _0024isA(_1, _1: true);
				break;
			case BattleSceneActionType.BattleSceneActionType_CameraFocusPosition:
				flag = _0024qsA(_1);
				break;
			case BattleSceneActionType.BattleSceneActionType_CameraFocusActor:
				flag = _0024QsA(_1);
				break;
			case BattleSceneActionType.BattleSceneActionType_ActorMove:
				flag = _0024SsA(_1);
				break;
			case BattleSceneActionType.BattleSceneActionType_MultiActorMove:
				flag = _0024VsA(_1);
				break;
			case BattleSceneActionType.BattleSceneActionType_MultiActorBackMove:
				flag = _0024WsA(_1);
				break;
			case BattleSceneActionType.BattleSceneActionType_ActorMoveV2:
				flag = _0024SsA(_1, _1: true);
				break;
			case BattleSceneActionType.BattleSceneActionType_MultiActorMoveV2:
				flag = _0024VsA(_1, _1: true);
				break;
			case BattleSceneActionType.BattleSceneActionType_MultiActorBackMoveV2:
				flag = _0024WsA(_1, _1: true);
				break;
			case BattleSceneActionType.BattleSceneActionType_ActorTurnDir:
				flag = _0024YsA(_1);
				break;
			case BattleSceneActionType.BattleSceneActionType_ActorAnimation:
				flag = _0024zsA(_1);
				break;
			case BattleSceneActionType.BattleSceneActionType_ActorCastSkill:
				flag = _0024ZsA(_1);
				break;
			case BattleSceneActionType.BattleSceneActionType_ActorAnimationEnd:
				flag = _0024ASA(_1);
				break;
			case BattleSceneActionType.BattleSceneActionType_Delay:
				_0024ATA();
				_0024RtA(_1.Param1.get_Item(0), _1.Param12 != 0);
				_0024ATA();
				flag = true;
				break;
			case BattleSceneActionType.BattleSceneActionType_MorphAnimation:
				_0024ATA();
				_0024stA(_1.Param1.get_Item(0), _1.Param2.FirstOrDefault(), _1.Param5);
				_0024ATA();
				flag = true;
				break;
			case BattleSceneActionType.BattleSceneActionType_MorphAnimationQueue:
				_0024ATA();
				_0024StA(_1.Param2.FirstOrDefault(), _1.Param5);
				_0024ATA();
				flag = true;
				break;
			case BattleSceneActionType.BattleSceneActionType_SceneObjSetActive:
				_0024ATA();
				_0024ttA(_1.Param2, _1.Param12 > 0);
				_0024ATA();
				flag = true;
				break;
			case BattleSceneActionType.BattleSceneActionType_SceneObjSetPosition:
				_0024ATA();
				_0024TtA(_1.Param2, (_1.Param1.Count > 0) ? _1.Param1.get_Item(0) : 0, (_1.Param1.Count > 1) ? _1.Param1.get_Item(1) : 0, (_1.Param1.Count > 2) ? _1.Param1.get_Item(2) : 0);
				_0024ATA();
				flag = true;
				break;
			case BattleSceneActionType.BattleSceneActionType_SceneObjSetRotation:
				_0024ATA();
				_0024utA(_1.Param2, (_1.Param1.Count > 0) ? _1.Param1.get_Item(0) : 0, (_1.Param1.Count > 1) ? _1.Param1.get_Item(1) : 0, (_1.Param1.Count > 2) ? _1.Param1.get_Item(2) : 0);
				_0024ATA();
				flag = true;
				break;
			case BattleSceneActionType.BattleSceneActionType_TimeLine:
				_0024ATA();
				_0024UtA(_1);
				_0024ATA();
				flag = true;
				break;
			case BattleSceneActionType.BattleSceneActionType_CameraFollow:
				_0024ATA();
				_0024vtA(_1.Param1.get_Item(0));
				_0024ATA();
				flag = true;
				break;
			case BattleSceneActionType.BattleSceneActionType_FadeIn:
				flag = _0024bSA(_1);
				break;
			case BattleSceneActionType.BattleSceneActionType_SceneEclipse:
				_0024ATA();
				_0024otA(_1);
				_0024ATA();
				flag = true;
				break;
			case BattleSceneActionType.BattleSceneActionType_FadeOut:
				flag = _0024BSA(_1);
				break;
			case BattleSceneActionType.BattleSceneActionType_TerrainEffect:
				flag = _0024cSA(_1);
				break;
			case BattleSceneActionType.BattleSceneActionType_ActorEffect:
				flag = _0024CSA(_1);
				break;
			case BattleSceneActionType.BattleSceneActionType_SetTriggerStatus:
				flag = _0024dSA(_1);
				break;
			case BattleSceneActionType.BattleSceneActionType_Teleport:
				flag = _0024DSA(_1);
				break;
			case BattleSceneActionType.BattleSceneActionType_TeleportNear:
				flag = _0024eSA(_1);
				break;
			case BattleSceneActionType.BattleSceneActionType_BindFaceTarget:
				flag = _0024gSA(_1);
				break;
			case BattleSceneActionType.BattleSceneActionType_UnBindFaceTarget:
				flag = _0024GSA(_1);
				break;
			case BattleSceneActionType.BattleSceneActionType_CloseLoadingUI:
				flag = _0024hSA(_1);
				break;
			case BattleSceneActionType.BattleSceneActionType_CameraFadeIn:
				flag = _0024HSA(_1);
				break;
			case BattleSceneActionType.BattleSceneActionType_CameraFadeOut:
				flag = _0024iSA(_1);
				break;
			case BattleSceneActionType.BattleSceneActionType_CameraShake:
				flag = _0024ISA(_1);
				break;
			case BattleSceneActionType.BattleSceneActionType_CutScene:
				flag = _0024jSA(_1);
				break;
			case BattleSceneActionType.BattleSceneActionType_ChangeAI:
				flag = _0024JSA(_1);
				break;
			case BattleSceneActionType.BattleSceneActionType_BattleEventTriggerFail:
				flag = _0024kSA(_1);
				break;
			case BattleSceneActionType.BattleSceneActionType_ActorAISet:
				flag = _0024KSA(_1);
				break;
			case BattleSceneActionType.BattleSceneActionType_TeamAIStateSet:
				flag = _0024lSA(_1);
				break;
			case BattleSceneActionType.BattleSceneActionType_TeamFirstAttackTeamTypeSet:
				flag = _0024LSA(_1);
				break;
			case BattleSceneActionType.BattleSceneActionType_TriggerFacilitie:
				flag = _0024mSA(_1);
				break;
			case BattleSceneActionType.BattleSceneActionType_TriggerFacilitieToNextState:
				flag = _0024MSA(_1);
				break;
			case BattleSceneActionType.BattleSceneActionType_SummonFacilitie:
				flag = _0024ksA(_1);
				break;
			case BattleSceneActionType.BattleSceneActionType_CameraFocusPositionByTime:
				flag = _0024rsA(_1);
				break;
			case BattleSceneActionType.BattleSceneActionType_ResumeActorMaterial:
				flag = _0024ssA();
				break;
			case BattleSceneActionType.BattleSceneActionType_SceneActorBlood:
				flag = _0024RsA(_1);
				break;
			case BattleSceneActionType.BattleSceneActionType_HurtActorHpPercent:
				flag = _0024TsA(_1);
				break;
			case BattleSceneActionType.BattleSceneActionType_CampActorAttachBuf:
				flag = _0024ZRA(_1);
				break;
			case BattleSceneActionType.BattleSceneActionType_CampActorDetachBuf:
				flag = _0024asA(_1);
				break;
			case BattleSceneActionType.BattleSceneActionType_ResetSceneAction:
				flag = _0024AsA(_1);
				break;
			case BattleSceneActionType.BattleSceneActionType_ActiveSceneRefresh:
				flag = _0024bsA(_1);
				break;
			case BattleSceneActionType.BattleSceneActionType_ActorsFace2Grid:
				flag = _0024ysA(_1);
				break;
			case BattleSceneActionType.BattleSceneActionType_ActorsTeleport2NearbyGrid:
				flag = _0024oSA(_1);
				break;
			case BattleSceneActionType.BattleSceneActionType_AttachBuffByGridPosition:
				flag = _0024pSA(_1);
				break;
			case BattleSceneActionType.BattleSceneActionType_DetachBuffByGridPosition:
				flag = _0024PSA(_1);
				break;
			case BattleSceneActionType.BattleSceneActionType_HurtActorHpPercentByGridPosition:
				flag = _0024usA(_1);
				break;
			case BattleSceneActionType.BattleSceneActionType_ActorTeleportByPosition:
				flag = _0024OSA(_1);
				break;
			case BattleSceneActionType.BattleSceneActionType_SummonGroundBuf:
				flag = _0024KsA(_1);
				break;
			case BattleSceneActionType.BattleSceneActionType_ChangeBigBloodBossId:
				flag = _1.Param1.Count > 0 && _1.Param1.get_Item(0) >= 0;
				break;
			case BattleSceneActionType.BattleSceneActionType_AllGroundBufRetreat:
				flag = _0024iTA();
				break;
			case BattleSceneActionType.BattleSceneActionType_AllSummonedRetreat:
				flag = _0024ITA();
				break;
			case BattleSceneActionType.BattleSceneActionType_ChangeWinCondAndDesc:
				flag = _0024LsA(_1);
				break;
			case BattleSceneActionType.BattleSceneActionType_AddDelayBattleEventTrigger:
				flag = _0024msA(_1);
				break;
			case BattleSceneActionType.BattleSceneActionType_MultiActorExtraActive:
				flag = _0024psA(_1);
				break;
			case BattleSceneActionType.BattleSceneActionType_ChangeWeatherBufTurn:
				flag = _0024PsA(_1);
				break;
			case BattleSceneActionType.BattleSceneActionType_ShowTipWindow:
				_0024DTA(_1.GetParam1OrDefault(0));
				flag = true;
				break;
			case BattleSceneActionType.BattleSceneActionType_KillCharacterCount:
				_0024UsA(_1);
				flag = true;
				break;
			case BattleSceneActionType.BattleSceneActionType_CreateTrigger:
				_0024MsA(_1);
				flag = true;
				break;
			case BattleSceneActionType.BattleSceneActionType_SceneRectEclipse:
				_0024eTA(_1);
				flag = true;
				break;
			case BattleSceneActionType.BattleSceneActionType_BattleCtxParamSet:
				_0024nsA(_1);
				flag = true;
				break;
			case BattleSceneActionType.BattleSceneActionType_BattleCtxTempParamSet:
				_0024NsA(_1);
				flag = true;
				break;
			case BattleSceneActionType.BattleSceneActionType_BattleCtxTempParamRandomSet:
				_0024osA(_1);
				flag = true;
				break;
			case BattleSceneActionType.BattleSceneActionType_BattleCtxTempParamAdd:
				_0024OsA(_1);
				flag = true;
				break;
			case BattleSceneActionType.BattleSceneActionType_ScreenEffect:
				_0024ETA(_1);
				flag = true;
				break;
			case BattleSceneActionType.BattleSceneActionType_ChangeBgm:
				_0024fTA(_1);
				flag = true;
				break;
			case BattleSceneActionType.BattleSceneActionType_ChangeOverrideAnim:
				_0024FTA(_1);
				flag = true;
				break;
			case BattleSceneActionType.BattleSceneActionType_ResetOverrideAnim:
				_0024gTA(_1);
				flag = true;
				break;
			case BattleSceneActionType.BattleSceneActionType_ChangeMoveSpeedRate:
				_0024GTA(_1);
				flag = true;
				break;
			case BattleSceneActionType.BattleSceneActionType_ResetMoveSpeedRate:
				_0024hTA(_1);
				flag = true;
				break;
			case BattleSceneActionType.BattleSceneActionType_UpdateAllAura:
				flag = _0024wsA();
				break;
			case BattleSceneActionType.BattleSceneActionType_FacilitieRetreatByPlayerSummoned:
				_0024HTA(_1);
				flag = true;
				break;
			case BattleSceneActionType.BattleSceneActionType_ActorPassiveMove:
				_0024jTA(_1);
				flag = true;
				break;
			case BattleSceneActionType.BattleSceneActionType_DisablePveWarFog:
				_0024kTA(_1);
				flag = true;
				break;
			case BattleSceneActionType.BattleSceneActionType_ModifyNotPveWarFogGridList:
				_0024KTA(_1);
				flag = true;
				break;
			case BattleSceneActionType.BattleSceneActionType_SetMaxExtraActionTimesOfEachTurn:
				_0024mTA(_1);
				flag = true;
				break;
			case BattleSceneActionType.BattleSceneActionType_ChangeSkill:
				_0024QSA(_1);
				flag = true;
				break;
			case BattleSceneActionType.BattleSceneActionType_ThreatListSpecialActorSet:
				flag = _0024rSA(_1);
				break;
			case BattleSceneActionType.BattleSceneActionType_Win:
				flag = _0024RSA(_1);
				break;
			case BattleSceneActionType.BattleSceneActionType_ReduceBufLv:
				flag = _0024sSA(_1);
				break;
			case BattleSceneActionType.BattleSceneActionType_SummonCopyActor:
				flag = _0024SSA(_1);
				break;
			case BattleSceneActionType.BattleSceneActionType_SummonCopyActorByPos:
				flag = _0024uSA(_1);
				break;
			case BattleSceneActionType.BattleSceneActionType_SummonCopyActorByBuf:
				flag = _0024USA(_1);
				break;
			case BattleSceneActionType.BattleSceneActionType_Popup:
				flag = _0024VSA(_1);
				break;
			case BattleSceneActionType.BattleSceneActionType_SouShenAddBuf:
				flag = _0024WSA(_1);
				break;
			case BattleSceneActionType.BattleSceneActionType_SouShenTriggerBuf:
				flag = _0024xSA(_1);
				break;
			case BattleSceneActionType.BattleSceneActionType_ReplaceHandCard:
				flag = _0024XSA(_1);
				break;
			case BattleSceneActionType.BattleSceneActionType_AddCardToHand:
				flag = _0024zSA(_1);
				break;
			case BattleSceneActionType.BattleSceneActionType_DoFixedCardAction:
				flag = _0024ZSA(_1);
				break;
			case BattleSceneActionType.BattleSceneActionType_ActorSemiTransparent:
				flag = _0024atA(_1);
				break;
			case BattleSceneActionType.BattleSceneActionType_ChangeMap:
				flag = _0024AtA(_1);
				break;
			case BattleSceneActionType.BattleSceneActionType_UpdatePostProcess:
				flag = _0024btA(_1);
				break;
			case BattleSceneActionType.BattleSceneActionType_AddMoralePoint:
				flag = _0024BtA(_1);
				break;
			case BattleSceneActionType.BattleSceneActionType_SetMoralePoint:
				flag = _0024ctA(_1);
				break;
			case BattleSceneActionType.BattleSceneActionType_ChangeMoraleBar:
				flag = _0024CtA(_1);
				break;
			case BattleSceneActionType.BattleSceneActionType_ShowExtraHpBarEfx:
				flag = _0024dtA(_1);
				break;
			case BattleSceneActionType.BattleSceneActionType_ChangeTalent:
				flag = _0024DtA(_1);
				break;
			case BattleSceneActionType.BattleSceneActionType_PlayVideo:
				flag = _0024etA(_1);
				break;
			case BattleSceneActionType.BattleSceneActionType_UpdateGodDemonLinkSlot:
				flag = _0024EtA(_1);
				break;
			case BattleSceneActionType.BattleSceneActionType_StartNextWave:
				flag = _0024ftA(_1);
				break;
			case BattleSceneActionType.BattleSceneActionType_BattleExpAdd:
				flag = _0024FtA(_1);
				break;
			case BattleSceneActionType.BattleSceneActionType_BattleSelectBufGroup:
				flag = _0024gtA(_1);
				break;
			case BattleSceneActionType.BattleSceneActionType_CreateTriggerAndTriggerImm:
				flag = _0024GtA(_1);
				break;
			case BattleSceneActionType.BattleSceneActionType_DeleteTrigger:
				flag = _0024htA(_1);
				break;
			case BattleSceneActionType.BattleSceneActionType_TriggerByTriggerId:
				flag = _0024HtA(_1);
				break;
			case BattleSceneActionType.BattleSceneActionType_AddPveFog:
				flag = _0024itA(_1);
				break;
			case BattleSceneActionType.BattleSceneActionType_RemovePveFog:
				flag = _0024ItA(_1);
				break;
			case BattleSceneActionType.BattleSceneActionType_DetachBuffV2:
				flag = _0024jtA(_1);
				break;
			default:
				DebugUtility._0024Pdb($"UnHandle SceneActionType:{_1.ActionType}");
				break;
			case BattleSceneActionType.BattleSceneActionType_Perform:
				break;
			}
			if (_0024WRA(_1.ActionType))
			{
				_0024BTA();
				_0024ATA();
				_0024ltA();
			}
			m_compActorContainer._0024BQC();
			if (!flag)
			{
				DebugUtility._0024pdb($"ExecAction Fail sceneActionId:{_1.ID}  type: {_1.ActionType}");
			}
			else if (BattleLogSetting._0024Ceb())
			{
				m_owner._0024RyC()._0024ZUC(_1._0024LYA());
			}
		}
		return flag;
	}

	private bool _0024WRA(BattleSceneActionType _1)
	{
		if (_1 != BattleSceneActionType.BattleSceneActionType_ActorCastSkill && _1 != BattleSceneActionType.BattleSceneActionType_ChangeAI)
		{
			return _1 != BattleSceneActionType.BattleSceneActionType_SetReachZone;
		}
		return false;
	}

	private bool _0024xRA(ConfigDataBattleSceneActionInfo _1)
	{
		_0024ATA();
		int param1OrDefault = _1.GetParam1OrDefault(0);
		int param2OrDefault = _1.GetParam2OrDefault(0);
		_0024PtA(param1OrDefault, param2OrDefault);
		_0024ATA();
		return true;
	}

	private bool _0024XRA(ConfigDataBattleSceneActionInfo _1)
	{
		_0024ATA();
		foreach (int item in _1.Param1)
		{
			BattleActorChar battleActorChar = (BattleActorChar)m_owner._0024pyC()._0024LqC(item);
			if (battleActorChar != null)
			{
				foreach (int item2 in _1.Param2)
				{
					if (_1.Param6.Count > 0 && _1.Param6.get_Item(0) == 1)
					{
						battleActorChar._0024jcC(item2, 1, -1, BufSrcType.EventApplyNoExtraLifeTime, null, null, null, null);
					}
					else
					{
						battleActorChar._0024jcC(item2, 1, -1, BufSrcType.EventApply, null, null, null, null);
					}
				}
			}
			else
			{
				DebugUtility._0024pdb("ConfigDataBattleSceneActionInfo actor not exists actorId:{0} sceneActionId:{1}", item, _1.ID);
			}
		}
		_0024ATA();
		return true;
	}

	private bool _0024yRA(ConfigDataBattleSceneActionInfo _1)
	{
		_0024ATA();
		foreach (int item in _1.Param1)
		{
			foreach (BattleActorChar item2 in m_owner._0024pyC()._0024nqC())
			{
				if (item2 == null || item2._0024QeC() != item || (_1.Param4.Count > 0 && !_1.Param4.Contains((int)item2._0024kbC())))
				{
					continue;
				}
				foreach (int item3 in _1.Param2)
				{
					if (_1.Param6.Count > 0 && _1.Param6.get_Item(0) == 1)
					{
						item2._0024jcC(item3, 1, -1, BufSrcType.EventApplyNoExtraLifeTime, null, null, null, null);
					}
					else
					{
						item2._0024jcC(item3, 1, -1, BufSrcType.EventApply, null, null, null, null);
					}
				}
			}
		}
		_0024ATA();
		return true;
	}

	private bool _0024YRA(ConfigDataBattleSceneActionInfo _1)
	{
		_0024ATA();
		int num = 0;
		foreach (int item in _1.Param1)
		{
			if (_1.Param8.Count > 0 && num >= _1.Param8.get_Item(0))
			{
				break;
			}
			BattleTeamBase battleTeamBase = m_owner._0024pyC()._0024JqC(item);
			if (battleTeamBase == null)
			{
				continue;
			}
			List<BattleActorBase> list = battleTeamBase._0024MHA().ToList();
			if (_1.Param8.Count > 0)
			{
				ShuffleTools._0024Vf(m_owner as IBattleActorEnv, list, out var _2);
				list = _2;
			}
			foreach (BattleActorBase item2 in list)
			{
				if (_1.Param8.Count > 0 && num >= _1.Param8.get_Item(0))
				{
					break;
				}
				if (!(item2 is BattleActorChar battleActorChar) || _0024zRA(battleActorChar, _1.Param9, _1.Param10))
				{
					continue;
				}
				if (_1.Param4.get_Item(0) != 0)
				{
					_0024ATA();
					_0024ptA(item2._0024EbC(), 0, _1: false);
					_0024ATA();
				}
				foreach (int item3 in _1.Param2)
				{
					if (_1.Param6.Count > 0 && _1.Param6.get_Item(0) == 1)
					{
						battleActorChar._0024jcC(item3, 1, -1, BufSrcType.EventApplyNoExtraLifeTime, null, null, null, null);
					}
					else
					{
						battleActorChar._0024jcC(item3, 1, -1, BufSrcType.EventApply, null, null, null, null);
					}
				}
				num++;
			}
		}
		_0024ATA();
		return true;
	}

	private bool _0024zRA(BattleActorChar _1, List<int> _1, List<int> _1)
	{
		if (_1._0024OeC())
		{
			return true;
		}
		if ((_1.Count == 0 || _1.get_Item(0) == 0) && _1 is BattleActorFacilitie)
		{
			return true;
		}
		if ((_1.Count == 0 || _1.get_Item(0) == 0) && _1 is BattleActorGroundBuf)
		{
			return true;
		}
		return false;
	}

	private bool _0024ZRA(ConfigDataBattleSceneActionInfo _1)
	{
		_0024ATA();
		foreach (BattleActorChar item in m_owner._0024pyC()._0024oqC())
		{
			if (!_1.Param1.Contains((int)item._0024kbC()) || _0024zRA(item, _1.Param8, _1.Param9))
			{
				continue;
			}
			if (_1.Param4.get_Item(0) != 0)
			{
				_0024ATA();
				_0024ptA(item._0024EbC(), 0, _1: false);
				_0024ATA();
			}
			foreach (int item2 in _1.Param2)
			{
				if (_1.Param6.Count > 0 && _1.Param6.get_Item(0) == 1)
				{
					item._0024jcC(item2, 1, -1, BufSrcType.EventApplyNoExtraLifeTime, null, null, null, null);
				}
				else
				{
					item._0024jcC(item2, 1, -1, BufSrcType.EventApply, null, null, null, null);
				}
			}
		}
		_0024ATA();
		return true;
	}

	private bool _0024asA(ConfigDataBattleSceneActionInfo _1)
	{
		_0024ATA();
		foreach (BattleActorChar item in m_owner._0024pyC()._0024oqC())
		{
			if (!_1.Param1.Contains((int)item._0024kbC()) || _0024zRA(item, _1.Param6, _1.Param8))
			{
				continue;
			}
			if (_1.Param4.get_Item(0) != 0)
			{
				bool flag = false;
				if (_1.Param2.Count != 0)
				{
					foreach (int item2 in _1.Param2)
					{
						if (item._0024QBC(item2) != null)
						{
							flag = true;
							break;
						}
					}
				}
				else if (item._0024uBC().Count != 0)
				{
					flag = true;
				}
				if (flag)
				{
					_0024ATA();
					_0024ptA(item._0024EbC(), 0, _1: false);
					_0024ATA();
				}
			}
			if (_1.Param2.Count != 0)
			{
				foreach (int item3 in _1.Param2)
				{
					item._0024kcC(item3);
				}
			}
			else
			{
				item._0024ycC();
			}
		}
		_0024ATA();
		return true;
	}

	private bool _0024AsA(ConfigDataBattleSceneActionInfo _1)
	{
		for (int i = 0; i < _1.Param1.Count; i++)
		{
			m_owner._0024XyC()._0024TBd(_1.Param1.get_Item(i));
		}
		return true;
	}

	private bool _0024bsA(ConfigDataBattleSceneActionInfo _1)
	{
		if (_1.Param1.Count == 0)
		{
			return false;
		}
		(m_owner._0024pyC() as BattleCompActorContainer)._0024JjA(_1.Param1.get_Item(0));
		return true;
	}

	private bool _0024BsA(ConfigDataBattleSceneActionInfo _1)
	{
		int num = _1.Param1.get_Item(0);
		int num2 = _1.Param2.get_Item(0);
		int num3 = _1.Param2.get_Item(1);
		int num4 = _1.Param2.get_Item(2);
		int num5 = _1.Param2.get_Item(3);
		int num6 = _1.Param2.get_Item(4);
		int num7 = _1.Param2.get_Item(5);
		_0024ATA();
		if (m_compActorContainer._0024LqC(num) is BattleActorChar battleActorChar)
		{
			int num8 = (int)battleActorChar._0024kbC();
			if (num2 > 0)
			{
				num8 = num2;
			}
			int num9 = battleActorChar._0024JbC();
			if (num3 > 0)
			{
				num9 = num3;
			}
			int num10 = num4;
			int num11 = battleActorChar._0024fbC();
			if (num5 > 0)
			{
				num11 = num5;
			}
			int num12 = battleActorChar.GetHpPercent();
			if (num6 > 0)
			{
				num12 = num6;
			}
			if (num7 == 0)
			{
				num7 = battleActorChar._0024EbC();
			}
			Grid2D grid2D = battleActorChar._0024pbC();
			battleActorChar._0024SEC();
			BattleActorBase battleActorBase = m_compActorContainer._0024YqC(BattleActorSourceType.Event, (BattleTeamType)num8, num9, num10, num11, num12, null, grid2D, num7);
			if (battleActorBase == null)
			{
				DebugUtility._0024pdb("ConfigDataBattleSceneActionInfo actor not exists actorId:{0} sceneActionId:{1}", num10, _1.ID);
				return false;
			}
			battleActorBase._0024ObC(battleActorChar._0024PbC());
			int? num13 = 0;
			if (_1.Param2.Count > 6)
			{
				num13 = _1.Param2.get_Item(6);
			}
			_0024ATA();
			_0024MtA(battleActorChar, battleActorBase, num13);
			_0024ATA();
			BtName btName = BtName.BtName_Null;
			if (_1.Param4.Count > 0)
			{
				btName = (BtName)_1.Param4.get_Item(0);
				battleActorBase._0024eDC(btName);
			}
			battleActorBase._0024IaC();
			m_owner._0024RyC()._0024VUC();
			_0024MTA(battleActorBase as BattleActorChar);
		}
		else
		{
			DebugUtility._0024pdb("ConfigDataBattleSceneActionInfo actor not exists actorId:{0} sceneActionId:{1}", num, _1.ID);
		}
		_0024ATA();
		return true;
	}

	private bool _0024csA(ConfigDataBattleSceneActionInfo _1)
	{
		_0024ATA();
		foreach (int item in _1.Param1)
		{
			BattleActorChar battleActorChar = (BattleActorChar)m_owner._0024pyC()._0024LqC(item);
			if (battleActorChar != null)
			{
				foreach (int item2 in _1.Param2)
				{
					battleActorChar._0024kcC(item2);
				}
			}
			else
			{
				DebugUtility._0024pdb("ConfigDataBattleSceneActionInfo actor not exists actorId:{0} sceneActionId:{1}", item, _1.ID);
			}
		}
		_0024ATA();
		return true;
	}

	private bool _0024CsA(ConfigDataBattleSceneActionInfo _1)
	{
		_0024ATA();
		_0024LtA(_1.Param5);
		_0024ATA();
		return true;
	}

	private bool _0024dsA(ConfigDataBattleSceneActionInfo _1)
	{
		_0024ATA();
		_0024mtA(_1.Param5);
		_0024ATA();
		return true;
	}

	private bool _0024DsA(ConfigDataBattleSceneActionInfo _1, bool _1 = false)
	{
		RepeatedField<int> param = _1.Param1;
		bool flag = _1.GetParam2OrDefault(0) == 1;
		_0024ATA();
		for (int i = 0; i < param.Count; i++)
		{
			int num = param.get_Item(i);
			if (m_compActorContainer._0024LqC(num) is BattleActorChar battleActorChar)
			{
				if (_1)
				{
					if (battleActorChar._0024Ci() || battleActorChar._0024sEC() || battleActorChar._0024QbC())
					{
						continue;
					}
					battleActorChar._0024JaC();
				}
				else
				{
					battleActorChar._0024SEC();
				}
				battleActorChar._0024oab(battleActorChar, flag);
			}
			else
			{
				DebugUtility._0024pdb("ConfigDataBattleSceneActionInfo actor not exists actorId:{0} sceneActionId:{1}", num, _1.ID);
			}
		}
		m_owner._0024RyC()._0024VUC();
		_0024ATA();
		return true;
	}

	private bool _0024esA(ConfigDataBattleSceneActionInfo _1)
	{
		bool flag = _1.GetParam2OrDefault(0) == 1;
		RepeatedField<int> param = _1.Param1;
		bool flag2 = _0024FsA(_1.Param4, 0);
		bool flag3 = _0024FsA(_1.Param4, 1);
		bool flag4 = _0024FsA(_1.Param4, 2);
		HashSet<int> hashSet = new HashSet<int>();
		_0024ATA();
		foreach (BattleGrid item in _0024EsA(_1))
		{
			if (item != null)
			{
				if (flag2)
				{
					_0024gsA(item._0024jH(), param, flag, hashSet);
				}
				if (flag3)
				{
					_0024gsA(item._0024NH(), param, flag, hashSet);
				}
				if (flag4)
				{
					_0024gsA(item._0024oH(), param, flag, hashSet);
				}
			}
		}
		_0024ATA();
		m_owner._0024RyC()._0024VUC();
		return true;
	}

	private IEnumerable<BattleGrid> _0024EsA(ConfigDataBattleSceneActionInfo _1)
	{
		if (_0024fsA(_1))
		{
			return _0024yu._0024hZc();
		}
		List<BattleGrid> list = new List<BattleGrid>(_1.Param3.Count);
		for (int i = 0; i < _1.Param3.Count; i++)
		{
			BattleGrid battleGrid = _0024yu._0024fZc(_1.Param3.get_Item(i)._0024yH());
			if (battleGrid != null)
			{
				list.Add(battleGrid);
			}
		}
		return list;
	}

	private bool _0024fsA(ConfigDataBattleSceneActionInfo _1)
	{
		if (_1.Param3.Count != 1)
		{
			return false;
		}
		GridPosition gridPosition = _1.Param3.get_Item(0);
		if (gridPosition.X != -1)
		{
			return gridPosition.Y == -1;
		}
		return true;
	}

	private bool _0024FsA(IList<int> _1, int _1)
	{
		if (_1.Count == 0)
		{
			return _1 == 0;
		}
		return _1.Contains(_1);
	}

	private void _0024gsA(BattleActorChar _1, IList<int> _1, bool _1, HashSet<int> _1)
	{
		if (_1 != null && (_1.Count <= 0 || _1.Contains((int)_1._0024kbC())) && _1.Add(_1._0024EbC()))
		{
			_1._0024SEC();
			_1._0024oab(_1, _1);
		}
	}

	private bool _0024GsA(ConfigDataBattleSceneActionInfo _1)
	{
		int num = _1.Param2.get_Item(0);
		BattleTeamBase battleTeamBase = m_compActorContainer._0024JqC(num);
		if (battleTeamBase == null)
		{
			if (_1.Param2.Count > 1)
			{
				BattleTeamType battleTeamType = (BattleTeamType)_1.Param2.get_Item(1);
				if (battleTeamType == BattleTeamType.TeamC)
				{
					DebugUtility._0024pdb("ExecActionActorChangeTeam Invalid TeamId:{0}", num);
					return false;
				}
				battleTeamBase = m_compActorContainer._0024DQC(num, battleTeamType);
			}
			if (battleTeamBase == null)
			{
				DebugUtility._0024pdb("ExecActionActorChangeTeam Invalid TeamId:{0}", num);
				return false;
			}
		}
		_0024ATA();
		foreach (int item in _1.Param1)
		{
			BattleActorBase battleActorBase = m_compActorContainer._0024LqC(item);
			if (battleActorBase != null)
			{
				battleActorBase._0024ii(battleTeamBase);
				m_compProcessQueue._0024iAb(battleActorBase);
			}
			else
			{
				DebugUtility._0024pdb("ExecActionActorChangeTeam Invalid ActorId:{0}", item);
			}
		}
		_0024ATA();
		return true;
	}

	private bool _0024hsA(ConfigDataBattleSceneActionInfo _1)
	{
		int num = _1.Param1.get_Item(0);
		int num2 = _1.Param1.get_Item(1);
		int num3 = _1.Param1.get_Item(2);
		int num4 = _1.Param1.get_Item(3);
		int num5 = _1.Param1.get_Item(4);
		Grid2D grid2D = _1.Param3.get_Item(0)._0024yH();
		Grid2D? grid2D2 = null;
		if (_1.Param3.Count > 1)
		{
			grid2D2 = _1.Param3.get_Item(1)._0024yH();
		}
		int num6 = 0;
		if (_1.Param1.Count > 5)
		{
			num6 = _1.Param1.get_Item(5);
		}
		_0024CTA(ProcessType.ProcessType_SummonOnceStart);
		BattleGrid battleGrid = _0024yu._0024fZc(grid2D);
		if (battleGrid != null && battleGrid._0024jH() != null)
		{
			BattleActorChar battleActorChar = battleGrid._0024jH();
			DebugUtility._0024Pdb("[Battle][SceneAction] - Summon action, another actor:{0} alreay on the target grid:{1}.", battleActorChar._0024EbC(), battleGrid.ToString());
		}
		BattleActorBase battleActorBase = m_compActorContainer._0024YqC(BattleActorSourceType.Event, (BattleTeamType)num, num2, num3, num4, num5, null, grid2D, num6);
		bool flag = battleActorBase != null;
		if (flag)
		{
			int? num7 = 0;
			if (_1.Param1.Count > 6)
			{
				num7 = _1.Param1.get_Item(6);
			}
			_0024cTA(battleActorBase, grid2D2, num7);
			battleActorBase._0024IaC();
			int num8 = _0024JsA(_1, 0);
			if (num8 == 0)
			{
				battleActorBase._0024dbC(num8);
			}
			m_owner._0024RyC()._0024VUC();
			_0024MTA(battleActorBase as BattleActorChar);
		}
		_0024CTA(ProcessType.ProcessType_SummonOnceEnd);
		if (flag)
		{
			return true;
		}
		DebugUtility._0024pdb("ConfigDataBattleSceneActionInfo actor not exists actorId:{0} sceneActionId:{1}", num6, _1.ID);
		return false;
	}

	private bool _0024HsA(ConfigDataBattleSceneActionInfo _1)
	{
		int count = _1.Param10.Count;
		if (count == 0 || _1.Param3.Count != count || _1.Param7.Count != count || (_1.Param11.Count != 0 && _1.Param11.Count != count) || (_1.Param13.Count != 0 && _1.Param13.Count != count) || (_1.Param15.Count != 0 && _1.Param15.Count != count) || (_1.Param16.Count != 0 && _1.Param16.Count != count))
		{
			DebugUtility._0024Pdb("SummonTemporaryActor params count invalid sceneActionId:{0}", _1.ID);
			return false;
		}
		bool result = true;
		_0024ATA();
		ActionProcessSummonGroupStart actionProcessSummonGroupStart = ProcessFactory._0024pZA<ActionProcessSummonGroupStart>(ProcessType.ProcessType_SummonGroupStart);
		actionProcessSummonGroupStart.m_focusCamera = _1.Param12 > 0;
		_0024ktA(actionProcessSummonGroupStart);
		for (int i = 0; i < count; i++)
		{
			int num = _1.Param10.get_Item(i);
			BattleActorChar battleActorChar = null;
			foreach (BattleActorBase item in m_compActorContainer._0024qqC())
			{
				if (item._0024EbC() == num)
				{
					battleActorChar = item as BattleActorChar;
					break;
				}
			}
			if (battleActorChar == null || !battleActorChar._0024Ci() || battleActorChar._0024QbC())
			{
				DebugUtility._0024pdb("SummonTemporaryActor stashed actor not exists actorId:{0} sceneActionId:{1}", num, _1.ID);
				result = false;
				continue;
			}
			Grid2D grid2D = _1.Param3.get_Item(i)._0024yH();
			BattleGrid battleGrid = _0024yu._0024fZc(grid2D);
			bool flag = _1.Param16.Count > i && _1.Param16.get_Item(i).X > 0;
			if (battleActorChar._0024LI() && !flag)
			{
				List<BattleGrid> list = new List<BattleGrid>();
				for (int j = -1; j <= 1; j++)
				{
					for (int k = -1; k <= 1; k++)
					{
						BattleGrid battleGrid2 = _0024yu._0024fZc(new Grid2D(grid2D.X + j, grid2D.Y + k));
						if (battleGrid2 != null)
						{
							list.Add(battleGrid2);
						}
					}
				}
				foreach (BattleGrid item2 in list)
				{
					_0024IsA(item2, list);
					_0024jsA(item2, list);
				}
			}
			if (!battleActorChar._0024NI(battleGrid))
			{
				battleGrid = battleActorChar._0024dj(grid2D);
			}
			if (battleGrid == null)
			{
				DebugUtility._0024pdb("SummonTemporaryActor no stayable grid actorId:{0} sceneActionId:{1}", num, _1.ID);
				result = false;
				continue;
			}
			Grid2D grid2D2 = battleActorChar._0024pbC();
			BattleDir battleDir = battleActorChar._0024PbC();
			battleActorChar._0024obC(battleGrid._0024dH());
			m_compActorContainer._0024AQC(battleActorChar);
			if (m_compActorContainer._0024LqC(num) != battleActorChar)
			{
				battleActorChar._0024obC(grid2D2);
				battleActorChar._0024ObC(battleDir);
				result = false;
				continue;
			}
			battleActorChar._0024ObC(battleDir);
			_0024CTA(ProcessType.ProcessType_SummonOnceStart);
			if (_1.Param13.Count > i)
			{
				battleActorChar._0024eDC((BtName)_1.Param13.get_Item(i));
			}
			Grid2D value = _1.Param7.get_Item(i)._0024yH();
			int value2 = ((_1.Param11.Count <= i) ? 1 : _1.Param11.get_Item(i));
			_0024cTA(battleActorChar, value, value2);
			battleActorChar._0024jaC();
			battleActorChar._0024MaC();
			if (_1.Param15.Count > i && _1.Param15.get_Item(i) == 0)
			{
				battleActorChar._0024dbC(0);
				battleActorChar._0024pEC(_1: true);
			}
			battleActorChar._0024TI();
			_0024MTA(battleActorChar);
			_0024CTA(ProcessType.ProcessType_SummonOnceEnd);
		}
		_0024CTA(ProcessType.ProcessType_SummonGroupEnd);
		m_owner._0024RyC()._0024VUC();
		_0024ATA();
		return result;
	}

	private bool _0024isA(ConfigDataBattleSceneActionInfo _1, bool _1 = false)
	{
		List<BattleGrid> destGridList = new List<BattleGrid>();
		bool flag = true;
		int count = _1.Param1.Count;
		if (count != _1.Param2.Count || count != _1.Param4.Count || count != _1.Param6.Count || count != _1.Param8.Count || count != _1.Param9.Count)
		{
			flag = false;
		}
		if (_1)
		{
			flag &= _1.Param3.Count == _1.Param7.Count;
		}
		else if (count != _1.Param3.Count || count != _1.Param7.Count)
		{
			flag = false;
		}
		if (!flag)
		{
			DebugUtility._0024Pdb("ConfigDataBattleSceneActionInfo error summonCharKindCount uneuqals other params count sceneActionId:{0}", _1.ID);
			return false;
		}
		_0024ATA();
		List<Grid2D> list = new List<Grid2D>();
		List<Grid2D> list2 = new List<Grid2D>();
		for (int i = 0; i < _1.Param3.Count; i++)
		{
			list.Add(new Grid2D(_1.Param3.get_Item(i).X, _1.Param3.get_Item(i).Y));
			list2.Add(new Grid2D(_1.Param7.get_Item(i).X, _1.Param7.get_Item(i).Y));
		}
		ActionProcessSummonGroupStart actionProcessSummonGroupStart = ProcessFactory._0024pZA<ActionProcessSummonGroupStart>(ProcessType.ProcessType_SummonGroupStart);
		actionProcessSummonGroupStart.m_focusCamera = _1.Param12 > 0;
		_0024ktA(actionProcessSummonGroupStart);
		for (int j = 0; j < count; j++)
		{
			int num = _1.Param1.get_Item(j);
			int num2 = _1.Param2.get_Item(j);
			int num3 = _1.Param4.get_Item(j);
			int num4 = _0024aU.DefaultNpcLevel + _1.Param6.get_Item(j);
			int num5 = _1.Param8.get_Item(j);
			int num6 = _1.Param9.get_Item(j);
			int[] array = new int[num6];
			if (_1.Param10.Count > j)
			{
				int num7 = _1.Param10.get_Item(j);
				if (num7 > 0)
				{
					for (int k = 0; k < num6; k++)
					{
						array[k] = num7 + k;
					}
				}
			}
			int? num8 = 0;
			if (_1.Param11.Count > j)
			{
				num8 = _1.Param11.get_Item(j);
			}
			ConfigDataCharacterInfo charInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(num3);
			if (charInfo == null)
			{
				DebugUtility._0024Pdb("ConfigDataBattleSceneActionInfo ExecActionSummonNear charInfo is null actorId:{0} sceneActionId:{1}", num3, _1.ID);
				continue;
			}
			int index = (_1 ? m_compBasicCtx._0024jzc(list.Count) : j);
			Grid2D? grid2D = list2.get_Item(index);
			Grid2D grid2D2 = list.get_Item(index);
			bool isForcePosition = false;
			if (_1.Param16.Count > j)
			{
				isForcePosition = _1.Param16.get_Item(j).X > 0;
			}
			bool isBoss = charInfo.IsGiantism;
			if (isBoss && !isForcePosition)
			{
				List<BattleGrid> list3 = new List<BattleGrid>();
				for (int l = -1; l <= 1; l++)
				{
					for (int m = -1; m <= 1; m++)
					{
						Grid2D grid2D3 = new Grid2D(grid2D2.X + l, grid2D2.Y + m);
						BattleGrid battleGrid = _0024yu._0024fZc(grid2D3);
						if (battleGrid == null)
						{
							return false;
						}
						list3.Add(battleGrid);
					}
				}
				foreach (BattleGrid item in list3)
				{
					_0024IsA(item, list3);
					_0024jsA(item, list3);
				}
			}
			BattleGrid[,] array2 = _0024yu._0024GZc();
			int num9 = 0;
			destGridList.Clear();
			GridUtility._0024Df(array2, grid2D2, num6, (BattleGrid battleGrid2) =>
			{
				if (isBoss && !isForcePosition)
				{
					if (battleGrid2 == null || destGridList.Contains(battleGrid2) || battleGrid2._0024jH() != null || !battleGrid2._0024FH(charInfo.MoveType))
					{
						return false;
					}
					for (int n = -1; n <= 1; n++)
					{
						for (int num12 = -1; num12 <= 1; num12++)
						{
							if (n != 0 || num12 != 0)
							{
								Grid2D grid2D5 = new Grid2D(battleGrid2._0024YZc() + n, battleGrid2._0024zZc() + num12);
								BattleGrid battleGrid3 = _0024yu._0024fZc(grid2D5);
								if (battleGrid3 == null)
								{
									return false;
								}
								if (destGridList.Contains(battleGrid2) || battleGrid3._0024jH() != null || !battleGrid3._0024FH(charInfo.MoveType))
								{
									return false;
								}
							}
						}
					}
					destGridList.Add(battleGrid2);
					return true;
				}
				if (battleGrid2 != null && !destGridList.Contains(battleGrid2) && battleGrid2._0024jH() == null && battleGrid2._0024FH(charInfo.MoveType))
				{
					destGridList.Add(battleGrid2);
					return true;
				}
				return false;
			});
			BtName btName = BtName.BtName_Null;
			if (_1.Param13.Count > j)
			{
				btName = (BtName)_1.Param13.get_Item(j);
			}
			for (int num10 = 0; num10 < destGridList.Count; num10++)
			{
				Grid2D grid2D4 = destGridList.get_Item(num10)._0024dH();
				_0024CTA(ProcessType.ProcessType_SummonOnceStart);
				BattleActorBase battleActorBase = m_compActorContainer._0024YqC(BattleActorSourceType.Event, (BattleTeamType)num, num2, num3, num4, num5, null, grid2D4, array[num10]);
				if (battleActorBase != null)
				{
					battleActorBase._0024eDC(btName);
					_0024cTA(battleActorBase, grid2D, num8);
					battleActorBase._0024IaC();
					int num11 = _0024JsA(_1, num10);
					if (num11 == 0)
					{
						battleActorBase._0024dbC(num11);
					}
					_0024MTA(battleActorBase as BattleActorChar);
					num9++;
				}
				_0024CTA(ProcessType.ProcessType_SummonOnceEnd);
				if (num9 >= num6)
				{
					break;
				}
			}
		}
		_0024CTA(ProcessType.ProcessType_SummonGroupEnd);
		_0024ATA();
		m_owner._0024RyC()._0024VUC();
		return true;
	}

	private void _0024IsA(BattleGrid _1, List<BattleGrid> _1)
	{
		BattleActorChar actorChar = _1._0024jH();
		if (actorChar == null)
		{
			return;
		}
		List<BattleGrid> otherGridList = new List<BattleGrid>();
		Grid2D grid2D = new Grid2D(_1._0024dH().X, _1._0024dH().Y);
		GridUtility._0024Df(_0024yu._0024GZc(), grid2D, 1, (BattleGrid battleGrid2) =>
		{
			if (_1.Contains(battleGrid2))
			{
				return false;
			}
			if (!otherGridList.Contains(battleGrid2) && battleGrid2 != actorChar._0024WbC() && actorChar._0024NI(battleGrid2))
			{
				otherGridList.Add(battleGrid2);
				return true;
			}
			return false;
		});
		if (otherGridList.Count == 0)
		{
			DebugUtility._0024Pdb("MoveCharOnTheGridToOtherPos fail, actor:{0}, grid:{1}", actorChar._0024EbC(), _1);
		}
		else
		{
			BattleGrid battleGrid = otherGridList.get_Item(0);
			_0024yu._0024LZc(actorChar, battleGrid._0024dH(), null, true, false);
			actorChar._0024wZA(actorChar, battleGrid._0024dH(), _1: true, 0, 0);
			actorChar._0024nDC(actorChar);
		}
	}

	private void _0024jsA(BattleGrid _1, List<BattleGrid> _1)
	{
		BattleActorFacilitie facilitie = _1._0024NH();
		if (facilitie == null || facilitie.Config.CanNotGrowAtTheFootOfChar == 0)
		{
			return;
		}
		List<BattleGrid> otherGridList = new List<BattleGrid>();
		Grid2D grid2D = new Grid2D(_1._0024dH().X, _1._0024dH().Y);
		GridUtility._0024Df(_0024yu._0024GZc(), grid2D, 1, (BattleGrid battleGrid2) =>
		{
			if (_1.Contains(battleGrid2))
			{
				return false;
			}
			if (!otherGridList.Contains(battleGrid2) && battleGrid2 != facilitie._0024WbC() && facilitie._0024NI(battleGrid2))
			{
				otherGridList.Add(battleGrid2);
				return true;
			}
			return false;
		});
		if (otherGridList.Count == 0)
		{
			DebugUtility._0024Pdb("MoveFacilitieOnTheGridToOtherPos fail, actor:{0}, grid:{1}", facilitie._0024EbC(), _1);
		}
		else
		{
			BattleGrid battleGrid = otherGridList.get_Item(0);
			_0024yu._0024LZc(facilitie, battleGrid._0024dH(), null, true, false);
			facilitie._0024QBA(battleGrid);
			facilitie._0024wZA(facilitie, battleGrid._0024dH(), _1: true, 0, 0);
			facilitie._0024nDC(facilitie);
		}
	}

	private int _0024JsA(ConfigDataBattleSceneActionInfo _1, int _1)
	{
		switch (_1.ActionType)
		{
		case BattleSceneActionType.BattleSceneActionType_Summon:
			if (_1.Param1.Count > 7)
			{
				return _1.Param1.get_Item(7);
			}
			return 1;
		case BattleSceneActionType.BattleSceneActionType_SummonNear:
		case BattleSceneActionType.BattleSceneActionType_SummonNearRandom:
		case BattleSceneActionType.BattleSceneActionType_SummonCopyActor:
		case BattleSceneActionType.BattleSceneActionType_SummonCopyActorByPos:
		case BattleSceneActionType.BattleSceneActionType_SummonCopyActorByBuf:
			if (_1.Param15.Count > _1)
			{
				return _1.Param15.get_Item(_1);
			}
			return 1;
		default:
			return 1;
		}
	}

	private bool _0024ksA(ConfigDataBattleSceneActionInfo _1)
	{
		int num = _1.Param1.get_Item(0);
		int num2 = _1.Param1.get_Item(1);
		int num3 = _1.Param1.get_Item(2);
		int num4 = (_1.Param3.Count + 1) / 2;
		if (num4 <= 0)
		{
			return false;
		}
		int num5 = 0;
		if (_1.Param1.Count > 3)
		{
			num5 = _1.Param1.get_Item(3);
		}
		int num6 = -1;
		if (_1.Param1.Count > 4)
		{
			num6 = _1.Param1.get_Item(4);
		}
		int? num7 = 0;
		if (_1.Param1.Count > 5)
		{
			num7 = _1.Param1.get_Item(5);
		}
		BattleDir battleDir = BattleDir.BattleDir_Up;
		if (_1.Param2.Count > 0)
		{
			battleDir = (BattleDir)_1.Param2.get_Item(0);
		}
		_0024CTA(ProcessType.ProcessType_SummonGroupStart);
		for (int i = 0; i < num4; i++)
		{
			Grid2D grid2D = _1.Param3.get_Item(i)._0024yH();
			Grid2D? grid2D2 = null;
			if (_1.Param3.Count > i + num4)
			{
				grid2D2 = _1.Param3.get_Item(i + num4)._0024yH();
			}
			_0024CTA(ProcessType.ProcessType_SummonOnceStart);
			BattleActorFacilitie battleActorFacilitie = m_compActorContainer._0024zPC(BattleActorSourceType.Event, num, num2, num3, grid2D, battleDir, num5 + i, num6);
			if (battleActorFacilitie != null)
			{
				_0024ATA();
				_0024cTA(battleActorFacilitie, grid2D2, num7);
				_0024ATA();
				battleActorFacilitie._0024IaC();
				_0024MTA(battleActorFacilitie);
			}
			else
			{
				DebugUtility._0024pdb("SummonFacilitie actor not exists actorId:{0} sceneActionId:{1}", num5, _1.ID);
			}
			_0024CTA(ProcessType.ProcessType_SummonOnceEnd);
		}
		_0024CTA(ProcessType.ProcessType_SummonGroupEnd);
		m_owner._0024RyC()._0024VUC();
		return true;
	}

	private bool _0024KsA(ConfigDataBattleSceneActionInfo _1)
	{
		int num = _1.Param1.get_Item(0);
		int count = _1.Param3.Count;
		if (count <= 0)
		{
			return false;
		}
		int num2 = 0;
		if (_1.Param1.Count > 1)
		{
			num2 = _1.Param1.get_Item(1);
		}
		int num3 = -1;
		if (_1.Param1.Count > 2)
		{
			num3 = _1.Param1.get_Item(2);
		}
		int? num4 = 0;
		if (_1.Param1.Count > 3)
		{
			num4 = _1.Param1.get_Item(3);
		}
		int num5 = 0;
		if (_1.Param2.Count > 0)
		{
			num5 = _1.Param2.get_Item(0);
		}
		_0024CTA(ProcessType.ProcessType_SummonGroupStart);
		switch (num5)
		{
		case 0:
		{
			for (int num10 = 0; num10 < count; num10++)
			{
				Grid2D grid2D3 = _1.Param3.get_Item(num10)._0024yH();
				_0024lsA(num, grid2D3, num3, num2 + num10, num4, _1.ID);
			}
			break;
		}
		case 1:
		{
			if (count < 2)
			{
				return false;
			}
			int num6 = 1;
			if (_1.Param4.Count > 0)
			{
				num6 = _1.Param4.get_Item(0);
			}
			Grid2D grid2D = _1.Param3.get_Item(0)._0024yH();
			Grid2D grid2D2 = _1.Param3.get_Item(1)._0024yH();
			int num7 = 0;
			HashSet<int> hashSet = new HashSet<int>();
			for (int i = grid2D.m_x; i <= grid2D2.m_x; i++)
			{
				for (int j = 0; j < num6; j++)
				{
					int item = Grid2D._0024ffb(i, grid2D.m_y + j);
					if (!hashSet.Contains(item))
					{
						hashSet.Add(item);
						_0024lsA(num, new Grid2D(i, grid2D.m_y + j), num3, num2 + num7++, num4, _1.ID, _1: false);
					}
				}
			}
			for (int k = grid2D.m_y + num6; k <= grid2D2.m_y - num6; k++)
			{
				for (int l = 0; l < num6; l++)
				{
					int item2 = Grid2D._0024ffb(grid2D.m_x + l, k);
					if (!hashSet.Contains(item2))
					{
						hashSet.Add(item2);
						_0024lsA(num, new Grid2D(grid2D.m_x + l, k), num3, num2 + num7++, num4, _1.ID, _1: false);
					}
				}
			}
			for (int m = grid2D.m_y + num6; m <= grid2D2.m_y - num6; m++)
			{
				for (int n = 0; n < num6; n++)
				{
					int item3 = Grid2D._0024ffb(grid2D2.m_x - n, m);
					if (!hashSet.Contains(item3))
					{
						hashSet.Add(item3);
						_0024lsA(num, new Grid2D(grid2D2.m_x - n, m), num3, num2 + num7++, num4, _1.ID, _1: false);
					}
				}
			}
			for (int num8 = grid2D.m_x; num8 <= grid2D2.m_x; num8++)
			{
				for (int num9 = 0; num9 < num6; num9++)
				{
					int item4 = Grid2D._0024ffb(num8, grid2D2.m_y - num9);
					if (!hashSet.Contains(item4))
					{
						hashSet.Add(item4);
						_0024lsA(num, new Grid2D(num8, grid2D2.m_y - num9), num3, num2 + num7++, num4, _1.ID, _1: false);
					}
				}
			}
			break;
		}
		}
		_0024CTA(ProcessType.ProcessType_SummonGroupEnd);
		m_owner._0024RyC()._0024VUC();
		return true;
	}

	private void _0024lsA(int _1, Grid2D _1, int _1, int _1, int? _1, int _1, bool _1 = true)
	{
		_0024CTA(ProcessType.ProcessType_SummonOnceStart);
		BattleActorGroundBuf battleActorGroundBuf = m_compActorContainer._0024ZPC(BattleActorSourceType.Event, 7, 0, _1, _1, _1, _1);
		if (battleActorGroundBuf != null)
		{
			_0024ATA();
			_0024cTA(battleActorGroundBuf, null, _1);
			_0024ATA();
			battleActorGroundBuf._0024IaC();
			_0024MTA(battleActorGroundBuf);
		}
		else if (_1)
		{
			DebugUtility._0024Pdb("SummonGroundBuf actor:{2} failed or exist actorId:{0} sceneActionId:{1}", _1, _1, _1);
		}
		_0024CTA(ProcessType.ProcessType_SummonOnceEnd);
	}

	private bool _0024LsA(ConfigDataBattleSceneActionInfo _1)
	{
		BattleCamp battleCamp = (BattleCamp)_1.Param1.get_Item(0);
		ConfigDataWinCondAndDesc configDataWinCondAndDesc = ConfigDataLoader.Instance.GetConfigDataWinCondAndDesc(_1.Param2.get_Item(0));
		_0024Yu._0024PVC(battleCamp, configDataWinCondAndDesc);
		ActionProcessChangeWinCondAndDesc actionProcessChangeWinCondAndDesc = ProcessFactory._0024pZA<ActionProcessChangeWinCondAndDesc>(ProcessType.ProcessType_ChangeWinCondAndDesc);
		actionProcessChangeWinCondAndDesc.m_battleCamp = battleCamp;
		actionProcessChangeWinCondAndDesc.m_winCondAndDesc = configDataWinCondAndDesc;
		m_compProcessQueue._0024dZc(actionProcessChangeWinCondAndDesc);
		return true;
	}

	private bool _0024msA(ConfigDataBattleSceneActionInfo _1)
	{
		int num = _1.Param1.get_Item(0);
		int num2 = _1.Param2.get_Item(0);
		int num3 = _1.Param4.get_Item(0);
		bool flag = _1.Param6.Count <= 0 || _1.Param6.get_Item(0) > 0;
		ConfigDataBattleEventTriggerInfo configDataBattleEventTriggerInfo = ConfigDataLoader.Instance.GetConfigDataBattleEventTriggerInfo(num3);
		if (configDataBattleEventTriggerInfo == null)
		{
			DebugUtility._0024Pdb("BattleCompSceneActionHandler::ExecActionAddDelayBattleEventTrigger fail triggerInfo is null triggerId:{0}", num3);
			return false;
		}
		DelayBattleEventTrigger delayBattleEventTrigger = new DelayBattleEventTrigger(configDataBattleEventTriggerInfo, m_owner._0024RyC()._0024gUC() + num, num2);
		m_compEventTrigger._0024nTC(delayBattleEventTrigger, flag);
		return true;
	}

	private bool _0024MsA(ConfigDataBattleSceneActionInfo _1)
	{
		int num = _1.Param1.get_Item(0);
		bool flag = _1.Param2.get_Item(0) == 1;
		bool flag2 = _1.Param4.Count > 0 && _1.Param4.get_Item(0) == 1;
		ConfigDataBattleEventTriggerInfo configDataBattleEventTriggerInfo = ConfigDataLoader.Instance.GetConfigDataBattleEventTriggerInfo(num);
		if (configDataBattleEventTriggerInfo == null)
		{
			DebugUtility._0024Pdb("BattleCompSceneActionHandler::ExecActionAddDelayBattleEventTrigger fail triggerInfo is null triggerId:{0}", num);
			return false;
		}
		BattleEventTrigger battleEventTrigger = new BattleEventTrigger(configDataBattleEventTriggerInfo);
		if (flag)
		{
			m_compEventTrigger._0024NTC(battleEventTrigger, flag2);
		}
		else
		{
			m_compEventTrigger._0024nTC(battleEventTrigger, flag2);
		}
		return true;
	}

	private bool _0024nsA(ConfigDataBattleSceneActionInfo _1)
	{
		m_compBasicCtx._0024szc(_1.Param1.get_Item(0), _1.Param2.get_Item(0));
		return true;
	}

	private bool _0024NsA(ConfigDataBattleSceneActionInfo _1)
	{
		m_compBasicCtx._0024tzc(_1.Param1.get_Item(0), _1.Param2.get_Item(0));
		_0024EyA(new BattleEventOnBattleCtxTempParamSet(_1.Param1.get_Item(0), _1.Param2.get_Item(0)));
		return true;
	}

	private bool _0024osA(ConfigDataBattleSceneActionInfo _1)
	{
		int index = m_compBasicCtx._0024jzc(_1.Param2.Count);
		m_compBasicCtx._0024tzc(_1.Param1.get_Item(0), _1.Param2.get_Item(index));
		_0024EyA(new BattleEventOnBattleCtxTempParamSet(_1.Param1.get_Item(0), _1.Param2.get_Item(index)));
		return true;
	}

	private bool _0024OsA(ConfigDataBattleSceneActionInfo _1)
	{
		m_compBasicCtx._0024uzc(_1.Param1.get_Item(0), _1.Param2.get_Item(0));
		int num = m_compBasicCtx._0024Tzc(_1.Param1.get_Item(0));
		_0024EyA(new BattleEventOnBattleCtxTempParamSet(_1.Param1.get_Item(0), num));
		return true;
	}

	private bool _0024psA(ConfigDataBattleSceneActionInfo _1)
	{
		List<BattleActorChar> list = new List<BattleActorChar>();
		if (_1.Param1.Count > 0 && _1.Param1.get_Item(0) != 0)
		{
			BattleTeamType battleTeamType = (BattleTeamType)_1.Param1.get_Item(0);
			list = new List<BattleActorChar>();
			foreach (BattleActorChar item in m_compActorContainer._0024MqC(battleTeamType))
			{
				if (item != null)
				{
					list.Add(item);
				}
			}
		}
		else
		{
			RepeatedField<int> param = _1.Param2;
			if (param.Count > 0)
			{
				list = new List<BattleActorChar>(param.Count);
			}
			foreach (int item2 in param)
			{
				BattleActorChar battleActorChar = m_compActorContainer._0024mqC(item2);
				if (battleActorChar != null)
				{
					list.Add(battleActorChar);
				}
			}
		}
		if (list.Count > 0)
		{
			m_compProcessQueue._0024bab();
			foreach (BattleActorChar item3 in list)
			{
				if (!item3._0024LbC())
				{
					item3._0024qI();
					m_compProcessQueue._0024XZA(item3, item3, 0, 0);
				}
			}
			m_compProcessQueue._0024bab();
		}
		return true;
	}

	private bool _0024PsA(ConfigDataBattleSceneActionInfo _1)
	{
		List<BattleActorChar> list = new List<BattleActorChar>();
		if (_1.Param2.Count > 0)
		{
			list = new List<BattleActorChar>();
			foreach (int item in _1.Param2)
			{
				foreach (BattleActorChar item2 in m_compActorContainer._0024MqC((BattleTeamType)item))
				{
					if (item2 != null)
					{
						list.Add(item2);
					}
				}
			}
		}
		else
		{
			list.AddRange(m_compActorContainer._0024oqC());
		}
		foreach (BattleActorChar item3 in list)
		{
			if (item3 is BattleActorWeatherBuf battleActorWeatherBuf && _1.Param1.Contains(battleActorWeatherBuf.Config.ID))
			{
				battleActorWeatherBuf._0024LcA(_1.Param6.get_Item(0), _1: true);
			}
		}
		return true;
	}

	private bool _0024qsA(ConfigDataBattleSceneActionInfo _1)
	{
		int num = 0;
		if (_1.Param1.Count > 0)
		{
			num = _1.Param1.get_Item(0);
		}
		_0024ATA();
		_0024OtA(_1.Param3.get_Item(0), num, _1.Param12 == 1);
		_0024ATA();
		return true;
	}

	private bool _0024QsA(ConfigDataBattleSceneActionInfo _1)
	{
		int num = 0;
		int num2 = 0;
		if (_1.Param1.Count > 0)
		{
			num = _1.Param1.get_Item(0);
		}
		if (_1.Param2.Count > 0)
		{
			num2 = _1.Param2.get_Item(0);
		}
		_0024ATA();
		_0024ptA(num2, num, _1.Param12 == 1);
		_0024ATA();
		return true;
	}

	private bool _0024rsA(ConfigDataBattleSceneActionInfo _1)
	{
		int num = 0;
		if (_1.Param1.Count > 0)
		{
			num = _1.Param1.get_Item(0);
		}
		_0024ATA();
		_0024NtA(_1.Param3.get_Item(0), num, _1.Param12 == 1);
		_0024ATA();
		return true;
	}

	private bool _0024RsA(ConfigDataBattleSceneActionInfo _1)
	{
		ActionProcessSceneActorBlood actionProcessSceneActorBlood = ProcessFactory._0024pZA<ActionProcessSceneActorBlood>(ProcessType.ProcessType_SceneActorBlood);
		actionProcessSceneActorBlood.m_isShowSceneBlood = _1.GetParam1OrDefault(0, 1) == 1;
		if (_1.Param2.Count > 0)
		{
			actionProcessSceneActorBlood.m_actorIds.Clear();
			actionProcessSceneActorBlood.m_actorIds.AddRange(_1.Param2);
		}
		_0024ATA();
		_0024ktA(actionProcessSceneActorBlood);
		_0024ATA();
		return true;
	}

	private bool _0024ssA()
	{
		ActionProcessResumeActorMaterial actionProcessResumeActorMaterial = ProcessFactory._0024pZA<ActionProcessResumeActorMaterial>(ProcessType.ProcessType_ResumeActorMaterial);
		_0024ATA();
		_0024ktA(actionProcessResumeActorMaterial);
		_0024ATA();
		return true;
	}

	private bool _0024SsA(ConfigDataBattleSceneActionInfo _1, bool _1 = false)
	{
		BattleActorChar battleActorChar = (BattleActorChar)m_owner._0024pyC()._0024LqC(_1.Param1.get_Item(0));
		if (battleActorChar != null)
		{
			GridPosition gridPosition = _1.Param3.get_Item(_1.Param3.Count - 1);
			BattleGrid battleGrid = _0024yu._0024EZc(gridPosition.X, gridPosition.Y);
			if (!_1 && _1.Param3.Count > 0 && battleGrid != null && battleGrid._0024jH() != null)
			{
				BattleActorChar battleActorChar2 = battleGrid._0024jH();
				DebugUtility._0024Pdb("[Battle][SceneAction] - ActorMove action, another actor:{0} alreay on the target grid:{1}.", battleActorChar2._0024EbC(), battleGrid.ToString());
			}
			_0024tsA(battleActorChar, battleGrid);
			_0024ATA();
			List<ActionProcess> list = new List<ActionProcess>();
			battleActorChar._0024yEC(_1.Param3, list, _1.Param12, _1);
			if (_1.Param7.Count > 0)
			{
				GridPosition gridPosition2 = _1.Param7.get_Item(0);
				_0024ATA();
				_0024qtA(battleActorChar, new Grid2D(gridPosition2.X, gridPosition2.Y));
				_0024ATA();
			}
			_0024KtA(list);
			_0024ATA();
			_0024MTA(battleActorChar);
			_0024JTA();
		}
		return true;
	}

	private void _0024tsA(BattleActorChar _1, BattleGrid _1)
	{
		if (_1 == null || _1 == null || _1._0024fH(_1))
		{
			return;
		}
		BattleActorFacilitie battleActorFacilitie = _1._0024NH();
		if (battleActorFacilitie == null)
		{
			return;
		}
		BattleFacilitieState currentState = battleActorFacilitie.CurrentState;
		if (currentState == null)
		{
			return;
		}
		int gridModify = currentState.Config.GridModify;
		if (gridModify > 0)
		{
			ConfigDataBattleGridTypeInfo configDataBattleGridTypeInfo = ConfigDataLoader.Instance.GetConfigDataBattleGridTypeInfo(gridModify);
			if (!_1._0024oI(configDataBattleGridTypeInfo))
			{
				battleActorFacilitie._0024SEC();
				battleActorFacilitie._0024oab(battleActorFacilitie, false);
				_0024ATA();
				_0024ltA();
				DebugUtility._0024Odb("TryDestroyUnStayableFacility, actor id:{0}, char id:{1}, pos:{2}", _1._0024EbC(), _1._0024QeC(), _1.ToString());
			}
		}
	}

	private bool _0024TsA(ConfigDataBattleSceneActionInfo _1)
	{
		int num = _1.Param2.get_Item(0);
		if (num == 0)
		{
			return true;
		}
		for (int i = 0; i < _1.Param1.Count; i++)
		{
			BattleActorBase battleActorBase = m_compActorContainer._0024LqC(_1.Param1.get_Item(i));
			_0024vsA(battleActorBase as BattleActorChar, num);
		}
		_0024ltA();
		return true;
	}

	private bool _0024usA(ConfigDataBattleSceneActionInfo _1)
	{
		int num = _1.Param1.get_Item(0);
		RepeatedField<int> param = _1.Param2;
		if (num == 0)
		{
			return true;
		}
		List<BattleGrid> list = new List<BattleGrid>();
		if (_1.Param3.Count == 0)
		{
			list.AddRange(_0024yu._0024hZc());
		}
		else
		{
			foreach (GridPosition item in _1.Param3)
			{
				BattleGrid battleGrid = _0024yu._0024EZc(item.X, item.Y);
				if (battleGrid == null)
				{
					DebugUtility._0024Pdb("ExecHurtActorHpPercentByGridPosition fail battleGrid is not exist sceneActionId:{0}", _1.ID);
				}
				else
				{
					list.Add(battleGrid);
				}
			}
		}
		List<BattleActorChar> list2 = new List<BattleActorChar>();
		foreach (BattleGrid item2 in list)
		{
			if (item2 != null)
			{
				BattleActorChar battleActorChar = item2._0024jH();
				if (battleActorChar != null && !list2.Contains(battleActorChar) && (param.Count <= 0 || param.Contains((int)battleActorChar._0024kbC())))
				{
					_0024vsA(battleActorChar, num);
					list2.Add(battleActorChar);
				}
			}
		}
		_0024ltA();
		return true;
	}

	private bool _0024UsA(ConfigDataBattleSceneActionInfo _1)
	{
		int num = _1.Param1.get_Item(0);
		if (num == 0)
		{
			return true;
		}
		int num2 = _1.Param2.get_Item(0);
		bool sortByHpPercentAsc = _1.Param4.get_Item(0) == 1;
		List<BattleActorChar> list = new List<BattleActorChar>();
		foreach (BattleActorChar item in m_compActorContainer._0024NqC())
		{
			if (item._0024QeC() == num)
			{
				list.Add(item);
			}
		}
		list.Sort((BattleActorChar battleActorChar, BattleActorChar battleActorChar2) =>
		{
			if (battleActorChar.GetHpPercent() > battleActorChar2.GetHpPercent())
			{
				if (!sortByHpPercentAsc)
				{
					return -1;
				}
				return 1;
			}
			return (battleActorChar.GetHpPercent() < battleActorChar2.GetHpPercent()) ? ((!sortByHpPercentAsc) ? 1 : (-1)) : (battleActorChar._0024EbC() - battleActorChar2._0024EbC());
		});
		int num3 = 0;
		m_compProcessQueue._0024bab();
		foreach (BattleActorChar item2 in list)
		{
			int currHp = item2.GetCurrHp();
			if (currHp > 0)
			{
				ActorBufTriggerHelper._0024dU(item2, item2, currHp);
			}
			num3++;
			if (num3 >= num2)
			{
				break;
			}
		}
		m_compProcessQueue._0024bab();
		_0024ltA();
		return true;
	}

	private void _0024vsA(BattleActorChar _1, int _1)
	{
		if (_1 != 0 && _1 != null)
		{
			int num = (int)(long)Fix64.Ceiling(new Fix64(_1._0024dBC()) * (new Fix64(_1) / Formula.Fix64_10000));
			if (num > 0)
			{
				ActorBufTriggerHelper._0024dU(_1, _1, num);
			}
			else if (num < 0)
			{
				ActorBufTriggerHelper._0024eU(_1, _1, -num);
			}
		}
	}

	private bool _0024VsA(ConfigDataBattleSceneActionInfo _1, bool _1 = false)
	{
		return _0024xsA(_1.ID, _1.Param1, _1.Param3, _1.Param7, _1: false, _1.Param12, _1);
	}

	private bool _0024wsA()
	{
		return _0024XsA();
	}

	private bool _0024WsA(ConfigDataBattleSceneActionInfo _1, bool _1 = false)
	{
		return _0024xsA(_1.ID, _1.Param1, _1.Param3, _1.Param7, _1: true, _1.Param12, _1);
	}

	private bool _0024xsA(int _1, IList<int> _1, IList<GridPosition> _1, IList<GridPosition> _1, bool _1, int _1, bool _1 = false)
	{
		_0024ATA();
		List<ActionProcess> list = new List<ActionProcess>();
		for (int i = 0; i < _1.Count; i++)
		{
			int num = _1.get_Item(i);
			GridPosition gridPosition = _1.get_Item(i);
			BattleActorChar battleActorChar = (BattleActorChar)m_owner._0024pyC()._0024LqC(num);
			if (battleActorChar == null)
			{
				continue;
			}
			BattleGrid battleGrid = _0024yu._0024EZc(gridPosition.X, gridPosition.Y);
			if (!_1 && battleGrid != null && battleGrid._0024jH() != null)
			{
				BattleActorChar battleActorChar2 = battleGrid._0024jH();
				if (_1)
				{
					DebugUtility._0024Pdb("[Battle][SceneAction {0}] - MultiActorBackMove action actorId={1}, another actor:{2} alreay on the target grid:{3}.", _1, num, battleActorChar2._0024EbC(), battleGrid.ToString());
				}
				else
				{
					DebugUtility._0024Pdb("[Battle][SceneAction {0}] - MultiActorMove action actorId={1}, another actor:{2} alreay on the target grid:{3}.", _1, num, battleActorChar2._0024EbC(), battleGrid.ToString());
				}
			}
			_0024tsA(battleActorChar, battleGrid);
			if (_1)
			{
				battleActorChar._0024zEC(gridPosition, list, _1, _1);
			}
			else
			{
				battleActorChar._0024YEC(gridPosition, list, _1, _1);
			}
			if (_1.Count > i)
			{
				GridPosition gridPosition2 = _1.get_Item(i);
				if (list.Count > 0)
				{
					if (list.get_Item(list.Count - 1) is ActionProcessMove actionProcessMove)
					{
						_0024qtA(battleActorChar, new Grid2D(gridPosition2.X, gridPosition2.Y), _1: false, 0, actionProcessMove.m_id);
					}
				}
				else
				{
					_0024qtA(battleActorChar, new Grid2D(gridPosition2.X, gridPosition2.Y));
				}
			}
			_0024MTA(battleActorChar);
		}
		_0024KtA(list);
		_0024JTA();
		_0024ATA();
		return true;
	}

	private bool _0024XsA()
	{
		_0024ATA();
		m_owner._0024RyC()._0024VUC();
		_0024ATA();
		return true;
	}

	private bool _0024ysA(ConfigDataBattleSceneActionInfo _1)
	{
		_0024ATA();
		BattleTeamType battleTeamType = (BattleTeamType)_1.Param1.get_Item(0);
		foreach (BattleActorChar item in m_compActorContainer._0024MqC(battleTeamType))
		{
			if (item != null)
			{
				BattleActorChar battleActorChar = item;
				if (battleActorChar != null)
				{
					_0024qtA(battleActorChar, new Grid2D(_1.Param3.get_Item(0).X, _1.Param3.get_Item(0).Y));
				}
			}
		}
		_0024ATA();
		return true;
	}

	private bool _0024YsA(ConfigDataBattleSceneActionInfo _1)
	{
		_0024ATA();
		for (int i = 0; i < _1.Param1.Count; i++)
		{
			int num = _1.Param1.get_Item(i);
			BattleActorChar battleActorChar = (BattleActorChar)m_compActorContainer._0024LqC(num);
			if (battleActorChar != null)
			{
				bool flag = _1.Param2.Count <= i || _1.Param2.get_Item(i) != 0;
				Grid2D grid2D = Grid2D.Zero;
				if (_1.Param3.Count > i)
				{
					grid2D = new Grid2D(_1.Param3.get_Item(i).X, _1.Param3.get_Item(i).Y);
				}
				if (Grid2D._0024ZEb(grid2D, Grid2D.Zero))
				{
					int num2 = ((_1.Param6.Count > i) ? _1.Param6.get_Item(i) : 0);
					if (num2 > 0)
					{
						BattleActorBase battleActorBase = m_compActorContainer._0024LqC(num2);
						if (battleActorBase != null)
						{
							grid2D = battleActorBase._0024pbC();
						}
					}
				}
				int num3 = ((_1.Param4.Count > i) ? _1.Param4.get_Item(i) : 0);
				_0024qtA(battleActorChar, grid2D, flag, num3, 0, 0, _1.Param12 == 1);
			}
			else
			{
				DebugUtility._0024Pdb("ConfigDataBattleSceneActionInfo ExecActionActorTurnDir error actor not exists actorId:{0} sceneActionId:{1}", num, _1.ID);
			}
		}
		_0024ATA();
		return true;
	}

	private bool _0024zsA(ConfigDataBattleSceneActionInfo _1)
	{
		int num = _1.Param1.get_Item(0);
		BattleActorChar battleActorChar = (BattleActorChar)m_owner._0024pyC()._0024LqC(num);
		if (battleActorChar != null)
		{
			_0024ATA();
			_0024QtA(battleActorChar, _1);
			_0024ATA();
		}
		else
		{
			DebugUtility._0024Pdb("ConfigDataBattleSceneActionInfo ExecActionActorAnimation error actor not exists actorId:{0} sceneActionId:{1}", num, _1.ID);
		}
		return true;
	}

	private bool _0024ZsA(ConfigDataBattleSceneActionInfo _1)
	{
		BattleActorChar battleActorChar = (BattleActorChar)m_owner._0024pyC()._0024LqC(_1.Param1.get_Item(0));
		if (battleActorChar == null)
		{
			DebugUtility._0024pdb("ConfigDataBattleSceneActionInfo ExecActionActorCastSkill actor not exist actorId:{0} sceneActionId:{1}", _1.Param1.get_Item(0), _1.ID);
			return false;
		}
		Grid2D grid2D = Grid2D.Null;
		if (_1.Param6.Count > 0)
		{
			grid2D = _0024aSA(battleActorChar, _1.Param6);
		}
		if (Grid2D._0024ZEb(grid2D, Grid2D.Null))
		{
			int num = ((_1.Param2.Count > 0) ? _1.Param2.get_Item(0) : 0);
			if (num != 0)
			{
				BattleActorChar battleActorChar2 = (BattleActorChar)m_owner._0024pyC()._0024LqC(num);
				if (battleActorChar2 == null)
				{
					DebugUtility._0024pdb("ConfigDataBattleSceneActionInfo ExecActionActorCastSkill destActor not exist actorId:{0} sceneActionId:{1}", _1.Param2.get_Item(0), _1.ID);
					return false;
				}
				grid2D = battleActorChar2._0024pbC();
			}
			else
			{
				if (_1.Param3.Count == 0)
				{
					DebugUtility._0024Pdb("ConfigDataBattleSceneActionInfo ExecActionActorCastSkill sceneActionInfo.Param3.Count == 0 sceneActionId:{0}", _1.ID);
					return false;
				}
				grid2D = _1.Param3.get_Item(0)._0024yH();
			}
		}
		int num2 = _1.Param4.get_Item(0);
		battleActorChar._0024bab();
		battleActorChar._0024aab(battleActorChar);
		battleActorChar._0024bab();
		FightCmd fightCmd = FightCmdGenerator._0024fHb(battleActorChar._0024EbC(), battleActorChar._0024pbC(), num2, grid2D, Grid2D.Null);
		DebugUtility._0024Odb($"ExecActionActorCastSkill ExecFightCmd cmd={fightCmd}");
		battleActorChar._0024nEC(fightCmd, true, true);
		battleActorChar._0024bab();
		battleActorChar._0024Aab();
		_0024ltA();
		return true;
	}

	private Grid2D _0024aSA(BattleActorBase _1, List<int> _1)
	{
		List<BattleActorChar> list = m_compActorContainer._0024oqC();
		BattleActorBase battleActorBase = null;
		int num = int.MaxValue;
		foreach (BattleActorChar item in list)
		{
			if (item._0024oeC() && item is BattleActorFacilitie battleActorFacilitie && _1.Contains(battleActorFacilitie.FacilitieId))
			{
				int num2 = Grid2D._0024YEb(item._0024pbC(), _1._0024pbC());
				if (battleActorBase == null || num2 < num || (num2 == num && item._0024EbC() < battleActorBase._0024EbC()))
				{
					num = num2;
					battleActorBase = item;
				}
			}
		}
		return battleActorBase?._0024pbC() ?? Grid2D.Null;
	}

	private bool _0024ASA(ConfigDataBattleSceneActionInfo _1)
	{
		if (_1.Param1.Count == 0)
		{
			DebugUtility._0024Pdb("ConfigDataBattleSceneActionInfo ExecActionActorAnimationEnd Param1.Count==0 sceneActionId:{0}", _1.ID);
			return false;
		}
		int num = _1.Param1.get_Item(0);
		BattleActorBase battleActorBase = m_compActorContainer._0024LqC(num);
		if (battleActorBase == null)
		{
			return false;
		}
		int num2 = 0;
		if (_1.Param2.Count > 0)
		{
			num2 = _1.Param2.get_Item(0);
		}
		_0024ATA();
		_0024rtA(battleActorBase, num2);
		_0024ATA();
		return true;
	}

	private bool _0024bSA(ConfigDataBattleSceneActionInfo _1)
	{
		_0024ATA();
		RepeatedField<int> param = _1.Param1;
		for (int i = 0; i < param.Count; i++)
		{
			BattleActorBase battleActorBase = m_compActorContainer._0024LqC(param.get_Item(i));
			if (battleActorBase != null)
			{
				_0024VtA(battleActorBase, _1.GetParam2OrDefault(i), _1.GetParam4OrDefault(i));
				continue;
			}
			DebugUtility._0024Pdb("ConfigDataBattleSceneActionInfo ExecActionActorFadeIn actor not exist actorId:{0} sceneActionId:{1}", param.get_Item(i), _1.ID);
		}
		_0024ATA();
		return true;
	}

	private bool _0024BSA(ConfigDataBattleSceneActionInfo _1)
	{
		_0024ATA();
		RepeatedField<int> param = _1.Param1;
		for (int i = 0; i < param.Count; i++)
		{
			BattleActorBase battleActorBase = m_compActorContainer._0024LqC(param.get_Item(i));
			if (battleActorBase != null)
			{
				_0024wtA(battleActorBase, _1.GetParam2OrDefault(i), _1.GetParam4OrDefault(i));
				continue;
			}
			DebugUtility._0024Pdb("ConfigDataBattleSceneActionInfo ExecActionActorFadeOut actor not exist actorId:{0} sceneActionId:{1}", param.get_Item(i), _1.ID);
		}
		_0024ATA();
		return true;
	}

	private bool _0024cSA(ConfigDataBattleSceneActionInfo _1)
	{
		RepeatedField<GridPosition> repeatedField = new RepeatedField<GridPosition>();
		if (_1.Param3.Count != 1 && _1.Param7.Count == 2)
		{
			int x;
			int x2;
			if (_1.Param7.get_Item(0).X < _1.Param7.get_Item(1).X)
			{
				x = _1.Param7.get_Item(0).X;
				x2 = _1.Param7.get_Item(1).X;
			}
			else
			{
				x = _1.Param7.get_Item(1).X;
				x2 = _1.Param7.get_Item(0).X;
			}
			int y;
			int y2;
			if (_1.Param7.get_Item(0).Y < _1.Param7.get_Item(1).Y)
			{
				y = _1.Param7.get_Item(0).Y;
				y2 = _1.Param7.get_Item(1).Y;
			}
			else
			{
				y = _1.Param7.get_Item(1).Y;
				y2 = _1.Param7.get_Item(0).Y;
			}
			for (int i = x; i <= x2; i++)
			{
				for (int j = y; j <= y2; j++)
				{
					GridPosition item = new GridPosition
					{
						X = i,
						Y = j
					};
					repeatedField.Add(item);
				}
			}
		}
		else
		{
			repeatedField = _1.Param3;
		}
		_0024ATA();
		_0024ntA(repeatedField, _1.GetParam2OrDefault(0), _1.GetParam1OrDefault(0), _1.Param16);
		_0024ATA();
		return true;
	}

	private bool _0024CSA(ConfigDataBattleSceneActionInfo _1)
	{
		RepeatedField<int> param = _1.Param1;
		RepeatedField<int> param2 = _1.Param2;
		if (param.Count != param2.Count)
		{
			DebugUtility._0024Pdb("ExecActionActorEffect Fail effectIds.Count != locations.Count sceneActionId:{0}", _1.ID);
			return false;
		}
		_0024ATA();
		for (int i = 0; i < param2.Count; i++)
		{
			BattleActorBase battleActorBase = m_compActorContainer._0024LqC(param.get_Item(i));
			if (battleActorBase != null)
			{
				int param4OrDefault = _1.GetParam4OrDefault(i);
				m_compProcessQueue._0024IAb(battleActorBase, param2.get_Item(i), param4OrDefault);
			}
		}
		_0024ATA();
		return true;
	}

	private bool _0024dSA(ConfigDataBattleSceneActionInfo _1)
	{
		RepeatedField<int> param = _1.Param1;
		BattleEventTriggerStatus battleEventTriggerStatus = (BattleEventTriggerStatus)_1.Param2.get_Item(0);
		foreach (int item in param)
		{
			m_compEventTrigger._0024OTC(item, battleEventTriggerStatus);
		}
		return true;
	}

	private bool _0024DSA(ConfigDataBattleSceneActionInfo _1)
	{
		RepeatedField<int> param = _1.Param1;
		bool flag = _1.GetParam2OrDefault(0) == 1;
		RepeatedField<GridPosition> param2 = _1.Param3;
		if (param.Count != param2.Count)
		{
			DebugUtility._0024Pdb("ExecActionActorTeleport Fail actorIds.Count != locations.Count sceneActionId:{0}", _1.ID);
			return false;
		}
		_0024ATA();
		_0024BU.Clear();
		for (int i = 0; i < param.Count; i++)
		{
			BattleActorBase battleActorBase = m_compActorContainer._0024LqC(param.get_Item(i));
			if (battleActorBase != null)
			{
				_0024fSA(battleActorBase._0024WbC());
				Grid2D grid2D = new Grid2D(param2.get_Item(i).X, param2.get_Item(i).Y);
				BattleGrid battleGrid = _0024yu._0024fZc(grid2D);
				if (battleGrid != null && battleGrid._0024jH() != null)
				{
					BattleActorChar battleActorChar = battleGrid._0024jH();
					DebugUtility._0024Pdb("[Battle][SceneAction] - Teleport action, another actor:{0} alreay on the target grid:{1}. sceneId={2} actionId={3}", battleActorChar._0024EbC(), battleGrid.ToString(), _0024aU.ID, _1.ID);
				}
				_0024tsA((BattleActorChar)battleActorBase, battleGrid);
				_0024yu._0024LZc((BattleActorChar)battleActorBase, grid2D, null, true, false);
				_0024dTA(battleActorBase, grid2D, flag);
				((BattleActorChar)battleActorBase)._0024nDC((BattleActorChar)battleActorBase);
			}
		}
		_0024ATA();
		_0024FSA();
		_0024JTA();
		return true;
	}

	private bool _0024eSA(ConfigDataBattleSceneActionInfo _1)
	{
		RepeatedField<int> param = _1.Param1;
		bool flag = _1.GetParam2OrDefault(0) == 1;
		RepeatedField<GridPosition> param2 = _1.Param3;
		if (param.Count != param2.Count)
		{
			DebugUtility._0024Pdb("ExecActionActorTeleportNear Fail actorIds.Count != locations.Count sceneActionId:{0}", _1.ID);
			return false;
		}
		_0024ATA();
		_0024BU.Clear();
		BattleGrid[,] array = _0024yu._0024GZc();
		for (int i = 0; i < param.Count; i++)
		{
			BattleActorChar battleActorChar = m_compActorContainer._0024mqC(param.get_Item(i));
			if (battleActorChar != null)
			{
				_0024fSA(battleActorChar._0024WbC());
				Grid2D grid2D = new Grid2D(param2.get_Item(i).X, param2.get_Item(i).Y);
				Grid2D grid2D2 = _0024ESA(array, battleActorChar, grid2D)._0024dH();
				_0024yu._0024LZc(battleActorChar, grid2D2, null, true, false);
				_0024dTA(battleActorChar, grid2D2, flag);
				battleActorChar._0024nDC(battleActorChar);
			}
		}
		_0024ATA();
		_0024FSA();
		_0024JTA();
		return true;
	}

	private BattleGrid _0024ESA(BattleGrid[,] _1, BattleActorChar _1, Grid2D _1, List<BattleGrid> _1 = null)
	{
		BattleGrid result = null;
		GridUtility._0024Df(_1, _1, 1, (BattleGrid battleGrid) =>
		{
			if (_1._0024NI(battleGrid))
			{
				if (_1 != null && _1.Contains(battleGrid))
				{
					return false;
				}
				result = battleGrid;
				return true;
			}
			return false;
		});
		return result;
	}

	private void _0024fSA(BattleGrid _1)
	{
		if (_1 != null && _1._0024NH() != null && !_0024BU.Contains(_1._0024NH()))
		{
			_0024BU.Add(_1._0024NH());
		}
	}

	private void _0024FSA()
	{
		for (int i = 0; i < _0024BU.Count; i++)
		{
			_0024BU.get_Item(i)._0024VBA();
		}
		_0024BU.Clear();
	}

	private bool _0024gSA(ConfigDataBattleSceneActionInfo _1)
	{
		RepeatedField<int> param = _1.Param1;
		List<Grid2D> list = new List<Grid2D>();
		foreach (GridPosition item in _1.Param3)
		{
			list.Add(item._0024yH());
		}
		_0024ATA();
		Grid2D grid2D = Grid2D.Null;
		for (int i = 0; i < param.Count; i++)
		{
			BattleActorBase battleActorBase = m_compActorContainer._0024LqC(param.get_Item(i));
			if (battleActorBase != null)
			{
				if (list.Count > i)
				{
					grid2D = list.get_Item(i);
				}
				_0024WtA(battleActorBase, grid2D);
			}
			else
			{
				DebugUtility._0024Pdb("ConfigDataBattleSceneActionInfo ExecActionBindFaceTarget actor not exist actorId:{0} sceneActionId:{1}", param.get_Item(i), _1.ID);
			}
		}
		_0024ATA();
		return true;
	}

	private bool _0024GSA(ConfigDataBattleSceneActionInfo _1)
	{
		RepeatedField<int> param = _1.Param1;
		_0024ATA();
		for (int i = 0; i < param.Count; i++)
		{
			BattleActorBase battleActorBase = m_compActorContainer._0024LqC(param.get_Item(i));
			if (battleActorBase != null)
			{
				_0024xtA(battleActorBase);
				continue;
			}
			DebugUtility._0024Pdb("ConfigDataBattleSceneActionInfo ExecActionUnBindFaceTarget actor not exist actorId:{0} sceneActionId:{1}", param.get_Item(i), _1.ID);
		}
		_0024ATA();
		return true;
	}

	private bool _0024hSA(ConfigDataBattleSceneActionInfo _1)
	{
		_0024ATA();
		_0024XtA();
		_0024ATA();
		return true;
	}

	private bool _0024HSA(ConfigDataBattleSceneActionInfo _1)
	{
		_0024ATA();
		_0024ytA(_1.GetParam1OrDefault(0), _1.GetParam2OrDefault(0) == 0);
		_0024ATA();
		return true;
	}

	private bool _0024iSA(ConfigDataBattleSceneActionInfo _1)
	{
		_0024ATA();
		_0024YtA(_1.GetParam1OrDefault(0));
		_0024ATA();
		return true;
	}

	private bool _0024ISA(ConfigDataBattleSceneActionInfo _1)
	{
		_0024ATA();
		int param1OrDefault = _1.GetParam1OrDefault(0);
		int param2OrDefault = _1.GetParam2OrDefault(0);
		int param4OrDefault = _1.GetParam4OrDefault(0);
		_0024ztA(param1OrDefault, param2OrDefault, param4OrDefault);
		_0024ATA();
		return true;
	}

	private bool _0024jSA(ConfigDataBattleSceneActionInfo _1)
	{
		_0024ATA();
		if (_1.GetParam1OrDefault(0) == 0)
		{
			_0024aTA();
		}
		else
		{
			_0024ZtA();
		}
		_0024ATA();
		return true;
	}

	private bool _0024JSA(ConfigDataBattleSceneActionInfo _1)
	{
		RepeatedField<int> param = _1.Param1;
		RepeatedField<int> param2 = _1.Param2;
		if (param.Count != param2.Count)
		{
			DebugUtility._0024Pdb("ConfigDataBattleSceneActionInfo ExecActionChangeAI actorIds.Count != btNames.Count sceneActionId:{0}", _1.ID);
		}
		for (int i = 0; i < param.Count; i++)
		{
			int num = param.get_Item(i);
			BattleActorBase battleActorBase = m_compActorContainer._0024LqC(num);
			if (battleActorBase != null)
			{
				BtName btName = (BtName)param2.get_Item(i);
				battleActorBase._0024eDC(btName);
			}
			else
			{
				DebugUtility._0024Pdb("ConfigDataBattleSceneActionInfo ExecActionChangeAI actor not exist actorId:{0} sceneActionId:{1}", num, _1.ID);
			}
		}
		return true;
	}

	private bool _0024kSA(ConfigDataBattleSceneActionInfo _1)
	{
		foreach (int item in _1.Param1)
		{
			m_owner._0024QyC()._0024qTC(item);
		}
		return true;
	}

	private bool _0024KSA(ConfigDataBattleSceneActionInfo _1)
	{
		for (int i = 0; i < _1.Param1.Count; i++)
		{
			int num = _1.Param1.get_Item(i);
			BattleActorBase battleActorBase = m_compActorContainer._0024LqC(num);
			if (battleActorBase == null)
			{
				continue;
			}
			switch ((TeamMemberAIType)_1.Param2.get_Item(i))
			{
			case TeamMemberAIType.TeamMemberAIType_Default:
				battleActorBase._0024fDC();
				break;
			case TeamMemberAIType.TeamMemberAIType_Follow:
			{
				int num12 = _1.Param4.get_Item(i);
				bool flag7 = _1.Param5.get_Chars(i) != '0';
				bool flag8 = _1.Param6.get_Item(i) != 0;
				int num13 = _1.Param8.get_Item(i);
				int num14 = _1.Param9.get_Item(i);
				if (!battleActorBase._0024iDC(num12, flag7, flag8, num13, num14))
				{
					DebugUtility._0024pdb("ExecActionActorAISet TeamMemberAIType_Follow fail sceneActionId:{0}", _1.ID);
				}
				break;
			}
			case TeamMemberAIType.TeamMemberAIType_Transfer:
			{
				int num17 = _1.Param4.get_Item(i);
				bool flag9 = _1.Param5.get_Chars(i) != '0';
				bool flag10 = _1.Param6.get_Item(i) != 0;
				int num18 = _1.Param8.get_Item(i);
				int num19 = _1.Param9.get_Item(i);
				if (!battleActorBase._0024IDC(num17, flag9, flag10, num18, num19))
				{
					DebugUtility._0024pdb("ExecActionActorAISet TeamMemberAIType_Transfer fail sceneActionId:{0}", _1.ID);
				}
				break;
			}
			case TeamMemberAIType.TeamMemberAIType_Harted:
			{
				int num7 = _1.Param4.get_Item(i);
				bool flag5 = _1.Param5.get_Chars(i) != '0';
				bool flag6 = _1.Param6.get_Item(i) != 0;
				int num8 = _1.Param8.get_Item(i);
				int num9 = _1.Param9.get_Item(i);
				if (!battleActorBase._0024hDC(num7, flag5, flag6, num8, num9))
				{
					DebugUtility._0024pdb("ExecActionActorAISet TeamMemberAIType_Hatred fail sceneActionId:{0}", _1.ID);
				}
				break;
			}
			case TeamMemberAIType.TeamMemberAIType_Harted2:
			{
				int num20 = _1.Param4.get_Item(i);
				bool flag11 = _1.Param5.get_Chars(i) != '0';
				bool flag12 = _1.Param6.get_Item(i) != 0;
				int num21 = _1.Param8.get_Item(i);
				int num22 = _1.Param9.get_Item(i);
				if (!battleActorBase._0024HDC(num20, flag11, flag12, num21, num22))
				{
					DebugUtility._0024pdb("ExecActionActorAISet TeamMemberAIType_Hatred2 fail sceneActionId:{0}", _1.ID);
				}
				break;
			}
			case TeamMemberAIType.TeamMemberAIType_Guard:
			{
				GridPosition gridPosition = _1.Param3.get_Item(i);
				int num15 = _1.Param4.get_Item(i);
				int num16 = _1.Param6.get_Item(i);
				if (!battleActorBase._0024GDC(gridPosition, num15, num16))
				{
					DebugUtility._0024pdb("ExecActionActorAISet TeamMemberAIType_Guard fail sceneActionId:{0}", _1.ID);
				}
				break;
			}
			case TeamMemberAIType.TeamMemberAIType_Turret:
			{
				int num10 = _1.Param4.get_Item(i);
				int num11 = _1.Param6.get_Item(i);
				if (!battleActorBase._0024gDC(num10, num11))
				{
					DebugUtility._0024pdb("ExecActionActorAISet TeamMemberAIType_Turret fail sceneActionId:{0}", _1.ID);
				}
				break;
			}
			case TeamMemberAIType.TeamMemberAIType_Dependent:
			{
				int num5 = _1.Param4.get_Item(i);
				int num6 = _1.Param6.get_Item(i);
				if (!battleActorBase._0024jDC(num5, num6))
				{
					DebugUtility._0024pdb("ExecActionActorAISet TeamMemberAIType_Dependent fail sceneActionId:{0}", _1.ID);
				}
				break;
			}
			case TeamMemberAIType.TeamMemberAIType_Escape:
			{
				int num3 = _1.Param4.get_Item(i);
				bool flag4 = _1.Param6.get_Item(i) == 1;
				int num4 = _1.Param8.get_Item(i);
				battleActorBase._0024JDC(num3, flag4, num4);
				break;
			}
			case TeamMemberAIType.TeamMemberAIType_PursueAttack:
			{
				int num2 = _1.Param4.get_Item(i);
				bool flag = _1.Param5.get_Chars(i) != '0';
				bool flag2 = _1.Param6.get_Item(i) != 0;
				bool flag3 = _1.Param8.get_Item(i) != 0;
				battleActorBase._0024kDC(num2, flag, flag2, flag3);
				break;
			}
			default:
				throw new ArgumentOutOfRangeException();
			}
		}
		return true;
	}

	private bool _0024lSA(ConfigDataBattleSceneActionInfo _1)
	{
		for (int i = 0; i < _1.Param1.Count; i++)
		{
			int num = _1.Param1.get_Item(i);
			BattleTeamBase battleTeamBase = m_compActorContainer._0024JqC(num);
			if (battleTeamBase == null)
			{
				continue;
			}
			TeamAIType teamAIType = (TeamAIType)_1.Param2.get_Item(i);
			battleTeamBase._0024THA(teamAIType);
			switch (teamAIType)
			{
			case TeamAIType.TeamAIType_Sleep:
			{
				int num9 = _1.Param4.get_Item(i);
				if (num9 != -1)
				{
					battleTeamBase._0024uHA(num9 + m_owner._0024RyC()._0024gUC());
				}
				else
				{
					battleTeamBase._0024uHA(-1);
				}
				break;
			}
			case TeamAIType.TeamAIType_Alert:
			case TeamAIType.TeamAIType_Turret:
			{
				int num8 = _1.Param4.get_Item(i);
				if (num8 != -1)
				{
					battleTeamBase._0024uHA(num8 + m_owner._0024RyC()._0024gUC());
				}
				else
				{
					battleTeamBase._0024uHA(-1);
				}
				battleTeamBase._0024UHA(_1.Param6.get_Item(i));
				break;
			}
			case TeamAIType.TeamAIType_Follow:
			{
				int num7 = _1.Param4.get_Item(i);
				battleTeamBase._0024wHA(num7);
				break;
			}
			case TeamAIType.TeamAIType_Transfer:
			{
				int num6 = _1.Param4.get_Item(i);
				battleTeamBase._0024DiA(_0024yu._0024HZc(num6));
				break;
			}
			case TeamAIType.TeamAIType_Dependent:
			{
				int num4 = _1.Param4.get_Item(i);
				int num5 = _1.Param6.get_Item(i);
				battleTeamBase._0024eiA(num4, num5);
				break;
			}
			case TeamAIType.TeamAIType_DependentBuf:
			{
				int num2 = _1.Param4.get_Item(i);
				int num3 = _1.Param6.get_Item(i);
				battleTeamBase._0024EiA(num2, num3);
				break;
			}
			default:
				throw new ArgumentOutOfRangeException();
			case TeamAIType.TeamAIType_Default:
			case TeamAIType.TeamAIType_RandomMove:
				break;
			}
		}
		return true;
	}

	private bool _0024LSA(ConfigDataBattleSceneActionInfo _1)
	{
		for (int i = 0; i < _1.Param1.Count; i++)
		{
			int num = _1.Param1.get_Item(i);
			m_compActorContainer._0024JqC(num)?._0024fiA(_1.Param2);
		}
		return true;
	}

	private bool _0024mSA(ConfigDataBattleSceneActionInfo _1)
	{
		int num = _1.Param1.get_Item(0);
		for (int i = 0; i < _1.Param2.Count; i++)
		{
			BattleActorBase battleActorBase = m_compActorContainer._0024LqC(_1.Param2.get_Item(i), _1: true);
			if (battleActorBase != null && battleActorBase is BattleActorFacilitie)
			{
				(battleActorBase as BattleActorFacilitie)._0024TBA(num);
			}
		}
		_0024ltA();
		return true;
	}

	private bool _0024MSA(ConfigDataBattleSceneActionInfo _1)
	{
		for (int i = 0; i < _1.Param2.Count; i++)
		{
			bool flag = _1.Param1.get_Item(0) == 0;
			BattleActorBase battleActorBase = m_compActorContainer._0024LqC(_1.Param2.get_Item(i), _1: true);
			if (battleActorBase != null && battleActorBase is BattleActorFacilitie)
			{
				(battleActorBase as BattleActorFacilitie).CurrentState._0024ucA(null, flag);
			}
		}
		_0024ltA();
		return true;
	}

	private void _0024nSA(ref List<BattleActorChar> _1)
	{
		List<BattleActorChar> list = new List<BattleActorChar>();
		foreach (BattleActorChar item in _1)
		{
			if (item._0024LI())
			{
				list.Insert(0, item);
			}
			else
			{
				list.Add(item);
			}
		}
		_1 = list;
	}

	private List<Grid2D> _0024NSA(List<GridPosition> _1)
	{
		List<Grid2D> list = new List<Grid2D>();
		if (_1 != null)
		{
			foreach (GridPosition item in _1)
			{
				list.Add(new Grid2D(item.X, item.Y));
			}
		}
		return list;
	}

	private bool _0024oSA(ConfigDataBattleSceneActionInfo _1)
	{
		BattleTeamType battleTeamType = (BattleTeamType)_1.Param1.get_Item(0);
		List<BattleActorChar> _2 = m_compActorContainer._0024MqC(battleTeamType).ToList();
		if (_1.Param2.Count > 0)
		{
			List<BattleActorChar> list = new List<BattleActorChar>();
			foreach (int item in _1.Param2)
			{
				foreach (BattleActorChar item2 in _2)
				{
					if (item2._0024JbC() == item && !item2._0024QbC() && !list.Contains(item2))
					{
						list.Add(item2);
					}
				}
			}
			_2 = list;
		}
		if (_1.Param4.Count > 0)
		{
			int param4OrDefault = _1.GetParam4OrDefault(0);
			int param4OrDefault2 = _1.GetParam4OrDefault(1);
			List<BattleActorChar> list2 = new List<BattleActorChar>(_2);
			_2.Clear();
			foreach (BattleActorChar item3 in list2)
			{
				ActorBufBase actorBufBase = item3._0024QBC(param4OrDefault);
				if (actorBufBase != null && actorBufBase._0024xK() >= param4OrDefault2)
				{
					_2.Add(item3);
				}
			}
		}
		_0024nSA(ref _2);
		int capacity = Enumerable.Count(_2);
		List<BattleGrid> destGridList = new List<BattleGrid>(capacity);
		List<Grid2D> occupiedGrids = _0024NSA(_1.Param7);
		foreach (BattleActorChar item4 in _2)
		{
			BattleActorChar actorChar = item4;
			Grid2D grid2D = new Grid2D(_1.Param3.get_Item(0).X, _1.Param3.get_Item(0).Y);
			GridUtility._0024Df(_0024yu._0024GZc(), grid2D, 1, (BattleGrid battleGrid2) =>
			{
				if (!destGridList.Contains(battleGrid2) && actorChar._0024NI(battleGrid2, occupiedGrids))
				{
					destGridList.Add(battleGrid2);
					return true;
				}
				return false;
			});
		}
		_0024ATA();
		int num = 0;
		_0024BU.Clear();
		foreach (BattleActorChar item5 in _2)
		{
			BattleActorChar battleActorChar = item5;
			if (num < destGridList.Count)
			{
				BattleGrid battleGrid = destGridList.get_Item(num);
				if (battleActorChar != null && battleGrid != null)
				{
					_0024fSA(battleActorChar._0024WbC());
					_0024yu._0024LZc(battleActorChar, battleGrid._0024dH(), null, true, false);
					_0024dTA(item5, battleGrid._0024dH(), _1: false);
				}
			}
			num++;
		}
		_0024ATA();
		foreach (BattleActorChar item6 in _2)
		{
			item6?._0024nDC(item6);
		}
		_0024FSA();
		_0024JTA();
		return true;
	}

	private bool _0024OSA(ConfigDataBattleSceneActionInfo _1)
	{
		RepeatedField<int> param = _1.Param2;
		GridPosition gridPosition = _1.Param3.get_Item(0);
		BattleActorChar actor = m_compActorContainer._0024RqC(new Grid2D(gridPosition.X, gridPosition.Y));
		if (actor == null)
		{
			return true;
		}
		if (param.Count > 0 && !param.Contains((int)actor._0024kbC()))
		{
			return true;
		}
		GridPosition gridPosition2 = _1.Param7.get_Item(0);
		Grid2D grid2D = new Grid2D(gridPosition2.X, gridPosition2.Y);
		BattleGrid destGrid = _0024yu._0024fZc(grid2D);
		if (!actor._0024NI(destGrid))
		{
			Grid2D grid2D2 = new Grid2D(_1.Param7.get_Item(0).X, _1.Param7.get_Item(0).Y);
			GridUtility._0024Df(_0024yu._0024GZc(), grid2D2, 1, (BattleGrid battleGrid) =>
			{
				if (actor._0024NI(battleGrid))
				{
					destGrid = battleGrid;
					return true;
				}
				return false;
			});
		}
		if (destGrid != null)
		{
			_0024BU.Clear();
			_0024ATA();
			_0024fSA(actor._0024WbC());
			_0024yu._0024LZc(actor, destGrid._0024dH(), null, true, false);
			_0024dTA(actor, destGrid._0024dH(), _1: true);
			_0024ATA();
			actor._0024nDC(actor);
			_0024FSA();
			_0024JTA();
		}
		return true;
	}

	private bool _0024pSA(ConfigDataBattleSceneActionInfo _1)
	{
		return _0024qSA(_1, 1);
	}

	private bool _0024PSA(ConfigDataBattleSceneActionInfo _1)
	{
		return _0024qSA(_1, 0);
	}

	private bool _0024qSA(ConfigDataBattleSceneActionInfo _1, int _1)
	{
		RepeatedField<int> param = _1.Param2;
		_0024ATA();
		List<BattleGrid> list = new List<BattleGrid>();
		if (_1.Param3.Count == 0)
		{
			list.AddRange(_0024yu._0024hZc());
		}
		else
		{
			foreach (GridPosition item in _1.Param3)
			{
				BattleGrid battleGrid = _0024yu._0024EZc(item.X, item.Y);
				if (battleGrid == null)
				{
					DebugUtility._0024Pdb("ExecAction AttachOrDeatchBuffByGridPosition fail battleGrid is not exist sceneActionId:{0}", _1.ID);
				}
				else
				{
					list.Add(battleGrid);
				}
			}
		}
		List<BattleActorChar> list2 = new List<BattleActorChar>();
		foreach (BattleGrid item2 in list)
		{
			BattleActorChar battleActorChar = item2._0024jH();
			if (battleActorChar == null)
			{
				battleActorChar = item2._0024NH();
				if (battleActorChar == null)
				{
					continue;
				}
			}
			if (list2.Contains(battleActorChar) || (param.Count > 0 && !param.Contains((int)battleActorChar._0024kbC())))
			{
				continue;
			}
			if (_1 == 1)
			{
				if (_0024zRA(battleActorChar, _1.Param8, _1.Param9))
				{
					continue;
				}
			}
			else if (_0024zRA(battleActorChar, _1.Param4, _1.Param6))
			{
				continue;
			}
			foreach (int item3 in _1.Param1)
			{
				if (_1 == 1)
				{
					if (_1.Param6.Count > 0 && _1.Param6.get_Item(0) == 1)
					{
						battleActorChar._0024jcC(item3, 1, -1, BufSrcType.EventApplyNoExtraLifeTime, null, null, null, null);
					}
					else
					{
						battleActorChar._0024jcC(item3, 1, -1, BufSrcType.EventApply, null, null, null, null);
					}
				}
				else
				{
					battleActorChar._0024kcC(item3);
				}
			}
			list2.Add(battleActorChar);
		}
		_0024ATA();
		return true;
	}

	private void _0024QSA(ConfigDataBattleSceneActionInfo _1)
	{
		int num = _1.Param1.get_Item(0);
		int num2 = _1.Param2.get_Item(0);
		int num3 = _1.Param4.get_Item(0);
		int num4 = _1.Param6.get_Item(0);
		BattleActorChar battleActorChar = m_compActorContainer._0024mqC(num);
		if (battleActorChar == null)
		{
			DebugUtility._0024Pdb("ExecActionChangeSkill fail actor not find. sceneActionId:{0}", _1.ID);
			return;
		}
		switch (num4)
		{
		case 1:
			switch (num3)
			{
			case 1:
				battleActorChar._0024EdC(num2);
				break;
			case 0:
				battleActorChar._0024FdC(num2);
				break;
			}
			break;
		case 0:
			switch (num3)
			{
			case 1:
				battleActorChar._0024edC(num2);
				break;
			case 0:
				battleActorChar._0024fdC(num2);
				break;
			}
			break;
		}
	}

	private bool _0024rSA(ConfigDataBattleSceneActionInfo _1)
	{
		for (int i = 0; i < _1.Param1.Count; i++)
		{
			int num = _1.Param1.get_Item(i);
			BattleTeamBase battleTeamBase = m_compActorContainer._0024JqC(num);
			if (battleTeamBase != null)
			{
				bool flag = _1.Param2.get_Item(i) == 0;
				battleTeamBase._0024LiA(flag, _1.Param4.get_Item(i));
			}
		}
		return true;
	}

	private bool _0024RSA(ConfigDataBattleSceneActionInfo _1)
	{
		BattleTeamType battleTeamType = (BattleTeamType)_1.Param1.get_Item(0);
		_0024Yu._0024kVC(battleTeamType);
		return true;
	}

	private bool _0024sSA(ConfigDataBattleSceneActionInfo _1)
	{
		RepeatedField<int> param = _1.Param1;
		RepeatedField<int> param2 = _1.Param2;
		BattleCamp battleCamp = (BattleCamp)_1.Param4.get_Item(0);
		int num = _1.Param6.get_Item(0);
		foreach (int item in param)
		{
			BattleActorChar battleActorChar = m_compActorContainer._0024mqC(item);
			if (battleActorChar == null || BattleCampHelper._0024zDb(battleActorChar._0024kbC()) != battleCamp)
			{
				continue;
			}
			foreach (int item2 in param2)
			{
				ActorBufBase actorBufBase = battleActorChar._0024QBC(item2);
				if (actorBufBase != null)
				{
					battleActorChar._0024KcC(actorBufBase, num);
				}
			}
		}
		return true;
	}

	private bool _0024SSA(ConfigDataBattleSceneActionInfo _1)
	{
		if (!_0024tSA(_1))
		{
			return false;
		}
		if (!(m_compActorContainer._0024LqC(_1.Param12) is BattleActorChar item))
		{
			DebugUtility._0024Pdb("ExecActionSummonCopyActor, no actor:{0}", _1.Param12);
			return false;
		}
		List<BattleActorChar> list = new List<BattleActorChar>();
		list.Add(item);
		return _0024TSA(_1, list);
	}

	private bool _0024tSA(ConfigDataBattleSceneActionInfo _1)
	{
		bool flag = true;
		int count = _1.Param1.Count;
		if (count != _1.Param2.Count)
		{
			flag = false;
		}
		if (_1.Param3.Count > 0)
		{
			if (count != _1.Param3.Count)
			{
				flag = false;
			}
		}
		else if (count != _1.Param4.Count || count != _1.Param6.Count)
		{
			flag = false;
		}
		if (!flag)
		{
			DebugUtility._0024Pdb("ConfigDataBattleSceneActionInfo error summonCharKindCount uneuqals other params count sceneActionId:{0}", _1.ID);
			return false;
		}
		return true;
	}

	private bool _0024TSA(ConfigDataBattleSceneActionInfo _1, List<BattleActorChar> _1)
	{
		_0024ATA();
		int count = _1.Param1.Count;
		ActionProcessSummonGroupStart actionProcessSummonGroupStart = ProcessFactory._0024pZA<ActionProcessSummonGroupStart>(ProcessType.ProcessType_SummonGroupStart);
		_0024ktA(actionProcessSummonGroupStart);
		int num = 0;
		for (int i = 0; i < count; i++)
		{
			int num2 = _1.Param1.get_Item(i);
			int num3 = _1.Param2.get_Item(i);
			int num4 = _1.Param9.get_Item(i);
			int[] array = new int[num4];
			if (_1.Param10.Count > i)
			{
				int num5 = _1.Param10.get_Item(i);
				if (num5 > 0)
				{
					for (int j = 0; j < num4; j++)
					{
						array[j] = num5 + j;
					}
				}
			}
			int? num6 = 0;
			if (_1.Param11.Count > i)
			{
				num6 = _1.Param11.get_Item(i);
			}
			Grid2D? grid2D = null;
			if (_1.Param7.Count > i)
			{
				grid2D = new Grid2D(_1.Param7.get_Item(i).X, _1.Param7.get_Item(i).Y);
			}
			if (num >= _1.Count)
			{
				num = 0;
			}
			BattleActorChar battleActorChar = _1.get_Item(num);
			num++;
			int num7 = 0;
			List<BattleGrid> list = _0024vSA(_1, battleActorChar, i);
			BtName btName = BtName.BtName_Null;
			if (_1.Param13.Count > i)
			{
				btName = (BtName)_1.Param13.get_Item(i);
			}
			int hpPercent = battleActorChar.GetHpPercent();
			for (int k = 0; k < list.Count; k++)
			{
				Grid2D grid2D2 = list.get_Item(k)._0024dH();
				_0024CTA(ProcessType.ProcessType_SummonOnceStart);
				CharInstanceInfo charInstanceInfo = battleActorChar._0024mI()._0024LFb();
				BattleActorBase battleActorBase = m_compActorContainer._0024zqC(BattleActorSourceType.Event, (BattleTeamType)num2, num3, charInstanceInfo, hpPercent, grid2D2, array[k]);
				if (battleActorBase != null)
				{
					battleActorBase._0024eDC(btName);
					_0024cTA(battleActorBase, grid2D, num6);
					battleActorBase._0024IaC();
					int num8 = _0024JsA(_1, k);
					if (num8 == 0)
					{
						battleActorBase._0024dbC(num8);
					}
					_0024MTA(battleActorBase as BattleActorChar);
					num7++;
				}
				_0024CTA(ProcessType.ProcessType_SummonOnceEnd);
				if (num7 >= num4)
				{
					break;
				}
			}
		}
		_0024CTA(ProcessType.ProcessType_SummonGroupEnd);
		_0024ATA();
		m_owner._0024RyC()._0024VUC();
		return true;
	}

	private bool _0024uSA(ConfigDataBattleSceneActionInfo _1)
	{
		if (!_0024tSA(_1))
		{
			return false;
		}
		List<BattleActorChar> list = new List<BattleActorChar>();
		foreach (GridPosition item2 in _1.Param16)
		{
			BattleGrid battleGrid = _0024yu._0024fZc(item2._0024yH());
			if (battleGrid != null)
			{
				BattleActorChar battleActorChar = battleGrid._0024jH();
				if (battleActorChar != null)
				{
					list.Add(battleActorChar);
				}
			}
		}
		if (list.Count > 0)
		{
			return _0024TSA(_1, list);
		}
		if (!(m_compActorContainer._0024LqC(_1.Param12) is BattleActorChar item))
		{
			DebugUtility._0024Pdb("ExecActionSummonCopyActorByPos, no actor:{0}", _1.Param12);
			return false;
		}
		list.Add(item);
		return _0024TSA(_1, list);
	}

	private bool _0024USA(ConfigDataBattleSceneActionInfo _1)
	{
		if (!_0024tSA(_1))
		{
			return false;
		}
		List<BattleActorChar> list = new List<BattleActorChar>();
		foreach (BattleActorChar item2 in m_compActorContainer._0024NqC())
		{
			foreach (int item3 in _1.Param8)
			{
				if (item2._0024QBC(item3) != null)
				{
					list.Add(item2);
					break;
				}
			}
		}
		if (list.Count > 0)
		{
			return _0024TSA(_1, list);
		}
		if (!(m_compActorContainer._0024LqC(_1.Param12) is BattleActorChar item))
		{
			DebugUtility._0024Pdb("ExecActionSummonCopyActorByBuf, no actor:{0}", _1.Param12);
			return false;
		}
		list.Add(item);
		return _0024TSA(_1, list);
	}

	private List<BattleGrid> _0024vSA(ConfigDataBattleSceneActionInfo _1, BattleActorChar _1, int _1)
	{
		List<BattleGrid> destGridList = new List<BattleGrid>();
		BattleGrid[,] array = _0024yu._0024GZc();
		int num = _1.Param9.get_Item(_1);
		List<Grid2D> occupiedGrids = null;
		if (_1.Param3.Count > 0)
		{
			Grid2D grid2D = new Grid2D(_1.Param3.get_Item(_1).X, _1.Param3.get_Item(_1).Y);
			GridUtility._0024Df(array, grid2D, num, (BattleGrid battleGrid) =>
			{
				if (!destGridList.Contains(battleGrid) && _1._0024NI(battleGrid, occupiedGrids))
				{
					destGridList.Add(battleGrid);
					return true;
				}
				return false;
			});
		}
		else
		{
			Grid2D grid2D2 = _1._0024pbC();
			int num2 = _1.Param4.get_Item(_1);
			int num3 = _1.Param6.get_Item(_1);
			List<BattleGrid> list = GridUtility._0024Gf(array, grid2D2, num2, num3, (BattleGrid battleGrid) => _1._0024NI(battleGrid, occupiedGrids) ? true : false);
			ShuffleTools._0024Vf(m_owner as IBattleActorEnv, list, out destGridList);
			if (destGridList.Count < num)
			{
				GridUtility._0024Df(array, grid2D2, num - destGridList.Count, (BattleGrid battleGrid) =>
				{
					if (!destGridList.Contains(battleGrid) && _1._0024NI(battleGrid, occupiedGrids))
					{
						destGridList.Add(battleGrid);
						return true;
					}
					return false;
				});
			}
		}
		return destGridList;
	}

	private bool _0024VSA(ConfigDataBattleSceneActionInfo _1)
	{
		_0024ATA();
		int param1OrDefault = _1.GetParam1OrDefault(0);
		int param2OrDefault = _1.GetParam2OrDefault(0);
		_0024wSA(param1OrDefault, param2OrDefault);
		_0024ATA();
		return true;
	}

	private void _0024wSA(int _1, int _1)
	{
		ActionProcessPopup actionProcessPopup = ProcessFactory._0024pZA<ActionProcessPopup>(ProcessType.ProcessType_Popup);
		actionProcessPopup.m_popupType = _1;
		actionProcessPopup.m_popupId = _1;
		_0024ktA(actionProcessPopup);
	}

	private bool _0024WSA(ConfigDataBattleSceneActionInfo _1)
	{
		ControllerId controllerId = ((_1.Param1.get_Item(0) != 0) ? ControllerId.ControllerId_DefendPlayer0 : ControllerId.ControllerId_AttackPlayer0);
		RepeatedField<int> param = _1.Param2;
		_0024zu._0024SrC(controllerId, param);
		return true;
	}

	private bool _0024xSA(ConfigDataBattleSceneActionInfo _1)
	{
		ControllerId controllerId = ((_1.Param1.get_Item(0) != 0) ? ControllerId.ControllerId_DefendPlayer0 : ControllerId.ControllerId_AttackPlayer0);
		RepeatedField<int> param = _1.Param2;
		_0024zu._0024trC(controllerId, param, _1: true);
		return true;
	}

	private bool _0024XSA(ConfigDataBattleSceneActionInfo _1)
	{
		int num = _1.Param2.get_Item(0);
		BattleCamp battleCamp = (BattleCamp)_1.Param4.get_Item(0);
		ControllerId controllerId = BattleTeamControllerHelper._0024aeb(battleCamp, 0);
		bool flag = _1.Param6.get_Item(0) > 0;
		BattleSouShenCard battleSouShenCard = _0024zu._0024wrC(controllerId, num);
		if (flag && battleSouShenCard == null)
		{
			DebugUtility._0024Pdb("ExecActionReplaceHandCard battleCamp={0} failed to find card={1} in lib", battleCamp, num);
			return false;
		}
		if (battleSouShenCard == null)
		{
			battleSouShenCard = _0024ySA(num);
		}
		int num2 = _1.Param1.get_Item(0);
		BattleSouShenCard battleSouShenCard2 = _0024zu._0024WrC(controllerId, num2);
		_0024zu._0024xrC(controllerId, battleSouShenCard2, battleSouShenCard);
		DebugUtility._0024Odb("ExecActionReplaceHandCard oldCardId={0} newCardId={1} battleCamp={2} newCardInGroup={3}", num2, num, battleCamp, flag);
		return true;
	}

	private BattleSouShenCard _0024ySA(int _1)
	{
		BattleSouShenCard battleSouShenCard = null;
		ConfigDataSouShenNPCCardGroupCharInfo configDataSouShenNPCCardGroupCharInfo = ConfigDataLoader.Instance.GetConfigDataSouShenNPCCardGroupCharInfo(_1);
		if (configDataSouShenNPCCardGroupCharInfo != null)
		{
			battleSouShenCard = _0024zu._0024ARC(configDataSouShenNPCCardGroupCharInfo.CardId);
			if (battleSouShenCard._0024qLA() is SouShenCharacterSimpleCardInfo souShenCharacterSimpleCardInfo)
			{
				_0024YSA(configDataSouShenNPCCardGroupCharInfo, out var _2, out var _3);
				souShenCharacterSimpleCardInfo._0024emb(_2, _3);
				battleSouShenCard._0024VLA();
			}
		}
		else
		{
			battleSouShenCard = _0024zu._0024ARC(_1);
		}
		return battleSouShenCard;
	}

	private void _0024YSA(ConfigDataSouShenNPCCardGroupCharInfo _1, out List<int> _1, out List<int> _1)
	{
		_1 = new List<int>();
		_1 = new List<int>();
		List<int> list = new List<int>();
		if (_1.SkillId1 > 0)
		{
			list.Add(_1.SkillId1);
		}
		if (_1.SkillId2 > 0)
		{
			list.Add(_1.SkillId2);
		}
		if (_1.SkillId3 > 0)
		{
			list.Add(_1.SkillId3);
		}
		foreach (int item in list)
		{
			if (ConfigDataLoader.Instance.GetConfigDataSkillInfo(item) == null)
			{
				if (ConfigDataLoader.Instance.GetConfigDataPassiveSkillInfo(item) != null)
				{
					_1.Add(item);
				}
			}
			else
			{
				_1.Add(item);
			}
		}
	}

	private bool _0024zSA(ConfigDataBattleSceneActionInfo _1)
	{
		int num = _1.Param1.get_Item(0);
		BattleSouShenCard battleSouShenCard = _0024ySA(num);
		BattleCamp battleCamp = (BattleCamp)_1.Param2.get_Item(0);
		ControllerId controllerId = BattleTeamControllerHelper._0024aeb(battleCamp, 0);
		_0024zu._0024aRC(controllerId, battleSouShenCard, SouShenCardSrcType.BattleSceneAction);
		DebugUtility._0024Odb("ExecActionAddCardToHand cardId={0} battleCamp={1}", num, battleCamp);
		return true;
	}

	private bool _0024ZSA(ConfigDataBattleSceneActionInfo _1)
	{
		int num = _1.Param1.get_Item(0);
		if (ConfigDataLoader.Instance.GetConfigDataSouShenBattlePlayerCardActionInfo(num) == null)
		{
			DebugUtility._0024Pdb("ExecActionDoFixedCardAction failed to find actionId={0}", num);
			return false;
		}
		_0024zu._0024IRC(ControllerId.ControllerId_DefendPlayer0, num);
		DebugUtility._0024Odb("ExecActionDoFixedCardAction actionId={0}", num);
		return true;
	}

	private bool _0024atA(ConfigDataBattleSceneActionInfo _1)
	{
		int num = _1.Param1.get_Item(0);
		BattleActorBase battleActorBase = m_compActorContainer._0024LqC(num);
		if (battleActorBase == null)
		{
			DebugUtility._0024Pdb("ExecActionActorSemiTransparent failed to find actorId={0}", num);
			return false;
		}
		ActionProcessSemiTransparent actionProcessSemiTransparent = ProcessFactory._0024pZA<ActionProcessSemiTransparent>(ProcessType.ProcessType_SemiTransparent);
		actionProcessSemiTransparent.m_owner = battleActorBase;
		actionProcessSemiTransparent.m_fadeDuration = _1.Param2.get_Item(0);
		actionProcessSemiTransparent.m_eventDuration = _1.Param4.get_Item(0);
		actionProcessSemiTransparent.m_transparentValue = (float)_1.Param6.get_Item(0) / 10000f;
		m_compProcessQueue._0024dZc(actionProcessSemiTransparent);
		return true;
	}

	private bool _0024AtA(ConfigDataBattleSceneActionInfo _1)
	{
		if (!(m_owner is IBattleActorEnv battleActorEnv))
		{
			return false;
		}
		int num = _1.Param1.get_Item(0);
		bool flag = battleActorEnv._0024IYC(num);
		DebugUtility._0024Odb("ExecActionChangeMap battleMapIndex={0}, result={1}", num, flag);
		return flag;
	}

	private bool _0024btA(ConfigDataBattleSceneActionInfo _1)
	{
		int mapIndex = _1.Param1.get_Item(0);
		ActionProcessUpdatePostProcess actionProcessUpdatePostProcess = ProcessFactory._0024pZA<ActionProcessUpdatePostProcess>(ProcessType.ProcessType_UpdatePostProcess);
		actionProcessUpdatePostProcess.m_mapIndex = mapIndex;
		m_compProcessQueue._0024dZc(actionProcessUpdatePostProcess);
		return true;
	}

	private bool _0024BtA(ConfigDataBattleSceneActionInfo _1)
	{
		if (!(m_owner is IBattleActorEnv battleActorEnv))
		{
			return false;
		}
		int num = _1.Param1.get_Item(0);
		battleActorEnv._0024ZZC(num);
		DebugUtility._0024Odb("ExecActionAddMoralePoint addPoint={0}, moralPoint={1}", num, battleActorEnv._0024yZC());
		return true;
	}

	private bool _0024ctA(ConfigDataBattleSceneActionInfo _1)
	{
		if (!(m_owner is IBattleActorEnv battleActorEnv))
		{
			return false;
		}
		int num = _1.Param1.get_Item(0);
		battleActorEnv._0024aad(num);
		DebugUtility._0024Odb("ExecActionSetMoralePoint target={0}", num);
		return true;
	}

	private bool _0024CtA(ConfigDataBattleSceneActionInfo _1)
	{
		if (!(m_owner is IBattleActorEnv battleActorEnv))
		{
			return false;
		}
		int num = _1.Param1.get_Item(0);
		bool flag = _1.Param1.get_Item(1) > 0;
		battleActorEnv._0024Aad(num, flag);
		DebugUtility._0024Odb("ExecActionChangeMoraleBar moralConfId={0}, inheritCurrentMorale={1}", num, flag);
		return true;
	}

	private bool _0024dtA(ConfigDataBattleSceneActionInfo _1)
	{
		bool flag = _1.Param1.get_Item(0) > 0;
		m_compProcessQueue._0024DAb(flag);
		return true;
	}

	private bool _0024DtA(ConfigDataBattleSceneActionInfo _1)
	{
		int num = _1.Param1.get_Item(0);
		BattleActorBase battleActorBase = m_compActorContainer._0024LqC(num);
		if (battleActorBase == null)
		{
			DebugUtility._0024Pdb("ExecActionChangeTalent failed, config id:{0}, no actor:{1}", _1.ID, num);
			return false;
		}
		int num2 = _1.Param2.get_Item(0);
		battleActorBase._0024OcC(num2);
		return true;
	}

	private bool _0024etA(ConfigDataBattleSceneActionInfo _1)
	{
		int num = _1.Param1.get_Item(0);
		bool flag = false;
		if (_1.Param2.Count > 0)
		{
			flag = _1.Param2.get_Item(0) > 0;
		}
		int param = _1.Param12;
		bool flag2 = _1.Param4.Count > 0 && _1.Param4.get_Item(0) == 1;
		m_compProcessQueue._0024fAb(num, flag, param, flag2);
		return true;
	}

	private bool _0024EtA(ConfigDataBattleSceneActionInfo _1)
	{
		if (_1.Param1.Count == 0)
		{
			DebugUtility._0024Pdb("ExecActionUpdateGodDemonLinkSlot failed, config id:{0}, Param1 is empty", _1.ID);
			return false;
		}
		int num = _1.Param1.get_Item(0);
		BattleActorBase battleActorBase = m_compActorContainer._0024LqC(num);
		if (battleActorBase == null)
		{
			DebugUtility._0024Pdb("ExecActionUpdateGodDemonLinkSlot failed, config id:{0}, no actor:{1}", _1.ID, num);
			return false;
		}
		bool flag = false;
		if (_1.Param2.Count > 0)
		{
			if (_1.Param2.get_Item(0) != 1 && _1.Param2.get_Item(0) != 2)
			{
				DebugUtility._0024Pdb("ExecActionUpdateGodDemonLinkSlot failed, config id:{0}, Param2:0 error. must be 1/2", _1.ID);
				return false;
			}
			flag = _1.Param2.get_Item(0) == 1;
			ActorSign? actorSign = null;
			if (_1.Param4.Count > 0)
			{
				actorSign = (ActorSign)_1.Param4.get_Item(0);
			}
			int? num2 = null;
			if (_1.Param6.Count > 0)
			{
				num2 = _1.Param6.get_Item(0);
			}
			battleActorBase._0024eeC(flag, actorSign, num2);
			return true;
		}
		DebugUtility._0024Pdb("ExecActionUpdateGodDemonLinkSlot failed, config id:{0}, Param2 is empty", _1.ID);
		return false;
	}

	private bool _0024ftA(ConfigDataBattleSceneActionInfo _1)
	{
		bool flag = _1.GetParam1OrDefault(0) > 0;
		if (_0024Zu != null)
		{
			_0024Zu._0024ead(flag);
		}
		return true;
	}

	private bool _0024FtA(ConfigDataBattleSceneActionInfo _1)
	{
		if (_0024Zu != null)
		{
			int param1OrDefault = _1.GetParam1OrDefault(0);
			_0024Zu._0024mcd(param1OrDefault);
		}
		return true;
	}

	private bool _0024gtA(ConfigDataBattleSceneActionInfo _1)
	{
		if (m_compSelectBuf != null)
		{
			int num = ((_0024Zu != null) ? _0024Zu._0024cad() : 0);
			m_compSelectBuf._0024ncd(num, _1: false, _1.Param1);
		}
		return true;
	}

	private bool _0024GtA(ConfigDataBattleSceneActionInfo _1)
	{
		bool result = true;
		foreach (int item in _1.Param1)
		{
			if (!m_compEventTrigger._0024pTC(item))
			{
				result = false;
			}
		}
		return result;
	}

	private bool _0024htA(ConfigDataBattleSceneActionInfo _1)
	{
		foreach (int item in _1.Param1)
		{
			m_compEventTrigger._0024oTC(item, _1.Param2.Count > 0 && _1.Param2.get_Item(0) == 1);
		}
		return true;
	}

	private bool _0024HtA(ConfigDataBattleSceneActionInfo _1)
	{
		foreach (int item in _1.Param1)
		{
			m_compEventTrigger._0024MTC(item);
		}
		return true;
	}

	private bool _0024itA(ConfigDataBattleSceneActionInfo _1)
	{
		int num = 0;
		if (_1.Param1.Count > 0)
		{
			num = _1.Param1.get_Item(0);
		}
		SkillFormType skillFormType = (SkillFormType)_1.Param2.get_Item(0);
		BattleGrid battleGrid = null;
		if (_1.Param3.Count > 0)
		{
			battleGrid = _0024yu._0024EZc(_1.Param3.get_Item(0).X, _1.Param3.get_Item(0).Y);
		}
		int num2 = 0;
		if (_1.Param4.Count > 0)
		{
			num2 = _1.Param4.get_Item(0);
		}
		int num3 = m_owner._0024RyC()._0024gUC() + num2;
		if (num2 == 0)
		{
			num3 = 0;
		}
		if (num != 0 && battleGrid == null)
		{
			BattleActorChar battleActorChar = (BattleActorChar)m_owner._0024pyC()._0024LqC(num);
			if (battleActorChar == null)
			{
				DebugUtility._0024Pdb("ExecActionAddPveFog failed, config id:{0}, actorId={1} not find", _1.ID, num);
				return false;
			}
			battleGrid = battleActorChar._0024WbC();
		}
		if (battleGrid != null)
		{
			ListUsePool<BattleGrid> listUsePool = SkillFormHelper._0024By(m_owner as BattleBase, battleGrid, skillFormType);
			foreach (BattleGrid item in listUsePool)
			{
				if (item != null)
				{
					_0024yu._0024PZc(item, num3, _1: true);
				}
			}
			listUsePool._0024Hf();
		}
		m_owner._0024RyC()._0024XUC(null, null);
		return true;
	}

	private bool _0024ItA(ConfigDataBattleSceneActionInfo _1)
	{
		int num = 0;
		if (_1.Param1.Count > 0)
		{
			num = _1.Param1.get_Item(0);
		}
		SkillFormType skillFormType = (SkillFormType)_1.Param2.get_Item(0);
		BattleGrid battleGrid = null;
		if (_1.Param3.Count > 0)
		{
			battleGrid = _0024yu._0024EZc(_1.Param3.get_Item(0).X, _1.Param3.get_Item(0).Y);
		}
		int num2 = 0;
		if (_1.Param4.Count > 0)
		{
			num2 = _1.Param4.get_Item(0);
		}
		int num3 = m_owner._0024RyC()._0024gUC() + num2;
		if (num2 == 0)
		{
			num3 = 0;
		}
		if (num != 0 && battleGrid == null)
		{
			BattleActorChar battleActorChar = (BattleActorChar)m_owner._0024pyC()._0024LqC(num);
			if (battleActorChar == null)
			{
				DebugUtility._0024Pdb("ExecActionAddPveFog failed, config id:{0}, actorId={1} not find", _1.ID, num);
				return false;
			}
			battleGrid = battleActorChar._0024WbC();
		}
		if (battleGrid != null)
		{
			ListUsePool<BattleGrid> listUsePool = SkillFormHelper._0024By(m_owner as BattleBase, battleGrid, skillFormType);
			foreach (BattleGrid item in listUsePool)
			{
				if (item != null)
				{
					_0024yu._0024PZc(item, num3, _1: false);
				}
			}
			listUsePool._0024Hf();
		}
		m_owner._0024RyC()._0024XUC(null, null);
		return true;
	}

	private bool _0024jtA(ConfigDataBattleSceneActionInfo _1)
	{
		_0024ATA();
		foreach (int item in _1.Param1)
		{
			BattleActorBase battleActorBase = m_compActorContainer._0024LqC(item);
			if (battleActorBase == null)
			{
				DebugUtility._0024pdb("ConfigDataBattleSceneActionInfo actor not exists actorId:{0} sceneActionId:{1}", item, _1.ID);
				continue;
			}
			foreach (int item2 in _1.Param2)
			{
				switch (item2)
				{
				case 1:
					battleActorBase._0024lcC(BufCategory.BufCategory_Enhance, -1, _1: true);
					break;
				case 2:
					battleActorBase._0024lcC(BufCategory.BufCategory_Weak, -1, _1: true);
					break;
				case 3:
					battleActorBase._0024mcC(_0024xu, -1, _1: true, null, _1: true, (ActorBufBase actorBufBase) =>
					{
						BattleActorChar battleActorChar = actorBufBase._0024al();
						BattleActorChar battleActorChar2 = actorBufBase._0024bl();
						return battleActorChar2 != null && !BattleTeamTypeRelationship._0024FyA(battleActorChar, battleActorChar2);
					});
					break;
				default:
					DebugUtility._0024pdb("DetachBuffV2 sceneActionId:{0} actorId:{1} Param2 error:{2}", _1.ID, item, item2);
					break;
				}
			}
		}
		_0024ATA();
		return true;
	}

	private bool _0024JtA(ActorBufBase _1)
	{
		BattleActorChar battleActorChar = _1._0024al();
		BattleActorChar battleActorChar2 = _1._0024bl();
		if (battleActorChar2 == null)
		{
			return false;
		}
		return !BattleTeamTypeRelationship._0024FyA(battleActorChar, battleActorChar2);
	}

	private void _0024ktA(ActionProcess _1)
	{
		m_compProcessQueue._0024dZc(_1);
	}

	private void _0024KtA(IEnumerable<ActionProcess> _1)
	{
		foreach (ActionProcess item in _1)
		{
			m_compProcessQueue._0024dZc(item);
		}
	}

	private void _0024ltA()
	{
		m_compProcessQueue._0024AZc();
	}

	private void _0024LtA(string _1)
	{
		ActionProcessPlayMusic actionProcessPlayMusic = ProcessFactory._0024pZA<ActionProcessPlayMusic>(ProcessType.ProcessType_PlayMusic);
		actionProcessPlayMusic.m_bgm = _1;
		_0024ktA(actionProcessPlayMusic);
	}

	private void _0024mtA(string _1)
	{
		ActionProcessPlaySound actionProcessPlaySound = ProcessFactory._0024pZA<ActionProcessPlaySound>(ProcessType.ProcessType_PlaySound);
		actionProcessPlaySound.m_resName = _1;
		_0024ktA(actionProcessPlaySound);
	}

	private void _0024MtA(BattleActorBase _1, BattleActorBase _1, int? _1)
	{
		m_compProcessQueue._0024Nab(_1, _1, _1);
	}

	private void _0024ntA(List<GridPosition> _1, int _1, int _1, List<GridPosition> _1)
	{
		ActionProcessTerrainEffect actionProcessTerrainEffect = ProcessFactory._0024pZA<ActionProcessTerrainEffect>(ProcessType.ProcessType_TerrainEffect);
		actionProcessTerrainEffect.m_effectId = _1;
		actionProcessTerrainEffect.m_effectInstance = _1;
		actionProcessTerrainEffect.m_locations = _1;
		actionProcessTerrainEffect.m_directLocations = _1;
		_0024ktA(actionProcessTerrainEffect);
	}

	private void _0024NtA(GridPosition _1, int _1, bool _1)
	{
		ActionProcessCameraFocusPositionByTime actionProcessCameraFocusPositionByTime = ProcessFactory._0024pZA<ActionProcessCameraFocusPositionByTime>(ProcessType.ProcessType_CameraFocusPositionByTime);
		actionProcessCameraFocusPositionByTime.m_position = _1;
		actionProcessCameraFocusPositionByTime.m_time = _1;
		actionProcessCameraFocusPositionByTime.m_immediatelyEnd = _1;
		_0024ktA(actionProcessCameraFocusPositionByTime);
	}

	private void _0024otA(ConfigDataBattleSceneActionInfo _1)
	{
		GridPosition position = _1.Param3.get_Item(0);
		int param4OrDefault = _1.GetParam4OrDefault(0);
		int param2OrDefault = _1.GetParam2OrDefault(0);
		int param1OrDefault = _1.GetParam1OrDefault(0);
		int param6OrDefault = _1.GetParam6OrDefault(0);
		ActionProcessSceneEclipse actionProcessSceneEclipse = ProcessFactory._0024pZA<ActionProcessSceneEclipse>(ProcessType.ProcessType_SceneEclipse);
		actionProcessSceneEclipse.m_position = position;
		actionProcessSceneEclipse.m_duration = param4OrDefault;
		actionProcessSceneEclipse.m_speed = param2OrDefault;
		actionProcessSceneEclipse.m_eclipseType = param1OrDefault;
		actionProcessSceneEclipse.m_eclipseStyle = param6OrDefault;
		_0024ktA(actionProcessSceneEclipse);
	}

	private void _0024OtA(GridPosition _1, int _1, bool _1)
	{
		ActionProcessCameraFocusPosition actionProcessCameraFocusPosition = ProcessFactory._0024pZA<ActionProcessCameraFocusPosition>(ProcessType.ProcessType_CameraFocusPosition);
		actionProcessCameraFocusPosition.m_position = _1;
		actionProcessCameraFocusPosition.m_speed = _1;
		actionProcessCameraFocusPosition.m_immediatelyEnd = _1;
		_0024ktA(actionProcessCameraFocusPosition);
	}

	private void _0024ptA(int _1, int _1, bool _1)
	{
		ActionProcessCameraFocusActor actionProcessCameraFocusActor = ProcessFactory._0024pZA<ActionProcessCameraFocusActor>(ProcessType.ProcessType_CameraFocusActor);
		actionProcessCameraFocusActor.m_actorId = _1;
		actionProcessCameraFocusActor.m_speed = _1;
		actionProcessCameraFocusActor.m_immediatelyEnd = _1;
		_0024ktA(actionProcessCameraFocusActor);
	}

	private void _0024PtA(int _1, int _1)
	{
		ActionProcessDialog actionProcessDialog = ProcessFactory._0024pZA<ActionProcessDialog>(ProcessType.ProcessType_Dialog);
		actionProcessDialog.m_dialogId = _1;
		actionProcessDialog.m_dialogType = _1;
		_0024ktA(actionProcessDialog);
	}

	private void _0024qtA(BattleActorChar _1, Grid2D _1, bool _1 = false, int _1 = 0, int _1 = 0, int _1 = 0, bool _1 = true)
	{
		m_compProcessQueue._0024Hab(_1, _1, _1, _1, _1, _1, _1);
	}

	private void _0024QtA(BattleActorChar _1, ConfigDataBattleSceneActionInfo _1)
	{
		ActionProcessActorAnimation actionProcessActorAnimation = ProcessFactory._0024pZA<ActionProcessActorAnimation>(ProcessType.ProcessType_ActorAnimation);
		actionProcessActorAnimation.m_owner = _1;
		actionProcessActorAnimation.m_actorId = _1._0024EbC();
		actionProcessActorAnimation.m_dramaBehaviorId = _1.Param2.get_Item(0);
		actionProcessActorAnimation.m_lifeTime = _1.Param4.get_Item(0);
		actionProcessActorAnimation.m_rootMotionRatio = (float)_1.Param12 / 1000f;
		if (actionProcessActorAnimation.m_dramaBehaviorId == -1)
		{
			actionProcessActorAnimation.m_animationName = _1.Param5;
			actionProcessActorAnimation.m_animationDuration = _1.Param6.get_Item(0);
		}
		_0024ktA(actionProcessActorAnimation);
	}

	private void _0024rtA(BattleActorBase _1, int _1)
	{
		ActionProcessActorAnimationEnd actionProcessActorAnimationEnd = ProcessFactory._0024pZA<ActionProcessActorAnimationEnd>(ProcessType.ProcessType_ActorAnimationEnd);
		actionProcessActorAnimationEnd.m_owner = _1;
		actionProcessActorAnimationEnd.m_actorId = _1._0024EbC();
		actionProcessActorAnimationEnd.m_animationId = _1;
		_0024ktA(actionProcessActorAnimationEnd);
	}

	private void _0024RtA(int _1, bool _1 = false)
	{
		ActionProcessDelay actionProcessDelay = ProcessFactory._0024pZA<ActionProcessDelay>(ProcessType.ProcessType_Delay);
		actionProcessDelay.m_delayTime = _1;
		actionProcessDelay.m_ignoreTimeScale = _1;
		_0024ktA(actionProcessDelay);
	}

	private void _0024stA(int _1, int _1, string _1)
	{
		ActionProcessMorphAnimation actionProcessMorphAnimation = ProcessFactory._0024pZA<ActionProcessMorphAnimation>(ProcessType.ProcessType_MorphAnimation);
		actionProcessMorphAnimation.m_fadeTime = _1;
		actionProcessMorphAnimation.m_actorId = _1;
		actionProcessMorphAnimation.m_res = _1;
		_0024ktA(actionProcessMorphAnimation);
	}

	private void _0024StA(int _1, string _1)
	{
		ActionProcessMorphAnimationQueue actionProcessMorphAnimationQueue = ProcessFactory._0024pZA<ActionProcessMorphAnimationQueue>(ProcessType.ProcessType_MorphAnimationQueue);
		actionProcessMorphAnimationQueue.m_actorId = _1;
		actionProcessMorphAnimationQueue.m_eventStr = _1;
		_0024ktA(actionProcessMorphAnimationQueue);
	}

	private void _0024ttA(List<int> _1, bool _1)
	{
		ActionProcessSceneObjSetActive actionProcessSceneObjSetActive = ProcessFactory._0024pZA<ActionProcessSceneObjSetActive>(ProcessType.ProcessType_SceneObjSetActive);
		actionProcessSceneObjSetActive.m_idList = _1;
		actionProcessSceneObjSetActive.m_active = _1;
		_0024ktA(actionProcessSceneObjSetActive);
	}

	private void _0024TtA(List<int> _1, int _1, int _1, int _1)
	{
		ActionProcessSceneObjSetPosition actionProcessSceneObjSetPosition = ProcessFactory._0024pZA<ActionProcessSceneObjSetPosition>(ProcessType.ProcessType_SceneObjSetPosition);
		actionProcessSceneObjSetPosition.m_idList = _1;
		actionProcessSceneObjSetPosition.m_x = _1;
		actionProcessSceneObjSetPosition.m_y = _1;
		actionProcessSceneObjSetPosition.m_z = _1;
		_0024ktA(actionProcessSceneObjSetPosition);
	}

	private void _0024utA(List<int> _1, int _1, int _1, int _1)
	{
		ActionProcessSceneObjSetRotation actionProcessSceneObjSetRotation = ProcessFactory._0024pZA<ActionProcessSceneObjSetRotation>(ProcessType.ProcessType_SceneObjSetRotation);
		actionProcessSceneObjSetRotation.m_idList = _1;
		actionProcessSceneObjSetRotation.m_x = _1;
		actionProcessSceneObjSetRotation.m_y = _1;
		actionProcessSceneObjSetRotation.m_z = _1;
		_0024ktA(actionProcessSceneObjSetRotation);
	}

	private void _0024UtA(ConfigDataBattleSceneActionInfo _1)
	{
		int param1OrDefault = _1.GetParam1OrDefault(0);
		int actor = ((param1OrDefault != 0) ? _1.GetParam2OrDefault(0) : 0);
		ActionProcessTimeLine actionProcessTimeLine = ProcessFactory._0024pZA<ActionProcessTimeLine>(ProcessType.ProcessType_TimeLine);
		if (param1OrDefault != 0 && _1.Param3 != null && _1.Param3.Count > 0)
		{
			actionProcessTimeLine.m_positionX = _1.Param3.get_Item(0).X;
			actionProcessTimeLine.m_positionZ = _1.Param3.get_Item(0).Y;
		}
		actionProcessTimeLine.m_timeLineId = param1OrDefault;
		actionProcessTimeLine.m_actor = actor;
		actionProcessTimeLine.m_positionY = _1.GetParam4OrDefault(0);
		actionProcessTimeLine.m_isLoopMode = _1.GetParam6OrDefault(0) != 0;
		_0024ktA(actionProcessTimeLine);
	}

	private void _0024vtA(int _1)
	{
		ActionProcessCameraFollow actionProcessCameraFollow = ProcessFactory._0024pZA<ActionProcessCameraFollow>(ProcessType.ProcessType_CameraFollow);
		actionProcessCameraFollow.m_followActorId = _1;
		_0024ktA(actionProcessCameraFollow);
	}

	private void _0024VtA(BattleActorBase _1, int _1, int _1)
	{
		ActionProcessFadeIn actionProcessFadeIn = ProcessFactory._0024pZA<ActionProcessFadeIn>(ProcessType.ProcessType_FadeIn);
		actionProcessFadeIn.m_owner = _1;
		actionProcessFadeIn.m_fadeDuration = _1;
		actionProcessFadeIn.m_eventDuration = _1;
		_0024ktA(actionProcessFadeIn);
	}

	private void _0024wtA(BattleActorBase _1, int _1, int _1)
	{
		ActionProcessFadeOut actionProcessFadeOut = ProcessFactory._0024pZA<ActionProcessFadeOut>(ProcessType.ProcessType_FadeOut);
		actionProcessFadeOut.m_owner = _1;
		actionProcessFadeOut.m_fadeDuration = _1;
		actionProcessFadeOut.m_eventDuration = _1;
		_0024ktA(actionProcessFadeOut);
	}

	private void _0024WtA(BattleActorBase _1, Grid2D _1)
	{
		ActionProcessBindFaceTarget actionProcessBindFaceTarget = ProcessFactory._0024pZA<ActionProcessBindFaceTarget>(ProcessType.ProcessType_BindFaceTarget);
		actionProcessBindFaceTarget.m_owner = _1;
		actionProcessBindFaceTarget.m_targetLocation = _1;
		_0024ktA(actionProcessBindFaceTarget);
	}

	private void _0024xtA(BattleActorBase _1)
	{
		ActionProcessUnBindFaceTarget actionProcessUnBindFaceTarget = ProcessFactory._0024pZA<ActionProcessUnBindFaceTarget>(ProcessType.ProcessType_UnBindFaceTarget);
		actionProcessUnBindFaceTarget.m_owner = _1;
		_0024ktA(actionProcessUnBindFaceTarget);
	}

	private void _0024XtA()
	{
		ActionProcessCloseLoadingUI actionProcessCloseLoadingUI = ProcessFactory._0024pZA<ActionProcessCloseLoadingUI>(ProcessType.ProcessType_CloseLoadingUI);
		_0024ktA(actionProcessCloseLoadingUI);
	}

	private void _0024ytA(int _1, bool _1)
	{
		ActionProcessCameraFadeIn actionProcessCameraFadeIn = ProcessFactory._0024pZA<ActionProcessCameraFadeIn>(ProcessType.ProcessType_CameraFadeIn);
		actionProcessCameraFadeIn.m_blackFlag = _1;
		actionProcessCameraFadeIn.m_isOnTop = _1;
		_0024ktA(actionProcessCameraFadeIn);
	}

	private void _0024YtA(int _1)
	{
		ActionProcessCameraFadeOut actionProcessCameraFadeOut = ProcessFactory._0024pZA<ActionProcessCameraFadeOut>(ProcessType.ProcessType_CameraFadeOut);
		actionProcessCameraFadeOut.m_blackFlag = _1;
		_0024ktA(actionProcessCameraFadeOut);
	}

	private void _0024ztA(int _1, int _1, int _1)
	{
		ActionProcessCameraShake actionProcessCameraShake = ProcessFactory._0024pZA<ActionProcessCameraShake>(ProcessType.ProcessType_CameraShake);
		actionProcessCameraShake.m_amplitude = _1;
		actionProcessCameraShake.m_frequency = _1;
		actionProcessCameraShake.m_duration = _1;
		_0024ktA(actionProcessCameraShake);
	}

	private void _0024ZtA()
	{
		ActionProcessCutSceneEnd actionProcessCutSceneEnd = ProcessFactory._0024pZA<ActionProcessCutSceneEnd>(ProcessType.ProcessType_CutSceneEnd);
		_0024ktA(actionProcessCutSceneEnd);
	}

	private void _0024aTA()
	{
		ActionProcessCutSceneBegin actionProcessCutSceneBegin = ProcessFactory._0024pZA<ActionProcessCutSceneBegin>(ProcessType.ProcessType_CutSceneBegin);
		_0024ktA(actionProcessCutSceneBegin);
	}

	private void _0024ATA()
	{
		m_compProcessQueue._0024bab();
	}

	private void _0024bTA(ConfigDataBattleSceneActionInfo _1)
	{
		ActionProcessSceneActionBegin actionProcessSceneActionBegin = ProcessFactory._0024pZA<ActionProcessSceneActionBegin>(ProcessType.ProcessType_SceneActionBegin);
		if (_1.ActionType == BattleSceneActionType.BattleSceneActionType_ChangeBigBloodBossId && _1.Param1.Count > 0 && _1.Param1.get_Item(0) >= 0)
		{
			actionProcessSceneActionBegin.m_bigBloodBossId = _1.Param1.get_Item(0);
		}
		_0024ktA(actionProcessSceneActionBegin);
	}

	private void _0024BTA()
	{
		ActionProcessSceneActionEnd actionProcessSceneActionEnd = ProcessFactory._0024pZA<ActionProcessSceneActionEnd>(ProcessType.ProcessType_SceneActionEnd);
		_0024ktA(actionProcessSceneActionEnd);
	}

	private void _0024cTA(BattleActorBase _1, Grid2D? _1, int? _1)
	{
		m_compProcessQueue._0024Kab(null, _1, 0, 0, _1, _1);
	}

	private void _0024CTA(ProcessType _1)
	{
		_0024ktA(ProcessFactory._0024OZA(_1));
	}

	private void _0024dTA(BattleActorBase _1, Grid2D _1, bool _1)
	{
		m_compProcessQueue._0024zZA(_1, _1, _1, 0, 0);
	}

	private void _0024DTA(int _1)
	{
		ActionProcessShowTipWindow actionProcessShowTipWindow = ProcessFactory._0024pZA<ActionProcessShowTipWindow>(ProcessType.ProcessType_ShowTipWindow);
		actionProcessShowTipWindow.m_battleStringId = _1;
		_0024ktA(actionProcessShowTipWindow);
	}

	private void _0024eTA(ConfigDataBattleSceneActionInfo _1)
	{
		ActionProcessSceneRectEclipse actionProcessSceneRectEclipse = ProcessFactory._0024pZA<ActionProcessSceneRectEclipse>(ProcessType.ProcessType_SceneRectEclipse);
		if (_1.Param3.Count >= 2)
		{
			actionProcessSceneRectEclipse.m_startGrid = new Grid2D(_1.Param3.get_Item(0).X, _1.Param3.get_Item(0).Y);
			actionProcessSceneRectEclipse.m_endGrid = new Grid2D(_1.Param3.get_Item(1).X, _1.Param3.get_Item(1).Y);
		}
		_0024ktA(actionProcessSceneRectEclipse);
	}

	private void _0024ETA(ConfigDataBattleSceneActionInfo _1)
	{
		ActionProcessScreenEffect actionProcessScreenEffect = ProcessFactory._0024pZA<ActionProcessScreenEffect>(ProcessType.ProcessType_ScreenEffect);
		actionProcessScreenEffect.m_effectId = _1.GetParam1OrDefault(0);
		actionProcessScreenEffect.m_isLoop = _1.GetParam2OrDefault(0) == 1;
		_0024ktA(actionProcessScreenEffect);
	}

	private void _0024fTA(ConfigDataBattleSceneActionInfo _1)
	{
		ActionProcessChangeBgm actionProcessChangeBgm = ProcessFactory._0024pZA<ActionProcessChangeBgm>(ProcessType.ProcessType_ChangeBgm);
		actionProcessChangeBgm.m_paramStr = _1.Param5;
		_0024ktA(actionProcessChangeBgm);
	}

	private void _0024FTA(ConfigDataBattleSceneActionInfo _1)
	{
		ActionProcessChangeOverrideAnim actionProcessChangeOverrideAnim = ProcessFactory._0024pZA<ActionProcessChangeOverrideAnim>(ProcessType.ProcessType_ChangeOverrideAnim);
		actionProcessChangeOverrideAnim.m_actorId = _1.GetParam1OrDefault(0);
		actionProcessChangeOverrideAnim.m_originAnimClipName = _1.Param5;
		actionProcessChangeOverrideAnim.m_overrideAnimClipName = _1.Param14;
		_0024ktA(actionProcessChangeOverrideAnim);
	}

	private void _0024gTA(ConfigDataBattleSceneActionInfo _1)
	{
		ActionProcessResetOverrideAnim actionProcessResetOverrideAnim = ProcessFactory._0024pZA<ActionProcessResetOverrideAnim>(ProcessType.ProcessType_ResetOverrideAnim);
		actionProcessResetOverrideAnim.m_actorId = _1.GetParam1OrDefault(0);
		actionProcessResetOverrideAnim.m_originAnimClipName = _1.Param5;
		_0024ktA(actionProcessResetOverrideAnim);
	}

	private void _0024GTA(ConfigDataBattleSceneActionInfo _1)
	{
		ActionProcessChangeMoveSpeedRate actionProcessChangeMoveSpeedRate = ProcessFactory._0024pZA<ActionProcessChangeMoveSpeedRate>(ProcessType.ProcessType_ChangeMoveSpeedRate);
		actionProcessChangeMoveSpeedRate.m_actorId = _1.GetParam1OrDefault(0);
		actionProcessChangeMoveSpeedRate.m_rate = _1.Param12;
		_0024ktA(actionProcessChangeMoveSpeedRate);
	}

	private void _0024hTA(ConfigDataBattleSceneActionInfo _1)
	{
		ActionProcessResetMoveSpeedRate actionProcessResetMoveSpeedRate = ProcessFactory._0024pZA<ActionProcessResetMoveSpeedRate>(ProcessType.ProcessType_ResetMoveSpeedRate);
		actionProcessResetMoveSpeedRate.m_actorId = _1.GetParam1OrDefault(0);
		_0024ktA(actionProcessResetMoveSpeedRate);
	}

	private void _0024HTA(ConfigDataBattleSceneActionInfo _1)
	{
		_0024ATA();
		List<BattleActorChar> list = null;
		foreach (BattleActorChar item in m_owner._0024pyC()._0024oqC())
		{
			if (item._0024oeC() && item._0024KbC()._0024YHA() && !(item is BattleActorWeatherBuf) && !(item is BattleActorEnclosureBuf))
			{
				if (list == null)
				{
					list = new List<BattleActorChar>();
				}
				list.Add(item);
			}
		}
		if (list != null)
		{
			foreach (BattleActorChar item2 in list)
			{
				item2._0024SEC();
				item2._0024oab(item2, false);
			}
		}
		_0024ATA();
	}

	private bool _0024iTA()
	{
		List<BattleActorGroundBuf> list = new List<BattleActorGroundBuf>();
		foreach (BattleActorChar item in m_compActorContainer._0024oqC())
		{
			if (item is BattleActorGroundBuf battleActorGroundBuf && !battleActorGroundBuf._0024sEC())
			{
				list.Add(battleActorGroundBuf);
			}
		}
		_0024ATA();
		foreach (BattleActorGroundBuf item2 in list)
		{
			if (!item2._0024sEC())
			{
				item2._0024SEC();
				item2._0024oab(item2, false);
			}
		}
		m_owner._0024RyC()._0024VUC();
		_0024ATA();
		return true;
	}

	private bool _0024ITA()
	{
		List<BattleActorChar> list = new List<BattleActorChar>();
		foreach (BattleActorChar item in m_compActorContainer._0024oqC())
		{
			if (item.Master != null && !item._0024sEC())
			{
				list.Add(item);
			}
		}
		_0024ATA();
		foreach (BattleActorChar item2 in list)
		{
			if (!item2._0024sEC())
			{
				item2._0024SEC();
				item2._0024oab(item2, false);
			}
		}
		m_owner._0024RyC()._0024VUC();
		_0024ATA();
		return true;
	}

	private void _0024jTA(ConfigDataBattleSceneActionInfo _1)
	{
		BattleDir battleDir = (BattleDir)_1.Param1.get_Item(0);
		int num = _1.Param2.get_Item(0);
		BattleTeamType battleTeamType = BattleTeamType.Invalid;
		if (_1.Param4.Count > 0)
		{
			battleTeamType = (BattleTeamType)_1.Param4.get_Item(0);
		}
		List<BattleGrid> list = new List<BattleGrid>();
		if (_1.Param3.Count == 0)
		{
			list.AddRange(_0024yu._0024hZc());
		}
		else
		{
			foreach (GridPosition item in _1.Param3)
			{
				BattleGrid battleGrid = _0024yu._0024fZc(item._0024yH());
				if (battleGrid != null)
				{
					list.Add(battleGrid);
				}
			}
		}
		List<BattleActorChar> list2 = new List<BattleActorChar>();
		foreach (BattleGrid item2 in list)
		{
			BattleActorChar battleActorChar = item2._0024jH();
			if (battleActorChar != null && !battleActorChar._0024oeC() && (battleTeamType == BattleTeamType.Invalid || battleActorChar._0024kbC() == battleTeamType) && !list2.Contains(battleActorChar))
			{
				list2.Add(battleActorChar);
			}
		}
		if (list2.Count != 0)
		{
			_0024ATA();
			BattlePassiveMoveHelper._0024QCb(m_owner as IBattleActorEnv, battleDir, list2, PassiveMoveType.PassiveMoveType_Push, num, null, null, null, null, 0, _1: true);
			_0024ATA();
			_0024JTA();
		}
	}

	private void _0024JTA()
	{
		m_owner._0024RyC()._0024VUC();
		m_owner._0024RyC()._0024xUC();
		m_owner._0024RyC()._0024YUC();
	}

	private void _0024kTA(ConfigDataBattleSceneActionInfo _1)
	{
		bool flag = _1.Param1.get_Item(0) != 0;
		_0024yu._0024nZc(flag);
		m_owner._0024RyC()._0024yUC(_1.Param1.get_Item(0));
	}

	private bool _0024KTA(ConfigDataBattleSceneActionInfo _1)
	{
		int num = _1.Param1.get_Item(0);
		foreach (GridPosition item in _1.Param3)
		{
			BattleGrid battleGrid = _0024yu._0024EZc(item.X, item.Y);
			if (battleGrid == null)
			{
				DebugUtility._0024Pdb("ExecActionModifyNotPveWarFogGridList fail battleGrid is not exist sceneActionId:{0} x:{1} y:{2}", _1.ID, item.X, item.Y);
			}
			else
			{
				_0024yu._0024rZc(num, battleGrid);
			}
		}
		if (_1.Param7.Count == 2)
		{
			int x;
			int x2;
			if (_1.Param7.get_Item(0).X < _1.Param7.get_Item(1).X)
			{
				x = _1.Param7.get_Item(0).X;
				x2 = _1.Param7.get_Item(1).X;
			}
			else
			{
				x = _1.Param7.get_Item(1).X;
				x2 = _1.Param7.get_Item(0).X;
			}
			int y;
			int y2;
			if (_1.Param7.get_Item(0).Y < _1.Param7.get_Item(1).Y)
			{
				y = _1.Param7.get_Item(0).Y;
				y2 = _1.Param7.get_Item(1).Y;
			}
			else
			{
				y = _1.Param7.get_Item(1).Y;
				y2 = _1.Param7.get_Item(0).Y;
			}
			for (int i = x; i <= x2; i++)
			{
				for (int j = y; j <= y2; j++)
				{
					BattleGrid battleGrid2 = _0024yu._0024EZc(i, j);
					if (battleGrid2 == null)
					{
						DebugUtility._0024Pdb("ExecActionModifyNotPveWarFogGridList fail battleGrid is not exist sceneActionId:{0} x:{1} y:{2}", _1.ID, i, j);
					}
					else
					{
						_0024yu._0024rZc(num, battleGrid2);
					}
				}
			}
		}
		m_owner._0024RyC()._0024XUC(null, null);
		return true;
	}

	private void _0024lTA(ConfigDataBattleSceneActionInfo _1)
	{
		GridType gridType = (GridType)_1.Param1.get_Item(0);
		bool flag = false;
		if (_1.Param2.Count > 0)
		{
			flag = _1.Param2.get_Item(0) > 0;
		}
		foreach (GridPosition item in _1.Param3)
		{
			BattleGrid battleGrid = _0024yu._0024fZc(item._0024yH());
			if (battleGrid == null)
			{
				DebugUtility._0024Pdb($"ConfigDataBattleSceneActionInfo error grid invalid. sceneActionId:{_1.ID} x:{item.X} y:{item.Y}");
			}
			else
			{
				battleGrid._0024DH(gridType, flag);
			}
		}
	}

	private void _0024LTA(BattleActorBase _1, int _1, int _1)
	{
		m_compProcessQueue._0024pab(_1, _1, _1);
	}

	private void _0024mTA(ConfigDataBattleSceneActionInfo _1)
	{
		_0024yu._0024sZc(_1.Param1.get_Item(0));
	}

	private void _0024MTA(BattleActorChar _1)
	{
		BattleEventOnActorMove battleEventOnActorMove = new BattleEventOnActorMove(_1);
		m_owner._0024RyC()._0024tvC(battleEventOnActorMove);
	}
}
