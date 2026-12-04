using IQIGame.Onigao.Framework;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

[RequireComponent(typeof(BoxCollider))]
public class MapRoomCollider : MonoBehaviour
{
	public int roomId;

	private BoxCollider _boxCollider;

	public BoxCollider boxCollider
	{
		get
		{
			if (_boxCollider == null)
			{
				_boxCollider = GetComponent<BoxCollider>();
			}
			if (!_boxCollider.enabled || !enabled)
			{
				LogGame.LogError("MapRoomCollider (" + name + ") enable == false 或 BoxCollider.enable == false");
			}
			return _boxCollider;
		}
	}

	private void Awake()
	{
		_boxCollider = GetComponent<BoxCollider>();
		_boxCollider.isTrigger = true;
	}
}
