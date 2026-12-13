using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class PlayerInfoHeadSuitBoxUIController : UIControllerBase
{
	private ConfigDataHeadFrameNameplateSuitInfo m_suitConfig;

	private int m_headPortraitId;

	private int m_headFrameId;

	private int m_nameplateId;

	private bool m_isCustomHeadPortrait;

	private bool m_canUseHeadPortrait;

	private bool m_canUseHeadFrame;

	private bool m_canUseNameplate;

	private bool m_useHeadPortrait;

	private bool m_useHeadFrame;

	private bool m_useNameplate;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_panel;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelState;

	[AutoBind("./BGBlackImage", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_bgBlackButton;

	[AutoBind("./Detail/HeadPanel", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_headPanelState;

	[AutoBind("./Detail/HeadPanel/CharBgImage/CharImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_charImage;

	[AutoBind("./Detail/HeadPanel/CharBgImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_charBgImage;

	[AutoBind("./Detail/HeadPanel/CharDefault", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_charDefault;

	[AutoBind("./Detail/HeadPanel/HeadFrameDummy", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_headFrameDummy;

	[AutoBind("./Detail/HeadPanel/NameTagDummy", AutoBindAttribute.InitState.NotInit, false)]
	public RectTransform m_nameTagDummy;

	[AutoBind("./Detail/HeadPanel/NameTagNormal", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_nameTagNormal;

	[AutoBind("./Detail/HeadPanel/NameTagNormal/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameTagNormalNameText;

	[AutoBind("./Detail/HeadPanel/Text (1)", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_playerNameText;

	[AutoBind("./Detail/ItemInfoGroup/ItemInfo1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_headPortraitItem;

	[AutoBind("./Detail/ItemInfoGroup/ItemInfo1/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_headPortraitText;

	[AutoBind("./Detail/ItemInfoGroup/ItemInfo1/ToggleGroup", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_headPortraitToggleButton;

	[AutoBind("./Detail/ItemInfoGroup/ItemInfo1/ToggleGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_headPortraitToggleState;

	[AutoBind("./Detail/ItemInfoGroup/ItemInfo2", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_headFrameItem;

	[AutoBind("./Detail/ItemInfoGroup/ItemInfo2/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_headFrameText;

	[AutoBind("./Detail/ItemInfoGroup/ItemInfo2/ToggleGroup", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_headFrameToggleButton;

	[AutoBind("./Detail/ItemInfoGroup/ItemInfo2/ToggleGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_headFrameToggleState;

	[AutoBind("./Detail/ItemInfoGroup/ItemInfo3", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_nameplateItem;

	[AutoBind("./Detail/ItemInfoGroup/ItemInfo3/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameplateText;

	[AutoBind("./Detail/ItemInfoGroup/ItemInfo3/ToggleGroup", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_nameplateToggleButton;

	[AutoBind("./Detail/ItemInfoGroup/ItemInfo3/ToggleGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_nameplateToggleState;

	[AutoBind("./Detail/ButtonGroup/ConfirmButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_confirmButton;

	private ProjectUPlayerContext m_playerContext => GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	public void ShowInfo(ConfigDataHeadFrameNameplateSuitInfo _1)
	{
		m_panel.SetActiveSafely(_1: true);
		m_suitConfig = _1;
		RefreshData();
		RefreshView();
		m_headPanelState.SetToUIStateExtra("Taozhuang", true);
		if (m_playerContext != null && m_playerContext.GamePlayer != null)
		{
			string text = m_playerContext.GamePlayer._0024tiD();
			m_playerNameText.text = text;
			m_nameTagNormalNameText.text = text;
		}
	}

	public UIProcess CreateShowUIProcess(bool _1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, new UIPlayingEffectInfo(m_panelState, _1 ? "Show" : "Close", false, true));
	}

	public UIProcess CloseInfo()
	{
		return CreateShowUIProcess(_1: false);
	}

	public void OnCloseInfoEnd()
	{
		ResetData();
		m_panel.SetActiveSafely(_1: false);
	}

	public bool GetConfirmResult(out PlayerInfoHeadSuitConfirmResult _1)
	{
		_1 = new PlayerInfoHeadSuitConfirmResult
		{
			HeadPortraitId = m_headPortraitId,
			HeadFrameId = m_headFrameId,
			NameplateId = m_nameplateId,
			IsCustomHeadPortrait = m_isCustomHeadPortrait,
			UseHeadPortrait = (m_useHeadPortrait && m_canUseHeadPortrait),
			UseHeadFrame = (m_useHeadFrame && m_canUseHeadFrame),
			UseNameplate = (m_useNameplate && m_canUseNameplate)
		};
		if (!_1.UseHeadPortrait && !_1.UseHeadFrame)
		{
			return _1.UseNameplate;
		}
		return true;
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_headPortraitToggleButton.onClick.AddListener(OnHeadPortraitToggleButtonClick);
		m_headFrameToggleButton.onClick.AddListener(OnHeadFrameToggleButtonClick);
		m_nameplateToggleButton.onClick.AddListener(OnNameplateToggleButtonClick);
		m_panel.SetActiveSafely(_1: false);
	}

	private void RefreshData()
	{
		ResetData();
		if (m_suitConfig != null)
		{
			if (PlayerInfoHeadSuitUIUtility.TryGetSuitHeadPortraitId(m_suitConfig, out m_headPortraitId, out m_isCustomHeadPortrait))
			{
				m_canUseHeadPortrait = PlayerInfoHeadSuitUIUtility.IsHeadPortraitAvailable(m_headPortraitId, m_isCustomHeadPortrait, m_playerContext);
				m_useHeadPortrait = m_canUseHeadPortrait;
			}
			m_headFrameId = m_suitConfig.HeadFrameId;
			m_canUseHeadFrame = PlayerInfoHeadSuitUIUtility.IsHeadFrameAvailable(m_headFrameId, m_playerContext);
			m_useHeadFrame = m_canUseHeadFrame;
			m_nameplateId = m_suitConfig.NameplateId;
			m_canUseNameplate = PlayerInfoHeadSuitUIUtility.IsNameplateAvailable(m_nameplateId, m_playerContext);
			m_useNameplate = m_canUseNameplate;
		}
	}

	private void ResetData()
	{
		m_headPortraitId = 0;
		m_headFrameId = 0;
		m_nameplateId = 0;
		m_isCustomHeadPortrait = false;
		m_canUseHeadPortrait = false;
		m_canUseHeadFrame = false;
		m_canUseNameplate = false;
		m_useHeadPortrait = false;
		m_useHeadFrame = false;
		m_useNameplate = false;
	}

	private void RefreshView()
	{
		RefreshPartItems();
		RefreshPreview();
		m_confirmButton.interactable = m_headPortraitId != 0 || m_headFrameId != 0 || m_nameplateId != 0;
	}

	private void RefreshPartItems()
	{
		m_headPortraitItem.SetActiveSafely(m_headPortraitId != 0);
		m_headFrameItem.SetActiveSafely(m_headFrameId != 0);
		m_nameplateItem.SetActiveSafely(m_nameplateId != 0);
		if (m_headPortraitId != 0)
		{
			m_headPortraitText.text = $"{StringTableId.StringTableId_ULRBadgeName.GetString()}·{PlayerInfoHeadSuitUIUtility.GetHeadPortraitName(m_headPortraitId)}";
		}
		if (m_headFrameId != 0)
		{
			m_headFrameText.text = PlayerInfoHeadSuitUIUtility.GetHeadFrameName(m_headFrameId);
		}
		if (m_nameplateId != 0)
		{
			m_nameplateText.text = PlayerInfoHeadSuitUIUtility.GetNameplateName(m_nameplateId);
		}
		RefreshPartItem(m_headPortraitToggleState, m_headPortraitId != 0, m_useHeadPortrait, m_canUseHeadPortrait);
		RefreshPartItem(m_headFrameToggleState, m_headFrameId != 0, m_useHeadFrame, m_canUseHeadFrame);
		RefreshPartItem(m_nameplateToggleState, m_nameplateId != 0, m_useNameplate, m_canUseNameplate);
	}

	private void RefreshPartItem(CommonUIStateController _1, bool _1, bool _1, bool _1)
	{
		if (_1)
		{
			string text;
			if (_1)
			{
				text = (_1 ? "Select" : "Unselect");
			}
			else
			{
				text = "Lock";
			}
			_1.SetToUIStateExtra(text, true);
		}
	}

	private void RefreshPreview()
	{
		bool flag = m_headPortraitId != 0 && (m_useHeadPortrait || !m_canUseHeadPortrait);
		m_charDefault.SetActiveSafely(!flag);
		m_charBgImage.SetActiveSafely(flag);
		m_charImage.SetActiveSafely(flag);
		if (flag)
		{
			UIUtility.SetSmallHeadIcon(m_charImage, m_charBgImage, m_headPortraitId);
		}
		bool flag2 = m_headFrameId != 0 && (m_useHeadFrame || !m_canUseHeadFrame);
		m_headFrameDummy.gameObject.SetActiveSafely(flag2);
		if (flag2)
		{
			UIUtility.SetSelfPlayerHeadFrame(m_headFrameDummy, m_headFrameId);
		}
		else
		{
			GameObjectUtility.DestroyChildren(m_headFrameDummy.gameObject);
		}
		RefreshNameplatePreview();
	}

	private void RefreshNameplatePreview()
	{
		bool flag = m_nameplateId != 0 && (m_useNameplate || !m_canUseNameplate);
		m_nameTagDummy.SetActiveSafely(flag);
		m_nameTagNormal.SetActiveSafely(!flag);
		if (flag)
		{
			UIUtility.SetPlayerNameplate(m_nameTagDummy, m_nameplateId);
		}
		else
		{
			GameObjectUtility.DestroyChildren(m_nameTagDummy.gameObject);
		}
	}

	private void OnHeadPortraitToggleButtonClick()
	{
		if (!PlayerInfoHeadSuitUIUtility.IsHeadPortraitAvailable(m_headPortraitId, m_isCustomHeadPortrait, m_playerContext, out var ))
		{
			PlayerInfoHeadSuitUIUtility.ShowUnavailableTip(, StringTableId.StringTableId_ULRBadgeName);
			return;
		}
		m_canUseHeadPortrait = true;
		m_useHeadPortrait = !m_useHeadPortrait;
		RefreshView();
	}

	private void OnHeadFrameToggleButtonClick()
	{
		if (!PlayerInfoHeadSuitUIUtility.IsHeadFrameAvailable(m_headFrameId, m_playerContext, out var ))
		{
			PlayerInfoHeadSuitUIUtility.ShowUnavailableTip(, StringTableId.StringTableId_SpecialCollectionHeadFrame);
			return;
		}
		m_canUseHeadFrame = true;
		m_useHeadFrame = !m_useHeadFrame;
		RefreshView();
	}

	private void OnNameplateToggleButtonClick()
	{
		if (!PlayerInfoHeadSuitUIUtility.IsNameplateAvailable(m_nameplateId, m_playerContext, out var ))
		{
			PlayerInfoHeadSuitUIUtility.ShowUnavailableTip(, StringTableId.StringTableId_SpecialCollectionNameplate);
			return;
		}
		m_canUseNameplate = true;
		m_useNameplate = !m_useNameplate;
		RefreshView();
	}
}
