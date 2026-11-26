using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Gameplay.Tools.TimelineSplitTool;

public class TimelineTest : MonoBehaviour
{
	public GameObject prefab;

	public int index;

	public List<TimelineAsset> list = new List<TimelineAsset>();

	private TimelineState state;

	public void Start()
	{
		state = Object.Instantiate(prefab).GetComponent<TimelineState>();
		state.director.stopped += (PlayableDirector director) =>
		{
			play();
		};
		play();
	}

	private void play()
	{
		state.director.Play();
	}

	public void Update()
	{
		if (Input.GetKeyDown(KeyCode.A))
		{
			index = 0;
		}
		if (Input.GetKeyDown(KeyCode.S))
		{
			index = 1;
		}
		if (Input.GetKeyDown(KeyCode.D))
		{
			index = 2;
		}
		if (Input.GetKeyDown(KeyCode.F))
		{
			index = 3;
		}
	}
}
