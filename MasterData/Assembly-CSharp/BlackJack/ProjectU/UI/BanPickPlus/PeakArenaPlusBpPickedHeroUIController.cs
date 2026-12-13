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

	public void UpdateHeroInfo(PeakArenaHeroData _1, bool _1)
	{
		bool flag = _1 == null;
		bool outState = !flag | _1;
		if (flag)
		{
			m_heroLevel.SetActiveSafely(_1: false);
			m_heroLevel.SetActiveSafely(_1: false);
			m_propertyDummy.SetActiveSafely(_1: false);
			m_bgState.SetToUIStateExtra("None");
		}
		else
		{
			m_heroLevel.SetActiveSafely(_1: true);
			m_heroLevel.SetActiveSafely(_1: true);
			m_propertyDummy.SetActiveSafely(_1: true);
			ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(_1.charInfo.m_charId);
			m_heroImg.SetSpriteSafely(AssetUtility.GetSprite(UIUtility.GetPlayerHeadIconImageName(_1.charInfo.m_charId)));
			m_heroLevel.SetTextSafely(_1.charInfo.m_level);
			ActorSignCareerCtrl.SetInfo(_1.charInfo, m_propertyDummy.transform);
			m_bgState.SetToUIStateExtra(configDataCharacterInfo.ActorSign.ToString().Substring("ActorSign_".Length));
		}
		CommonUIStateController focusState = m_focusState;
		string text;
		if (flag)
		{
			text = "Empty";
		}
		else
		{
			text = (_1 ? "Unselected" : "Selected");
		}
		focusState.SetToUIStateExtra(text, false, false);
		m_boardFocusState.SetToUIStateExtra(_1 ? "MyTurn" : "NotMyTurn", _1: false, _1: true, delegate
		{
			m_inOutState.SetToUIStateExtra(outState ? "Outside" : "Inside", false, false);
		});
	}
}
