using System;
using Azur.Gameplay.UI;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class ModuleUpgrateBase : UIModule
{
	protected const string TXT_TITLE = "txt_title";

	protected const string TXT_NUMBER = "txt_number";

	protected const string TXT_DESCRIBE = "txt_describe";

	protected const string CLICK_CLOSE = "Click_Close";

	protected LTextMeshProUGUIBinderWrap<string> m_txtTitle;

	protected LTextMeshProUGUIBinderWrap<string> m_txtNumber;

	protected LTextMeshProUGUIBinderWrap<string> m_txtDescribe;

	protected LButtonBinderWrap<UnityAction> m_clickClose;

	private Action m_onClose;

	public override void BindComponent()
	{
		base.BindComponent();
		m_txtTitle = new LTextMeshProUGUIBinderWrap<string>("txt_title", bind);
		m_txtNumber = new LTextMeshProUGUIBinderWrap<string>("txt_number", bind);
		m_txtDescribe = new LTextMeshProUGUIBinderWrap<string>("txt_describe", bind);
		m_clickClose = new LButtonBinderWrap<UnityAction>("Click_Close", bind);
	}

	public override void Created()
	{
		m_clickClose.Add = OnClickClosePage;
	}

	public void InitModule(ModuleUpgrateBaseParams data)
	{
		if (data != null)
		{
			m_txtTitle.Value = data.txtTitle ?? string.Empty;
			m_txtNumber.Value = data.txtSubTitle ?? string.Empty;
			m_txtDescribe.Value = data.txtDescirbe ?? string.Empty;
			m_onClose = data.onClose;
		}
	}

	public void OnClickClosePage()
	{
		m_onClose?.Invoke();
	}
}
