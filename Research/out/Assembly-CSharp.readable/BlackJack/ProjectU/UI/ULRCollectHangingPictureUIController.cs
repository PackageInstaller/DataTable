using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class ULRCollectHangingPictureUIController : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainUIStateController;

	[AutoBind("./ReturnButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_closeButton;

	[AutoBind("./ImgDummy/BGImage1", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_imageLeft;

	[AutoBind("./ImgDummy/BGImage2", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_imageRight;

	public UIProcess CreateUIProcess(bool p1 = true)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_mainUIStateController, p1 ? "Show" : "Close", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void UpdateView(int p1)
	{
		ConfigDataULRBoxOtherInfo configDataULRBoxOtherInfo = ULRCollectUtils.GetBoxInfoById(p1)._0024aNb();
		if (configDataULRBoxOtherInfo != null)
		{
			if (!string.IsNullOrEmpty(configDataULRBoxOtherInfo.HangPaintImageLeft))
			{
				Sprite sprite = AssetUtility.GetSprite(configDataULRBoxOtherInfo.HangPaintImageLeft);
				m_imageLeft.sprite = sprite;
			}
			if (!string.IsNullOrEmpty(configDataULRBoxOtherInfo.HangPaintImageRight))
			{
				Sprite sprite2 = AssetUtility.GetSprite(configDataULRBoxOtherInfo.HangPaintImageRight);
				m_imageRight.sprite = sprite2;
			}
		}
	}
}
