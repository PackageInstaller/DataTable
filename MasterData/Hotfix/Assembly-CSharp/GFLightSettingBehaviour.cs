using System;
using UnityEngine;
using UnityEngine.Playables;

[Serializable]
public class GFLightSettingBehaviour : PlayableBehaviour
{
	private static GameObject GFLightSettingObj;

	public bool active;

	public override void OnBehaviourPlay(Playable GJIMKFDJNAL, FrameData CBJNHMPKKCN)
	{
		GameObject gameObject = GameObject.Find("GFLightSetting");
		if (gameObject == null && GFLightSettingObj != null)
		{
			gameObject = GFLightSettingObj;
		}
		if (gameObject != null)
		{
			GFLightSettingObj = gameObject;
			gameObject.SetActive(active);
		}
	}
}
