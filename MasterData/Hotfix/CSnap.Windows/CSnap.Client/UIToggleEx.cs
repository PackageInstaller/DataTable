using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

[AddComponentMenu("UI/UIToggleEx", 55)]
[RequireComponent(typeof(UIToggle))]
[ExecuteInEditMode]
public class UIToggleEx : UIComponentBase
{
	[SerializeField]
	private UIToggle m_toggle;

	public Toggle.ToggleEvent onValueChanged;

	public GameObject normalRoot;

	public GameObject isOnRoot;

	public TextMeshProUGUI normalText;

	public TextMeshProUGUI isOnText;

	public Image normalIcon;

	public Image isOnIcon;

	public int index;

	public SettingItemType ToggleBindType = SettingItemType.Toggle;

	private string _txtNormal;

	private string _txtSelected;

	[SerializeField]
	private List<ImageState> imgList;

	private bool _needChange;

	public UIToggle toggle
	{
		get
		{
			if (m_toggle == null)
			{
				m_toggle = GetComponent<UIToggle>();
			}
			return m_toggle;
		}
		set
		{
			m_toggle = value;
		}
	}

	public void SetText(string txt)
	{
		_needChange = false;
		if (normalText != null)
		{
			normalText.text = txt;
		}
		if (isOnText != null)
		{
			isOnText.text = txt;
		}
	}

	public void SetText(string txtNormal, string txtSelected)
	{
		if (!(normalText == null))
		{
			if (isOnText != null)
			{
				normalText.text = txtNormal;
				isOnText.text = txtSelected;
			}
			else
			{
				_txtNormal = txtNormal;
				_txtSelected = txtSelected;
				_needChange = true;
			}
		}
	}

	public void SetIcon(int iconNormal, int iconSelect = 0)
	{
		if (normalIcon != null)
		{
			UIUtils.SetImageAsync(iconNormal, normalIcon);
		}
		if (isOnIcon != null)
		{
			UIUtils.SetImageAsync((iconSelect == 0) ? iconNormal : iconSelect, isOnIcon);
		}
	}

	public void SetIsOnWithoutNotify(bool isOn)
	{
		toggle.SetIsOnWithoutNotify(isOn);
		RefreshUI(isOn);
	}

	public bool GetIsOn()
	{
		return toggle.isOn;
	}

	public void SetIsOn(bool isOn)
	{
		toggle.isOn = isOn;
	}

	[ContextMenu("Reset")]
	public void Reset()
	{
	}

	public override void OnOpen()
	{
		RefreshUI(toggle.isOn);
		toggle.onValueChanged.AddListener(OnValueChangedNotify);
	}

	public override void OnClose()
	{
		toggle.onValueChanged.RemoveListener(OnValueChangedNotify);
	}

	private void OnValueChangedNotify(bool isOn)
	{
		RefreshUI(isOn);
		onValueChanged?.Invoke(isOn);
	}

	public void RefreshUI(bool isOn)
	{
		if (_needChange)
		{
			normalText.text = (isOn ? _txtSelected : _txtNormal);
		}
		if (normalRoot != null)
		{
			UIUtils.SetActive(normalRoot, !isOn);
		}
		if (isOnRoot != null)
		{
			UIUtils.SetActive(isOnRoot, isOn);
		}
		if (imgList == null)
		{
			return;
		}
		for (int i = 0; i < imgList.Count; i++)
		{
			ImageState imageState = imgList.get_Item(i);
			if (imageState.Img == null)
			{
				continue;
			}
			switch (imageState.Transition)
			{
			case eTransition.SpriteSwap:
				if (isOn)
				{
					if (imageState.NormalSpr == null)
					{
						imageState.NormalSpr = imageState.Img.sprite;
					}
					imageState.Img.sprite = imageState.GreySpr;
				}
				else
				{
					if (imageState.GreySpr == null)
					{
						imageState.GreySpr = imageState.Img.sprite;
					}
					imageState.Img.sprite = imageState.NormalSpr;
				}
				break;
			case eTransition.ColorTint:
				if (isOn)
				{
					if (imageState.NormalColor.a == 0)
					{
						imageState.NormalColor = imageState.Img.color;
					}
					imageState.Img.color = imageState.GreyColor;
				}
				else
				{
					if (imageState.GreyColor.a == 0)
					{
						imageState.GreyColor = imageState.Img.color;
					}
					imageState.Img.color = imageState.NormalColor;
				}
				break;
			}
		}
	}
}
