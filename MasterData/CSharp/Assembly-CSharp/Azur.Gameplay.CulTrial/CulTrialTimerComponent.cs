using Azur.Gameplay.Core;
using Azur.Gameplay.PlayTimer;
using Azur.Gameplay.UI;
using Azur.Gameplay.Units;
using Azur.Gameplay.WorldGraph;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI;

namespace Azur.Gameplay.CulTrial;

public class CulTrialTimerComponent : AzurUnitComponent
{
	private CulTrialManager m_CulTrialMgr => AzurWorld.culTrialMgr;

	private CulTrialLevelUnit m_CulTrialLevelUnit => m_Target as CulTrialLevelUnit;

	private int m_graphOwnerRid => m_CulTrialLevelUnit.culTrialLevelData.graphOwnerRid;

	private BasePlayTimer Init(VarList args)
	{
		PlayTimerData playTimerData = PlayTimerData.Create(args);
		if (playTimerData == null)
		{
			return null;
		}
		BasePlayTimer basePlayTimer = AzurWorld.PlayTimerManager.GetTimer(EPlayTimerType.CulTrial);
		if (basePlayTimer == null)
		{
			basePlayTimer = AzurWorld.PlayTimerManager.CreateTimer(EPlayTimerType.CulTrial, playTimerData);
		}
		else
		{
			basePlayTimer.Init(4, playTimerData);
		}
		return basePlayTimer;
	}

	protected override void OnCreate()
	{
		m_CulTrialMgr.RegisterEvent(ECulTrialEvent.CulTrialGraphLoadEnd, OnBluePrintLoadEnd);
	}

	protected override void OnDispose()
	{
		m_CulTrialMgr.UnregisterEvent(ECulTrialEvent.CulTrialGraphLoadEnd, OnBluePrintLoadEnd);
		AzurWorld.GraphOwnerMgr.UnRegisterGraphEvent(m_graphOwnerRid, EGraphSendEventType.RefreshTimerOperateType, OnRefreshTimerOperateType);
		AzurWorld.PlayTimerManager.FreeTimer(EPlayTimerType.CulTrial);
		UIManager.Close<PageCommonDungeonTimer>();
	}

	private void OnRefreshTimerOperateType(EGraphSendEventType type, VarList args)
	{
		switch ((ECulTrialTimerOperateType)args.GetInt(0))
		{
		case ECulTrialTimerOperateType.Start:
			Init(args).Start(0L);
			break;
		case ECulTrialTimerOperateType.Stop:
			AzurWorld.PlayTimerManager.GetTimer(EPlayTimerType.CulTrial)?.Stop(0L);
			break;
		case ECulTrialTimerOperateType.Pause:
			AzurWorld.PlayTimerManager.GetTimer(EPlayTimerType.CulTrial)?.Pause();
			break;
		case ECulTrialTimerOperateType.Resume:
			AzurWorld.PlayTimerManager.GetTimer(EPlayTimerType.CulTrial)?.Resume();
			break;
		}
	}

	private void OnBluePrintLoadEnd(ECulTrialEvent ev, VarList data)
	{
		AzurWorld.GraphOwnerMgr.UnRegisterGraphEvent(m_graphOwnerRid, EGraphSendEventType.RefreshTimerOperateType, OnRefreshTimerOperateType);
		AzurWorld.GraphOwnerMgr.RegisterGraphEvent(m_graphOwnerRid, EGraphSendEventType.RefreshTimerOperateType, OnRefreshTimerOperateType);
	}
}
