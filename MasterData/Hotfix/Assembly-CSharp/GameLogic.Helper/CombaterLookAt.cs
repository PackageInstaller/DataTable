using UnityEngine;

namespace GameLogic.Helper;

public class CombaterLookAt : MonoBehaviour
{
	private Transform _part;

	private Transform _target;

	public Transform Part => _part;

	public Transform Target => _target;

	private void Awake()
	{
		_part = transform.Find("Appearance/Bip001/Bip001 Pelvis/Bip001 Spine/Bip001 Spine1/Bip001 Neck/Bip001 Head");
	}

	public void LookAt(Transform target)
	{
		if (!(target == null) && !(_part == null))
		{
			_target = target;
		}
	}
}
