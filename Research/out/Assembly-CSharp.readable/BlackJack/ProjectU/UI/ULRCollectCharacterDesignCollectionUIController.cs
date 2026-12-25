using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class ULRCollectCharacterDesignCollectionUIController : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainUIStateController;

	[AutoBind("./ReturnButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_closeButton;

	[AutoBind("./ImgDummy", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_image;

	public UIProcess CreateUIProcess(bool p1 = true)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_mainUIStateController, p1 ? "Show" : "Close", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void UpdateView(int p1)
	{
		ConfigDataULRBoxOtherInfo configDataULRBoxOtherInfo = ULRCollectUtils.GetBoxInfoById(p1)._0024aNb();
		if (configDataULRBoxOtherInfo != null && !string.IsNullOrEmpty(configDataULRBoxOtherInfo.SetOfSetupImage))
		{
			Sprite sprite = AssetUtility.GetSprite(configDataULRBoxOtherInfo.SetOfSetupImage);
			m_image.sprite = sprite;
		}
	}
}
