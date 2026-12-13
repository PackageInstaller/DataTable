using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class SoulSuPutQuickItemUIController : UIControllerBase
{
	public bool m_isSel;

	public PropertiesId m_propId;

	public Action<PropertiesId> EventOnClick;

	[AutoBind("./Toggle", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_toggle;

	[AutoBind("./Toggle", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_ctrl;

	[AutoBind("./IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_iconImage;

	[AutoBind("./TitleText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_titleText;

	public void ShowItem(PropertiesId _1, bool _1)
	{
		m_propId = _1;
		SetSelect(_1);
		ConfigDataPropertiesInfo configDataPropertiesInfo = ConfigDataLoader.Instance.GetConfigDataPropertiesInfo((int)_1);
		if (configDataPropertiesInfo == null)
		{
			Debug.LogError("in  CharacterEquiptPropUIController , get conf error !");
			return;
		}
		m_iconImage.sprite = AssetUtility.GetSprite(configDataPropertiesInfo.SmallIconImage);
		m_titleText.text = configDataPropertiesInfo.Name;
	}

	public void SetSelect(bool _1)
	{
		m_isSel = _1;
		m_ctrl.SetToUIStateExtra(_1 ? "Select" : "Unselect");
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_toggle.onClick.AddListener(OnClick);
	}

	private void OnClick()
	{
		if (EventOnClick != null)
		{
			EventOnClick(m_propId);
		}
	}
}
