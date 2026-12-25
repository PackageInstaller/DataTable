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

	public override void OnPlayableCreate(Playable p1)
	{
		Debug.Log("[WaitDrawCard] Init.");
		director = p1.GetGraph().GetResolver() as PlayableDirector;
		if (!end)
		{
			Singleton<EventManager>.Instance._0024Xob<bool, int, List<int>>(EventID.DrawCard_Ret, ResumeAndShowRetTimeline);
		}
	}

	public override void OnBehaviourPlay(Playable p1, FrameData p2)
	{
		Debug.Log("[WaitDrawCard] Play.");
		Singleton<EventManager>.Instance._0024BOb(EventID.DrawCard_Wait, end);
		if (!end)
		{
			PauseTimeline();
		}
		base.OnBehaviourPlay(p1, p2);
	}

	public override void OnGraphStop(Playable p1)
	{
		Singleton<EventManager>.Instance._0024aOb<bool, int, List<int>>(EventID.DrawCard_Ret, ResumeAndShowRetTimeline);
		base.OnGraphStop(p1);
	}

	public override void OnPlayableDestroy(Playable p1)
	{
		Singleton<EventManager>.Instance._0024aOb<bool, int, List<int>>(EventID.DrawCard_Ret, ResumeAndShowRetTimeline);
		base.OnPlayableDestroy(p1);
	}

	private void PauseTimeline()
	{
		if (director != null)
		{
			director.playableGraph.GetRootPlayable(0).SetSpeed(0.0);
		}
	}

	private void ResumeAndShowRetTimeline(bool p1, int p2, List<int> p3)
	{
		if (director != null)
		{
			director.playableGraph.GetRootPlayable(0).SetSpeed(1.0);
		}
		Transform transform = null;
		if (p1)
		{
			switch (p2)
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
			switch (p2)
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
			if (i >= p3.Count)
			{
				EnableChild(child, -1);
			}
			else if (p3.get_Item(i) == 0)
			{
				EnableChild(child, 2);
			}
			else if (p3.get_Item(i) == 1)
			{
				EnableChild(child, 1);
			}
			else
			{
				EnableChild(child, 0);
			}
		}
	}

	private void EnableChild(Transform p1, int p2)
	{
		for (int i = 0; i < p1.childCount; i++)
		{
			p1.GetChild(i).SetActiveSafely(p2 == i);
		}
	}
}
