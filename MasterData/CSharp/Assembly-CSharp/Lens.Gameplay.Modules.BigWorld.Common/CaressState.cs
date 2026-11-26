using System.Collections.Generic;
using Azur.Gameplay.Table;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CommonKiBo;
using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.Common;

public class CaressState : BaseState
{
	private const float m_angleInterval = 15f;

	private bool m_Registered;

	private bool m_BeforeRegistered;

	private bool m_Lock;

	private bool m_ShowTips;

	private int m_CaressPosIndex;

	private Vector3 m_TargetPos;

	private Dictionary<EPlayerInputType, int> m_InputIgnores = new Dictionary<EPlayerInputType, int>();

	private EntityHandle m_Kibo;

	private int m_pathID;

	private float m_heightThreshold;

	private int m_angleIndex;

	private int m_MaxAngleIndex;

	private EntityHandle m_Hero => m_entity;

	public override void Initialize(EntityHandle entity)
	{
		base.Initialize(entity);
		SmartTriggerManager.RegisterEventTrigger(ETriggerType.HeroStartCaress, OnStartCaress);
	}

	public override void OnLateUpdate()
	{
		base.OnLateUpdate();
		if (m_Kibo.entity == null)
		{
			m_Hero.GetEntity<HeroEntity>().data.animator.CrossFade("Idle");
			return;
		}
		PetEntity entity = m_Kibo.GetEntity<PetEntity>();
		if (entity != null && !entity.data.IsPresent())
		{
			m_Hero.GetEntity<HeroEntity>().data.animator.CrossFade("Idle");
		}
		else if (!(m_Kibo.GetEntity<AliveEntity>().state.currentState is MoveToPointState) && !(m_Kibo.GetEntity<AliveEntity>().state.currentState is Lens.Gameplay.Modules.BigWorld.CommonKiBo.CaressState))
		{
			m_Hero.GetEntity<HeroEntity>().data.animator.CrossFade("Idle");
		}
	}

	public override void OnFixedUpdate()
	{
	}

	public override bool CanLeave(long toStateId)
	{
		return true;
	}

	public override bool CanEnter(long stateId)
	{
		return true;
	}

	public override void Leave(long toStateId)
	{
		m_Hero.GetEntity<HeroEntity>().handler.onStartPlayCaressAnimation.Remove(OnStartPlayCaressAnimation);
		m_Hero.GetEntity<HeroEntity>().data.animator.stateNotify.Remove(OnStateNotify);
		AliveEntity entity = m_Kibo.GetEntity<AliveEntity>();
		if (entity != null)
		{
			entity.data.animator.SetBool(AnimParamHash.Fondle, value: false);
			if (entity.state.currentState is MoveToPointState)
			{
				entity.state.ChangeState(EFsmStateType.Idle);
			}
		}
		UnlockInput();
		UnregisterInput();
		if (!Macro.IsBattleSimulator)
		{
			AzurWorld.HomeMgr.CaressModule.EndCaress();
		}
	}

	public override void OnReset()
	{
		base.OnReset();
		UnlockInput();
		UnregisterInput();
		m_InputIgnores.Clear();
		InputManager.RemoveAxisListener(InputManager.EInputAxisType.EMainMoveMent, OnMainMoveMent);
		SmartTriggerManager.UnregisterEventTrigger(ETriggerType.HeroStartCaress, OnStartCaress);
		NavMeshManager.StopFind(m_pathID);
		if (!Macro.IsBattleSimulator && AzurWorld.HomeMgr.CaressModule.IsInCaressing())
		{
			AzurWorld.HomeMgr.CaressModule.EndCaress();
		}
	}

