using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class PlayerInfoNameplateUIController : UIControllerBase
{
	private ScrollItemBaseUIController m_scrollItemCtrl;

	private bool m_isSelect;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_itemButton;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateController;

	[AutoBind("./NameTagDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_nameTagDummy;

	[AutoBind("./InUseGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_inUseGroup;

	[AutoBind("./SelectedImage", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_selectedImage;

	[AutoBind("./DefaultGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_defaultGroup;

	[AutoBind("./LimitedGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_limitedGroup;

	public int NameplateId { get; private set; }

	public ScrollItemBaseUIController ScrollItemCtrl => m_scrollItemCtrl;

	public event Action<PlayerInfoNameplateUIController> EventOnSelectToggleValueChanged;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}

	public void UpdateItemInfo(ConfigDataNameplateInfo p1, bool p2, bool p3)
	{
		NameplateId = p1.ID;
		m_stateController.SetToUIStateExtra(p2 ? "Normal" : "Lock", p2: true);
		SetSelect(p3);
		GameObject gameObject = UIUtility.SetPlayerNameplate(m_nameTagDummy.transform, p1.ID);
		if (gameObject != null)
		{
			CommonUIStateController componentInChildren = gameObject.GetComponentInChildren<CommonUIStateController>();
			if (componentInChildren != null)
			{
				componentInChildren.SetToUIStateExtra(p2 ? "Normal" : "Unavailable", p2: true);
			}
		}
		m_inUseGroup.SetActive(GameStaticVar.gamePlayer._0024izD().EquipTitleId == p1.ID);
		m_defaultGroup.SetActiveSafely(p1.ID == ConfigDataUtils._0024Uhb(ConfigableConstId.ConfigableConstId_DefaultNameplate));
		DateTime p4 = DateTime.MinValue;
		DateTime p5 = DateTime.MinValue;
		bool p6 = PlayerInfoUtility.IsNameplateInfoTimeLimit(p1.ID, ref p4, ref p5);
		m_limitedGroup.SetActiveSafely(p6);
	}

	public void SetSelect(bool p1)
	{
		m_isSelect = p1;
		m_selectedImage.SetActiveSafely(p1);
	}

	private void OnSelectedToggleValueChange()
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
