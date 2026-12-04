#define LOG_PUBLISH
using System.Collections.Generic;
using CSnap.Core;
using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class IntegratedDropdownView : UIComponentBase
{
	public delegate int CustomRedDot(int id);

	public delegate bool CustomFuncOpen(int id);

	public delegate bool ClickCheck(int id);

	public delegate int ClickOption(int id);

	public delegate int ClickSortOption(int id, bool isReverse);

	public delegate void DelegateToggleChanged(int newId, int oldId);

	public enum CellType
	{
		None,
		Toggle,
		Sort
	}

	public class OptionData
	{
		public int curSelectIndex = -1;

		public string text;

		public ulong textId;

		private ulong redDotId;

		private int redDotType;

		private CustomRedDot customRedDot;

		private CustomRedDot customNewDot;

		private ulong funcOpenId;

		private ulong customFuncOpenTip;

		private CustomFuncOpen customFuncOpen;

		public ClickOption onClickOption;

		public ClickSortOption onClickSortOption;

		public ClickCheck onClickCheck;

		public CellType type;

		public bool isReverse;

		public int Order;

		public readonly int id;

		public readonly int index;

		public OptionData SetType(CellType type)
		{
			this.type = type;
			return this;
		}

		public OptionData setClickCallBack(ClickOption onClick)
		{
			onClickOption = onClick;
			type = CellType.Toggle;
			return this;
		}

		public OptionData setClickSortCallBack(ClickSortOption onClick)
		{
			onClickSortOption = onClick;
			type = CellType.Sort;
			return this;
		}

		public OptionData setClickCheckCallBack(ClickCheck onClickCheck)
		{
			this.onClickCheck = onClickCheck;
			return this;
		}

		public OptionData SetText(string text)
		{
			this.text = text;
			return this;
		}

		public OptionData SetText(ulong textId)
		{
			this.textId = textId;
			return this;
		}

		public OptionData(int id, int index)
		{
			this.index = index;
			this.id = id;
		}
	}

	public class OptionDataCell
	{
		public CellType type;

		public GameObject go;

		public UITextMeshPro textMeshPro;

		public Toggle toggle;

		public GameObject sortUp;

		public GameObject sortDown;

		public Button button;

		public int index;

		public bool isUse;
	}

	private MonoIntegratedDropdownView _monoData;

	private List<OptionData> _optionDatas;

	private Dictionary<int, OptionData> _optionDataDic;

	private List<OptionDataCell> _optionDataCells;

	private Dictionary<int, OptionDataCell> _optionDataCellsDic;

	private bool _isInit;

	private bool _isExpand;

	private int _toggleSelectId = -1;

	public DelegateToggleChanged OnToggleChanged;

	public ClickSortOption OnSortChanged;

	public UIPopMaskBlocker uiPopMaskBlocker;

	public void InitView()
	{
		if (!_isInit)
		{
			if (_monoData == null)
			{
				_monoData = GetComponent<MonoIntegratedDropdownView>();
			}
			if (uiPopMaskBlocker == null)
			{
				uiPopMaskBlocker = _monoData.transContent.GetComponent<UIPopMaskBlocker>();
			}
			if (_optionDatas == null)
			{
				_optionDatas = new List<OptionData>();
			}
			if (_optionDataDic == null)
			{
				_optionDataDic = new Dictionary<int, OptionData>();
			}
			if (_optionDataCells == null)
			{
				_optionDataCells = new List<OptionDataCell>();
			}
			if (_optionDataCellsDic == null)
			{
				_optionDataCellsDic = new Dictionary<int, OptionDataCell>();
			}
			gameObject.GetComponent<Button>().onClick.AddListener(OnClickBtn);
			uiPopMaskBlocker.SetOnClickFunc(OnClickBtn);
			UIUtils.SetActive(_monoData.goHide, flag: false);
			_isInit = true;
		}
	}

	public void Clear()
	{
		UIUtils.SetActive(gameObject, flag: false);
		_optionDatas.Clear();
		_optionDataDic.Clear();
		_toggleSelectId = -1;
		for (int i = 0; i < _optionDataCells.Count; i++)
		{
			_optionDataCells.get_Item(i).isUse = false;
			if (_optionDataCells.get_Item(i).type == CellType.Toggle)
			{
				_optionDataCells.get_Item(i).go.GetComponent<Toggle>().group = null;
			}
			UIUtils.SetActive(_optionDataCells.get_Item(i).go, flag: false);
		}
		_optionDataCellsDic.Clear();
	}

	public OptionData AddOptions(int id, ulong textId)
	{
		OptionData optionData = CreateOptionData(id);
		optionData.SetText(textId);
		return optionData;
	}

	public OptionData AddOptions(int id, string text)
	{
		OptionData optionData = CreateOptionData(id);
		optionData.SetText(text);
		return optionData;
	}

	public void Apply()
	{
		if (_optionDatas.Count == 0)
		{
			Clear();
			return;
		}
		UIUtils.SetActive(gameObject, flag: true);
		OptionData data = _optionDatas.get_Item(0);
		RefreshCurType(data);
		RefreshScroll();
		SetExpand(isExpand: false);
	}

	private OptionData CreateOptionData(int id)
	{
		if (_optionDatas == null)
		{
			_optionDatas = new List<OptionData>();
		}
		if (_optionDataDic == null)
		{
			_optionDataDic = new Dictionary<int, OptionData>();
		}
		OptionData optionData = new OptionData(id, _optionDatas.Count);
		optionData.Order = _optionDatas.Count;
		if (_optionDataDic.ContainsKey(id))
		{
			CSnapLogInstance.Error("ID冲突, 此选项无效，请检查是不是关闭的时候没有调用Close()" + id);
			return optionData;
		}
		_optionDatas.Add(optionData);
		_optionDataDic.Add(id, optionData);
		return optionData;
	}

	private void OnClickBtn()
	{
		SetExpand(!_isExpand);
	}

	private void RefreshCurType(OptionData data)
	{
		if (data.textId == 0L)
		{
			_monoData.txtCaptionType.SetText(data.text);
		}
		else
		{
			_monoData.txtCaptionType.SetText(data.textId);
		}
		UIUtils.SetActive(_monoData.imgDownType.gameObject, _isExpand);
		UIUtils.SetActive(_monoData.imgUpType.gameObject, !_isExpand);
	}

	private void SetExpand(bool isExpand)
	{
		_isExpand = isExpand;
		UIUtils.SetActive(_monoData.transContent.gameObject, _isExpand);
		UIUtils.SetActive(_monoData.imgDownType.gameObject, _isExpand);
		UIUtils.SetActive(_monoData.imgUpType.gameObject, !_isExpand);
		if (_isExpand)
		{
			uiPopMaskBlocker.CreateMaskBlocker();
		}
		else
		{
			uiPopMaskBlocker.ClearMaskBlocker();
		}
	}

	private void RefreshScroll()
	{
		for (int i = 0; i < _optionDatas.Count; i++)
		{
			OptionData optionData = _optionDatas.get_Item(i);
			if (optionData.type != CellType.None)
			{
				OptionDataCell cell = GetCell(optionData.type, optionData.index);
				switch (optionData.type)
				{
				case CellType.Toggle:
					cell.go.transform.parent = _monoData.goToggle.transform;
					cell.toggle.group = _monoData.goToggle.transform.GetComponent<ToggleGroup>();
					cell.toggle.isOn = i == 0;
					break;
				case CellType.Sort:
					cell.go.transform.parent = _monoData.goSort.transform;
					UIUtils.SetActive(cell.sortDown, !optionData.isReverse);
					UIUtils.SetActive(cell.sortUp, optionData.isReverse);
					break;
				}
				cell.go.transform.localScale = Vector3.one;
				cell.go.transform.localPosition = Vector3.zero;
				cell.go.transform.localRotation = Quaternion.identity;
				UIUtils.SetActive(cell.go, flag: true);
				if (optionData.textId == 0L)
				{
					cell.textMeshPro.SetText(optionData.text);
				}
				else
				{
					cell.textMeshPro.SetText(optionData.textId);
				}
			}
		}
	}

	private OptionDataCell GetCell(CellType type, int index)
	{
		for (int i = 1; i < _optionDataCells.Count; i++)
		{
			if (type == _optionDataCells.get_Item(i).type && !_optionDataCells.get_Item(i).isUse)
			{
				_optionDataCells.get_Item(i).isUse = true;
				_optionDataCellsDic.Add(index, _optionDataCells.get_Item(i));
				return _optionDataCells.get_Item(i);
			}
		}
		OptionDataCell cell = new OptionDataCell();
		cell.isUse = true;
		cell.index = index;
		switch (type)
		{
		case CellType.Toggle:
			cell.go = Object.Instantiate(_monoData.goItem.gameObject);
			cell.textMeshPro = cell.go.transform.Find("TxtToggle").GetComponent<UITextMeshPro>();
			cell.toggle = cell.go.GetComponent<Toggle>();
			cell.toggle.onValueChanged.AddListener((bool isOn) =>
			{
				if (isOn && cell.isUse && cell.index >= 0)
				{
					ToggleChanged(cell.index);
				}
			});
			break;
		case CellType.Sort:
		{
			cell.go = Object.Instantiate(_monoData.goSortItem.gameObject);
			cell.textMeshPro = cell.go.transform.Find("TxtSort").GetComponent<UITextMeshPro>();
			GameObject gameObject = cell.go.transform.Find("grpIcon").gameObject;
			cell.sortUp = gameObject.transform.Find("SortArrowUp").gameObject;
			cell.sortDown = gameObject.transform.Find("SortArrowDown").gameObject;
			cell.button = cell.go.GetComponent<Button>();
			cell.button.onClick.AddListener(() =>
			{
				if (cell.isUse && cell.index >= 0)
				{
					SortChanged(cell.index);
				}
			});
			break;
		}
		default:
			cell.go = new GameObject();
			break;
		}
		_optionDataCells.Add(cell);
		_optionDataCellsDic.Add(cell.index, cell);
		return cell;
	}

	private void ToggleChanged(int index)
	{
		_optionDatas.get_Item(index).onClickOption?.Invoke(index);
		OnToggleChanged?.Invoke(_optionDatas.get_Item(index).id, (_toggleSelectId != -1) ? _optionDataDic.get_Item(_toggleSelectId).id : (-1));
		_toggleSelectId = _optionDatas.get_Item(index).id;
		RefreshCurType(_optionDatas.get_Item(index));
		OnClickBtn();
	}

	private void SortChanged(int index)
	{
		OptionData optionData = _optionDatas.get_Item(index);
		optionData.isReverse = !optionData.isReverse;
		UIUtils.SetActive(_optionDataCellsDic.get_Item(index).sortDown, !optionData.isReverse);
		UIUtils.SetActive(_optionDataCellsDic.get_Item(index).sortUp, optionData.isReverse);
		optionData.onClickSortOption?.Invoke(index, optionData.isReverse);
		OnClickBtn();
	}
}
