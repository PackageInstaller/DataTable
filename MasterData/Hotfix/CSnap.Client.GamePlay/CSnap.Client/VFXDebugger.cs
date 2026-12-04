using UnityEngine;

namespace CSnap.Client;

[RequireComponent(typeof(VFXBase))]
public class VFXDebugger : MonoBehaviour
{
	private VFXBase _target;

	public float screenCoverage;

	private void Awake()
	{
		_target = GetComponent<VFXBase>();
	}

	private void Update()
	{
		screenCoverage = _target.screenCoverage;
	}
}
