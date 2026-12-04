using System.Collections.Generic;
using CSnap.Core;
using CustomGamePlay;
using Entitas;
using UnityEngine;

namespace CSnap.Client;

public class TriggerClientManager : MonoSingleton<TriggerClientManager>
{
	private Dictionary<string, ClientInteractData> triggerList;

	private Dictionary<string, TriggerEnum> alreadyInside;

	private List<string> needChange;

	private Dictionary<string, ClientInteractData> needAdd;

	private Dictionary<EClientInteractAudioTag, List<ClientInteractData>> mAudioTagInteractDic;

	private const string mRootObjName = "ClientInteractRoot";

	private bool mInited;

	protected override void Init()
	{
		triggerList = CollectionPool<Dictionary<string, ClientInteractData>, KeyValuePair<string, ClientInteractData>>.Get();
		alreadyInside = CollectionPool<Dictionary<string, TriggerEnum>, KeyValuePair<string, TriggerEnum>>.Get();
		needChange = CollectionPool<List<string>, string>.Get();
		needAdd = CollectionPool<Dictionary<string, ClientInteractData>, KeyValuePair<string, ClientInteractData>>.Get();
		mAudioTagInteractDic = CollectionPool<Dictionary<EClientInteractAudioTag, List<ClientInteractData>>, KeyValuePair<EClientInteractAudioTag, List<ClientInteractData>>>.Get();
		mInited = true;
	}

	public void Reset()
	{
		if (mInited)
		{
			mInited = false;
			Clear();
			if (needChange != null)
			{
				CollectionPool<List<string>, string>.Release(needChange);
				needChange = null;
			}
			if (alreadyInside != null)
			{
				CollectionPool<Dictionary<string, TriggerEnum>, KeyValuePair<string, TriggerEnum>>.Release(alreadyInside);
				alreadyInside = null;
			}
			if (triggerList != null)
			{
				CollectionPool<Dictionary<string, ClientInteractData>, KeyValuePair<string, ClientInteractData>>.Release(triggerList);
				triggerList = null;
			}
			if (needAdd != null)
			{
				CollectionPool<Dictionary<string, ClientInteractData>, KeyValuePair<string, ClientInteractData>>.Release(needAdd);
				needAdd = null;
			}
			if (mAudioTagInteractDic != null)
			{
				CollectionPool<Dictionary<EClientInteractAudioTag, List<ClientInteractData>>, KeyValuePair<EClientInteractAudioTag, List<ClientInteractData>>>.Release(mAudioTagInteractDic);
				mAudioTagInteractDic = null;
			}
		}
	}

	public void Clear()
	{
		if (needChange != null)
		{
			needChange.Clear();
		}
		if (alreadyInside != null)
		{
			alreadyInside.Clear();
		}
		List<ClientInteractData> list = CollectionPool<List<ClientInteractData>, ClientInteractData>.Get();
		if (triggerList != null)
		{
			foreach (ClientInteractData value in triggerList.Values)
			{
				list.Add(value);
			}
		}
		if (needAdd != null)
		{
			foreach (ClientInteractData value2 in needAdd.Values)
			{
				list.Add(value2);
			}
		}
		for (int num = list.Count - 1; num >= 0; num--)
		{
			ClientInteractData obj = list.get_Item(num);
			CommonObjectPool.Instance().RecycleToPool(ref obj);
		}
		triggerList?.Clear();
		needAdd?.Clear();
		CollectionPool<List<ClientInteractData>, ClientInteractData>.Release(list);
		if (mAudioTagInteractDic == null)
		{
			return;
		}
		foreach (KeyValuePair<EClientInteractAudioTag, List<ClientInteractData>> item in mAudioTagInteractDic)
		{
			if (item.Value != null)
			{
				CollectionPool<List<ClientInteractData>, ClientInteractData>.Release(item.Value);
			}
		}
		mAudioTagInteractDic.Clear();
	}

	protected override void Dispose()
	{
		Reset();
	}

	public void AddTrigger(World _world, string uid, Vector3 center, Vector3 scale, Quaternion quaternion, int _clientInteractId)
	{
		if (mInited && !triggerList.ContainsKey(uid))
		{
			ClientInteractData oneObject = CommonObjectPool.Instance().GetOneObject<ClientInteractData>();
			oneObject.Init(_world, uid, _clientInteractId, center, scale, quaternion);
			needAdd.Add(uid, oneObject);
		}
	}

	public void RemoveTrigger(string uid)
	{
		if (mInited)
		{
			needChange.Add(uid);
		}
	}

	public void GetAllArInteract(List<ClientInteractData> _receiveList)
	{
		if (!mInited || _receiveList == null)
		{
			return;
		}
		foreach (ClientInteractData value in triggerList.Values)
		{
			if (value.InstanceXls != null && value.InstanceXls.ArName.HasValue)
			{
				_receiveList.Add(value);
			}
		}
	}

