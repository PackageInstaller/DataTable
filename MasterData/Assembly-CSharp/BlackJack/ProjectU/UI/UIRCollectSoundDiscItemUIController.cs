using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class UIRCollectSoundDiscItemUIController : RollScrollItem
{
	private bool m_isCenter;

	private int m_boxId;

	private bool m_isUnlock;

	[AutoBind("./DisicImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_image;

	[AutoBind("./NameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_titleText;

	[AutoBind("./CollectionText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_titleText2;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_button;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_selectStateCtrl;

	[AutoBind("./LockedGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_lockText;

	public int BoxId => m_boxId;

	public bool IsSelected => m_isCenter;

	public event Action<int> EventOnBoxItemClick;

	public event Action<int> EventOnBoxItemSelect;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}

	public void Init()
	{
		m_button.OnClick.RemoveListener(OnButtonClick);
		m_button.OnClick.AddListener(OnButtonClick);
		m_isCenter = false;
	}

	public override void SetSelectState(bool p1)
	{
		m_isCenter = p1;
		CommonUIStateController selectStateCtrl = m_selectStateCtrl;
		string p2;
		if (m_isUnlock)
		{
			p2 = (p1 ? "Fx" : "Common");
		}
		else
		{
			p2 = "Locked";
		}
		selectStateCtrl.SetToUIStateExtra(p2);
		if (p1 && EventOnBoxItemSelect != null)
		{
			EventOnBoxItemSelect(m_boxId);
		}
	}

	public void UpdateItem(int p1)
	{
		m_boxId = p1;
		ConfigDataULRBoxInfo configDataULRBoxInfo = ConfigDataLoader.Instance.GetConfigDataULRBoxInfo(m_boxId);
		ULRBoxInfo uLRBoxInfo = new List<ULRBoxInfo>(GameStaticVar.gamePlayer._0024FED()).Find((ULRBoxInfo uLRBoxInfo2) => uLRBoxInfo2.BoxId == p1);
		m_isUnlock = uLRBoxInfo != null;
		m_image.sprite = AssetUtility.GetSprite(configDataULRBoxInfo.CDPackResPath);
		m_titleText.SetTextSafely(configDataULRBoxInfo.CDTitle1);
		m_titleText2.SetTextSafely(configDataULRBoxInfo.CDTitle2);
		if (!m_isUnlock)
		{
			m_lockText.SetTextSafely(string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_ULRSoundUnlockTip), configDataULRBoxInfo.Name));
		}
	}

	private void OnButtonClick()
	{
		if (EventOnBoxItemClick != null)
		{
			EventOnBoxItemClick(m_boxId);
		}
	}
}
