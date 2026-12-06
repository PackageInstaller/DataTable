using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using Framework.Resource;
using Framework.Signal;
using GameLogic;
using GameLogic.Data;
using GameLogic.GameModules.CharacterModule;
using GameLogic.GameModules.CombatModule;
using GameLogic.Helper;
using Naninovel;
using UnityEngine;

public class DCombatBulletSkill : CommonEffect
{
	public static readonly int SCENE_BLOCK_MASK_SCENE = 50331648;

	public static readonly int SCENE_BLOCK_MASK_SCENE_AND_TERRAIN = SCENE_BLOCK_MASK_SCENE | 0x800000;

	public static readonly int LASER_CHECK_LAYER = SCENE_BLOCK_MASK_SCENE_AND_TERRAIN | 0x800 | 0x100000;

	public int bulletID;

	public int hitCount = -1;

	public float hitMovePauseTime;

	public bool allowMultiHit;

	public float multiHitInterval;

	public bool useEnableCurve;

	public AnimationCurve enableCurve;

	public bool useTowardCurve;

	public bool useTowardCurveWithStop;

	public AnimationCurve towardCurve;

	public bool useMoveCurve;

	public AnimationCurve moveCurve;

	public bool usePositionCurve;

	public AnimationCurve positionCurve;

	public Vector3 positionOffset = Vector3.zero;

	public bool openYAxis;

	public MoveMode moveMode;

	public Vector3 velocity = Vector3.zero;

	public bool onlyFollowMove;

	public float followEase = 0.5f;

	public float LerpRatio = 0.5f;

	public AssetPath hitSfxAsset;

	public AssetPath hitEffAsset;

	public bool hitEffInHitAction;

	public bool hitEffForceRoot;

	public EnumEffectBindPoint hitEffForceRootOnPoint;

	public float hitNoStateShakeTime;

	public float hitNoStateShakeIntensity;

	public DCombatDefine.HitType hitType;

	public float hitDistance;

	public bool hitShiftWhenPause;

	public bool shiftWhenNoHitAction;

	public float weightLimit;

	public float hitMotionRatio;

	public bool hitActionWithPause;

	public HitMatModifierType hitMM;

	public float pauseTimeForHitAction;

	public float pauseTimeScaleForHitAction;

	public bool noHitActionWithPause;

	public float pauseTimeForNoHitAction;

	public float pauseTimeScaleForNoHitAction;

	public bool pauseForHit;

	public float pauseForHitTime;

	public float pauseForHitTimeScale;

	public bool hitAutoRotate;

	public string bindPoint;

	public bool isBounce;

	public string bounceBindPoint;

	public string bounceBuffAlias;

	public bool bounceCanRepeat;

	public string targetHasBuff;

	public string targetHasElement;

	public bool isLaser;

	public bool useTargetDirection;

	public float checkDistance = 20f;

	public AssetPath groundEffect;

	public int RpCounterAfterColliderEnableAttacker;

	public int RpCounterAfterColliderEnableDefender;

	public int SlpCounterAfterColliderEnableAttacker;

	public int SlpCounterAfterColliderEnableDefender;

	public int HealCounterAfterColliderEnableDefender;

	public int CombatRankCounterAfterColliderEnable;

	protected Skill _skill;

	protected GameData_Bullet _bulletData;

	protected Dictionary<DCombater, float> _sufferers = new Dictionary<DCombater, float>();

	protected float _speed;

	protected DCombatDefine.CombatContext _instigator;

	protected Collider[] _colliders;

	protected Vector3 _originRelPos;

	protected Vector3 _colliderPos;

	protected Vector3 _motion;

	protected float _time;

	protected float _movePauseTime;

	public int HitCounter;

	protected DCombater towardTarget;

	protected int targetTeamId = -1;

	private BulletBezierPath _bezierPathMove;

	protected WorldMarker _startPos;

	public SubBulletShareInfo BulletShaerInfo;

	private List<DCombater> _tempHitCombaters = new List<DCombater>();

	private List<DCombater> _tempHitCombaters2 = new List<DCombater>();

	public Skill Skill => _skill;

	public int SkillActionId { get; set; }

	public GameData_Bullet BulletData => _bulletData;

