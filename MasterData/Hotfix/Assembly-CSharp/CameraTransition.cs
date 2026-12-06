using System;
using Cinemachine;
using UnityEngine;
using UnityEngine.Playables;

[RequireComponent(typeof(PlayableDirector))]
public class CameraTransition : TimelineEventReceiver
{
	[SerializeField]
	private string TrackName = "Cinemachine Track";

	public CinemachineVirtualCamera startCamera;

	public CinemachineVirtualCamera endCamera;

	public PlayableDirector director;

	public Action<string> onEvent;

	private CinemachineBrain KGKAMGADHGL;

	protected override void GADGPIKLDGC(string DINDLIEBJGP)
	{
		onEvent?.Invoke(DINDLIEBJGP);
	}

	public void NHKKKPFMEKI(CinemachineBrain KPOAKJLILBO)
	{
		KGKAMGADHGL = KPOAKJLILBO;
		foreach (PlayableBinding output in director.playableAsset.outputs)
		{
			if (output.streamName == TrackName)
			{
				director.SetGenericBinding(output.sourceObject, KPOAKJLILBO);
			}
		}
	}

	public void NKNNCJMEECE(bool DIPJDBGMACN, CinemachineVirtualCamera IMJEPJKHLDA)
	{
		CinemachineVirtualCamera cinemachineVirtualCamera = (DIPJDBGMACN ? startCamera : endCamera);
		IMJEPJKHLDA.InternalUpdateCameraState((KGKAMGADHGL != null) ? KGKAMGADHGL.DefaultWorldUp : Vector3.up, Time.deltaTime);
		CameraState state = IMJEPJKHLDA.State;
		Transform transform = cinemachineVirtualCamera.transform;
		transform.position = state.FinalPosition;
		transform.rotation = state.FinalOrientation;
	}
}
