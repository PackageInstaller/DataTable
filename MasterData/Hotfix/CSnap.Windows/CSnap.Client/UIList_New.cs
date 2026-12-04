using System;
using System.Collections.Generic;
using UnityEngine;

namespace CSnap.Client;

[DisallowMultipleComponent]
[AddComponentMenu("UI/UIListNew")]
public class UIList_New : UIComponentBase, IUIList
{
	[Header("资源预加载配置")]
	[SerializeField]
	private int preLoadNum;

	[SerializeField]
	private GameObject[] preLoadGoArr;

	private Action<GameObject> IdleCallback;

	public RectTransform RectTrans;

	public GameObject TemplateItem;

	public GameObject[] MultiTemplateItem;

	public UILayoutGroup layoutGrp;

	private bool _isInitialized;

	private int _itemCounter;

	private List<GameObject> _activeItems = new List<GameObject>(4);

	private Stack<GameObject> _templatePools;

	private Dictionary<string, Stack<GameObject>> _multiTemplatePools;

	private int _preLoadIdx;

	public override void Init()
	{
		if (!_isInitialized)
		{
			if (RectTrans == null)
			{
				RectTrans = transform as RectTransform;
			}
			if (layoutGrp == null)
			{
				layoutGrp = GetComponent<UILayoutGroup>();
			}
			InitializePool();
			_isInitialized = true;
		}
	}

	protected override void OnDestroy()
	{
		Clear();
		base.OnDestroy();
	}

	public void PreLoad_NonRunTime(bool reverse = false)
	{
	}

	public GameObject[] GetAllPreloadedItems()
	{
		return preLoadGoArr;
	}

	public void BeginPreloadedItemsUsage()
	{
		_preLoadIdx = 0;
	}

	public GameObject GetNextPreloadedItem()
	{
		if (_preLoadIdx < preLoadGoArr.Length)
		{
			GameObject obj = preLoadGoArr[_preLoadIdx++];
			UIUtils.SetActive(obj, flag: true);
			return obj;
		}
		return null;
	}

	public void FinishPreloadedItemsUsage()
	{
		if (_preLoadIdx < preLoadGoArr.Length)
		{
			for (int i = _preLoadIdx; i < preLoadGoArr.Length; i++)
			{
				UIUtils.SetActive(preLoadGoArr[i], flag: false);
			}
		}
	}

	public void DynPreLoadListItem(int num)
	{
		DynPreLoadListItem(string.Empty, num);
	}

	public void DynPreLoadListItem(string templateName, int num)
	{
		if (!_isInitialized)
		{
			Init();
		}
		int num2 = num;
		Stack<GameObject> value;
		if (string.IsNullOrEmpty(templateName))
		{
			num2 -= _templatePools.Count;
		}
		else if (_multiTemplatePools.TryGetValue(templateName, out value))
		{
			num2 -= value.Count;
		}
		if (num2 < 1)
		{
			return;
		}
		for (int i = 0; i < num; i++)
		{
			GameObject gameObject = CreateNewItem(templateName, transform);
			gameObject.SetActive(value: true);
			if (gameObject != null)
			{
				RecycleItem(gameObject, templateName);
			}
		}
	}

	public void SetIdleCallback(Action<GameObject> idleCallback)
	{
		IdleCallback = idleCallback;
	}

	public GameObject AddListItem()
	{
		return AddItemInternal(string.Empty);
	}

	public GameObject AddListItem(int siblingIndex)
	{
		return AddItemInternal(string.Empty, isFront: false, siblingIndex);
	}

	public GameObject AddListItemFront()
	{
		return AddItemInternal(string.Empty, isFront: true);
	}

	public GameObject AddMultiItem(string templateName)
	{
		return AddItemInternal(templateName);
	}

	public GameObject AddMultiItemFront(string templateName)
	{
		return AddItemInternal(templateName, isFront: true);
	}

	public void IdleItem(GameObject item)
	{
		if (!_isInitialized)
		{
			Init();
		}
		int num = _activeItems.FindIndex((GameObject t) => t.gameObject == item);
		if (num >= 0)
		{
			RecycleItem(item, GetTemplateName(item));
			_activeItems.RemoveAt(num);
		}
	}

	public void IdleItemByIndex(int index)
	{
		if (!_isInitialized)
		{
			Init();
		}
		GameObject item = _activeItems.get_Item(index);
		RecycleItem(item, GetTemplateName(item));
		_activeItems.RemoveAt(index);
	}

	public void IdleAll()
	{
		if (_isInitialized)
		{
			for (int num = _activeItems.Count - 1; num >= 0; num--)
			{
				RecycleItem(_activeItems.get_Item(num), GetTemplateName(_activeItems.get_Item(num)));
			}
			_activeItems.Clear();
			_itemCounter = 0;
		}
	}

