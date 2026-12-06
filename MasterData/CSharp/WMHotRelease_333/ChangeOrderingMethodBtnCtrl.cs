using UnityEngine;
using UnityEngine.UI;

public class ChangeOrderingMethodBtnCtrl : HotBehaviour
{
	public Toggle BtnToggle;

	public Empty4Raycast BtnTexture;

	private bool _isOn;

	private string _selectBtnImageName;

	private string _deselectBtnImageName;

	private CallBackBool _onChange;

	private GameObject _unSelect;

	private GameObject _select;

	private GameObject _select2;

	private int _count;

	private CallBackVoid _onChangeDual;

	private void Awake()
	{
		_unSelect = BtnToggle.transform.FindChildRecursive("UnSelect").gameObject;
		_select = BtnToggle.transform.FindChildRecursive("Select").gameObject;
	}

	private void OnDestroy()
	{
		BtnToggle.onValueChanged.RemoveAllListeners();
	}

	public void Init(CallBackBool onChange)
	{
		BtnToggle.onValueChanged.AddListener(OnValueChange);
		_onChange = onChange;
	}

	public void Init(CallBackBool onChange, CallBackVoid onChangeDual)
	{
		_count = 0;
		_select2 = BtnToggle.transform.FindChildRecursive("Select2").gameObject;
		BtnToggle.onValueChanged.AddListener(OnValueChangeType2);
		_onChange = onChange;
		_onChangeDual = onChangeDual;
	}

	private void OnValueChange(bool isOn)
	{
		_unSelect.SetActive(!isOn);
		_select.SetActive(isOn);
		if (isOn)
		{
			BtnTexture.raycastTarget = false;
		}
		else
		{
			BtnTexture.raycastTarget = true;
		}
		if (_onChange != null)
		{
			_onChange(isOn);
		}
	}

	private void OnValueChangeType2(bool isOn)
	{
		_unSelect.SetActive(!isOn);
		if (isOn)
		{
			_count++;
			bool flag = _count % 2 == 1;
			_select.SetActive(!flag);
			_select2.SetActive(flag);
			if (flag)
			{
				if (_onChange != null)
				{
					_onChange(isOn);
				}
			}
			else if (_onChangeDual != null)
			{
				_onChangeDual();
			}
		}
		else
		{
			_count = 0;
			_select.SetActive(isOn);
			_select2.SetActive(isOn);
			if (_onChange != null)
			{
				_onChange(isOn);
			}
		}
	}
}
