using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class GuildApplyItemUIController : ScrollItemBaseUIController
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController StateCtrl;

	[AutoBind("./Item/CharState/CharImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_head;

	[AutoBind("./Item/CharState/CharFrameDummy", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_headFrame;

	[AutoBind("./Item/LevelImage/LevelText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_level;

	[AutoBind("./Item/NameText_1", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_name;

	[AutoBind("./Item/ApplyButton/DelectImage", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_delBtn;

	[AutoBind("./Item/ApplyButton/RightImage", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_okBtn;

	[AutoBind("./Item/FrameState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController onlineCtrl;

	[AutoBind("./Item/FrameState/FrameImage/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_offlineText;

	public UserSummary memeberInfo { get; private set; }

	public event Action<UserSummary, bool> EventOnApplyClick;

	private void Awake()
	{
		m_okBtn.OnClick.AddListener(OnOkBtnClick);
		m_delBtn.OnClick.AddListener(OnCancelBtnClick);
	}

	public void UpdateInfo(UserSummary _1)
	{
		memeberInfo = _1;
		if (memeberInfo != null)
		{
			onlineCtrl.SetToUIStateExtra(memeberInfo.Online ? "Online" : "Offline");
			m_head.sprite = AssetUtility.GetSprite(UIUtility.GetHeadSmallIconNameByHeadIcon(memeberInfo.HeadIcon));
			m_level.text = memeberInfo.Level.ToString();
			m_name.text = memeberInfo.Name;
			TimeSpan timeSpan = ((GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext) ? projectUPlayerContext.GetCurrServerTime() : DateTime.Now) - memeberInfo.LogoutTime;
			m_offlineText.text = (memeberInfo.Online ? ConfigDataUtils._0024KGb(StringTableId.StringTableId_GuildOnline) : UIUtility.TimeSpanToString5(timeSpan));
		}
	}

	private void OnOkBtnClick()
	{
		if (EventOnApplyClick != null)
		{
			EventOnApplyClick(memeberInfo, arg2: true);
		}
	}

	private void OnCancelBtnClick()
	{
		if (EventOnApplyClick != null)
		{
			EventOnApplyClick(memeberInfo, arg2: false);
		}
	}
}
