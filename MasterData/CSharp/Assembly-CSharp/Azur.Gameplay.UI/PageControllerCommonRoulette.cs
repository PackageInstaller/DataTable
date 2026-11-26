using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;
using UnityEngine.Events;

namespace Azur.Gameplay.UI;

public class PageControllerCommonRoulette : PageControllerRouletteBase, ICheckable, IEscSystem, IUISystem
{
	protected const string ON_CLICK_MASK = "onClick_mask";

	protected const string ON_CLICK_EDIT = "onClick_edit";

	protected const string TXT_ROULETTE_TITLE = "txt_rouletteTitle";

	protected const string IMG_RS = "img_RS";

	protected LButtonBinderWrap<UnityAction> m_onClickMask;

	protected LButtonBinderWrap<UnityAction> m_onClickEdit;

	protected LTextMeshProUGUIBinderWrap<string> m_txtRouletteTitle;

	protected LImageBinderWrap<string> m_imgRs;

	protected const string MODULE_COMMON_ROULETTE = "moduleCommonRoulette";

	protected const string ANI_PAGE_MOUNT_ROULETTE = "ani_pageMountRoulette";

	protected const string ANI_MODULE_MOUNT_ROULETTE = "ani_moduleMountRoulette";

	protected const string REDDOT_SMALL = "reddotSmall";

	protected LRoulette m_moduleCommonRoulette;

	protected Animation m_aniPageMountRoulette;

	protected Animation m_aniModuleMountRoulette;

	protected RectTransform m_reddotSmall;

	public override void BindComponent()
	{
		base.BindComponent();
		m_moduleCommonRoulette = bind.GetComponent<LRoulette>("moduleCommonRoulette");
		m_aniPageMountRoulette = bind.GetComponent<Animation>("ani_pageMountRoulette");
		m_aniModuleMountRoulette = bind.GetComponent<Animation>("ani_moduleMountRoulette");
		m_reddotSmall = bind.GetComponent<RectTransform>("reddotSmall");
		m_onClickMask = new LButtonBinderWrap<UnityAction>("onClick_mask", bind);
		m_onClickEdit = new LButtonBinderWrap<UnityAction>("onClick_edit", bind);
		m_txtRouletteTitle = new LTextMeshProUGUIBinderWrap<string>("txt_rouletteTitle", bind);
		m_imgRs = new LImageBinderWrap<string>("img_RS", bind);
	}

	public override void Created()
	{
		base.Created();
		m_moduleRoulette = m_moduleCommonRoulette;
		m_onClickMask.Add = OnClickBack;
		m_reddotSmall.gameObject.SetActive(value: false);
	}

	public bool Check(UIOptions options)
	{
		return true;
	}

	public override void OnShow()
	{
		base.OnShow();
		m_aniModuleMountRoulette.Play("anim_mountwheel_in");
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
		ExternalManager.AddEvent(EExternalEventType.ControlSchemeChange, OnControlSchemeChange);
	}

	public override void OnClose()
	{
		ExternalManager.RemoveEvent(EExternalEventType.ControlSchemeChange, OnControlSchemeChange);
		base.OnClose();
	}

	public override void Destroy()
	{
		base.Destroy();
		m_onClickMask.Remove = OnClickBack;
	}

	public void OnEsc()
	{
	}

	private void OnControlSchemeChange(BaseEventArgs param)
	{
		m_imgRs.Value = InputManager.GetKeyImagePath("RS");
	}

	protected override void UpdateTitleText(string key)
	{
		m_txtRouletteTitle.Value = GetText(key);
	}
}
