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

public class GreenSnakeEntryUIController : UIControllerBase
{
	private SpineActor m_spineActor;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateController;

	[AutoBind("./TransmigrationButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_transmigrationButton;

	[AutoBind("./Detail", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_detail;

	[AutoBind("./Detail/ButtonGroup/SummonButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_summonButton;

	[AutoBind("./Detail/ButtonGroup/SummonButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_summonBtnState;

	[AutoBind("./Detail/ButtonGroup/SummonButton", AutoBindAttribute.InitState.NotInit, false)]
	public RedPointComponent m_summonRedPoint;

	[AutoBind("./Detail/ButtonGroup/StoreButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_storeButton;

	[AutoBind("./Detail/ButtonGroup/StoreButton/RedMark", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_storeRedMark;

	[AutoBind("./Detail/ButtonGroup/BossButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_bossButton;

	[AutoBind("./CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_closeButton;

	[AutoBind("./SpineDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_spineDummy;

	public UIProcess GetShowOrCloseUIProcess(bool _1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_mainStateController, _1 ? "Show" : "Close", false, true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void UpdateView()
	{
		UpdateRedPoint();
		UpdateSelectCardBtn();
	}

	private void UpdateSelectCardBtn()
	{
		m_summonButton.SetActiveSafely(_1: false);
		ILBOperationalActivityBase snakeActivityInfo = GreenSnakeUtils.GetSnakeActivityInfo();
		if (snakeActivityInfo == null)
		{
			return;
		}
		ConfigDataOperationalActivityInfo configDataOperationalActivityInfo = ConfigDataLoader.Instance.GetConfigDataOperationalActivityInfo(snakeActivityInfo._0024pIe());
		if (configDataOperationalActivityInfo != null && configDataOperationalActivityInfo.OperationalActivityParms.Count != 0)
		{
			int p = configDataOperationalActivityInfo.OperationalActivityParms.get_Item(0).P2;
			ConfigDataCardPoolInfo configDataCardPoolInfo = ConfigDataLoader.Instance.GetConfigDataCardPoolInfo(p);
			int ;
			if (configDataCardPoolInfo == null)
			{
				Debug.LogError("cardPoolConf == null: " + p);
			}
			else if (configDataCardPoolInfo.NeedManualUnlock && GameStaticVar.gamePlayer._0024dxD(p, out ))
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
		}
	}

	public void PlaySpineBgAni()
	{
		if (m_spineActor != null)
		{
			m_spineActor.Play("idle1", 0f, _1: false, () =>
			{
				m_spineActor.Play("idle2", 0f, true);
			});
		}
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		CreateSpineBg();
	}

	private void UpdateRedPoint()
	{
		GreenSnakeUtils.UpdateRedPoint();
		int num = ((GreenSnakeUtils.GetSnakeActivityInfo() != null) ? GreenSnakeUtils.GetSnakeActivityInfo()._0024pIe() : 0);
		m_storeRedMark.SetActiveSafely(StrangeMazeUtil.HasExchangeNewGood(num));
		foreach (RedPointComponent item in gameObject.GetComponentsInChildren<RedPointComponent>(includeInactive: true).ToList())
		{
			item._0024Fpb();
		}
		bool flag = false;
		ILBOperationalActivityBase activityInfo = OperateActivityUIUtil.GetActivityInfo(OperationalActivityType.OperationalActivityType_GreenSnake);
		int num2 = 0;
		if (activityInfo != null)
		{
			ConfigDataOperationalActivityInfo configDataOperationalActivityInfo = activityInfo._0024QIe();
			num2 = ((OperateActivityUIUtil.IsActivityOpen(activityInfo) && configDataOperationalActivityInfo.OperationalActivityParms.Count > 0) ? configDataOperationalActivityInfo.OperationalActivityParms.get_Item(0).P2 : 0);
			GameStaticVar.gamePlayer._0024dxD(num2, out var );
			flag =  == 3625;
		}
		m_summonRedPoint._0024Gpb(0, num2.ToString());
		m_summonRedPoint._0024Fpb();
		Singleton<RedPointSystem>.Instance._0024rpb(RedPointSystem.E_UIList.E_MAIN_SELECTCARD_UNLOCK_ID, (!flag) ? 1 : 0, num2);
		m_summonBtnState.SetToUIStateExtra(flag ? "Open" : "Normal");
	}

	public void CreateSpineBg()
	{
		if (m_spineActor != null)
		{
			Object.Destroy(m_spineActor.gameObject);
			m_spineActor = null;
		}
		GameObject gameObject = GameObjectUtility.CreateObject(AssetUtility.GetAsset<GameObject>(GreenSnakeUtils.GetEntryBgStr()), m_spineDummy.transform);
		m_spineActor = gameObject.GetOrAddComponent<SpineActor>();
		m_spineActor.Init();
	}
}
