#define LOG_PUBLISH
using System.Collections.Generic;
using CSnap.Core;

namespace CustomGamePlay;

[Game]
[DontSerialize]
public class StatusEffectComponent : BaseComponent
{
	public delegate void OnStatusEffectChange(StatusEffectChangeInfo info);

	public uint OwnerEntityId;

	private List<OnStatusEffectChange> StatusEffectChangeEvent = new List<OnStatusEffectChange>();

	private Dictionary<EStatusEffectType, List<OnStatusEffectChange>> TypeChangeEventDict = new Dictionary<EStatusEffectType, List<OnStatusEffectChange>>();

	public void RegisterOnStatusChangeEvent(OnStatusEffectChange statusEffectChange)
	{
		StatusEffectChangeEvent.Add(statusEffectChange);
	}

	public void UnRegisterOnStatusChangeEvent(OnStatusEffectChange statusEffectChange)
	{
		StatusEffectChangeEvent.Remove(statusEffectChange);
	}

	public void RegisterOnStatusChangeEvent(World world, EStatusEffectType type, OnStatusEffectChange statusEffectChange, bool isImmediatelyCheck = false)
	{
		if (!TypeChangeEventDict.TryGetValue(type, out List<OnStatusEffectChange> value))
		{
			value = CollectionPool<List<OnStatusEffectChange>, OnStatusEffectChange>.Get();
			TypeChangeEventDict.Add(type, value);
		}
		value.Add(statusEffectChange);
		if (isImmediatelyCheck && StatusEffectHandler.IsInStatusState(world, OwnerEntityId, type))
		{
			StatusEffectChangeInfo info = new StatusEffectChangeInfo
			{
				StatusType = type,
				ChangeType = EStatusEffectChangeType.Add
			};
			statusEffectChange?.Invoke(info);
		}
	}

	public void UnRegisterOnStatusChangeEvent(World world, EStatusEffectType type, OnStatusEffectChange statusEffectChange)
	{
		if (TypeChangeEventDict.TryGetValue(type, out List<OnStatusEffectChange> value))
		{
			value.Remove(statusEffectChange);
		}
	}

	public void SendStatusChangeEvent(StatusEffectChangeInfo changeInfo)
	{
		for (int num = StatusEffectChangeEvent.Count - 1; num >= 0; num--)
		{
			if (StatusEffectChangeEvent[num] != null)
			{
				StatusEffectChangeEvent[num](changeInfo);
			}
			else
			{
				Log.Error("[StatusChange]试图广播异常状态消息时找不到对应委托，请检查注册和解注册逻辑，此Error不阻塞");
				StatusEffectChangeEvent.RemoveAt(num);
			}
		}
		if (!TypeChangeEventDict.TryGetValue(changeInfo.StatusType, out List<OnStatusEffectChange> value))
		{
			return;
		}
		foreach (OnStatusEffectChange item in value)
		{
			item?.Invoke(changeInfo);
		}
	}

	public override void OnReset()
	{
		OwnerEntityId = 0u;
		StatusEffectChangeEvent.Clear();
		foreach (KeyValuePair<EStatusEffectType, List<OnStatusEffectChange>> item in TypeChangeEventDict)
		{
			item.Deconstruct(out var _, out var value);
			CollectionPool<List<OnStatusEffectChange>, OnStatusEffectChange>.Release(value);
		}
		TypeChangeEventDict.Clear();
	}
}
