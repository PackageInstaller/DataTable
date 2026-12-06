using UnityEngine;

namespace PlanarReflections3;

public class PlanarReflectionsCtrlGlobal : MonoBehaviour
{
	public float far = 6f;

	public float checkInterval = 0.1f;

	public float delayDisableTime = 1f;

	public int focusFramerate = 45;

	public int outOfFocusFramerate = 1;
}
