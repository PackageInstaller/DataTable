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

	public UIProcess GetShowOrCloseUIProcess(bool p1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_mainStateController, p1 ? "Show" : "Close", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void UpdateView()
	{
		UpdateRedPoint();
		UpdateSelectCardBtn();
	}

	private void UpdateSelectCardBtn()
	{
		m_summonButton.SetActiveSafely(p2: false);
		ILBOperationalActivityBase snakeActivityInfo = GreenSnakeUtils.GetSnakeActivityInfo();
		if (snakeActivityInfo == null)
		{
			return;
		}
		ConfigDataOperationalActivityInfo configDataOperationalActivityInfo = ConfigDataLoader.Instance.GetConfigDataOperationalActivityInfo(snakeActivityInfo._0024eke());
		if (configDataOperationalActivityInfo != null && configDataOperationalActivityInfo.OperationalActivityParms.Count != 0)
		{
			int p = configDataOperationalActivityInfo.OperationalActivityParms.get_Item(0).P2;
			ConfigDataCardPoolInfo configDataCardPoolInfo = ConfigDataLoader.Instance.GetConfigDataCardPoolInfo(p);
			int p2;
			if (configDataCardPoolInfo == null)
			{
				Debug.LogError("cardPoolConf == null: " + p);
			}
			else if (configDataCardPoolInfo.NeedManualUnlock && GameStaticVar.gamePlayer._0024fyD(p, out p2))
			{
				m_summonButton.SetActiveSafely(p2: true);
			}
			else if (GameStaticVar.gamePlayer._0024byD(p) <= GameStaticVar.playerContext.GetCurrServerTime())
			{
				m_summonButton.SetActiveSafely(p2: false);
			}
			else
			{
				m_summonButton.SetActiveSafely(p2: true);
			}
		}
	}

	public void PlaySpineBgAni()
	{
		if (m_spineActor != null)
		{
			m_spineActor.Play("idle1", 0f, p3: false, () =>
			{
				m_spineActor.Play("idle2", 0f, p3: true);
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
		int p = ((GreenSnakeUtils.GetSnakeActivityInfo() != null) ? GreenSnakeUtils.GetSnakeActivityInfo()._0024eke() : 0);
		m_storeRedMark.SetActiveSafely(StrangeMazeUtil.HasExchangeNewGood(p));
		foreach (RedPointComponent item in gameObject.GetComponentsInChildren<RedPointComponent>(includeInactive: true).ToList())
		{
			item._0024nPb();
		}
		bool flag = false;
		ILBOperationalActivityBase activityInfo = OperateActivityUIUtil.GetActivityInfo(OperationalActivityType.OperationalActivityType_GreenSnake);
		int num = 0;
		if (activityInfo != null)
		{
			ConfigDataOperationalActivityInfo configDataOperationalActivityInfo = activityInfo._0024Fke();
			num = ((OperateActivityUIUtil.IsActivityOpen(activityInfo) && configDataOperationalActivityInfo.OperationalActivityParms.Count > 0) ? configDataOperationalActivityInfo.OperationalActivityParms.get_Item(0).P2 : 0);
			GameStaticVar.gamePlayer._0024fyD(num, out var p2);
			flag = p2 == 3625;
		}
		m_summonRedPoint._0024oPb(0, num.ToString());
		m_summonRedPoint._0024nPb();
		Singleton<RedPointSystem>.Instance._0024YPb(RedPointSystem.E_UIList.E_MAIN_SELECTCARD_UNLOCK_ID, (!flag) ? 1 : 0, num);
		m_summonBtnState.SetToUIStateExtra(flag ? "Open" : "Normal");
	}

	public void CreateSpineBg()
	{
		if (m_spineActor != null)
		{
			Object.Destroy(m_spineActor.gameObject);
			m_spineActor = null;
		}
		GameObject p = GameObjectUtility.CreateObject(AssetUtility.GetAsset<GameObject>(GreenSnakeUtils.GetEntryBgStr()), m_spineDummy.transform);
		m_spineActor = p.GetOrAddComponent<SpineActor>();
		m_spineActor.Init();
	}
}
