using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace UI._3DModel.FacilityBarrack.FacilityLoungeModelInteract;

public class FacilityLoungeModelInteractHide : MonoBehaviour
{
	[SerializeField]
	public Transform[] hideTransformList;

	[SerializeField]
	public string trackName = "";

	private TrackAsset IHHBGAMECID;

	public void LFNDONACAFC(bool JMIBAFKJDJF)
	{
		Transform[] array = hideTransformList;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].KJKHOEOBEPE(JMIBAFKJDJF);
		}
	}

	private void OnEnable()
	{
		PlayableDirector component = GetComponent<PlayableDirector>();
		if (!(component != null))
		{
			return;
		}
		foreach (PlayableBinding output in component.playableAsset.outputs)
		{
			if (output.streamName == trackName)
			{
				IHHBGAMECID = output.sourceObject as TrackAsset;
			}
		}
	}

	public void MLNOHONHEHP(bool JMIBAFKJDJF)
	{
		if (!(IHHBGAMECID == null))
		{
			IHHBGAMECID.muted = !JMIBAFKJDJF;
		}
	}
}