	private void Update()
	{
		if (!mInited)
		{
			return;
		}
		World world = MonoSingleton<UIViewManager>.Instance.GetWorld();
		if (world == null)
		{
			return;
		}
		Entity entity = PawnUtil.LocalRoleEntity(world);
		if (entity == null)
		{
			return;
		}
		TransformPositionComponent component = entity.GetComponent<TransformPositionComponent>();
		if (component == null)
		{
			return;
		}
		Vector3 playerPos = component.LogicPosition.ToVector3();
		RealCreateClientInteract();
		foreach (KeyValuePair<string, ClientInteractData> trigger in triggerList)
		{
			if (trigger.Value.InstanceXls != null)
			{
				continue;
			}
			TriggerEnum value;
			if (IsPointInsideCube(in playerPos, in trigger.Value.Center, in trigger.Value.Scale, in trigger.Value.Rotation))
			{
				if (!alreadyInside.TryGetValue(trigger.Key, out value) || value != TriggerEnum.InSide)
				{
					OnLocalPlayerEnter(trigger.Value);
				}
			}
			else if (alreadyInside.TryGetValue(trigger.Key, out value) && value == TriggerEnum.InSide)
			{
				OnLocalPlayerExit(trigger.Value);
			}
		}
		RealRemoveClientInteract();
	}

	private void RealCreateClientInteract()
	{
		if (needAdd.Count == 0)
		{
			return;
		}
		foreach (KeyValuePair<string, ClientInteractData> item in needAdd)
		{
			ClientInteractData value = item.Value;
			triggerList.Add(value.UId, value);
			if (value.GetAudioTag() == EClientInteractAudioTag.InRoom)
			{
				if (!mAudioTagInteractDic.TryGetValue(EClientInteractAudioTag.InRoom, out var value2))
				{
					value2 = CollectionPool<List<ClientInteractData>, ClientInteractData>.Get();
					mAudioTagInteractDic.Add(EClientInteractAudioTag.InRoom, value2);
				}
				value2.Add(value);
			}
			if (value.InstanceXls != null && value.InstanceXls.DisplayParam > 0)
			{
				UI3dScreenController uI3dScreenController = MonoSingleton<UI3dViewManager>.Instance.OpenNoEntity3dUI(value.InstanceXls.DisplayParam, null);
				if (uI3dScreenController is BuildingInfo3DController)
				{
					(uI3dScreenController as BuildingInfo3DController).DrawView(value.InstanceXls.ArName.GetValueOrDefault(), 1f);
				}
				if (null != uI3dScreenController && null != uI3dScreenController.transform)
				{
					uI3dScreenController.transform.position = value.Center;
					uI3dScreenController.transform.rotation = value.Rotation;
					uI3dScreenController.transform.localScale = value.Scale;
				}
			}
		}
		needAdd.Clear();
	}

	private void RealRemoveClientInteract()
	{
		if (needChange.Count == 0)
		{
			return;
		}
		foreach (string item in needChange)
		{
			alreadyInside.Remove(item);
			if (triggerList.TryGetValue(item, out var value) || needAdd.TryGetValue(item, out value))
			{
				triggerList.Remove(item);
				needAdd.Remove(item);
				CommonObjectPool.Instance().RecycleToPool(ref value);
			}
		}
		needChange.Clear();
	}

	private void OnLocalPlayerEnter(ClientInteractData _clientInteractData)
	{
		alreadyInside.set_Item(_clientInteractData.UId, TriggerEnum.InSide);
		Signals.Get<TriggerClientSignal>().Dispatch(_clientInteractData.UId, arg2: true);
	}

	private void OnLocalPlayerExit(ClientInteractData _clientInteractData)
	{
		alreadyInside.set_Item(_clientInteractData.UId, TriggerEnum.OutSide);
		Signals.Get<TriggerClientSignal>().Dispatch(_clientInteractData.UId, arg2: false);
	}

	public bool CheckInAudioTagInteract(World _world, EClientInteractAudioTag _tag, Entity _entity)
	{
		if (!mInited)
		{
			return false;
		}
		if (_entity == null)
		{
			return false;
		}
		return CheckInAudioTagInteract(_world, _tag, PawnUtil.GetCombatActor(_entity).GetLogicPos().ToVector3());
	}

	public bool CheckInAudioTagInteract(World _world, EClientInteractAudioTag _tag, in Vector3 _position)
	{
		if (!mInited)
		{
			return false;
		}
		if (!mAudioTagInteractDic.TryGetValue(_tag, out var value))
		{
			return false;
		}
		foreach (ClientInteractData item in value)
		{
			if (IsPointInsideCube(in _position, in item.Center, in item.Scale, in item.Rotation))
			{
				return true;
			}
		}
		return false;
	}

	private bool IsPointInsideCube(in Vector3 playerPos, in Vector3 areaPos, in Vector3 areaScale, in Quaternion areaRotation)
	{
		Vector3 vector = Quaternion.Inverse(areaRotation) * (playerPos - areaPos);
		Vector3 vector2 = new Vector3(vector.x / areaScale.x, vector.y / areaScale.y, vector.z / areaScale.z);
		if (Mathf.Abs(vector2.x) <= 0.5f && Mathf.Abs(vector2.y) <= 0.5f)
		{
			return Mathf.Abs(vector2.z) <= 0.5f;
		}
		return false;
	}
}
