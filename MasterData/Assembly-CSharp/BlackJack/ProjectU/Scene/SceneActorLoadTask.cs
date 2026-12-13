using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using Google.Protobuf.Collections;
using UnityEngine;

namespace BlackJack.ProjectU.Scene;

public class SceneActorLoadTask : Singleton<SceneActorLoadTask>
{
	internal class CommandInfo
	{
		public ExcuteCommandType CommandType { get; private set; }

		public BattleActorInfo ActorInfo { get; private set; }

		public int ActorId { get; private set; }

		public CommandInfo(ExcuteCommandType _1, BattleActorInfo _1)
		{
			CommandType = _1;
			ActorInfo = _1;
		}

		public CommandInfo(ExcuteCommandType _1, int _1)
		{
			CommandType = _1;
			ActorId = _1;
		}
	}

	internal enum ExcuteCommandType : byte
	{
		Add,
		Remove,
		Move
	}

	private readonly List<CommandInfo> m_commandInfos = new List<CommandInfo>();

	private bool m_isLoadingCharacterResource;

	private BattleBase BattleBase => Singleton<BattleManager>.Instance.curBattleState.battleInstance;

	public bool IsLoadingCharacter
	{
		get
		{
			if (m_commandInfos.Count == 0 && !m_isLoadingCharacterResource)
			{
				return false;
			}
			return true;
		}
	}

	protected override void Init()
	{
		RegisterEvents();
	}

	protected override void UnInit()
	{
		UnregisterEvents();
	}

	protected void RegisterEvents()
	{
		Singleton<EventManager>.Instance._0024nNb<BattleActorInfo>(EventID.Formation_SceneActorAdd, EventOnFormationSceneActorAdd);
		Singleton<EventManager>.Instance._0024nNb<int>(EventID.Formation_SceneActorRemove, EventOnSceneActorRemove);
		Singleton<EventManager>.Instance._0024NNb<BattleActorInfo, Grid2D>(EventID.Formation_SceneActorMove, EventOnSceneActorMove);
		Singleton<EventManager>.Instance._0024ONb<BattleActorInfo, BattleActorInfo, Grid2D, Grid2D>(EventID.Formation_SceneActorExchangePos, EventOnSceneActorExchangePos);
		Singleton<EventManager>.Instance._0024nNb<BattleActorInfo>(EventID.Formation_FaBaoActorAdd, EventOnFormationFaBaoActorAdd);
		Singleton<EventManager>.Instance._0024nNb<BattleActorInfo>(EventID.Formation_FaBaoActorRemove, EventOnFormationFaBaoActorRemove);
	}

	protected void UnregisterEvents()
	{
		Singleton<EventManager>.Instance._0024PNb<BattleActorInfo>(EventID.Formation_SceneActorAdd, EventOnFormationSceneActorAdd);
		Singleton<EventManager>.Instance._0024PNb<int>(EventID.Formation_SceneActorRemove, EventOnSceneActorRemove);
		Singleton<EventManager>.Instance._0024qNb<BattleActorInfo, Grid2D>(EventID.Formation_SceneActorMove, EventOnSceneActorMove);
		Singleton<EventManager>.Instance._0024rNb<BattleActorInfo, BattleActorInfo, Grid2D, Grid2D>(EventID.Formation_SceneActorExchangePos, EventOnSceneActorExchangePos);
		Singleton<EventManager>.Instance._0024PNb<BattleActorInfo>(EventID.Formation_FaBaoActorAdd, EventOnFormationFaBaoActorAdd);
		Singleton<EventManager>.Instance._0024PNb<BattleActorInfo>(EventID.Formation_FaBaoActorRemove, EventOnFormationFaBaoActorRemove);
	}

