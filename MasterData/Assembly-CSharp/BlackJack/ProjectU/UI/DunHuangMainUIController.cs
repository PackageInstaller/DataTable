using System.Linq;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class DunHuangMainUIController : UIControllerBase
{
	public CommonUIStateController m_mainUIState;

	[AutoBind("./Root/LeftTopGroup/BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backButton;

	[AutoBind("./Root/QiChengButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_qiChengButton;

	[AutoBind("./Root/QiChengButton/ui_icon_qicheng_Graphic_Prefab", AutoBindAttribute.InitState.NotInit, false)]
	public SpineActor m_qichengUIState;

	[AutoBind("./Root/ButtonGroup/PaintingRepairButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_paintingRepairButton;

	[AutoBind("./Root/ButtonGroup/SummonButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_summonButton;

	[AutoBind("./Root/ButtonGroup/SummonButton/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_summonButtonText;

	[AutoBind("./Root/ButtonGroup/CatStoreButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_catStoreButton;

	[AutoBind("./Root/ButtonGroup/CatStoreButton/RedMarkImage", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_storeRedMark;

	[AutoBind("./Root/ButtonGroup/ChallengeButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_challengeButton;

	[AutoBind("./Root/ButtonGroup/ChallengeButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_challengeButtonUIState;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_mainUIState = GetComponent<CommonUIStateController>();
		m_qichengUIState.Init();
		m_qichengUIState.Play("qicheng", 0f, true);
	}

	public UIProcess ShowMainUI(bool _1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_mainUIState, _1 ? "Show" : "Close", false, true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void UpdateView()
	{
		UpdateRedPoint();
		UpdateSummonBtn();
	}

	public void UpdateRedPoint()
	{
		DunHuangHelper.UpdateRedPoint();
		m_challengeButtonUIState.SetToUIStateExtra(XianJianChallengeUtils.CheckXianJianChallenge(_1: false) ? "Normal" : "Lock");
		int num = ((DunHuangHelper.GetActivityInfo() != null) ? DunHuangHelper.GetActivityInfo()._0024pIe() : 0);
		m_storeRedMark.SetActiveSafely(StrangeMazeUtil.HasExchangeNewGood(num));
		foreach (RedPointComponent item in gameObject.GetComponentsInChildren<RedPointComponent>(includeInactive: true).ToList())
		{
			item._0024Fpb();
		}
		SelectCardUITask.UpdateRedPoint();
	}

	private void UpdateSummonBtn()
	{
		m_summonButton.SetActiveSafely(_1: false);
		ILBOperationalActivityBase activityInfo = DunHuangHelper.GetActivityInfo();
		if (activityInfo == null)
		{
			return;
		}
		ConfigDataOperationalActivityInfo configDataOperationalActivityInfo = ConfigDataLoader.Instance.GetConfigDataOperationalActivityInfo(activityInfo._0024pIe());
		if (configDataOperationalActivityInfo == null || configDataOperationalActivityInfo.OperationalActivityParms.Count == 0)
		{
			return;
		}
		int p = configDataOperationalActivityInfo.OperationalActivityParms.get_Item(0).P2;
		ConfigDataCardPoolInfo configDataCardPoolInfo = ConfigDataLoader.Instance.GetConfigDataCardPoolInfo(p);
		if (configDataCardPoolInfo == null)
		{
			Debug.LogError("cardPoolConf == null: " + p);
			return;
		}
		int  = 0;
		if (configDataCardPoolInfo.NeedManualUnlock && GameStaticVar.gamePlayer._0024dxD(p, out ))
		{
			m_summonButton.SetActiveSafely(_1: true);
		}
		else if (GameStaticVar.gamePlayer._0024zWD(p) <= GameStaticVar.playerContext.GetCurrServerTime())
		{
			m_summonButton.SetActiveSafely(_1: false);
		}
		else
		{
			m_summonButton.SetActiveSafely(_1: true);
		}
		m_summonButtonText.SetTextSafely(( == 3625) ? StringTableId.StringTableId_CardPoolEnter.GetString() : StringTableId.StringTableId_CardPoolUnlock.GetString());
	}
}
