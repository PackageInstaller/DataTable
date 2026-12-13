using System;
using System.Collections.Generic;
using BlackJack.ProjectU;
using BlackJack.ProjectU.Common;
using UnityEngine;
using UnityEngine.Playables;

[Serializable]
public class WaitDrawCardBehaviour : PlayableBehaviour
{
	public bool end;

	private PlayableDirector director;

	public string RTMName;

	public string SRTMName;

	public string SSRTMName;

	public string RTMNameOne;

	public string SRTMNameOne;

	public string SSRTMNameOne;

	public string LightRoot;

	public override void OnPlayableCreate(Playable _1)
	{
		Debug.Log("[WaitDrawCard] Init.");
		director = _1.GetGraph().GetResolver() as PlayableDirector;
		if (!end)
		{
			Singleton<EventManager>.Instance._0024RNb<bool, int, List<int>>(EventID.DrawCard_Ret, ResumeAndShowRetTimeline);
		}
	}

	public override void OnBehaviourPlay(Playable _1, FrameData _1)
	{
		Debug.Log("[WaitDrawCard] Play.");
		Singleton<EventManager>.Instance._0024VNb(EventID.DrawCard_Wait, end);
		if (!end)
		{
			PauseTimeline();
		}
		base.OnBehaviourPlay(_1, _1);
	}

	public override void OnGraphStop(Playable _1)
	{
		Singleton<EventManager>.Instance._0024uNb<bool, int, List<int>>(EventID.DrawCard_Ret, ResumeAndShowRetTimeline);
		base.OnGraphStop(_1);
	}

	public override void OnPlayableDestroy(Playable _1)
	{
		Singleton<EventManager>.Instance._0024uNb<bool, int, List<int>>(EventID.DrawCard_Ret, ResumeAndShowRetTimeline);
		base.OnPlayableDestroy(_1);
	}

	private void PauseTimeline()
	{
		if (director != null)
		{
			director.playableGraph.GetRootPlayable(0).SetSpeed(0.0);
		}
	}

	private void ResumeAndShowRetTimeline(bool _1, int _1, List<int> _1)
	{
		if (director != null)
		{
			director.playableGraph.GetRootPlayable(0).SetSpeed(1.0);
		}
		Transform transform = null;
		if (_1)
		{
			switch (_1)
			{
			case 0:
				transform = director.transform.Find(RTMName);
				break;
			case 1:
				transform = director.transform.Find(SRTMName);
				break;
			case 2:
				transform = director.transform.Find(SSRTMName);
				break;
			}
		}
		else
		{
			switch (_1)
			{
			case 0:
				transform = director.transform.Find(RTMNameOne);
				break;
			case 1:
				transform = director.transform.Find(SRTMNameOne);
				break;
			case 2:
				transform = director.transform.Find(SSRTMNameOne);
				break;
			}
		}
		if (transform != null)
		{
			PlayableDirector component = transform.GetComponent<PlayableDirector>();
			if (component != null)
			{
				component.Play();
			}
		}
		Transform transform2 = director.transform.Find(LightRoot);
		if (!(transform2 != null))
		{
			return;
		}
		for (int i = 0; i < transform2.childCount; i++)
		{
			Transform child = transform2.GetChild(i);
			if (i >= _1.Count)
			{
				EnableChild(child, -1);
			}
			else if (_1.get_Item(i) == 0)
			{
				EnableChild(child, 2);
			}
			else if (_1.get_Item(i) == 1)
			{
				EnableChild(child, 1);
			}
			else
			{
				EnableChild(child, 0);
			}
		}
	}

	private void EnableChild(Transform _1, int _1)
	{
		for (int i = 0; i < _1.childCount; i++)
		{
			_1.GetChild(i).SetActiveSafely(_1 == i);
		}
	}
}
