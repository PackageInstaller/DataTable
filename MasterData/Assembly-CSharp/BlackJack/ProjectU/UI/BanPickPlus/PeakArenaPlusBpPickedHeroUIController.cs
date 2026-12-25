using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI.BanPickPlus;

public class PeakArenaPlusBpPickedHeroUIController : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_focusState;

	[AutoBind("./Root/FrameGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_boardFocusState;

	[AutoBind("./Root", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_inOutState;

	[AutoBind("./Root/Mask/HeroImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_heroImg;

	[AutoBind("./Root/PropertyDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_propertyDummy;

	[AutoBind("./Root/LevelGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_heroLevel;

	[AutoBind("./Root/PropertyBG", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_bgState;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}

	public void UpdateHeroInfo(PeakArenaHeroData p1, bool p2)
	{
		bool flag = p1 == null;
		bool outState = !flag | p2;
		if (flag)
		{
			m_heroLevel.SetActiveSafely(p2: false);
			m_heroLevel.SetActiveSafely(p2: false);
			m_propertyDummy.SetActiveSafely(p2: false);
			m_bgState.SetToUIStateExtra("None");
		}
		else
		{
			m_heroLevel.SetActiveSafely(p2: true);
			m_heroLevel.SetActiveSafely(p2: true);
			m_propertyDummy.SetActiveSafely(p2: true);
			ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(p1.charInfo.m_charId);
			m_heroImg.SetSpriteSafely(AssetUtility.GetSprite(UIUtility.GetPlayerHeadIconImageName(p1.charInfo.m_charId)));
			m_heroLevel.SetTextSafely(p1.charInfo.m_level);
			ActorSignCareerCtrl.SetInfo(p1.charInfo, m_propertyDummy.transform);
			m_bgState.SetToUIStateExtra(configDataCharacterInfo.ActorSign.ToString().Substring("ActorSign_".Length));
		}
		CommonUIStateController focusState = m_focusState;
		string p3;
		if (flag)
		{
			p3 = "Empty";
		}
		else
		{
			p3 = (p2 ? "Unselected" : "Selected");
		}
		focusState.SetToUIStateExtra(p3, p2: false, p3: false);
		m_boardFocusState.SetToUIStateExtra(p2 ? "MyTurn" : "NotMyTurn", p2: false, p3: true, (bool flag2) =>
		{
			m_inOutState.SetToUIStateExtra(outState ? "Outside" : "Inside", p2: false, p3: false);
		});
	}
}
