using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class ChatReportUIController : UIControllerBase
{
	private readonly List<ConfigDataReportItemInfo> m_reportInfoList = new List<ConfigDataReportItemInfo>();

	private readonly List<ReportItemUIController> m_reportItems = new List<ReportItemUIController>();

	private int m_characterLimit;

	[AutoBind(".", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_commonUIState;

	[AutoBind("./BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_blackBGButton;

	[AutoBind("./Detail/ChoosePanel/ReportItem", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_reportItem;

	[AutoBind("./Detail/ChoosePanel/ReportToggleContent", AutoBindAttribute.InitState.NotInit, false)]
	private Transform m_reportToggleContent;

	[AutoBind("./Detail/ReasonPanel/CountText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_countText;

	[AutoBind("./Detail/ReasonPanel/InputField", AutoBindAttribute.InitState.NotInit, false)]
	private InputField m_inputField;

	[AutoBind("./Detail/ConfirmButton", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_confirmButton;

	[AutoBind("./Detail/CancelButton", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_cancelButton;

	[AutoBind("./Detail/CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_closeButton;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_inputField.onValueChanged.AddListener(EventOnInputFieldValueChanged);
		foreach (KeyValuePair<int, ConfigDataReportItemInfo> item in ConfigDataLoader.Instance.GetAllConfigDataReportItemInfo())
		{
			m_reportInfoList.Add(item.Value);
		}
		m_reportInfoList.Sort((ConfigDataReportItemInfo p1, ConfigDataReportItemInfo p2) => p1.SortWeight - p2.SortWeight);
	}

	public override void Clear()
	{
		base.Clear();
		m_reportInfoList.Clear();
		m_reportItems.Clear();
	}

	public void UpdateInfo()
	{
		m_inputField.text = string.Empty;
		m_characterLimit = ConfigDataUtils._0024Uhb(ConfigableConstId.ConfigableConstId_ComplaintReasonTextMaxCount);
		m_inputField.characterLimit = m_characterLimit;
		for (int i = 0; i < m_reportInfoList.Count; i++)
		{
			if (m_reportItems.Count <= i)
			{
				ReportItemUIController item = GameObjectUtility.AddControllerToGameObject<ReportItemUIController>(GameObjectInstanteUtil.Instantiate(m_reportItem, m_reportToggleContent));
				m_reportItems.Add(item);
			}
			m_reportItems.get_Item(i).UpdateView(m_reportInfoList.get_Item(i));
		}
	}

	public void ShowOrHidePanel(bool p1)
	{
		m_commonUIState.SetToUIStateExtra(p1 ? "Show" : "Close");
	}

	public void GetComplaintReason(out int p1, out string p2)
	{
		p1 = -1;
		p2 = m_inputField.text;
		foreach (ReportItemUIController reportItem in m_reportItems)
		{
			if (reportItem.ToggleIsOn)
			{
				p1 = reportItem.ItemId;
				break;
			}
		}
	}

	private void EventOnInputFieldValueChanged(string p1)
	{
		m_countText.text = $"{p1.Length}/{m_characterLimit}";
	}
}
