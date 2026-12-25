using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class FaBaoItemUIController : UIControllerBase
{
	public FaBaoActor m_faBaoActor;

	private bool m_isSel;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelState;

	[AutoBind("./ImageSelected", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_imageSelected;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_btn;

	[AutoBind("./Name/ItemText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameText;

	[AutoBind("./Name/PropertyGroup/Fire", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_fire;

	[AutoBind("./ImageGray", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_imageGray;

	[AutoBind("./ImageBG", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_imageBG;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public RedPointComponent m_redCmp;

	[AutoBind("./FaBaoLevel/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_text;

	[AutoBind("./FaBaoLevel", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_faBaoLevel;

	public bool IsUnlock { get; private set; }

	public ConfigDataFaBaoInfo ConfFaBaoInfo { get; private set; }

	public event Action<FaBaoItemUIController> EventOnClick;

	public void ShowItem(ConfigDataFaBaoInfo p1)
	{
		ConfFaBaoInfo = p1;
		m_faBaoActor = GameStaticVar.gamePlayer._0024YtD(p1.ID) as FaBaoActor;
		IsUnlock = m_faBaoActor != null && m_faBaoActor._0024rOC();
		m_isSel = false;
		ShowInternal();
		m_redCmp._0024oPb(0, p1.ID.ToString());
		m_redCmp._0024nPb();
	}

	protected override void OnBindFiledsCompleted()
	{
		m_btn.onClick.AddListener(OnClick);
	}

	public void SetSelect(bool p1)
	{
		m_imageSelected.SetActiveSafely(p1);
		m_isSel = p1;
		ShowIcon();
	}

	private void ShowIcon()
	{
		string p = ConfFaBaoInfo.Icon;
		if (IsUnlock)
		{
			p = (m_isSel ? ConfFaBaoInfo.SelIcon : ConfFaBaoInfo.Icon);
		}
		m_imageGray.sprite = AssetUtility.GetSprite(p);
		m_imageBG.sprite = AssetUtility.GetSprite(p);
	}

	private void ShowInternal()
	{
		m_panelState.SetToUIStateExtra(IsUnlock ? "Normal" : "Lock");
		m_nameText.text = ConfigDataUtils._0024Shb(ConfFaBaoInfo.NameStrKey);
		ShowIcon();
		m_fire.SetActiveSafely(p2: false);
		ConfigDataActorSignInfo configDataActorSignInfo = ConfigDataLoader.Instance.GetConfigDataActorSignInfo((int)ConfFaBaoInfo.ActorSign);
		if (configDataActorSignInfo != null && ConfFaBaoInfo.ActorSign != ActorSign.ActorSign_None)
		{
			m_fire.SetActiveSafely(p2: true);
			m_fire.sprite = AssetUtility.GetSprite(configDataActorSignInfo.SmallRectIconPath);
		}
		SetSelect(p1: false);
		m_text.text = UIUtility.GetComplexChineseNumber(m_faBaoActor._0024QOC());
		m_faBaoLevel.SetActiveSafely(IsUnlock);
	}

	private void OnClick()
	{
		if (EventOnClick != null)
		{
			EventOnClick(this);
		}
	}
}
