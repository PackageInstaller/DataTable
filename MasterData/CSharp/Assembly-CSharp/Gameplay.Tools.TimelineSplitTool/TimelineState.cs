using System;
using System.Collections.Generic;
using Lens.Gameplay.Tools;
using Lens.Gameplay.Tools.DialogueSystem;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Gameplay.Tools.TimelineSplitTool;

public class TimelineState : MonoBehaviour
{
	public PlayableDirector director;

	public List<FollowTargetData> followTargetDatas = new List<FollowTargetData>();

	public List<AttachEffectData> attachEffectDatas = new List<AttachEffectData>();

	public List<TimelineBindData> timelineBindDatas = new List<TimelineBindData>();

	public List<TimelineActorPlayerInfo> actorPlayerInfos = new List<TimelineActorPlayerInfo>();

	public List<TimelineDynamicBindData> dynamicBindDatas = new List<TimelineDynamicBindData>();

	public Action<TimelineEventData> timelineEventHandler;

	private CinemachineCameraHelper cameraHelper;

	protected bool isInit;

	private List<TimelineEventReceiver> timelineEventReceivers;

	private int uuid;

	private void Awake()
	{
		Init();
	}

	protected virtual void OnInit()
	{
	}

	public TimelineActorPlayerInfo GetActorPlayerInfo(string name)
	{
		foreach (TimelineActorPlayerInfo actorPlayerInfo in actorPlayerInfos)
		{
			if (actorPlayerInfo.name == name)
			{
				return actorPlayerInfo;
			}
		}
		return null;
	}

	public TimelineActorPlayerInfo GetActorPlayerInfoByActorPath(string actorPath)
	{
		foreach (TimelineActorPlayerInfo actorPlayerInfo in actorPlayerInfos)
		{
			if (actorPlayerInfo.actorPath == actorPath)
			{
				return actorPlayerInfo;
			}
		}
		return null;
	}

	protected virtual void Init()
	{
		if (isInit)
		{
			return;
		}
		OnInit();
		cameraHelper = GetComponentInChildren<CinemachineCameraHelper>(includeInactive: true);
		timelineEventReceivers = new List<TimelineEventReceiver>(GetComponentsInChildren<TimelineEventReceiver>(includeInactive: true));
		foreach (TimelineEventReceiver timelineEventReceiver in timelineEventReceivers)
		{
			timelineEventReceiver.Init(TimelineEventHandle);
		}
		isInit = true;
	}

	public void RegisterReceiverFromActor(GameObject actorObject)
	{
		if (actorObject == null)
		{
			return;
		}
		TimelineEventReceiver componentInChildren = actorObject.GetComponentInChildren<TimelineEventReceiver>(includeInactive: true);
		if (!(componentInChildren == null))
		{
			if (timelineEventReceivers == null)
			{
				timelineEventReceivers = new List<TimelineEventReceiver>();
			}
			if (!timelineEventReceivers.Contains(componentInChildren))
			{
				Debug.Log("<color=lightblue>动态注册新的EventReceiver: " + componentInChildren.gameObject.name + "</color>");
				componentInChildren.Init(TimelineEventHandle);
				timelineEventReceivers.Add(componentInChildren);
			}
		}
	}

	public void EmitterReleaseEvent()
	{
		if (timelineEventHandler == null || timelineEventReceivers == null)
		{
			return;
		}
		foreach (TimelineEventReceiver timelineEventReceiver in timelineEventReceivers)
		{
			timelineEventReceiver.EmitterReleaseEvent();
		}
	}

	public void TimelineEventHandle(TimelineEventData data)
	{
		if (timelineEventHandler != null)
		{
			timelineEventHandler(data);
		}
	}

	public void Dispose()
	{
		director.playableAsset = null;
	}

	public void SetDirectorBindings(TimelineAsset timelineAsset)
	{
		director.playableAsset = timelineAsset;
		OnSetDirectorBindings(timelineAsset);
	}

	public void SetDirectorBindings(TimelineAsset timelineAsset, Dictionary<string, GameObject> bindDic)
	{
		director.playableAsset = timelineAsset;
		OnSetDirectorBindings(timelineAsset, bindDic);
	}

	public void ReplaceActors(Dictionary<string, GameObject> actors)
	{
		foreach (KeyValuePair<string, GameObject> actor in actors)
		{
			ReplaceActor(actor.Key, actor.Value);
		}
	}

	public void ReplaceActor(string actorPath, GameObject go)
	{
		foreach (TimelineBindData timelineBindData in timelineBindDatas)
		{
			timelineBindData.ReplaceActor(actorPath, go);
		}
	}

	public void SetAttachEffectBindings(TimelineAsset timelineAsset, Dictionary<string, GameObject> bindDic)
	{
		TimelineSpliteHelper.SetAttactEffectBindings(director, timelineAsset, bindDic);
	}

	protected virtual void OnSetDirectorBindings(TimelineAsset timelineAsset, Dictionary<string, GameObject> bindDic)
	{
	}

	protected virtual void OnSetDirectorBindings(TimelineAsset timelineAsset)
	{
	}

	public void QuickBind()
	{
		for (int i = 0; i < dynamicBindDatas.Count; i++)
		{
			TimelineDynamicBindData timelineDynamicBindData = dynamicBindDatas.get_Item(i);
			if (timelineDynamicBindData != null)
			{
				_ = transform.Find(timelineDynamicBindData.path) == null;
			}
		}
		for (int j = 0; j < timelineBindDatas.Count; j++)
		{
			if (timelineBindDatas.get_Item(j) != null)
			{
				timelineBindDatas.get_Item(j).QuickBind();
			}
		}
	}

	public void SetCamera(Camera camera)
	{
		if (cameraHelper == null)
		{
			Init();
		}
		cameraHelper.camera = camera;
		cameraHelper.SetCinemachineCamera();
		OnSetCamera(camera);
	}

	public virtual void OnSetCamera(Camera camera)
	{
	}

	public virtual void Play()
	{
	}

	public virtual void StopAll()
	{
		PlayableDirector[] componentsInChildren = GetComponentsInChildren<PlayableDirector>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].Stop();
		}
	}

	public int GeneralUuid()
	{
		return ++uuid;
	}
}
