using System;
using Azur.Gameplay;
using Azur.Gameplay.UI;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

[CSPage("PagePetReleaseLocked")]
public class PagePetReleaseLocked : Page
{
	private const string TXT_TITLE = "txtTitle";

	private const string TXT_CONTENT_MAIN = "txtContentMain";

	private const string TXT_CONTENT_SUB = "txtContentSub";

	private const string ON_CLICK_CONFIRM = "onClickConfirm";

	private const string ON_CLICK_CANCEL = "onClickCancel";

	private const string ON_CLICK_CLOSE = "onClickClose";

	private const string RECT_MODULE_COMMON_TIP_SMALL = "rect_moduleCommonTipSmall";

	private LButtonBinderWrap<UnityAction> m_btnClickConfirm;

	private LButtonBinderWrap<UnityAction> m_btnClickCancel;

	private LButtonBinderWrap<UnityAction> m_btnClickClose;

	private ModuleCommonTip m_commonTipModule;

	private Action m_onConfirm;

	public override void BindComponent()
	{
		base.BindComponent();
		m_btnClickConfirm = new LButtonBinderWrap<UnityAction>("onClickConfirm", bind);
		m_btnClickCancel = new LButtonBinderWrap<UnityAction>("onClickCancel", bind);
		m_btnClickClose = new LButtonBinderWrap<UnityAction>("onClickClose", bind);
	}

	public override void Created()
	{
		m_commonTipModule = AddModule<ModuleCommonTip, GameObject>(this, bind.GetComponent<RectTransform>("rect_moduleCommonTipSmall").gameObject);
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
		CommonTipParams commonTipParams = new CommonTipParams();
		if (options is PagePetReleaseLockedParam { title: var title } pagePetReleaseLockedParam)
		{
			commonTipParams.txtTitle = title;
			bind.SetString("txtTitle", title);
			bind.SetString("txtContentMain", pagePetReleaseLockedParam.contentMain);
			bind.SetString("txtContentSub", pagePetReleaseLockedParam.contentSub);
			m_onConfirm = pagePetReleaseLockedParam.onConfirm;
		}
		else if (options is LuaUIOptions { table: var table })
		{
			string val = (commonTipParams.txtTitle = table.SafeGet<string>("title"));
			bind.SetString("txtTitle", val);
			bind.SetString("txtContentMain", table.SafeGet<string>("contentMain"));
			bind.SetString("txtContentSub", table.SafeGet<string>("contentSub"));
			m_onConfirm = table.SafeGet<Action>("onConfirm");
		}
		m_commonTipModule.InitModule(commonTipParams);
		m_btnClickConfirm.Add = ClickConfirm;
		m_btnClickCancel.Add = ClickCancel;
		m_btnClickClose.Add = ClickClose;
	}

	public override void OnClose()
	{
		m_onConfirm = null;
		m_btnClickConfirm.Remove = ClickConfirm;
		m_btnClickCancel.Remove = ClickCancel;
		m_btnClickClose.Remove = ClickClose;
		base.OnClose();
	}

	public override void Destroy()
	{
		m_commonTipModule = null;
		base.Destroy();
	}

	private void ClickConfirm()
	{
		m_onConfirm?.Invoke();
		CloseSelf();
	}

	private void ClickCancel()
	{
		CloseSelf();
	}

	private void ClickClose()
	{
		CloseSelf();
	}

	private void CloseSelf()
	{
		UIManager.Close(name);
	}
}
