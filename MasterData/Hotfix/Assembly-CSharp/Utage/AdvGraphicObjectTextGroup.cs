using System.Collections.Generic;
using CommonFrameWork;
using TMPro;
using UnityEngine;

namespace Utage;

public class AdvGraphicObjectTextGroup : AdvGraphicObjectPrefabBase
{
	private const string ItemTextPath = "Assets/ConfigPrefab/AVG/Item/ITEM_Text.prefab";

	private List<GameObject> _items = new List<GameObject>();

	private CanvasGroup _canvasGroup;

	private Timer _timer;

	protected override void ChangeResourceOnDrawSub(AdvGraphicInfo grapic)
	{
	}

	public void Load(List<AdvCommandTextGroup.TextItem> textList, float fadeInTime)
	{
		foreach (AdvCommandTextGroup.TextItem text in textList)
		{
			GameObject gameObject = Singleton<AHLDGDCHIPA>.Instance.OFAKLPKEPBD("Assets/ConfigPrefab/AVG/Item/ITEM_Text.prefab");
			gameObject.transform.SetParent(transform);
			gameObject.transform.localPosition = new Vector3(text.OffsetX, text.OffsetY, 0f);
			gameObject.transform.localRotation = Quaternion.Euler(0f, 0f, text.Rotation);
			gameObject.transform.localScale = Vector3.one;
			TextMeshProUGUI component = gameObject.GetComponent<TextMeshProUGUI>();
			component.text = text.Text;
			component.fontSize = text.TextSize;
			_items.Add(gameObject);
		}
		if (fadeInTime > 0f)
		{
			_canvasGroup = base.gameObject.GetComponent<CanvasGroup>();
			if (_canvasGroup == null)
			{
				_canvasGroup = base.gameObject.AddComponent<CanvasGroup>();
			}
			_timer = base.gameObject.AddComponent<Timer>();
			_timer.AutoDestroy = true;
			_timer.StartTimer(fadeInTime, unscaled: false, null, (Timer timer) =>
			{
				_canvasGroup.alpha = timer.Time01;
			});
		}
	}

	public void Skip(float fadeOutTime)
	{
		if (fadeOutTime > 0f)
		{
			_canvasGroup = gameObject.GetComponent<CanvasGroup>();
			if (_canvasGroup == null)
			{
				_canvasGroup = gameObject.AddComponent<CanvasGroup>();
			}
			_timer = gameObject.AddComponent<Timer>();
			_timer.AutoDestroy = true;
			_timer.StartTimer(fadeOutTime, unscaled: false, null, (Timer t) =>
			{
				_canvasGroup.alpha = 1f - t.Time01;
			}, (Timer t) =>
			{
				ClearItems();
			});
		}
		else
		{
			ClearItems();
		}
	}

	private void ClearItems()
	{
		int count = _items.Count;
		for (int i = 0; i < count; i++)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(_items.get_Item(i));
		}
		_items.Clear();
	}
}
