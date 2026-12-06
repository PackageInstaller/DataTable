using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class GridLayout : UIBehaviour
{
	public List<Sprite> sources;

	public List<Vector3Int> datas;

	public Vector2 cellSize;

	public Vector2 spacing;

	private List<Image> NAKNDCAAJCM = new List<Image>();

	public uint Row = 10u;

	public uint Col = 10u;

	public void NIJCKENBIHJ()
	{
		datas.Clear();
		NAKNDCAAJCM.Clear();
		List<GameObject> list = new List<GameObject>();
		for (int i = 0; i < transform.childCount; i++)
		{
			Transform child = transform.GetChild(i);
			if (child.gameObject.name == "item")
			{
				list.Add(child.gameObject);
			}
		}
		foreach (GameObject item in list)
		{
			Object.DestroyImmediate(item);
		}
	}

	public void OOBMAFNFHCM()
	{
		int num = 0;
		Vector2 vector = Vector2.zero;
		RectTransform component = transform.GetComponent<RectTransform>();
		if (component != null)
		{
			vector = new Vector2((0f - component.rect.width) * component.pivot.x, (0f - component.rect.height) * component.pivot.y);
		}
		datas.Sort((Vector3Int a, Vector3Int b) => a.z - b.z);
		foreach (Vector3Int data in datas)
		{
			if (data.z >= 0 && data.z < sources.Count)
			{
				float x = vector.x + (float)data.x * (cellSize.x + spacing.x) + spacing.x + cellSize.x / 2f;
				float y = vector.y + (float)data.y * (cellSize.y + spacing.y) + spacing.y + cellSize.y / 2f;
				if (num == NAKNDCAAJCM.Count)
				{
					NAKNDCAAJCM.Add(PEPHGBKCIEH());
				}
				Image image = NAKNDCAAJCM.get_Item(num);
				num++;
				image.gameObject.SetActive(value: true);
				image.transform.localPosition = new Vector3(x, y, 0f);
				image.sprite = sources.get_Item(data.z);
				image.transform.GetComponent<RectTransform>().sizeDelta = cellSize;
			}
		}
		for (int num2 = num; num2 < NAKNDCAAJCM.Count; num2++)
		{
			NAKNDCAAJCM.get_Item(num2).gameObject.SetActive(value: false);
		}
	}

	public void PEFPIKNIMCM()
	{
		datas = new List<Vector3Int>((int)(Col * Row));
		for (int i = 0; i < Col; i++)
		{
			for (int j = 0; j < Row; j++)
			{
				datas.Add(new Vector3Int(i, j, 0));
			}
		}
		OOBMAFNFHCM();
	}

	private Image PEPHGBKCIEH()
	{
		GameObject gameObject = new GameObject("item");
		Image result = gameObject.AddComponent<Image>();
		gameObject.transform.SetParent(transform, worldPositionStays: false);
		return result;
	}
}
