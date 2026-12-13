using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Resource;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Drama;
using BlackJack.ProjectU.Utility;
using DG.Tweening;
using UnityEngine;

namespace BlackJack.ProjectU.Scene;

public class SceneActorBase : ActorBase
{
	protected Grid2D? m_lockActorLookAtGrid;

	protected float m_moveSpeedRate = 1f;

	protected bool m_isDead;

	protected bool m_isDying;

	public virtual bool IsVisible
	{
		get
		{
			if (BattleActorInfo != null)
			{
				return BattleActorInfo.IsVisible;
			}
			return true;
		}
	}

	public virtual ActorType ActorType => ActorType.Actor;

	public BattleActorInfo BattleActorInfo { get; protected set; }

	public virtual bool canPushBack
	{
		get
		{
			if (CharacterInfo != null)
			{
				return !CharacterInfo.CannotHitBack;
			}
			return false;
		}
	}

	public virtual bool canRotate
	{
		get
		{
			if (CharacterInfo != null)
			{
				return !CharacterInfo.CannotRotate;
			}
			return false;
		}
	}

	public virtual DramaContainer DramaContainer { get; protected set; }

	public virtual CharacterMotionsSetting CharacterMotionParams { get; protected set; }

	public float MoveSpeedRate => m_moveSpeedRate;

	public virtual bool IsDead
	{
		get
		{
			return m_isDead;
		}
		set
		{
			m_isDead = value;
			if (SceneActorMaterialHandle != null)
			{
				SceneActorMaterialHandle.IsDead = value;
			}
		}
	}

	public virtual bool IsDying
	{
		get
		{
			return m_isDying;
		}
		set
		{
			m_isDying = value;
		}
	}

	public virtual bool playDead => true;

	public virtual void Initialize(BattleActorInfo _1, bool _1 = true)
	{
		if (_1 == null)
		{
			throw new ArgumentNullException("battleActorInfo");
		}
		BattleActorInfo = _1;
		ActorId = BattleActorInfo.ActorId;
		Initialize(_1.CharacterId, BattleActorInfo.BattleActor._0024RiC(), BattleActorInfo.BattleActor._0024NIC(), _1.CharacterShowId);
		InitCharacterMotions();
		InitDramaContainer();
		SetActorPosition(BattleActorInfo.Location, _1: true);
		UpdateActorPhysicalDir(BattleActorInfo.Dir);
	}

	public override void UnInitialize()
	{
		base.UnInitialize();
		UnInitDramaContainer();
		UnInitCharacterMotions();
		m_lockActorLookAtGrid = null;
		m_isDead = false;
		m_isDying = false;
	}

	protected override AnimController CreateAnimController()
	{
		Animator component = gameObject.GetComponent<Animator>();
		if (component != null)
		{
			return new AnimControllerOverride(component);
		}
		return base.CreateAnimController();
	}

	protected virtual void InitDramaContainer()
	{
		DramaContainer = InitDramaContainer(gameObject, gameObject);
	}

	protected virtual void UnInitDramaContainer()
	{
		if (DramaContainer != null)
		{
			DramaContainer._0024Nub();
			DramaContainer = null;
		}
	}

	protected DramaContainer InitDramaContainer(GameObject _1, GameObject _1)
	{
		DramaContainer orAddComponent = _1.GetOrAddComponent<DramaContainer>();
		DramaSequenceAnimationWrap[] componentsInChildren = _1.GetComponentsInChildren<DramaSequenceAnimationWrap>();
		orAddComponent._0024nub(componentsInChildren);
		return orAddComponent;
	}

	protected virtual void InitCharacterMotions()
	{
		string motionSettingPath = CharacterShowInfo.MotionSettingPath;
		if (!string.IsNullOrEmpty(motionSettingPath))
		{
			if (CharacterMotionsSetting.LowMemory)
			{
				CharacterMotionsSettingWithClipName characterMotionsSettingWithClipName = ResourceManager.Instance.LoadAssetSync<CharacterMotionsSettingWithClipName>(CharacterMotionsSettingWithClipName._0024ctb(motionSettingPath));
				CharacterMotionsSetting characterMotionParams = characterMotionsSettingWithClipName._0024Ctb();
				CharacterMotionParams = characterMotionParams;
				ResourceManager.Instance.UnloadAsset(characterMotionsSettingWithClipName);
			}
			else
			{
				CharacterMotionParams = Singleton<LoaderManager>.Instance.GetResource<CharacterMotionsSetting>(motionSettingPath);
			}
			InitAnimationClipList(AnimCtrl, CharacterMotionParams, CharacterMotionsSetting.LowMemory);
		}
	}

	protected virtual void UnInitCharacterMotions()
	{
		CharacterMotionParams = null;
	}

