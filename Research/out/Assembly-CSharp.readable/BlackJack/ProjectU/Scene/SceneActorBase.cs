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

	public virtual void Initialize(BattleActorInfo p1, bool p2 = true)
	{
		if (p1 == null)
		{
			throw new ArgumentNullException("battleActorInfo");
		}
		BattleActorInfo = p1;
		ActorId = BattleActorInfo.ActorId;
		Initialize(p1.CharacterId, BattleActorInfo.BattleActor._0024NjC(), BattleActorInfo.BattleActor._0024JJC(), p1.CharacterShowId);
		InitCharacterMotions();
		InitDramaContainer();
		SetActorPosition(BattleActorInfo.Location, p2: true);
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
			DramaContainer._0024vUb();
			DramaContainer = null;
		}
	}

	protected DramaContainer InitDramaContainer(GameObject p1, GameObject p2)
	{
		DramaContainer orAddComponent = p1.GetOrAddComponent<DramaContainer>();
		DramaSequenceAnimationWrap[] componentsInChildren = p2.GetComponentsInChildren<DramaSequenceAnimationWrap>();
		orAddComponent._0024UUb(componentsInChildren);
		return orAddComponent;
	}

	protected virtual void InitCharacterMotions()
	{
		string motionSettingPath = CharacterShowInfo.MotionSettingPath;
		if (!string.IsNullOrEmpty(motionSettingPath))
		{
			if (CharacterMotionsSetting.LowMemory)
			{
				CharacterMotionsSettingWithClipName characterMotionsSettingWithClipName = ResourceManager.Instance.LoadAssetSync<CharacterMotionsSettingWithClipName>(CharacterMotionsSettingWithClipName._0024JTb(motionSettingPath));
				CharacterMotionsSetting characterMotionParams = characterMotionsSettingWithClipName._0024kTb();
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

	protected void InitAnimationClipList(AnimController p1, CharacterMotionsSetting p2, bool p3)
	{
		if (p1 != null && p2 != null)
		{
			p1.InitAnimationClipList(p2.m_animationClips, p3, p2.m_clipsPathList);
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

	public float LookAtGrid2D(Grid2D p1, int p2 = 0, bool p3 = false)
	{
		if (Grid2D._0024hFb(BattleActorInfo.RawLocation, p1))
		{
			return 0f;
		}
		Vector3 posFollowGrid2D = Singleton<BattleSceneManager>.Instance.BattleMapInfo.GetPosFollowGrid2D(p1);
		return UpdateActorPhysicalDir(posFollowGrid2D - transform.position, p2, p3);
	}

	public float UpdateActorPhysicalDir(Vector3 p1, int p2 = 0, bool p3 = false, bool p4 = false, Action p5 = null, bool p6 = false)
	{
		float num = 0f;
		if (m_lockActorLookAtGrid.HasValue)
		{
			Grid2D grid2D = Grid2D._0024KFb(m_lockActorLookAtGrid.Value, BattleActorInfo.RawLocation);
			p1.x = grid2D.m_x;
			p1.z = grid2D.m_y;
		}
		p1.y = 0f;
		if (p2 > 0)
		{
			Vector3 curEular = transform.eulerAngles;
			Vector3 eulerAngles = Quaternion.LookRotation(p1.normalized).eulerAngles;
			if (curEular.y - eulerAngles.y > 180f)
			{
				eulerAngles.y += 360f;
			}
			else if (eulerAngles.y - curEular.y > 180f)
			{
				curEular.y += 360f;
			}
			num = (float)p2 / 1000f;
			if (p4)
			{
				string text = ((curEular.y > eulerAngles.y) ? "Story_TurnLeft" : "Story_TurnRight");
				if (AnimCtrl.CanReplaceClip(ConstDefine.m_dummyStateName, text))
				{
					PlayDummyAnimation(text);
				}
				else
				{
					p4 = false;
				}
			}
			if (p6 && p5 != null)
			{
				p5();
			}
			DOTween.To(() => curEular, (Vector3 eulerAngles2) =>
			{
				transform.eulerAngles = eulerAngles2;
			}, eulerAngles, num).OnComplete(() =>
			{
				if (p4)
				{
					PlayAnimation("Idle.NormalIdle", p2: false, 0.2f);
				}
				if (p3)
				{
					SaveActorCurrentDir();
				}
				if (!p6 && p5 != null)
				{
					p5();
				}
			});
		}
		else
		{
			if (p1 != Vector3.zero)
			{
				transform.forward = p1;
			}
			if (p3)
			{
				SaveActorCurrentDir();
			}
			if (p5 != null)
			{
				p5();
			}
		}
		return num;
	}

	public void SaveActorCurrentDir()
	{
		BattleActorInfo.Dir = transform.forward;
	}

	public void SetActorPosition(Grid2D p1, bool p2 = false)
	{
		if (Singleton<BattleSceneManager>.Instance.BattleMapInfo != null)
		{
			Vector3 posFollowGrid2D = Singleton<BattleSceneManager>.Instance.BattleMapInfo.GetPosFollowGrid2D(p1);
			SetActorPosition(posFollowGrid2D, p2: true, p2);
			AdjustActorPhysicsHeight();
			UpdateBattleLine();
		}
	}

	public void ResumeActorNormalPosition(bool p1 = false)
	{
		SetActorPosition(BattleActorInfo.RawLocation, p1);
		UpdateActorPhysicalDir(BattleActorInfo.Dir);
		ResetScale();
		UpdateBattleLine();
	}

	public virtual void AdjustActorPhysicsHeight()
	{
		SetActorPosition(SceneUtility.GetPhysicsGroundPosition(transform.position));
		UpdateBattleLine();
	}

	public void UpdateBattleLine(float p1)
	{
		CancelInvoke("UpdateBattleLine");
		Invoke("UpdateBattleLine", p1);
	}

	private void UpdateBattleLine()
	{
		if (Singleton<BattleLineHandler>.HasInstance && BoneBinder != null)
		{
			Vector3 position = BoneBinder._0024rUb(CharacterSocketType.CharacterSocketType_Head).position;
			Singleton<BattleLineHandler>.Instance.UpdateLinePos(ActorId, position);
		}
	}

	public virtual bool CanAirOnHit()
	{
		return false;
	}

	public virtual void ShowOrHideActor(bool p1, bool p2 = false)
	{
		gameObject.SetActiveSafely(p1);
	}

	public virtual void AttachBuf(int p1, int p2 = 0)
	{
	}

	public virtual void DetachBuf(int p1, int p2)
	{
	}

	public virtual void UpdateActorBufLevel(int p1)
	{
	}

	public virtual void ShowOrHideActorEffect(bool p1)
	{
	}

	public void SetHorizontalMotionRootRatio(float p1)
	{
		AnimCtrl.rootMotionRatioXZ = p1;
	}

	public void SetVerticalMotionRootRatio(float p1)
	{
		AnimCtrl.rootMotionRatioY = p1;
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

	public CharacterMotion GetCharacterMotion(string p1)
	{
		if (CharacterMotionParams == null)
		{
			return null;
		}
		foreach (CharacterMotion motion in CharacterMotionParams.m_motions)
		{
			if (motion.m_animationClipName == p1)
			{
				return motion;
			}
		}
		return null;
	}

	public virtual void UpdateTeamCampInfo()
	{
	}

	public virtual float PlayDummyAnimation(string p1, bool p2 = false, float p3 = 0f, EDummyReturnType p4 = EDummyReturnType.None)
	{
		return AnimCtrl.PlayDummyClip(p1, p2, p3, p4);
	}

	public void SetClipOverrideName(string p1, EIdleOverridePriority p2, string p3)
	{
		AnimCtrl.SetClipOverrideName(p1, p2, p3);
	}

	public void ResetClipOverrideName(string p1, EIdleOverridePriority p2)
	{
		AnimCtrl.ResetClipOverrideName(p1, p2);
	}

	public void SetMoveSpeedRate(float p1)
	{
		m_moveSpeedRate = p1;
	}

	public void ResetMoveSpeedRate()
	{
		m_moveSpeedRate = 1f;
	}

	public bool ReplaceOverClipToInit(string p1)
	{
		return AnimCtrl.ReplaceOverClipToInit(p1);
	}

	public void SetAnimatorTrigger(string p1)
	{
		AnimCtrl.SetTrigger(p1);
	}

	public void ResetAnimatorTrigger(string p1)
	{
		AnimCtrl.ResetTrigger(p1);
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

	public void SetAnimatorParam(string p1, bool p2)
	{
		AnimCtrl.SetParam(p1, p2);
	}

	public bool GetAnimatorParam(string p1)
	{
		return AnimCtrl.GetParam(p1);
	}

	public void SetAnimatorParam(string p1, float p2)
	{
		AnimCtrl.SetParam(p1, p2);
	}

	public void RegisterAnimChanged(Action p1)
	{
		AnimCtrl.RegisterAnimChanged(p1);
	}

	public void UnRegisterAnimChanged(Action p1)
	{
		AnimCtrl.UnRegisterAnimChanged(p1);
	}

	public bool IsCurAnimatorStateName(string p1, int p2)
	{
		return AnimCtrl.IsCurAnimatorStateName(p1, p2);
	}

	public void SetAnimatorSpeed(EActorAnimSpeedPriority p1, float p2)
	{
		AnimCtrl.SetSpeed(p1, p2);
	}

	public void ResetAnimatorSpeed(EActorAnimSpeedPriority p1)
	{
		if (p1 == EActorAnimSpeedPriority.Stone)
		{
			AnimCtrl.SetSpeed(p1, 1f);
		}
		AnimCtrl.ResetSpeed(p1);
	}

	public void SetDramaAnimationSpeed(float p1, float p2)
	{
		AnimCtrl.SetDramaAnimationSpeed(p1, p2);
	}
}
