using System.Collections.Generic;
using System.Threading;
using Azur.Gameplay.Table;
using Cysharp.Threading.Tasks;
using Lens.Framework;
using Lens.Gameplay.Utility.LookAt.FinalIK;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.Common;

public class PersonalState : BaseState
{
	private bool m_leave;

	private float? leaveDuration = 0f;

	private float elapsedTime;

	private CancellationTokenSource cancellationTokenSource;

	private UniTask animTask = UniTask.CompletedTask;

	private List<int> mediaEffectIdList = new List<int>();

	private bool isLeaved;

	private bool isPlayEnd;

	private int curIndex = -1;

	public override void Initialize(EntityHandle entity)
	{
		base.Initialize(entity);
	}

	public override void OnUpdate()
	{
		base.OnUpdate();
		if (!m_entity.GetEntity<AliveEntity>().data.isMainControl)
		{
			return;
		}
		if (m_entity.GetEntity<AliveEntity>().data.characterControlProperty.GetMovementDirection() != Vector3.zero)
		{
			if (m_entity.GetEntity<AliveEntity>().data.onWalk)
			{
				m_entity.GetEntity<AliveEntity>().data.animator.CrossFadeInFixedTime("Walk", 0.1f);
			}
			else
			{
				m_entity.GetEntity<AliveEntity>().data.animator.CrossFadeInFixedTime("Run", 0.1f);
			}
			m_entity.GetEntity<AliveEntity>().state.ChangeState(EFsmStateType.Run);
		}
		elapsedTime += TimeManager.localDeltaTime;
		if (elapsedTime >= leaveDuration)
		{
			isPlayEnd = true;
			m_entity.GetEntity<AliveEntity>().state.ChangeState(EFsmStateType.Idle);
		}
	}

	public override void OnFixedUpdate()
	{
	}

	public override bool CanEnter(long stateId)
	{
		return true;
	}

	private void OnLeave()
	{
	}

	public override void Leave(long toStateId)
	{
		base.Leave(toStateId);
		leaveDuration = null;
		elapsedTime = 0f;
		if (!m_entity.GetEntity<AliveEntity>().data.isMainControl)
		{
			isLeaved = true;
			return;
		}
		if (!isPlayEnd)
		{
			for (int i = 0; i < mediaEffectIdList.Count; i++)
			{
				MediaPackUtility.MediaPackRemove(m_entity, mediaEffectIdList.get_Item(i));
			}
		}
		LookAtController component = m_entity.GetEntity<AliveEntity>().transform.gameObject.GetComponent<LookAtController>();
		if ((bool)component)
		{
			component.weight = 1f;
		}
		if (cancellationTokenSource != null && !cancellationTokenSource.IsCancellationRequested)
		{
			cancellationTokenSource.Cancel();
		}
		isLeaved = true;
		if (m_entity.GetEntity<AliveEntity>().state.fsmConfig.GetFsmStateData(toStateId).stateType != EFsmStateType.Idle)
		{
			ActiveIK(active: false);
		}
	}

	public override void OnReset()
	{
		base.OnReset();
		cancellationTokenSource = null;
		mediaEffectIdList.Clear();
		leaveDuration = 0f;
		elapsedTime = 0f;
	}

	protected override void EnterDefaultPose()
	{
		isLeaved = false;
		isPlayEnd = false;
		if (!m_entity.GetEntity<AliveEntity>().data.isMainControl)
		{
			m_entity.GetEntity<AliveEntity>().state.ChangeState(EFsmStateType.Idle);
			return;
		}
		curIndex = blackBoard.randomPersonalIndex;
		string stateName = "Personal" + curIndex;
		float? animatorStateLength = m_entity.GetEntity<AliveEntity>().data.animator.GetAnimatorStateLength(stateName, 0);
		leaveDuration = animatorStateLength;
		elapsedTime = 0f;
		m_entity.GetEntity<AliveEntity>().data?.animator.CrossFadeInFixedTime(stateName, 0.25f);
		LookAtController component = m_entity.GetEntity<AliveEntity>().transform.gameObject.GetComponent<LookAtController>();
		if ((bool)component && component.weight > 0f)
		{
			component.weight = 0f;
		}
		PlayPersonalEffect().Forget();
		ActiveIK(active: true);
	}

