using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class MoveNPC : MonoBehaviour
{
	[SerializeField]
	public GameObject m_floor;

	[SerializeField]
	public int m_checkerboardPerRow = 4;

	[SerializeField]
	public int m_checkerboardPerLine = 4;

	[SerializeField]
	public GameObject m_NPC1;

	[SerializeField]
	public GameObject m_NPC2;

	[SerializeField]
	public GameObject m_NPC3;

	[SerializeField]
	public int m_regionSizeMax = 5;

	[SerializeField]
	public int m_transitionFrameMax = 120;

	private Dictionary<int, Vector2> m_addCheckerboardInfos;

	private Dictionary<int, Vector2> m_removeCheckerboardInfos;

	private Vector2 m_intervalCoord;

	private Vector2 m_floorStartPos;

	private FogOfWarPass m_fogOfWarPass;

	private bool test = true;

	public bool m_active = true;

	private int count;

	private void OnEnable()
	{
		m_fogOfWarPass = GetComponent<FogOfWarPass>();
		if (!(m_fogOfWarPass == null))
		{
			m_addCheckerboardInfos = new Dictionary<int, Vector2>();
			m_removeCheckerboardInfos = new Dictionary<int, Vector2>();
			InitNPCInfo();
		}
	}

	private void OnDisable()
	{
		if (!(m_fogOfWarPass == null))
		{
			m_addCheckerboardInfos.Clear();
			m_removeCheckerboardInfos.Clear();
		}
	}

	public void InitNPCInfo()
	{
		if (m_floor != null)
		{
			Bounds bounds = m_floor.GetComponent<MeshFilter>().sharedMesh.bounds;
			Vector4 vector = new Vector4(bounds.min.x, bounds.min.y, bounds.min.z, 1f);
			vector = m_floor.transform.localToWorldMatrix * vector;
			Vector4 vector2 = new Vector4(bounds.max.x, bounds.max.y, bounds.max.z, 1f);
			vector2 = m_floor.transform.localToWorldMatrix * vector2;
			m_intervalCoord = new Vector2((vector2 - vector).x / (float)m_checkerboardPerLine, (vector2 - vector).z / (float)m_checkerboardPerRow);
			m_floorStartPos = new Vector2(vector.x, vector.z);
			if (m_fogOfWarPass != null)
			{
				m_fogOfWarPass.SetCheckboardInfo(m_floorStartPos.x, m_floorStartPos.y, m_intervalCoord.x);
			}
		}
	}

	private void Update()
	{
		if (!(m_fogOfWarPass == null))
		{
			m_fogOfWarPass.DrawFogOfWar();
			if (!(m_floor == null) && !(m_NPC1 == null) && !(m_NPC2 == null) && !(m_NPC3 == null))
			{
				TransitionCheckerboardInfo();
				count = (count + 1) % 10;
				m_fogOfWarPass.EnableFogOfWar = m_active;
			}
		}
	}

	private void FixedUpdate()
	{
		if (!(m_fogOfWarPass == null) && !(m_floor == null) && !(m_NPC1 == null) && !(m_NPC2 == null) && !(m_NPC3 == null))
		{
			AutoMoveNPC();
		}
	}

	private void AutoMoveNPC()
	{
		Dictionary<int, Vector3> dictionary = new Dictionary<int, Vector3>();
		RandomNPCInfo(m_NPC1.transform, dictionary);
		RandomNPCInfo(m_NPC2.transform, dictionary);
		RandomNPCInfo(m_NPC3.transform, dictionary);
		Dictionary<int, Vector2> dictionary2 = ConvertNpcInfosToCheckerboardInfos(dictionary);
		UpdateCheckerboardInfo(dictionary2);
	}

	private Dictionary<int, Vector2> ConvertNpcInfosToCheckerboardInfos(Dictionary<int, Vector3> _1)
	{
		Dictionary<int, Vector2> dictionary = new Dictionary<int, Vector2>();
		int num = 0;
		int num2 = 0;
		int _2 = 0;
		int _3 = 0;
		int num3 = 0;
		int num4 = 0;
		foreach (KeyValuePair<int, Vector3> item in _1)
		{
			GetCheckBoradCoord(item.Key, ref _2, ref _3);
			num3 = Mathf.Max(Mathf.RoundToInt(item.Value.x * 0.5f) - 1, 0);
			num4 = Mathf.FloorToInt(item.Value.x * 0.5f);
			for (int i = -num3; i <= num4; i++)
			{
				for (int j = -num3; j <= num4; j++)
				{
					num = _2 + i;
					num2 = _3 + j;
					if (!dictionary.ContainsKey(GetIndex(num, num2)))
					{
						dictionary.Add(GetIndex(num, num2), new Vector2(item.Value.y, item.Value.z));
					}
				}
			}
		}
		return dictionary;
	}

	private void UpdateCheckerboardInfo(Dictionary<int, Vector2> _1)
	{
		List<int> list = new List<int>();
		foreach (int key in m_addCheckerboardInfos.Keys)
		{
			if (!_1.ContainsKey(key))
			{
				list.Add(key);
			}
		}
		foreach (int item in list)
		{
			m_removeCheckerboardInfos.Add(item, m_addCheckerboardInfos.get_Item(item));
			m_addCheckerboardInfos.Remove(item);
		}
		foreach (KeyValuePair<int, Vector2> item2 in _1)
		{
			if (!m_addCheckerboardInfos.ContainsKey(item2.Key))
			{
				if (m_removeCheckerboardInfos.ContainsKey(item2.Key))
				{
					m_addCheckerboardInfos.Add(item2.Key, m_removeCheckerboardInfos.get_Item(item2.Key));
					m_removeCheckerboardInfos.Remove(item2.Key);
				}
				else
				{
					m_addCheckerboardInfos.Add(item2.Key, item2.Value);
				}
			}
		}
	}

	private void TransitionCheckerboardInfo()
	{
		int  = 0;
		int _2 = 0;
		float num = 0f;
		List<Vector3> list = new List<Vector3>();
		foreach (int item in m_addCheckerboardInfos.Keys.ToList())
		{
			float num2 = Mathf.Min(m_addCheckerboardInfos.get_Item(item).x + 1f, m_addCheckerboardInfos.get_Item(item).y);
			Vector2 value = new Vector2(num2, m_addCheckerboardInfos.get_Item(item).y);
			m_addCheckerboardInfos.set_Item(item, value);
			GetCheckBoradCoord(item, ref , ref _2);
			num = num2 / m_addCheckerboardInfos.get_Item(item).y;
			list.Add(new Vector3(, _2, num));
		}
		List<int> list2 = m_removeCheckerboardInfos.Keys.ToList();
		List<int> list3 = new List<int>();
		foreach (int item2 in list2)
		{
			float num3 = Mathf.Max(m_removeCheckerboardInfos.get_Item(item2).x - 1f, 0f);
			Vector2 value2 = new Vector2(num3, m_removeCheckerboardInfos.get_Item(item2).y);
			m_removeCheckerboardInfos.set_Item(item2, value2);
			if (num3 == 0f)
			{
				list3.Add(item2);
				continue;
			}
			GetCheckBoradCoord(item2, ref , ref _2);
			num = num3 / m_removeCheckerboardInfos.get_Item(item2).y;
			list.Add(new Vector3(, _2, num));
		}
		foreach (int item3 in list3)
		{
			m_removeCheckerboardInfos.Remove(item3);
		}
		m_fogOfWarPass.FillBufferElements(list);
	}

	private int GetIndex(int _1, int _1)
	{
		return _1 * m_checkerboardPerLine + _1;
	}

	private void GetCheckBoradCoord(int _1, ref int _1, ref int _1)
	{
		_1 /= m_checkerboardPerLine;
		_1 -= _1 * m_checkerboardPerLine;
	}

	private void RandomNPCInfo(Transform _1, Dictionary<int, Vector3> _1)
	{
		int num = Random.Range(15, 25);
		int num2 = Random.Range(15, 25);
		Random.Range(2, m_regionSizeMax);
		Vector2 nPCWorldPos = GetNPCWorldPos(num, num2);
		_1.position = new Vector3(nPCWorldPos.x, _1.position.y, nPCWorldPos.y);
		int index = GetIndex(num, num2);
		if (!_1.ContainsKey(index))
		{
			_1.Add(index, new Vector3(m_regionSizeMax, 0f, m_transitionFrameMax));
		}
	}

	private Vector2 GetNPCWorldPos(int _1, int _1)
	{
		return new Vector2((float)_1 * m_intervalCoord.x + m_floorStartPos.x, (float)_1 * m_intervalCoord.y + m_floorStartPos.y);
	}
}
