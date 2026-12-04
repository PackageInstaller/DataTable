using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public abstract class TEffectPlayController : TEntityGroupCtrl
{
	private List<uint> _delayTimers = new List<uint>();

	public virtual async UniTaskVoid ShowEffectAutoHide(Transform bindPointTrans, string effectPath, Vector3 offset)
	{
		Entity entity = CreateEntity(effectPath);
		if (await LoadEntity(entity, bindPointTrans, offset) == EntityLoadState.Error)
		{
			return;
		}
		float effectDurationSecond = EffectUtil.GetEffectDurationSecond(entity);
		if (effectDurationSecond == -1f)
		{
			LogGame.LogError("自动回收的特效必须是非循环特效，且注意EffectEntity.cs支持的特效种类。");
			return;
		}
		uint delayTimer = 0u;
		try
		{
			delayTimer = ManagerCenter.Timer.StartOneTimer(effectDurationSecond);
			_delayTimers.Add(delayTimer);
			await delayTimer.AwaitTimer();
			HideEntity(entity);
		}
		catch (OperationCanceledException)
		{
		}
		_delayTimers.Remove(delayTimer);
	}

	protected override void OnDispose()
	{
		List<uint> list = ListPool<uint>.Get();
		list.AddRange(_delayTimers);
		foreach (uint item in list)
		{
			item.StopTimer();
		}
		ListPool<uint>.Put(list);
		_delayTimers.Clear();
		base.OnDispose();
	}
}
