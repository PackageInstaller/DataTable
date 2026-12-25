using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class BotGameBetListBadgeSimpleItemUIController : UIControllerBase
{
	private ConfigDataBotGameJoinModeResInfo m_resInfo;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./Frame1", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_frameImage1;

	[AutoBind("./Frame2", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_frameImage2;

	[AutoBind("./Image1", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_iconImage1;

	[AutoBind("./Image2", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_iconImage2;

	private Image FrameImage => m_resInfo.Type switch
	{
		1 => m_frameImage1, 
		2 => m_frameImage2, 
		_ => m_frameImage1, 
	};

	private Image IconImage => m_resInfo.Type switch
	{
		1 => m_iconImage1, 
		2 => m_iconImage2, 
		_ => m_iconImage1, 
	};

	public void UpdateItem(int p1)
	{
		m_resInfo = ConfigDataLoader.Instance.GetConfigDataBotGameJoinModeResInfo(p1);
		if (m_resInfo != null)
		{
			m_stateCtrl.SetToUIStateExtra(m_resInfo.Type.ToString());
			FrameImage.sprite = AssetUtility.GetSprite(m_resInfo.FrameResPath);
			IconImage.sprite = AssetUtility.GetSprite(m_resInfo.ImageResPath);
		}
	}
}