	private void ActiveIK(bool active)
	{
		HeroSetIKWeightTransmitArgs heroSetIKWeightTransmitArgs = ClassManager.Get<HeroSetIKWeightTransmitArgs>();
		heroSetIKWeightTransmitArgs.weight = (active ? 1 : 0);
		m_entity.GetEntity<AliveEntity>().Transmit(ETransmitType.SetIKWeight, heroSetIKWeightTransmitArgs);
		heroSetIKWeightTransmitArgs.Free();
		GroundIKClothConstraintTransmitArgs groundIKClothConstraintTransmitArgs = ClassManager.Get<GroundIKClothConstraintTransmitArgs>();
		groundIKClothConstraintTransmitArgs.active = active;
		groundIKClothConstraintTransmitArgs.forceSet = true;
		m_entity.GetEntity<AliveEntity>().Transmit(ETransmitType.GroundIKClothConstraint, groundIKClothConstraintTransmitArgs);
		groundIKClothConstraintTransmitArgs.Free();
	}

	private async UniTaskVoid PlayPersonalEffect()
	{
		cancellationTokenSource = new CancellationTokenSource();
		mediaEffectIdList.Clear();
		List<List<string>> strList = m_entity.GetEntity<AliveEntity>().data.unitConfig.GetPersonalEffect();
		if (strList == null)
		{
			return;
		}
		int frame = 0;
		for (int i = 0; i < strList.Count; i++)
		{
			List<string> list = strList.get_Item(i);
			int playFrame = int.Parse(list.get_Item(0));
			string mediaStr = list.get_Item(1);
			float mediaTime = float.Parse(list.get_Item(2));
			string bone = list.get_Item(3);
			animTask = UniTask.DelayFrame(playFrame - frame, PlayerLoopTiming.FixedUpdate, cancellationTokenSource.Token).SuppressCancellationThrow();
			await animTask;
			if (isLeaved)
			{
				break;
			}
			frame += playFrame;
			AliveEntity entity = m_entity.GetEntity<AliveEntity>();
			if (entity == null)
			{
				continue;
			}
			TDMediaPack mediaPack = TDMediaPackTable.GetMediaPack(mediaStr);
			string vfxPrefab = mediaPack.GetVfxPrefab(0);
			if (!string.IsNullOrEmpty(vfxPrefab))
			{
				int effectId = EffectManager.GetEffectId();
				EffectTransmitArgs effectTransmitArgs = ClassManager.Get<EffectTransmitArgs>();
				effectTransmitArgs.id = effectId;
				effectTransmitArgs.effectSourceInfo = EffectSourceInfo.Create(EffectSourceType.AnimatorTimeline);
				effectTransmitArgs.bindType = EEffectBindType.Local;
				effectTransmitArgs.bindPoint = bone;
				effectTransmitArgs.duration = (int)(mediaTime * 1000f);
				effectTransmitArgs.path = vfxPrefab;
				effectTransmitArgs.resourceId = vfxPrefab.GetHashCode();
				effectTransmitArgs.bindTarget = EEffectBindTarget.Self;
				effectTransmitArgs.rotateType = EEffectRotateType.BindPoint;
				effectTransmitArgs.isFollowModelLayer = mediaPack.vfxHide;
				effectTransmitArgs.noRemoveWithEntity = false;
				effectTransmitArgs.scale = Vector3.one;
				if (entity.data.unitConfig != null)
				{
					effectTransmitArgs.scale *= (float)entity.data.unitConfig.effectScale / 1000f;
				}
				effectTransmitArgs.mediaPackName = mediaStr;
				entity.Transmit(ETransmitType.CreateEffect, effectTransmitArgs);
				effectTransmitArgs.Free();
				mediaEffectIdList.Add(effectId);
			}
		}
	}
}
