using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class SoulDesIconUIController : UIControllerBase
{
	[AutoBind("./SoulImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_soulImage;

	[AutoBind("./FrameImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_cicleBgImage;

	[AutoBind("./PropertyImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_tagBgImage;

	[AutoBind("./SoulLevelGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_levelTxt;

	[AutoBind("./PropertyImage", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_propstateCtrl;

	[AutoBind("./SoulLightImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_matImg;

	public ProjectUPlayerContext m_playerContext => GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	public void ShowInfo(SoulItemInfo _1)
	{
		m_propstateCtrl.SetActiveSafely(_1: false);
		m_soulImage.sprite = AssetUtility.GetSprite(_1.ItemConfig.ItemIcon);
		m_levelTxt.text = _1.Level.ToString();
		m_propstateCtrl.SetActiveSafely(_1: true);
		switch (_1.Config.SoulType)
		{
		case SoulStoneType.SoulStoneType_Desolate:
			m_propstateCtrl.SetToUIStateExtra("Huang");
			break;
		case SoulStoneType.SoulStoneType_Earth:
			m_propstateCtrl.SetToUIStateExtra("Di");
			break;
		case SoulStoneType.SoulStoneType_Heaven:
			m_propstateCtrl.SetToUIStateExtra("Tian");
			break;
		}
		m_cicleBgImage.sprite = AssetUtility.GetSprite(SoulUIUtil.GetSoulCircleBg(_1.ItemConfig.ID));
		m_tagBgImage.sprite = AssetUtility.GetSprite(SoulUIUtil.GetSoulTagBg(_1.ItemConfig.ID));
		m_matImg.SetActiveSafely(_1: false);
	}
}
