using System.Text;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.CommonDefine.CommonDefine;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class JianghuCollectLimitInfoTipUIController : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateCtrl;

	[AutoBind("./Detail/CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backButton;

	[AutoBind("./BGBlackImage", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backBGButton;

	[AutoBind("./Detail/CanGetText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_descText;

	[AutoBind("./Detail/Text1", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_leftTimeText;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}

	public UIProcess GetShowOrCloseUIProcess(bool _1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateCtrl, _1 ? "Show" : "Close", false, true));
	}

	public void UpdatePanel(CliqueChallengeCollectLimitOpenInfo _1)
	{
		ConfigDataCliqueChallengeCollectLimitOpenInfo configDataCliqueChallengeCollectLimitOpenInfo = ConfigDataLoader.Instance.GetConfigDataCliqueChallengeCollectLimitOpenInfo(_1.Source);
		m_descText.SetTextSafely(string.Format(ConfigDataUtils._0024KGb(StringTableId.StringTableId_JianghuCollectLimitDescTip), configDataCliqueChallengeCollectLimitOpenInfo.ShowCollectNum));
		UpdateTime(_1);
	}

	public void UpdateTime(CliqueChallengeCollectLimitOpenInfo _1)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(ConfigDataUtils._0024KGb(StringTableId.StringTableId_RemainTimeTip));
		stringBuilder.Append(UIUtility.TimeSpanToString(_1.EndDate - GameStaticVar.playerContext.GetCurrServerTime()));
		m_leftTimeText.SetTextSafely(stringBuilder.ToString());
	}
}
