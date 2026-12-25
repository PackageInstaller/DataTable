using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class CharacterAssistCharItemUIController : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_itemBtn;

	[AutoBind("./CharBgImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_charBg;

	[AutoBind("./Image", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_image;

	[AutoBind("./ImageMask", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_imageMask;

	[AutoBind("./SelectedImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_selectedImage;

	public ConfigDataBattleAssistInfo ConfAssist { get; protected set; }

	protected ProjectUPlayerContext m_playerContext => GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	public event Action<CharacterAssistCharItemUIController> EventOnItemClick;

	public void ShowItem(ConfigDataBattleAssistInfo p1, bool p2)
	{
		ConfAssist = p1;
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(p1.EyeCharacter);
		ConfigDataLoader.Instance.GetConfigDataCharacterShowInfo(configDataCharacterInfo.CharacterShowId);
		UIUtility.SetSmallHeadIcon(m_image, m_charBg, configDataCharacterInfo.ID);
		m_stateCtrl.SetToUIStateExtra(p2 ? "Normal" : "Gray");
	}

	public void SetSelect(bool p1)
	{
		m_selectedImage.SetActiveSafely(p1);
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_itemBtn.onClick.AddListener(OnItemClick);
	}

	private void OnItemClick()
	{
		if (EventOnItemClick != null)
		{
			EventOnItemClick(this);
		}
	}
}
