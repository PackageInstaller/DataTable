using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.Scene;

public class BattleSceneFacilitie : SceneActorBase
{
	private BattleSceneUnitMaterialSet m_battleSceneUnitMaterialSet;

	private readonly Dictionary<int, long> m_bufDict = new Dictionary<int, long>();

	public bool IsPendingSummon { get; private set; }

	public override bool IsDead
	{
		get
		{
			return base.IsDead;
		}
		set
		{
			base.IsDead = value;
			this.SetActiveSafely(!value && !IsPendingSummon);
		}
	}

	public override bool IsVisible
	{
		get
		{
			bool flag = true;
			if (BattleActorFacilitie != null)
			{
				flag = !BattleActorFacilitie.InVisible;
			}
			bool flag2 = true;
			if (BattleActorInfo != null)
			{
				flag2 = BattleActorInfo.IsVisible;
			}
			return flag & flag2;
		}
	}

	private BattleActorFacilitie BattleActorFacilitie => BattleActorInfo.BattleActor as BattleActorFacilitie;

	public override ActorType ActorType => ActorType.Facilitie;

	public void SetPendingSummon(bool _1)
	{
		IsPendingSummon = _1;
		UpdateVisible();
	}

	public override void Initialize(BattleActorInfo _1, bool _1 = true)
	{
		base.Initialize(_1, _1);
		SceneActorMaterialHandle.EventOnValueChange += EventOnChangeMaterial;
		SceneActorMaterialHandle.IsActionEnd = false;
		if (BattleActorFacilitie != null && BattleActorFacilitie.CurrentState != null)
		{
			PlayAnimation(BattleActorFacilitie.CurrentState.Config.Animation);
		}
		m_battleSceneUnitMaterialSet = GetComponent<BattleSceneUnitMaterialSet>();
		if (m_battleSceneUnitMaterialSet != null)
		{
			if (TeamUtility.IsHostCamp(ActorId))
			{
				m_battleSceneUnitMaterialSet.SetMaterialToNormal();
			}
			else
			{
				m_battleSceneUnitMaterialSet.SetMaterialToDeBuff();
			}
		}
		UpdateVisible();
	}

	public override void UnInitialize()
	{
		base.UnInitialize();
		IsPendingSummon = false;
		foreach (KeyValuePair<int, long> item in m_bufDict)
		{
			Singleton<BattleSceneEffectManager>.Instance.RemoveEffect(item.Value);
		}
		m_bufDict.Clear();
		if (m_battleSceneUnitMaterialSet != null)
		{
			m_battleSceneUnitMaterialSet.SetMaterialToNormal();
			m_battleSceneUnitMaterialSet = null;
		}
	}

	protected override void UnInitMaterialHandle()
	{
		if (SceneActorMaterialHandle != null)
		{
			SceneActorMaterialHandle.EventOnValueChange -= EventOnChangeMaterial;
		}
		base.UnInitMaterialHandle();
	}

	public override void AttachBuf(int _1, int _1 = 0)
	{
		if (IsDead)
		{
			return;
		}
		Buf buf = BattleActorInfo._0024bTb(_1);
		ConfigDataActorBufInfo configDataActorBufInfo = ConfigDataLoader.Instance.GetConfigDataActorBufInfo(buf.BufId);
		if (configDataActorBufInfo == null)
		{
			Debug.LogErrorFormat("Missing BufId {0}", buf.BufId);
			return;
		}
		if (!BattleLocalManager.Instance.needSkipPerform)
		{
			if (configDataActorBufInfo.AddEffect != 0)
			{
				Singleton<BattleSceneEffectManager>.Instance.PlayEfx(new EfxOptions
				{
					EfxId = configDataActorBufInfo.AddEffect,
					ActorId = ActorId,
					Offset = Vector3.zero,
					OwnerActorId = _1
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
					OwnerActorId = _1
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
					OwnerActorId = _1
				});
				m_bufDict.Add(buf.BufInstanceId, value2);
			}
		}
	}

	public override void DetachBuf(int _1, int _1)
	{
		if (m_bufDict.ContainsKey(_1))
		{
			Singleton<BattleSceneEffectManager>.Instance.RemoveEffect(m_bufDict.get_Item(_1));
			m_bufDict.Remove(_1);
		}
		ConfigDataActorBufInfo configDataActorBufInfo = ConfigDataLoader.Instance.GetConfigDataActorBufInfo(_1);
		if (configDataActorBufInfo == null)
		{
			Debug.LogErrorFormat("Missing BufId {0}", _1);
		}
		else if (!BattleLocalManager.Instance.needSkipPerform)
		{
			if (configDataActorBufInfo.RemoveEffect != 0)
			{
				Singleton<BattleSceneEffectManager>.Instance.PlayEfx(new EfxOptions
				{
					EfxId = configDataActorBufInfo.RemoveEffect,
					ActorId = ActorId,
					Offset = Vector3.zero,
					AddActorContainer = true
				});
			}
			if (!string.IsNullOrEmpty(configDataActorBufInfo.RemoveSound))
			{
				AudioPlayUtility.Play3DSound(configDataActorBufInfo.RemoveSound, soundRoot);
			}
		}
	}

	public void EventOnChangeMaterial(SceneActorMaterialHandle.ActorMaterialType _1, float _1, params object[] _1)
	{
		switch (_1)
		{
		case SceneActorMaterialHandle.ActorMaterialType.Normal:
		case SceneActorMaterialHandle.ActorMaterialType.Black:
			ShowOrHideActor(true, false);
			break;
		case SceneActorMaterialHandle.ActorMaterialType.Transparent:
			ShowOrHideActor(false, false);
			break;
		}
	}

	public override void ShowOrHideActor(bool _1, bool _1 = false)
	{
		bool flag = _1 && IsVisible && !m_isDead && !IsPendingSummon;
		if (gameObject.activeInHierarchy != flag)
		{
			gameObject.SetActiveSafely(flag);
			if (flag && BattleActorFacilitie != null && BattleActorFacilitie.CurrentState != null)
			{
				PlayAnimation(BattleActorFacilitie.CurrentState.Config.Animation, _1: false, 0f, 1f);
			}
		}
	}

	public void UpdateVisible()
	{
		ShowOrHideActor(IsVisible, _1: true);
	}

	public override void AdjustActorPhysicsHeight()
	{
		SetActorPosition(SceneUtility.GetPhysicsPosition(transform.position, 1 << LayerMask.NameToLayer("Terrain")));
	}

	public void PlaySound(AnimationEvent _1)
	{
		AudioPlayUtility.Play3DSound(_1.stringParameter, soundRoot);
	}
}
