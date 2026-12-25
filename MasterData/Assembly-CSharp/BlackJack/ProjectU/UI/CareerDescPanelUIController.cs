using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class CareerDescPanelUIController : UIControllerBase
{
	[AutoBind("./Desc/JobIconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_careerImage;

	[AutoBind("./Desc/JobText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_careerText;

	[AutoBind("./Desc/DescScorllView/Viewport/Content/TextSuit", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_careerDescText;

	public void UpdatePanel(CareerType p1)
	{
		ConfigDataCareerInfo configDataCareerInfo = ConfigDataLoader.Instance.GetConfigDataCareerInfo((int)p1);
		if (configDataCareerInfo != null)
		{
			m_careerImage.sprite = AssetUtility.GetSprite(configDataCareerInfo.RectIconPath);
			m_careerText.SetTextSafely(configDataCareerInfo.Name);
			m_careerDescText.SetTextSafely(configDataCareerInfo.Describle);
		}
	}
}
