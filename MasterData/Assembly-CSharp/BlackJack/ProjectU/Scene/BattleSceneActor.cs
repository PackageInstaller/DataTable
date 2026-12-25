using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Drama;
using BlackJack.ProjectU.Utility;
using DG.Tweening;
using UnityEngine;

namespace BlackJack.ProjectU.Scene;

public class BattleSceneActor : SceneActorBase
{
	private enum EObj
	{
		MorphAnimation
	}

	private readonly List<AudioPlayUtility.AudioState> m_switchList = new List<AudioPlayUtility.AudioState>();

	private readonly Dictionary<int, long> m_bufDict = new Dictionary<int, long>();

	protected ActorMorphEyeController m_eyeCtrl;

	protected ActorMorphMouthController m_mouthCtrl;

	protected ActorMorphEventQueueHandler m_morphEventHandler = new ActorMorphEventQueueHandler();

	private List<Transform> m_divineWeaponEffect;

	private List<int> m_disableBufInstanceIdList;

	public ActorMorphAnimator MorphAnimator { get; private set; }

	public bool IsStun { get; set; }

	public bool IsGuardIdle { get; set; }

	public bool IsMoving { get; set; }

	public bool IsCancelMoveAction { get; set; }

	protected void OnAnimatorMove()
	{
		AnimatorMove(AnimCtrl, gameObject);
	}

	protected void AnimatorMove(AnimController p1, GameObject p2)
	{
		if (!(p2 == null) && p1 != null && p1.rootMotionEnabled)
		{
			Vector3 rootMotionDeltaPos = p1.rootMotionDeltaPos;
			if (!((double)rootMotionDeltaPos.magnitude <= 1E-05))
			{
				float rootMotionRatioXZ = p1.rootMotionRatioXZ;
				rootMotionRatioXZ = (((double)Mathf.Abs(rootMotionRatioXZ) > 0.0001) ? rootMotionRatioXZ : 0f);
				float rootMotionRatioY = p1.rootMotionRatioY;
				rootMotionRatioY = (((double)Mathf.Abs(rootMotionRatioY) > 0.0001) ? rootMotionRatioY : 0f);
				Vector3 physicsGroundPosition = SceneUtility.GetPhysicsGroundPosition(p2.transform.position);
				Vector3 vector = new Vector3(rootMotionDeltaPos.x * rootMotionRatioXZ / p2.transform.localScale.x, rootMotionDeltaPos.y * rootMotionRatioY / p2.transform.localScale.y, rootMotionDeltaPos.z * rootMotionRatioXZ / p2.transform.localScale.z);
				p2.transform.position = physicsGroundPosition + vector;
				p2.transform.rotation = p1.rootMotionTargetRotation;
			}
		}
	}

	protected override void Update()
	{
		base.Update();
		m_morphEventHandler.Tick(Time.deltaTime);
	}

	public override void Initialize(BattleActorInfo p1, bool p2 = true)
	{
		base.Initialize(p1, p2);
		InitInventoryContainer();
		InitActorDivineWeapon();
		PostInitBattleSceneActor();
		SceneActorMaterialHandle.IsActionEnd = false;
		TryUpdateActorBuffState();
	}

	public override void UnInitialize()
	{
		base.UnInitialize();
		IsMoving = false;
		IsStun = false;
		IsGuardIdle = false;
		IsCancelMoveAction = false;
		foreach (KeyValuePair<int, long> item in m_bufDict)
		{
			Singleton<BattleSceneEffectManager>.Instance.RemoveEffect(item.Value);
		}
		m_bufDict.Clear();
		if (m_divineWeaponEffect == null)
		{
			return;
		}
		foreach (Transform item2 in m_divineWeaponEffect)
		{
			Singleton<ParticleManager>.Instance._0024Ipb(item2);
		}
		m_divineWeaponEffect = null;
	}

	public void SetMorphEventQueue(string p1)
	{
		m_morphEventHandler.Set(p1);
	}

	public void HandleMorphEventQueue()
	{
		m_morphEventHandler.Handle();
	}

	public void EndMorphEventQueue()
	{
		m_morphEventHandler.HandleToEndImmediately();
	}

