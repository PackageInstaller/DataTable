using System.Collections.Generic;
using System.Linq;
using IQIGame.Rendering;
using UnityEngine;
using UnityEngine.UI;

public class BinPackingTestByImage : MonoBehaviour
{
	private struct TestBox
	{
		public Vector2Int size;

		public int index;

		public int Area => size.x * size.y;
	}

	public Vector2Int size;

	public Color backgroundColor;

	public int randomCount;

	private List<RectTransform> rectBoxes;

	private List<RectTransform> background;

	private BinPacker packer;

	private BinPacker Packer
	{
		get
		{
			if (packer == null)
			{
				packer = new BinPacker();
			}
			return packer;
		}
	}

	private void Awake()
	{
		packer = new BinPacker();
	}

	private void Prepare()
	{
		rectBoxes = (from i in GetComponentsInChildren<Image>()
			select i.rectTransform).ToList();
		background = (from i in GetComponentsInChildren<RawImage>()
			select i.rectTransform).ToList();
		Packer.Init(size.x, size.y);
		for (int num = 0; num < rectBoxes.Count; num++)
		{
			rectBoxes.get_Item(num).name = "-1";
			rectBoxes.get_Item(num).SetParent(transform);
			SetAnchorToBL(rectBoxes.get_Item(num));
		}
	}

	public void Packing()
	{
		Prepare();
		(TestBox, BinPacker.Rectangle)[] array = (from b in rectBoxes.Select((RectTransform r, int i) => new TestBox
			{
				size = new Vector2Int((int)r.sizeDelta.x, (int)r.sizeDelta.y),
				index = i
			})
			orderby Packer.SlimWeight(b.size) descending
			select (b: b, Packer.PackingByBL(b.size, rotate: false))).ToArray();
		for (int num = 0; num < array.Length; num++)
		{
			TestBox item = array[num].Item1;
			BinPacker.Rectangle item2 = array[num].Item2;
			RectTransform backGround = GetBackGround(item2.pageIndex);
			PlaceRect(item, item2, backGround, num);
		}
	}

	public void PackingByRandom()
	{
		int childCount = transform.childCount;
		for (int i = 0; i < childCount; i++)
		{
			Object.DestroyImmediate(transform.GetChild(0).gameObject);
		}
		for (int j = 0; j < randomCount; j++)
		{
			float num = Random.Range(0f, 1f);
			float num2 = Random.Range(0f, 1f);
			float r = Random.Range(0.3f, 1f);
			float g = Random.Range(0.2f, 0.8f);
			float b = Random.Range(0.1f, 0.5f);
			Color c = new Color(r, g, b, 1f);
			CreateRT("img", rawImg: false, c).sizeDelta = new Vector2(num * (float)size.x, num2 * (float)size.y);
		}
		Packing();
	}

	private RectTransform CreateRT(string name, bool rawImg, Color c)
	{
		GameObject gameObject = new GameObject(name);
		gameObject.transform.SetParent(transform);
		RectTransform result = gameObject.AddComponent<RectTransform>();
		if (rawImg)
		{
			gameObject.AddComponent<RawImage>().color = c;
			return result;
		}
		gameObject.AddComponent<Image>().color = c;
		return result;
	}

	private RectTransform GetBackGround(int index)
	{
		if (background.Count <= index)
		{
			background.Add(CreateRT("Bg" + index, rawImg: true, backgroundColor));
		}
		RectTransform rectTransform = background.get_Item(index);
		SetAnchorToBL(rectTransform);
		rectTransform.sizeDelta = size;
		rectTransform.anchoredPosition = new Vector2(index * size.x + 10 * index, 0f);
		return rectTransform;
	}

	private void PlaceRect(TestBox packed, BinPacker.Rectangle rect, RectTransform root, int index)
	{
		RectTransform rectTransform = rectBoxes.get_Item(packed.index);
		rectTransform.name = index.ToString();
		rectTransform.SetParent(root);
		rectTransform.anchoredPosition = new Vector2(rect.pos.x, rect.pos.y);
	}

	private void SetAnchorToBL(RectTransform rt)
	{
		rt.anchorMin = Vector2.zero;
		rt.anchorMax = Vector2.zero;
		rt.pivot = Vector2.zero;
	}
}
