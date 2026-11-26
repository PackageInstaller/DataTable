using System;
using System.Collections.Generic;
using Lens.Gameplay.Tools.DialogueSystem;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Gameplay.Tools.TimelineSplitTool;

public class TimelineBindData : MonoBehaviour
{
	public TimelineState owner;

	public List<string> playableBindingName;

	public List<ActorPlayerPartInfo> playableBindingInfo;

	public List<TimelineDynamicTrackBindData> trackBindingInfo;

	public List<string> playableBindingPath;

	public int guid;

	public Action<TimelineBindData> onPlayableStart;

	private bool isInit;

	private PlayableDirector director;

	public PlayableDirector GetDirector()
	{
		if (director == null)
		{
			director = gameObject.GetComponent<PlayableDirector>();
		}
		return director;
	}

	public void Init()
	{
		if (!isInit)
		{
			director = gameObject.GetComponent<PlayableDirector>();
			if ((bool)director)
			{
				director.played -= OnPlayerd;
				director.played += OnPlayerd;
			}
			isInit = true;
		}
	}

	private void OnPlayerd(PlayableDirector director)
	{
		if (onPlayableStart != null)
		{
			onPlayableStart(this);
		}
	}

	public void ReplaceActor(string actorPath, GameObject go)
	{
		if (director == null)
		{
			return;
		}
		for (int i = 0; i < playableBindingInfo.Count; i++)
		{
			if (playableBindingInfo.get_Item(i).actorPath == actorPath && playableBindingName.Count > i)
			{
				string trackName = playableBindingName.get_Item(i);
				GameObject actorNodeByBindingInfo = TimelineSpliteHelper.GetActorNodeByBindingInfo(go, playableBindingInfo.get_Item(i));
				if ((bool)actorNodeByBindingInfo)
				{
					TimelineSpliteHelper.SetDirectorBindingByTrackName(director, trackName, actorNodeByBindingInfo, allowAddAnimator: true);
				}
			}
		}
	}

	public void QuickBind()
	{
		GetDirector();
		for (int i = 0; i < playableBindingName.Count; i++)
		{
			string trackName = playableBindingName.get_Item(i);
			if (playableBindingInfo.Count > i)
			{
				ActorPlayerPartInfo actorPlayerPartInfo = playableBindingInfo.get_Item(i);
				Transform transform = owner.transform.Find(actorPlayerPartInfo.path);
				if (transform != null)
				{
					TimelineSpliteHelper.SetDirectorBindingByTrackName(director, trackName, transform.gameObject);
				}
			}
		}
	}

	public void SetAttachEffectBindings(Dictionary<string, GameObject> bindDic)
	{
		GetDirector();
		TimelineSpliteHelper.SetAttactEffectBindings(director, director.playableAsset as TimelineAsset, bindDic);
	}

	public void SetDirectorBinding(string bindPath, GameObject bindGO)
	{
		if (director == null)
		{
			return;
		}
		for (int i = 0; i < playableBindingPath.Count; i++)
		{
			if (playableBindingPath.get_Item(i) == bindPath && playableBindingName.Count > i)
			{
				string trackName = playableBindingName.get_Item(i);
				TimelineSpliteHelper.SetDirectorBindingByTrackName(director, trackName, bindGO);
			}
		}
	}

	public void SetDirectorBinding(string bindKey, UnityEngine.Object obj)
	{
	}
}
