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

	public void SetInfo(string p1, bool p2)
	{
		m_achievementTextAttack.SetTextSafely(p1);
		m_finishState.SetToUIStateExtra(p2 ? "Finish" : "Target");
	}
}