	protected override void EnterDefaultPose()
	{
		UnregisterBeforeInput();
		if (!Macro.IsBattleSimulator)
		{
			AzurWorld.HomeMgr.CaressModule.StartCaress(m_Hero, m_Kibo);
		}
		m_Hero.GetEntity<HeroEntity>().data.animator.CrossFade("CaressStartStand");
		m_Hero.GetEntity<HeroEntity>().data.animator.SetInteger(AnimParamHash.CaressPosIndex, m_CaressPosIndex);
		m_Hero.GetEntity<HeroEntity>().data.animator.SetInteger(AnimParamHash.CaressIndex, 0);
		m_Hero.GetEntity<HeroEntity>().handler.onStartPlayCaressAnimation.Add(OnStartPlayCaressAnimation);
		Vector3 vector = m_TargetPos - m_Hero.GetEntity<HeroEntity>().LogicPosition;
		vector = Vector3.ProjectOnPlane(vector, Vector3.up);
		m_Hero.GetEntity<HeroEntity>().SetRotation(Quaternion.LookRotation(vector));
		m_Hero.GetEntity<HeroEntity>().data.animator.stateNotify.Add(OnStateNotify);
		using (StartMoveToPointParams startMoveToPointParams = ClassManager.Get<StartMoveToPointParams>())
		{
			startMoveToPointParams.Position = m_TargetPos;
			startMoveToPointParams.KiboID = m_Kibo.GetEntity<AliveEntity>().data.entityId;
			startMoveToPointParams.HeroID = m_Hero.GetEntity<HeroEntity>().data.entityId;
			SmartTriggerManager.Trigger(ETriggerType.StartMoveToPoint, startMoveToPointParams);
		}
		InputManager.AddAxisListener(InputManager.EInputAxisType.EMainMoveMent, OnMainMoveMent);
	}

	private void OnStartCaress(BaseTriggerParams obj)
	{
		if (!(obj is StartCaressTriggerParams startCaressTriggerParams) || m_Hero.GetEntity<HeroEntity>() == null || m_Hero.GetEntity<HeroEntity>().data.entityId != startCaressTriggerParams.HeroID)
		{
			return;
		}
		EntityHandle aliveEntity = EntityManager.GetAliveEntity(startCaressTriggerParams.KiboID);
		if (!aliveEntity.IsValid())
		{
			return;
		}
		m_heightThreshold = (float)TDGameTable.QueryInt(ConstType.PET_FONDLE_HEIGHT_DIFFERENCE) / 10000f;
		m_Kibo = aliveEntity;
		int result = 0;
		if (m_Kibo.GetEntity<AliveEntity>().data is HomePetData homePetData)
		{
			result = homePetData.createHomePetData.wearPetSkinId;
		}
		else if (m_Kibo.GetEntity<AliveEntity>().data is PetData { createPetData: var createPetData })
		{
			result = createPetData.GetWearSkinId();
		}
		if (result > 0)
		{
			string unitSuffix = TDBaseTable<TDPetSkinTable, TDPetSkin, int>.GetData(result).unitSuffix;
			if (unitSuffix != null && unitSuffix.Length > 1)
			{
				int.TryParse(unitSuffix.Substring(1), out result);
			}
		}
		Dictionary<int, (int, int, float)> fondleAnimParamSkinKey = m_Kibo.GetEntity<AliveEntity>().data.unitConfig.GetFondleAnimParamSkinKey();
		(int, int, float) tuple = default;
		if (fondleAnimParamSkinKey.ContainsKey(result))
		{
			tuple.Item1 = fondleAnimParamSkinKey.get_Item(result).Item1;
			tuple.Item2 = fondleAnimParamSkinKey.get_Item(result).Item2;
			tuple.Item3 = fondleAnimParamSkinKey.get_Item(result).Item3;
			m_ShowTips = false;
		}
		else
		{
			tuple = (0, 1, 1f);
			m_ShowTips = true;
		}
		Dictionary<int, (int, int, float)> fondleAnimParamAnimKey = m_Hero.GetEntity<HeroEntity>().data.unitConfig.GetFondleAnimParamAnimKey();
		(int, int, float) tuple2 = ((!fondleAnimParamAnimKey.ContainsKey(tuple.Item2)) ? (0, 1, 0.5f) : fondleAnimParamAnimKey.get_Item(tuple.Item2));
		m_CaressPosIndex = tuple.Item2;
		m_TargetPos = (m_Kibo.GetEntity<AliveEntity>().LogicPosition - m_Hero.GetEntity<HeroEntity>().LogicPosition).normalized * (tuple2.Item3 + tuple.Item3) + m_Hero.GetEntity<HeroEntity>().LogicPosition;
		m_angleIndex = 0;
		m_MaxAngleIndex = (int)((float)TDGameTable.QueryInt(ConstType.PET_FONDLE_DIRECTION_ANGLE) / 15f);
		NavMeshManager.StopFind(m_pathID);
		RegisterBeforeInput();
		TryFindRight();
	}

