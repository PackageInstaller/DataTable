using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class CampMusicUIItemController : UIControllerBase
{
	public ConfigDataCampMusicInfo m_config;

	private bool m_isLock;

	private bool m_isInUse;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateController;

	[AutoBind("", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_button;

	[AutoBind("./SelectImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_selectImage;

	[AutoBind("./Inuse", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_inuseGroup;

	[AutoBind("./CoverImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_coverImage;

	[AutoBind("./LockImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_lockImage;

	[AutoBind("./NameGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameText;

	[AutoBind("./NameGroup/PlayGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_playGroup;

	public event Action<CampMusicUIItemController> EventOnClick;

	public void ShowView(ConfigDataCampMusicInfo _1, bool _1, bool _1, bool _1)
	{
		m_config = _1;
		m_isLock = !_1;
		m_isInUse = _1;
		ShowInternal(_1);
	}

	public void SetSelect(bool _1)
	{
		if (!m_isLock)
		{
			m_selectImage.SetActiveSafely(_1);
			m_stateController.SetToUIStateExtra(_1 ? "Play" : "Normal");
		}
	}

	public void SetInUse(bool _1)
	{
		m_isInUse = _1;
		m_inuseGroup.SetActiveSafely(_1);
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_button.onClick.AddListener(OnClickCb);
	}

	private void ShowInternal(bool _1)
	{
		m_nameText.text = m_config.GetLocName();
		m_selectImage.SetActiveSafely(_1);
		m_inuseGroup.SetActiveSafely(m_isInUse);
		if (m_isLock)
		{
			m_stateController.SetToUIStateExtra("Lock");
		}
		else if (_1)
		{
			m_stateController.SetToUIStateExtra("Play");
		}
		else
		{
			m_stateController.SetToUIStateExtra("Normal");
		}
	}

	private void OnClickCb()
	{
		if (m_isLock)
		{
			TipWindowUITask.ShowTipWindow(m_config.UnlockError);
		}
		else
		{
			EventOnClick?.Invoke(this);
		}
	}
}
