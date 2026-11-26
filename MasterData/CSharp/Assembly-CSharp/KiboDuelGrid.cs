using System.Collections.Generic;
using UnityEngine;

public class KiboDuelGrid : MonoBehaviour
{
	public enum OpenDirection
	{
		None = -1,
		Left,
		Up,
		Right,
		Down
	}

	public float length;

	public float width;

	public OpenDirection openDirection = OpenDirection.None;

	[Space]
	[Space]
	public float lengthAdjust;

	public float widthAdjust;

	[Space]
	[Space]
	public GameObject cornerPrefab;

	public Vector2 cornerSize = new Vector2(2f, 2f);

	public float cornerStartAngle;

	[Space]
	[Space]
	public List<KiBoDuelGridPart> lengthParts;

	[Space]
	[Space]
	public List<KiBoDuelGridPart> widthParts;

	[SerializeField]
	[HideInInspector]
	private GameObject[] gridParts = new GameObject[4];

	private bool[] _cornerEnabled = new bool[4];

	private bool[] _widthEnabled = new bool[2];

	private bool[] _lengthEnabled = new bool[2];

	private float Length => length - lengthAdjust;

	private float Width => width - widthAdjust;

	public void SetSize(float inLength, float inWidth)
	{
		length = inLength;
		width = inWidth;
		UpdateGrid();
	}

	public void SetOpenDirection(int inOpenDirection)
	{
		openDirection = (OpenDirection)inOpenDirection;
		UpdatePartsState();
	}

	public void SetOpenDirection(OpenDirection inOpenDirection)
	{
		openDirection = inOpenDirection;
		UpdatePartsState();
	}

	private GameObject UpdateCorner(int index, int x, int z)
	{
		if (cornerPrefab == null)
		{
			return null;
		}
		GameObject part = GetPart(cornerPrefab, index);
		if (_cornerEnabled[index])
		{
			part.SetActive(value: true);
			part.transform.localPosition = ComputePosition(x, z);
			int num = index;
			if (index == 2)
			{
				num = 3;
			}
			if (index == 3)
			{
				num = 2;
			}
			part.transform.localRotation = Quaternion.Euler(0f, cornerStartAngle + (float)(num * 90), 0f);
		}
		else
		{
			part.SetActive(value: false);
		}
		return part;
	}

	private GameObject GetPart(GameObject prefab, int realIndex)
	{
		if (gridParts[realIndex] == null)
		{
			gridParts[realIndex] = CreateNewParts(prefab);
		}
		return gridParts[realIndex];
	}

	private GameObject CreateNewParts(GameObject prefab, bool rotate = false)
	{
		if (prefab == null)
		{
			return null;
		}
		GameObject gameObject = Object.Instantiate(prefab, transform, worldPositionStays: true);
		gameObject.transform.localScale = Vector3.one;
		if (rotate)
		{
			gameObject.transform.localRotation = Quaternion.Euler(new Vector3(0f, 90f, 0f));
		}
		return gameObject;
	}

	private Vector3 ComputePosition(int x, int y)
	{
		return new Vector3((float)x * Length / 2f, 0f, (float)y * Width / 2f);
	}

	public void InitParts(bool immediate = false)
	{
		int childCount = transform.childCount;
		for (int i = 0; i < childCount; i++)
		{
			if (immediate)
			{
				Object.DestroyImmediate(transform.GetChild(0).gameObject);
			}
			else
			{
				Object.Destroy(transform.GetChild(childCount - 1 - i).gameObject);
			}
		}
		for (int j = 0; j < 4; j++)
		{
			gridParts[j] = CreateNewParts(cornerPrefab);
		}
		foreach (KiBoDuelGridPart lengthPart in lengthParts)
		{
			lengthPart.Init(transform, inIsLength: true);
		}
		foreach (KiBoDuelGridPart widthPart in widthParts)
		{
			widthPart.Init(transform, inIsLength: false);
		}
		UpdateGrid();
	}

	private void UpdateCorner()
	{
		if (!(cornerPrefab == null))
		{
			UpdateCorner(0, 1, 1);
			UpdateCorner(1, 1, -1);
			UpdateCorner(2, -1, 1);
			UpdateCorner(3, -1, -1);
		}
	}

	public void UpdatePartsState()
	{
		for (int i = 0; i < _cornerEnabled.Length; i++)
		{
			_cornerEnabled[i] = true;
		}
		for (int j = 0; j < _lengthEnabled.Length; j++)
		{
			_lengthEnabled[j] = true;
		}
		for (int k = 0; k < _widthEnabled.Length; k++)
		{
			_widthEnabled[k] = true;
		}
		switch (openDirection)
		{
		case OpenDirection.Left:
			_cornerEnabled[2] = false;
			_cornerEnabled[3] = false;
			_widthEnabled[1] = false;
			break;
		case OpenDirection.Right:
			_cornerEnabled[0] = false;
			_cornerEnabled[1] = false;
			_widthEnabled[0] = false;
			break;
		case OpenDirection.Up:
			_cornerEnabled[0] = false;
			_cornerEnabled[2] = false;
			_lengthEnabled[0] = false;
			break;
		case OpenDirection.Down:
			_cornerEnabled[1] = false;
			_cornerEnabled[3] = false;
			_lengthEnabled[1] = false;
			break;
		}
	}

	public void UpdateGrid()
	{
		UpdateCorner();
		if (lengthParts.Count > 0)
		{
			foreach (KiBoDuelGridPart lengthPart in lengthParts)
			{
				lengthPart?.UpdateSize(Length, Width, cornerSize, _lengthEnabled);
			}
		}
		if (widthParts.Count <= 0)
		{
			return;
		}
		foreach (KiBoDuelGridPart widthPart in widthParts)
		{
			widthPart?.UpdateSize(Length, Width, cornerSize, _widthEnabled);
		}
	}
}
