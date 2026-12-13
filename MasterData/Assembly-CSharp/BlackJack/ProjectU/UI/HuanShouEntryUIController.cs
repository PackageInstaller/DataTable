using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class HuanShouEntryUIController : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_ctrlState;

	[AutoBind("./Root/RightBottomGroup/JieJingButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_jieJingButton;

	[AutoBind("./Root/RightBottomGroup/CrystalButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_crystalButton;

	[AutoBind("./Root/CallPalacButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_callPalacButton;

	[AutoBind("./Root/WishButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_wishButton;

	[AutoBind("./Root/BefallButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_befallButton;

	[AutoBind("./Root/BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_backButton;

	[AutoBind("./Root/ExplainButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_explainButton;

	public UIProcess GetShowOrCloseUIProcess(bool _1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_ctrlState, _1 ? "Show" : "Close"));
	}

	public void UpdatePanel()
	{
		bool flag = SBSectHomeUIUtil.IsOnSeason();
		bool flag2 = SBSectHomeUIUtil.IsInReward();
		bool flag3 = SBSectHomeUIUtil.IsOffSeason();
		UpdateBtnState(m_wishButton, flag);
		UpdateBtnState(m_callPalacButton, flag | flag2);
		UpdateBtnState(m_befallButton, flag2 | flag3);
		UpdateBtnState(m_jieJingButton, flag | flag2);
		UpdateBtnState(m_crystalButton, flag);
	}

	public void UpdateBtnState(Button _1, bool _1)
	{
		CommonUIStateController component = _1.GetComponent<CommonUIStateController>();
		if (component != null)
		{
			component.SetToUIStateExtra(_1 ? "Normal" : "Lock");
		}
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_explainButton.onClick.AddListener(() =>
		{
			FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_SelfBuildSectHuanShou);
		});
	}
}