	public DCombatDefine.CombatContext Instigator => _instigator;

	public float TotalTime { get; set; }

	public DCombater TowardTarget => towardTarget;

	public static bool Enabled { get; set; }

	public Vector3 OriginRelPos => _originRelPos;

	private void Awake()
	{
		HitCounter = 0;
		_startPos = GetComponentInChildren<WorldMarker>();
	}

	public static DCombatBulletSkill Make(DCombater attacker, int bulletID, Skill skill, string effName, Transform parent, float speed, string alias, int skillActionId, bool isSupporter)
	{
		DCombatBulletSkill bullet = null;
		if (Enabled)
		{
			MonoSingleton<EffectMgr>.Get().PlayEffect(effName, parent, string.Empty, (CommonEffect eff) =>
			{
				bullet = eff as DCombatBulletSkill;
				if (bullet != null)
				{
					bullet.Alias = alias;
					bullet.bulletID = bulletID;
					bullet._skill = skill;
					bullet.SkillActionId = skillActionId;
					bullet._speed = speed;
					bullet.CanRecycle = true;
					bullet._instigator = attacker.SnapshotCombatContext();
					bullet.RpCounterAfterColliderEnableAttacker = 0;
					bullet.RpCounterAfterColliderEnableDefender = 0;
					bullet.SlpCounterAfterColliderEnableAttacker = 0;
					bullet.SlpCounterAfterColliderEnableDefender = 0;
					bullet.HealCounterAfterColliderEnableDefender = 0;
					bullet.CombatRankCounterAfterColliderEnable = 0;
					bullet._bezierPathMove = bullet.GetComponent<BulletBezierPath>();
					if (bullet._bezierPathMove != null)
					{
						bullet._bezierPathMove.SetRootPosition();
					}
				}
			}, reply: false, isSupporter);
		}
		return bullet;
	}

	public static DCombatBulletSkill Clone(DCombater attacker, int bulletID, Skill skill, DCombatBulletSkill bullet, Transform parent, string alias, int skillActionId)
	{
		DCombatBulletSkill clones = null;
		if (Enabled && attacker.Valid)
		{
			MonoSingleton<EffectMgr>.Get().PlayEffect(bullet.Path, parent, string.Empty, (CommonEffect eff) =>
			{
				clones = eff as DCombatBulletSkill;
				if (clones != null)
				{
					clones.Alias = alias;
					clones.bulletID = bulletID;
					clones._skill = skill;
					clones.SkillActionId = skillActionId;
					clones._speed = bullet._speed;
					bullet.CanRecycle = true;
					clones._instigator = attacker.SnapshotCombatContext();
				}
			});
		}
		return clones;
	}

	public static bool InTrait(int result, DCombatDefine.BulletResult type)
	{
		return InTrait(result, (int)type);
	}

	public static bool InTrait(int result, int type)
	{
		return (result & (1 << type)) != 0;
	}

	public static bool InTraitAnd(int result, List<int> types)
	{
		foreach (int type in types)
		{
			if (!InTrait(result, type))
			{
				return false;
			}
		}
		return true;
	}

	public virtual bool TargetFilter(byte target, DCombater sufferer)
	{
		switch ((DCombatDefine.TargetScheme)target)
		{
		case DCombatDefine.TargetScheme.Self:
			return sufferer == _instigator.combater;
		case DCombatDefine.TargetScheme.AllyWOSelf:
			return sufferer != _instigator.combater;
		case DCombatDefine.TargetScheme.Specific:
			return sufferer == _instigator.combater?.SkillTarget;
		case DCombatDefine.TargetScheme.Aide:
			return sufferer.Owner == _instigator.combater;
		case DCombatDefine.TargetScheme.Lord:
			return sufferer == _instigator.combater?.Owner;
		case DCombatDefine.TargetScheme.SameTeamAsPlayer:
			if (sufferer != null && sufferer.Team != null && _instigator != null)
			{
				return sufferer.Team.ID == targetTeamId;
			}
			return false;
		case DCombatDefine.TargetScheme.HostileExcludeTarget:
			if (towardTarget != null)
			{
				return sufferer != towardTarget;
			}
			return false;
		case DCombatDefine.TargetScheme.TowardTarget:
			if (towardTarget != null)
			{
				if (sufferer != towardTarget)
				{
					if (sufferer != null && sufferer.Team != null && _instigator != null)
					{
						return sufferer.Team.ID == targetTeamId;
					}
					return false;
				}
				return true;
			}
			return false;
		default:
			return true;
		}
	}