	private void TryFindRight()
	{
		if (m_angleIndex == m_MaxAngleIndex || m_Kibo.entity == null)
		{
			WorldAdapter.ShowFlyMsg("notice_cannot_fondle", isWordsKey: true, null, 2f);
			return;
		}
		float degrees = 15f * (float)m_angleIndex;
		Vector3 selfPos = m_Hero.GetEntity<HeroEntity>().LogicPosition;
		Vector3 targetPos = GetRotatedPosition(m_TargetPos, selfPos, degrees);
		m_pathID = NavMeshManager.CalculatePath(m_Kibo.GetEntity<AliveEntity>().LogicPosition, targetPos, (List<Vector3> list) =>
		{
			Vector3 vector = list.get_Item(list.Count - 1);
			if (Mathf.Abs(vector.y - targetPos.y) > m_heightThreshold || GetHorizontalDistanceOptimized(vector, targetPos) > 0.1f || ExistObstacle(selfPos, vector))
			{
				TryFindLeft();
			}
			else
			{
				m_TargetPos = targetPos;
				m_Hero.GetEntity<HeroEntity>().state.SetTrigger(m_Hero.GetEntity<HeroEntity>().state.globalData.Caress);
			}
		}, TryFindLeft, 0f, 1f, PathFinder.GraphType.World, PathFinder.ETagFlag.Ground, optimizedPath: false);
	}

	private void TryFindLeft()
	{
		if (m_angleIndex == m_MaxAngleIndex || m_Kibo.entity == null)
		{
			WorldAdapter.ShowFlyMsg("notice_cannot_fondle", isWordsKey: true, null, 2f);
			return;
		}
		float degrees = -15f * (float)m_angleIndex;
		Vector3 selfPos = m_Hero.GetEntity<HeroEntity>().LogicPosition;
		Vector3 targetPos = GetRotatedPosition(m_TargetPos, selfPos, degrees);
		m_pathID = NavMeshManager.CalculatePath(m_Kibo.GetEntity<AliveEntity>().LogicPosition, targetPos, (List<Vector3> list) =>
		{
			Vector3 pointA = list.get_Item(list.Count - 1);
			if (Mathf.Abs(pointA.y - targetPos.y) > m_heightThreshold || GetHorizontalDistanceOptimized(pointA, targetPos) > 0.1f || ExistObstacle(selfPos, targetPos))
			{
				m_angleIndex++;
				TryFindRight();
			}
			else
			{
				m_TargetPos = targetPos;
				m_Hero.GetEntity<HeroEntity>().state.SetTrigger(m_Hero.GetEntity<HeroEntity>().state.globalData.Caress);
			}
		}, () =>
		{
			m_angleIndex++;
			TryFindRight();
		}, 0f, 1f, PathFinder.GraphType.World, PathFinder.ETagFlag.Ground, optimizedPath: false);
	}

	private Vector3 GetRotatedPosition(Vector3 pointA, Vector3 pointB, float degrees)
	{
		Vector3 vector = pointA - pointB;
		Vector3 vector2 = Quaternion.Euler(0f, degrees, 0f) * vector;
		return pointB + vector2;
	}

