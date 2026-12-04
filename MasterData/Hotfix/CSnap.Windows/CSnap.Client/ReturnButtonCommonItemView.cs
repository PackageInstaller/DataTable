using CSnap.UIFramework;
using UnityEngine.Events;
using UnityEngine.UI;
using cfg.client;

namespace CSnap.Client;

public class ReturnButtonCommonItemView : AUIItemView
{
	private MonoReturnButtonCommonItem monoData;

	private bool bInit;

	protected override void OnInit()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoReturnButtonCommonItem>();
		}
		bInit = false;
	}

	protected override void OnOpen()
	{
		Refresh();
	}

	protected override void OnClose()
	{
		if (monoData.btnInfo != null)
		{
			monoData.btnInfo.onClick.RemoveAllListeners();
		}
	}

	private void Refresh()
	{
		if (_window != null)
		{
			UICommonItem uICommonItem = PbConfigManager.GetTables().TbUICommonItem.Get(_window.GetType().Name);
			if (uICommonItem != null)
			{
				Refresh(null, (ulong)uICommonItem.ReturnButtonCommonItemParam);
			}
			else
			{
				Refresh(OnButtonReturnClick, 0uL);
			}
			RefreshInfoBtn();
		}
	}

	public void Refresh(UnityAction onButtonClick, ulong langId, int infoId = 0)
	{
		if (!bInit)
		{
			bInit = true;
			Button component = GetComponent<Button>();
			component.onClick.RemoveAllListeners();
			if (onButtonClick != null)
			{
				component.onClick.AddListener(onButtonClick);
			}
			else
			{
				component.onClick.AddListener(OnButtonReturnClick);
			}
			if (langId != 0L)
			{
				monoData.txtTitle.SetText(langId);
			}
			if (infoId != 0 && !(monoData.btnInfo == null))
			{
				monoData.btnInfo.gameObject.GetComponent<UISystemInfoId>().infoId = infoId;
				RefreshInfoBtn();
			}
		}
	}

	public void ResetBtn(UnityAction onButtonClick, ulong langId, int infoId = 0)
	{
		Button component = GetComponent<Button>();
		component.onClick.RemoveAllListeners();
		if (onButtonClick != null)
		{
			component.onClick.AddListener(onButtonClick);
		}
		else
		{
			component.onClick.AddListener(OnButtonReturnClick);
		}
		if (langId != 0L)
		{
			monoData.txtTitle.SetText(langId);
		}
		if (infoId != 0 && !(monoData.btnInfo == null))
		{
			monoData.btnInfo.GetComponent<UISystemInfoId>().infoId = infoId;
			RefreshInfoBtn();
		}
	}

	private void OnButtonReturnClick()
	{
		if (_window != null && _window.CloseRequest != null)
		{
			_window.CloseRequest(_window);
		}
	}

	private void OnButtonInfoClick()
	{
		if (monoData.btnInfo == null)
		{
			return;
		}
		UISystemInfoId component = monoData.btnInfo.GetComponent<UISystemInfoId>();
		if (component != null)
		{
			int infoId = component.GetInfoId();
			if (infoId != 0)
			{
				Signals.Get<UI_SystemInfoDescOpen>().Dispatch(infoId);
			}
		}
	}

	private void RefreshInfoBtn()
	{
		if (monoData.btnInfo == null)
		{
			return;
		}
		UISystemInfoId component = monoData.btnInfo.gameObject.GetComponent<UISystemInfoId>();
		if (component != null)
		{
			bool flag = component.HasInfoId();
			monoData.btnInfo.gameObject.SetActive(flag);
			if (flag)
			{
				monoData.btnInfo.onClick.RemoveAllListeners();
				monoData.btnInfo.onClick.AddListener(OnButtonInfoClick);
			}
		}
	}
}
