using Cinemachine;
using UnityEngine;

public class GachaTransform : MonoBehaviour
{
	public CinemachineVirtualCamera camera;

	public Transform tenTimesContainerParent;

	public Transform onceContainerParent;

	public Transform[] tenTimesEffectTrans;

	public Transform onceEffectTrans;

	public Transform[] tenTimesShakeTrans;

	public Transform onceShakeTrans;

	public float toNextTime = 19f;
}
