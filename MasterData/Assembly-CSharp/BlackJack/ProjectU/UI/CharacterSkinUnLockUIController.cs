using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class CharacterSkinUnLockUIController : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_unlockSuccessPanel;

	[AutoBind("./BlackUnderImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_blackUnderImage;

	[AutoBind("./Detail/SkinIconUIPrefabDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_skinIconUIPrefabDummy;

	[AutoBind("./Detail/NameGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_unlockText;

	[AutoBind("./Detail/ClickButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_unlockClickButton;

	public UIProcess CreateShowPanelState(bool p1 = true)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_unlockSuccessPanel, p1 ? "Show" : "Close", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void ShowSuccessPanel(ConfigDataCharacterSkinInfo p1)
	{
		m_unlockSuccessPanel.SetToUIStateExtra("Show");
		m_unlockText.text = ConfigDataUtils._0024Shb(p1.NameStrKey);
		GameObject gameObject = ((m_skinIconUIPrefabDummy.transform.childCount > 0) ? m_skinIconUIPrefabDummy.transform.GetChild(0).gameObject : null);
		if (null == gameObject)
		{
			gameObject = GameObjectInstanteUtil.Instantiate(AssetUtility.GetAsset<GameObject>(ConstDefine.m_skinItemResPath), m_skinIconUIPrefabDummy.transform);
		}
		ConfigDataCharacterShowInfo configDataCharacterShowInfo = ConfigDataLoader.Instance.GetConfigDataCharacterShowInfo(p1.ID);
		gameObject.transform.Find("SkinIconImage").GetComponent<Image>().sprite = AssetUtility.GetSprite(configDataCharacterShowInfo.CircleHead);
	}

	public void CloseSuccessPanel(Action p1)
	{
		m_unlockSuccessPanel.SetToUIStateExtra("Close", p2: false, p3: true, (bool flag) =>
		{
			p1();
		});
	}
}
