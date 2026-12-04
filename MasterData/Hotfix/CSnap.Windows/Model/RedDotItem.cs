using System;
using CSnap.Client;
using CSnap.Gameplay;
using CSnap.UIFramework;
using UnityEngine;

namespace Model;

public class RedDotItem : AUIItemView
{
	[SerializeField]
	[Header("注意Root和脚本不能为同一节点！")]
	protected GameObject go_root;

	[SerializeField]
	private GameObject img_icon;

	[SerializeField]
	protected UITextMeshPro txt_num;

	[SerializeField]
	private string Key = string.Empty;

	[SerializeField]
	private int Param;

	protected Func<int, int> CustomRefreshFunc;

	private ModelRedDot _model;

	[SerializeField]
	private bool isInit;

	[SerializeField]
	private bool isBind;

	private bool isScreenActive;

	private bool isActive = true;

	public bool IsBind
	{
		get
		{
			return isBind;
		}
		private set
		{
			isBind = value;
		}
	}

	public bool IsActive => isActive;

	public string GetKey()
	{
		return Key;
	}

	public void SetCustomRefreshFunc(Func<int, int> func)
	{
		CustomRefreshFunc = func;
	}

	public void BindRedDot(string key, int param = 0)
	{
		InitModel();
		if (Key == key && Param == param)
		{
			return;
		}
		if (IsBind)
		{
			UnbindRedDot_Internal();
		}
		Key = key;
		Param = param;
		if (!string.IsNullOrEmpty(Key))
		{
			isInit = true;
			if (isScreenActive && isActive)
			{
				BindRedDot_Internal();
			}
		}
	}

	public void BindRedDot_Internal()
	{
		if (!string.IsNullOrEmpty(Key) && _model.BindRedDotName(Key, OnRedDotRefresh, Param))
		{
			IsBind = true;
		}
	}

	public void UnbindRedDot()
	{
		if (IsBind)
		{
			UnbindRedDot_Internal();
		}
		isInit = false;
		Key = null;
		CustomRefreshFunc = null;
	}

	private void UnbindRedDot_Internal()
	{
		IsBind = false;
		SetShowRedDot(flag: false);
		_model.UnbindRedDotName(Key, OnRedDotRefresh, Param);
	}

	public void SetActive(bool flag)
	{
		if (isActive != flag)
		{
			isActive = flag;
			UIUtils.SetActive(gameObject, isActive);
			RefreshBindState();
		}
	}

	public void SetShowRedDot(bool flag)
	{
		UIUtils.SetActive(go_root, flag);
	}

	protected override void OnInit()
	{
		InitModel();
		if (!isInit && !string.IsNullOrEmpty(Key))
		{
			isInit = true;
			if (isScreenActive && isActive)
			{
				BindRedDot_Internal();
			}
		}
		if (string.IsNullOrEmpty(Key))
		{
			UIUtils.SetActive(go_root, flag: false);
		}
	}

	private void InitModel()
	{
		if (_model == null)
		{
			_model = ModelFacade4All.GetModel<ModelRedDot>();
		}
	}

	protected override void OnOpen()
	{
		isScreenActive = true;
		if (isInit && !IsBind && isActive)
		{
			BindRedDot_Internal();
		}
	}

	protected override void OnClose()
	{
		isScreenActive = false;
		if (IsBind)
		{
			UnbindRedDot_Internal();
		}
	}

	private void RefreshBindState()
	{
		if (!isInit)
		{
			return;
		}
		bool flag = isScreenActive && isActive;
		if (flag != IsBind)
		{
			if (flag)
			{
				BindRedDot_Internal();
			}
			else
			{
				UnbindRedDot_Internal();
			}
		}
	}

	protected virtual void OnRedDotRefresh(int result, eRedDotType type)
	{
		if (CustomRefreshFunc != null)
		{
			result = CustomRefreshFunc(result);
		}
		if (result <= 0)
		{
			UIUtils.SetActive(go_root, flag: false);
		}
		else
		{
			UIUtils.SetActive(go_root, flag: true);
		}
		if (type == eRedDotType.NUMBER && txt_num != null)
		{
			txt_num.SetText(IntToStringCache.ToStringCached(result));
		}
	}
}
