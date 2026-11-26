using System;
using System.Collections.Generic;
using Azur.Gameplay.World.Service;
using Lens.Gameplay.Modules.BigWorld.CanvasNodes;
using Lens.Gameplay.Modules.BigWorld.Config;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class AIProperty : BaseProperty
{
	public enum AIParam
	{
		A,
		B,
		C,
		D,
		E,
		F,
		G,
		H,
		I,
		J,
		K,
		L,
		M,
		N,
		O,
		P,
		Q,
		R,
		S,
		T,
		U,
		V,
		W,
		X,
		Y,
		Z
	}

	private int behaviorTreeTargetEntityId;

	public MyDictionary<int, int> treeParams { get; private set; } = new MyDictionary<int, int>(1);

	[Obsolete("废弃")]
	public EntityHandle targetEntity { get; private set; }

	[Obsolete("废弃")]
	public EntityHandle savedEntity { get; private set; }

	[Obsolete("废弃")]
	public Vector3 targetPosition { get; private set; }

	public MyFloat timerStart { get; private set; }

	public int lastSkillID { get; private set; } = -1;

	public bool isUltTriggered { get; private set; }

	public bool hasAttackToken { get; private set; }

	public MyFloat confrontDistance { get; private set; }

	public int attackingSkillID { get; private set; }

	public EntityHandle moveTargetEntity { get; private set; }

	public float counterActionValue { get; private set; }

	public float counterActionThreshold { get; private set; }

	public int aiCAValueKeepDuration { get; private set; }

	public Dictionary<ulong, float> threatTargetsDic { get; set; } = new Dictionary<ulong, float>();

	public bool isThreatDisabled { get; private set; }

	public bool isAlertDisabled { get; private set; }

	public Dictionary<ulong, double> threatAttackTimeDic { get; set; } = new Dictionary<ulong, double>();

	public bool isPlayingCommondAction { get; set; }

	public bool isOpenNavmeshCut { get; set; }

	public bool isAiRunInService { get; set; }

	public EntityHandle behaviorTreeTarget
	{
		get
		{
			if (behaviorTreeTargetEntityId == 0)
			{
				return null;
			}
			return EntityManager.GetAliveEntity(behaviorTreeTargetEntityId);
		}
		private set
		{
			behaviorTreeTargetEntityId = value.entity.data.entityId;
		}
	}

	public EEntityElementalType lockElementalType { get; private set; }

	public bool onlyLockSelect { get; private set; }

	public int lockBattlePropertyType { get; private set; }

	public EBattlePropertyPriority lockBattlePropertyPriority { get; private set; }

	public EPetType lockKiBoType { get; private set; }

	public bool openElementChangeLock { get; private set; }

	public bool isFloatGunAfterPetUltimateFlash { get; private set; }

	public Vector3 LandPos { get; set; } = Vector3.zero;

	public bool IsOrientateCorrect { get; set; } = true;

	public CheckEntityIsChangeMoveType.MoveTypeTransition LandType { get; set; }

	public void SetAiCAValueKeepDuration(int aiCAValueKeepDuration)
	{
		this.aiCAValueKeepDuration = aiCAValueKeepDuration;
	}

	public void SetFloatGunAfterPetUltimateFlash(bool isFlash)
	{
		isFloatGunAfterPetUltimateFlash = isFlash;
	}

	public void SetLockElementalType(EEntityElementalType lockElementalType)
	{
		this.lockElementalType = lockElementalType;
	}

	public void SetOnlyLockSelect(bool onlyLockSelect)
	{
		this.onlyLockSelect = onlyLockSelect;
	}

	public void SetLockBattlePropertyType(int lockBattlePropertyType)
	{
		this.lockBattlePropertyType = lockBattlePropertyType;
	}

	public void SetLockBattlePropertyPriority(EBattlePropertyPriority lockBattlePropertyPriority)
	{
		this.lockBattlePropertyPriority = lockBattlePropertyPriority;
	}

	public void SetLockPetType(EPetType lockKiBoType)
	{
		this.lockKiBoType = lockKiBoType;
	}

	public void SetThreatDisabled(bool disabled)
	{
		isThreatDisabled = disabled;
	}

	public void SetAlertDisabled(bool disabled)
	{
		isAlertDisabled = disabled;
	}

	public void SetOpenElementChangeLock(bool openElementChangeLock)
	{
		this.openElementChangeLock = openElementChangeLock;
	}

	public void SetBehaviorTreeTarget(EntityHandle entity)
	{
		behaviorTreeTarget = entity;
	}

	public void SetCounterActionThreshold(float counterActionThreshold)
	{
		this.counterActionThreshold = Mathf.Max(0f, counterActionThreshold);
	}

	public void SetCounterActionValue(float counterAttackValue)
	{
		counterActionValue = counterAttackValue;
	}

	public void AddCounterActionValue(float value)
	{
		SetCounterActionValue(counterActionValue + value);
	}

	public void InitAITargetList(EntitySyncThreatDataBlock block)
	{
		threatTargetsDic.Clear();
		threatAttackTimeDic.Clear();
		foreach (EntityThreatInfo value in block.threatInfos.Values)
		{
			threatTargetsDic.Add(value.uuid, value.threatValue);
			threatAttackTimeDic.Add(value.uuid, value.attackTimeValue);
		}
	}

	public void SetIsUltTriggered(bool _isUltTriggered)
	{
		isUltTriggered = _isUltTriggered;
	}

	public void SetHasAttackToken(bool v)
	{
		hasAttackToken = v;
	}

	public void SetConfrontDistance(MyFloat _confrontDistance)
	{
		confrontDistance = _confrontDistance;
	}

	public void SetAttackingSkillID(int _attackingSkillID)
	{
		attackingSkillID = _attackingSkillID;
	}

	public void SetMoveTargetEntity(EntityHandle _moveTargetEntity)
	{
		moveTargetEntity = _moveTargetEntity;
	}

	public void SetSavedEntity(EntityHandle entity)
	{
		savedEntity = entity;
	}

	public void SetLastSkillID(int id)
	{
		lastSkillID = id;
	}

	public void SetTargetEntity(EntityHandle entity)
	{
		targetEntity = entity;
	}

	public void SetTargetPosition(MyVector3 v)
	{
		targetPosition = v;
	}

	public void SetTimerStartPosition(MyFloat time)
	{
		timerStart = time;
	}

	public override void OnReset()
	{
		base.OnReset();
		treeParams.Clear();
		targetEntity = null;
		savedEntity = null;
		targetPosition = MyVector3.zero;
		timerStart = MyFloat.Zero;
		lastSkillID = -1;
		isUltTriggered = false;
		hasAttackToken = false;
		attackingSkillID = -1;
		confrontDistance = MyFloat.Zero;
		moveTargetEntity = null;
		counterActionValue = 0f;
		counterActionThreshold = 0f;
		LandPos = Vector3.zero;
		LandType = CheckEntityIsChangeMoveType.MoveTypeTransition.None;
		IsOrientateCorrect = true;
		threatTargetsDic.Clear();
		threatAttackTimeDic.Clear();
		behaviorTreeTargetEntityId = 0;
		aiCAValueKeepDuration = 0;
		isPlayingCommondAction = false;
		isOpenNavmeshCut = false;
		isThreatDisabled = false;
		isAlertDisabled = false;
		isAiRunInService = false;
		lockElementalType = (EEntityElementalType)0;
		onlyLockSelect = false;
		lockBattlePropertyType = 0;
		lockBattlePropertyPriority = EBattlePropertyPriority.Min;
		lockKiBoType = (EPetType)0;
		openElementChangeLock = false;
		isFloatGunAfterPetUltimateFlash = false;
	}
}