	private bool RayCheckOther(GameObject target, bool isCharacter, out Collider col, out Vector3 hitPos)
	{
		col = null;
		hitPos = Vector3.zero;
		if (_startPos == null || target == null)
		{
			return false;
		}
		Vector3 position = _startPos.transform.position;
		Vector3 direction = transform.forward;
		if (isCharacter && useTargetDirection)
		{
			direction = target.transform.position - position;
		}
		if (Physics.Raycast(position, direction, out var hitInfo, checkDistance, isCharacter ? LASER_CHECK_LAYER : SCENE_BLOCK_MASK_SCENE_AND_TERRAIN))
		{
			hitPos = hitInfo.point;
			if (hitInfo.collider.gameObject != target)
			{
				col = hitInfo.collider;
				return true;
			}
		}
		return false;
	}

	public virtual void Hit(Character defender, Collider attackBody, Collider hitBody)
	{
		Vector3 vector = GLMisc.FindApproximateCollisionPoint(attackBody, hitBody);
		Vector3 vector2 = vector;
		if (_instigator != null && _instigator.combater != null && _instigator.combater.BindChar != null)
		{
			vector2 = _instigator.combater.BindChar.Position;
		}
		DCombater validCombater = Singleton<DCombatManager>.Get().GetValidCombater(defender);
		if (isLaser && RayCheckOther(validCombater?.BindChar?.ActiveModel?.gameObject, isCharacter: true, out var _, out var _))
		{
			return;
		}
		bool flag = _bulletData != null && validCombater != null && validCombater.Valid && checkSuffererInterval(validCombater);
		if (flag)
		{
			if ((!targetHasBuff.IsNullOrEmpty() && !validCombater.HasBuffOfAlias(targetHasBuff)) || (!targetHasElement.IsNullOrEmpty() && !targetHasElement.Contains(validCombater.elementType.ToString())))
			{
				return;
			}
			flag &= TargetFilter(_bulletData.target, validCombater);
		}
		if (!flag)
		{
			return;
		}
		if (BulletShaerInfo != null && validCombater != null && validCombater.BindChar != null)
		{
			if (BulletShaerInfo.TriggerRemoteSerial.Contains(validCombater.BindChar.RemoteSerial))
			{
				return;
			}
			BulletShaerInfo.TriggerRemoteSerial.Add(validCombater.BindChar.RemoteSerial);
		}
		if (validCombater != null && validCombater.BindChar != null && validCombater.Core != null)
		{
			DCombatBuffHitStrikeBeforeHit dCombatBuffHitStrikeBeforeHit = validCombater.Core.FindHitStrikeBeforeHitAction(vector2);
			if (dCombatBuffHitStrikeBeforeHit != null && _bulletData != null)
			{
				if (_bulletData.hitStrikeTrigger == 0)
				{
					if (dCombatBuffHitStrikeBeforeHit.bulletResults == null || InTraitAnd(_bulletData.result, dCombatBuffHitStrikeBeforeHit.bulletResults))
					{
						SkillAction skillAction = validCombater.BindChar.SkillSystem.GetSkillAction(dCombatBuffHitStrikeBeforeHit.skillAction0);
						if (skillAction != null)
						{
							if (validCombater.InManual)
							{
								Singleton<SignalManager>.Get().Find<Signal_Combat__Shield>()?.Invoke(validCombater);
							}
							validCombater.RequestAttack(skillAction, DCombatDefine.SkillInvoke.HitStrike);
							validCombater.DestroyBuffByBuffId(dCombatBuffHitStrikeBeforeHit.ID);
						}
					}
				}
				else if (_bulletData.hitStrikeTrigger == 2)
				{
					validCombater.ReboundBullet(dCombatBuffHitStrikeBeforeHit.bullet1, this, dCombatBuffHitStrikeBeforeHit.bulletDelay);
					SkillAction skillAction2 = validCombater.BindChar.SkillSystem.GetSkillAction(dCombatBuffHitStrikeBeforeHit.skillAction1);
					if (skillAction2 != null)
					{
						if (validCombater.InManual)
						{
							Singleton<SignalManager>.Get().Find<Signal_Combat__Shield>()?.Invoke(validCombater);
						}
						validCombater.RequestAttack(skillAction2, DCombatDefine.SkillInvoke.HitStrike);
						validCombater.DestroyBuffByBuffId(dCombatBuffHitStrikeBeforeHit.ID);
					}
				}
			}
		}
		int shieldPoint = validCombater.ShieldPoint;
		if (_instigator != null && _instigator.combater != null && !InTrait(_bulletData.result, DCombatDefine.BulletResult.Heal))
		{
			int num = 0;
			if (_skill?.Data != null)
			{
				num = _skill.Data.ID;
			}
			long[] in_extraParamLong = new long[3] { _bulletData.ID, SkillActionId, num };
			validCombater.Core.SetAttacker(_instigator.combater);
			validCombater.CheckSkillAux(3, _instigator.combater, validCombater, in_extraParamLong, vector2, Alias);
			_instigator.combater.CheckSkillAux(4, _instigator.combater, validCombater, in_extraParamLong, vector2, Skill?.Data.alias);
			_instigator.combater.CheckSkillAux(28, _instigator.combater, validCombater, in_extraParamLong, vector2, Alias);
			_instigator.combater.CheckSkillAux(5, _instigator.combater, validCombater, in_extraParamLong, vector2);
			_instigator.combater.CheckSkillAux(6, _instigator.combater, validCombater, in_extraParamLong, vector2);
			_instigator.combater.CheckSkillAux(7, _instigator.combater, validCombater, in_extraParamLong, vector2);
			if (shieldPoint > 0 && validCombater.ShieldPoint <= 0)
			{
				_instigator.combater.CheckSkillAux(24, _instigator.combater, validCombater, in_extraParamLong);
				_instigator.combater.CheckSkillAux(26, _instigator.combater, validCombater, in_extraParamLong);
				_instigator.combater.CheckSkillAux(25, _instigator.combater, validCombater, new long[SkillActionId]);
			}
		}
		if (validCombater.GhostInvincible > BulletData.supressInvincibleLevel)
		{
			return;
		}
		_movePauseTime = hitMovePauseTime;
		_sufferers.set_Item(validCombater, _time);
		Vector3 hitDir = _motion;
		if (_instigator != null && _instigator.combater != null && _instigator.combater.BindChar != null)
		{
			Vector3 position = _instigator.combater.BindChar.Position;
			if (_startPos != null)
			{
				position = _startPos.transform.position;
			}
			hitDir = validCombater.BindChar.Position - position;
			hitDir.y = 0f;
		}
		validCombater.ConfirmHit(this, _bulletData, vector, hitDir, _instigator);
		if (_instigator.combater != null && _instigator.combater.Alive)
		{
			_instigator.combater.ConfirmAttack(_bulletData, validCombater, vector);
		}
		if (HitCounter == 0 && !_bulletData.rageBalls.IsNullOrEmpty())
		{
			List<int> list = _bulletData.rageBalls.ParseIntFromStr_cache();
			Transform transform = validCombater.BindChar.ActiveModel["v_root"];
			foreach (int item in list)
			{
				GameData_Bullet data = Singleton<DataHub>.Get().GetData<GameData_Bullet>(item);
				if (data != null && InTrait(data.result, DCombatDefine.BulletResult.Rage))
				{
					validCombater.CreateRageBullet(data, "RageBullet", transform, followPos: false, followRot: false, DCombatDefine.EffectSource.None, null, 8.5f, _instigator?.combater);
				}
			}
		}
		HitCounter++;
		if (hitCount > 0 && HitCounter == hitCount)
		{
			Term();
		}
		else
		{
			if (!isBounce)
			{
				return;
			}
			_tempHitCombaters.Clear();
			_tempHitCombaters2.Clear();
			Singleton<DCombatManager>.Get().GetValidHostileCombaters(defender, withNeutral: false, ref _tempHitCombaters);
			foreach (DCombater tempHitCombater in _tempHitCombaters)
			{
				if ((bounceBuffAlias.IsNullOrEmpty() || tempHitCombater.HasBuffOfAlias(bounceBuffAlias)) && (bounceCanRepeat || !_sufferers.ContainsKey(tempHitCombater)))
				{
					_tempHitCombaters2.Add(tempHitCombater);
				}
			}
			DCombater dCombater = _tempHitCombaters2.Random();
			if (dCombater == null)
			{
				Term();
			}
			else
			{
				Body.position = dCombater.BindChar.ActiveModel[bounceBindPoint].position;
			}
		}
	}

