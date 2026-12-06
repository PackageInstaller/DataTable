using Framework.Helper;
using UnityEngine;

public class KeepLayer : MonoBehaviour
{
	private int _layer;

	private void Awake()
	{
		_layer = gameObject.layer;
	}

	private void Update()
	{
		if (gameObject.layer != _layer)
		{
			Misc.SetLayer(gameObject, _layer);
		}
	}
}
