using System;
using System.Collections.Generic;
using Azur.Core.MMap;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.Config.Bullet;

[Serializable]
public class BulletActionObject
{
	[Serializable]
	public class ActionPetCatchParameter
	{
	}

	[Serializable]
	public class ActionModifyCustomVariable
	{
		[Serializable]
		[AzurConfigTargetTypeName("ConfigCustomVariable_ActionModifyCustomVariable")]
		public struct CustomVariable
		{
			public enum EModifyType
			{
				Cover,
				Overlying
			}

			public int variableKey;

			public float variableValue;

			public EModifyType modifyType;
		}

		public List<CustomVariable> customVariables;
	}

	[Serializable]
	public class ActionElementParameter
	{
		[Serializable]
		public class ElementInfo
		{
			public int elementId;
		}

		public List<ElementInfo> elementInfos;

		public bool useSelfSource;
	}

	[Serializable]
	public class ActionChangeMoveParameter
	{
		public EBulletMoveType bulletMoveType;

		public BulletAdGroundParameter bulletAdGroundParameter;

		public bool followMainControl;

		public float speed;

		public EBulletSpeedType speedType;

		public float parabolaHeight = 5f;

		public float minParabolaHeight;

		public AnimationCurve speedCurve = AnimationCurve.Linear(0f, 0f, 1f, 1f);

		public float angularSpeed;

		public AnimationCurve angularSpeedCurve = AnimationCurve.Linear(0f, 0f, 1f, 1f);

		public EBulletSpeedType angularSpeedType;

		public Vector3 rotationAxis;

		public EBulletTargetType bulletTargetType;

		public bool refreshCustomTarget;

		public BulletTargetCustomInfo bulletTargetCustomInfo;

		public BulletConfig.SurroundInfo surroundInfo;

		public BulletConfig.FollowInfo followInfo;

		public float g;

		public float startRotateSpeed = 180f;

		public float rotateAcceleratedSpeed = 180f;

		public float captureDistance = 1f;

		public bool horizontal;

		public Vector3 targetOffset;

		public BulletConfig.EBulletTransformTargetType bulletTransformTargetType;

		public Vector3 targetEur;

		public float maxTransformDistance = -1f;

		public float decoyTargetDistance = -1f;

		public Vector3 shooterOffset = new Vector3(0f, 1.5f, 50f);

		public BulletConfig.EBulletRotateTargetType bulletRotateTargetType;

		public bool baseShooter;

		public bool forceToDecoyTarget;
	}

	[Serializable]
	public class ActionSummonBulletParameter
	{
		public List<BulletShootDataConfig> bulletShootDataConfigs;

		public int damageEffectId;
	}

	[Serializable]
	public class ActionRemoveBulletParameter
	{
		public int delay = 2000;

		public bool disableDeadEffect;
	}

	[Serializable]
	public class ActionGetBulletParameter
	{
		public float radius = 3f;
	}

	[Serializable]
	public class ActionPlayEffect
	{
		public string effectMediaPackName;

		public string effectAudioPackName;

		public Vector3 offset;

		public Vector3 dir;

		public EEffectBindType effectBindType;

		public bool noRemoveWithEntity;

		public int audioRemoveDelay;

		public int duration;

		public Vector3 effectScaleOfRoot = Vector3.one;

		public bool freezeEffectRotX;

		public bool freezeEffectRotY;

		public bool freezeEffectRotZ;

		public bool onGround;

		public float playSpeedRatio;
	}

	[Serializable]
	public class ActionReflexBulletParameter
	{
		public enum ReflexDir
		{
			Normal,
			IncidenceAngle,
			WorldUp
		}

		public ReflexDir reflex;

		public int collisionLayer;
	}

	[Serializable]
	public class ActionModifyCollider
	{
		public bool collider;

		public bool modifyColliderInfo;

		public EBulletCollisionType collisionType;

		public EBulletCollisionState bulletCollisionState;

		public List<KeyFrameBulletCollisionInfo> keyBulletCollisionInfos;