	private void InitializePool()
	{
		if (TemplateItem != null)
		{
			TemplateItem.SetActive(value: false);
			_templatePools = new Stack<GameObject>();
		}
		if (MultiTemplateItem != null)
		{
			_multiTemplatePools = new Dictionary<string, Stack<GameObject>>();
			GameObject[] multiTemplateItem = MultiTemplateItem;
			foreach (GameObject gameObject in multiTemplateItem)
			{
				gameObject.SetActive(value: false);
				_multiTemplatePools.set_Item(gameObject.name, new Stack<GameObject>());
			}
		}
		if (preLoadGoArr == null || preLoadGoArr.Length == 0)
		{
			return;
		}
		for (int j = 0; j < preLoadGoArr.Length; j++)
		{
			if (preLoadGoArr[j] != null)
			{
				_templatePools.Push(preLoadGoArr[j]);
			}
		}
	}

	private GameObject AddItemInternal(string templateName, bool isFront = false, int siblingIndex = -1)
	{
		if (!_isInitialized)
		{
			Init();
		}
		if (!GetPoolItem(templateName, out var item))
		{
			item = CreateNewItem(templateName, RectTrans);
		}
		item.SetActive(value: true);
		int num = ++_itemCounter;
		if (string.IsNullOrEmpty(templateName))
		{
			item.name = $"{TemplateItem.name}_{num}";
		}
		else
		{
			item.name = $"{templateName}_{num}";
		}
		if (isFront)
		{
			item.transform.SetAsFirstSibling();
			_activeItems.Insert(0, item);
		}
		else
		{
			siblingIndex = ((siblingIndex > 0) ? siblingIndex : num);
			item.transform.SetSiblingIndex(siblingIndex);
			_activeItems.Add(item);
		}
		return item;
	}

	private bool GetPoolItem(string templateName, out GameObject item)
	{
		item = null;
		Stack<GameObject> value;
		if (string.IsNullOrEmpty(templateName))
		{
			if (_templatePools.Count > 0)
			{
				item = _templatePools.Pop();
				return true;
			}
		}
		else if (_multiTemplatePools.TryGetValue(templateName, out value) && value.Count > 0)
		{
			item = value.Pop();
			return true;
		}
		return false;
	}

	private GameObject CreateNewItem(string templateName, Transform parent)
	{
		GameObject gameObject = ((!string.IsNullOrEmpty(templateName)) ? GetMultiTemplate(templateName) : GetTemplate());
		if (gameObject == null)
		{
			Debug.LogError("[UIList] Template " + templateName + " not found!");
			return null;
		}
		return UnityEngine.Object.Instantiate(gameObject, parent);
	}

	private void RecycleItem(GameObject item, string templateName)
	{
		item.SetActive(value: false);
		Stack<GameObject> value;
		if (string.IsNullOrEmpty(templateName))
		{
			_templatePools.Push(item);
		}
		else if (_multiTemplatePools.TryGetValue(templateName, out value))
		{
			value.Push(item);
		}
		IdleCallback?.Invoke(item);
	}

	private GameObject GetTemplate()
	{
		return TemplateItem;
	}

	private GameObject GetMultiTemplate(string templateName)
	{
		GameObject[] multiTemplateItem = MultiTemplateItem;
		foreach (GameObject gameObject in multiTemplateItem)
		{
			if (gameObject.name == templateName)
			{
				return gameObject;
			}
		}
		return null;
	}

	private string GetTemplateName(GameObject item)
	{
		if (_multiTemplatePools != null)
		{
			foreach (string key in _multiTemplatePools.Keys)
			{
				if (item.name.StartsWith(key))
				{
					return key;
				}
			}
		}
		return string.Empty;
	}

	public void Clear()
	{
		if (!_isInitialized)
		{
			return;
		}
		preLoadGoArr = null;
		for (int num = _activeItems.Count - 1; num >= 0; num--)
		{
			IdleCallback?.Invoke(_activeItems.get_Item(num));
			UnityEngine.Object.Destroy(_activeItems.get_Item(num));
		}
		_activeItems.Clear();
		if (_templatePools != null)
		{
			while (_templatePools.Count > 0)
			{
				UnityEngine.Object.Destroy(_templatePools.Pop());
			}
			_templatePools = null;
		}
		if (_multiTemplatePools != null)
		{
			foreach (Stack<GameObject> value in _multiTemplatePools.Values)
			{
				while (value.Count > 0)
				{
					UnityEngine.Object.Destroy(value.Pop());
				}
			}
			_multiTemplatePools.Clear();
			_multiTemplatePools = null;
		}
		_isInitialized = false;
		_itemCounter = 0;
	}

	public int GetItemCount()
	{
		return _activeItems.Count;
	}

	public GameObject GetItemByIndex(int index)
	{
		if (index < 0 || index >= _activeItems.Count)
		{
			return null;
		}
		return _activeItems.get_Item(index).gameObject;
	}

	public List<GameObject> GetChildList()
	{
		return _activeItems;
	}
}