	public void PlayMorphAnimation(string p1, float p2)
	{
		if (!(MorphAnimator == null))
		{
			MorphAnimator.Play(p1, p2);
		}
	}

	public void ResetMorphAnimation()
	{
		if (!(MorphAnimator == null))
		{
			MorphAnimator.ResetState(0.2f);
		}
	}

	public void StartTalkMorphAnimation(bool p1, bool p2)
	{
		if (!(m_mouthCtrl == null))
		{
			m_mouthCtrl.StartTalk(p1, p2);
		}
	}

	public void StopTalkMorphAnimation()
	{
		if (!(m_mouthCtrl == null))
		{
			m_mouthCtrl.StopTalk();
		}
	}

	public void Move(Vector3 p1, float p2)
	{
		DOTween.To(() => transform.position, (Vector3 vector) =>
		{
			transform.position = new Vector3(vector.x, transform.position.y, vector.z);
		}, transform.position + p1, p2);
	}

	public override void ShowOrHideActor(bool p1, bool p2 = false)
	{
		if (SceneActorMaterialHandle.IsGray)
		{
			bool isGray = BattleActorInfo._0024Qub();
			SceneActorMaterialHandle.IsGray = isGray;
		}
		else if (p1)
		{
			SceneActorMaterialHandle.Transparent = (p2 ? SceneActorMaterialHandle.TransparentStruct.ImmediatelyShow : SceneActorMaterialHandle.TransparentStruct.GraduallyShow);
		}
		else
		{
			SceneActorMaterialHandle.Transparent = (p2 ? SceneActorMaterialHandle.TransparentStruct.ImmediatelyHide : SceneActorMaterialHandle.TransparentStruct.GraduallyHide);
		}
	}

	public void ShowOrHideActorInCombatImmediately(bool p1)
	{
		SceneActorMaterialHandle.Transparent = (p1 ? SceneActorMaterialHandle.TransparentStruct.ImmediatelyForceShowInCombat : SceneActorMaterialHandle.TransparentStruct.ImmediatelyForceHideInCombat);
	}

	public override void ShowOrHideActorEffect(bool p1)
	{
		foreach (KeyValuePair<int, long> item in m_bufDict)
		{
			Singleton<BattleSceneEffectManager>.Instance.ShowOrHideEffect(item.Value, p1);
		}
	}

	public override void AttachBuf(int p1, int p2 = 0)
	{
		if (IsDead)
		{
			return;
		}
		Buf buf = BattleActorInfo._0024Iub(p1);
		ConfigDataActorBufInfo configDataActorBufInfo = ConfigDataLoader.Instance.GetConfigDataActorBufInfo(buf.BufId);
		if (configDataActorBufInfo == null)
		{
			Debug.LogErrorFormat("Missing BufId {0}", buf.BufId);
			return;
		}
		if (!BattleLocalManager.Instance.needSkipPerform && BattleHelper._0024Xvb(ActorId))
		{
			if (configDataActorBufInfo.AddEffect != 0)
			{
				Singleton<BattleSceneEffectManager>.Instance.PlayEfx(new EfxOptions
				{
					EfxId = configDataActorBufInfo.AddEffect,
					ActorId = ActorId,
					Offset = Vector3.zero,
					OwnerActorId = p2
				});
			}
			if (!string.IsNullOrEmpty(configDataActorBufInfo.AddSound))
			{
				AudioPlayUtility.Play3DSound(configDataActorBufInfo.AddSound, soundRoot);
			}
		}
		if (configDataActorBufInfo.LoopEffect != 0)
		{
			if (!m_bufDict.ContainsKey(buf.BufInstanceId))
			{
				MapType mapType = MapType.E_MAIN;
				if (configDataActorBufInfo.DisplayEffectInShow)
				{
					mapType = MapType.E_MAX;
				}
				long value = Singleton<BattleSceneEffectManager>.Instance.PlayEfx(new EfxOptions
				{
					EfxId = configDataActorBufInfo.LoopEffect,
					ActorId = ActorId,
					Offset = Vector3.zero,
					AddActorContainer = true,
					MapType = mapType,
					OwnerActorId = p2
				});
				m_bufDict.Add(buf.BufInstanceId, value);
			}
		}
		else
		{
			if (configDataActorBufInfo.LevelLoopEffectList.Count <= 0 || m_bufDict.ContainsKey(buf.BufInstanceId))
			{
				return;
			}
			int num = buf.Level - 1;
			if (num >= 0)
			{
				int valueSafelyByLast = configDataActorBufInfo.LevelLoopEffectList.GetValueSafelyByLast(num, 0);
				MapType mapType2 = MapType.E_MAIN;
				if (configDataActorBufInfo.DisplayEffectInShow)
				{
					mapType2 = MapType.E_MAX;
				}
				long value2 = Singleton<BattleSceneEffectManager>.Instance.PlayEfx(new EfxOptions
				{
					EfxId = valueSafelyByLast,
					ActorId = ActorId,
					Offset = Vector3.zero,
					AddActorContainer = true,
					MapType = mapType2,
					OwnerActorId = p2
				});
				m_bufDict.Add(buf.BufInstanceId, value2);
			}
		}
	}

