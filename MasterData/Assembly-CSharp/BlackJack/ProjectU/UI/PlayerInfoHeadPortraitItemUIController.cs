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

	public void UpdateItemInfo(int p1, string p2, bool p3)
	{
		m_headPortraitId = p1;
		m_headPortraitName = p2;
		UIUtility.SetSmallHeadIcon(m_headPortraitImage, m_headBgImage, p1);
		m_redMark.SetActiveSafely(PlayerInfoUtility.IsHeadPortratNew(p1));
		m_isSelect = p3;
		m_headUIState.SetToUIStateExtra(m_isSelect ? "Select" : "Normal");
		m_headObj.SetActiveSafely(m_headPortraitId == m_playerContext.GamePlayer._0024YjD());
		ConfigDataCharacterShowInfo characterShowInfoByHeadIcon = UIUtility.GetCharacterShowInfoByHeadIcon(m_playerContext.GamePlayer._0024yjD(), m_playerContext.GamePlayer._0024ZjD());
		bool p4 = characterShowInfoByHeadIcon != null && characterShowInfoByHeadIcon.OwnerCharId == p1;
		m_showObj.SetActiveSafely(p4);
	}

	public void Init()
	{
		if (m_scrollItemCtrl == null)
		{
			m_scrollItemCtrl = gameObject.GetOrAddComponent<ScrollItemBaseUIController>();
			m_scrollItemCtrl.Init(this);
		}
	}

	public void RegisterItemClickEvent(Action<UIControllerBase> p1)
	{
		m_scrollItemCtrl.EventOnUIItemClick = p1;
	}

	public void RegisterItemNeedFillEvent(Action<UIControllerBase> p1)
	{
		m_scrollItemCtrl.EventOnUIItemNeedFill = p1;
	}

	public void SetSelect(bool p1)
	{
		m_isSelect = p1;
		m_selectImage.SetActiveSafely(p1);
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
