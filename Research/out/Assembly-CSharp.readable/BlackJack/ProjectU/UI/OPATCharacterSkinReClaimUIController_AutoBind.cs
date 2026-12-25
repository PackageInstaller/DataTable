using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

internal class OPATCharacterSkinReClaimUIController_AutoBind : UIControllerBase
{
	[AutoBind("./InfoGroup", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_dynamicObj;

	[AutoBind("./GotoButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_goBtn;

	[AutoBind("./GotoButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_goBtnState;

	[AutoBind("./InfoGroup/RewardItemButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_rewardItemBtn;

	[AutoBind("./TextGroup/TimeText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_timeText;
}
