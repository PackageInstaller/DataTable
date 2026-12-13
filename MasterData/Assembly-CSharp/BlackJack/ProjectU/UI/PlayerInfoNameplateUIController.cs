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

	public void UpdateItemInfo(ConfigDataNameplateInfo _1, bool _1, bool _1)
	{
		NameplateId = _1.ID;
		m_stateController.SetToUIStateExtra(_1 ? "Normal" : "Lock", true);
		SetSelect(_1);
		GameObject gameObject = UIUtility.SetPlayerNameplate(m_nameTagDummy.transform, _1.ID);
		if (gameObject != null)
		{
			CommonUIStateController componentInChildren = gameObject.GetComponentInChildren<CommonUIStateController>();
			if (componentInChildren != null)
			{
				componentInChildren.SetToUIStateExtra(_1 ? "Normal" : "Unavailable", true);
			}
		}
		m_inUseGroup.SetActive(GameStaticVar.gamePlayer._0024gyD().EquipTitleId == _1.ID);
		m_defaultGroup.SetActiveSafely(_1.ID == ConfigDataUtils._0024OGb(ConfigableConstId.ConfigableConstId_DefaultNameplate));
		DateTime _2 = DateTime.MinValue;
		DateTime _3 = DateTime.MinValue;
		bool flag = PlayerInfoUtility.IsNameplateInfoTimeLimit(_1.ID, ref _2, ref _3);
		m_limitedGroup.SetActiveSafely(flag);
	}

	public void SetSelect(bool _1)
	{
		m_isSelect = _1;
		m_selectedImage.SetActiveSafely(_1);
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

	public void RegisterItemClickEvent(Action<UIControllerBase> _1)
	{
		m_scrollItemCtrl.EventOnUIItemClick = _1;
	}

	public void RegisterItemNeedFillEvent(Action<UIControllerBase> _1)
	{
		m_scrollItemCtrl.EventOnUIItemNeedFill = _1;
	}

	public int ItemIndex()
	{
		return m_scrollItemCtrl.ItemIndex;
	}
}