	public void RefreshBufEffectAfterChangeScene()
	{
		if (IsDead || ActorType == ActorType.FaBaoActor)
		{
			return;
		}
		m_bufDict.Clear();
		if (BattleActorInfo.Bufs == null)
		{
			return;
		}
		foreach (Buf buf in BattleActorInfo.Bufs)
		{
			ConfigDataActorBufInfo configDataActorBufInfo = ConfigDataLoader.Instance.GetConfigDataActorBufInfo(buf.BufId);
			if (configDataActorBufInfo == null)
			{
				continue;
			}
			if (configDataActorBufInfo.LoopEffect != 0)
			{
				if (m_bufDict.ContainsKey(buf.BufInstanceId))
				{
					break;
				}
				MapType mapType = MapType.E_MAIN;
				if (configDataActorBufInfo.DisplayEffectInShow)
				{
					mapType = MapType.E_MAX;
				}
				long value = Singleton<BattleSceneEffectManager>.Instance.PlayEfx(new EfxOptions
				{
					EfxId = configDataActorBufInfo.LoopEffect,
					ActorId = ActorId,
					Offset = Vector3.zero,
					AddActorContainer = true,
					MapType = mapType
				});
				m_bufDict.Add(buf.BufInstanceId, value);
			}
			else if (configDataActorBufInfo.LevelLoopEffectList.Count > 0)
			{
				if (m_bufDict.ContainsKey(buf.BufInstanceId))
				{
					break;
				}
				int num = buf.Level - 1;
				if (num < 0)
				{
					break;
				}
				int valueSafelyByLast = configDataActorBufInfo.LevelLoopEffectList.GetValueSafelyByLast(num, 0);
				MapType mapType2 = MapType.E_MAIN;
				if (configDataActorBufInfo.DisplayEffectInShow)
				{
					mapType2 = MapType.E_MAX;
				}
				long value2 = Singleton<BattleSceneEffectManager>.Instance.PlayEfx(new EfxOptions
				{
					EfxId = valueSafelyByLast,
					ActorId = ActorId,
					Offset = Vector3.zero,
					AddActorContainer = true,
					MapType = mapType2
				});
				m_bufDict.Add(buf.BufInstanceId, value2);
			}
		}
	}

