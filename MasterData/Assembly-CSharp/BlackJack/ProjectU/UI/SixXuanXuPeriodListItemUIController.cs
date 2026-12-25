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

	public void UpdateView(ConfigDataSixXuanXuEntryInfo p1, int p2)
	{
		m_entryConfig = p1;
		if (p1 == null)
		{
			m_stateCtrl.SetToUIStateExtra("Lock");
			return;
		}
		m_upDownCtrl.SetToUIStateExtra((p2 % 2 == 0) ? "Up" : "Down");
		m_stateCtrl.SetToUIStateExtra(SixXuanXuUtil.IsEntryOpen(p1) ? "Normal" : "Lock");
		m_iconImage.SetSpriteSafely(AssetUtility.GetSprite(p1.Icon));
		m_nameText.SetTextSafely(p1.Name);
		m_timeLimitTag.SetActiveSafely(SixXuanXuUtil.HasLimitedMission(p1));
		SixXuanXuCompletionInfo completionInfo = SixXuanXuUtil.GetCompletionInfo(p1.ID);
		string p3 = $"{Mathf.FloorToInt(completionInfo.Percent * 100f)}%";
		m_progressText.SetTextSafely(p3);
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
