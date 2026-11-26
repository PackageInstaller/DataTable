using Lens.Framework.Core;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.PreDownload;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI.Option;

public class ModuleSetItem_Button : ModuleSetItemBase
{
	protected const string ON_CLICK = "onClick";

	protected const string BTN_NAME = "btnName";

	protected LButtonBinderWrap<UnityAction> m_onClick;

	protected LTextMeshProUGUIBinderWrap<string> m_btnName;

	protected const string RED_DOT = "redDot";

	protected RectTransform m_redDot;

	public override void BindComponent()
	{
		base.BindComponent();
		m_redDot = bind.GetComponent<RectTransform>("redDot");
		m_onClick = new LButtonBinderWrap<UnityAction>("onClick", bind);
		m_btnName = new LTextMeshProUGUIBinderWrap<string>("btnName", bind);
	}

	public override void Created()
	{
		m_onClick.Add = OnClick;
		InitGamepadSupport();
	}

	public override void InitShow()
	{
		m_btnName.Value = config.optionPara4.value;
	}

	public override void RefreshShow()
	{
	}

	public override void OnShowRedDot()
	{
		redDotKey = $"Setting_Tab{config.optionclassification1}_Content{config.id}";
		if (!string.IsNullOrEmpty(redDotKey))
		{
			AzurWorld.RedDotMgr.BindRedDotRenderer(redDotKey, new RedDotRenderConfig(m_redDot.transform));
		}
	}

	public override void OnHideRedDot()
	{
		if (!string.IsNullOrEmpty(redDotKey))
		{
			AzurWorld.RedDotMgr.UnBindRedDotRenderer(redDotKey);
			base.OnHideRedDot();
		}
	}

	private void OnClick()
	{
		if (settingItem != null)
		{
			settingItem.Apply();
			if (!string.IsNullOrEmpty(redDotKey) && !AzurWorld.RedDotMgr.HaveNew(redDotKey))
			{
				Singleton<PreDownloadManager>.Instance.OnClearPreDownloadRed();
				AzurWorld.RedDotMgr.MarkNew(redDotKey);
				AzurWorld.RedDotMgr.RefreshRedDot(redDotKey);
			}
		}
	}

	public override bool IsGamepadSelectable()
	{
		return true;
	}

	public override void OnGamepadClick()
	{
		base.OnGamepadClick();
		OnClick();
	}
}
