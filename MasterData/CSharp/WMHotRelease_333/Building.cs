using System.Collections.Generic;
using UnityEngine;

public class Building : HotBehaviour
{
	public string name;

	public BoxCollider[] MoveBoxArry;

	public BoxCollider[] ShadowBox;

	public float MaxSize = 1.25f;

	public SpriteRenderer[] changeSprites;

	public MeshRenderer Sea;

	private List<Vector3> _leftDownPos = new List<Vector3>();

	private List<Vector3> _rightUpPos = new List<Vector3>();

	private Dictionary<int, float> _cardPosx = new Dictionary<int, float>();

	public void Init()
	{
		_leftDownPos.Clear();
		_rightUpPos.Clear();
		_cardPosx.Clear();
		for (int i = 0; i < MoveBoxArry.Length; i++)
		{
			BoxCollider boxCollider = MoveBoxArry[i];
			Vector3 vector = boxCollider.size * 0.5f;
			Vector3 localPosition = boxCollider.transform.localPosition;
			_leftDownPos.Add(new Vector3(0f - vector.x, 0f - vector.y, vector.z) + localPosition);
			_rightUpPos.Add(new Vector3(vector.x, vector.y, 0f - vector.z) + localPosition);
		}
	}

	public Vector3 ReturnRandomPos(int cardid, int index = 0)
	{
		float num = RandomFarPosX(_leftDownPos.get_Item(index).x, _rightUpPos.get_Item(index).x, cardid);
		float num2 = Random.Range(_leftDownPos.get_Item(index).y, _rightUpPos.get_Item(index).y);
		float z = (_rightUpPos.get_Item(index).z - _leftDownPos.get_Item(index).z) * (num2 - _rightUpPos.get_Item(index).y) / (_leftDownPos.get_Item(index).y - _rightUpPos.get_Item(index).y);
		Vector3 result = new Vector3(num, num2, z);
		if (!_cardPosx.ContainsKey(cardid))
		{
			_cardPosx.Add(cardid, num);
		}
		else
		{
			_cardPosx.set_Item(cardid, num);
		}
		return result;
	}

	private float RandomFarPosX(float minValue, float maxValue, int cardid)
	{
		Random random = new Random();
		float num;
		bool flag;
		do
		{
			num = Random.Range(minValue, maxValue);
			flag = true;
			foreach (KeyValuePair<int, float> item in _cardPosx)
			{
				if (item.Key == cardid || !(Mathf.Abs(num - item.Value) < 1f))
				{
					continue;
				}
				flag = false;
				break;
			}
		}
		while (!flag);
		return num;
	}

	public void RemoveCard(int cardId)
	{
		if (_cardPosx.ContainsKey(cardId))
		{
			_cardPosx.Remove(cardId);
		}
	}

	public void RemoveAllCard()
	{
		_cardPosx.Clear();
	}

	public int ReturnRandomIndex()
	{
		return Random.Range(0, _leftDownPos.Count);
	}

	public float ReturnModelSize(float y)
	{
		float num = 1f;
		return num + (MaxSize - 1f) * (y - _rightUpPos.get_Item(0).y) / (_leftDownPos.get_Item(_leftDownPos.Count - 1).y - _rightUpPos.get_Item(0).y);
	}

	public void ChangeAllColor(Color color, string meshPath)
	{
		for (int i = 0; i < changeSprites.Length; i++)
		{
			SpriteRenderer spriteRenderer = changeSprites[i];
			spriteRenderer.color = color;
		}
		Material mat = WMResources.Load<Material>(meshPath);
		Sea.materials[0].CopyPropertiesFromMaterial(mat);
	}
}