	private float GetHorizontalDistanceOptimized(Vector3 pointA, Vector3 pointB)
	{
		float num = pointB.x - pointA.x;
		float num2 = pointB.z - pointA.z;
		return Mathf.Sqrt(num * num + num2 * num2);
	}

	private bool ExistObstacle(Vector3 pointA, Vector3 pointB)
	{
		int num = -1;
		num &= -129;
		num &= 0x7FFFFFFF;
		num &= -67108865;
		RaycastHit hitInfo;
		return Physics.Linecast(pointA, pointB, out hitInfo, num, QueryTriggerInteraction.Ignore);
	}

	private void OnMainMoveMent(Vector2 axis)
	{
		if (m_Hero != null && m_Hero.entity != null && m_Kibo != null && m_Kibo.entity != null)
		{
			switch (m_Hero.GetEntity<HeroEntity>().data.animator.GetCurrentStateName(0))
			{
			case "CaressStartStand":
				UnregisterInput();
				m_Hero.GetEntity<HeroEntity>().data.animator.CrossFade("Run");
				break;
			case "Fondle_High_Start":
			case "Fondle_High_Loop":
			case "Fondle_Low_Start":
			case "Fondle_Low_Loop":
				UnregisterInput();
				m_Hero.GetEntity<HeroEntity>().data.animator.SetInteger(AnimParamHash.CaressIndex, 2);
				m_Kibo.GetEntity<AliveEntity>().data.animator.SetBool(AnimParamHash.Fondle, value: false);
				break;
			}
		}
	}

	private void OnMainAttack(bool ispress)
	{
		if (ispress)
		{
			switch (m_Hero.GetEntity<HeroEntity>().data.animator.GetCurrentStateName(0))
			{
			case "Fondle_High_Start":
			case "Fondle_High_Loop":
			case "Fondle_Low_Start":
			case "Fondle_Low_Loop":
				UnregisterInput();
				m_Hero.GetEntity<HeroEntity>().data.animator.SetInteger(AnimParamHash.CaressIndex, 2);
				m_Kibo.GetEntity<AliveEntity>().data.animator.SetBool(AnimParamHash.Fondle, value: false);
				break;
			}
		}
	}

	private void BeforeMainMoveMent(Vector2 axis)
	{
		NavMeshManager.StopFind(m_pathID);
	}

	private void BeforeMainAttack(bool ispress)
	{
		if (ispress)
		{
			NavMeshManager.StopFind(m_pathID);
		}
	}

	private void LockInput()
	{
	}

	private void UnlockInput()
	{
	}

	private void RegisterInput()
	{
		if (!m_Registered)
		{
			m_Registered = true;
			InputManager.AddKeyListener(EInputKeyType.EMainAttack, OnMainAttack);
			InputManager.AddKeyListener(EInputKeyType.EMainJump, OnMainAttack);
			InputManager.AddKeyListener(EInputKeyType.EMainEvade, OnMainAttack);
			InputManager.AddKeyListener(EInputKeyType.EMainSkill, OnMainAttack);
			InputManager.AddKeyListener(EInputKeyType.EMainPetSkill, OnMainAttack);
			InputManager.AddKeyListener(EInputKeyType.EMainPetSkillWithoutBattle, OnMainAttack);
			InputManager.AddKeyListener(EInputKeyType.EMainUltimateSkill, OnMainAttack);
			InputManager.AddKeyListener(EInputKeyType.EMainCountermeasures, OnMainAttack);
			InputManager.AddAxisListener(InputManager.EInputAxisType.EMainMoveMent, OnMainMoveMent);
		}
	}