	protected void InitAnimationClipList(AnimController _1, CharacterMotionsSetting _1, bool _1)
	{
		if (_1 != null && _1 != null)
		{
			_1.InitAnimationClipList(_1.m_animationClips, _1, _1.m_clipsPathList);
		}
	}

	protected override void InitAndShowActor()
	{
		if (BattleActorInfo.IsVisible)
		{
			SceneActorMaterialHandle.Transparent = SceneActorMaterialHandle.TransparentStruct.ImmediatelyShow;
		}
		else
		{
			SceneActorMaterialHandle.InFogState = SceneActorMaterialHandle.FogState.ImmediatelyInFog;
		}
	}

	public float LookAtGrid2D(Grid2D _1, int _1 = 0, bool _1 = false)
	{
		if (Grid2D._0024bfb(BattleActorInfo.RawLocation, _1))
		{
			return 0f;
		}
		Vector3 posFollowGrid2D = Singleton<BattleSceneManager>.Instance.BattleMapInfo.GetPosFollowGrid2D(_1);
		return UpdateActorPhysicalDir(posFollowGrid2D - transform.position, _1, _1);
	}

	public float UpdateActorPhysicalDir(Vector3 _1, int _1 = 0, bool _1 = false, bool _1 = false, Action _1 = null, bool _1 = false)
	{
		float num = 0f;
		if (m_lockActorLookAtGrid.HasValue)
		{
			Grid2D grid2D = Grid2D._0024Efb(m_lockActorLookAtGrid.Value, BattleActorInfo.RawLocation);
			_1.x = grid2D.m_x;
			_1.z = grid2D.m_y;
		}
		_1.y = 0f;
		if (_1 > 0)
		{
			Vector3 curEular = transform.eulerAngles;
			Vector3 eulerAngles = Quaternion.LookRotation(_1.normalized).eulerAngles;
			if (curEular.y - eulerAngles.y > 180f)
			{
				eulerAngles.y += 360f;
			}
			else if (eulerAngles.y - curEular.y > 180f)
			{
				curEular.y += 360f;
			}
			num = (float)_1 / 1000f;
			if (_1)
			{
				string text = ((curEular.y > eulerAngles.y) ? "Story_TurnLeft" : "Story_TurnRight");
				if (AnimCtrl.CanReplaceClip(ConstDefine.m_dummyStateName, text))
				{
					PlayDummyAnimation(text);
				}
				else
				{
					_1 = false;
				}
			}
			if (_1 && _1 != null)
			{
				_1();
			}
			DOTween.To(() => curEular, (Vector3 eulerAngles2) =>
			{
				transform.eulerAngles = eulerAngles2;
			}, eulerAngles, num).OnComplete(() =>
			{
				if (_1)
				{
					PlayAnimation("Idle.NormalIdle", _1: false, 0.2f);
				}
				if (_1)
				{
					SaveActorCurrentDir();
				}
				if (!_1 && _1 != null)
				{
					_1();
				}
			});
		}
		else
		{
			if (_1 != Vector3.zero)
			{
				transform.forward = _1;
			}
			if (_1)
			{
				SaveActorCurrentDir();
			}
			if (_1 != null)
			{
				_1();
			}
		}
		return num;
	}

	public void SaveActorCurrentDir()
	{
		BattleActorInfo.Dir = transform.forward;
	}

	public void SetActorPosition(Grid2D _1, bool _1 = false)
	{
		if (Singleton<BattleSceneManager>.Instance.BattleMapInfo != null)
		{
			Vector3 posFollowGrid2D = Singleton<BattleSceneManager>.Instance.BattleMapInfo.GetPosFollowGrid2D(_1);
			SetActorPosition(posFollowGrid2D, _1: true, _1);
			AdjustActorPhysicsHeight();
			UpdateBattleLine();
		}
	}

	public void ResumeActorNormalPosition(bool _1 = false)
	{
		SetActorPosition(BattleActorInfo.RawLocation, _1);
		UpdateActorPhysicalDir(BattleActorInfo.Dir);
		ResetScale();
		UpdateBattleLine();
	}

	public virtual void AdjustActorPhysicsHeight()
	{
		SetActorPosition(SceneUtility.GetPhysicsGroundPosition(transform.position));
		UpdateBattleLine();
	}

	public void UpdateBattleLine(float _1)
	{
		CancelInvoke("UpdateBattleLine");
		Invoke("UpdateBattleLine", _1);
	}

	private void UpdateBattleLine()
	{
		if (Singleton<BattleLineHandler>.HasInstance && BoneBinder != null)
		{
			Vector3 position = BoneBinder._0024Jub(CharacterSocketType.CharacterSocketType_Head).position;
			Singleton<BattleLineHandler>.Instance.UpdateLinePos(ActorId, position);
		}
	}

	public virtual bool CanAirOnHit()
	{
		return false;
	}

	public virtual void ShowOrHideActor(bool _1, bool _1 = false)
	{
		gameObject.SetActiveSafely(_1);
	}

