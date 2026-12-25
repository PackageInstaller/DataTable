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

public class PlayerInfoPetItemUIController : UIControllerBase
{
	private ScrollItemBaseUIController m_scrollItemCtrl;

	public bool m_isSelect;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_headButton;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_headUIState;

	[AutoBind("./HeadImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_headPortraitImage;

	[AutoBind("./HeadImageGray", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_headImageGray;

	[AutoBind("./Wear", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_wearObj;

	[AutoBind("./QualityImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_qualityImage;

	[AutoBind("./SelectImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_selectImage;

	public ScrollItemBaseUIController ScrollItemCtrl => m_scrollItemCtrl;

	public int PetId { get; protected set; }

	protected ProjectUPlayerContext m_playerContext => GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	public event Action<PlayerInfoPetItemUIController> EventOnSelectToggleValueChanged;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_headButton.onClick.AddListener(OnSelectToggleValueChanged);
	}

	public void UpdateItemInfo(ConfigDataPetInfo p1, bool p2, bool p3)
	{
		PetId = p1.ID;
		m_isSelect = p3;
		m_headUIState.SetToUIStateExtra(p2 ? "Normal" : "Lock", p2: true);
		m_selectImage.SetActiveSafely(m_isSelect);
		m_headPortraitImage.sprite = AssetUtility.GetSprite(p1.Icon);
		m_headImageGray.sprite = AssetUtility.GetSprite(p1.Icon);
		UIUtility.SetCircleRarityImg(p1.Rarity, m_qualityImage);
		m_wearObj.SetActiveSafely(PetId == m_playerContext.GamePlayer._0024LJD());
	}

	public void SetSelect(bool p1)
	{
		m_isSelect = p1;
		m_selectImage.SetActiveSafely(m_isSelect);
	}

	private void OnSelectToggleValueChanged()
	{
		m_isSelect = !m_isSelect;
		if (EventOnSelectToggleValueChanged != null)
		{
			EventOnSelectToggleValueChanged(this);
		}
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

	public int ItemIndex()
	{
		return m_scrollItemCtrl.ItemIndex;
	}
}
