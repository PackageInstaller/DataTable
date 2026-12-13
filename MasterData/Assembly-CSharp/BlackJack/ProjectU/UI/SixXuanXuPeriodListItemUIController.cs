using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class SixXuanXuPeriodListItemUIController : UIControllerBase
{
	private ConfigDataSixXuanXuEntryInfo m_entryConfig;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_button;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./Root", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_upDownCtrl;

	[AutoBind("./Root/Detail/BGImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_iconImage;

	[AutoBind("./Root/NameGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameText;

	[AutoBind("./Root/XianShi", AutoBindAttribute.InitState.NotInit, true)]
	public GameObject m_timeLimitTag;

	[AutoBind("./Root/NameGroup/ProgressBar/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_progressText;

	[AutoBind("./Root/NameGroup/ProgressBar/ProgressBar", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_progressFillImage;

	public event Action<ConfigDataSixXuanXuEntryInfo> EventOnClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		if (m_button != null)
		{
			m_button.onClick.RemoveListener(OnButtonClick);
			m_button.onClick.AddListener(OnButtonClick);
		}
	}

	public override void Clear()
	{
		if (m_button != null)
		{
			m_button.onClick.RemoveListener(OnButtonClick);
		}
		EventOnClick = null;
		base.Clear();
	}

	public void UpdateView(ConfigDataSixXuanXuEntryInfo _1, int _1)
	{
		m_entryConfig = _1;
		if (_1 == null)
		{
			m_stateCtrl.SetToUIStateExtra("Lock");
			return;
		}
		m_upDownCtrl.SetToUIStateExtra((_1 % 2 == 0) ? "Up" : "Down");
		m_stateCtrl.SetToUIStateExtra(SixXuanXuUtil.IsEntryOpen(_1) ? "Normal" : "Lock");
		m_iconImage.SetSpriteSafely(AssetUtility.GetSprite(_1.Icon));
		m_nameText.SetTextSafely(_1.Name);
		m_timeLimitTag.SetActiveSafely(SixXuanXuUtil.HasLimitedMission(_1));
		SixXuanXuCompletionInfo completionInfo = SixXuanXuUtil.GetCompletionInfo(_1.ID);
		string text = $"{Mathf.FloorToInt(completionInfo.Percent * 100f)}%";
		m_progressText.SetTextSafely(text);
		if (m_progressFillImage != null)
		{
			m_progressFillImage.fillAmount = completionInfo.Percent;
		}
	}

	private void OnButtonClick()
	{
		if (m_entryConfig != null && EventOnClick != null)
		{
			EventOnClick(m_entryConfig);
		}
	}
}
