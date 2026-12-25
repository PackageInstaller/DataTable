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

	public void SetPendingSummon(bool p1)
	{
		IsPendingSummon = p1;
		UpdateVisible();
	}

	public override void Initialize(BattleActorInfo p1, bool p2 = true)
	{
		base.Initialize(p1, p2);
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
		if (!BattleLocalManager.Instance.needSkipPerform)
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

	public override void DetachBuf(int p1, int p2)
	{
		if (m_bufDict.ContainsKey(p1))
		{
			Singleton<BattleSceneEffectManager>.Instance.RemoveEffect(m_bufDict.get_Item(p1));
			m_bufDict.Remove(p1);
		}
		ConfigDataActorBufInfo configDataActorBufInfo = ConfigDataLoader.Instance.GetConfigDataActorBufInfo(p2);
		if (configDataActorBufInfo == null)
		{
			Debug.LogErrorFormat("Missing BufId {0}", p2);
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

	public void EventOnChangeMaterial(SceneActorMaterialHandle.ActorMaterialType p1, float p2, params object[] p3)
	{
		switch (p1)
		{
		case SceneActorMaterialHandle.ActorMaterialType.Normal:
		case SceneActorMaterialHandle.ActorMaterialType.Black:
			ShowOrHideActor(p1: true);
			break;
		case SceneActorMaterialHandle.ActorMaterialType.Transparent:
			ShowOrHideActor(p1: false);
			break;
		}
	}

	public override void ShowOrHideActor(bool p1, bool p2 = false)
	{
		bool flag = p1 && IsVisible && !m_isDead && !IsPendingSummon;
		if (gameObject.activeInHierarchy != flag)
		{
			gameObject.SetActiveSafely(flag);
			if (flag && BattleActorFacilitie != null && BattleActorFacilitie.CurrentState != null)
			{
				PlayAnimation(BattleActorFacilitie.CurrentState.Config.Animation, p2: false, 0f, 1f);
			}
		}
	}

	public void UpdateVisible()
	{
		ShowOrHideActor(IsVisible, p2: true);
	}

	public override void AdjustActorPhysicsHeight()
	{
		SetActorPosition(SceneUtility.GetPhysicsPosition(transform.position, 1 << LayerMask.NameToLayer("Terrain")));
	}

	public void PlaySound(AnimationEvent p1)
	{
		AudioPlayUtility.Play3DSound(p1.stringParameter, soundRoot);
	}
}
