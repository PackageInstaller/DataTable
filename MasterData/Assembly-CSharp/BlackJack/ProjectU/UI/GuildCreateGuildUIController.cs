using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class GuildCreateGuildUIController : MonoBehaviour
{
	private InputField m_nameInput;

	private InputField m_annouseInput;

	private Button m_tempBlockBtn;

	private ButtonEx m_autoButton;

	private Text m_countMoneyTxt;

	private GuildNoGuildUIController m_noGuildCtrl;

	private bool m_bAutoJoin = true;

	private void Awake()
	{
		m_noGuildCtrl = transform.GetComponent<GuildNoGuildUIController>();
		m_nameInput = transform.Find("Detail/SetUpPanel/InputField").GetComponent<InputField>();
		m_annouseInput = transform.Find("Detail/SetUpPanel/InputFieldAnnounce").GetComponent<InputField>();
		m_tempBlockBtn = transform.Find("Detail/SetUpPanel/TempButton").GetComponent<Button>();
		transform.Find("Detail/SetUpPanel/LigeButton").GetComponent<ButtonEx>().onClick.AddListener(OnCreateGuildClick);
		transform.Find("Detail/SetUpPanel/CloseButton").GetComponent<ButtonEx>().onClick.AddListener(OnCloseCreateGuildClick);
		m_autoButton = transform.Find("Detail/SetUpPanel/NoApproval").GetComponent<ButtonEx>();
		m_autoButton.onClick.AddListener(OnAutoButtonClick);
		m_countMoneyTxt = transform.Find("Detail/SetUpPanel/Text (2)/Text4").GetComponent<Text>();
		UpdateItemCount();
		m_nameInput.characterLimit = GuildUIUtil.NameCharacterLimit();
		m_annouseInput.characterLimit = GuildUIUtil.AnnounceCharacterLimit();
		m_nameInput.onEndEdit.AddListener(OnSubmitNameText);
		m_annouseInput.onEndEdit.AddListener(OnSubmitAnnounceText);
		m_tempBlockBtn.SetActiveSafely(_1: false);
	}

	public void UpdateItemCount()
	{
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_ItemOnCreateGuild);
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(configDataConfigableConstInt);
		int num = ((projectUPlayerContext != null && projectUPlayerContext.GamePlayer != null && configDataItemInfo != null) ? projectUPlayerContext.GamePlayer._0024MOd(configDataConfigableConstInt, configDataItemInfo.ItemType) : 0);
		m_countMoneyTxt.text = num.ToString();
	}

	private void OnCreateGuildClick()
	{
		if (null != m_noGuildCtrl)
		{
			m_noGuildCtrl.OnCreateBtnClick(m_nameInput.text, m_annouseInput.text, m_bAutoJoin);
		}
	}

	private void OnCloseCreateGuildClick()
	{
		if (null != m_noGuildCtrl)
		{
			m_noGuildCtrl.OnShowRecommondList();
		}
	}

	private void OnAutoButtonClick()
	{
		m_bAutoJoin = !m_bAutoJoin;
		m_autoButton.gameObject.GetComponent<CommonUIStateController>().SetToUIStateExtra(m_bAutoJoin ? "Selected" : "Normal");
	}

	private void OnSubmitNameText(string _1)
	{
		string text = m_nameInput.text;
		int num = ConfigDataUtils._0024mGb(ConfigableConstId.ConfigableConstId_GuildNameMaxLength);
		int length = ((text.Length > num) ? num : text.Length);
		text = text.Substring(0, length);
		m_nameInput.text = text;
	}

	private void OnSubmitAnnounceText(string _1)
	{
		string text = m_annouseInput.text;
		int num = ConfigDataUtils._0024mGb(ConfigableConstId.ConfigableConstId_GuildAnnounceMaxLength);
		int length = ((text.Length > num) ? num : text.Length);
		text = text.Substring(0, length);
		m_annouseInput.text = text;
	}

	private void OnTempBlockBtnClick()
	{
		if (null != m_noGuildCtrl)
		{
			m_noGuildCtrl.OnTempBlockBtnClick();
		}
	}
}
