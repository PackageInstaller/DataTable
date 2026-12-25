using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class BagSkinGiftMoneyItemUIController : UIControllerBase
{
	public BagItem m_bagItem;

	private ConfigDataCharacterSkillEffectInfo m_skillEffectConf;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_bgButton;

	[AutoBind("./WatchButton", AutoBindAttribute.InitState.Inactive, false)]
	public ButtonEx m_watchButton;

	[AutoBind("./NameText1", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_nameText1;

	[AutoBind("./Image", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_image;

	[AutoBind("./SelectImage2", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_selectImage2;

	public bool IsSelect { get; private set; }

	public bool IsSkillEffectItem { get; private set; }

	public int ItemIndex { get; set; }

	public ConfigDataCharacterSkillEffectInfo SkillEffectConf => m_skillEffectConf;

	public event Action<BagSkinGiftMoneyItemUIController> EventOnItemClick;

	public event Action<BagSkinGiftMoneyItemUIController> EventOnWatchClick;

	public void ShowView(BagItem p1)
	{
		m_bagItem = p1;
		IsSkillEffectItem = false;
		m_skillEffectConf = null;
		m_watchButton.SetActiveSafely(p2: false);
		IsSelect = false;
		if ((bool)m_selectImage2)
		{
			m_selectImage2.SetActiveSafely(p2: false);
		}
		ShowInternal();
	}

	public void ShowSkillEffectView(BagItem p1, ConfigDataCharacterSkillEffectInfo p2)
	{
		m_bagItem = p1;
		IsSkillEffectItem = true;
		m_skillEffectConf = p2;
		IsSelect = false;
		if ((bool)m_selectImage2)
		{
			m_selectImage2.SetActiveSafely(p2: false);
		}
		ShowInternal();
		m_watchButton.SetActiveSafely(p2: true);
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_bgButton.onClick.AddListener(OnItemClick);
		m_watchButton.onClick.AddListener(OnWatchCb);
	}

	private void ShowInternal()
	{
		m_nameText1.text = UIUtility.GetItemName(m_bagItem.m_itemId, m_bagItem.m_type) + "*" + m_bagItem.m_count;
		UIUtility.SetItemIcon(m_image, m_bagItem.m_itemId, m_bagItem.m_type);
	}

	public void SetSelect(bool p1)
	{
		IsSelect = p1;
		if ((bool)m_selectImage2)
		{
			m_selectImage2.SetActiveSafely(p1);
		}
	}

	private void OnItemClick()
	{
		if (EventOnItemClick != null)
		{
			EventOnItemClick(this);
		}
	}

	private void OnWatchCb()
	{
		if (EventOnWatchClick != null)
		{
			EventOnWatchClick(this);
		}
	}
}
