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

public sealed class PlayerInfoHeadFrameItemUIController : UIControllerBase
{
	private ScrollItemBaseUIController m_scrollItemCtrl;

	private readonly ProjectUPlayerContext m_playerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	public bool m_isSelect;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_frameButton;

	[AutoBind("./FrameDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_headDummy;

	[AutoBind("./SelectImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_selectImage;

	[AutoBind("./Wear", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_wearObj;

	[AutoBind("./BorderImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_borderImage;

	public ScrollItemBaseUIController ScrollItemCtrl => m_scrollItemCtrl;

	public int HeadFrameId { get; protected set; }

	public event Action<PlayerInfoHeadFrameItemUIController> EventOnSelectToggleValueChanged;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_frameButton.onClick.AddListener(OnSelectToggleValueChanged);
	}

	public void UpdateItemInfo(int p1, bool p2, bool p3)
	{
		HeadFrameId = p1;
		m_isSelect = p3;
		m_selectImage.SetActiveSafely(p3);
		UIUtility.SetPlayerHeadFrame(m_headDummy.transform, p1, p2 ? "Normal" : "Lock");
		m_wearObj.SetActiveSafely(HeadFrameId == m_playerContext.GamePlayer._0024zjD());
		m_borderImage.SetActiveSafely(p1 == ConfigDataUtils._0024Uhb(ConfigableConstId.ConfigableConstId_DefaultHeadFrameId));
	}

	public void SetSelect(bool p1)
	{
		m_isSelect = p1;
		m_selectImage.SetActiveSafely(p1);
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
