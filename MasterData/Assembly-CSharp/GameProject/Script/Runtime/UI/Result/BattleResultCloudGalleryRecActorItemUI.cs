using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace GameProject.Script.Runtime.UI.Result;

public class BattleResultCloudGalleryRecActorItemUI : UIControllerBase
{
	[AutoBind("./QualityImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_qualityImage;

	[AutoBind("./HeadImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_headImage;

	[AutoBind("./LevelImage/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_scoreText;

	[AutoBind("./BJImage02", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_bJImage02;

	[AutoBind("./LevelImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_levelImage;

	public void RefreshUI(int _1, int _1)
	{
		if (_1 == 0)
		{
			m_qualityImage.SetActiveSafely(_1: false);
			m_headImage.SetActiveSafely(_1: false);
			m_levelImage.SetActiveSafely(_1: false);
			m_bJImage02.SetActiveSafely(_1: true);
		}
		else
		{
			m_qualityImage.SetActiveSafely(_1: true);
			m_headImage.SetActiveSafely(_1: true);
			m_levelImage.SetActiveSafely(_1: true);
			m_bJImage02.SetActiveSafely(_1: false);
			m_scoreText.text = "+" + _1;
			UIUtility.SetSmallHeadIcon(m_headImage, m_qualityImage, _1);
		}
	}
}