	public override void DetachBuf(int p1, int p2)
	{
		ConfigDataActorBufInfo configDataActorBufInfo = ConfigDataLoader.Instance.GetConfigDataActorBufInfo(p2);
		Vector3? vector = null;
		Quaternion rotation = Quaternion.identity;
		if (m_bufDict.ContainsKey(p1))
		{
			if (configDataActorBufInfo != null && configDataActorBufInfo.FuncType == BufFuncType.BufFuncType_CreateAreaBySelfLocation && configDataActorBufInfo.LoopEffect != 0 && configDataActorBufInfo.RemoveEffect != 0)
			{
				ConfigDataCharacterEffectInfo configDataCharacterEffectInfo = ConfigDataLoader.Instance.GetConfigDataCharacterEffectInfo(configDataActorBufInfo.LoopEffect);
				ConfigDataCharacterEffectInfo configDataCharacterEffectInfo2 = ConfigDataLoader.Instance.GetConfigDataCharacterEffectInfo(configDataActorBufInfo.RemoveEffect);
				if (configDataCharacterEffectInfo != null && configDataCharacterEffectInfo2 != null && !configDataCharacterEffectInfo.IsFollow && !configDataCharacterEffectInfo2.IsFollow)
				{
					Transform effect = Singleton<BattleSceneEffectManager>.Instance.GetEffect(m_bufDict.get_Item(p1));
					if (effect != null)
					{
						vector = effect.position;
						rotation = effect.rotation;
					}
				}
			}
			Singleton<BattleSceneEffectManager>.Instance.RemoveEffect(m_bufDict.get_Item(p1));
			m_bufDict.Remove(p1);
		}
		if (configDataActorBufInfo == null)
		{
			Debug.LogErrorFormat("Missing BufId {0}", p2);
		}
		else
		{
			if (BattleLocalManager.Instance.needSkipPerform)
			{
				return;
			}
			if (configDataActorBufInfo.RemoveEffect != 0)
			{
				long p3 = Singleton<BattleSceneEffectManager>.Instance.PlayEfx(new EfxOptions
				{
					EfxId = configDataActorBufInfo.RemoveEffect,
					ActorId = ActorId,
					Offset = Vector3.zero,
					AddActorContainer = true
				});
				if (vector.HasValue)
				{
					Transform effect2 = Singleton<BattleSceneEffectManager>.Instance.GetEffect(p3);
					if (effect2 != null)
					{
						effect2.position = vector.Value;
						effect2.rotation = rotation;
					}
				}
			}
			if (!string.IsNullOrEmpty(configDataActorBufInfo.RemoveSound))
			{
				AudioPlayUtility.Play3DSound(configDataActorBufInfo.RemoveSound, soundRoot);
			}
		}
	}

	public override void UpdateActorBufLevel(int p1)
	{
		if (IsDead)
		{
			return;
		}
		Buf buf = BattleActorInfo.Bufs.Find((Buf buf2) => buf2.BufInstanceId == p1);
		ConfigDataActorBufInfo configDataActorBufInfo = ConfigDataLoader.Instance.GetConfigDataActorBufInfo(buf.BufId);
		if (configDataActorBufInfo == null)
		{
			Debug.LogErrorFormat("Missing BufId {0}", buf.BufId);
		}
		else
		{
			if (configDataActorBufInfo.LevelLoopEffectList.Count <= 0)
			{
				return;
			}
			if (m_bufDict.ContainsKey(buf.BufInstanceId))
			{
				Singleton<BattleSceneEffectManager>.Instance.RemoveEffect(m_bufDict.get_Item(p1));
				m_bufDict.Remove(p1);
			}
			int num = buf.Level - 1;
			if (num >= 0)
			{
				int valueSafelyByLast = configDataActorBufInfo.LevelLoopEffectList.GetValueSafelyByLast(num, 0);
				MapType mapType = MapType.E_MAIN;
				if (configDataActorBufInfo.DisplayEffectInShow)
				{
					mapType = MapType.E_MAX;
				}
				long value = Singleton<BattleSceneEffectManager>.Instance.PlayEfx(new EfxOptions
				{
					EfxId = valueSafelyByLast,
					ActorId = ActorId,
					Offset = Vector3.zero,
					AddActorContainer = true,
					MapType = mapType
				});
				m_bufDict.Add(buf.BufInstanceId, value);
			}
		}
	}

	public override bool CanAirOnHit()
	{
		if (CharacterMotionParams != null)
		{
			if (CharacterMotionParams.m_airActs.Count > 0 && CharacterMotionParams.m_airDownActs.Count > 0 && CharacterMotionParams.m_airGetUpActs.Count > 0 && CharacterMotionParams.m_airLoopActs.Count > 0)
			{
				return CharacterMotionParams.m_airStrikeActs.Count > 0;
			}
			return false;
		}
		return false;
	}

	public void FocuGrid(Grid2D? p1)
	{
		m_lockActorLookAtGrid = p1;
	}

	public void TryUpdateActorBuffState()
	{
		IsStun = IsActorStun();
		IsGuardIdle = BattleActorInfo._0024qub();
		UpdateStunState();
		UpdateGuardAttackState();
		UpdateStoneState();
	}