	private void Excute()
	{
		if (m_isLoadingCharacterResource)
		{
			return;
		}
		if (m_commandInfos.Count == 0)
		{
			Singleton<EventManager>.Instance._0024RNb(EventID.Formation_SceneActorLoadEnd);
		}
		else
		{
			if (m_commandInfos.Count <= 0)
			{
				return;
			}
			CommandInfo command = m_commandInfos.get_Item(0);
			m_commandInfos.RemoveAt(0);
			switch (command.CommandType)
			{
			case ExcuteCommandType.Add:
			{
				m_isLoadingCharacterResource = true;
				int characterId = command.ActorInfo.CharacterId;
				int num = command.ActorInfo.BattleActor._0024wDC();
				int characterShowId = command.ActorInfo.CharacterShowId;
				LoaderCombatCharacter loaderCombatCharacter = new LoaderCombatCharacter(characterId, num, characterShowId);
				if (Singleton<LoaderManager>.Instance.AddLoader(loaderCombatCharacter))
				{
					Singleton<LoaderManager>.Instance.StartLoad(() =>
					{
						m_isLoadingCharacterResource = false;
						AddFormationSceneActor(command.ActorInfo);
						Excute();
					});
				}
				else
				{
					m_isLoadingCharacterResource = false;
					AddFormationSceneActor(command.ActorInfo);
					Excute();
				}
				break;
			}
			case ExcuteCommandType.Remove:
				BattleSceneActorManager.Instance.RemoveSceneActor(command.ActorId);
				BattleActorInfoManager.Instance.RemoveBattleActorInfo(command.ActorId);
				Excute();
				break;
			case ExcuteCommandType.Move:
				MoveFormationSceneActor(command.ActorInfo);
				Excute();
				break;
			}
		}
	}

	private void EventOnFormationSceneActorAdd(BattleActorInfo _1)
	{
		if (IsNeedPushCommand2Queue(_1.ActorId))
		{
			CommandInfo item = new CommandInfo(ExcuteCommandType.Add, _1);
			m_commandInfos.Add(item);
			Excute();
		}
	}

	private void EventOnSceneActorRemove(int _1)
	{
		if (IsNeedPushCommand2Queue(_1))
		{
			m_commandInfos.Add(new CommandInfo(ExcuteCommandType.Remove, _1));
			Excute();
		}
	}

	private void EventOnSceneActorMove(BattleActorInfo _1, Grid2D _1)
	{
		if (IsNeedPushCommand2Queue(_1.ActorId))
		{
			_1._0024jtb(_1);
			m_commandInfos.Add(new CommandInfo(ExcuteCommandType.Move, _1));
			Excute();
		}
	}

	private void EventOnSceneActorExchangePos(BattleActorInfo _1, BattleActorInfo _1, Grid2D _1, Grid2D _1)
	{
		if (IsNeedPushCommand2Queue(_1.ActorId))
		{
			_1._0024jtb(_1);
			m_commandInfos.Add(new CommandInfo(ExcuteCommandType.Move, _1));
			_1._0024jtb(_1);
			m_commandInfos.Add(new CommandInfo(ExcuteCommandType.Move, _1));
			Excute();
		}
	}

	private void MoveFormationSceneActor(BattleActorInfo _1)
	{
		SceneActorBase sceneActorBase = BattleSceneActorManager.Instance.AddSceneActor(_1);
		sceneActorBase.SetActorPosition(_1.Location, _1: true);
		Grid2D grid2D = Singleton<BattleManager>.Instance.curBattleState.battleInstance._0024eYC()._0024hnA(_1.Location);
		Vector3 vector = new Vector3(grid2D.m_x - _1.Location.m_x, 0f, grid2D.m_y - _1.Location.m_y);
		sceneActorBase.UpdateActorPhysicalDir(vector, 0, _1: true);
		int efxId = ConfigDataUtils._0024mGb(ConfigableConstId.ConfigableConstId_FormationConstEfxID);
		Singleton<BattleSceneEffectManager>.Instance.PlayEfx(new EfxOptions
		{
			EfxId = efxId,
			ActorId = _1.ActorId,
			Offset = Vector3.zero
		});
	}

	private void AddFormationSceneActor(BattleActorInfo _1)
	{
		bool flag = _1._0024Ttb() == SceneActorType.Character && Singleton<BattleManager>.Instance.curBattleStateType != EBattleStateType.PostCutScene && Singleton<BattleManager>.Instance.curBattleStateType != EBattleStateType.PreCutScene;
		SceneActorBase sceneActorBase = BattleSceneActorManager.Instance.AddSceneActor(_1, flag);
		sceneActorBase.SetActorPosition(_1.Location, _1: true);
		if (_1._0024Ttb() != SceneActorType.FaBaoActor)
		{
			UpdateSceneActorPhysicalDir(sceneActorBase);
			if (Singleton<BattleManager>.Instance.curBattleStateType == EBattleStateType.Prepare)
			{
				int efxId = ConfigDataUtils._0024mGb(ConfigableConstId.ConfigableConstId_FormationConstEfxID);
				Singleton<BattleSceneEffectManager>.Instance.PlayEfx(new EfxOptions
				{
					EfxId = efxId,
					ActorId = _1.ActorId,
					Offset = Vector3.zero
				});
				sceneActorBase.PlayAddFormationVoice();
			}
		}
	}

