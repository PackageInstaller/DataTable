using System;
using System.Collections.Generic;
using Framework.Helper;
using Framework.Signal;
using GameLogic;
using GameLogic.Helper;
using UnityEngine;

public class UIInst_OneKeyFilter : MonoBehaviour
{
	private static readonly int _ONEKEY_FILTER_MAX = 3;

	public UILabel uiLabel_currentFilt;

	public UI2DSprite uiSprite_arrow;

	public UIWidget uiWidget_filterPopup;

	public UILabel[] arrLabel_filt = new UILabel[_ONEKEY_FILTER_MAX];

	public GameObject[] arrObj_filt = new GameObject[_ONEKEY_FILTER_MAX];

	public GameObject[] arrObj_select = new GameObject[_ONEKEY_FILTER_MAX];

	private bool _isShowPop;

	private Camera _camera;

	private Action<int> _actionFilt;

	private Action<int> _actionSelect;

	private int _index;

	private void Start()
	{
		Singleton<SignalManager>.Get().Subscribe<Signal_UI__TouchBegin>(CallBack_ClosePopup);
		_camera = MonoSingleton<GUIRoot>.Get().UICamera;
		HideFilterPopup();
	}

	private void OnDestroy()
	{
		Singleton<SignalManager>.Get().Unsubscribe<Signal_UI__TouchBegin>(CallBack_ClosePopup);
		_camera = null;
		_actionFilt = null;
	}

	public void CB_OpenFilter()
	{
		ShowFilterPopup();
	}

	public void CB_Filt0()
	{
		_index = 0;
		_actionSelect(_index);
		RefreshOneKeyFilter(_index);
		HideFilterPopup();
	}

	public void CB_Filt1()
	{
		_index = 1;
		_actionSelect(_index);
		RefreshOneKeyFilter(_index);
		HideFilterPopup();
	}

	public void CB_Filt2()
	{
		_index = 2;
		_actionSelect(_index);
		RefreshOneKeyFilter(_index);
		HideFilterPopup();
	}

	public void CB_Select()
	{
		_actionFilt?.Invoke(_index);
	}

	public void InitData(List<string> listEntry, Action<int> actionFilt, Action<int> actionSelect, int initIndex = 0)
	{
		if (listEntry == null || listEntry.Count == 0)
		{
			return;
		}
		_index = initIndex;
		for (int i = 0; i < _ONEKEY_FILTER_MAX; i++)
		{
			if (i < listEntry.Count)
			{
				arrLabel_filt[i].text = listEntry.get_Item(i);
				GLMisc.SetActive(arrObj_filt[i], in_enable: true);
			}
			else
			{
				GLMisc.SetActive(arrObj_filt[i], in_enable: false);
			}
		}
		_actionFilt = actionFilt;
		_actionSelect = actionSelect;
		RefreshOneKeyFilter(_index);
	}

	private void CallBack_ClosePopup(Touch touch)
	{
		if (!(_camera == null) && _isShowPop)
		{
			Vector3 position = uiWidget_filterPopup.gameObject.transform.position;
			position = _camera.WorldToScreenPoint(position);
			Vector3 zero = Vector3.zero;
			zero.x = touch.position.x;
			zero.y = touch.position.y;
			if (!(touch.position.x >= position.x - (float)(uiWidget_filterPopup.width / 2)) || !(touch.position.x <= position.x + (float)(uiWidget_filterPopup.width / 2)) || !(touch.position.y >= position.y - (float)(uiWidget_filterPopup.height / 2)) || !(touch.position.y <= position.y + (float)(uiWidget_filterPopup.height / 2)))
			{
				HideFilterPopup();
			}
		}
	}

	private void ShowFilterPopup()
	{
		_isShowPop = !_isShowPop;
		if (_isShowPop)
		{
			uiWidget_filterPopup.alpha = 1f;
			uiSprite_arrow.flip = UIBasicSprite.Flip.Vertically;
		}
		else
		{
			uiWidget_filterPopup.alpha = 0f;
			uiSprite_arrow.flip = UIBasicSprite.Flip.Nothing;
		}
	}

	private void HideFilterPopup()
	{
		_isShowPop = false;
		uiWidget_filterPopup.alpha = 0f;
		uiSprite_arrow.flip = UIBasicSprite.Flip.Nothing;
	}

	private void RefreshOneKeyFilter(int index)
	{
		for (int i = 0; i < _ONEKEY_FILTER_MAX; i++)
		{
			if (i == index)
			{
				GLMisc.SetActive(arrObj_select[i], in_enable: true);
				uiLabel_currentFilt.text = arrLabel_filt[i].text;
			}
			else
			{
				GLMisc.SetActive(arrObj_select[i], in_enable: false);
			}
		}
	}
}
