using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Playables;

namespace Gameplay.Tools.TimelineSplitTool;

public class TimelineAssetBindData : MonoBehaviour
{
	public List<string> playableBindingName = new List<string>();

	public List<UnityEngine.Object> playableBindingObject = new List<UnityEngine.Object>();

	private PlayableDirector director;

	public void QuickBind()
	{
		if (director == null)
		{
			director = GetComponent<PlayableDirector>();
		}
		if (director == null || director.playableAsset == null || playableBindingName == null || playableBindingObject == null)
		{
			return;
		}
		int num = Math.Min(playableBindingName.Count, playableBindingObject.Count);
		foreach (PlayableBinding output in director.playableAsset.outputs)
		{
			if (output.sourceObject == null)
			{
				continue;
			}
			for (int i = 0; i < num; i++)
			{
				if (output.streamName == playableBindingName.get_Item(i) && playableBindingObject.get_Item(i) != null)
				{
					director.SetGenericBinding(output.sourceObject, playableBindingObject.get_Item(i));
					break;
				}
			}
		}
	}
}