	private void UnregisterInput()
	{
		if (m_Registered)
		{
			m_Registered = false;
			InputManager.RemoveKeyListener(EInputKeyType.EMainAttack, OnMainAttack);
			InputManager.RemoveKeyListener(EInputKeyType.EMainJump, OnMainAttack);
			InputManager.RemoveKeyListener(EInputKeyType.EMainEvade, OnMainAttack);
			InputManager.RemoveKeyListener(EInputKeyType.EMainSkill, OnMainAttack);
			InputManager.RemoveKeyListener(EInputKeyType.EMainPetSkill, OnMainAttack);
			InputManager.RemoveKeyListener(EInputKeyType.EMainPetSkillWithoutBattle, OnMainAttack);
			InputManager.RemoveKeyListener(EInputKeyType.EMainUltimateSkill, OnMainAttack);
			InputManager.RemoveKeyListener(EInputKeyType.EMainCountermeasures, OnMainAttack);
			InputManager.RemoveAxisListener(InputManager.EInputAxisType.EMainMoveMent, OnMainMoveMent);
		}
	}

	private void RegisterBeforeInput()
	{
		if (!m_BeforeRegistered)
		{
			m_BeforeRegistered = true;
			InputManager.AddKeyListener(EInputKeyType.EMainAttack, BeforeMainAttack);
			InputManager.AddKeyListener(EInputKeyType.EMainJump, BeforeMainAttack);
			InputManager.AddKeyListener(EInputKeyType.EMainEvade, BeforeMainAttack);
			InputManager.AddKeyListener(EInputKeyType.EMainSkill, BeforeMainAttack);
			InputManager.AddKeyListener(EInputKeyType.EMainPetSkill, BeforeMainAttack);
			InputManager.AddKeyListener(EInputKeyType.EMainPetSkillWithoutBattle, BeforeMainAttack);
			InputManager.AddKeyListener(EInputKeyType.EMainUltimateSkill, BeforeMainAttack);
			InputManager.AddKeyListener(EInputKeyType.EMainCountermeasures, BeforeMainAttack);
			InputManager.AddAxisListener(InputManager.EInputAxisType.EMainMoveMent, BeforeMainMoveMent);
		}
	}

	private void UnregisterBeforeInput()
	{
		if (m_BeforeRegistered)
		{
			m_BeforeRegistered = false;
			InputManager.RemoveKeyListener(EInputKeyType.EMainAttack, BeforeMainAttack);
			InputManager.RemoveKeyListener(EInputKeyType.EMainJump, BeforeMainAttack);
			InputManager.RemoveKeyListener(EInputKeyType.EMainEvade, BeforeMainAttack);
			InputManager.RemoveKeyListener(EInputKeyType.EMainSkill, BeforeMainAttack);
			InputManager.RemoveKeyListener(EInputKeyType.EMainPetSkill, BeforeMainAttack);
			InputManager.RemoveKeyListener(EInputKeyType.EMainPetSkillWithoutBattle, BeforeMainAttack);
			InputManager.RemoveKeyListener(EInputKeyType.EMainUltimateSkill, BeforeMainAttack);
			InputManager.RemoveKeyListener(EInputKeyType.EMainCountermeasures, BeforeMainAttack);
			InputManager.RemoveAxisListener(InputManager.EInputAxisType.EMainMoveMent, BeforeMainMoveMent);
		}
	}

	private void OnStateNotify(int arg1, StateNotifyType arg2, string arg3)
	{
		if (arg1 == 0 && arg2 == StateNotifyType.Enter && (arg3 == "Fondle_High_End" || arg3 == "Fondle_Low_End"))
		{
			m_Kibo.GetEntity<AliveEntity>()?.data.animator.SetBool(AnimParamHash.Fondle, value: false);
		}
	}

	private void OnStartPlayCaressAnimation()
	{
		if (m_ShowTips)
		{
			WorldAdapter.ShowFlyMsg("notice_no_fondle_action", isWordsKey: true, null, 2f);
		}
		m_Hero.GetEntity<HeroEntity>().data.animator.SetInteger(AnimParamHash.CaressIndex, 1);
		InputManager.RemoveAxisListener(InputManager.EInputAxisType.EMainMoveMent, OnMainMoveMent);
		LockInput();
		RegisterInput();
	}
}
