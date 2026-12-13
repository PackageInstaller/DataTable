using UnityEngine;
using UnityEngine.Playables;

namespace BlackJack.ProjectU.Test;

public class TimelinePlayable : MonoBehaviour
{
	public PlayableDirector m_actorTimeline;

	public PlayableDirector m_ougiTimeline;

	private void OnGUI()
	{
		if (GUI.Button(new Rect(40f, 30f, 100f, 40f), "PlayAll"))
		{
			m_actorTimeline.Play();
			m_ougiTimeline.Play();
		}
		if (GUI.Button(new Rect(40f, 80f, 100f, 40f), "ActorTimeline"))
		{
			m_actorTimeline.Play();
		}
		if (GUI.Button(new Rect(40f, 130f, 100f, 40f), "OugiTimeline"))
		{
			m_ougiTimeline.Play();
		}
	}
}
