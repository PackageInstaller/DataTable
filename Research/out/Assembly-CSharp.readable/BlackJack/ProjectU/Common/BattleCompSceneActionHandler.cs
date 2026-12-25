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

public class BattleCompSceneActionHandler(IBattleCompOwner p1) : BattleCompBase(p1), IBattleCompSceneActionHandler, IBattleCompBase
{
	private static readonly List<BufCategory> _0024mU = new List<BufCategory>
	{
		BufCategory.BufCategory_Enhance,
		BufCategory.BufCategory_Weak
	};

	[CompilerGenerated]
	private Action _0024MU;

	protected IBattleCompCutscene m_compCutscene;

	protected IBattleCompProcessQueue m_compProcessQueue;

	protected IBattleCompActorContainer m_compActorContainer;

	protected IBattleCompEventTrigger m_compEventTrigger;

	private IBattleCompMap _0024nU;

	private IBattleCompReferee _0024NU;

	private IBattleCompSouShenCardGroup _0024oU;

	private IBattleCompExploreLevel _0024OU;

	protected IBattleCompSelectBuf m_compSelectBuf;

	private ConfigDataBattleSceneInfo _0024pU;

	private List<ConfigDataBattleSceneActionInfo> _0024PU = new List<ConfigDataBattleSceneActionInfo>();

	protected bool m_isBlock;

	private bool _0024qU;

	private List<BattleActorFacilitie> _0024QU = new List<BattleActorFacilitie>();

	public bool HasAction
	{
		get
		{
			if (_0024PU.Count == 0)
			{
				return _0024qU;
			}
			return true;
		}
	}

