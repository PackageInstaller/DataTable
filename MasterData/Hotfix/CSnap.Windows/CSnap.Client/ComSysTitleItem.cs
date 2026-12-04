using CSnap.UIFramework;
using UnityEngine.Events;

namespace CSnap.Client;

public class ComSysTitleItem : AUIItemView
{
	private MonoComSysTitleItem _monoData;

	private bool _isInit;

	private UnityAction _customAction;

	private ulong _customTxtTitle;

	protected override void OnOpen()
	{
		ItemInit();
		_monoData.btnInfo.onClick.AddListener(OnButtonInfoClick);
		UIUtils.SetActive(_monoData.btnInfo.gameObject, flag: false);
		RefreshText();
	}

	protected override void OnClose()
	{
		_monoData.btnInfo.onClick.RemoveListener(OnButtonInfoClick);
		ItemClear();
	}

	private void ItemInit()
	{
		if (!_isInit)
		{
			_isInit = true;
			if (_monoData == null)
			{
				_monoData = GetComponent<MonoComSysTitleItem>();
			}
		}
	}

	private void RefreshText()
	{
		if (_customTxtTitle != 0)
		{
			_monoData.txtTitle.SetText(_customTxtTitle);
			if (_monoData.txtTitle.TryGetComponent<UILanguageText>(out var component))
			{
				component.textId = _customTxtTitle;
			}
		}
	}

	public void ItemClear()
	{
		_customAction = null;
		_customTxtTitle = 0uL;
	}

	public void Refresh(ulong langId = 0uL, bool showInfo = false, UnityAction onButtonClick = null)
	{
		ItemInit();
		if (onButtonClick != null)
		{
			_customAction = onButtonClick;
		}
		if (langId != 0L)
		{
			_customTxtTitle = langId;
		}
		UIUtils.SetActive(_monoData.btnInfo.gameObject, showInfo);
		RefreshText();
	}

	private void OnButtonInfoClick()
	{
		if (_customAction != null)
		{
			_customAction();
		}
	}
}