		public Vector3 collisionSize;

		public float radius;

		public float height;

		public float innerRadius;

		public float angle;

		public Vector3 colliderOffset;

		public float repeatTime = 1000f;

		public int repeatCount;

		public Vector3 colliderDir;

		public bool freezeColliderRotX;

		public bool freezeColliderRotY;

		public bool freezeColliderRotZ;

		public float repeatObstacleTime;
	}

	[Serializable]
	public class ActionModifyPreCollider
	{
		public bool preCollider;

		public bool modifyPreColliderInfo;

		public EBulletCollisionType preCollisionType;

		public EBulletCollisionState preBulletCollisionState;

		public List<KeyFrameBulletCollisionInfo> preKeyBulletCollisionInfos;

		public Vector3 preCollisionSize;

		public float preRadius;

		public float height;

		public float innerRadius;

		public float angle;

		public float preHeight;

		public float preInnerRadius;

		public float preAngle;

		public Vector3 preColliderOffset;

		public Vector3 preColliderDir;

		public bool preFreezeColliderRotX;

		public bool preFreezeColliderRotY;

		public bool preFreezeColliderRotZ;
	}

	[Serializable]
	public class ActionEarlyWarning
	{
		public EarlyWaringBehaviorData EarlyWaringBehaviorData;
	}

	[Serializable]
	public class ActionCatchBack
	{
		public int angle;
	}

	[Serializable]
	public class ActionResetRotationParameter
	{
		public enum ERotationSpace
		{
			Local,
			World
		}

		public enum EModifyType
		{
			Overlying,
			Cover
		}

		public ERotationSpace rotationSpace;

		public EModifyType modifyType;

		public float pitch;

		public float yaw;

		public float roll;
	}

	[Serializable]
	public class ActionSetCustomTargetParameter
	{
		public bool useCustomTarget;

		public BulletTargetCustomInfo customTarget;
	}

	public int doActionMaxCount = 1;

	public int doDelayActionTime;

	public EBulletActionType actionType;

	public ActionRemoveBulletParameter actionRemoveBulletParameter;

	public ActionSummonBulletParameter actionSummonBulletParameter;

	public ActionChangeMoveParameter actionChangeMoveParameter;

	public ActionElementParameter actionElementParameter;

	public ActionGetBulletParameter actionGetBulletParameter;

	public ActionPlayEffect actionPlayEffect;

	public ActionReflexBulletParameter actionReflexBulletParameter;

	public ActionModifyCollider actionModifyCollider;

	public ActionModifyPreCollider actionModifyPreCollider;

	public ActionEarlyWarning actionEarlyWarning;

	public ActionModifyCustomVariable actionModifyCustomVariable;

	public ActionCatchBack actionCatchBack;

	public ActionPetCatchParameter actionPetCatchParameter;

	public ActionResetRotationParameter actionResetRotationParameter;

	public ActionSetCustomTargetParameter actionSetCustomTargetParameter;

	public int triggerActionIndex { get; private set; }

	public void SetTriggerActionIndex(int _triggerActionIndex)
	{
		triggerActionIndex = _triggerActionIndex;
	}

	public void GetEffect(List<string> effects)
	{
		if (actionPlayEffect != null && !string.IsNullOrEmpty(actionPlayEffect.effectMediaPackName))
		{
			effects.Add(actionPlayEffect.effectMediaPackName);
		}
		if (actionEarlyWarning != null && actionEarlyWarning.EarlyWaringBehaviorData != null && string.IsNullOrEmpty(actionEarlyWarning.EarlyWaringBehaviorData._mediaPackName))
		{
			effects.Add(actionEarlyWarning.EarlyWaringBehaviorData._mediaPackName);
		}
	}

	public void GetElements(HashSet<TElementParams> elements)
	{
		if (actionElementParameter != null && actionElementParameter.elementInfos != null)
		{
			for (int i = 0; i < actionElementParameter.elementInfos.Count; i++)
			{
				actionElementParameter.elementInfos.get_Item(i);
			}
		}
	}
}