	private void EventOnFormationFaBaoActorAdd(BattleActorInfo _1)
	{
		if (IsNeedPushCommand2Queue(_1.ActorId))
		{
			CommandInfo item = new CommandInfo(ExcuteCommandType.Add, _1);
			m_commandInfos.Add(item);
			Excute();
		}
	}

	private void EventOnFormationFaBaoActorRemove(BattleActorInfo _1)
	{
		if (IsNeedPushCommand2Queue(_1.ActorId))
		{
			m_commandInfos.Add(new CommandInfo(ExcuteCommandType.Remove, _1.ActorId));
			Excute();
		}
	}

	private bool IsNeedPushCommand2Queue(int _1)
	{
		if (BattleStaticVar.isOnlineBattle && BattleHelper._0024iUb())
		{
			BattleActorInfo actor = BattleActorInfoManager.Instance.GetActor(_1);
			if (actor == null)
			{
				return false;
			}
			if (actor.ControllerId != BattleStaticVar.hostTeamControllerId)
			{
				return false;
			}
		}
		return true;
	}

	private void UpdateSceneActorPhysicalDir(SceneActorBase _1)
	{
		Vector3 vector = Vector3.forward;
		BattleActorInfo actorInfo = _1.BattleActorInfo;
		int actorId = _1.ActorId;
		RepeatedField<BattleSceneActorSetupInfo> charActorSetups = BattleBase._0024eYC().CharActorSetups;
		RepeatedField<BattleSceneFaciliteActorSetupInfo> faciliteActorSetups = BattleBase._0024eYC().FaciliteActorSetups;
		BattleSceneActorSetupInfo battleSceneActorSetupInfo = charActorSetups.Find((BattleSceneActorSetupInfo battleSceneActorSetupInfo2) => battleSceneActorSetupInfo2.ActorId == actorId);
		if (battleSceneActorSetupInfo != null)
		{
			vector = new Vector3(battleSceneActorSetupInfo.DirX - battleSceneActorSetupInfo.X, 0f, battleSceneActorSetupInfo.DirY - battleSceneActorSetupInfo.Y);
		}
		else
		{
			BattleSceneFaciliteActorSetupInfo battleSceneFaciliteActorSetupInfo = faciliteActorSetups.Find((BattleSceneFaciliteActorSetupInfo battleSceneFaciliteActorSetupInfo2) => battleSceneFaciliteActorSetupInfo2.ActorId == actorId);
			if (battleSceneFaciliteActorSetupInfo != null)
			{
				vector = new Vector3(battleSceneFaciliteActorSetupInfo.DirX - battleSceneFaciliteActorSetupInfo.X, 0f, battleSceneFaciliteActorSetupInfo.DirY - battleSceneFaciliteActorSetupInfo.Y);
			}
			else
			{
				ConfActorPose confActorPose = BattleBase._0024eYC().AttackTeamFormationGrids.Find((ConfActorPose confActorPose2) => confActorPose2.X == actorInfo.RawLocation.m_x && confActorPose2.Y == actorInfo.RawLocation.m_y);
				if (confActorPose == null)
				{
					confActorPose = BattleBase._0024eYC().DefendTeamFormationGrids.Find((ConfActorPose confActorPose2) => confActorPose2.X == actorInfo.RawLocation.m_x && confActorPose2.Y == actorInfo.RawLocation.m_y);
				}
				if (confActorPose != null)
				{
					vector = new Vector3(confActorPose.DirX - confActorPose.X, 0f, confActorPose.DirY - confActorPose.Y);
				}
			}
		}
		_1.UpdateActorPhysicalDir(vector, 0, _1: true);
	}
}
