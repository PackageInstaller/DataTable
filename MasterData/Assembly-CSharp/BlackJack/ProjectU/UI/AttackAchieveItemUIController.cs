using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class AttackAchieveItemUIController : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, true)]
	public CommonUIStateController m_finishState;

	[AutoBind("./FinishGroup/Text", AutoBindAttribute.InitState.NotInit, true)]
	public Text m_achievementTextAttack;

	public void SetInfo(string _1, bool _1)
	{
		m_achievementTextAttack.SetTextSafely(_1);
		m_finishState.SetToUIStateExtra(_1 ? "Finish" : "Target");
	}
}