	public virtual void AttachBuf(int _1, int _1 = 0)
	{
	}

	public virtual void DetachBuf(int _1, int _1)
	{
	}

	public virtual void UpdateActorBufLevel(int _1)
	{
	}

	public virtual void ShowOrHideActorEffect(bool _1)
	{
	}

	public void SetHorizontalMotionRootRatio(float _1)
	{
		AnimCtrl.rootMotionRatioXZ = _1;
	}

	public void SetVerticalMotionRootRatio(float _1)
	{
		AnimCtrl.rootMotionRatioY = _1;
	}

	public void PlayAddFormationVoice()
	{
		string text = string.Empty;
		List<SceneActorBase> sceneActors = BattleSceneActorManager.Instance.GetSceneActors(ActorType.Actor);
		foreach (SpecifyFormationVoiceInfo specifyFormationVoice in CharacterShowInfo.SpecifyFormationVoiceList)
		{
			foreach (SceneActorBase item in sceneActors)
			{
				if (TeamUtility.IsSameTeam(ActorId, item.ActorId) && item.CharacterInfo.CharacterShowId == specifyFormationVoice.CharId)
				{
					text = specifyFormationVoice.Voice;
					break;
				}
			}
			if (!string.IsNullOrEmpty(text))
			{
				break;
			}
		}
		if (string.IsNullOrEmpty(text))
		{
			text = CharacterShowInfo.DefaultFormationVoice;
		}
		if (!string.IsNullOrEmpty(text))
		{
			AudioPlayUtility.Play3DSound(text, soundRoot);
		}
	}

	public CharacterMotion GetCharacterMotion(string _1)
	{
		if (CharacterMotionParams == null)
		{
			return null;
		}
		foreach (CharacterMotion motion in CharacterMotionParams.m_motions)
		{
			if (motion.m_animationClipName == _1)
			{
				return motion;
			}
		}
		return null;
	}

	public virtual void UpdateTeamCampInfo()
	{
	}

	public virtual float PlayDummyAnimation(string _1, bool _1 = false, float _1 = 0f, EDummyReturnType _1 = EDummyReturnType.None)
	{
		return AnimCtrl.PlayDummyClip(_1, _1, _1, _1);
	}

	public void SetClipOverrideName(string _1, EIdleOverridePriority _1, string _1)
	{
		AnimCtrl.SetClipOverrideName(_1, _1, _1);
	}

	public void ResetClipOverrideName(string _1, EIdleOverridePriority _1)
	{
		AnimCtrl.ResetClipOverrideName(_1, _1);
	}

	public void SetMoveSpeedRate(float _1)
	{
		m_moveSpeedRate = _1;
	}

	public void ResetMoveSpeedRate()
	{
		m_moveSpeedRate = 1f;
	}

	public bool ReplaceOverClipToInit(string _1)
	{
		return AnimCtrl.ReplaceOverClipToInit(_1);
	}

	public void SetAnimatorTrigger(string _1)
	{
		AnimCtrl.SetTrigger(_1);
	}

	public void ResetAnimatorTrigger(string _1)
	{
		AnimCtrl.ResetTrigger(_1);
	}

	public void ResetRootMotionRatio()
	{
		AnimCtrl.ResetRootMotionRatio();
	}

	public void SetRootMotionDisable()
	{
		AnimCtrl.rootMotionEnabled = false;
	}

	public void SetRootMotionEnable()
	{
		AnimCtrl.rootMotionEnabled = true;
	}

	public void SetAnimatorParam(string _1, bool _1)
	{
		AnimCtrl.SetParam(_1, _1);
	}

	public bool GetAnimatorParam(string _1)
	{
		return AnimCtrl.GetParam(_1);
	}

	public void SetAnimatorParam(string _1, float _1)
	{
		AnimCtrl.SetParam(_1, _1);
	}

	public void RegisterAnimChanged(Action _1)
	{
		AnimCtrl.RegisterAnimChanged(_1);
	}

	public void UnRegisterAnimChanged(Action _1)
	{
		AnimCtrl.UnRegisterAnimChanged(_1);
	}

	public bool IsCurAnimatorStateName(string _1, int _1)
	{
		return AnimCtrl.IsCurAnimatorStateName(_1, _1);
	}

	public void SetAnimatorSpeed(EActorAnimSpeedPriority _1, float _1)
	{
		AnimCtrl.SetSpeed(_1, _1);
	}

	public void ResetAnimatorSpeed(EActorAnimSpeedPriority _1)
	{
		if (_1 == EActorAnimSpeedPriority.Stone)
		{
			AnimCtrl.SetSpeed(_1, 1f);
		}
		AnimCtrl.ResetSpeed(_1);
	}

	public void SetDramaAnimationSpeed(float _1, float _1)
	{
		AnimCtrl.SetDramaAnimationSpeed(_1, _1);
	}
}
