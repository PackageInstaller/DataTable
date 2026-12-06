using System;
using System.Collections.Generic;
using Framework.Helper;
using Framework.Signal;
using GameLogic;
using GameLogic.Helper;
using GameLogic.UI;
using UnityEngine;

public class UIPop_QuickDecompose : UIBase
{
	public GameObject[] arrObj_star = new GameObject[3];

	public GameObject[] arrObj_starActive = new GameObject[3];

	public GameObject[] arrObj_starInactive = new GameObject[3];

	public GameObject uiObj_allActive;

	public GameObject uiObj_allInactive;

	public GameObject uiObj_enable;

	public GameObject uiObj_disable;

	private bool _enabled;

	private (int star, bool enabled)[] _selects = new (int, bool)[3]
	{
		(3, false),
		(4, false),
		(5, false)
	};

	protected override void setupDelegateCmd()
	{
	}

	protected override void callBack_Release_A(int in_index)
	{
	}

	protected override void callBack_Release_B(int in_index)
	{
	}

	public override void Init()
	{
		base.Init();
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_PackageSuit_Decompose_RefreshQuickSelect>(CallBack_InitData);
	}

	protected override void showEndProcess(bool withAnim, Action finish)
	{
		base.showEndProcess(withAnim, finish);
		List<int> list = new List<int>();
		for (int i = 0; i < _selects.Length; i++)
		{
			if (_selects[i].enabled)
			{
				list.Add(_selects[i].star);
			}
		}
		Singleton<SignalManager>.Get().Find<Signal_Flush_PackageSuit_Decompose_ConfirmQuickSelect>()?.Invoke(list, _enabled);
	}

	public override void Term()
	{
		base.Term();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_PackageSuit_Decompose_RefreshQuickSelect>(CallBack_InitData);
	}

	public void CB_SetDiscardSelect()
	{
		_enabled = !_enabled;
		RefreshOption();
	}

	public void CB_StarAll()
	{
		bool flag = true;
		for (int i = 0; i < _selects.Length; i++)
		{
			if (!_selects[i].enabled)
			{
				flag = false;
				break;
			}
		}
		for (int j = 0; j < _selects.Length; j++)
		{
			_selects[j] = (star: _selects[j].star, enabled: !flag);
		}
		RefreshSelects();
	}

	public void CB_Star3()
	{
		int num = 0;
		if (num < _selects.Length)
		{
			_selects[num] = (star: _selects[num].star, enabled: !_selects[num].enabled);
		}
		RefreshSelects();
	}

	public void CB_Star4()
	{
		int num = 1;
		if (num < _selects.Length)
		{
			_selects[num] = (star: _selects[num].star, enabled: !_selects[num].enabled);
		}
		RefreshSelects();
	}

	public void CB_Star5()
	{
		int num = 2;
		if (num < _selects.Length)
		{
			_selects[num] = (star: _selects[num].star, enabled: !_selects[num].enabled);
		}
		RefreshSelects();
	}

	private void CallBack_InitData(bool enabled)
	{
		ClearSelects();
		_enabled = enabled;
		RefreshSelects();
		RefreshOption();
	}

	private void ClearSelects()
	{
		for (int i = 0; i < _selects.Length; i++)
		{
			_selects[i] = (star: _selects[i].star, enabled: false);
		}
	}

	private void RefreshSelects()
	{
		bool flag = true;
		for (int i = 0; i < _selects.Length; i++)
		{
			if (!_selects[i].enabled)
			{
				flag = false;
				break;
			}
		}
		GLMisc.SetActive(uiObj_allActive, flag);
		GLMisc.SetActive(uiObj_allInactive, !flag);
		for (int j = 0; j < arrObj_starActive.Length; j++)
		{
			if (j < _selects.Length)
			{
				GLMisc.SetActive(arrObj_star[j], in_enable: true);
				GLMisc.SetActive(arrObj_starActive[j], _selects[j].enabled);
				GLMisc.SetActive(arrObj_starInactive[j], !_selects[j].enabled);
			}
			else
			{
				GLMisc.SetActive(arrObj_star[j], in_enable: false);
			}
		}
	}

	private void RefreshOption()
	{
		GLMisc.SetActive(uiObj_enable, _enabled);
		GLMisc.SetActive(uiObj_disable, !_enabled);
	}
}
