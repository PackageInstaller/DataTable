using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using ProjectU.LogicComp.DataStruct;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class RiftUIChapterItemController : EnhanceItem
{
	private bool m_isCenter;

	private ConfigDataRiftChapterInfo m_chapterConf;

	private int m_index;

	private bool m_isUnLock;

	private RiftChapterBehavieInfo m_behavieInfo;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_itemButton;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_uiStateController;

	[AutoBind("./SecretSwitchState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_secretState;

	[AutoBind("./ChapterText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_chapterText;

	[AutoBind("./NameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameText;

	[AutoBind("./BGImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_chapterImg;

	[AutoBind("./LockImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_lockImg;

	public bool IsUnLock => m_isUnLock;

	public RiftChapterBehavieInfo BehavieInfo => m_behavieInfo;

	public int IndexCtrl => m_index;

	public ConfigDataRiftChapterInfo ChapterConfInfo => m_chapterConf;

	public event Action<RiftUIChapterItemController> EventOnChapterItemClick;

	public event Action<RiftUIChapterItemController> EventOnChapterItemSelect;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		gameObject.GetOrAddComponent<UDragEnhanceView>();
		SetButtonClickListener("m_itemButton", OnChapterItemClick);
	}

	public void Initialize(ConfigDataRiftChapterInfo _1, int _1, RiftChapterBehavieInfo _1, bool _1)
	{
		m_chapterConf = _1;
		m_index = _1;
		m_behavieInfo = _1;
		m_isUnLock = _1;
		m_isCenter = false;
		UpdateInfo();
	}

	private void UpdateInfo()
	{
		if (!string.IsNullOrEmpty(m_chapterConf.Image))
		{
			m_chapterImg.sprite = AssetUtility.GetSprite(m_chapterConf.Image);
		}
		m_nameText.text = ConfigDataUtils._0024MGb(m_chapterConf.NameStrKey);
		m_chapterText.text = ConfigDataUtils._0024MGb(m_chapterConf.ChapterIndexStrKey);
		m_uiStateController.SetToUIStateExtra(m_isCenter ? "Select" : "Unselect");
		m_lockImg.gameObject.SetActiveSafely(!m_isUnLock);
		bool flag = NewEventHintUIUtil.HaveUncompleteHideSection(m_chapterConf);
		if (!m_isUnLock || !flag)
		{
			m_secretState.SetToUIStateExtra("None");
		}
		else
		{
			m_secretState.SetToUIStateExtra(m_isCenter ? "Selected" : "UnSelected");
		}
		m_lockImg.SetActiveSafely(_1: false);
		if (!m_isUnLock)
		{
			UIUtility.SetImageGray(gameObject);
			m_lockImg.SetActiveSafely(_1: true);
			UIUtility.SetImageDefault(m_lockImg.gameObject);
		}
		else
		{
			UIUtility.SetImageDefault(gameObject);
		}
	}

	private void OnChapterItemClick(UIControllerBase _1)
	{
		if (EventOnChapterItemClick != null)
		{
			EventOnChapterItemClick(this);
		}
	}

	public override void SetSelectState(bool _1)
	{
		if (_1 != m_isCenter)
		{
			m_isCenter = _1;
			UpdateInfo();
			if (_1 && EventOnChapterItemSelect != null)
			{
				EventOnChapterItemSelect(this);
			}
		}
	}
}
