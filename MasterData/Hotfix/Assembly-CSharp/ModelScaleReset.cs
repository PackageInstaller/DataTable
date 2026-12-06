using GameLogic.Helper;
using UnityEngine;

public class ModelScaleReset : MonoBehaviour
{
	private Transform[] _transs;

	private void Awake()
	{
		Transform transform = base.transform.FindChildOfName("Bip001 R Forearm");
		if (transform != null)
		{
			_transs = transform.GetComponentsInChildren<Transform>(includeInactive: true);
		}
	}

	private void OnDisable()
	{
		if (_transs == null)
		{
			return;
		}
		for (int i = 0; i < _transs.Length; i++)
		{
			if (_transs[i].localScale != Vector3.one)
			{
				_transs[i].localScale = Vector3.one;
			}
		}
	}
}
