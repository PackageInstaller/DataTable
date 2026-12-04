using IQIGame.Onigao.Framework;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

[RequireComponent(typeof(ExImage))]
public class UIImageItemInfo : MonoBehaviour
{
	private ExImage _image;

	public ImageItem[] dataArray;

	public ExImage image
	{
		get
		{
			if (_image == null)
			{
				_image = GetComponent<ExImage>();
			}
			return _image;
		}
	}

	public void SetIndex(int index)
	{
		Sprite sprite = null;
		if (dataArray != null && dataArray.Length > index && index >= 0)
		{
			sprite = dataArray[index].icon;
		}
		else
		{
			Debug.LogWarning($"{gameObject}:当前数组为空或者索引({index})越界，请检查");
		}
		image.sprite = sprite;
	}

	public Sprite GetIndex(int index)
	{
		Sprite result = null;
		if (dataArray != null && dataArray.Length > index && index >= 0)
		{
			result = dataArray[index].icon;
		}
		else
		{
			Debug.LogWarning($"{gameObject}:当前数组为空或者索引({index})越界，请检查");
		}
		return result;
	}
}
