using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class SoulBigIcon : UIControllerBase
{
	[AutoBind("./NameImage/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameText;

	[AutoBind("./StarGroup", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_starGroup;

	[AutoBind("./IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_imgCurIcon;

	[AutoBind("./PropertyImage", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_propState;

	[AutoBind("./PropertyImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_tagBgImage;

	[AutoBind("./QualityImage", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_qualityState;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_State;

	public void ShowSoul(SoulItemInfo _1, int _1 = 0)
	{
		m_tagBgImage.SetSpriteSafely(SoulUIUtil.GetSoulTagBg(_1?.Config.ID ?? 0));
		if (_1 == null)
		{
			m_State.SetToUIStateExtra("None");
			return;
		}
		if (_1.Config == null)
		{
			m_State.SetToUIStateExtra("None");
			return;
		}
		m_State.SetToUIStateExtra("Name");
		m_nameText.text = _1.ItemConfig.ItemName;
		m_starGroup.SetActiveSafely(_1: false);
		m_imgCurIcon.sprite = AssetUtility.GetSprite(_1.Config.Icon);
		m_propState.SetActiveSafely(_1: false);
		switch (_1.Config.SoulType)
		{
		case SoulStoneType.SoulStoneType_Desolate:
			m_propState.SetToUIStateExtra("Huang");
			break;
		case SoulStoneType.SoulStoneType_Earth:
			m_propState.SetToUIStateExtra("Di");
			break;
		case SoulStoneType.SoulStoneType_Heaven:
			m_propState.SetToUIStateExtra("Tian");
			break;
		}
		if (m_qualityState != null)
		{
			switch ((int)_1.ItemConfig.Rarity)
			{
			case 1:
				m_qualityState.SetToUIStateExtra("N");
				break;
			case 2:
				m_qualityState.SetToUIStateExtra("R");
				break;
			case 3:
				m_qualityState.SetToUIStateExtra("SR");
				break;
			case 4:
				m_qualityState.SetToUIStateExtra("SSR");
				break;
			}
		}
	}
}
