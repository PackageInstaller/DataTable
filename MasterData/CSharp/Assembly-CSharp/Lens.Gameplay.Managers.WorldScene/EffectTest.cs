using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Managers.WorldScene;

public class EffectTest : MonoBehaviour
{
	public GameObject root;

	public List<GameObject> Effects = new List<GameObject>();

	private int index = -1;

	private GameObject _gameObject;

	private bool CheckIndex()
	{
		if (index >= 0 && index <= Effects.Count)
		{
			return true;
		}
		return false;
	}

	private GameObject CreateEffect(GameObject go, Vector3 pos, Quaternion rot)
	{
		GameObject gameObject = null;
		if (root != null)
		{
			return Object.Instantiate(Effects.get_Item(index), root.transform);
		}
		return Object.Instantiate(Effects.get_Item(index), new Vector3(0f, 0f, 0f), Quaternion.identity);
	}

	public void NextEffect()
	{
		if (_gameObject != null)
		{
			Object.Destroy(_gameObject);
			_gameObject = null;
		}
		index = (index + 1) % Effects.Count;
		_gameObject = CreateEffect(Effects.get_Item(index), new Vector3(0f, 0f, 0f), Quaternion.identity);
	}

	public void PrevEffect()
	{
		if (_gameObject != null)
		{
			Object.Destroy(_gameObject);
			_gameObject = null;
		}
		index = (index - 1) % Effects.Count;
		_gameObject = Object.Instantiate(Effects.get_Item(index), new Vector3(0f, 0f, 0f), Quaternion.identity);
	}

	public void Restart()
	{
		if (_gameObject != null)
		{
			Object.Destroy(_gameObject);
			_gameObject = null;
		}
		_gameObject = CreateEffect(Effects.get_Item(index), new Vector3(0f, 0f, 0f), Quaternion.identity);
	}
}
