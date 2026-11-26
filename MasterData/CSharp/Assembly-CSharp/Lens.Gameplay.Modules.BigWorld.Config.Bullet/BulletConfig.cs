using System;
using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.Config.Bullet;

[Serializable]
public class BulletConfig : ScriptableObject
{
	public enum EBulletTransformTargetType
	{
		SkillTarget,
		ScenePos,
		BulletTarget
	}

	public enum ESurroundTargetType
	{
		StaticPoint,
		DynamicPoint
	}

	public enum ESurroundRotationType
	{
		Local,
		World
	}

	public enum ESurroundCenterType
	{
		SkillOwner,
		Creator,
		Custom
	}

	public enum ESurroundRotationDir
	{
		Clockwise,
		Anticlockwise
	}

	public enum EBulletRotateTargetType
	{
		SkillTarget,
		ShootDir,
		ConnectDir
	}

	[Serializable]
	public struct SurroundInfo
	{
		public float surroundRadius;

		public Vector3 surroundOffset;

		public string surroundBoneName;

		public bool bornToSurroundDir;

		public ESurroundRotationType surroundRotationType;

		public ESurroundRotationDir surroundRotationDir;

		public ESurroundCenterType surroundCenterType;

		public BulletTargetCustomInfo surroundCustomCenter;

		public ESurroundTargetType surroundTargetType;

		public float surroundEnterTrackSpeed;
	}

	[Serializable]
	public struct FollowInfo
	{
		public Vector3 followOffset;

		public Vector3 followRotation;
	}

	public uint bulletId;

	public bool debugInfo;

	public EBulletType bulletType;

	public bool closeColliderCompensation;

	public string prefabPath;

	public Vector3 effectOffsetOfRoot;

	public Vector3 effectDirOfRoot;

	public Vector3 effectScaleOfRoot = Vector3.one;

	public bool freezeEffectRotX;

	public bool freezeEffectRotY;

	public bool freezeEffectRotZ;

	public int effectDuration = -1;

	public EBulletMoveType bulletMoveType;

	public float speed;

	public AnimationCurve speedCurve = AnimationCurve.Linear(0f, 0f, 1f, 1f);

	public EBulletSpeedType speedType;

	public float angularSpeed;

	public AnimationCurve angularSpeedCurve = AnimationCurve.Linear(0f, 0f, 1f, 1f);

	public EBulletSpeedType angularSpeedType;

	public int damageEffectId;

	public bool followMainControl;

	public bool isLogicVisualDivide;

	public float visualLerpTime = 0.3f;

	public bool canBeRebound;

	public int reboundSkillId;

	public int reboundSubSkillId;

	public bool replaceReboundEffect;

	public float parabolaHeight = 5f;

	public float g;

	public float minParabolaHeight;

	public bool horizontal;

	public float startRotateSpeed = 180f;

	public float rotateAcceleratedSpeed = 180f;

	public float captureDistance = 1f;

	public Vector3 shooterOffset = new Vector3(0f, 1.5f, 50f);

	public bool baseShooter;

	public bool forceToDecoyTarget;

	public EBulletTransformTargetType bulletTransformTargetType;

	public Vector3 targetOffset;

	public Vector3 targetEur;

	public float maxTransformDistance = -1f;

	public float decoyTargetDistance = -1f;

	public EBulletRotateTargetType bulletRotateTargetType;

	public BulletAdGroundParameter bulletAdGroundParameter;

	public SurroundInfo surroundInfo;

	public FollowInfo followInfo;

	public Vector3 rotationAxis;

	public string effectMediaPackName;

	public string effectAudioPackName;

	public string deathEffectMediaPackName;

	public string deathEffectAudioPackName;

	public bool deathSyncEffectTransformInfo = true;

	public Vector3 deathEffectDir;

	public Vector3 deathEffectScale = Vector3.one;

	public Vector3 deathOffset;

	public float effectPlaySpeed;

	public float deathEffectPlaySpeed;

	public EBulletTargetType bulletTargetType;

	public BulletTargetCustomInfo bulletTargetCustomInfo;

	public EBulletFilterType bulletFilterType;

	public bool collision = true;

	public EBulletCollisionType collisionType;

	public EBulletCollisionState bulletCollisionState;

	public List<KeyFrameBulletCollisionInfo> keyBulletCollisionInfos;

	public Vector3 collisionSize;

	public float radius;

	public float height;

	public float angle;

	public float innerRadius;

	public Vector3 colliderOffset;

	public Vector3 colliderDir;

	public bool freezeColliderRotX;

	public bool freezeColliderRotY;

	public bool freezeColliderRotZ;

	public List<DetectCountStruct> detectCountStructs = new List<DetectCountStruct>();

	public float repeatTime = 1000f;

	public int repeatCount;

	public float repeatObstacleTime;

	public bool preCollision;

	public EBulletCollisionType preCollisionType;

	public EBulletCollisionState preBulletCollisionState;

	public List<KeyFrameBulletCollisionInfo> preKeyBulletCollisionInfos;

	public Vector3 preCollisionSize;

	public float preRadius;

	public float preHeight;

	public float preAngle;

	public float preInnerRadius;

	public Vector3 preColliderOffset;

	public Vector3 preColliderDir;

	public bool preFreezeColliderRotX;

	public bool preFreezeColliderRotY;

	public bool preFreezeColliderRotZ;

	public List<BulletLogicObject> bulletLogicObjects;

	public LinkBulletInfo linkBulletInfo;

	public void GetEffect(List<string> effects)
	{
		if (!string.IsNullOrEmpty(deathEffectMediaPackName))
		{
			effects.Add(deathEffectMediaPackName);
		}
		if (bulletLogicObjects != null)
		{
			for (int i = 0; i < bulletLogicObjects.Count; i++)
			{
				bulletLogicObjects.get_Item(i).GetEffect(effects);
			}
		}
	}

	public void GetElements(HashSet<TElementParams> elements)
	{
		if (bulletLogicObjects != null && bulletLogicObjects.Count > 0)
		{
			for (int i = 0; i < bulletLogicObjects.Count; i++)
			{
				bulletLogicObjects.get_Item(i).GetElements(elements);
			}
		}
	}
}
