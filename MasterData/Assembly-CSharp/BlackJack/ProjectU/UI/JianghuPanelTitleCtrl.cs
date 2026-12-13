using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.UI;

public class JianghuPanelTitleCtrl : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_stateCtrl;

	public void SetState(CliqueChallengeCliqueType _1)
	{
		if (_1 != CliqueChallengeCliqueType.CliqueChallengeCliqueType_Unknow)
		{
			string[] array = _1.ToString().Split('_');
			if (array.Length > 1)
			{
				m_stateCtrl.SetToUIStateExtra(array[1]);
			}
		}
	}
}
