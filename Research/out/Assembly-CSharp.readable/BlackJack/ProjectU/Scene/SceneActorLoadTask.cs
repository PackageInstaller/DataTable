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

		public CommandInfo(ExcuteCommandType p1, BattleActorInfo p2)
		{
			CommandType = p1;
			ActorInfo = p2;
		}

		public CommandInfo(ExcuteCommandType p1, int p2)
		{
			CommandType = p1;
			ActorId = p2;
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
		Singleton<EventManager>.Instance._0024Wob<BattleActorInfo>(EventID.Formation_SceneActorAdd, EventOnFormationSceneActorAdd);
		Singleton<EventManager>.Instance._0024Wob<int>(EventID.Formation_SceneActorRemove, EventOnSceneActorRemove);
		Singleton<EventManager>.Instance._0024xob<BattleActorInfo, Grid2D>(EventID.Formation_SceneActorMove, EventOnSceneActorMove);
		Singleton<EventManager>.Instance._0024yob<BattleActorInfo, BattleActorInfo, Grid2D, Grid2D>(EventID.Formation_SceneActorExchangePos, EventOnSceneActorExchangePos);
		Singleton<EventManager>.Instance._0024Wob<BattleActorInfo>(EventID.Formation_FaBaoActorAdd, EventOnFormationFaBaoActorAdd);
		Singleton<EventManager>.Instance._0024Wob<BattleActorInfo>(EventID.Formation_FaBaoActorRemove, EventOnFormationFaBaoActorRemove);
	}

	protected void UnregisterEvents()
	{
		Singleton<EventManager>.Instance._0024zob<BattleActorInfo>(EventID.Formation_SceneActorAdd, EventOnFormationSceneActorAdd);
		Singleton<EventManager>.Instance._0024zob<int>(EventID.Formation_SceneActorRemove, EventOnSceneActorRemove);
		Singleton<EventManager>.Instance._0024Zob<BattleActorInfo, Grid2D>(EventID.Formation_SceneActorMove, EventOnSceneActorMove);
		Singleton<EventManager>.Instance._0024AOb<BattleActorInfo, BattleActorInfo, Grid2D, Grid2D>(EventID.Formation_SceneActorExchangePos, EventOnSceneActorExchangePos);
		Singleton<EventManager>.Instance._0024zob<BattleActorInfo>(EventID.Formation_FaBaoActorAdd, EventOnFormationFaBaoActorAdd);
		Singleton<EventManager>.Instance._0024zob<BattleActorInfo>(EventID.Formation_FaBaoActorRemove, EventOnFormationFaBaoActorRemove);
	}

	private void Excute()
	{
		if (m_isLoadingCharacterResource)
		{
			return;
		}
		if (m_commandInfos.Count == 0)
		{
			Singleton<EventManager>.Instance._0024bOb(EventID.Formation_SceneActorLoadEnd);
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
				int p = command.ActorInfo.BattleActor._0024NjC();
				int characterShowId = command.ActorInfo.CharacterShowId;
				LoaderCombatCharacter p2 = new LoaderCombatCharacter(characterId, p, characterShowId);
				if (Singleton<LoaderManager>.Instance.AddLoader(p2))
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

	private void EventOnFormationSceneActorAdd(BattleActorInfo p1)
	{
		if (IsNeedPushCommand2Queue(p1.ActorId))
		{
			CommandInfo item = new CommandInfo(ExcuteCommandType.Add, p1);
			m_commandInfos.Add(item);
			Excute();
		}
	}

	private void EventOnSceneActorRemove(int p1)
	{
		if (IsNeedPushCommand2Queue(p1))
		{
			m_commandInfos.Add(new CommandInfo(ExcuteCommandType.Remove, p1));
			Excute();
		}
	}

	private void EventOnSceneActorMove(BattleActorInfo p1, Grid2D p2)
	{
		if (IsNeedPushCommand2Queue(p1.ActorId))
		{
			p1._0024vTb(p2);
			m_commandInfos.Add(new CommandInfo(ExcuteCommandType.Move, p1));
			Excute();
		}
	}

	private void EventOnSceneActorExchangePos(BattleActorInfo p1, BattleActorInfo p2, Grid2D p3, Grid2D p4)
	{
		if (IsNeedPushCommand2Queue(p1.ActorId))
		{
			p1._0024vTb(p4);
			m_commandInfos.Add(new CommandInfo(ExcuteCommandType.Move, p1));
			p2._0024vTb(p3);
			m_commandInfos.Add(new CommandInfo(ExcuteCommandType.Move, p2));
			Excute();
		}
	}

	private void MoveFormationSceneActor(BattleActorInfo p1)
	{
		SceneActorBase sceneActorBase = BattleSceneActorManager.Instance.AddSceneActor(p1);
		sceneActorBase.SetActorPosition(p1.Location, p2: true);
		Grid2D grid2D = Singleton<BattleManager>.Instance.curBattleState.battleInstance._0024ied()._0024BNA(p1.Location);
		Vector3 p2 = new Vector3(grid2D.m_x - p1.Location.m_x, 0f, grid2D.m_y - p1.Location.m_y);
		sceneActorBase.UpdateActorPhysicalDir(p2, 0, p3: true);
		int efxId = ConfigDataUtils._0024Uhb(ConfigableConstId.ConfigableConstId_FormationConstEfxID);
		Singleton<BattleSceneEffectManager>.Instance.PlayEfx(new EfxOptions
		{
			EfxId = efxId,
			ActorId = p1.ActorId,
			Offset = Vector3.zero
		});
	}

	private void AddFormationSceneActor(BattleActorInfo p1)
	{
		bool p2 = p1._0024Fub() == SceneActorType.Character && Singleton<BattleManager>.Instance.curBattleStateType != EBattleStateType.PostCutScene && Singleton<BattleManager>.Instance.curBattleStateType != EBattleStateType.PreCutScene;
		SceneActorBase sceneActorBase = BattleSceneActorManager.Instance.AddSceneActor(p1, p2);
		sceneActorBase.SetActorPosition(p1.Location, p2: true);
		if (p1._0024Fub() != SceneActorType.FaBaoActor)
		{
			UpdateSceneActorPhysicalDir(sceneActorBase);
			if (Singleton<BattleManager>.Instance.curBattleStateType == EBattleStateType.Prepare)
			{
				int efxId = ConfigDataUtils._0024Uhb(ConfigableConstId.ConfigableConstId_FormationConstEfxID);
				Singleton<BattleSceneEffectManager>.Instance.PlayEfx(new EfxOptions
				{
					EfxId = efxId,
					ActorId = p1.ActorId,
					Offset = Vector3.zero
				});
				sceneActorBase.PlayAddFormationVoice();
			}
		}
	}

	private void EventOnFormationFaBaoActorAdd(BattleActorInfo p1)
	{
		if (IsNeedPushCommand2Queue(p1.ActorId))
		{
			CommandInfo item = new CommandInfo(ExcuteCommandType.Add, p1);
			m_commandInfos.Add(item);
			Excute();
		}
	}

	private void EventOnFormationFaBaoActorRemove(BattleActorInfo p1)
	{
		if (IsNeedPushCommand2Queue(p1.ActorId))
		{
			m_commandInfos.Add(new CommandInfo(ExcuteCommandType.Remove, p1.ActorId));
			Excute();
		}
	}

	private bool IsNeedPushCommand2Queue(int p1)
	{
		if (BattleStaticVar.isOnlineBattle && BattleHelper._0024uvb())
		{
			BattleActorInfo actor = BattleActorInfoManager.Instance.GetActor(p1);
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

	private void UpdateSceneActorPhysicalDir(SceneActorBase p1)
	{
		Vector3 p2 = Vector3.forward;
		BattleActorInfo actorInfo = p1.BattleActorInfo;
		int actorId = p1.ActorId;
		RepeatedField<BattleSceneActorSetupInfo> charActorSetups = BattleBase._0024ied().CharActorSetups;
		RepeatedField<BattleSceneFaciliteActorSetupInfo> faciliteActorSetups = BattleBase._0024ied().FaciliteActorSetups;
		BattleSceneActorSetupInfo battleSceneActorSetupInfo = charActorSetups.Find((BattleSceneActorSetupInfo battleSceneActorSetupInfo2) => battleSceneActorSetupInfo2.ActorId == actorId);
		if (battleSceneActorSetupInfo != null)
		{
			p2 = new Vector3(battleSceneActorSetupInfo.DirX - battleSceneActorSetupInfo.X, 0f, battleSceneActorSetupInfo.DirY - battleSceneActorSetupInfo.Y);
		}
		else
		{
			BattleSceneFaciliteActorSetupInfo battleSceneFaciliteActorSetupInfo = faciliteActorSetups.Find((BattleSceneFaciliteActorSetupInfo battleSceneFaciliteActorSetupInfo2) => battleSceneFaciliteActorSetupInfo2.ActorId == actorId);
			if (battleSceneFaciliteActorSetupInfo != null)
			{
				p2 = new Vector3(battleSceneFaciliteActorSetupInfo.DirX - battleSceneFaciliteActorSetupInfo.X, 0f, battleSceneFaciliteActorSetupInfo.DirY - battleSceneFaciliteActorSetupInfo.Y);
			}
			else
			{
				ConfActorPose confActorPose = BattleBase._0024ied().AttackTeamFormationGrids.Find((ConfActorPose confActorPose2) => confActorPose2.X == actorInfo.RawLocation.m_x && confActorPose2.Y == actorInfo.RawLocation.m_y);
				if (confActorPose == null)
				{
					confActorPose = BattleBase._0024ied().DefendTeamFormationGrids.Find((ConfActorPose confActorPose2) => confActorPose2.X == actorInfo.RawLocation.m_x && confActorPose2.Y == actorInfo.RawLocation.m_y);
				}
				if (confActorPose != null)
				{
					p2 = new Vector3(confActorPose.DirX - confActorPose.X, 0f, confActorPose.DirY - confActorPose.Y);
				}
			}
		}
		p1.UpdateActorPhysicalDir(p2, 0, p3: true);
	}
}
