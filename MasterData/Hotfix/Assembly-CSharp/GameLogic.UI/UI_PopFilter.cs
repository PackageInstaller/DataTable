using System.Collections.Generic;
using System.Linq;
using Framework.Helper;
using Framework.Signal;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.UI;

public class UI_PopFilter : UIBase
{
	public GameObject uiObj_filterTypeGrid;

	public UICtrl_FilterEntry uiCtrl_filterEntryInst;

	public GameObject btn_hideSuit;

	private List<UICtrl_FilterEntry> _listFilterEntry = new List<UICtrl_FilterEntry>();

	private Dictionary<FiltType, List<int>> _init_filter = new Dictionary<FiltType, List<int>>();

	private bool _init_hideSpecialSuit;

	public UILabel label_specialTips;

	private int _starCount;

	private FilterData _src;

	public int StarCount => _starCount;

	protected override void callBack_Release_A(int in_index)
	{
	}

	protected override void callBack_Release_B(int in_index)
	{
	}

	protected override void setupDelegateCmd()
	{
	}

	public override void Init()
	{
		base.Init();
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_PopFilter_InitData>(CallBack_InitData);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_PopFilter_RefreshFiltData>(CallBack_RefreshFiltData);
		_listFilterEntry.Clear();
		_listFilterEntry.Add(uiCtrl_filterEntryInst);
	}

	public override void Term()
	{
		base.Term();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_PopFilter_InitData>(CallBack_InitData);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_PopFilter_RefreshFiltData>(CallBack_RefreshFiltData);
		_listFilterEntry.Clear();
		_listFilterEntry = null;
		_src = null;
	}

	private void CallBack_InitData(FilterData src)
	{
		_src = src;
		if (_src == null)
		{
			return;
		}
		_init_hideSpecialSuit = _src.HideSpecialSuit;
		_init_filter.Clear();
		_starCount = _src.StarCount;
		FiltType[] array = src.Filters.Keys.ToArray();
		FiltType[] array2 = array;
		foreach (FiltType key in array2)
		{
			_init_filter.Add(key, new List<int>(src.Filters.get_Item(key)));
		}
		if (array != null)
		{
			if (array.Length <= _listFilterEntry.Count)
			{
				for (int j = 0; j < _listFilterEntry.Count; j++)
				{
					if (j < array.Length)
					{
						GLMisc.SetActive(_listFilterEntry.get_Item(j).gameObject, in_enable: true);
					}
					else
					{
						GLMisc.SetActive(_listFilterEntry.get_Item(j).gameObject, in_enable: false);
					}
				}
			}
			else
			{
				for (int k = 0; k < array.Length; k++)
				{
					if (k < _listFilterEntry.Count)
					{
						GLMisc.SetActive(_listFilterEntry.get_Item(k).gameObject, in_enable: true);
						continue;
					}
					UICtrl_FilterEntry item = Object.Instantiate(uiCtrl_filterEntryInst.gameObject, uiObj_filterTypeGrid.transform).SafeAddComponent<UICtrl_FilterEntry>();
					_listFilterEntry.Add(item);
				}
			}
			for (int l = 0; l < array.Length; l++)
			{
				_listFilterEntry.get_Item(l).RefreshData(this, array[l]);
			}
		}
		RefreshContentPosition();
		GLMisc.SetActive(btn_hideSuit, _src.Filters.ContainsKey(FiltType.Suit) || _src.Filters.ContainsKey(FiltType.Seat) || _src._showSpecialTips);
		if (!string.IsNullOrEmpty(_src._specialTips))
		{
			GLMisc.SetText(label_specialTips, _src._specialTips);
		}
		else
		{
			GLMisc.SetText(label_specialTips, GLMisc.StringText("Prefab_AutoExportText468"));
		}
		CallBack_RefreshFiltData(_src.Filters);
	}

	private void CallBack_RefreshFiltData(Dictionary<FiltType, List<int>> dictFiltType)
	{
		if (_listFilterEntry == null || dictFiltType == null)
		{
			return;
		}
		for (int i = 0; i < _listFilterEntry.Count; i++)
		{
			if (dictFiltType.ContainsKey(_listFilterEntry.get_Item(i).Type))
			{
				_listFilterEntry.get_Item(i).RefreshSelect(dictFiltType.get_Item(_listFilterEntry.get_Item(i).Type));
			}
			else
			{
				_listFilterEntry.get_Item(i).RefreshSelect(null);
			}
		}
		if (btn_hideSuit != null)
		{
			GLMisc.SetActive(btn_hideSuit.transform, "btnHideSuit/Content/Select", _src.HideSpecialSuit);
			GLMisc.SetActive(btn_hideSuit.transform, "btnHideSuit/Content/Unselect", !_src.HideSpecialSuit);
		}
	}

	public void OnClickHideSpecialSuit()
	{
		_src.SetHidelSpecial();
	}

	public void OnClickCancel()
	{
		_src.SetHidelSpecial(_init_hideSpecialSuit);
		_src.SetFilter(_init_filter);
		_src.ActionFiltEvent();
		closeMe();
	}

	public void OnClickSure()
	{
		_src.ActionFiltEvent();
		closeMe();
	}

	public void ResetData()
	{
		_src.Reset();
	}

	public void SetFilterAll(FiltType filt)
	{
		_src.SetFilterAll(filt);
	}

	public void SetFilter(FiltType filt, int uid)
	{
		_src.SetFilter(filt, uid);
	}

	public void RefreshContentPosition()
	{
		float num = 0f;
		float num2 = 50f;
		for (int i = 0; i < _listFilterEntry.Count; i++)
		{
			if (GLMisc.GetActive(_listFilterEntry.get_Item(i)))
			{
				Vector3 localPosition = _listFilterEntry.get_Item(i).transform.localPosition;
				localPosition.y = num;
				_listFilterEntry.get_Item(i).transform.localPosition = localPosition;
				num = num - _listFilterEntry.get_Item(i).Height - num2;
			}
		}
	}
}