	public void TryUpdateActorBuffState(ActorBufBase p1)
	{
		if (p1._0024Ul(FightLogicFlag.FightLogicFlag_Stun) || p1._0024Ul(FightLogicFlag.FightLogicFlag_JinBi))
		{
			IsStun = true;
			UpdateStunState();
		}
		if ((p1._0024VK() == BufFuncType.BufFuncType_CanGuardAttack || p1._0024VK() == BufFuncType.BufFuncType_PassiveGuardAttack) && !p1._0024Nl())
		{
			IsGuardIdle = true;
			UpdateGuardAttackState();
		}
		UpdateStoneState();
	}

	public void ShowOrHideBuffEffect(int p1, bool p2)
	{
		if (m_bufDict.TryGetValue(p1, out var value))
		{
			Singleton<BattleSceneEffectManager>.Instance.ShowOrHideEffect(value, p2);
		}
	}

	public void TryUpdateBuffLoopEffect(List<int> p1)
	{
		m_disableBufInstanceIdList = p1;
		if (BattleActorInfo.Bufs == null)
		{
			return;
		}
		foreach (Buf buf in BattleActorInfo.Bufs)
		{
			ConfigDataActorBufInfo configDataActorBufInfo = ConfigDataLoader.Instance.GetConfigDataActorBufInfo(buf.BufId);
			if (configDataActorBufInfo == null || configDataActorBufInfo.LoopEffect == 0)
			{
				continue;
			}
			if (p1 != null && p1.Contains(buf.BufInstanceId))
			{
				if (m_bufDict.ContainsKey(buf.BufInstanceId))
				{
					Singleton<BattleSceneEffectManager>.Instance.RemoveEffect(m_bufDict.get_Item(buf.BufInstanceId));
					m_bufDict.Remove(buf.BufInstanceId);
				}
			}
			else
			{
				if (m_bufDict.ContainsKey(buf.BufInstanceId))
				{
					continue;
				}
				MapType mapType = MapType.E_MAIN;
				if (configDataActorBufInfo.DisplayEffectInShow)
				{
					mapType = MapType.E_MAX;
				}
				long num = Singleton<BattleSceneEffectManager>.Instance.PlayEfx(new EfxOptions
				{
					EfxId = configDataActorBufInfo.LoopEffect,
					ActorId = ActorId,
					Offset = Vector3.zero,
					AddActorContainer = true,
					MapType = mapType
				});
				Transform effect = Singleton<BattleSceneEffectManager>.Instance.GetEffect(num);
				if (effect != null)
				{
					BattleSceneUnitMaterialSet component = effect.GetComponent<BattleSceneUnitMaterialSet>();
					if (component != null)
					{
						component.SetMaterialByCamp(TeamUtility.IsHostCamp(ActorId));
					}
				}
				m_bufDict.Add(buf.BufInstanceId, num);
			}
		}
	}

	private bool IsActorStun()
	{
		foreach (ActorBufBase item in BattleActorInfo._0024oub())
		{
			if (m_disableBufInstanceIdList == null || !m_disableBufInstanceIdList.Contains(item._0024WK()))
			{
				return true;
			}
		}
		return false;
	}

	private void UpdateStunState()
	{
		if (BattleActorInfo._0024Qub())
		{
			return;
		}
		if (Singleton<BattleWithdrawManager>.Instance.isWithdrawing)
		{
			if (GetAnimatorParam("IsStun") != IsStun)
			{
				SetAnimatorParam("IsStun", IsStun);
			}
		}
		else
		{
			SetAnimatorParam("IsStun", IsStun);
		}
	}

	private void UpdateGuardAttackState()
	{
		if (!BattleActorInfo._0024Qub())
		{
			if (IsGuardIdle && AnimCtrl.CanReplaceClip("NormalIdle", "GuardIdle"))
			{
				SetClipOverrideName("NormalIdle", EIdleOverridePriority.GuardIdle, "GuardIdle");
			}
			else
			{
				ResetClipOverrideName("NormalIdle", EIdleOverridePriority.GuardIdle);
			}
		}
	}

	public void UpdateStoneState()
	{
		if (BattleActorInfo._0024Qub())
		{
			AnimCtrl.SetSpeed(EActorAnimSpeedPriority.Stone, 0f);
			SceneActorMaterialHandle.IsStone = true;
		}
		else
		{
			SceneActorMaterialHandle.IsStone = false;
			ResetAnimatorSpeed(EActorAnimSpeedPriority.Stone);
		}
	}