	public virtual void Hit(Collider attackBody, Collider hitBody)
	{
		if (hitBody.gameObject.layer != 24 && hitBody.gameObject.layer != 25 && hitBody.gameObject.layer != 23)
		{
			return;
		}
		Vector3 hitPoint = Vector3.zero;
		if ((isLaser && RayCheckOther(hitBody.gameObject, isCharacter: false, out var _, out hitPoint)) || _bulletData == null)
		{
			return;
		}
		if (isLaser)
		{
			if (hitBody.gameObject.layer == 23)
			{
				PlayEffect(groundEffect);
			}
			else
			{
				PlayEffect(hitEffAsset);
			}
		}
		else if (_bulletData.hitStrikeTrigger == 2)
		{
			PlayEffect(hitEffAsset);
			Term();
		}
		void PlayEffect(AssetPath assetPath)
		{
			if (!string.IsNullOrEmpty(assetPath))
			{
				if (!isLaser)
				{
					hitPoint = GLMisc.FindApproximateCollisionPoint(attackBody, hitBody, isHitEffect: true);
				}
				CommonEffect commonEffect = MonoSingleton<EffectMgr>.Get().PlayEffect(assetPath, null);
				if (commonEffect != null)
				{
					commonEffect.CanRecycle = true;
					commonEffect.Body.position = hitPoint;
				}
			}
		}
	}

