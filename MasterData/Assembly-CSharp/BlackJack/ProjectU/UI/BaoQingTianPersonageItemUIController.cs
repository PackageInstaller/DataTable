using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class BaoQingTianPersonageItemUIController : UIControllerBase
{
	private int m_configId;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollItemBaseUIController m_scrollItemCtrl;

	[AutoBind("./IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_Image;

	[AutoBind("./RedMark", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_redMask;

	[AutoBind("./Confirm", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_selectedObj;

	public int ItemIndex => m_scrollItemCtrl.ItemIndex;

	public int ConfigId => m_configId;

	public void Init(Action<UIControllerBase> _1, Action<UIControllerBase> _1)
	{
		m_scrollItemCtrl.Init(this);
		m_scrollItemCtrl.EventOnUIItemNeedFill = null;
		m_scrollItemCtrl.EventOnUIItemClick = null;
		ScrollItemBaseUIController scrollItemCtrl = m_scrollItemCtrl;
		scrollItemCtrl.EventOnUIItemNeedFill = (Action<UIControllerBase>)Delegate.Combine(scrollItemCtrl.EventOnUIItemNeedFill, _1);
		ScrollItemBaseUIController scrollItemCtrl2 = m_scrollItemCtrl;
		scrollItemCtrl2.EventOnUIItemClick = (Action<UIControllerBase>)Delegate.Combine(scrollItemCtrl2.EventOnUIItemClick, _1);
	}

	public void UpdateItem(int _1, int _1)
	{
		m_configId = _1;
		ConfigDataBaoQingTianCharacterInfo configDataBaoQingTianCharacterInfo = ConfigDataLoader.Instance.GetConfigDataBaoQingTianCharacterInfo(m_configId);
		ConfigDataCharacterShowInfo configDataCharacterShowInfo = ConfigDataLoader.Instance.GetConfigDataCharacterShowInfo(configDataBaoQingTianCharacterInfo.CharacterID);
		m_Image.sprite = AssetUtility.GetSprite(configDataCharacterShowInfo.CircleHead);
		m_selectedObj.SetActiveSafely(_1 == _1);
	}

	public void UpdateRedMask(bool _1)
	{
		m_redMask.SetActiveSafely(_1);
	}
}
