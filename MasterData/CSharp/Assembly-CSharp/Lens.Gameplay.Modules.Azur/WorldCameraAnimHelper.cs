using Cinemachine;
using UnityEngine;
using UnityEngine.Playables;

namespace Lens.Gameplay.Modules.Azur;

public class WorldCameraAnimHelper : MonoBehaviour
{
	public PlayableDirector Director;

	public CinemachineVirtualCamera VirtualCamera;

	public GameObject VirtualCameraNode;

	public GameObject VirtualCameraLookAt;

	public float VirtualCameraFov;
}