	public event Action EventOnWait4ChooseConfirm
	{
		[CompilerGenerated]
		add
		{
			Action action = _0024MU;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024MU, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = _0024MU;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024MU, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public override bool _0024IVC()
	{
		if (!base._0024IVC())
		{
			return false;
		}
		_0024pU = m_owner._0024rDd()._0024yeC();
		m_compCutscene = m_owner._0024uDd();
		m_compProcessQueue = m_owner._0024sDd();
		m_compActorContainer = m_owner._0024tDd();
		_0024nU = m_owner._0024SDd();
		_0024NU = m_owner._0024WDd();
		m_compEventTrigger = m_owner._0024UDd();
		_0024oU = m_owner._0024Ded();
		_0024OU = m_owner._0024hed();
		m_compSelectBuf = m_owner._0024Hed();
		return true;
	}

	public virtual bool _0024VBd()
	{
		if (m_isBlock)
		{
			return true;
		}
		if (_0024PU.Count <= 0)
		{
			return _0024qU;
		}
		return true;
	}

	public virtual bool _0024wBd()
	{
		if (m_isBlock)
		{
			return true;
		}
		if (_0024PU.Count == 0)
		{
			if (!_0024qU)
			{
				return false;
			}
			_0024psA();
			return true;
		}
		ConfigDataBattleSceneActionInfo configDataBattleSceneActionInfo = _0024PU.get_Item(0);
		_0024PU.RemoveAt(0);
		bool flag = _0024QsA(configDataBattleSceneActionInfo);
		if (!flag)
		{
			try
			{
				if (_0024RsA(configDataBattleSceneActionInfo) && !flag && configDataBattleSceneActionInfo.ActionType == BattleSceneActionType.BattleSceneActionType_Dialog)
				{
					ConfigDataDialogueInfo dialogInfo = ConfigDataLoader.Instance.GetConfigDataDialogueInfo(configDataBattleSceneActionInfo.Param1.get_Item(0));
					if (dialogInfo.ChooseItemList.Count > 0)
					{
						_0024qU = true;
						m_isBlock = true;
						m_owner._0024aed()._0024IGd((int p1, int p2) =>
						{
							_0024PsA(p2, ChooseType.Dialogue);
							foreach (ConfigDataDialogChooseItem chooseItem in dialogInfo.ChooseItems)
							{
								if (chooseItem.ID == p2)
								{
									_0024PU.InsertRange(0, chooseItem.SceneActionInfos);
									break;
								}
							}
							m_isBlock = false;
							return true;
						});
						_0024qsA();
						return true;
					}
				}
			}
			catch (Exception arg)
			{
				DebugUtility._0024WDb($"SceneAction Exec Fail sceneActionId:{configDataBattleSceneActionInfo.ID} sceneActioinType:{configDataBattleSceneActionInfo.ActionType} exception:{arg}");
			}
		}
		if (!m_isBlock && _0024PU.Count == 0)
		{
			_0024psA();
		}
		return true;
	}

	private void _0024psA()
	{
		_0024qU = false;
		foreach (BattleActorChar item in m_compActorContainer._0024QVC())
		{
			item._0024xJC(null, "TryExecSceneAction End");
		}
		_0024aYA(new BattleEventSceneActionEnd());
	}

	protected void _0024PsA(int p1, ChooseType p2)
	{
		FightCmd p3 = new FightCmd
		{
			m_cmdType = FightCmdType.Choose,
			m_param1 = p1,
			m_param2 = (int)p2,
			m_extraInfo = 
			{
				m_battleTeamType = BattleTeamType.TeamA,
				m_curTurn = m_owner._0024VDd()._0024jad()
			}
		};
		m_owner._0024xDd()._0024zBd(p3);
	}

	protected void _0024qsA()
	{
		if (_0024MU != null)
		{
			_0024MU();
		}
	}

	private bool _0024QsA(ConfigDataBattleSceneActionInfo p1)
	{
		return _0024rsA(p1.SkipCondId);
	}

	private bool _0024rsA(int p1)
	{
		if (p1 != 0)
		{
			ConfigDataBattleSceneActionSkipCondInfo configDataBattleSceneActionSkipCondInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneActionSkipCondInfo(p1);
			switch (configDataBattleSceneActionSkipCondInfo.BattleSceneActionSkipCondType)
			{
			case BattleSceneActionSkipCondType.BattleSceneActionSkipCondType_None:
				return false;
			case BattleSceneActionSkipCondType.BattleSceneActionSkipCondType_AchievemntsComplete:
			{
				int num8 = m_owner._0024Aed()._0024Jdd(configDataBattleSceneActionSkipCondInfo.Param2);
				if (configDataBattleSceneActionSkipCondInfo.Param3 == 0)
				{
					return num8 >= configDataBattleSceneActionSkipCondInfo.Param1;
				}
				return num8 < configDataBattleSceneActionSkipCondInfo.Param1;
			}
			case BattleSceneActionSkipCondType.BattleSceneActionSkipCondType_ActorAlive:
			{
				BattleActorBase battleActorBase = m_owner._0024tDd()._0024OVC(configDataBattleSceneActionSkipCondInfo.Param1);
				if (battleActorBase != null)
				{
					return !battleActorBase._0024iGC();
				}
				return false;
			}
			case BattleSceneActionSkipCondType.BattleSceneActionSkipCondType_ActorDead:
				return m_owner._0024Bed()._0024vhd(configDataBattleSceneActionSkipCondInfo.Param1);
			case BattleSceneActionSkipCondType.BattleSceneActionSkipCondType_TriggerTotalTriggerTimes:
			{
				int num7 = 0;
				foreach (int item in configDataBattleSceneActionSkipCondInfo.Param2)
				{
					num7 += m_owner._0024Bed()._0024xhd(item);
				}
				return num7 >= configDataBattleSceneActionSkipCondInfo.Param1;
			}
			case BattleSceneActionSkipCondType.BattleSceneActionSkipCondType_BattleCtxParamCompare:
			{
				int param = configDataBattleSceneActionSkipCondInfo.Param1;
				int num = configDataBattleSceneActionSkipCondInfo.Param2.get_Item(0);
				int param2 = configDataBattleSceneActionSkipCondInfo.Param3;
				int num2 = m_compBasicCtx._0024JEC(param);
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
				int num6 = m_compBasicCtx._0024KEC(param4);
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
				int num3 = (m_owner as IBattleActorEnv)._0024cFd();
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
				if (configDataBattleSceneActionSkipCondInfo.Param1 != 0 && !_0024rsA(configDataBattleSceneActionSkipCondInfo.Param1))
				{
					return false;
				}
				if (configDataBattleSceneActionSkipCondInfo.Param2.Count > 0)
				{
					foreach (int item2 in configDataBattleSceneActionSkipCondInfo.Param2)
					{
						if (!_0024rsA(item2))
						{
							return false;
						}
					}
				}
				if (configDataBattleSceneActionSkipCondInfo.Param3 != 0 && !_0024rsA(configDataBattleSceneActionSkipCondInfo.Param3))
				{
					return false;
				}
				return true;
			case BattleSceneActionSkipCondType.BattleSceneActionSkipCondType_Or:
				if (configDataBattleSceneActionSkipCondInfo.Param1 != 0 && _0024rsA(configDataBattleSceneActionSkipCondInfo.Param1))
				{
					return true;
				}
				if (configDataBattleSceneActionSkipCondInfo.Param2.Count > 0)
				{
					foreach (int item3 in configDataBattleSceneActionSkipCondInfo.Param2)
					{
						if (_0024rsA(item3))
						{
							return true;
						}
					}
				}
				if (configDataBattleSceneActionSkipCondInfo.Param3 != 0 && _0024rsA(configDataBattleSceneActionSkipCondInfo.Param3))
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

	public void _0024WBd(ConfigDataBattleSceneActionInfo p1)
	{
		_0024PU.Add(p1);
	}

	public void _0024xBd(int p1)
	{
		ConfigDataBattleSceneActionGroup configDataBattleSceneActionGroup = ConfigDataLoader.Instance.GetConfigDataBattleSceneActionGroup(p1);
		if (configDataBattleSceneActionGroup == null)
		{
			return;
		}
		foreach (ConfigDataBattleSceneActionInfo sceneAction in configDataBattleSceneActionGroup.SceneActionList)
		{
			_0024WBd(sceneAction);
		}
	}

	public void _0024XBd(List<int> p1)
	{
		foreach (int item in p1)
		{
			_0024xBd(item);
		}
	}

	public void _0024yBd()
	{
		_0024PU.Clear();
		_0024qU = false;
	}

	private bool _0024RsA(ConfigDataBattleSceneActionInfo p1)
	{
		bool flag = false;
		if (p1 != null)
		{
			if (_0024ssA(p1.ActionType))
			{
				_0024wTA();
				_0024WTA(p1);
				_0024wTA();
			}
			if (!string.IsNullOrEmpty(p1.ActionSoundName))
			{
				_0024wTA();
				_0024HTA(p1.ActionSoundName);
				_0024wTA();
			}
			switch (p1.ActionType)
			{
			case BattleSceneActionType.BattleSceneActionType_None:
				flag = false;
				break;
			case BattleSceneActionType.BattleSceneActionType_Dialog:
				flag = _0024SsA(p1);
				break;
			case BattleSceneActionType.BattleSceneActionType_AttachBuff:
				flag = _0024tsA(p1);
				break;
			case BattleSceneActionType.BattleSceneActionType_AttachCharacterBuff:
				flag = _0024TsA(p1);
				break;
			case BattleSceneActionType.BattleSceneActionType_TeamActorAttachBuf:
				flag = _0024usA(p1);
				break;
			case BattleSceneActionType.BattleSceneActionType_Music:
				flag = _0024ysA(p1);
				break;
			case BattleSceneActionType.BattleSceneActionType_Sound:
				flag = _0024YsA(p1);
				break;
			case BattleSceneActionType.BattleSceneActionType_ChangeTerrain:
				_0024GuA(p1);
				flag = true;
				break;
			case BattleSceneActionType.BattleSceneActionType_ChangeBehavior:
			case BattleSceneActionType.BattleSceneActionType_ActorAppearance:
				throw new NotImplementedException();
			case BattleSceneActionType.BattleSceneActionType_Replace:
				flag = _0024xsA(p1);
				break;
			case BattleSceneActionType.BattleSceneActionType_DetachBuff:
				flag = _0024XsA(p1);
				break;
			case BattleSceneActionType.BattleSceneActionType_ActorRetreat:
				flag = _0024zsA(p1);
				break;
			case BattleSceneActionType.BattleSceneActionType_ActorRetreatTemporary:
				flag = _0024zsA(p1, p2: true);
				break;
			case BattleSceneActionType.BattleSceneActionType_ActorRetreatByPos:
				flag = _0024ZsA(p1);
				break;
			case BattleSceneActionType.BattleSceneActionType_NpcChangeTeamType:
				flag = _0024cSA(p1);
				break;
			case BattleSceneActionType.BattleSceneActionType_Summon:
				flag = _0024CSA(p1);
				break;
			case BattleSceneActionType.BattleSceneActionType_SummonTemporaryActor:
				flag = _0024dSA(p1);
				break;
			case BattleSceneActionType.BattleSceneActionType_SummonNear:
				flag = _0024DSA(p1);
				break;
			case BattleSceneActionType.BattleSceneActionType_SummonNearRandom:
				flag = _0024DSA(p1, p2: true);
				break;
			case BattleSceneActionType.BattleSceneActionType_CameraFocusPosition:
				flag = _0024LSA(p1);
				break;
			case BattleSceneActionType.BattleSceneActionType_CameraFocusActor:
				flag = _0024mSA(p1);
				break;
			case BattleSceneActionType.BattleSceneActionType_ActorMove:
				flag = _0024oSA(p1);
				break;
			case BattleSceneActionType.BattleSceneActionType_MultiActorMove:
				flag = _0024rSA(p1);
				break;
			case BattleSceneActionType.BattleSceneActionType_MultiActorBackMove:
				flag = _0024sSA(p1);
				break;
			case BattleSceneActionType.BattleSceneActionType_ActorMoveV2:
				flag = _0024oSA(p1, p2: true);
				break;
			case BattleSceneActionType.BattleSceneActionType_MultiActorMoveV2:
				flag = _0024rSA(p1, p2: true);
				break;
			case BattleSceneActionType.BattleSceneActionType_MultiActorBackMoveV2:
				flag = _0024sSA(p1, p2: true);
				break;
			case BattleSceneActionType.BattleSceneActionType_ActorTurnDir:
				flag = _0024uSA(p1);
				break;
			case BattleSceneActionType.BattleSceneActionType_ActorAnimation:
				flag = _0024USA(p1);
				break;
			case BattleSceneActionType.BattleSceneActionType_ActorCastSkill:
				flag = _0024vSA(p1);
				break;
			case BattleSceneActionType.BattleSceneActionType_ActorAnimationEnd:
				flag = _0024wSA(p1);
				break;
			case BattleSceneActionType.BattleSceneActionType_Delay:
				_0024wTA();
				_0024nTA(p1.Param1.get_Item(0), p1.Param12 != 0);
				_0024wTA();
				flag = true;
				break;
			case BattleSceneActionType.BattleSceneActionType_MorphAnimation:
				_0024wTA();
				_0024NTA(p1.Param1.get_Item(0), p1.Param2.FirstOrDefault(), p1.Param5);
				_0024wTA();
				flag = true;
				break;
			case BattleSceneActionType.BattleSceneActionType_MorphAnimationQueue:
				_0024wTA();
				_0024oTA(p1.Param2.FirstOrDefault(), p1.Param5);
				_0024wTA();
				flag = true;
				break;
			case BattleSceneActionType.BattleSceneActionType_SceneObjSetActive:
				_0024wTA();
				_0024OTA(p1.Param2, p1.Param12 > 0);
				_0024wTA();
				flag = true;
				break;
			case BattleSceneActionType.BattleSceneActionType_SceneObjSetPosition:
				_0024wTA();
				_0024pTA(p1.Param2, (p1.Param1.Count > 0) ? p1.Param1.get_Item(0) : 0, (p1.Param1.Count > 1) ? p1.Param1.get_Item(1) : 0, (p1.Param1.Count > 2) ? p1.Param1.get_Item(2) : 0);
				_0024wTA();
				flag = true;
				break;
			case BattleSceneActionType.BattleSceneActionType_SceneObjSetRotation:
				_0024wTA();
				_0024PTA(p1.Param2, (p1.Param1.Count > 0) ? p1.Param1.get_Item(0) : 0, (p1.Param1.Count > 1) ? p1.Param1.get_Item(1) : 0, (p1.Param1.Count > 2) ? p1.Param1.get_Item(2) : 0);
				_0024wTA();
				flag = true;
				break;
			case BattleSceneActionType.BattleSceneActionType_TimeLine:
				_0024wTA();
				_0024qTA(p1);
				_0024wTA();
				flag = true;
				break;
			case BattleSceneActionType.BattleSceneActionType_CameraFollow:
				_0024wTA();
				_0024QTA(p1.Param1.get_Item(0));
				_0024wTA();
				flag = true;
				break;
			case BattleSceneActionType.BattleSceneActionType_FadeIn:
				flag = _0024WSA(p1);
				break;
			case BattleSceneActionType.BattleSceneActionType_SceneEclipse:
				_0024wTA();
				_0024JTA(p1);
				_0024wTA();
				flag = true;
				break;
			case BattleSceneActionType.BattleSceneActionType_FadeOut:
				flag = _0024xSA(p1);
				break;
			case BattleSceneActionType.BattleSceneActionType_TerrainEffect:
				flag = _0024XSA(p1);
				break;
			case BattleSceneActionType.BattleSceneActionType_ActorEffect:
				flag = _0024ySA(p1);
				break;
			case BattleSceneActionType.BattleSceneActionType_SetTriggerStatus:
				flag = _0024YSA(p1);
				break;
			case BattleSceneActionType.BattleSceneActionType_Teleport:
				flag = _0024zSA(p1);
				break;
			case BattleSceneActionType.BattleSceneActionType_TeleportNear:
				flag = _0024ZSA(p1);
				break;
			case BattleSceneActionType.BattleSceneActionType_BindFaceTarget:
				flag = _0024BtA(p1);
				break;
			case BattleSceneActionType.BattleSceneActionType_UnBindFaceTarget:
				flag = _0024ctA(p1);
				break;
			case BattleSceneActionType.BattleSceneActionType_CloseLoadingUI:
				flag = _0024CtA(p1);
				break;
			case BattleSceneActionType.BattleSceneActionType_CameraFadeIn:
				flag = _0024dtA(p1);
				break;
			case BattleSceneActionType.BattleSceneActionType_CameraFadeOut:
				flag = _0024DtA(p1);
				break;
			case BattleSceneActionType.BattleSceneActionType_CameraShake:
				flag = _0024etA(p1);
				break;
			case BattleSceneActionType.BattleSceneActionType_CutScene:
				flag = _0024EtA(p1);
				break;
			case BattleSceneActionType.BattleSceneActionType_ChangeAI:
				flag = _0024ftA(p1);
				break;
			case BattleSceneActionType.BattleSceneActionType_BattleEventTriggerFail:
				flag = _0024FtA(p1);
				break;
			case BattleSceneActionType.BattleSceneActionType_ActorAISet:
				flag = _0024gtA(p1);
				break;
			case BattleSceneActionType.BattleSceneActionType_TeamAIStateSet:
				flag = _0024GtA(p1);
				break;
			case BattleSceneActionType.BattleSceneActionType_TeamFirstAttackTeamTypeSet:
				flag = _0024htA(p1);
				break;
			case BattleSceneActionType.BattleSceneActionType_TriggerFacilitie:
				flag = _0024HtA(p1);
				break;
			case BattleSceneActionType.BattleSceneActionType_TriggerFacilitieToNextState:
				flag = _0024itA(p1);
				break;
			case BattleSceneActionType.BattleSceneActionType_SummonFacilitie:
				flag = _0024FSA(p1);
				break;
			case BattleSceneActionType.BattleSceneActionType_CameraFocusPositionByTime:
				flag = _0024MSA(p1);
				break;
			case BattleSceneActionType.BattleSceneActionType_ResumeActorMaterial:
				flag = _0024NSA();
				break;
			case BattleSceneActionType.BattleSceneActionType_SceneActorBlood:
				flag = _0024nSA(p1);
				break;
			case BattleSceneActionType.BattleSceneActionType_HurtActorHpPercent:
				flag = _0024pSA(p1);
				break;
			case BattleSceneActionType.BattleSceneActionType_CampActorAttachBuf:
				flag = _0024vsA(p1);
				break;
			case BattleSceneActionType.BattleSceneActionType_CampActorDetachBuf:
				flag = _0024VsA(p1);
				break;
			case BattleSceneActionType.BattleSceneActionType_ResetSceneAction:
				flag = _0024wsA(p1);
				break;
			case BattleSceneActionType.BattleSceneActionType_ActiveSceneRefresh:
				flag = _0024WsA(p1);
				break;
			case BattleSceneActionType.BattleSceneActionType_ActorsFace2Grid:
				flag = _0024TSA(p1);
				break;
			case BattleSceneActionType.BattleSceneActionType_ActorsTeleport2NearbyGrid:
				flag = _0024JtA(p1);
				break;
			case BattleSceneActionType.BattleSceneActionType_AttachBuffByGridPosition:
				flag = _0024KtA(p1);
				break;
			case BattleSceneActionType.BattleSceneActionType_DetachBuffByGridPosition:
				flag = _0024ltA(p1);
				break;
			case BattleSceneActionType.BattleSceneActionType_HurtActorHpPercentByGridPosition:
				flag = _0024PSA(p1);
				break;
			case BattleSceneActionType.BattleSceneActionType_ActorTeleportByPosition:
				flag = _0024ktA(p1);
				break;
			case BattleSceneActionType.BattleSceneActionType_SummonGroundBuf:
				flag = _0024gSA(p1);
				break;
			case BattleSceneActionType.BattleSceneActionType_ChangeBigBloodBossId:
				flag = p1.Param1.Count > 0 && p1.Param1.get_Item(0) >= 0;
				break;
			case BattleSceneActionType.BattleSceneActionType_AllGroundBufRetreat:
				flag = _0024DuA();
				break;
			case BattleSceneActionType.BattleSceneActionType_AllSummonedRetreat:
				flag = _0024euA();
				break;
			case BattleSceneActionType.BattleSceneActionType_ChangeWinCondAndDesc:
				flag = _0024hSA(p1);
				break;
			case BattleSceneActionType.BattleSceneActionType_AddDelayBattleEventTrigger:
				flag = _0024HSA(p1);
				break;
			case BattleSceneActionType.BattleSceneActionType_MultiActorExtraActive:
				flag = _0024KSA(p1);
				break;
			case BattleSceneActionType.BattleSceneActionType_ChangeWeatherBufTurn:
				flag = _0024lSA(p1);
				break;
			case BattleSceneActionType.BattleSceneActionType_ShowTipWindow:
				_0024zTA(p1.GetParam1OrDefault(0));
				flag = true;
				break;
			case BattleSceneActionType.BattleSceneActionType_KillCharacterCount:
				_0024qSA(p1);
				flag = true;
				break;
			case BattleSceneActionType.BattleSceneActionType_CreateTrigger:
				_0024iSA(p1);
				flag = true;
				break;
			case BattleSceneActionType.BattleSceneActionType_SceneRectEclipse:
				_0024ZTA(p1);
				flag = true;
				break;
			case BattleSceneActionType.BattleSceneActionType_BattleCtxParamSet:
				_0024ISA(p1);
				flag = true;
				break;
			case BattleSceneActionType.BattleSceneActionType_BattleCtxTempParamSet:
				_0024jSA(p1);
				flag = true;
				break;
			case BattleSceneActionType.BattleSceneActionType_BattleCtxTempParamRandomSet:
				_0024JSA(p1);
				flag = true;
				break;
			case BattleSceneActionType.BattleSceneActionType_BattleCtxTempParamAdd:
				_0024kSA(p1);
				flag = true;
				break;
			case BattleSceneActionType.BattleSceneActionType_ScreenEffect:
				_0024auA(p1);
				flag = true;
				break;
			case BattleSceneActionType.BattleSceneActionType_ChangeBgm:
				_0024AuA(p1);
				flag = true;
				break;
			case BattleSceneActionType.BattleSceneActionType_ChangeOverrideAnim:
				_0024buA(p1);
				flag = true;
				break;
			case BattleSceneActionType.BattleSceneActionType_ResetOverrideAnim:
				_0024BuA(p1);
				flag = true;
				break;
			case BattleSceneActionType.BattleSceneActionType_ChangeMoveSpeedRate:
				_0024cuA(p1);
				flag = true;
				break;
			case BattleSceneActionType.BattleSceneActionType_ResetMoveSpeedRate:
				_0024CuA(p1);
				flag = true;
				break;
			case BattleSceneActionType.BattleSceneActionType_UpdateAllAura:
				flag = _0024RSA();
				break;
			case BattleSceneActionType.BattleSceneActionType_FacilitieRetreatByPlayerSummoned:
				_0024duA(p1);
				flag = true;
				break;
			case BattleSceneActionType.BattleSceneActionType_ActorPassiveMove:
				_0024EuA(p1);
				flag = true;
				break;
			case BattleSceneActionType.BattleSceneActionType_DisablePveWarFog:
				_0024FuA(p1);
				flag = true;
				break;
			case BattleSceneActionType.BattleSceneActionType_ModifyNotPveWarFogGridList:
				_0024guA(p1);
				flag = true;
				break;
			case BattleSceneActionType.BattleSceneActionType_SetMaxExtraActionTimesOfEachTurn:
				_0024HuA(p1);
				flag = true;
				break;
			case BattleSceneActionType.BattleSceneActionType_ChangeSkill:
				_0024mtA(p1);
				flag = true;
				break;
			case BattleSceneActionType.BattleSceneActionType_ThreatListSpecialActorSet:
				flag = _0024MtA(p1);
				break;
			case BattleSceneActionType.BattleSceneActionType_Win:
				flag = _0024ntA(p1);
				break;
			case BattleSceneActionType.BattleSceneActionType_ReduceBufLv:
				flag = _0024NtA(p1);
				break;
			case BattleSceneActionType.BattleSceneActionType_SummonCopyActor:
				flag = _0024otA(p1);
				break;
			case BattleSceneActionType.BattleSceneActionType_SummonCopyActorByPos:
				flag = _0024PtA(p1);
				break;
			case BattleSceneActionType.BattleSceneActionType_SummonCopyActorByBuf:
				flag = _0024qtA(p1);
				break;
			case BattleSceneActionType.BattleSceneActionType_Popup:
				flag = _0024rtA(p1);
				break;
			case BattleSceneActionType.BattleSceneActionType_SouShenAddBuf:
				flag = _0024stA(p1);
				break;
			case BattleSceneActionType.BattleSceneActionType_SouShenTriggerBuf:
				flag = _0024StA(p1);
				break;
			case BattleSceneActionType.BattleSceneActionType_ReplaceHandCard:
				flag = _0024ttA(p1);
				break;
			case BattleSceneActionType.BattleSceneActionType_AddCardToHand:
				flag = _0024UtA(p1);
				break;
			case BattleSceneActionType.BattleSceneActionType_DoFixedCardAction:
				flag = _0024vtA(p1);
				break;
			case BattleSceneActionType.BattleSceneActionType_ActorSemiTransparent:
				flag = _0024VtA(p1);
				break;
			case BattleSceneActionType.BattleSceneActionType_ChangeMap:
				flag = _0024wtA(p1);
				break;
			case BattleSceneActionType.BattleSceneActionType_UpdatePostProcess:
				flag = _0024WtA(p1);
				break;
			case BattleSceneActionType.BattleSceneActionType_AddMoralePoint:
				flag = _0024xtA(p1);
				break;
			case BattleSceneActionType.BattleSceneActionType_SetMoralePoint:
				flag = _0024XtA(p1);
				break;
			case BattleSceneActionType.BattleSceneActionType_ChangeMoraleBar:
				flag = _0024ytA(p1);
				break;
			case BattleSceneActionType.BattleSceneActionType_ShowExtraHpBarEfx:
				flag = _0024YtA(p1);
				break;
			case BattleSceneActionType.BattleSceneActionType_ChangeTalent:
				flag = _0024ztA(p1);
				break;
			case BattleSceneActionType.BattleSceneActionType_PlayVideo:
				flag = _0024ZtA(p1);
				break;
			case BattleSceneActionType.BattleSceneActionType_UpdateGodDemonLinkSlot:
				flag = _0024aTA(p1);
				break;
			case BattleSceneActionType.BattleSceneActionType_StartNextWave:
				flag = _0024ATA(p1);
				break;
			case BattleSceneActionType.BattleSceneActionType_BattleExpAdd:
				flag = _0024bTA(p1);
				break;
			case BattleSceneActionType.BattleSceneActionType_BattleSelectBufGroup:
				flag = _0024BTA(p1);
				break;
			case BattleSceneActionType.BattleSceneActionType_CreateTriggerAndTriggerImm:
				flag = _0024cTA(p1);
				break;
			case BattleSceneActionType.BattleSceneActionType_DeleteTrigger:
				flag = _0024CTA(p1);
				break;
			case BattleSceneActionType.BattleSceneActionType_TriggerByTriggerId:
				flag = _0024dTA(p1);
				break;
			case BattleSceneActionType.BattleSceneActionType_AddPveFog:
				flag = _0024DTA(p1);
				break;
			case BattleSceneActionType.BattleSceneActionType_RemovePveFog:
				flag = _0024eTA(p1);
				break;
			case BattleSceneActionType.BattleSceneActionType_DetachBuffV2:
				flag = _0024ETA(p1);
				break;
			default:
				DebugUtility._0024WDb($"UnHandle SceneActionType:{p1.ActionType}");
				break;
			case BattleSceneActionType.BattleSceneActionType_Perform:
				break;
			}
			if (_0024ssA(p1.ActionType))
			{
				_0024xTA();
				_0024wTA();
				_0024GTA();
			}
			m_compActorContainer._0024EwC();
			if (!flag)
			{
				DebugUtility._0024wDb($"ExecAction Fail sceneActionId:{p1.ID}  type: {p1.ActionType}");
			}
			else if (BattleLogSetting._0024JEb())
			{
				m_owner._0024VDd()._0024CAd(p1._0024HzA());
			}
		}
		return flag;
	}

	private bool _0024ssA(BattleSceneActionType p1)
	{
		if (p1 != BattleSceneActionType.BattleSceneActionType_ActorCastSkill && p1 != BattleSceneActionType.BattleSceneActionType_ChangeAI)
		{
			return p1 != BattleSceneActionType.BattleSceneActionType_SetReachZone;
		}
		return false;
	}

	private bool _0024SsA(ConfigDataBattleSceneActionInfo p1)
	{
		_0024wTA();
		int param1OrDefault = p1.GetParam1OrDefault(0);
		int param2OrDefault = p1.GetParam2OrDefault(0);
		_0024lTA(param1OrDefault, param2OrDefault);
		_0024wTA();
		return true;
	}

	private bool _0024tsA(ConfigDataBattleSceneActionInfo p1)
	{
		_0024wTA();
		foreach (int item in p1.Param1)
		{
			BattleActorChar battleActorChar = (BattleActorChar)m_owner._0024tDd()._0024OVC(item);
			if (battleActorChar != null)
			{
				foreach (int item2 in p1.Param2)
				{
					if (p1.Param6.Count > 0 && p1.Param6.get_Item(0) == 1)
					{
						battleActorChar._0024AHC(item2, 1, -1, BufSrcType.EventApplyNoExtraLifeTime, null, null, null, null);
					}
					else
					{
						battleActorChar._0024AHC(item2, 1, -1, BufSrcType.EventApply, null, null, null, null);
					}
				}
			}
			else
			{
				DebugUtility._0024wDb("ConfigDataBattleSceneActionInfo actor not exists actorId:{0} sceneActionId:{1}", item, p1.ID);
			}
		}
		_0024wTA();
		return true;
	}

	private bool _0024TsA(ConfigDataBattleSceneActionInfo p1)
	{
		_0024wTA();
		foreach (int item in p1.Param1)
		{
			foreach (BattleActorChar item2 in m_owner._0024tDd()._0024qVC())
			{
				if (item2 == null || item2._0024IJC() != item || (p1.Param4.Count > 0 && !p1.Param4.Contains((int)item2._0024BGC())))
				{
					continue;
				}
				foreach (int item3 in p1.Param2)
				{
					if (p1.Param6.Count > 0 && p1.Param6.get_Item(0) == 1)
					{
						item2._0024AHC(item3, 1, -1, BufSrcType.EventApplyNoExtraLifeTime, null, null, null, null);
					}
					else
					{
						item2._0024AHC(item3, 1, -1, BufSrcType.EventApply, null, null, null, null);
					}
				}
			}
		}
		_0024wTA();
		return true;
	}

	private bool _0024usA(ConfigDataBattleSceneActionInfo p1)
	{
		_0024wTA();
		int num = 0;
		foreach (int item in p1.Param1)
		{
			if (p1.Param8.Count > 0 && num >= p1.Param8.get_Item(0))
			{
				break;
			}
			BattleTeamBase battleTeamBase = m_owner._0024tDd()._0024MVC(item);
			if (battleTeamBase == null)
			{
				continue;
			}
			List<BattleActorBase> list = battleTeamBase._0024yHA().ToList();
			if (p1.Param8.Count > 0)
			{
				ShuffleTools._0024wf(m_owner as IBattleActorEnv, list, out var p2);
				list = p2;
			}
			foreach (BattleActorBase item2 in list)
			{
				if (p1.Param8.Count > 0 && num >= p1.Param8.get_Item(0))
				{
					break;
				}
				if (!(item2 is BattleActorChar battleActorChar) || _0024UsA(battleActorChar, p1.Param9, p1.Param10))
				{
					continue;
				}
				if (p1.Param4.get_Item(0) != 0)
				{
					_0024wTA();
					_0024KTA(item2._0024wgC(), 0, p3: false);
					_0024wTA();
				}
				foreach (int item3 in p1.Param2)
				{
					if (p1.Param6.Count > 0 && p1.Param6.get_Item(0) == 1)
					{
						battleActorChar._0024AHC(item3, 1, -1, BufSrcType.EventApplyNoExtraLifeTime, null, null, null, null);
					}
					else
					{
						battleActorChar._0024AHC(item3, 1, -1, BufSrcType.EventApply, null, null, null, null);
					}
				}
				num++;
			}
		}
		_0024wTA();
		return true;
	}

	private bool _0024UsA(BattleActorChar p1, List<int> p2, List<int> p3)
	{
		if (p1._0024gJC())
		{
			return true;
		}
		if ((p2.Count == 0 || p2.get_Item(0) == 0) && p1 is BattleActorFacilitie)
		{
			return true;
		}
		if ((p3.Count == 0 || p3.get_Item(0) == 0) && p1 is BattleActorGroundBuf)
		{
			return true;
		}
		return false;
	}

	private bool _0024vsA(ConfigDataBattleSceneActionInfo p1)
	{
		_0024wTA();
		foreach (BattleActorChar item in m_owner._0024tDd()._0024rVC())
		{
			if (!p1.Param1.Contains((int)item._0024BGC()) || _0024UsA(item, p1.Param8, p1.Param9))
			{
				continue;
			}
			if (p1.Param4.get_Item(0) != 0)
			{
				_0024wTA();
				_0024KTA(item._0024wgC(), 0, p3: false);
				_0024wTA();
			}
			foreach (int item2 in p1.Param2)
			{
				if (p1.Param6.Count > 0 && p1.Param6.get_Item(0) == 1)
				{
					item._0024AHC(item2, 1, -1, BufSrcType.EventApplyNoExtraLifeTime, null, null, null, null);
				}
				else
				{
					item._0024AHC(item2, 1, -1, BufSrcType.EventApply, null, null, null, null);
				}
			}
		}
		_0024wTA();
		return true;
	}

	private bool _0024VsA(ConfigDataBattleSceneActionInfo p1)
	{
		_0024wTA();
		foreach (BattleActorChar item in m_owner._0024tDd()._0024rVC())
		{
			if (!p1.Param1.Contains((int)item._0024BGC()) || _0024UsA(item, p1.Param6, p1.Param8))
			{
				continue;
			}
			if (p1.Param4.get_Item(0) != 0)
			{
				bool flag = false;
				if (p1.Param2.Count != 0)
				{
					foreach (int item2 in p1.Param2)
					{
						if (item._0024ihC(item2) != null)
						{
							flag = true;
							break;
						}
					}
				}
				else if (item._0024LhC().Count != 0)
				{
					flag = true;
				}
				if (flag)
				{
					_0024wTA();
					_0024KTA(item._0024wgC(), 0, p3: false);
					_0024wTA();
				}
			}
			if (p1.Param2.Count != 0)
			{
				foreach (int item3 in p1.Param2)
				{
					item._0024BHC(item3);
				}
			}
			else
			{
				item._0024PHC();
			}
		}
		_0024wTA();
		return true;
	}

	private bool _0024wsA(ConfigDataBattleSceneActionInfo p1)
	{
		for (int i = 0; i < p1.Param1.Count; i++)
		{
			m_owner._0024Bed()._0024Xhd(p1.Param1.get_Item(i));
		}
		return true;
	}

	private bool _0024WsA(ConfigDataBattleSceneActionInfo p1)
	{
		if (p1.Param1.Count == 0)
		{
			return false;
		}
		(m_owner._0024tDd() as BattleCompActorContainer)._0024eJA(p1.Param1.get_Item(0));
		return true;
	}

	private bool _0024xsA(ConfigDataBattleSceneActionInfo p1)
	{
		int num = p1.Param1.get_Item(0);
		int num2 = p1.Param2.get_Item(0);
		int num3 = p1.Param2.get_Item(1);
		int num4 = p1.Param2.get_Item(2);
		int num5 = p1.Param2.get_Item(3);
		int num6 = p1.Param2.get_Item(4);
		int num7 = p1.Param2.get_Item(5);
		_0024wTA();
		if (m_compActorContainer._0024OVC(num) is BattleActorChar battleActorChar)
		{
			int p2 = (int)battleActorChar._0024BGC();
			if (num2 > 0)
			{
				p2 = num2;
			}
			int p3 = battleActorChar._0024bGC();
			if (num3 > 0)
			{
				p3 = num3;
			}
			int num8 = num4;
			int p4 = battleActorChar._0024WgC();
			if (num5 > 0)
			{
				p4 = num5;
			}
			int p5 = battleActorChar.GetHpPercent();
			if (num6 > 0)
			{
				p5 = num6;
			}
			if (num7 == 0)
			{
				num7 = battleActorChar._0024wgC();
			}
			Grid2D p6 = battleActorChar._0024GGC();
			battleActorChar._0024KkC();
			BattleActorBase battleActorBase = m_compActorContainer._0024BwC(BattleActorSourceType.Event, (BattleTeamType)p2, p3, num8, p4, p5, null, p6, num7);
			if (battleActorBase == null)
			{
				DebugUtility._0024wDb("ConfigDataBattleSceneActionInfo actor not exists actorId:{0} sceneActionId:{1}", num8, p1.ID);
				return false;
			}
			battleActorBase._0024gGC(battleActorChar._0024hGC());
			int? p7 = 0;
			if (p1.Param2.Count > 6)
			{
				p7 = p1.Param2.get_Item(6);
			}
			_0024wTA();
			_0024iTA(battleActorChar, battleActorBase, p7);
			_0024wTA();
			BtName btName = BtName.BtName_Null;
			if (p1.Param4.Count > 0)
			{
				btName = (BtName)p1.Param4.get_Item(0);
				battleActorBase._0024VIC(btName);
			}
			battleActorBase._0024ZfC();
			m_owner._0024VDd()._0024Yad();
			_0024iuA(battleActorBase as BattleActorChar);
		}
		else
		{
			DebugUtility._0024wDb("ConfigDataBattleSceneActionInfo actor not exists actorId:{0} sceneActionId:{1}", num, p1.ID);
		}
		_0024wTA();
		return true;
	}

	private bool _0024XsA(ConfigDataBattleSceneActionInfo p1)
	{
		_0024wTA();
		foreach (int item in p1.Param1)
		{
			BattleActorChar battleActorChar = (BattleActorChar)m_owner._0024tDd()._0024OVC(item);
			if (battleActorChar != null)
			{
				foreach (int item2 in p1.Param2)
				{
					battleActorChar._0024BHC(item2);
				}
			}
			else
			{
				DebugUtility._0024wDb("ConfigDataBattleSceneActionInfo actor not exists actorId:{0} sceneActionId:{1}", item, p1.ID);
			}
		}
		_0024wTA();
		return true;
	}

	private bool _0024ysA(ConfigDataBattleSceneActionInfo p1)
	{
		_0024wTA();
		_0024hTA(p1.Param5);
		_0024wTA();
		return true;
	}

	private bool _0024YsA(ConfigDataBattleSceneActionInfo p1)
	{
		_0024wTA();
		_0024HTA(p1.Param5);
		_0024wTA();
		return true;
	}

	private bool _0024zsA(ConfigDataBattleSceneActionInfo p1, bool p2 = false)
	{
		RepeatedField<int> param = p1.Param1;
		bool p3 = p1.GetParam2OrDefault(0) == 1;
		_0024wTA();
		for (int i = 0; i < param.Count; i++)
		{
			int num = param.get_Item(i);
			if (m_compActorContainer._0024OVC(num) is BattleActorChar battleActorChar)
			{
				if (p2)
				{
					if (battleActorChar._0024di() || battleActorChar._0024kkC() || battleActorChar._0024iGC())
					{
						continue;
					}
					battleActorChar._0024AFC();
				}
				else
				{
					battleActorChar._0024KkC();
				}
				battleActorChar._0024uAb(battleActorChar, p3);
			}
			else
			{
				DebugUtility._0024wDb("ConfigDataBattleSceneActionInfo actor not exists actorId:{0} sceneActionId:{1}", num, p1.ID);
			}
		}
		m_owner._0024VDd()._0024Yad();
		_0024wTA();
		return true;
	}

	private bool _0024ZsA(ConfigDataBattleSceneActionInfo p1)
	{
		bool p2 = p1.GetParam2OrDefault(0) == 1;
		RepeatedField<int> param = p1.Param1;
		bool flag = _0024bSA(p1.Param4, 0);
		bool flag2 = _0024bSA(p1.Param4, 1);
		bool flag3 = _0024bSA(p1.Param4, 2);
		HashSet<int> p3 = new HashSet<int>();
		_0024wTA();
		foreach (BattleGrid item in _0024aSA(p1))
		{
			if (item != null)
			{
				if (flag)
				{
					_0024BSA(item._0024JH(), param, p2, p3);
				}
				if (flag2)
				{
					_0024BSA(item._0024oH(), param, p2, p3);
				}
				if (flag3)
				{
					_0024BSA(item._0024OH(), param, p2, p3);
				}
			}
		}
		_0024wTA();
		m_owner._0024VDd()._0024Yad();
		return true;
	}

	private IEnumerable<BattleGrid> _0024aSA(ConfigDataBattleSceneActionInfo p1)
	{
		if (_0024ASA(p1))
		{
			return _0024nU._0024yEC();
		}
		List<BattleGrid> list = new List<BattleGrid>(p1.Param3.Count);
		for (int i = 0; i < p1.Param3.Count; i++)
		{
			BattleGrid battleGrid = _0024nU._0024wEC(p1.Param3.get_Item(i)._0024YH());
			if (battleGrid != null)
			{
				list.Add(battleGrid);
			}
		}
		return list;
	}

	private bool _0024ASA(ConfigDataBattleSceneActionInfo p1)
	{
		if (p1.Param3.Count != 1)
		{
			return false;
		}
		GridPosition gridPosition = p1.Param3.get_Item(0);
		if (gridPosition.X != -1)
		{
			return gridPosition.Y == -1;
		}
		return true;
	}

	private bool _0024bSA(IList<int> p1, int p2)
	{
		if (p1.Count == 0)
		{
			return p2 == 0;
		}
		return p1.Contains(p2);
	}

	private void _0024BSA(BattleActorChar p1, IList<int> p2, bool p3, HashSet<int> p4)
	{
		if (p1 != null && (p2.Count <= 0 || p2.Contains((int)p1._0024BGC())) && p4.Add(p1._0024wgC()))
		{
			p1._0024KkC();
			p1._0024uAb(p1, p3);
		}
	}

	private bool _0024cSA(ConfigDataBattleSceneActionInfo p1)
	{
		int num = p1.Param2.get_Item(0);
		BattleTeamBase battleTeamBase = m_compActorContainer._0024MVC(num);
		if (battleTeamBase == null)
		{
			if (p1.Param2.Count > 1)
			{
				BattleTeamType battleTeamType = (BattleTeamType)p1.Param2.get_Item(1);
				if (battleTeamType == BattleTeamType.TeamC)
				{
					DebugUtility._0024wDb("ExecActionActorChangeTeam Invalid TeamId:{0}", num);
					return false;
				}
				battleTeamBase = m_compActorContainer._0024GwC(num, battleTeamType);
			}
			if (battleTeamBase == null)
			{
				DebugUtility._0024wDb("ExecActionActorChangeTeam Invalid TeamId:{0}", num);
				return false;
			}
		}
		_0024wTA();
		foreach (int item in p1.Param1)
		{
			BattleActorBase battleActorBase = m_compActorContainer._0024OVC(item);
			if (battleActorBase != null)
			{
				battleActorBase._0024ii(battleTeamBase);
				m_compProcessQueue._0024Obb(battleActorBase);
			}
			else
			{
				DebugUtility._0024wDb("ExecActionActorChangeTeam Invalid ActorId:{0}", item);
			}
		}
		_0024wTA();
		return true;
	}

	private bool _0024CSA(ConfigDataBattleSceneActionInfo p1)
	{
		int p2 = p1.Param1.get_Item(0);
		int p3 = p1.Param1.get_Item(1);
		int p4 = p1.Param1.get_Item(2);
		int p5 = p1.Param1.get_Item(3);
		int p6 = p1.Param1.get_Item(4);
		Grid2D grid2D = p1.Param3.get_Item(0)._0024YH();
		Grid2D? p7 = null;
		if (p1.Param3.Count > 1)
		{
			p7 = p1.Param3.get_Item(1)._0024YH();
		}
		int num = 0;
		if (p1.Param1.Count > 5)
		{
			num = p1.Param1.get_Item(5);
		}
		_0024yTA(ProcessType.ProcessType_SummonOnceStart);
		BattleGrid battleGrid = _0024nU._0024wEC(grid2D);
		if (battleGrid != null && battleGrid._0024JH() != null)
		{
			BattleActorChar battleActorChar = battleGrid._0024JH();
			DebugUtility._0024WDb("[Battle][SceneAction] - Summon action, another actor:{0} alreay on the target grid:{1}.", battleActorChar._0024wgC(), battleGrid.ToString());
		}
		BattleActorBase battleActorBase = m_compActorContainer._0024BwC(BattleActorSourceType.Event, (BattleTeamType)p2, p3, p4, p5, p6, null, grid2D, num);
		bool flag = battleActorBase != null;
		if (flag)
		{
			int? p8 = 0;
			if (p1.Param1.Count > 6)
			{
				p8 = p1.Param1.get_Item(6);
			}
			_0024XTA(battleActorBase, p7, p8);
			battleActorBase._0024ZfC();
			int num2 = _0024fSA(p1, 0);
			if (num2 == 0)
			{
				battleActorBase._0024UgC(num2);
			}
			m_owner._0024VDd()._0024Yad();
			_0024iuA(battleActorBase as BattleActorChar);
		}
		_0024yTA(ProcessType.ProcessType_SummonOnceEnd);
		if (flag)
		{
			return true;
		}
		DebugUtility._0024wDb("ConfigDataBattleSceneActionInfo actor not exists actorId:{0} sceneActionId:{1}", num, p1.ID);
		return false;
	}

	private bool _0024dSA(ConfigDataBattleSceneActionInfo p1)
	{
		int count = p1.Param10.Count;
		if (count == 0 || p1.Param3.Count != count || p1.Param7.Count != count || (p1.Param11.Count != 0 && p1.Param11.Count != count) || (p1.Param13.Count != 0 && p1.Param13.Count != count) || (p1.Param15.Count != 0 && p1.Param15.Count != count) || (p1.Param16.Count != 0 && p1.Param16.Count != count))
		{
			DebugUtility._0024WDb("SummonTemporaryActor params count invalid sceneActionId:{0}", p1.ID);
			return false;
		}
		bool result = true;
		_0024wTA();
		ActionProcessSummonGroupStart actionProcessSummonGroupStart = ProcessFactory._0024vab<ActionProcessSummonGroupStart>(ProcessType.ProcessType_SummonGroupStart);
		actionProcessSummonGroupStart.m_focusCamera = p1.Param12 > 0;
		_0024FTA(actionProcessSummonGroupStart);
		for (int i = 0; i < count; i++)
		{
			int num = p1.Param10.get_Item(i);
			BattleActorChar battleActorChar = null;
			foreach (BattleActorBase item in m_compActorContainer._0024tVC())
			{
				if (item._0024wgC() == num)
				{
					battleActorChar = item as BattleActorChar;
					break;
				}
			}
			if (battleActorChar == null || !battleActorChar._0024di() || battleActorChar._0024iGC())
			{
				DebugUtility._0024wDb("SummonTemporaryActor stashed actor not exists actorId:{0} sceneActionId:{1}", num, p1.ID);
				result = false;
				continue;
			}
			Grid2D p2 = p1.Param3.get_Item(i)._0024YH();
			BattleGrid battleGrid = _0024nU._0024wEC(p2);
			bool flag = p1.Param16.Count > i && p1.Param16.get_Item(i).X > 0;
			if (battleActorChar._0024LI() && !flag)
			{
				List<BattleGrid> list = new List<BattleGrid>();
				for (int j = -1; j <= 1; j++)
				{
					for (int k = -1; k <= 1; k++)
					{
						BattleGrid battleGrid2 = _0024nU._0024wEC(new Grid2D(p2.X + j, p2.Y + k));
						if (battleGrid2 != null)
						{
							list.Add(battleGrid2);
						}
					}
				}
				foreach (BattleGrid item2 in list)
				{
					_0024eSA(item2, list);
					_0024ESA(item2, list);
				}
			}
			if (!battleActorChar._0024NI(battleGrid))
			{
				battleGrid = battleActorChar._0024dj(p2);
			}
			if (battleGrid == null)
			{
				DebugUtility._0024wDb("SummonTemporaryActor no stayable grid actorId:{0} sceneActionId:{1}", num, p1.ID);
				result = false;
				continue;
			}
			Grid2D p3 = battleActorChar._0024GGC();
			BattleDir p4 = battleActorChar._0024hGC();
			battleActorChar._0024FGC(battleGrid._0024DH());
			m_compActorContainer._0024DwC(battleActorChar);
			if (m_compActorContainer._0024OVC(num) != battleActorChar)
			{
				battleActorChar._0024FGC(p3);
				battleActorChar._0024gGC(p4);
				result = false;
				continue;
			}
			battleActorChar._0024gGC(p4);
			_0024yTA(ProcessType.ProcessType_SummonOnceStart);
			if (p1.Param13.Count > i)
			{
				battleActorChar._0024VIC((BtName)p1.Param13.get_Item(i));
			}
			Grid2D value = p1.Param7.get_Item(i)._0024YH();
			int value2 = ((p1.Param11.Count <= i) ? 1 : p1.Param11.get_Item(i));
			_0024XTA(battleActorChar, value, value2);
			battleActorChar._0024aFC();
			battleActorChar._0024DFC();
			if (p1.Param15.Count > i && p1.Param15.get_Item(i) == 0)
			{
				battleActorChar._0024UgC(0);
				battleActorChar._0024hkC(p1: true);
			}
			battleActorChar._0024TI();
			_0024iuA(battleActorChar);
			_0024yTA(ProcessType.ProcessType_SummonOnceEnd);
		}
		_0024yTA(ProcessType.ProcessType_SummonGroupEnd);
		m_owner._0024VDd()._0024Yad();
		_0024wTA();
		return result;
	}

	private bool _0024DSA(ConfigDataBattleSceneActionInfo p1, bool p2 = false)
	{
		List<BattleGrid> destGridList = new List<BattleGrid>();
		bool flag = true;
		int count = p1.Param1.Count;
		if (count != p1.Param2.Count || count != p1.Param4.Count || count != p1.Param6.Count || count != p1.Param8.Count || count != p1.Param9.Count)
		{
			flag = false;
		}
		if (p2)
		{
			flag &= p1.Param3.Count == p1.Param7.Count;
		}
		else if (count != p1.Param3.Count || count != p1.Param7.Count)
		{
			flag = false;
		}
		if (!flag)
		{
			DebugUtility._0024WDb("ConfigDataBattleSceneActionInfo error summonCharKindCount uneuqals other params count sceneActionId:{0}", p1.ID);
			return false;
		}
		_0024wTA();
		List<Grid2D> list = new List<Grid2D>();
		List<Grid2D> list2 = new List<Grid2D>();
		for (int i = 0; i < p1.Param3.Count; i++)
		{
			list.Add(new Grid2D(p1.Param3.get_Item(i).X, p1.Param3.get_Item(i).Y));
			list2.Add(new Grid2D(p1.Param7.get_Item(i).X, p1.Param7.get_Item(i).Y));
		}
		ActionProcessSummonGroupStart actionProcessSummonGroupStart = ProcessFactory._0024vab<ActionProcessSummonGroupStart>(ProcessType.ProcessType_SummonGroupStart);
		actionProcessSummonGroupStart.m_focusCamera = p1.Param12 > 0;
		_0024FTA(actionProcessSummonGroupStart);
		for (int j = 0; j < count; j++)
		{
			int p3 = p1.Param1.get_Item(j);
			int p4 = p1.Param2.get_Item(j);
			int num = p1.Param4.get_Item(j);
			int p5 = _0024pU.DefaultNpcLevel + p1.Param6.get_Item(j);
			int p6 = p1.Param8.get_Item(j);
			int num2 = p1.Param9.get_Item(j);
			int[] array = new int[num2];
			if (p1.Param10.Count > j)
			{
				int num3 = p1.Param10.get_Item(j);
				if (num3 > 0)
				{
					for (int k = 0; k < num2; k++)
					{
						array[k] = num3 + k;
					}
				}
			}
			int? p7 = 0;
			if (p1.Param11.Count > j)
			{
				p7 = p1.Param11.get_Item(j);
			}
			ConfigDataCharacterInfo charInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(num);
			if (charInfo == null)
			{
				DebugUtility._0024WDb("ConfigDataBattleSceneActionInfo ExecActionSummonNear charInfo is null actorId:{0} sceneActionId:{1}", num, p1.ID);
				continue;
			}
			int index = (p2 ? m_compBasicCtx._0024aEC(list.Count) : j);
			Grid2D? p8 = list2.get_Item(index);
			Grid2D p9 = list.get_Item(index);
			bool isForcePosition = false;
			if (p1.Param16.Count > j)
			{
				isForcePosition = p1.Param16.get_Item(j).X > 0;
			}
			bool isBoss = charInfo.IsGiantism;
			if (isBoss && !isForcePosition)
			{
				List<BattleGrid> list3 = new List<BattleGrid>();
				for (int l = -1; l <= 1; l++)
				{
					for (int m = -1; m <= 1; m++)
					{
						Grid2D p10 = new Grid2D(p9.X + l, p9.Y + m);
						BattleGrid battleGrid = _0024nU._0024wEC(p10);
						if (battleGrid == null)
						{
							return false;
						}
						list3.Add(battleGrid);
					}
				}
				foreach (BattleGrid item in list3)
				{
					_0024eSA(item, list3);
					_0024ESA(item, list3);
				}
			}
			BattleGrid[,] p11 = _0024nU._0024XEC();
			int num4 = 0;
			destGridList.Clear();
			GridUtility._0024ef(p11, p9, num2, (BattleGrid battleGrid2) =>
			{
				if (isBoss && !isForcePosition)
				{
					if (battleGrid2 == null || destGridList.Contains(battleGrid2) || battleGrid2._0024JH() != null || !battleGrid2._0024gH(charInfo.MoveType))
					{
						return false;
					}
					for (int n = -1; n <= 1; n++)
					{
						for (int num7 = -1; num7 <= 1; num7++)
						{
							if (n != 0 || num7 != 0)
							{
								Grid2D p14 = new Grid2D(battleGrid2._0024PfC() + n, battleGrid2._0024qfC() + num7);
								BattleGrid battleGrid3 = _0024nU._0024wEC(p14);
								if (battleGrid3 == null)
								{
									return false;
								}
								if (destGridList.Contains(battleGrid2) || battleGrid3._0024JH() != null || !battleGrid3._0024gH(charInfo.MoveType))
								{
									return false;
								}
							}
						}
					}
					destGridList.Add(battleGrid2);
					return true;
				}
				if (battleGrid2 != null && !destGridList.Contains(battleGrid2) && battleGrid2._0024JH() == null && battleGrid2._0024gH(charInfo.MoveType))
				{
					destGridList.Add(battleGrid2);
					return true;
				}
				return false;
			});
			BtName p12 = BtName.BtName_Null;
			if (p1.Param13.Count > j)
			{
				p12 = (BtName)p1.Param13.get_Item(j);
			}
			for (int num5 = 0; num5 < destGridList.Count; num5++)
			{
				Grid2D p13 = destGridList.get_Item(num5)._0024DH();
				_0024yTA(ProcessType.ProcessType_SummonOnceStart);
				BattleActorBase battleActorBase = m_compActorContainer._0024BwC(BattleActorSourceType.Event, (BattleTeamType)p3, p4, num, p5, p6, null, p13, array[num5]);
				if (battleActorBase != null)
				{
					battleActorBase._0024VIC(p12);
					_0024XTA(battleActorBase, p8, p7);
					battleActorBase._0024ZfC();
					int num6 = _0024fSA(p1, num5);
					if (num6 == 0)
					{
						battleActorBase._0024UgC(num6);
					}
					_0024iuA(battleActorBase as BattleActorChar);
					num4++;
				}
				_0024yTA(ProcessType.ProcessType_SummonOnceEnd);
				if (num4 >= num2)
				{
					break;
				}
			}
		}
		_0024yTA(ProcessType.ProcessType_SummonGroupEnd);
		_0024wTA();
		m_owner._0024VDd()._0024Yad();
		return true;
	}

	private void _0024eSA(BattleGrid p1, List<BattleGrid> p2)
	{
		BattleActorChar actorChar = p1._0024JH();
		if (actorChar == null)
		{
			return;
		}
		List<BattleGrid> otherGridList = new List<BattleGrid>();
		Grid2D p3 = new Grid2D(p1._0024DH().X, p1._0024DH().Y);
		GridUtility._0024ef(_0024nU._0024XEC(), p3, 1, (BattleGrid battleGrid2) =>
		{
			if (p2.Contains(battleGrid2))
			{
				return false;
			}
			if (!otherGridList.Contains(battleGrid2) && battleGrid2 != actorChar._0024oGC() && actorChar._0024NI(battleGrid2))
			{
				otherGridList.Add(battleGrid2);
				return true;
			}
			return false;
		});
		if (otherGridList.Count == 0)
		{
			DebugUtility._0024WDb("MoveCharOnTheGridToOtherPos fail, actor:{0}, grid:{1}", actorChar._0024wgC(), p1);
		}
		else
		{
			BattleGrid battleGrid = otherGridList.get_Item(0);
			_0024nU._0024CfC(actorChar, battleGrid._0024DH(), null, p4: true);
			actorChar._0024cAb(actorChar, battleGrid._0024DH(), p4: true, 0, 0);
			actorChar._0024EjC(actorChar);
		}
	}

	private void _0024ESA(BattleGrid p1, List<BattleGrid> p2)
	{
		BattleActorFacilitie facilitie = p1._0024oH();
		if (facilitie == null || facilitie.Config.CanNotGrowAtTheFootOfChar == 0)
		{
			return;
		}
		List<BattleGrid> otherGridList = new List<BattleGrid>();
		Grid2D p3 = new Grid2D(p1._0024DH().X, p1._0024DH().Y);
		GridUtility._0024ef(_0024nU._0024XEC(), p3, 1, (BattleGrid battleGrid2) =>
		{
			if (p2.Contains(battleGrid2))
			{
				return false;
			}
			if (!otherGridList.Contains(battleGrid2) && battleGrid2 != facilitie._0024oGC() && facilitie._0024NI(battleGrid2))
			{
				otherGridList.Add(battleGrid2);
				return true;
			}
			return false;
		});
		if (otherGridList.Count == 0)
		{
			DebugUtility._0024WDb("MoveFacilitieOnTheGridToOtherPos fail, actor:{0}, grid:{1}", facilitie._0024wgC(), p1);
		}
		else
		{
			BattleGrid battleGrid = otherGridList.get_Item(0);
			_0024nU._0024CfC(facilitie, battleGrid._0024DH(), null, p4: true);
			facilitie._0024tBA(battleGrid);
			facilitie._0024cAb(facilitie, battleGrid._0024DH(), p4: true, 0, 0);
			facilitie._0024EjC(facilitie);
		}
	}

	private int _0024fSA(ConfigDataBattleSceneActionInfo p1, int p2)
	{
		switch (p1.ActionType)
		{
		case BattleSceneActionType.BattleSceneActionType_Summon:
			if (p1.Param1.Count > 7)
			{
				return p1.Param1.get_Item(7);
			}
			return 1;
		case BattleSceneActionType.BattleSceneActionType_SummonNear:
		case BattleSceneActionType.BattleSceneActionType_SummonNearRandom:
		case BattleSceneActionType.BattleSceneActionType_SummonCopyActor:
		case BattleSceneActionType.BattleSceneActionType_SummonCopyActorByPos:
		case BattleSceneActionType.BattleSceneActionType_SummonCopyActorByBuf:
			if (p1.Param15.Count > p2)
			{
				return p1.Param15.get_Item(p2);
			}
			return 1;
		default:
			return 1;
		}
	}

	private bool _0024FSA(ConfigDataBattleSceneActionInfo p1)
	{
		int p2 = p1.Param1.get_Item(0);
		int p3 = p1.Param1.get_Item(1);
		int p4 = p1.Param1.get_Item(2);
		int num = (p1.Param3.Count + 1) / 2;
		if (num <= 0)
		{
			return false;
		}
		int num2 = 0;
		if (p1.Param1.Count > 3)
		{
			num2 = p1.Param1.get_Item(3);
		}
		int p5 = -1;
		if (p1.Param1.Count > 4)
		{
			p5 = p1.Param1.get_Item(4);
		}
		int? p6 = 0;
		if (p1.Param1.Count > 5)
		{
			p6 = p1.Param1.get_Item(5);
		}
		BattleDir p7 = BattleDir.BattleDir_Up;
		if (p1.Param2.Count > 0)
		{
			p7 = (BattleDir)p1.Param2.get_Item(0);
		}
		_0024yTA(ProcessType.ProcessType_SummonGroupStart);
		for (int i = 0; i < num; i++)
		{
			Grid2D p8 = p1.Param3.get_Item(i)._0024YH();
			Grid2D? p9 = null;
			if (p1.Param3.Count > i + num)
			{
				p9 = p1.Param3.get_Item(i + num)._0024YH();
			}
			_0024yTA(ProcessType.ProcessType_SummonOnceStart);
			BattleActorFacilitie battleActorFacilitie = m_compActorContainer._0024cVC(BattleActorSourceType.Event, p2, p3, p4, p8, p7, num2 + i, p5);
			if (battleActorFacilitie != null)
			{
				_0024wTA();
				_0024XTA(battleActorFacilitie, p9, p6);
				_0024wTA();
				battleActorFacilitie._0024ZfC();
				_0024iuA(battleActorFacilitie);
			}
			else
			{
				DebugUtility._0024wDb("SummonFacilitie actor not exists actorId:{0} sceneActionId:{1}", num2, p1.ID);
			}
			_0024yTA(ProcessType.ProcessType_SummonOnceEnd);
		}
		_0024yTA(ProcessType.ProcessType_SummonGroupEnd);
		m_owner._0024VDd()._0024Yad();
		return true;
	}

	private bool _0024gSA(ConfigDataBattleSceneActionInfo p1)
	{
		int p2 = p1.Param1.get_Item(0);
		int count = p1.Param3.Count;
		if (count <= 0)
		{
			return false;
		}
		int num = 0;
		if (p1.Param1.Count > 1)
		{
			num = p1.Param1.get_Item(1);
		}
		int p3 = -1;
		if (p1.Param1.Count > 2)
		{
			p3 = p1.Param1.get_Item(2);
		}
		int? p4 = 0;
		if (p1.Param1.Count > 3)
		{
			p4 = p1.Param1.get_Item(3);
		}
		int num2 = 0;
		if (p1.Param2.Count > 0)
		{
			num2 = p1.Param2.get_Item(0);
		}
		_0024yTA(ProcessType.ProcessType_SummonGroupStart);
		switch (num2)
		{
		case 0:
		{
			for (int num7 = 0; num7 < count; num7++)
			{
				Grid2D p5 = p1.Param3.get_Item(num7)._0024YH();
				_0024GSA(p2, p5, p3, num + num7, p4, p1.ID);
			}
			break;
		}
		case 1:
		{
			if (count < 2)
			{
				return false;
			}
			int num3 = 1;
			if (p1.Param4.Count > 0)
			{
				num3 = p1.Param4.get_Item(0);
			}
			Grid2D grid2D = p1.Param3.get_Item(0)._0024YH();
			Grid2D grid2D2 = p1.Param3.get_Item(1)._0024YH();
			int num4 = 0;
			HashSet<int> hashSet = new HashSet<int>();
			for (int i = grid2D.m_x; i <= grid2D2.m_x; i++)
			{
				for (int j = 0; j < num3; j++)
				{
					int item = Grid2D._0024MFb(i, grid2D.m_y + j);
					if (!hashSet.Contains(item))
					{
						hashSet.Add(item);
						_0024GSA(p2, new Grid2D(i, grid2D.m_y + j), p3, num + num4++, p4, p1.ID, p7: false);
					}
				}
			}
			for (int k = grid2D.m_y + num3; k <= grid2D2.m_y - num3; k++)
			{
				for (int l = 0; l < num3; l++)
				{
					int item2 = Grid2D._0024MFb(grid2D.m_x + l, k);
					if (!hashSet.Contains(item2))
					{
						hashSet.Add(item2);
						_0024GSA(p2, new Grid2D(grid2D.m_x + l, k), p3, num + num4++, p4, p1.ID, p7: false);
					}
				}
			}
			for (int m = grid2D.m_y + num3; m <= grid2D2.m_y - num3; m++)
			{
				for (int n = 0; n < num3; n++)
				{
					int item3 = Grid2D._0024MFb(grid2D2.m_x - n, m);
					if (!hashSet.Contains(item3))
					{
						hashSet.Add(item3);
						_0024GSA(p2, new Grid2D(grid2D2.m_x - n, m), p3, num + num4++, p4, p1.ID, p7: false);
					}
				}
			}
			for (int num5 = grid2D.m_x; num5 <= grid2D2.m_x; num5++)
			{
				for (int num6 = 0; num6 < num3; num6++)
				{
					int item4 = Grid2D._0024MFb(num5, grid2D2.m_y - num6);
					if (!hashSet.Contains(item4))
					{
						hashSet.Add(item4);
						_0024GSA(p2, new Grid2D(num5, grid2D2.m_y - num6), p3, num + num4++, p4, p1.ID, p7: false);
					}
				}
			}
			break;
		}
		}
		_0024yTA(ProcessType.ProcessType_SummonGroupEnd);
		m_owner._0024VDd()._0024Yad();
		return true;
	}

	private void _0024GSA(int p1, Grid2D p2, int p3, int p4, int? p5, int p6, bool p7 = true)
	{
		_0024yTA(ProcessType.ProcessType_SummonOnceStart);
		BattleActorGroundBuf battleActorGroundBuf = m_compActorContainer._0024CVC(BattleActorSourceType.Event, 7, 0, p1, p2, p3, p4);
		if (battleActorGroundBuf != null)
		{
			_0024wTA();
			_0024XTA(battleActorGroundBuf, null, p5);
			_0024wTA();
			battleActorGroundBuf._0024ZfC();
			_0024iuA(battleActorGroundBuf);
		}
		else if (p7)
		{
			DebugUtility._0024WDb("SummonGroundBuf actor:{2} failed or exist actorId:{0} sceneActionId:{1}", p4, p6, p1);
		}
		_0024yTA(ProcessType.ProcessType_SummonOnceEnd);
	}

	private bool _0024hSA(ConfigDataBattleSceneActionInfo p1)
	{
		BattleCamp battleCamp = (BattleCamp)p1.Param1.get_Item(0);
		ConfigDataWinCondAndDesc configDataWinCondAndDesc = ConfigDataLoader.Instance.GetConfigDataWinCondAndDesc(p1.Param2.get_Item(0));
		_0024NU._0024Sbd(battleCamp, configDataWinCondAndDesc);
		ActionProcessChangeWinCondAndDesc actionProcessChangeWinCondAndDesc = ProcessFactory._0024vab<ActionProcessChangeWinCondAndDesc>(ProcessType.ProcessType_ChangeWinCondAndDesc);
		actionProcessChangeWinCondAndDesc.m_battleCamp = battleCamp;
		actionProcessChangeWinCondAndDesc.m_winCondAndDesc = configDataWinCondAndDesc;
		m_compProcessQueue._0024uEC(actionProcessChangeWinCondAndDesc);
		return true;
	}

	private bool _0024HSA(ConfigDataBattleSceneActionInfo p1)
	{
		int num = p1.Param1.get_Item(0);
		int p2 = p1.Param2.get_Item(0);
		int num2 = p1.Param4.get_Item(0);
		bool p3 = p1.Param6.Count <= 0 || p1.Param6.get_Item(0) > 0;
		ConfigDataBattleEventTriggerInfo configDataBattleEventTriggerInfo = ConfigDataLoader.Instance.GetConfigDataBattleEventTriggerInfo(num2);
		if (configDataBattleEventTriggerInfo == null)
		{
			DebugUtility._0024WDb("BattleCompSceneActionHandler::ExecActionAddDelayBattleEventTrigger fail triggerInfo is null triggerId:{0}", num2);
			return false;
		}
		DelayBattleEventTrigger p4 = new DelayBattleEventTrigger(configDataBattleEventTriggerInfo, m_owner._0024VDd()._0024jad() + num, p2);
		m_compEventTrigger._0024qzC(p4, p3);
		return true;
	}

	private bool _0024iSA(ConfigDataBattleSceneActionInfo p1)
	{
		int num = p1.Param1.get_Item(0);
		bool flag = p1.Param2.Count > 0 && p1.Param2.get_Item(0) == 1;
		bool p2 = p1.Param4.Count > 0 && p1.Param4.get_Item(0) == 1;
		ConfigDataBattleEventTriggerInfo configDataBattleEventTriggerInfo = ConfigDataLoader.Instance.GetConfigDataBattleEventTriggerInfo(num);
		if (configDataBattleEventTriggerInfo == null)
		{
			DebugUtility._0024WDb("BattleCompSceneActionHandler::ExecActionAddDelayBattleEventTrigger fail triggerInfo is null triggerId:{0}", num);
			return false;
		}
		BattleEventTrigger p3 = new BattleEventTrigger(configDataBattleEventTriggerInfo);
		if (flag)
		{
			m_compEventTrigger._0024QzC(p3, p2);
		}
		else
		{
			m_compEventTrigger._0024qzC(p3, p2);
		}
		return true;
	}

	private bool _0024ISA(ConfigDataBattleSceneActionInfo p1)
	{
		m_compBasicCtx._0024jEC(p1.Param1.get_Item(0), p1.Param2.get_Item(0));
		return true;
	}

	private bool _0024jSA(ConfigDataBattleSceneActionInfo p1)
	{
		m_compBasicCtx._0024kEC(p1.Param1.get_Item(0), p1.Param2.get_Item(0));
		_0024aYA(new BattleEventOnBattleCtxTempParamSet(p1.Param1.get_Item(0), p1.Param2.get_Item(0)));
		return true;
	}

	private bool _0024JSA(ConfigDataBattleSceneActionInfo p1)
	{
		int index = m_compBasicCtx._0024aEC(p1.Param2.Count);
		m_compBasicCtx._0024kEC(p1.Param1.get_Item(0), p1.Param2.get_Item(index));
		_0024aYA(new BattleEventOnBattleCtxTempParamSet(p1.Param1.get_Item(0), p1.Param2.get_Item(index)));
		return true;
	}

	private bool _0024kSA(ConfigDataBattleSceneActionInfo p1)
	{
		m_compBasicCtx._0024lEC(p1.Param1.get_Item(0), p1.Param2.get_Item(0));
		int p2 = m_compBasicCtx._0024KEC(p1.Param1.get_Item(0));
		_0024aYA(new BattleEventOnBattleCtxTempParamSet(p1.Param1.get_Item(0), p2));
		return true;
	}

	private bool _0024KSA(ConfigDataBattleSceneActionInfo p1)
	{
		List<BattleActorChar> list = new List<BattleActorChar>();
		if (p1.Param1.Count > 0 && p1.Param1.get_Item(0) != 0)
		{
			BattleTeamType p2 = (BattleTeamType)p1.Param1.get_Item(0);
			list = new List<BattleActorChar>();
			foreach (BattleActorChar item in m_compActorContainer._0024PVC(p2))
			{
				if (item != null)
				{
					list.Add(item);
				}
			}
		}
		else
		{
			RepeatedField<int> param = p1.Param2;
			if (param.Count > 0)
			{
				list = new List<BattleActorChar>(param.Count);
			}
			foreach (int item2 in param)
			{
				BattleActorChar battleActorChar = m_compActorContainer._0024pVC(item2);
				if (battleActorChar != null)
				{
					list.Add(battleActorChar);
				}
			}
		}
		if (list.Count > 0)
		{
			m_compProcessQueue._0024hAb();
			foreach (BattleActorChar item3 in list)
			{
				if (!item3._0024dGC())
				{
					item3._0024qI();
					m_compProcessQueue._0024DAb(item3, item3, 0, 0);
				}
			}
			m_compProcessQueue._0024hAb();
		}
		return true;
	}

	private bool _0024lSA(ConfigDataBattleSceneActionInfo p1)
	{
		List<BattleActorChar> list = new List<BattleActorChar>();
		if (p1.Param2.Count > 0)
		{
			list = new List<BattleActorChar>();
			foreach (int item in p1.Param2)
			{
				foreach (BattleActorChar item2 in m_compActorContainer._0024PVC((BattleTeamType)item))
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
			list.AddRange(m_compActorContainer._0024rVC());
		}
		foreach (BattleActorChar item3 in list)
		{
			if (item3 is BattleActorWeatherBuf battleActorWeatherBuf && p1.Param1.Contains(battleActorWeatherBuf.Config.ID))
			{
				battleActorWeatherBuf._0024ocA(p1.Param6.get_Item(0), p2: true);
			}
		}
		return true;
	}

	private bool _0024LSA(ConfigDataBattleSceneActionInfo p1)
	{
		int p2 = 0;
		if (p1.Param1.Count > 0)
		{
			p2 = p1.Param1.get_Item(0);
		}
		_0024wTA();
		_0024kTA(p1.Param3.get_Item(0), p2, p1.Param12 == 1);
		_0024wTA();
		return true;
	}

	private bool _0024mSA(ConfigDataBattleSceneActionInfo p1)
	{
		int p2 = 0;
		int p3 = 0;
		if (p1.Param1.Count > 0)
		{
			p2 = p1.Param1.get_Item(0);
		}
		if (p1.Param2.Count > 0)
		{
			p3 = p1.Param2.get_Item(0);
		}
		_0024wTA();
		_0024KTA(p3, p2, p1.Param12 == 1);
		_0024wTA();
		return true;
	}

	private bool _0024MSA(ConfigDataBattleSceneActionInfo p1)
	{
		int p2 = 0;
		if (p1.Param1.Count > 0)
		{
			p2 = p1.Param1.get_Item(0);
		}
		_0024wTA();
		_0024jTA(p1.Param3.get_Item(0), p2, p1.Param12 == 1);
		_0024wTA();
		return true;
	}

	private bool _0024nSA(ConfigDataBattleSceneActionInfo p1)
	{
		ActionProcessSceneActorBlood actionProcessSceneActorBlood = ProcessFactory._0024vab<ActionProcessSceneActorBlood>(ProcessType.ProcessType_SceneActorBlood);
		actionProcessSceneActorBlood.m_isShowSceneBlood = p1.GetParam1OrDefault(0, 1) == 1;
		if (p1.Param2.Count > 0)
		{
			actionProcessSceneActorBlood.m_actorIds.Clear();
			actionProcessSceneActorBlood.m_actorIds.AddRange(p1.Param2);
		}
		_0024wTA();
		_0024FTA(actionProcessSceneActorBlood);
		_0024wTA();
		return true;
	}

	private bool _0024NSA()
	{
		ActionProcessResumeActorMaterial p = ProcessFactory._0024vab<ActionProcessResumeActorMaterial>(ProcessType.ProcessType_ResumeActorMaterial);
		_0024wTA();
		_0024FTA(p);
		_0024wTA();
		return true;
	}

	private bool _0024oSA(ConfigDataBattleSceneActionInfo p1, bool p2 = false)
	{
		BattleActorChar battleActorChar = (BattleActorChar)m_owner._0024tDd()._0024OVC(p1.Param1.get_Item(0));
		if (battleActorChar != null)
		{
			GridPosition gridPosition = p1.Param3.get_Item(p1.Param3.Count - 1);
			BattleGrid battleGrid = _0024nU._0024VEC(gridPosition.X, gridPosition.Y);
			if (!p2 && p1.Param3.Count > 0 && battleGrid != null && battleGrid._0024JH() != null)
			{
				BattleActorChar battleActorChar2 = battleGrid._0024JH();
				DebugUtility._0024WDb("[Battle][SceneAction] - ActorMove action, another actor:{0} alreay on the target grid:{1}.", battleActorChar2._0024wgC(), battleGrid.ToString());
			}
			_0024OSA(battleActorChar, battleGrid);
			_0024wTA();
			List<ActionProcess> list = new List<ActionProcess>();
			battleActorChar._0024skC(p1.Param3, list, p1.Param12, p2);
			if (p1.Param7.Count > 0)
			{
				GridPosition gridPosition2 = p1.Param7.get_Item(0);
				_0024wTA();
				_0024LTA(battleActorChar, new Grid2D(gridPosition2.X, gridPosition2.Y));
				_0024wTA();
			}
			_0024gTA(list);
			_0024wTA();
			_0024iuA(battleActorChar);
			_0024fuA();
		}
		return true;
	}

	private void _0024OSA(BattleActorChar p1, BattleGrid p2)
	{
		if (p1 == null || p2 == null || p2._0024FH(p1))
		{
			return;
		}
		BattleActorFacilitie battleActorFacilitie = p2._0024oH();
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
			if (!p1._0024oI(configDataBattleGridTypeInfo))
			{
				battleActorFacilitie._0024KkC();
				battleActorFacilitie._0024uAb(battleActorFacilitie, p3: false);
				_0024wTA();
				_0024GTA();
				DebugUtility._0024VDb("TryDestroyUnStayableFacility, actor id:{0}, char id:{1}, pos:{2}", p1._0024wgC(), p1._0024IJC(), p2.ToString());
			}
		}
	}

	private bool _0024pSA(ConfigDataBattleSceneActionInfo p1)
	{
		int num = p1.Param2.get_Item(0);
		if (num == 0)
		{
			return true;
		}
		for (int i = 0; i < p1.Param1.Count; i++)
		{
			BattleActorBase battleActorBase = m_compActorContainer._0024OVC(p1.Param1.get_Item(i));
			_0024QSA(battleActorBase as BattleActorChar, num);
		}
		_0024GTA();
		return true;
	}

	private bool _0024PSA(ConfigDataBattleSceneActionInfo p1)
	{
		int num = p1.Param1.get_Item(0);
		RepeatedField<int> param = p1.Param2;
		if (num == 0)
		{
			return true;
		}
		List<BattleGrid> list = new List<BattleGrid>();
		if (p1.Param3.Count == 0)
		{
			list.AddRange(_0024nU._0024yEC());
		}
		else
		{
			foreach (GridPosition item in p1.Param3)
			{
				BattleGrid battleGrid = _0024nU._0024VEC(item.X, item.Y);
				if (battleGrid == null)
				{
					DebugUtility._0024WDb("ExecHurtActorHpPercentByGridPosition fail battleGrid is not exist sceneActionId:{0}", p1.ID);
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
				BattleActorChar battleActorChar = item2._0024JH();
				if (battleActorChar != null && !list2.Contains(battleActorChar) && (param.Count <= 0 || param.Contains((int)battleActorChar._0024BGC())))
				{
					_0024QSA(battleActorChar, num);
					list2.Add(battleActorChar);
				}
			}
		}
		_0024GTA();
		return true;
	}

	private bool _0024qSA(ConfigDataBattleSceneActionInfo p1)
	{
		int num = p1.Param1.get_Item(0);
		if (num == 0)
		{
			return true;
		}
		int num2 = p1.Param2.get_Item(0);
		bool sortByHpPercentAsc = p1.Param4.get_Item(0) == 1;
		List<BattleActorChar> list = new List<BattleActorChar>();
		foreach (BattleActorChar item in m_compActorContainer._0024QVC())
		{
			if (item._0024IJC() == num)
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
			return (battleActorChar.GetHpPercent() < battleActorChar2.GetHpPercent()) ? ((!sortByHpPercentAsc) ? 1 : (-1)) : (battleActorChar._0024wgC() - battleActorChar2._0024wgC());
		});
		int num3 = 0;
		m_compProcessQueue._0024hAb();
		foreach (BattleActorChar item2 in list)
		{
			int currHp = item2.GetCurrHp();
			if (currHp > 0)
			{
				ActorBufTriggerHelper._0024eU(item2, item2, currHp);
			}
			num3++;
			if (num3 >= num2)
			{
				break;
			}
		}
		m_compProcessQueue._0024hAb();
		_0024GTA();
		return true;
	}

	private void _0024QSA(BattleActorChar p1, int p2)
	{
		if (p2 != 0 && p1 != null)
		{
			int num = (int)(long)Fix64.Ceiling(new Fix64(p1._0024UGC()) * (new Fix64(p2) / Formula.Fix64_10000));
			if (num > 0)
			{
				ActorBufTriggerHelper._0024eU(p1, p1, num);
			}
			else if (num < 0)
			{
				ActorBufTriggerHelper._0024fU(p1, p1, -num);
			}
		}
	}

	private bool _0024rSA(ConfigDataBattleSceneActionInfo p1, bool p2 = false)
	{
		return _0024SSA(p1.ID, p1.Param1, p1.Param3, p1.Param7, p5: false, p1.Param12, p2);
	}

	private bool _0024RSA()
	{
		return _0024tSA();
	}

	private bool _0024sSA(ConfigDataBattleSceneActionInfo p1, bool p2 = false)
	{
		return _0024SSA(p1.ID, p1.Param1, p1.Param3, p1.Param7, p5: true, p1.Param12, p2);
	}

	private bool _0024SSA(int p1, IList<int> p2, IList<GridPosition> p3, IList<GridPosition> p4, bool p5, int p6, bool p7 = false)
	{
		_0024wTA();
		List<ActionProcess> list = new List<ActionProcess>();
		for (int i = 0; i < p2.Count; i++)
		{
			int num = p2.get_Item(i);
			GridPosition gridPosition = p3.get_Item(i);
			BattleActorChar battleActorChar = (BattleActorChar)m_owner._0024tDd()._0024OVC(num);
			if (battleActorChar == null)
			{
				continue;
			}
			BattleGrid battleGrid = _0024nU._0024VEC(gridPosition.X, gridPosition.Y);
			if (!p7 && battleGrid != null && battleGrid._0024JH() != null)
			{
				BattleActorChar battleActorChar2 = battleGrid._0024JH();
				if (p5)
				{
					DebugUtility._0024WDb("[Battle][SceneAction {0}] - MultiActorBackMove action actorId={1}, another actor:{2} alreay on the target grid:{3}.", p1, num, battleActorChar2._0024wgC(), battleGrid.ToString());
				}
				else
				{
					DebugUtility._0024WDb("[Battle][SceneAction {0}] - MultiActorMove action actorId={1}, another actor:{2} alreay on the target grid:{3}.", p1, num, battleActorChar2._0024wgC(), battleGrid.ToString());
				}
			}
			_0024OSA(battleActorChar, battleGrid);
			if (p5)
			{
				battleActorChar._0024tkC(gridPosition, list, p6, p7);
			}
			else
			{
				battleActorChar._0024SkC(gridPosition, list, p6, p7);
			}
			if (p4.Count > i)
			{
				GridPosition gridPosition2 = p4.get_Item(i);
				if (list.Count > 0)
				{
					if (list.get_Item(list.Count - 1) is ActionProcessMove actionProcessMove)
					{
						_0024LTA(battleActorChar, new Grid2D(gridPosition2.X, gridPosition2.Y), p3: false, 0, actionProcessMove.m_id);
					}
				}
				else
				{
					_0024LTA(battleActorChar, new Grid2D(gridPosition2.X, gridPosition2.Y));
				}
			}
			_0024iuA(battleActorChar);
		}
		_0024gTA(list);
		_0024fuA();
		_0024wTA();
		return true;
	}

	private bool _0024tSA()
	{
		_0024wTA();
		m_owner._0024VDd()._0024Yad();
		_0024wTA();
		return true;
	}

	private bool _0024TSA(ConfigDataBattleSceneActionInfo p1)
	{
		_0024wTA();
		BattleTeamType p2 = (BattleTeamType)p1.Param1.get_Item(0);
		foreach (BattleActorChar item in m_compActorContainer._0024PVC(p2))
		{
			if (item != null)
			{
				BattleActorChar battleActorChar = item;
				if (battleActorChar != null)
				{
					_0024LTA(battleActorChar, new Grid2D(p1.Param3.get_Item(0).X, p1.Param3.get_Item(0).Y));
				}
			}
		}
		_0024wTA();
		return true;
	}

	private bool _0024uSA(ConfigDataBattleSceneActionInfo p1)
	{
		_0024wTA();
		for (int i = 0; i < p1.Param1.Count; i++)
		{
			int num = p1.Param1.get_Item(i);
			BattleActorChar battleActorChar = (BattleActorChar)m_compActorContainer._0024OVC(num);
			if (battleActorChar != null)
			{
				bool p2 = p1.Param2.Count <= i || p1.Param2.get_Item(i) != 0;
				Grid2D grid2D = Grid2D.Zero;
				if (p1.Param3.Count > i)
				{
					grid2D = new Grid2D(p1.Param3.get_Item(i).X, p1.Param3.get_Item(i).Y);
				}
				if (Grid2D._0024hFb(grid2D, Grid2D.Zero))
				{
					int num2 = ((p1.Param6.Count > i) ? p1.Param6.get_Item(i) : 0);
					if (num2 > 0)
					{
						BattleActorBase battleActorBase = m_compActorContainer._0024OVC(num2);
						if (battleActorBase != null)
						{
							grid2D = battleActorBase._0024GGC();
						}
					}
				}
				int p3 = ((p1.Param4.Count > i) ? p1.Param4.get_Item(i) : 0);
				_0024LTA(battleActorChar, grid2D, p2, p3, 0, 0, p1.Param12 == 1);
			}
			else
			{
				DebugUtility._0024WDb("ConfigDataBattleSceneActionInfo ExecActionActorTurnDir error actor not exists actorId:{0} sceneActionId:{1}", num, p1.ID);
			}
		}
		_0024wTA();
		return true;
	}

	private bool _0024USA(ConfigDataBattleSceneActionInfo p1)
	{
		int num = p1.Param1.get_Item(0);
		BattleActorChar battleActorChar = (BattleActorChar)m_owner._0024tDd()._0024OVC(num);
		if (battleActorChar != null)
		{
			_0024wTA();
			_0024mTA(battleActorChar, p1);
			_0024wTA();
		}
		else
		{
			DebugUtility._0024WDb("ConfigDataBattleSceneActionInfo ExecActionActorAnimation error actor not exists actorId:{0} sceneActionId:{1}", num, p1.ID);
		}
		return true;
	}

	private bool _0024vSA(ConfigDataBattleSceneActionInfo p1)
	{
		BattleActorChar battleActorChar = (BattleActorChar)m_owner._0024tDd()._0024OVC(p1.Param1.get_Item(0));
		if (battleActorChar == null)
		{
			DebugUtility._0024wDb("ConfigDataBattleSceneActionInfo ExecActionActorCastSkill actor not exist actorId:{0} sceneActionId:{1}", p1.Param1.get_Item(0), p1.ID);
			return false;
		}
		Grid2D grid2D = Grid2D.Null;
		if (p1.Param6.Count > 0)
		{
			grid2D = _0024VSA(battleActorChar, p1.Param6);
		}
		if (Grid2D._0024hFb(grid2D, Grid2D.Null))
		{
			int num = ((p1.Param2.Count > 0) ? p1.Param2.get_Item(0) : 0);
			if (num != 0)
			{
				BattleActorChar battleActorChar2 = (BattleActorChar)m_owner._0024tDd()._0024OVC(num);
				if (battleActorChar2 == null)
				{
					DebugUtility._0024wDb("ConfigDataBattleSceneActionInfo ExecActionActorCastSkill destActor not exist actorId:{0} sceneActionId:{1}", p1.Param2.get_Item(0), p1.ID);
					return false;
				}
				grid2D = battleActorChar2._0024GGC();
			}
			else
			{
				if (p1.Param3.Count == 0)
				{
					DebugUtility._0024WDb("ConfigDataBattleSceneActionInfo ExecActionActorCastSkill sceneActionInfo.Param3.Count == 0 sceneActionId:{0}", p1.ID);
					return false;
				}
				grid2D = p1.Param3.get_Item(0)._0024YH();
			}
		}
		int p2 = p1.Param4.get_Item(0);
		battleActorChar._0024hAb();
		battleActorChar._0024gAb(battleActorChar);
		battleActorChar._0024hAb();
		FightCmd fightCmd = FightCmdGenerator._0024Nib(battleActorChar._0024wgC(), battleActorChar._0024GGC(), p2, grid2D, Grid2D.Null);
		DebugUtility._0024VDb($"ExecActionActorCastSkill ExecFightCmd cmd={fightCmd}");
		battleActorChar._0024fkC(fightCmd, p2: true, p3: true);
		battleActorChar._0024hAb();
		battleActorChar._0024GAb();
		_0024GTA();
		return true;
	}

	private Grid2D _0024VSA(BattleActorBase p1, List<int> p2)
	{
		List<BattleActorChar> list = m_compActorContainer._0024rVC();
		BattleActorBase battleActorBase = null;
		int num = int.MaxValue;
		foreach (BattleActorChar item in list)
		{
			if (item._0024FJC() && item is BattleActorFacilitie battleActorFacilitie && p2.Contains(battleActorFacilitie.FacilitieId))
			{
				int num2 = Grid2D._0024gFb(item._0024GGC(), p1._0024GGC());
				if (battleActorBase == null || num2 < num || (num2 == num && item._0024wgC() < battleActorBase._0024wgC()))
				{
					num = num2;
					battleActorBase = item;
				}
			}
		}
		return battleActorBase?._0024GGC() ?? Grid2D.Null;
	}

	private bool _0024wSA(ConfigDataBattleSceneActionInfo p1)
	{
		if (p1.Param1.Count == 0)
		{
			DebugUtility._0024WDb("ConfigDataBattleSceneActionInfo ExecActionActorAnimationEnd Param1.Count==0 sceneActionId:{0}", p1.ID);
			return false;
		}
		int p2 = p1.Param1.get_Item(0);
		BattleActorBase battleActorBase = m_compActorContainer._0024OVC(p2);
		if (battleActorBase == null)
		{
			return false;
		}
		int p3 = 0;
		if (p1.Param2.Count > 0)
		{
			p3 = p1.Param2.get_Item(0);
		}
		_0024wTA();
		_0024MTA(battleActorBase, p3);
		_0024wTA();
		return true;
	}

	private bool _0024WSA(ConfigDataBattleSceneActionInfo p1)
	{
		_0024wTA();
		RepeatedField<int> param = p1.Param1;
		for (int i = 0; i < param.Count; i++)
		{
			BattleActorBase battleActorBase = m_compActorContainer._0024OVC(param.get_Item(i));
			if (battleActorBase != null)
			{
				_0024rTA(battleActorBase, p1.GetParam2OrDefault(i), p1.GetParam4OrDefault(i));
				continue;
			}
			DebugUtility._0024WDb("ConfigDataBattleSceneActionInfo ExecActionActorFadeIn actor not exist actorId:{0} sceneActionId:{1}", param.get_Item(i), p1.ID);
		}
		_0024wTA();
		return true;
	}

	private bool _0024xSA(ConfigDataBattleSceneActionInfo p1)
	{
		_0024wTA();
		RepeatedField<int> param = p1.Param1;
		for (int i = 0; i < param.Count; i++)
		{
			BattleActorBase battleActorBase = m_compActorContainer._0024OVC(param.get_Item(i));
			if (battleActorBase != null)
			{
				_0024RTA(battleActorBase, p1.GetParam2OrDefault(i), p1.GetParam4OrDefault(i));
				continue;
			}
			DebugUtility._0024WDb("ConfigDataBattleSceneActionInfo ExecActionActorFadeOut actor not exist actorId:{0} sceneActionId:{1}", param.get_Item(i), p1.ID);
		}
		_0024wTA();
		return true;
	}

	private bool _0024XSA(ConfigDataBattleSceneActionInfo p1)
	{
		RepeatedField<GridPosition> repeatedField = new RepeatedField<GridPosition>();
		if (p1.Param3.Count != 1 && p1.Param7.Count == 2)
		{
			int x;
			int x2;
			if (p1.Param7.get_Item(0).X < p1.Param7.get_Item(1).X)
			{
				x = p1.Param7.get_Item(0).X;
				x2 = p1.Param7.get_Item(1).X;
			}
			else
			{
				x = p1.Param7.get_Item(1).X;
				x2 = p1.Param7.get_Item(0).X;
			}
			int y;
			int y2;
			if (p1.Param7.get_Item(0).Y < p1.Param7.get_Item(1).Y)
			{
				y = p1.Param7.get_Item(0).Y;
				y2 = p1.Param7.get_Item(1).Y;
			}
			else
			{
				y = p1.Param7.get_Item(1).Y;
				y2 = p1.Param7.get_Item(0).Y;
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
			repeatedField = p1.Param3;
		}
		_0024wTA();
		_0024ITA(repeatedField, p1.GetParam2OrDefault(0), p1.GetParam1OrDefault(0), p1.Param16);
		_0024wTA();
		return true;
	}

	private bool _0024ySA(ConfigDataBattleSceneActionInfo p1)
	{
		RepeatedField<int> param = p1.Param1;
		RepeatedField<int> param2 = p1.Param2;
		if (param.Count != param2.Count)
		{
			DebugUtility._0024WDb("ExecActionActorEffect Fail effectIds.Count != locations.Count sceneActionId:{0}", p1.ID);
			return false;
		}
		_0024wTA();
		for (int i = 0; i < param2.Count; i++)
		{
			BattleActorBase battleActorBase = m_compActorContainer._0024OVC(param.get_Item(i));
			if (battleActorBase != null)
			{
				int param4OrDefault = p1.GetParam4OrDefault(i);
				m_compProcessQueue._0024pbb(battleActorBase, param2.get_Item(i), param4OrDefault);
			}
		}
		_0024wTA();
		return true;
	}

	private bool _0024YSA(ConfigDataBattleSceneActionInfo p1)
	{
		RepeatedField<int> param = p1.Param1;
		BattleEventTriggerStatus p2 = (BattleEventTriggerStatus)p1.Param2.get_Item(0);
		foreach (int item in param)
		{
			m_compEventTrigger._0024RzC(item, p2);
		}
		return true;
	}

	private bool _0024zSA(ConfigDataBattleSceneActionInfo p1)
	{
		RepeatedField<int> param = p1.Param1;
		bool p2 = p1.GetParam2OrDefault(0) == 1;
		RepeatedField<GridPosition> param2 = p1.Param3;
		if (param.Count != param2.Count)
		{
			DebugUtility._0024WDb("ExecActionActorTeleport Fail actorIds.Count != locations.Count sceneActionId:{0}", p1.ID);
			return false;
		}
		_0024wTA();
		_0024QU.Clear();
		for (int i = 0; i < param.Count; i++)
		{
			BattleActorBase battleActorBase = m_compActorContainer._0024OVC(param.get_Item(i));
			if (battleActorBase != null)
			{
				_0024AtA(battleActorBase._0024oGC());
				Grid2D grid2D = new Grid2D(param2.get_Item(i).X, param2.get_Item(i).Y);
				BattleGrid battleGrid = _0024nU._0024wEC(grid2D);
				if (battleGrid != null && battleGrid._0024JH() != null)
				{
					BattleActorChar battleActorChar = battleGrid._0024JH();
					DebugUtility._0024WDb("[Battle][SceneAction] - Teleport action, another actor:{0} alreay on the target grid:{1}. sceneId={2} actionId={3}", battleActorChar._0024wgC(), battleGrid.ToString(), _0024pU.ID, p1.ID);
				}
				_0024OSA((BattleActorChar)battleActorBase, battleGrid);
				_0024nU._0024CfC((BattleActorChar)battleActorBase, grid2D, null, p4: true);
				_0024YTA(battleActorBase, grid2D, p2);
				((BattleActorChar)battleActorBase)._0024EjC((BattleActorChar)battleActorBase);
			}
		}
		_0024wTA();
		_0024btA();
		_0024fuA();
		return true;
	}

	private bool _0024ZSA(ConfigDataBattleSceneActionInfo p1)
	{
		RepeatedField<int> param = p1.Param1;
		bool p2 = p1.GetParam2OrDefault(0) == 1;
		RepeatedField<GridPosition> param2 = p1.Param3;
		if (param.Count != param2.Count)
		{
			DebugUtility._0024WDb("ExecActionActorTeleportNear Fail actorIds.Count != locations.Count sceneActionId:{0}", p1.ID);
			return false;
		}
		_0024wTA();
		_0024QU.Clear();
		BattleGrid[,] p3 = _0024nU._0024XEC();
		for (int i = 0; i < param.Count; i++)
		{
			BattleActorChar battleActorChar = m_compActorContainer._0024pVC(param.get_Item(i));
			if (battleActorChar != null)
			{
				_0024AtA(battleActorChar._0024oGC());
				Grid2D p4 = new Grid2D(param2.get_Item(i).X, param2.get_Item(i).Y);
				Grid2D p5 = _0024atA(p3, battleActorChar, p4)._0024DH();
				_0024nU._0024CfC(battleActorChar, p5, null, p4: true);
				_0024YTA(battleActorChar, p5, p2);
				battleActorChar._0024EjC(battleActorChar);
			}
		}
		_0024wTA();
		_0024btA();
		_0024fuA();
		return true;
	}

	private BattleGrid _0024atA(BattleGrid[,] p1, BattleActorChar p2, Grid2D p3, List<BattleGrid> p4 = null)
	{
		BattleGrid result = null;
		GridUtility._0024ef(p1, p3, 1, (BattleGrid battleGrid) =>
		{
			if (p2._0024NI(battleGrid))
			{
				if (p4 != null && p4.Contains(battleGrid))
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

	private void _0024AtA(BattleGrid p1)
	{
		if (p1 != null && p1._0024oH() != null && !_0024QU.Contains(p1._0024oH()))
		{
			_0024QU.Add(p1._0024oH());
		}
	}

	private void _0024btA()
	{
		for (int i = 0; i < _0024QU.Count; i++)
		{
			_0024QU.get_Item(i)._0024yBA();
		}
		_0024QU.Clear();
	}

	private bool _0024BtA(ConfigDataBattleSceneActionInfo p1)
	{
		RepeatedField<int> param = p1.Param1;
		List<Grid2D> list = new List<Grid2D>();
		foreach (GridPosition item in p1.Param3)
		{
			list.Add(item._0024YH());
		}
		_0024wTA();
		Grid2D p2 = Grid2D.Null;
		for (int i = 0; i < param.Count; i++)
		{
			BattleActorBase battleActorBase = m_compActorContainer._0024OVC(param.get_Item(i));
			if (battleActorBase != null)
			{
				if (list.Count > i)
				{
					p2 = list.get_Item(i);
				}
				_0024sTA(battleActorBase, p2);
			}
			else
			{
				DebugUtility._0024WDb("ConfigDataBattleSceneActionInfo ExecActionBindFaceTarget actor not exist actorId:{0} sceneActionId:{1}", param.get_Item(i), p1.ID);
			}
		}
		_0024wTA();
		return true;
	}

	private bool _0024ctA(ConfigDataBattleSceneActionInfo p1)
	{
		RepeatedField<int> param = p1.Param1;
		_0024wTA();
		for (int i = 0; i < param.Count; i++)
		{
			BattleActorBase battleActorBase = m_compActorContainer._0024OVC(param.get_Item(i));
			if (battleActorBase != null)
			{
				_0024STA(battleActorBase);
				continue;
			}
			DebugUtility._0024WDb("ConfigDataBattleSceneActionInfo ExecActionUnBindFaceTarget actor not exist actorId:{0} sceneActionId:{1}", param.get_Item(i), p1.ID);
		}
		_0024wTA();
		return true;
	}

	private bool _0024CtA(ConfigDataBattleSceneActionInfo p1)
	{
		_0024wTA();
		_0024tTA();
		_0024wTA();
		return true;
	}

	private bool _0024dtA(ConfigDataBattleSceneActionInfo p1)
	{
		_0024wTA();
		_0024TTA(p1.GetParam1OrDefault(0), p1.GetParam2OrDefault(0) == 0);
		_0024wTA();
		return true;
	}

	private bool _0024DtA(ConfigDataBattleSceneActionInfo p1)
	{
		_0024wTA();
		_0024uTA(p1.GetParam1OrDefault(0));
		_0024wTA();
		return true;
	}

	private bool _0024etA(ConfigDataBattleSceneActionInfo p1)
	{
		_0024wTA();
		int param1OrDefault = p1.GetParam1OrDefault(0);
		int param2OrDefault = p1.GetParam2OrDefault(0);
		int param4OrDefault = p1.GetParam4OrDefault(0);
		_0024UTA(param1OrDefault, param2OrDefault, param4OrDefault);
		_0024wTA();
		return true;
	}

	private bool _0024EtA(ConfigDataBattleSceneActionInfo p1)
	{
		_0024wTA();
		if (p1.GetParam1OrDefault(0) == 0)
		{
			_0024VTA();
		}
		else
		{
			_0024vTA();
		}
		_0024wTA();
		return true;
	}

	private bool _0024ftA(ConfigDataBattleSceneActionInfo p1)
	{
		RepeatedField<int> param = p1.Param1;
		RepeatedField<int> param2 = p1.Param2;
		if (param.Count != param2.Count)
		{
			DebugUtility._0024WDb("ConfigDataBattleSceneActionInfo ExecActionChangeAI actorIds.Count != btNames.Count sceneActionId:{0}", p1.ID);
		}
		for (int i = 0; i < param.Count; i++)
		{
			int num = param.get_Item(i);
			BattleActorBase battleActorBase = m_compActorContainer._0024OVC(num);
			if (battleActorBase != null)
			{
				BtName p2 = (BtName)param2.get_Item(i);
				battleActorBase._0024VIC(p2);
			}
			else
			{
				DebugUtility._0024WDb("ConfigDataBattleSceneActionInfo ExecActionChangeAI actor not exist actorId:{0} sceneActionId:{1}", num, p1.ID);
			}
		}
		return true;
	}

	private bool _0024FtA(ConfigDataBattleSceneActionInfo p1)
	{
		foreach (int item in p1.Param1)
		{
			m_owner._0024UDd()._0024tzC(item);
		}
		return true;
	}

	private bool _0024gtA(ConfigDataBattleSceneActionInfo p1)
	{
		for (int i = 0; i < p1.Param1.Count; i++)
		{
			int p2 = p1.Param1.get_Item(i);
			BattleActorBase battleActorBase = m_compActorContainer._0024OVC(p2);
			if (battleActorBase == null)
			{
				continue;
			}
			switch ((TeamMemberAIType)p1.Param2.get_Item(i))
			{
			case TeamMemberAIType.TeamMemberAIType_Default:
				battleActorBase._0024WIC();
				break;
			case TeamMemberAIType.TeamMemberAIType_Follow:
			{
				int p19 = p1.Param4.get_Item(i);
				bool p20 = p1.Param5.get_Chars(i) != '0';
				bool p21 = p1.Param6.get_Item(i) != 0;
				int p22 = p1.Param8.get_Item(i);
				int p23 = p1.Param9.get_Item(i);
				if (!battleActorBase._0024ZIC(p19, p20, p21, p22, p23))
				{
					DebugUtility._0024wDb("ExecActionActorAISet TeamMemberAIType_Follow fail sceneActionId:{0}", p1.ID);
				}
				break;
			}
			case TeamMemberAIType.TeamMemberAIType_Transfer:
			{
				int p27 = p1.Param4.get_Item(i);
				bool p28 = p1.Param5.get_Chars(i) != '0';
				bool p29 = p1.Param6.get_Item(i) != 0;
				int p30 = p1.Param8.get_Item(i);
				int p31 = p1.Param9.get_Item(i);
				if (!battleActorBase._0024ajC(p27, p28, p29, p30, p31))
				{
					DebugUtility._0024wDb("ExecActionActorAISet TeamMemberAIType_Transfer fail sceneActionId:{0}", p1.ID);
				}
				break;
			}
			case TeamMemberAIType.TeamMemberAIType_Harted:
			{
				int p12 = p1.Param4.get_Item(i);
				bool p13 = p1.Param5.get_Chars(i) != '0';
				bool p14 = p1.Param6.get_Item(i) != 0;
				int p15 = p1.Param8.get_Item(i);
				int p16 = p1.Param9.get_Item(i);
				if (!battleActorBase._0024YIC(p12, p13, p14, p15, p16))
				{
					DebugUtility._0024wDb("ExecActionActorAISet TeamMemberAIType_Hatred fail sceneActionId:{0}", p1.ID);
				}
				break;
			}
			case TeamMemberAIType.TeamMemberAIType_Harted2:
			{
				int p32 = p1.Param4.get_Item(i);
				bool p33 = p1.Param5.get_Chars(i) != '0';
				bool p34 = p1.Param6.get_Item(i) != 0;
				int p35 = p1.Param8.get_Item(i);
				int p36 = p1.Param9.get_Item(i);
				if (!battleActorBase._0024zIC(p32, p33, p34, p35, p36))
				{
					DebugUtility._0024wDb("ExecActionActorAISet TeamMemberAIType_Hatred2 fail sceneActionId:{0}", p1.ID);
				}
				break;
			}
			case TeamMemberAIType.TeamMemberAIType_Guard:
			{
				GridPosition p24 = p1.Param3.get_Item(i);
				int p25 = p1.Param4.get_Item(i);
				int p26 = p1.Param6.get_Item(i);
				if (!battleActorBase._0024yIC(p24, p25, p26))
				{
					DebugUtility._0024wDb("ExecActionActorAISet TeamMemberAIType_Guard fail sceneActionId:{0}", p1.ID);
				}
				break;
			}
			case TeamMemberAIType.TeamMemberAIType_Turret:
			{
				int p17 = p1.Param4.get_Item(i);
				int p18 = p1.Param6.get_Item(i);
				if (!battleActorBase._0024XIC(p17, p18))
				{
					DebugUtility._0024wDb("ExecActionActorAISet TeamMemberAIType_Turret fail sceneActionId:{0}", p1.ID);
				}
				break;
			}
			case TeamMemberAIType.TeamMemberAIType_Dependent:
			{
				int p10 = p1.Param4.get_Item(i);
				int p11 = p1.Param6.get_Item(i);
				if (!battleActorBase._0024AjC(p10, p11))
				{
					DebugUtility._0024wDb("ExecActionActorAISet TeamMemberAIType_Dependent fail sceneActionId:{0}", p1.ID);
				}
				break;
			}
			case TeamMemberAIType.TeamMemberAIType_Escape:
			{
				int p7 = p1.Param4.get_Item(i);
				bool p8 = p1.Param6.get_Item(i) == 1;
				int p9 = p1.Param8.get_Item(i);
				battleActorBase._0024bjC(p7, p8, p9);
				break;
			}
			case TeamMemberAIType.TeamMemberAIType_PursueAttack:
			{
				int p3 = p1.Param4.get_Item(i);
				bool p4 = p1.Param5.get_Chars(i) != '0';
				bool p5 = p1.Param6.get_Item(i) != 0;
				bool p6 = p1.Param8.get_Item(i) != 0;
				battleActorBase._0024BjC(p3, p4, p5, p6);
				break;
			}
			default:
				throw new ArgumentOutOfRangeException();
			}
		}
		return true;
	}

	private bool _0024GtA(ConfigDataBattleSceneActionInfo p1)
	{
		for (int i = 0; i < p1.Param1.Count; i++)
		{
			int p2 = p1.Param1.get_Item(i);
			BattleTeamBase battleTeamBase = m_compActorContainer._0024MVC(p2);
			if (battleTeamBase == null)
			{
				continue;
			}
			TeamAIType teamAIType = (TeamAIType)p1.Param2.get_Item(i);
			battleTeamBase._0024fiA(teamAIType);
			switch (teamAIType)
			{
			case TeamAIType.TeamAIType_Sleep:
			{
				int num2 = p1.Param4.get_Item(i);
				if (num2 != -1)
				{
					battleTeamBase._0024FiA(num2 + m_owner._0024VDd()._0024jad());
				}
				else
				{
					battleTeamBase._0024FiA(-1);
				}
				break;
			}
			case TeamAIType.TeamAIType_Alert:
			case TeamAIType.TeamAIType_Turret:
			{
				int num = p1.Param4.get_Item(i);
				if (num != -1)
				{
					battleTeamBase._0024FiA(num + m_owner._0024VDd()._0024jad());
				}
				else
				{
					battleTeamBase._0024FiA(-1);
				}
				battleTeamBase._0024giA(p1.Param6.get_Item(i));
				break;
			}
			case TeamAIType.TeamAIType_Follow:
			{
				int p8 = p1.Param4.get_Item(i);
				battleTeamBase._0024HiA(p8);
				break;
			}
			case TeamAIType.TeamAIType_Transfer:
			{
				int p7 = p1.Param4.get_Item(i);
				battleTeamBase._0024piA(_0024nU._0024YEC(p7));
				break;
			}
			case TeamAIType.TeamAIType_Dependent:
			{
				int p5 = p1.Param4.get_Item(i);
				int p6 = p1.Param6.get_Item(i);
				battleTeamBase._0024PiA(p5, p6);
				break;
			}
			case TeamAIType.TeamAIType_DependentBuf:
			{
				int p3 = p1.Param4.get_Item(i);
				int p4 = p1.Param6.get_Item(i);
				battleTeamBase._0024qiA(p3, p4);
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

	private bool _0024htA(ConfigDataBattleSceneActionInfo p1)
	{
		for (int i = 0; i < p1.Param1.Count; i++)
		{
			int p2 = p1.Param1.get_Item(i);
			m_compActorContainer._0024MVC(p2)?._0024QiA(p1.Param2);
		}
		return true;
	}

	private bool _0024HtA(ConfigDataBattleSceneActionInfo p1)
	{
		int p2 = p1.Param1.get_Item(0);
		for (int i = 0; i < p1.Param2.Count; i++)
		{
			BattleActorBase battleActorBase = m_compActorContainer._0024OVC(p1.Param2.get_Item(i), p2: true);
			if (battleActorBase != null && battleActorBase is BattleActorFacilitie)
			{
				(battleActorBase as BattleActorFacilitie)._0024wBA(p2);
			}
		}
		_0024GTA();
		return true;
	}

	private bool _0024itA(ConfigDataBattleSceneActionInfo p1)
	{
		for (int i = 0; i < p1.Param2.Count; i++)
		{
			bool p2 = p1.Param1.get_Item(0) == 0;
			BattleActorBase battleActorBase = m_compActorContainer._0024OVC(p1.Param2.get_Item(i), p2: true);
			if (battleActorBase != null && battleActorBase is BattleActorFacilitie)
			{
				(battleActorBase as BattleActorFacilitie).CurrentState._0024WcA(null, p2);
			}
		}
		_0024GTA();
		return true;
	}

	private void _0024ItA(ref List<BattleActorChar> p1)
	{
		List<BattleActorChar> list = new List<BattleActorChar>();
		foreach (BattleActorChar item in p1)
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
		p1 = list;
	}

	private List<Grid2D> _0024jtA(List<GridPosition> p1)
	{
		List<Grid2D> list = new List<Grid2D>();
		if (p1 != null)
		{
			foreach (GridPosition item in p1)
			{
				list.Add(new Grid2D(item.X, item.Y));
			}
		}
		return list;
	}

	private bool _0024JtA(ConfigDataBattleSceneActionInfo p1)
	{
		BattleTeamType p2 = (BattleTeamType)p1.Param1.get_Item(0);
		List<BattleActorChar> p3 = m_compActorContainer._0024PVC(p2).ToList();
		if (p1.Param2.Count > 0)
		{
			List<BattleActorChar> list = new List<BattleActorChar>();
			foreach (int item in p1.Param2)
			{
				foreach (BattleActorChar item2 in p3)
				{
					if (item2._0024bGC() == item && !item2._0024iGC() && !list.Contains(item2))
					{
						list.Add(item2);
					}
				}
			}
			p3 = list;
		}
		if (p1.Param4.Count > 0)
		{
			int param4OrDefault = p1.GetParam4OrDefault(0);
			int param4OrDefault2 = p1.GetParam4OrDefault(1);
			List<BattleActorChar> list2 = new List<BattleActorChar>(p3);
			p3.Clear();
			foreach (BattleActorChar item3 in list2)
			{
				ActorBufBase actorBufBase = item3._0024ihC(param4OrDefault);
				if (actorBufBase != null && actorBufBase._0024xK() >= param4OrDefault2)
				{
					p3.Add(item3);
				}
			}
		}
		_0024ItA(ref p3);
		int capacity = Enumerable.Count(p3);
		List<BattleGrid> destGridList = new List<BattleGrid>(capacity);
		List<Grid2D> occupiedGrids = _0024jtA(p1.Param7);
		foreach (BattleActorChar item4 in p3)
		{
			BattleActorChar actorChar = item4;
			GridUtility._0024ef(p2: new Grid2D(p1.Param3.get_Item(0).X, p1.Param3.get_Item(0).Y), p1: _0024nU._0024XEC(), p3: 1, p4: (BattleGrid battleGrid2) =>
			{
				if (!destGridList.Contains(battleGrid2) && actorChar._0024NI(battleGrid2, occupiedGrids))
				{
					destGridList.Add(battleGrid2);
					return true;
				}
				return false;
			});
		}
		_0024wTA();
		int num = 0;
		_0024QU.Clear();
		foreach (BattleActorChar item5 in p3)
		{
			BattleActorChar battleActorChar = item5;
			if (num < destGridList.Count)
			{
				BattleGrid battleGrid = destGridList.get_Item(num);
				if (battleActorChar != null && battleGrid != null)
				{
					_0024AtA(battleActorChar._0024oGC());
					_0024nU._0024CfC(battleActorChar, battleGrid._0024DH(), null, p4: true);
					_0024YTA(item5, battleGrid._0024DH(), p3: false);
				}
			}
			num++;
		}
		_0024wTA();
		foreach (BattleActorChar item6 in p3)
		{
			item6?._0024EjC(item6);
		}
		_0024btA();
		_0024fuA();
		return true;
	}

	private bool _0024ktA(ConfigDataBattleSceneActionInfo p1)
	{
		RepeatedField<int> param = p1.Param2;
		GridPosition gridPosition = p1.Param3.get_Item(0);
		BattleActorChar actor = m_compActorContainer._0024UVC(new Grid2D(gridPosition.X, gridPosition.Y));
		if (actor == null)
		{
			return true;
		}
		if (param.Count > 0 && !param.Contains((int)actor._0024BGC()))
		{
			return true;
		}
		GridPosition gridPosition2 = p1.Param7.get_Item(0);
		Grid2D p2 = new Grid2D(gridPosition2.X, gridPosition2.Y);
		BattleGrid destGrid = _0024nU._0024wEC(p2);
		if (!actor._0024NI(destGrid))
		{
			GridUtility._0024ef(p2: new Grid2D(p1.Param7.get_Item(0).X, p1.Param7.get_Item(0).Y), p1: _0024nU._0024XEC(), p3: 1, p4: (BattleGrid battleGrid) =>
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
			_0024QU.Clear();
			_0024wTA();
			_0024AtA(actor._0024oGC());
			_0024nU._0024CfC(actor, destGrid._0024DH(), null, p4: true);
			_0024YTA(actor, destGrid._0024DH(), p3: true);
			_0024wTA();
			actor._0024EjC(actor);
			_0024btA();
			_0024fuA();
		}
		return true;
	}

	private bool _0024KtA(ConfigDataBattleSceneActionInfo p1)
	{
		return _0024LtA(p1, 1);
	}

	private bool _0024ltA(ConfigDataBattleSceneActionInfo p1)
	{
		return _0024LtA(p1, 0);
	}

	private bool _0024LtA(ConfigDataBattleSceneActionInfo p1, int p2)
	{
		RepeatedField<int> param = p1.Param2;
		_0024wTA();
		List<BattleGrid> list = new List<BattleGrid>();
		if (p1.Param3.Count == 0)
		{
			list.AddRange(_0024nU._0024yEC());
		}
		else
		{
			foreach (GridPosition item in p1.Param3)
			{
				BattleGrid battleGrid = _0024nU._0024VEC(item.X, item.Y);
				if (battleGrid == null)
				{
					DebugUtility._0024WDb("ExecAction AttachOrDeatchBuffByGridPosition fail battleGrid is not exist sceneActionId:{0}", p1.ID);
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
			BattleActorChar battleActorChar = item2._0024JH();
			if (battleActorChar == null)
			{
				battleActorChar = item2._0024oH();
				if (battleActorChar == null)
				{
					continue;
				}
			}
			if (list2.Contains(battleActorChar) || (param.Count > 0 && !param.Contains((int)battleActorChar._0024BGC())))
			{
				continue;
			}
			if (p2 == 1)
			{
				if (_0024UsA(battleActorChar, p1.Param8, p1.Param9))
				{
					continue;
				}
			}
			else if (_0024UsA(battleActorChar, p1.Param4, p1.Param6))
			{
				continue;
			}
			foreach (int item3 in p1.Param1)
			{
				if (p2 == 1)
				{
					if (p1.Param6.Count > 0 && p1.Param6.get_Item(0) == 1)
					{
						battleActorChar._0024AHC(item3, 1, -1, BufSrcType.EventApplyNoExtraLifeTime, null, null, null, null);
					}
					else
					{
						battleActorChar._0024AHC(item3, 1, -1, BufSrcType.EventApply, null, null, null, null);
					}
				}
				else
				{
					battleActorChar._0024BHC(item3);
				}
			}
			list2.Add(battleActorChar);
		}
		_0024wTA();
		return true;
	}

	private void _0024mtA(ConfigDataBattleSceneActionInfo p1)
	{
		int p2 = p1.Param1.get_Item(0);
		int p3 = p1.Param2.get_Item(0);
		int num = p1.Param4.get_Item(0);
		int num2 = p1.Param6.get_Item(0);
		BattleActorChar battleActorChar = m_compActorContainer._0024pVC(p2);
		if (battleActorChar == null)
		{
			DebugUtility._0024WDb("ExecActionChangeSkill fail actor not find. sceneActionId:{0}", p1.ID);
			return;
		}
		switch (num2)
		{
		case 1:
			switch (num)
			{
			case 1:
				battleActorChar._0024wiC(p3);
				break;
			case 0:
				battleActorChar._0024xiC(p3);
				break;
			}
			break;
		case 0:
			switch (num)
			{
			case 1:
				battleActorChar._0024ViC(p3);
				break;
			case 0:
				battleActorChar._0024WiC(p3);
				break;
			}
			break;
		}
	}

	private bool _0024MtA(ConfigDataBattleSceneActionInfo p1)
	{
		for (int i = 0; i < p1.Param1.Count; i++)
		{
			int p2 = p1.Param1.get_Item(i);
			BattleTeamBase battleTeamBase = m_compActorContainer._0024MVC(p2);
			if (battleTeamBase != null)
			{
				bool p3 = p1.Param2.get_Item(i) == 0;
				battleTeamBase._0024xiA(p3, p1.Param4.get_Item(i));
			}
		}
		return true;
	}

	private bool _0024ntA(ConfigDataBattleSceneActionInfo p1)
	{
		BattleTeamType p2 = (BattleTeamType)p1.Param1.get_Item(0);
		_0024NU._0024nbd(p2);
		return true;
	}

	private bool _0024NtA(ConfigDataBattleSceneActionInfo p1)
	{
		RepeatedField<int> param = p1.Param1;
		RepeatedField<int> param2 = p1.Param2;
		BattleCamp battleCamp = (BattleCamp)p1.Param4.get_Item(0);
		int p2 = p1.Param6.get_Item(0);
		foreach (int item in param)
		{
			BattleActorChar battleActorChar = m_compActorContainer._0024pVC(item);
			if (battleActorChar == null || BattleCampHelper._0024gEb(battleActorChar._0024BGC()) != battleCamp)
			{
				continue;
			}
			foreach (int item2 in param2)
			{
				ActorBufBase actorBufBase = battleActorChar._0024ihC(item2);
				if (actorBufBase != null)
				{
					battleActorChar._0024cHC(actorBufBase, p2);
				}
			}
		}
		return true;
	}

	private bool _0024otA(ConfigDataBattleSceneActionInfo p1)
	{
		if (!_0024OtA(p1))
		{
			return false;
		}
		if (!(m_compActorContainer._0024OVC(p1.Param12) is BattleActorChar item))
		{
			DebugUtility._0024WDb("ExecActionSummonCopyActor, no actor:{0}", p1.Param12);
			return false;
		}
		List<BattleActorChar> list = new List<BattleActorChar>();
		list.Add(item);
		return _0024ptA(p1, list);
	}

	private bool _0024OtA(ConfigDataBattleSceneActionInfo p1)
	{
		bool flag = true;
		int count = p1.Param1.Count;
		if (count != p1.Param2.Count)
		{
			flag = false;
		}
		if (p1.Param3.Count > 0)
		{
			if (count != p1.Param3.Count)
			{
				flag = false;
			}
		}
		else if (count != p1.Param4.Count || count != p1.Param6.Count)
		{
			flag = false;
		}
		if (!flag)
		{
			DebugUtility._0024WDb("ConfigDataBattleSceneActionInfo error summonCharKindCount uneuqals other params count sceneActionId:{0}", p1.ID);
			return false;
		}
		return true;
	}

	private bool _0024ptA(ConfigDataBattleSceneActionInfo p1, List<BattleActorChar> p2)
	{
		_0024wTA();
		int count = p1.Param1.Count;
		ActionProcessSummonGroupStart p3 = ProcessFactory._0024vab<ActionProcessSummonGroupStart>(ProcessType.ProcessType_SummonGroupStart);
		_0024FTA(p3);
		int num = 0;
		for (int i = 0; i < count; i++)
		{
			int p4 = p1.Param1.get_Item(i);
			int p5 = p1.Param2.get_Item(i);
			int num2 = p1.Param9.get_Item(i);
			int[] array = new int[num2];
			if (p1.Param10.Count > i)
			{
				int num3 = p1.Param10.get_Item(i);
				if (num3 > 0)
				{
					for (int j = 0; j < num2; j++)
					{
						array[j] = num3 + j;
					}
				}
			}
			int? p6 = 0;
			if (p1.Param11.Count > i)
			{
				p6 = p1.Param11.get_Item(i);
			}
			Grid2D? p7 = null;
			if (p1.Param7.Count > i)
			{
				p7 = new Grid2D(p1.Param7.get_Item(i).X, p1.Param7.get_Item(i).Y);
			}
			if (num >= p2.Count)
			{
				num = 0;
			}
			BattleActorChar battleActorChar = p2.get_Item(num);
			num++;
			int num4 = 0;
			List<BattleGrid> list = _0024QtA(p1, battleActorChar, i);
			BtName p8 = BtName.BtName_Null;
			if (p1.Param13.Count > i)
			{
				p8 = (BtName)p1.Param13.get_Item(i);
			}
			int hpPercent = battleActorChar.GetHpPercent();
			for (int k = 0; k < list.Count; k++)
			{
				Grid2D p9 = list.get_Item(k)._0024DH();
				_0024yTA(ProcessType.ProcessType_SummonOnceStart);
				CharInstanceInfo p10 = battleActorChar._0024mI()._0024tgb();
				BattleActorBase battleActorBase = m_compActorContainer._0024cwC(BattleActorSourceType.Event, (BattleTeamType)p4, p5, p10, hpPercent, p9, array[k]);
				if (battleActorBase != null)
				{
					battleActorBase._0024VIC(p8);
					_0024XTA(battleActorBase, p7, p6);
					battleActorBase._0024ZfC();
					int num5 = _0024fSA(p1, k);
					if (num5 == 0)
					{
						battleActorBase._0024UgC(num5);
					}
					_0024iuA(battleActorBase as BattleActorChar);
					num4++;
				}
				_0024yTA(ProcessType.ProcessType_SummonOnceEnd);
				if (num4 >= num2)
				{
					break;
				}
			}
		}
		_0024yTA(ProcessType.ProcessType_SummonGroupEnd);
		_0024wTA();
		m_owner._0024VDd()._0024Yad();
		return true;
	}

	private bool _0024PtA(ConfigDataBattleSceneActionInfo p1)
	{
		if (!_0024OtA(p1))
		{
			return false;
		}
		List<BattleActorChar> list = new List<BattleActorChar>();
		foreach (GridPosition item2 in p1.Param16)
		{
			BattleGrid battleGrid = _0024nU._0024wEC(item2._0024YH());
			if (battleGrid != null)
			{
				BattleActorChar battleActorChar = battleGrid._0024JH();
				if (battleActorChar != null)
				{
					list.Add(battleActorChar);
				}
			}
		}
		if (list.Count > 0)
		{
			return _0024ptA(p1, list);
		}
		if (!(m_compActorContainer._0024OVC(p1.Param12) is BattleActorChar item))
		{
			DebugUtility._0024WDb("ExecActionSummonCopyActorByPos, no actor:{0}", p1.Param12);
			return false;
		}
		list.Add(item);
		return _0024ptA(p1, list);
	}

	private bool _0024qtA(ConfigDataBattleSceneActionInfo p1)
	{
		if (!_0024OtA(p1))
		{
			return false;
		}
		List<BattleActorChar> list = new List<BattleActorChar>();
		foreach (BattleActorChar item2 in m_compActorContainer._0024QVC())
		{
			foreach (int item3 in p1.Param8)
			{
				if (item2._0024ihC(item3) != null)
				{
					list.Add(item2);
					break;
				}
			}
		}
		if (list.Count > 0)
		{
			return _0024ptA(p1, list);
		}
		if (!(m_compActorContainer._0024OVC(p1.Param12) is BattleActorChar item))
		{
			DebugUtility._0024WDb("ExecActionSummonCopyActorByBuf, no actor:{0}", p1.Param12);
			return false;
		}
		list.Add(item);
		return _0024ptA(p1, list);
	}

	private List<BattleGrid> _0024QtA(ConfigDataBattleSceneActionInfo p1, BattleActorChar p2, int p3)
	{
		List<BattleGrid> destGridList = new List<BattleGrid>();
		BattleGrid[,] p4 = _0024nU._0024XEC();
		int num = p1.Param9.get_Item(p3);
		List<Grid2D> occupiedGrids = null;
		if (p1.Param3.Count > 0)
		{
			Grid2D p5 = new Grid2D(p1.Param3.get_Item(p3).X, p1.Param3.get_Item(p3).Y);
			GridUtility._0024ef(p4, p5, num, (BattleGrid battleGrid) =>
			{
				if (!destGridList.Contains(battleGrid) && p2._0024NI(battleGrid, occupiedGrids))
				{
					destGridList.Add(battleGrid);
					return true;
				}
				return false;
			});
		}
		else
		{
			Grid2D p6 = p2._0024GGC();
			int p7 = p1.Param4.get_Item(p3);
			int p8 = p1.Param6.get_Item(p3);
			List<BattleGrid> p9 = GridUtility._0024hf(p4, p6, p7, p8, (BattleGrid p10) => p2._0024NI(p10, occupiedGrids) ? true : false);
			ShuffleTools._0024wf(m_owner as IBattleActorEnv, p9, out destGridList);
			if (destGridList.Count < num)
			{
				GridUtility._0024ef(p4, p6, num - destGridList.Count, (BattleGrid battleGrid) =>
				{
					if (!destGridList.Contains(battleGrid) && p2._0024NI(battleGrid, occupiedGrids))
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

	private bool _0024rtA(ConfigDataBattleSceneActionInfo p1)
	{
		_0024wTA();
		int param1OrDefault = p1.GetParam1OrDefault(0);
		int param2OrDefault = p1.GetParam2OrDefault(0);
		_0024RtA(param1OrDefault, param2OrDefault);
		_0024wTA();
		return true;
	}

	private void _0024RtA(int p1, int p2)
	{
		ActionProcessPopup actionProcessPopup = ProcessFactory._0024vab<ActionProcessPopup>(ProcessType.ProcessType_Popup);
		actionProcessPopup.m_popupType = p1;
		actionProcessPopup.m_popupId = p2;
		_0024FTA(actionProcessPopup);
	}

	private bool _0024stA(ConfigDataBattleSceneActionInfo p1)
	{
		ControllerId p2 = ((p1.Param1.get_Item(0) != 0) ? ControllerId.ControllerId_DefendPlayer0 : ControllerId.ControllerId_AttackPlayer0);
		RepeatedField<int> param = p1.Param2;
		_0024oU._0024VWC(p2, param);
		return true;
	}

	private bool _0024StA(ConfigDataBattleSceneActionInfo p1)
	{
		ControllerId p2 = ((p1.Param1.get_Item(0) != 0) ? ControllerId.ControllerId_DefendPlayer0 : ControllerId.ControllerId_AttackPlayer0);
		RepeatedField<int> param = p1.Param2;
		_0024oU._0024wWC(p2, param, p3: true);
		return true;
	}

	private bool _0024ttA(ConfigDataBattleSceneActionInfo p1)
	{
		int num = p1.Param2.get_Item(0);
		BattleCamp battleCamp = (BattleCamp)p1.Param4.get_Item(0);
		ControllerId p2 = BattleTeamControllerHelper._0024hEb(battleCamp, 0);
		bool flag = p1.Param6.get_Item(0) > 0;
		BattleSouShenCard battleSouShenCard = _0024oU._0024zWC(p2, num);
		if (flag && battleSouShenCard == null)
		{
			DebugUtility._0024WDb("ExecActionReplaceHandCard battleCamp={0} failed to find card={1} in lib", battleCamp, num);
			return false;
		}
		if (battleSouShenCard == null)
		{
			battleSouShenCard = _0024TtA(num);
		}
		int num2 = p1.Param1.get_Item(0);
		BattleSouShenCard p3 = _0024oU._0024ZWC(p2, num2);
		_0024oU._0024axC(p2, p3, battleSouShenCard);
		DebugUtility._0024VDb("ExecActionReplaceHandCard oldCardId={0} newCardId={1} battleCamp={2} newCardInGroup={3}", num2, num, battleCamp, flag);
		return true;
	}

	private BattleSouShenCard _0024TtA(int p1)
	{
		BattleSouShenCard battleSouShenCard = null;
		ConfigDataSouShenNPCCardGroupCharInfo configDataSouShenNPCCardGroupCharInfo = ConfigDataLoader.Instance.GetConfigDataSouShenNPCCardGroupCharInfo(p1);
		if (configDataSouShenNPCCardGroupCharInfo != null)
		{
			battleSouShenCard = _0024oU._0024DxC(configDataSouShenNPCCardGroupCharInfo.CardId);
			if (battleSouShenCard._0024KmA() is SouShenCharacterSimpleCardInfo souShenCharacterSimpleCardInfo)
			{
				_0024utA(configDataSouShenNPCCardGroupCharInfo, out var p2, out var p3);
				souShenCharacterSimpleCardInfo._0024NMb(p2, p3);
				battleSouShenCard._0024qmA();
			}
		}
		else
		{
			battleSouShenCard = _0024oU._0024DxC(p1);
		}
		return battleSouShenCard;
	}

	private void _0024utA(ConfigDataSouShenNPCCardGroupCharInfo p1, out List<int> p2, out List<int> p3)
	{
		p2 = new List<int>();
		p3 = new List<int>();
		List<int> list = new List<int>();
		if (p1.SkillId1 > 0)
		{
			list.Add(p1.SkillId1);
		}
		if (p1.SkillId2 > 0)
		{
			list.Add(p1.SkillId2);
		}
		if (p1.SkillId3 > 0)
		{
			list.Add(p1.SkillId3);
		}
		foreach (int item in list)
		{
			if (ConfigDataLoader.Instance.GetConfigDataSkillInfo(item) == null)
			{
				if (ConfigDataLoader.Instance.GetConfigDataPassiveSkillInfo(item) != null)
				{
					p3.Add(item);
				}
			}
			else
			{
				p2.Add(item);
			}
		}
	}

	private bool _0024UtA(ConfigDataBattleSceneActionInfo p1)
	{
		int num = p1.Param1.get_Item(0);
		BattleSouShenCard p2 = _0024TtA(num);
		BattleCamp battleCamp = (BattleCamp)p1.Param2.get_Item(0);
		ControllerId p3 = BattleTeamControllerHelper._0024hEb(battleCamp, 0);
		_0024oU._0024dxC(p3, p2, SouShenCardSrcType.BattleSceneAction);
		DebugUtility._0024VDb("ExecActionAddCardToHand cardId={0} battleCamp={1}", num, battleCamp);
		return true;
	}

	private bool _0024vtA(ConfigDataBattleSceneActionInfo p1)
	{
		int num = p1.Param1.get_Item(0);
		if (ConfigDataLoader.Instance.GetConfigDataSouShenBattlePlayerCardActionInfo(num) == null)
		{
			DebugUtility._0024WDb("ExecActionDoFixedCardAction failed to find actionId={0}", num);
			return false;
		}
		_0024oU._0024LxC(ControllerId.ControllerId_DefendPlayer0, num);
		DebugUtility._0024VDb("ExecActionDoFixedCardAction actionId={0}", num);
		return true;
	}

	private bool _0024VtA(ConfigDataBattleSceneActionInfo p1)
	{
		int num = p1.Param1.get_Item(0);
		BattleActorBase battleActorBase = m_compActorContainer._0024OVC(num);
		if (battleActorBase == null)
		{
			DebugUtility._0024WDb("ExecActionActorSemiTransparent failed to find actorId={0}", num);
			return false;
		}
		ActionProcessSemiTransparent actionProcessSemiTransparent = ProcessFactory._0024vab<ActionProcessSemiTransparent>(ProcessType.ProcessType_SemiTransparent);
		actionProcessSemiTransparent.m_owner = battleActorBase;
		actionProcessSemiTransparent.m_fadeDuration = p1.Param2.get_Item(0);
		actionProcessSemiTransparent.m_eventDuration = p1.Param4.get_Item(0);
		actionProcessSemiTransparent.m_transparentValue = (float)p1.Param6.get_Item(0) / 10000f;
		m_compProcessQueue._0024uEC(actionProcessSemiTransparent);
		return true;
	}

	private bool _0024wtA(ConfigDataBattleSceneActionInfo p1)
	{
		if (!(m_owner is IBattleActorEnv battleActorEnv))
		{
			return false;
		}
		int num = p1.Param1.get_Item(0);
		bool flag = battleActorEnv._0024Med(num);
		DebugUtility._0024VDb("ExecActionChangeMap battleMapIndex={0}, result={1}", num, flag);
		return flag;
	}

	private bool _0024WtA(ConfigDataBattleSceneActionInfo p1)
	{
		int mapIndex = p1.Param1.get_Item(0);
		ActionProcessUpdatePostProcess actionProcessUpdatePostProcess = ProcessFactory._0024vab<ActionProcessUpdatePostProcess>(ProcessType.ProcessType_UpdatePostProcess);
		actionProcessUpdatePostProcess.m_mapIndex = mapIndex;
		m_compProcessQueue._0024uEC(actionProcessUpdatePostProcess);
		return true;
	}

	private bool _0024xtA(ConfigDataBattleSceneActionInfo p1)
	{
		if (!(m_owner is IBattleActorEnv battleActorEnv))
		{
			return false;
		}
		int num = p1.Param1.get_Item(0);
		battleActorEnv._0024DFd(num);
		DebugUtility._0024VDb("ExecActionAddMoralePoint addPoint={0}, moralPoint={1}", num, battleActorEnv._0024cFd());
		return true;
	}

	private bool _0024XtA(ConfigDataBattleSceneActionInfo p1)
	{
		if (!(m_owner is IBattleActorEnv battleActorEnv))
		{
			return false;
		}
		int num = p1.Param1.get_Item(0);
		battleActorEnv._0024eFd(num);
		DebugUtility._0024VDb("ExecActionSetMoralePoint target={0}", num);
		return true;
	}

	private bool _0024ytA(ConfigDataBattleSceneActionInfo p1)
	{
		if (!(m_owner is IBattleActorEnv battleActorEnv))
		{
			return false;
		}
		int num = p1.Param1.get_Item(0);
		bool flag = p1.Param1.get_Item(1) > 0;
		battleActorEnv._0024EFd(num, flag);
		DebugUtility._0024VDb("ExecActionChangeMoraleBar moralConfId={0}, inheritCurrentMorale={1}", num, flag);
		return true;
	}

	private bool _0024YtA(ConfigDataBattleSceneActionInfo p1)
	{
		bool p2 = p1.Param1.get_Item(0) > 0;
		m_compProcessQueue._0024kbb(p2);
		return true;
	}

	private bool _0024ztA(ConfigDataBattleSceneActionInfo p1)
	{
		int num = p1.Param1.get_Item(0);
		BattleActorBase battleActorBase = m_compActorContainer._0024OVC(num);
		if (battleActorBase == null)
		{
			DebugUtility._0024WDb("ExecActionChangeTalent failed, config id:{0}, no actor:{1}", p1.ID, num);
			return false;
		}
		int p2 = p1.Param2.get_Item(0);
		battleActorBase._0024gHC(p2);
		return true;
	}

	private bool _0024ZtA(ConfigDataBattleSceneActionInfo p1)
	{
		int p2 = p1.Param1.get_Item(0);
		bool p3 = false;
		if (p1.Param2.Count > 0)
		{
			p3 = p1.Param2.get_Item(0) > 0;
		}
		int param = p1.Param12;
		bool p4 = p1.Param4.Count > 0 && p1.Param4.get_Item(0) == 1;
		m_compProcessQueue._0024Lbb(p2, p3, param, p4);
		return true;
	}

	private bool _0024aTA(ConfigDataBattleSceneActionInfo p1)
	{
		if (p1.Param1.Count == 0)
		{
			DebugUtility._0024WDb("ExecActionUpdateGodDemonLinkSlot failed, config id:{0}, Param1 is empty", p1.ID);
			return false;
		}
		int num = p1.Param1.get_Item(0);
		BattleActorBase battleActorBase = m_compActorContainer._0024OVC(num);
		if (battleActorBase == null)
		{
			DebugUtility._0024WDb("ExecActionUpdateGodDemonLinkSlot failed, config id:{0}, no actor:{1}", p1.ID, num);
			return false;
		}
		bool flag = false;
		if (p1.Param2.Count > 0)
		{
			if (p1.Param2.get_Item(0) != 1 && p1.Param2.get_Item(0) != 2)
			{
				DebugUtility._0024WDb("ExecActionUpdateGodDemonLinkSlot failed, config id:{0}, Param2:0 error. must be 1/2", p1.ID);
				return false;
			}
			flag = p1.Param2.get_Item(0) == 1;
			ActorSign? p2 = null;
			if (p1.Param4.Count > 0)
			{
				p2 = (ActorSign)p1.Param4.get_Item(0);
			}
			int? p3 = null;
			if (p1.Param6.Count > 0)
			{
				p3 = p1.Param6.get_Item(0);
			}
			battleActorBase._0024CIe(flag, p2, p3);
			return true;
		}
		DebugUtility._0024WDb("ExecActionUpdateGodDemonLinkSlot failed, config id:{0}, Param2 is empty", p1.ID);
		return false;
	}

	private bool _0024ATA(ConfigDataBattleSceneActionInfo p1)
	{
		bool p2 = p1.GetParam1OrDefault(0) > 0;
		if (_0024OU != null)
		{
			_0024OU._0024iFd(p2);
		}
		return true;
	}

	private bool _0024bTA(ConfigDataBattleSceneActionInfo p1)
	{
		if (_0024OU != null)
		{
			int param1OrDefault = p1.GetParam1OrDefault(0);
			_0024OU._0024qHd(param1OrDefault);
		}
		return true;
	}

	private bool _0024BTA(ConfigDataBattleSceneActionInfo p1)
	{
		if (m_compSelectBuf != null)
		{
			int p2 = ((_0024OU != null) ? _0024OU._0024gFd() : 0);
			m_compSelectBuf._0024rHd(p2, p2: false, p1.Param1);
		}
		return true;
	}

	private bool _0024cTA(ConfigDataBattleSceneActionInfo p1)
	{
		bool result = true;
		foreach (int item in p1.Param1)
		{
			if (!m_compEventTrigger._0024szC(item))
			{
				result = false;
			}
		}
		return result;
	}

	private bool _0024CTA(ConfigDataBattleSceneActionInfo p1)
	{
		foreach (int item in p1.Param1)
		{
			m_compEventTrigger._0024rzC(item, p1.Param2.Count > 0 && p1.Param2.get_Item(0) == 1);
		}
		return true;
	}

	private bool _0024dTA(ConfigDataBattleSceneActionInfo p1)
	{
		foreach (int item in p1.Param1)
		{
			m_compEventTrigger._0024PzC(item);
		}
		return true;
	}

	private bool _0024DTA(ConfigDataBattleSceneActionInfo p1)
	{
		int num = 0;
		if (p1.Param1.Count > 0)
		{
			num = p1.Param1.get_Item(0);
		}
		SkillFormType p2 = (SkillFormType)p1.Param2.get_Item(0);
		BattleGrid battleGrid = null;
		if (p1.Param3.Count > 0)
		{
			battleGrid = _0024nU._0024VEC(p1.Param3.get_Item(0).X, p1.Param3.get_Item(0).Y);
		}
		int num2 = 0;
		if (p1.Param4.Count > 0)
		{
			num2 = p1.Param4.get_Item(0);
		}
		int p3 = m_owner._0024VDd()._0024jad() + num2;
		if (num2 == 0)
		{
			p3 = 0;
		}
		if (num != 0 && battleGrid == null)
		{
			BattleActorChar battleActorChar = (BattleActorChar)m_owner._0024tDd()._0024OVC(num);
			if (battleActorChar == null)
			{
				DebugUtility._0024WDb("ExecActionAddPveFog failed, config id:{0}, actorId={1} not find", p1.ID, num);
				return false;
			}
			battleGrid = battleActorChar._0024oGC();
		}
		if (battleGrid != null)
		{
			ListUsePool<BattleGrid> listUsePool = SkillFormHelper._0024Dy(m_owner as BattleBase, battleGrid, p2);
			foreach (BattleGrid item in listUsePool)
			{
				if (item != null)
				{
					_0024nU._0024GfC(item, p3, p3: true);
				}
			}
			listUsePool._0024if();
		}
		m_owner._0024VDd()._0024AAd(null, null);
		return true;
	}

	private bool _0024eTA(ConfigDataBattleSceneActionInfo p1)
	{
		int num = 0;
		if (p1.Param1.Count > 0)
		{
			num = p1.Param1.get_Item(0);
		}
		SkillFormType p2 = (SkillFormType)p1.Param2.get_Item(0);
		BattleGrid battleGrid = null;
		if (p1.Param3.Count > 0)
		{
			battleGrid = _0024nU._0024VEC(p1.Param3.get_Item(0).X, p1.Param3.get_Item(0).Y);
		}
		int num2 = 0;
		if (p1.Param4.Count > 0)
		{
			num2 = p1.Param4.get_Item(0);
		}
		int p3 = m_owner._0024VDd()._0024jad() + num2;
		if (num2 == 0)
		{
			p3 = 0;
		}
		if (num != 0 && battleGrid == null)
		{
			BattleActorChar battleActorChar = (BattleActorChar)m_owner._0024tDd()._0024OVC(num);
			if (battleActorChar == null)
			{
				DebugUtility._0024WDb("ExecActionAddPveFog failed, config id:{0}, actorId={1} not find", p1.ID, num);
				return false;
			}
			battleGrid = battleActorChar._0024oGC();
		}
		if (battleGrid != null)
		{
			ListUsePool<BattleGrid> listUsePool = SkillFormHelper._0024Dy(m_owner as BattleBase, battleGrid, p2);
			foreach (BattleGrid item in listUsePool)
			{
				if (item != null)
				{
					_0024nU._0024GfC(item, p3, p3: false);
				}
			}
			listUsePool._0024if();
		}
		m_owner._0024VDd()._0024AAd(null, null);
		return true;
	}

	private bool _0024ETA(ConfigDataBattleSceneActionInfo p1)
	{
		_0024wTA();
		foreach (int item in p1.Param1)
		{
			BattleActorBase battleActorBase = m_compActorContainer._0024OVC(item);
			if (battleActorBase == null)
			{
				DebugUtility._0024wDb("ConfigDataBattleSceneActionInfo actor not exists actorId:{0} sceneActionId:{1}", item, p1.ID);
				continue;
			}
			foreach (int item2 in p1.Param2)
			{
				switch (item2)
				{
				case 1:
					battleActorBase._0024CHC(BufCategory.BufCategory_Enhance, -1, p3: true);
					break;
				case 2:
					battleActorBase._0024CHC(BufCategory.BufCategory_Weak, -1, p3: true);
					break;
				case 3:
					battleActorBase._0024DHC(_0024mU, -1, p3: true, null, p5: true, (ActorBufBase actorBufBase) =>
					{
						BattleActorChar p2 = actorBufBase._0024al();
						BattleActorChar battleActorChar = actorBufBase._0024bl();
						return battleActorChar != null && !BattleTeamTypeRelationship._0024bYA(p2, battleActorChar);
					});
					break;
				default:
					DebugUtility._0024wDb("DetachBuffV2 sceneActionId:{0} actorId:{1} Param2 error:{2}", p1.ID, item, item2);
					break;
				}
			}
		}
		_0024wTA();
		return true;
	}

	private bool _0024fTA(ActorBufBase p1)
	{
		BattleActorChar p2 = p1._0024al();
		BattleActorChar battleActorChar = p1._0024bl();
		if (battleActorChar == null)
		{
			return false;
		}
		return !BattleTeamTypeRelationship._0024bYA(p2, battleActorChar);
	}

	private void _0024FTA(ActionProcess p1)
	{
		m_compProcessQueue._0024uEC(p1);
	}

	private void _0024gTA(IEnumerable<ActionProcess> p1)
	{
		foreach (ActionProcess item in p1)
		{
			m_compProcessQueue._0024uEC(item);
		}
	}

	private void _0024GTA()
	{
		m_compProcessQueue._0024REC();
	}

	private void _0024hTA(string p1)
	{
		ActionProcessPlayMusic actionProcessPlayMusic = ProcessFactory._0024vab<ActionProcessPlayMusic>(ProcessType.ProcessType_PlayMusic);
		actionProcessPlayMusic.m_bgm = p1;
		_0024FTA(actionProcessPlayMusic);
	}

	private void _0024HTA(string p1)
	{
		ActionProcessPlaySound actionProcessPlaySound = ProcessFactory._0024vab<ActionProcessPlaySound>(ProcessType.ProcessType_PlaySound);
		actionProcessPlaySound.m_resName = p1;
		_0024FTA(actionProcessPlaySound);
	}

	private void _0024iTA(BattleActorBase p1, BattleActorBase p2, int? p3)
	{
		m_compProcessQueue._0024TAb(p1, p2, p3);
	}

	private void _0024ITA(List<GridPosition> p1, int p2, int p3, List<GridPosition> p4)
	{
		ActionProcessTerrainEffect actionProcessTerrainEffect = ProcessFactory._0024vab<ActionProcessTerrainEffect>(ProcessType.ProcessType_TerrainEffect);
		actionProcessTerrainEffect.m_effectId = p3;
		actionProcessTerrainEffect.m_effectInstance = p2;
		actionProcessTerrainEffect.m_locations = p1;
		actionProcessTerrainEffect.m_directLocations = p4;
		_0024FTA(actionProcessTerrainEffect);
	}

	private void _0024jTA(GridPosition p1, int p2, bool p3)
	{
		ActionProcessCameraFocusPositionByTime actionProcessCameraFocusPositionByTime = ProcessFactory._0024vab<ActionProcessCameraFocusPositionByTime>(ProcessType.ProcessType_CameraFocusPositionByTime);
		actionProcessCameraFocusPositionByTime.m_position = p1;
		actionProcessCameraFocusPositionByTime.m_time = p2;
		actionProcessCameraFocusPositionByTime.m_immediatelyEnd = p3;
		_0024FTA(actionProcessCameraFocusPositionByTime);
	}

	private void _0024JTA(ConfigDataBattleSceneActionInfo p1)
	{
		GridPosition position = p1.Param3.get_Item(0);
		int param4OrDefault = p1.GetParam4OrDefault(0);
		int param2OrDefault = p1.GetParam2OrDefault(0);
		int param1OrDefault = p1.GetParam1OrDefault(0);
		int param6OrDefault = p1.GetParam6OrDefault(0);
		ActionProcessSceneEclipse actionProcessSceneEclipse = ProcessFactory._0024vab<ActionProcessSceneEclipse>(ProcessType.ProcessType_SceneEclipse);
		actionProcessSceneEclipse.m_position = position;
		actionProcessSceneEclipse.m_duration = param4OrDefault;
		actionProcessSceneEclipse.m_speed = param2OrDefault;
		actionProcessSceneEclipse.m_eclipseType = param1OrDefault;
		actionProcessSceneEclipse.m_eclipseStyle = param6OrDefault;
		_0024FTA(actionProcessSceneEclipse);
	}

	private void _0024kTA(GridPosition p1, int p2, bool p3)
	{
		ActionProcessCameraFocusPosition actionProcessCameraFocusPosition = ProcessFactory._0024vab<ActionProcessCameraFocusPosition>(ProcessType.ProcessType_CameraFocusPosition);
		actionProcessCameraFocusPosition.m_position = p1;
		actionProcessCameraFocusPosition.m_speed = p2;
		actionProcessCameraFocusPosition.m_immediatelyEnd = p3;
		_0024FTA(actionProcessCameraFocusPosition);
	}

	private void _0024KTA(int p1, int p2, bool p3)
	{
		ActionProcessCameraFocusActor actionProcessCameraFocusActor = ProcessFactory._0024vab<ActionProcessCameraFocusActor>(ProcessType.ProcessType_CameraFocusActor);
		actionProcessCameraFocusActor.m_actorId = p1;
		actionProcessCameraFocusActor.m_speed = p2;
		actionProcessCameraFocusActor.m_immediatelyEnd = p3;
		_0024FTA(actionProcessCameraFocusActor);
	}

	private void _0024lTA(int p1, int p2)
	{
		ActionProcessDialog actionProcessDialog = ProcessFactory._0024vab<ActionProcessDialog>(ProcessType.ProcessType_Dialog);
		actionProcessDialog.m_dialogId = p1;
		actionProcessDialog.m_dialogType = p2;
		_0024FTA(actionProcessDialog);
	}

	private void _0024LTA(BattleActorChar p1, Grid2D p2, bool p3 = false, int p4 = 0, int p5 = 0, int p6 = 0, bool p7 = true)
	{
		m_compProcessQueue._0024NAb(p1, p2, p3, p4, p7, p5, p6);
	}

	private void _0024mTA(BattleActorChar p1, ConfigDataBattleSceneActionInfo p2)
	{
		ActionProcessActorAnimation actionProcessActorAnimation = ProcessFactory._0024vab<ActionProcessActorAnimation>(ProcessType.ProcessType_ActorAnimation);
		actionProcessActorAnimation.m_owner = p1;
		actionProcessActorAnimation.m_actorId = p1._0024wgC();
		actionProcessActorAnimation.m_dramaBehaviorId = p2.Param2.get_Item(0);
		actionProcessActorAnimation.m_lifeTime = p2.Param4.get_Item(0);
		actionProcessActorAnimation.m_rootMotionRatio = (float)p2.Param12 / 1000f;
		if (actionProcessActorAnimation.m_dramaBehaviorId == -1)
		{
			actionProcessActorAnimation.m_animationName = p2.Param5;
			actionProcessActorAnimation.m_animationDuration = p2.Param6.get_Item(0);
		}
		_0024FTA(actionProcessActorAnimation);
	}

	private void _0024MTA(BattleActorBase p1, int p2)
	{
		ActionProcessActorAnimationEnd actionProcessActorAnimationEnd = ProcessFactory._0024vab<ActionProcessActorAnimationEnd>(ProcessType.ProcessType_ActorAnimationEnd);
		actionProcessActorAnimationEnd.m_owner = p1;
		actionProcessActorAnimationEnd.m_actorId = p1._0024wgC();
		actionProcessActorAnimationEnd.m_animationId = p2;
		_0024FTA(actionProcessActorAnimationEnd);
	}

	private void _0024nTA(int p1, bool p2 = false)
	{
		ActionProcessDelay actionProcessDelay = ProcessFactory._0024vab<ActionProcessDelay>(ProcessType.ProcessType_Delay);
		actionProcessDelay.m_delayTime = p1;
		actionProcessDelay.m_ignoreTimeScale = p2;
		_0024FTA(actionProcessDelay);
	}

	private void _0024NTA(int p1, int p2, string p3)
	{
		ActionProcessMorphAnimation actionProcessMorphAnimation = ProcessFactory._0024vab<ActionProcessMorphAnimation>(ProcessType.ProcessType_MorphAnimation);
		actionProcessMorphAnimation.m_fadeTime = p1;
		actionProcessMorphAnimation.m_actorId = p2;
		actionProcessMorphAnimation.m_res = p3;
		_0024FTA(actionProcessMorphAnimation);
	}

	private void _0024oTA(int p1, string p2)
	{
		ActionProcessMorphAnimationQueue actionProcessMorphAnimationQueue = ProcessFactory._0024vab<ActionProcessMorphAnimationQueue>(ProcessType.ProcessType_MorphAnimationQueue);
		actionProcessMorphAnimationQueue.m_actorId = p1;
		actionProcessMorphAnimationQueue.m_eventStr = p2;
		_0024FTA(actionProcessMorphAnimationQueue);
	}

	private void _0024OTA(List<int> p1, bool p2)
	{
		ActionProcessSceneObjSetActive actionProcessSceneObjSetActive = ProcessFactory._0024vab<ActionProcessSceneObjSetActive>(ProcessType.ProcessType_SceneObjSetActive);
		actionProcessSceneObjSetActive.m_idList = p1;
		actionProcessSceneObjSetActive.m_active = p2;
		_0024FTA(actionProcessSceneObjSetActive);
	}

	private void _0024pTA(List<int> p1, int p2, int p3, int p4)
	{
		ActionProcessSceneObjSetPosition actionProcessSceneObjSetPosition = ProcessFactory._0024vab<ActionProcessSceneObjSetPosition>(ProcessType.ProcessType_SceneObjSetPosition);
		actionProcessSceneObjSetPosition.m_idList = p1;
		actionProcessSceneObjSetPosition.m_x = p2;
		actionProcessSceneObjSetPosition.m_y = p3;
		actionProcessSceneObjSetPosition.m_z = p4;
		_0024FTA(actionProcessSceneObjSetPosition);
	}

	private void _0024PTA(List<int> p1, int p2, int p3, int p4)
	{
		ActionProcessSceneObjSetRotation actionProcessSceneObjSetRotation = ProcessFactory._0024vab<ActionProcessSceneObjSetRotation>(ProcessType.ProcessType_SceneObjSetRotation);
		actionProcessSceneObjSetRotation.m_idList = p1;
		actionProcessSceneObjSetRotation.m_x = p2;
		actionProcessSceneObjSetRotation.m_y = p3;
		actionProcessSceneObjSetRotation.m_z = p4;
		_0024FTA(actionProcessSceneObjSetRotation);
	}

	private void _0024qTA(ConfigDataBattleSceneActionInfo p1)
	{
		int param1OrDefault = p1.GetParam1OrDefault(0);
		int actor = ((param1OrDefault != 0) ? p1.GetParam2OrDefault(0) : 0);
		ActionProcessTimeLine actionProcessTimeLine = ProcessFactory._0024vab<ActionProcessTimeLine>(ProcessType.ProcessType_TimeLine);
		if (param1OrDefault != 0 && p1.Param3 != null && p1.Param3.Count > 0)
		{
			actionProcessTimeLine.m_positionX = p1.Param3.get_Item(0).X;
			actionProcessTimeLine.m_positionZ = p1.Param3.get_Item(0).Y;
		}
		actionProcessTimeLine.m_timeLineId = param1OrDefault;
		actionProcessTimeLine.m_actor = actor;
		actionProcessTimeLine.m_positionY = p1.GetParam4OrDefault(0);
		actionProcessTimeLine.m_isLoopMode = p1.GetParam6OrDefault(0) != 0;
		_0024FTA(actionProcessTimeLine);
	}

	private void _0024QTA(int p1)
	{
		ActionProcessCameraFollow actionProcessCameraFollow = ProcessFactory._0024vab<ActionProcessCameraFollow>(ProcessType.ProcessType_CameraFollow);
		actionProcessCameraFollow.m_followActorId = p1;
		_0024FTA(actionProcessCameraFollow);
	}

	private void _0024rTA(BattleActorBase p1, int p2, int p3)
	{
		ActionProcessFadeIn actionProcessFadeIn = ProcessFactory._0024vab<ActionProcessFadeIn>(ProcessType.ProcessType_FadeIn);
		actionProcessFadeIn.m_owner = p1;
		actionProcessFadeIn.m_fadeDuration = p2;
		actionProcessFadeIn.m_eventDuration = p3;
		_0024FTA(actionProcessFadeIn);
	}

	private void _0024RTA(BattleActorBase p1, int p2, int p3)
	{
		ActionProcessFadeOut actionProcessFadeOut = ProcessFactory._0024vab<ActionProcessFadeOut>(ProcessType.ProcessType_FadeOut);
		actionProcessFadeOut.m_owner = p1;
		actionProcessFadeOut.m_fadeDuration = p2;
		actionProcessFadeOut.m_eventDuration = p3;
		_0024FTA(actionProcessFadeOut);
	}

	private void _0024sTA(BattleActorBase p1, Grid2D p2)
	{
		ActionProcessBindFaceTarget actionProcessBindFaceTarget = ProcessFactory._0024vab<ActionProcessBindFaceTarget>(ProcessType.ProcessType_BindFaceTarget);
		actionProcessBindFaceTarget.m_owner = p1;
		actionProcessBindFaceTarget.m_targetLocation = p2;
		_0024FTA(actionProcessBindFaceTarget);
	}

	private void _0024STA(BattleActorBase p1)
	{
		ActionProcessUnBindFaceTarget actionProcessUnBindFaceTarget = ProcessFactory._0024vab<ActionProcessUnBindFaceTarget>(ProcessType.ProcessType_UnBindFaceTarget);
		actionProcessUnBindFaceTarget.m_owner = p1;
		_0024FTA(actionProcessUnBindFaceTarget);
	}

	private void _0024tTA()
	{
		ActionProcessCloseLoadingUI p = ProcessFactory._0024vab<ActionProcessCloseLoadingUI>(ProcessType.ProcessType_CloseLoadingUI);
		_0024FTA(p);
	}

	private void _0024TTA(int p1, bool p2)
	{
		ActionProcessCameraFadeIn actionProcessCameraFadeIn = ProcessFactory._0024vab<ActionProcessCameraFadeIn>(ProcessType.ProcessType_CameraFadeIn);
		actionProcessCameraFadeIn.m_blackFlag = p1;
		actionProcessCameraFadeIn.m_isOnTop = p2;
		_0024FTA(actionProcessCameraFadeIn);
	}

	private void _0024uTA(int p1)
	{
		ActionProcessCameraFadeOut actionProcessCameraFadeOut = ProcessFactory._0024vab<ActionProcessCameraFadeOut>(ProcessType.ProcessType_CameraFadeOut);
		actionProcessCameraFadeOut.m_blackFlag = p1;
		_0024FTA(actionProcessCameraFadeOut);
	}

	private void _0024UTA(int p1, int p2, int p3)
	{
		ActionProcessCameraShake actionProcessCameraShake = ProcessFactory._0024vab<ActionProcessCameraShake>(ProcessType.ProcessType_CameraShake);
		actionProcessCameraShake.m_amplitude = p1;
		actionProcessCameraShake.m_frequency = p2;
		actionProcessCameraShake.m_duration = p3;
		_0024FTA(actionProcessCameraShake);
	}

	private void _0024vTA()
	{
		ActionProcessCutSceneEnd p = ProcessFactory._0024vab<ActionProcessCutSceneEnd>(ProcessType.ProcessType_CutSceneEnd);
		_0024FTA(p);
	}

	private void _0024VTA()
	{
		ActionProcessCutSceneBegin p = ProcessFactory._0024vab<ActionProcessCutSceneBegin>(ProcessType.ProcessType_CutSceneBegin);
		_0024FTA(p);
	}

	private void _0024wTA()
	{
		m_compProcessQueue._0024hAb();
	}

	private void _0024WTA(ConfigDataBattleSceneActionInfo p1)
	{
		ActionProcessSceneActionBegin actionProcessSceneActionBegin = ProcessFactory._0024vab<ActionProcessSceneActionBegin>(ProcessType.ProcessType_SceneActionBegin);
		if (p1.ActionType == BattleSceneActionType.BattleSceneActionType_ChangeBigBloodBossId && p1.Param1.Count > 0 && p1.Param1.get_Item(0) >= 0)
		{
			actionProcessSceneActionBegin.m_bigBloodBossId = p1.Param1.get_Item(0);
		}
		_0024FTA(actionProcessSceneActionBegin);
	}

	private void _0024xTA()
	{
		ActionProcessSceneActionEnd p = ProcessFactory._0024vab<ActionProcessSceneActionEnd>(ProcessType.ProcessType_SceneActionEnd);
		_0024FTA(p);
	}

	private void _0024XTA(BattleActorBase p1, Grid2D? p2, int? p3)
	{
		m_compProcessQueue._0024QAb(null, p1, 0, 0, p2, p3);
	}

	private void _0024yTA(ProcessType p1)
	{
		_0024FTA(ProcessFactory._0024Uab(p1));
	}

	private void _0024YTA(BattleActorBase p1, Grid2D p2, bool p3)
	{
		m_compProcessQueue._0024fAb(p1, p2, p3, 0, 0);
	}

	private void _0024zTA(int p1)
	{
		ActionProcessShowTipWindow actionProcessShowTipWindow = ProcessFactory._0024vab<ActionProcessShowTipWindow>(ProcessType.ProcessType_ShowTipWindow);
		actionProcessShowTipWindow.m_battleStringId = p1;
		_0024FTA(actionProcessShowTipWindow);
	}

	private void _0024ZTA(ConfigDataBattleSceneActionInfo p1)
	{
		ActionProcessSceneRectEclipse actionProcessSceneRectEclipse = ProcessFactory._0024vab<ActionProcessSceneRectEclipse>(ProcessType.ProcessType_SceneRectEclipse);
		if (p1.Param3.Count >= 2)
		{
			actionProcessSceneRectEclipse.m_startGrid = new Grid2D(p1.Param3.get_Item(0).X, p1.Param3.get_Item(0).Y);
			actionProcessSceneRectEclipse.m_endGrid = new Grid2D(p1.Param3.get_Item(1).X, p1.Param3.get_Item(1).Y);
		}
		_0024FTA(actionProcessSceneRectEclipse);
	}

	private void _0024auA(ConfigDataBattleSceneActionInfo p1)
	{
		ActionProcessScreenEffect actionProcessScreenEffect = ProcessFactory._0024vab<ActionProcessScreenEffect>(ProcessType.ProcessType_ScreenEffect);
		actionProcessScreenEffect.m_effectId = p1.GetParam1OrDefault(0);
		actionProcessScreenEffect.m_isLoop = p1.GetParam2OrDefault(0) == 1;
		_0024FTA(actionProcessScreenEffect);
	}

	private void _0024AuA(ConfigDataBattleSceneActionInfo p1)
	{
		ActionProcessChangeBgm actionProcessChangeBgm = ProcessFactory._0024vab<ActionProcessChangeBgm>(ProcessType.ProcessType_ChangeBgm);
		actionProcessChangeBgm.m_paramStr = p1.Param5;
		_0024FTA(actionProcessChangeBgm);
	}

	private void _0024buA(ConfigDataBattleSceneActionInfo p1)
	{
		ActionProcessChangeOverrideAnim actionProcessChangeOverrideAnim = ProcessFactory._0024vab<ActionProcessChangeOverrideAnim>(ProcessType.ProcessType_ChangeOverrideAnim);
		actionProcessChangeOverrideAnim.m_actorId = p1.GetParam1OrDefault(0);
		actionProcessChangeOverrideAnim.m_originAnimClipName = p1.Param5;
		actionProcessChangeOverrideAnim.m_overrideAnimClipName = p1.Param14;
		_0024FTA(actionProcessChangeOverrideAnim);
	}

	private void _0024BuA(ConfigDataBattleSceneActionInfo p1)
	{
		ActionProcessResetOverrideAnim actionProcessResetOverrideAnim = ProcessFactory._0024vab<ActionProcessResetOverrideAnim>(ProcessType.ProcessType_ResetOverrideAnim);
		actionProcessResetOverrideAnim.m_actorId = p1.GetParam1OrDefault(0);
		actionProcessResetOverrideAnim.m_originAnimClipName = p1.Param5;
		_0024FTA(actionProcessResetOverrideAnim);
	}

	private void _0024cuA(ConfigDataBattleSceneActionInfo p1)
	{
		ActionProcessChangeMoveSpeedRate actionProcessChangeMoveSpeedRate = ProcessFactory._0024vab<ActionProcessChangeMoveSpeedRate>(ProcessType.ProcessType_ChangeMoveSpeedRate);
		actionProcessChangeMoveSpeedRate.m_actorId = p1.GetParam1OrDefault(0);
		actionProcessChangeMoveSpeedRate.m_rate = p1.Param12;
		_0024FTA(actionProcessChangeMoveSpeedRate);
	}

	private void _0024CuA(ConfigDataBattleSceneActionInfo p1)
	{
		ActionProcessResetMoveSpeedRate actionProcessResetMoveSpeedRate = ProcessFactory._0024vab<ActionProcessResetMoveSpeedRate>(ProcessType.ProcessType_ResetMoveSpeedRate);
		actionProcessResetMoveSpeedRate.m_actorId = p1.GetParam1OrDefault(0);
		_0024FTA(actionProcessResetMoveSpeedRate);
	}

	private void _0024duA(ConfigDataBattleSceneActionInfo p1)
	{
		_0024wTA();
		List<BattleActorChar> list = null;
		foreach (BattleActorChar item in m_owner._0024tDd()._0024rVC())
		{
			if (item._0024FJC() && item._0024cGC()._0024kiA() && !(item is BattleActorWeatherBuf) && !(item is BattleActorEnclosureBuf))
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
				item2._0024KkC();
				item2._0024uAb(item2, p3: false);
			}
		}
		_0024wTA();
	}

	private bool _0024DuA()
	{
		List<BattleActorGroundBuf> list = new List<BattleActorGroundBuf>();
		foreach (BattleActorChar item in m_compActorContainer._0024rVC())
		{
			if (item is BattleActorGroundBuf battleActorGroundBuf && !battleActorGroundBuf._0024kkC())
			{
				list.Add(battleActorGroundBuf);
			}
		}
		_0024wTA();
		foreach (BattleActorGroundBuf item2 in list)
		{
			if (!item2._0024kkC())
			{
				item2._0024KkC();
				item2._0024uAb(item2, p3: false);
			}
		}
		m_owner._0024VDd()._0024Yad();
		_0024wTA();
		return true;
	}

	private bool _0024euA()
	{
		List<BattleActorChar> list = new List<BattleActorChar>();
		foreach (BattleActorChar item in m_compActorContainer._0024rVC())
		{
			if (item.Master != null && !item._0024kkC())
			{
				list.Add(item);
			}
		}
		_0024wTA();
		foreach (BattleActorChar item2 in list)
		{
			if (!item2._0024kkC())
			{
				item2._0024KkC();
				item2._0024uAb(item2, p3: false);
			}
		}
		m_owner._0024VDd()._0024Yad();
		_0024wTA();
		return true;
	}

	private void _0024EuA(ConfigDataBattleSceneActionInfo p1)
	{
		BattleDir p2 = (BattleDir)p1.Param1.get_Item(0);
		int p3 = p1.Param2.get_Item(0);
		BattleTeamType battleTeamType = BattleTeamType.Invalid;
		if (p1.Param4.Count > 0)
		{
			battleTeamType = (BattleTeamType)p1.Param4.get_Item(0);
		}
		List<BattleGrid> list = new List<BattleGrid>();
		if (p1.Param3.Count == 0)
		{
			list.AddRange(_0024nU._0024yEC());
		}
		else
		{
			foreach (GridPosition item in p1.Param3)
			{
				BattleGrid battleGrid = _0024nU._0024wEC(item._0024YH());
				if (battleGrid != null)
				{
					list.Add(battleGrid);
				}
			}
		}
		List<BattleActorChar> list2 = new List<BattleActorChar>();
		foreach (BattleGrid item2 in list)
		{
			BattleActorChar battleActorChar = item2._0024JH();
			if (battleActorChar != null && !battleActorChar._0024FJC() && (battleTeamType == BattleTeamType.Invalid || battleActorChar._0024BGC() == battleTeamType) && !list2.Contains(battleActorChar))
			{
				list2.Add(battleActorChar);
			}
		}
		if (list2.Count != 0)
		{
			_0024wTA();
			BattlePassiveMoveHelper._0024xdb(m_owner as IBattleActorEnv, p2, list2, PassiveMoveType.PassiveMoveType_Push, p3, null, null, null, null, 0, p11: true);
			_0024wTA();
			_0024fuA();
		}
	}

	private void _0024fuA()
	{
		m_owner._0024VDd()._0024Yad();
		m_owner._0024VDd()._0024aAd();
		m_owner._0024VDd()._0024BAd();
	}

	private void _0024FuA(ConfigDataBattleSceneActionInfo p1)
	{
		bool p2 = p1.Param1.get_Item(0) != 0;
		_0024nU._0024efC(p2);
		m_owner._0024VDd()._0024bAd(p1.Param1.get_Item(0));
	}

	private bool _0024guA(ConfigDataBattleSceneActionInfo p1)
	{
		int p2 = p1.Param1.get_Item(0);
		foreach (GridPosition item in p1.Param3)
		{
			BattleGrid battleGrid = _0024nU._0024VEC(item.X, item.Y);
			if (battleGrid == null)
			{
				DebugUtility._0024WDb("ExecActionModifyNotPveWarFogGridList fail battleGrid is not exist sceneActionId:{0} x:{1} y:{2}", p1.ID, item.X, item.Y);
			}
			else
			{
				_0024nU._0024ifC(p2, battleGrid);
			}
		}
		if (p1.Param7.Count == 2)
		{
			int x;
			int x2;
			if (p1.Param7.get_Item(0).X < p1.Param7.get_Item(1).X)
			{
				x = p1.Param7.get_Item(0).X;
				x2 = p1.Param7.get_Item(1).X;
			}
			else
			{
				x = p1.Param7.get_Item(1).X;
				x2 = p1.Param7.get_Item(0).X;
			}
			int y;
			int y2;
			if (p1.Param7.get_Item(0).Y < p1.Param7.get_Item(1).Y)
			{
				y = p1.Param7.get_Item(0).Y;
				y2 = p1.Param7.get_Item(1).Y;
			}
			else
			{
				y = p1.Param7.get_Item(1).Y;
				y2 = p1.Param7.get_Item(0).Y;
			}
			for (int i = x; i <= x2; i++)
			{
				for (int j = y; j <= y2; j++)
				{
					BattleGrid battleGrid2 = _0024nU._0024VEC(i, j);
					if (battleGrid2 == null)
					{
						DebugUtility._0024WDb("ExecActionModifyNotPveWarFogGridList fail battleGrid is not exist sceneActionId:{0} x:{1} y:{2}", p1.ID, i, j);
					}
					else
					{
						_0024nU._0024ifC(p2, battleGrid2);
					}
				}
			}
		}
		m_owner._0024VDd()._0024AAd(null, null);
		return true;
	}

	private void _0024GuA(ConfigDataBattleSceneActionInfo p1)
	{
		GridType p2 = (GridType)p1.Param1.get_Item(0);
		bool p3 = false;
		if (p1.Param2.Count > 0)
		{
			p3 = p1.Param2.get_Item(0) > 0;
		}
		foreach (GridPosition item in p1.Param3)
		{
			BattleGrid battleGrid = _0024nU._0024wEC(item._0024YH());
			if (battleGrid == null)
			{
				DebugUtility._0024WDb($"ConfigDataBattleSceneActionInfo error grid invalid. sceneActionId:{p1.ID} x:{item.X} y:{item.Y}");
			}
			else
			{
				battleGrid._0024eH(p2, p3);
			}
		}
	}

	private void _0024huA(BattleActorBase p1, int p2, int p3)
	{
		m_compProcessQueue._0024vAb(p1, p2, p3);
	}

	private void _0024HuA(ConfigDataBattleSceneActionInfo p1)
	{
		_0024nU._0024jfC(p1.Param1.get_Item(0));
	}

	private void _0024iuA(BattleActorChar p1)
	{
		BattleEventOnActorMove p2 = new BattleEventOnActorMove(p1);
		m_owner._0024VDd()._0024wAd(p2);
	}
}