	public override void Term(bool in_timeEnd)
	{
		long[] in_extraParamLong = new long[1] { HitCounter };
		_instigator?.combater?.CheckSkillAux(48, _instigator.combater, null, in_extraParamLong, null, Alias);
		base.Term(in_timeEnd);
		_sufferers.Clear();
		_tempHitCombaters.Clear();
		_tempHitCombaters2.Clear();
		HitCounter = 0;
		_time = 0f;
		_movePauseTime = 0f;
		_colliderPos = Vector3.zero;
		WorldTrigger[] componentsInChildren = GetComponentsInChildren<WorldTrigger>(includeInactive: true);
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].ResetParam();
		}
		CommonEffect[] componentsInChildren2 = GetComponentsInChildren<CommonEffect>(includeInactive: true);
		foreach (CommonEffect commonEffect in componentsInChildren2)
		{
			if (commonEffect != null && commonEffect.Initialized && !commonEffect.Recycled && commonEffect.SubEffect)
			{
				commonEffect.gameObject.SetActive(value: false);
				MonoSingleton<EffectMgr>.Get().MakeInScene(commonEffect);
				commonEffect.Term();
			}
		}
		towardTarget = null;
	}

	public override void Tick(float deltaTime)
	{
		base.Tick(deltaTime);
		if (_bulletData == null || !gameObject.activeSelf)
		{
			return;
		}
		bool flag = true;
		bool flag2 = true;
		bool needPosition = true;
		if (useEnableCurve && enableCurve != null)
		{
			flag = enableCurve.Evaluate(_time) >= 0.5f;
		}
		if (useMoveCurve && moveCurve != null)
		{
			flag2 = moveCurve.Evaluate(_time) >= 0.5f;
		}
		if (usePositionCurve && positionCurve != null)
		{
			needPosition = positionCurve.Evaluate(_time) >= 0.5f;
		}
		_time += deltaTime;
		TotalTime += deltaTime;
		if (flag2)
		{
			if (_bezierPathMove != null)
			{
				_bezierPathMove.UpdateMe(deltaTime);
			}
			else if (this != null && Body != null && _movePauseTime <= 0f)
			{
				MoveToNextPoint(moveMode, deltaTime, needPosition);
				if (!MonoSingleton<VGMain>.Get().InDevPlay && (!MonoSingleton<DungeonSwitchMgr>.Valid() || MonoSingleton<DungeonSwitchMgr>.Get().GetDungeonContext() == null || MonoSingleton<DungeonSwitchMgr>.Get().GetDungeonContext().IsRecordStopped) && towardTarget?.BindChar?.ActiveModel != null && towardTarget?.BindChar?.ActiveModel[bindPoint] != null && Vector3.Distance(towardTarget.BindChar.ActiveModel[bindPoint].position, Body.position) < 0.3f)
				{
					Term();
					return;
				}
			}
		}
		_movePauseTime -= deltaTime;
		bool flag3 = true;
		if (useEnableCurve && enableCurve != null)
		{
			flag3 = enableCurve.Evaluate(_time) >= 0.5f;
		}
		if (!flag && flag3)
		{
			RpCounterAfterColliderEnableAttacker = 0;
			RpCounterAfterColliderEnableDefender = 0;
			SlpCounterAfterColliderEnableAttacker = 0;
			SlpCounterAfterColliderEnableDefender = 0;
			HealCounterAfterColliderEnableDefender = 0;
			CombatRankCounterAfterColliderEnable = 0;
		}
		int num = _colliders.Length;
		Vector3 zero = Vector3.zero;
		for (int i = 0; i < _colliders.Length; i++)
		{
			zero += _colliders[i].bounds.center / num;
			_colliders[i].gameObject.SetActive(flag3);
		}
		_motion = zero - _colliderPos;
		_motion.Normalize();
		_colliderPos = zero;
	}

	public override void Init()
	{
		base.Init();
		_colliders = GetComponentsInChildren<Collider>(includeInactive: true);
		for (int i = 0; i < _colliders.Length; i++)
		{
			_colliderPos += _colliders[i].bounds.center / _colliders.Length;
			_colliders[i].gameObject.SetActive(value: false);
		}
		if (_instigator == null)
		{
			_instigator = DCombatDefine.CombatContext.Default;
		}
		if (_instigator.combater != null)
		{
			if (bulletID != 0)
			{
				if (Alias == DCombater.NAME_ALIAS_RAGE_BALL || Alias == DCombater.NAME_ALIAS_HEAL_BALL || Alias == DCombater.NAME_ALIAS_SLP_BALL)
				{
					_bulletData = Singleton<DataHub>.Get().GetData<GameData_Bullet>(bulletID);
				}
				else
				{
					_bulletData = Singleton<DataHub>.Get().GetData<GameData_Bullet>(bulletID + ((_skill != null) ? _skill.RawLevelWithAwake : 0));
				}
			}
			if (_bulletData == null)
			{
				Debug.LogError("no bullet data: " + bulletID);
				return;
			}
			WorldTrigger[] componentsInChildren = GetComponentsInChildren<WorldTrigger>(includeInactive: true);
			foreach (WorldTrigger worldTrigger in componentsInChildren)
			{
				if (!worldTrigger.gameObject.activeSelf)
				{
					worldTrigger.gameObject.SetActive(value: true);
				}
				worldTrigger.param.AddObject(this);
				worldTrigger.param.AddObject(_instigator);
				if (worldTrigger.triggerTagCanBeOverride)
				{
					switch ((DCombatDefine.TargetScheme)_bulletData.target)
					{
					case DCombatDefine.TargetScheme.None:
						worldTrigger.triggerTag.Remove(TagEnum.Ally, TagEnum.Hostile);
						break;
					case DCombatDefine.TargetScheme.Hostile:
					case DCombatDefine.TargetScheme.HostileExcludeTarget:
						worldTrigger.triggerTag.Remove(TagEnum.Ally, TagEnum.Hostile);
						if (_instigator.trait.Check(TagEnum.CampRed))
						{
							worldTrigger.triggerTag.Add(TagEnum.CampBlue, TagEnum.CampNeutral);
						}
						else if (_instigator.trait.Check(TagEnum.CampBlue))
						{
							worldTrigger.triggerTag.Add(TagEnum.CampRed, TagEnum.CampNeutral);
						}
						else if (_instigator.trait.Check(TagEnum.CampNeutral))
						{
							worldTrigger.triggerTag.Add(TagEnum.CampRed, TagEnum.CampBlue);
						}
						break;
					case DCombatDefine.TargetScheme.HostileWONeutral:
						worldTrigger.triggerTag.Remove(TagEnum.Ally, TagEnum.Hostile);
						if (_instigator.trait.Check(TagEnum.CampRed))
						{
							worldTrigger.triggerTag.Add(TagEnum.CampBlue);
						}
						else if (_instigator.trait.Check(TagEnum.CampBlue))
						{
							worldTrigger.triggerTag.Add(TagEnum.CampRed);
						}
						else if (_instigator.trait.Check(TagEnum.CampNeutral))
						{
							worldTrigger.triggerTag.Add(TagEnum.CampRed, TagEnum.CampBlue);
						}
						break;
					case DCombatDefine.TargetScheme.Ally:
					case DCombatDefine.TargetScheme.Self:
					case DCombatDefine.TargetScheme.AllyWOSelf:
					case DCombatDefine.TargetScheme.Aide:
					case DCombatDefine.TargetScheme.Lord:
						worldTrigger.triggerTag.Remove(TagEnum.Ally, TagEnum.Hostile);
						if (_instigator.trait.Check(TagEnum.CampRed))
						{
							worldTrigger.triggerTag.Add(TagEnum.CampRed);
						}
						else if (_instigator.trait.Check(TagEnum.CampBlue))
						{
							worldTrigger.triggerTag.Add(TagEnum.CampBlue);
						}
						else if (_instigator.trait.Check(TagEnum.CampNeutral))
						{
							worldTrigger.triggerTag.Add(TagEnum.CampNeutral);
						}
						break;
					case DCombatDefine.TargetScheme.All:
					case DCombatDefine.TargetScheme.Specific:
						worldTrigger.triggerTag.Add(TagEnum.Ally, TagEnum.Hostile);
						break;
					case DCombatDefine.TargetScheme.SameTeamAsPlayer:
					case DCombatDefine.TargetScheme.CampRed:
					case DCombatDefine.TargetScheme.TowardTarget:
						worldTrigger.triggerTag.Add(TagEnum.CampRed);
						break;
					case DCombatDefine.TargetScheme.CampBlue:
						worldTrigger.triggerTag.Add(TagEnum.CampBlue);
						break;
					}
				}
				if (worldTrigger.triggerEvent == "Buff" || worldTrigger.triggerEvent == "BuffField")
				{
					int num = worldTrigger.param.intParams[0];
					worldTrigger.param.intParams[0] = num;
				}
			}
		}
		SetTarget(_instigator?.combater?.SkillTarget);
		if (!useEnableCurve || enableCurve == null)
		{
			for (int k = 0; k < _colliders.Length; k++)
			{
				_colliders[k].gameObject.SetActive(value: true);
			}
		}
		else
		{
			bool active = true;
			if (useEnableCurve && enableCurve != null)
			{
				active = enableCurve.Evaluate(0f) >= 0.5f;
			}
			for (int l = 0; l < _colliders.Length; l++)
			{
				_colliders[l].gameObject.SetActive(active);
			}
		}
		Transform transform = _instigator.combater?.BindChar?.ActiveModel?.transform;
		_originRelPos = ((transform != null) ? transform.InverseTransformPoint(Body.position) : Body.position);
		BulletShaerInfo = null;
	}

	public void SetTarget(DCombater in_combater)
	{
		targetTeamId = -1;
		if (in_combater != null)
		{
			towardTarget = in_combater;
			if (towardTarget.Team != null)
			{
				targetTeamId = towardTarget.Team.ID;
			}
		}
	}

	public bool RequestGetTowardTarget()
	{
		bool result = false;
		if (towardTarget != null && towardTarget.BindChar != null && !towardTarget.BindChar.Active && towardTarget.Team != null)
		{
			towardTarget = towardTarget.Team.GetCurCombater();
		}
		if (towardTarget != null && towardTarget.BindChar != null && towardTarget.BindChar.Active)
		{
			result = true;
		}
		return result;
	}

	public float GetSpeed()
	{
		return _speed;
	}

	public void MoveToNextPoint(MoveMode moveMode, float deltaTime, bool needPosition)
	{
		Vector3 position = Body.position;
		Quaternion quaternion = Body.rotation;
		float speed = GetSpeed();
		float num = speed * deltaTime;
		bindPoint = (bindPoint.IsNullOrEmpty() ? "v_root" : bindPoint);
		Vector3 position2 = position;
		Quaternion selfRotation = quaternion;
		bool flag = RequestGetTowardTarget();
		if (((this != null && Body != null) & flag) && towardTarget != null && towardTarget.BindChar != null && useTowardCurve && towardCurve != null && towardCurve.length > 0)
		{
			Quaternion quaternion2 = Body.rotation;
			Vector3 vector = towardTarget.BindChar.Position;
			Transform transform = towardTarget.BindChar.ActiveModel[bindPoint];
			if (transform != null)
			{
				vector = transform.TransformPoint(positionOffset);
			}
			Vector3 vector2 = Body.rotation * Vector3.forward;
			Vector3 vector3 = vector - position;
			float num2 = towardCurve.Evaluate(Mathf.Min(_time, towardCurve.get_Item(towardCurve.length - 1).time)) * 3600f * deltaTime;
			if (!vector3.magnitude.AlmostZero())
			{
				vector3.Normalize();
				if (!openYAxis)
				{
					vector3.y = vector2.y;
				}
				if (Mathf.Abs(Vector3.Angle(vector2, vector3)) < num2 && vector3 != Vector3.zero)
				{
					quaternion2 = Quaternion.LookRotation(vector3);
				}
				else
				{
					Vector3 axis = Vector3.Cross(vector2, vector3);
					quaternion2 = Quaternion.AngleAxis(num2, axis) * Body.rotation;
				}
				selfRotation = quaternion2;
			}
			switch (moveMode)
			{
			case MoveMode.TowardCurve:
				position2 = MoveForward(position, selfRotation, num);
				if (Vector3.Distance(vector, position) < 0.3f)
				{
					position2 = vector;
				}
				break;
			case MoveMode.SetPosition:
				position2 = vector;
				break;
			case MoveMode.EaseFollow:
			{
				Vector3 vector4 = (vector - position) * followEase;
				if (vector4.magnitude > num)
				{
					vector4 = vector4.normalized * num;
				}
				position2 = position + vector4;
				break;
			}
			case MoveMode.Lerp:
				position2 = Vector3.Lerp(position, vector, LerpRatio);
				break;
			case MoveMode.MoveTowards:
				position2 = Vector3.MoveTowards(position, vector, num);
				break;
			case MoveMode.MoveTowardsAndLerp:
				position2 = Vector3.MoveTowards(position, Vector3.Lerp(position, vector, LerpRatio), num);
				break;
			case MoveMode.SmoothDamp:
				position2 = Vector3.SmoothDamp(position, vector, ref velocity, vector3.magnitude / speed);
				break;
			}
			if (useTowardCurveWithStop && (towardTarget == null || towardTarget.BindChar == null || !towardTarget.Alive))
			{
				position2 = position;
			}
			if (onlyFollowMove || towardTarget == null || towardTarget.BindChar == null || !towardTarget.Alive)
			{
				selfRotation = quaternion;
			}
		}
		else
		{
			onlyFollowMove = false;
			position2 = MoveForward(position, selfRotation, num);
		}
		if (needPosition)
		{
			Body.position = position2;
		}
		Body.rotation = selfRotation;
	}

	private Vector3 MoveForward(Vector3 selfPosition, Quaternion selfRotation, float maxDistance)
	{
		Vector3 zero = Vector3.zero;
		if (_bulletData?.hitStrikeTrigger == 2 && Physics.Raycast(selfPosition, selfRotation * Vector3.forward, out var hitInfo, maxDistance, SCENE_BLOCK_MASK_SCENE_AND_TERRAIN))
		{
			return hitInfo.point;
		}
		return selfPosition + selfRotation * Vector3.forward * maxDistance;
	}

	private bool checkSuffererInterval(DCombater sufferer)
	{
		if (BulletData != null && sufferer != null)
		{
			if (_sufferers.TryGetValue(sufferer, out var value))
			{
				if (allowMultiHit)
				{
					return value + multiHitInterval <= _time;
				}
				return false;
			}
			return true;
		}
		return false;
	}
}
