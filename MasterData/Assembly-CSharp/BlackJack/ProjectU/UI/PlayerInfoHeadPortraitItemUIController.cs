using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class PlayerInfoHeadPortraitItemUIController : UIControllerBase
{
	private ScrollItemBaseUIController m_scrollItemCtrl;

	public int m_headPortraitId;

	public string m_headPortraitName;

	private bool m_isSelect;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_headButton;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_headUIState;

	[AutoBind("./HeadImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_headPortraitImage;

	[AutoBind("./HeadBgImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_headBgImage;

	[AutoBind("./RedMark", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_redMark;

	[AutoBind("./LabelGroup/Label", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_headObj;

	[AutoBind("./LabelGroup/Label (1)", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_showObj;

	[AutoBind("./SelectImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_selectImage;

	private ProjectUPlayerContext m_playerContext => GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	public ScrollItemBaseUIController ScrollItemCtrl => m_scrollItemCtrl;

	public event Action<PlayerInfoHeadPortraitItemUIController> EventOnSelectToggleValueChanged;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_headButton.onClick.AddListener(OnSelectToggleValueChanged);
	}

	public void UpdateItemInfo(int _1, string _1, bool _1)
	{
		m_headPortraitId = _1;
		m_headPortraitName = _1;
		UIUtility.SetSmallHeadIcon(m_headPortraitImage, m_headBgImage, _1);
		m_redMark.SetActiveSafely(PlayerInfoUtility.IsHeadPortratNew(_1));
		m_isSelect = _1;
		m_headUIState.SetToUIStateExtra(m_isSelect ? "Select" : "Normal");
		m_headObj.SetActiveSafely(m_headPortraitId == m_playerContext.GamePlayer._0024WiD());
		ConfigDataCharacterShowInfo characterShowInfoByHeadIcon = UIUtility.GetCharacterShowInfoByHeadIcon(m_playerContext.GamePlayer._0024wiD(), m_playerContext.GamePlayer._0024XiD());
		bool flag = characterShowInfoByHeadIcon != null && characterShowInfoByHeadIcon.OwnerCharId == _1;
		m_showObj.SetActiveSafely(flag);
	}

	public void Init()
	{
		if (m_scrollItemCtrl == null)
		{
			m_scrollItemCtrl = gameObject.GetOrAddComponent<ScrollItemBaseUIController>();
			m_scrollItemCtrl.Init(this);
		}
	}

	public void RegisterItemClickEvent(Action<UIControllerBase> _1)
	{
		m_scrollItemCtrl.EventOnUIItemClick = _1;
	}

	public void RegisterItemNeedFillEvent(Action<UIControllerBase> _1)
	{
		m_scrollItemCtrl.EventOnUIItemNeedFill = _1;
	}

	public void SetSelect(bool _1)
	{
		m_isSelect = _1;
		m_selectImage.SetActiveSafely(_1);
	}

	private void OnSelectToggleValueChanged()
	{
		if (EventOnSelectToggleValueChanged != null)
		{
			EventOnSelectToggleValueChanged(this);
		}
	}

	public int ItemIndex()
	{
		return m_scrollItemCtrl.ItemIndex;
	}
}