	protected virtual void PostInitBattleSceneActor()
	{
	}

	private void InitInventoryContainer()
	{
		GameObjectInventory component = GetComponent<GameObjectInventory>();
		if (component != null)
		{
			MorphAnimator = component.GetComponent<ActorMorphAnimator>(0);
			if (MorphAnimator != null)
			{
				MorphAnimator.Init();
			}
			m_eyeCtrl = component.GetComponent<ActorMorphEyeController>(0);
			if (m_eyeCtrl != null)
			{
				m_eyeCtrl.Init();
			}
			m_mouthCtrl = component.GetComponent<ActorMorphMouthController>(0);
			if (m_mouthCtrl != null)
			{
				m_mouthCtrl.Init();
			}
			m_morphEventHandler.Init(MorphAnimator, m_mouthCtrl);
		}
	}

	protected void InitActorDivineWeapon()
	{
		if (BattleActorInfo._0024fUb() <= 0 && !CharacterShowInfo.DivineWeaponEffectEnable)
		{
			return;
		}
		if (m_divineWeaponEffect == null)
		{
			m_divineWeaponEffect = new List<Transform>();
		}
		else
		{
			foreach (Transform item in m_divineWeaponEffect)
			{
				Singleton<ParticleManager>.Instance._0024Ipb(item);
			}
			m_divineWeaponEffect.Clear();
		}
		if (CharacterShowInfo.DivineWeaponEffectList == null || CharacterShowInfo.DivineWeaponEffectList.Count <= 0)
		{
			return;
		}
		foreach (int divineWeaponEffect in CharacterShowInfo.DivineWeaponEffectList)
		{
			EfxOptions p = new EfxOptions
			{
				EfxId = divineWeaponEffect,
				ActorId = ActorId,
				Offset = Vector3.zero,
				AddActorContainer = true
			};
			m_divineWeaponEffect.Add(Singleton<ParticleManager>.Instance._0024epb(p));
		}
	}

	public void PlayDeathSound(string p1)
	{
		AudioPlayUtility.PlaySoundIndependently(p1);
	}

	public void PlayQingGongEfx(int p1)
	{
		DramaSequence dramaSequence = new DramaSequence();
		if (dramaSequence.CreateDrama(DramaBase.E_DramaType.E_PlayEfx) is DramaPlayEfx dramaPlayEfx)
		{
			dramaPlayEfx.Set("efxId", p1);
			dramaPlayEfx.AddActorId(ActorId);
			dramaPlayEfx.ParseData();
		}
		DramaTimeline dramaTimeline = MonoSingleton<DramaManager>.Instance.CreateDramaTimeline();
		dramaTimeline.AddDramaSequence(dramaSequence);
		dramaTimeline.Start();
	}

	public void AddDramaKey(int p1)
	{
	}

	public void PlaySound(AnimationEvent p1)
	{
		m_switchList.Clear();
		m_switchList.Add(AudioPlayUtility.GetAudioState4ActorSign(BattleActorInfo.ActorSign));
		AudioPlayUtility.Play3DSound(p1.stringParameter, soundRoot, m_switchList);
	}

	public void PlayStepSound(AnimationEvent p1)
	{
		if (!AnimCtrl.IsInTransition(0))
		{
			BattleGridInfo gridInfo = Singleton<BattleSceneManager>.Instance.BattleMapInfo.GetGridInfo(BattleActorInfo.RawLocation.m_x, BattleActorInfo.RawLocation.m_y);
			m_switchList.Clear();
			m_switchList.Add(AudioPlayUtility.GetAudioState4ActorAction(p1.intParameter));
			m_switchList.Add(AudioPlayUtility.GetAudioState4ActorBody(BattleActorInfo.CharacterShowInfo.BodyType));
			m_switchList.Add(AudioPlayUtility.GetAudioState4ActorFoot(BattleActorInfo.CharacterShowInfo.FootType));
			m_switchList.Add(AudioPlayUtility.GetAudioState4GridType(gridInfo.GridType));
			AudioPlayUtility.Play3DSound(p1.stringParameter, soundRoot, m_switchList);
		}
	}
}
