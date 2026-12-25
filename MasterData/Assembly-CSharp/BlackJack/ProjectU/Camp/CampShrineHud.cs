using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using UnityEngine.UI;

namespace BlackJack.ProjectU.Camp;

public class CampShrineHud : UIControllerBase
{
	[AutoBind("./Progress_Bg/Progress", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_progress;

	public void SetPg(float p1)
	{
		m_progress.fillAmount = p1;
	}
}
