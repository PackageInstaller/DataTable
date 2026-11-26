using Azur.Gameplay.Core;
using Azur.Gameplay.PlayTimer;
using Azur.Gameplay.UI;
using Azur.Gameplay.Units;
using Azur.Gameplay.WorldGraph;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI;

namespace Azur.Gameplay.Abyss;

public class AbyssTimerComponent : AzurUnitComponent
{
	private AbyssManager m_AbyssMgr => AzurWorld.abyssMgr;

	private AbyssLevelUnit m_AbyssLevelUnit => m_Target as AbyssLevelUnit;

	private int m_graphOwnerRid => m_AbyssLevelUnit.abyssLevelData.graphOwnerRid;

	private BasePlayTimer Init(VarList args)
	{
		AzurWorld.PlayTimerManager.FreeTimer(EPlayTimerType.Abyss);
		PlayTimerData playTimerData = PlayTimerData.Create(args);
		if (playTimerData == null)
		{
			return null;
		}
		BasePlayTimer basePlayTimer = AzurWorld.PlayTimerManager.CreateTimer(EPlayTimerType.Abyss, playTimerData);
		if (basePlayTimer != null)
		{
			((DungeonPlayTimer)basePlayTimer).sendDungeonStartMsg = false;
		}
		return basePlayTimer;
	}

	protected override void OnCreate()
	{
		m_AbyssMgr.RegisterEvent(EAbyssEvent.AbyssTimerOperate, OnAbyssTimerOperate);
		m_AbyssMgr.RegisterEvent(EAbyssEvent.AbyssGraphLoadEnd, OnBluePrintLoadEnd);
		m_AbyssMgr.RegisterEvent(EAbyssEvent.AbyssSettle, OnAbyssSettle);
	}

	protected override void OnDispose()
	{
		m_AbyssMgr.UnregisterEvent(EAbyssEvent.AbyssTimerOperate, OnAbyssTimerOperate);
		AzurWorld.GraphOwnerMgr.UnRegisterGraphEvent(m_graphOwnerRid, EGraphSendEventType.RefreshTimerOperateType, OnRefreshTimerOperateType);
		m_AbyssMgr.UnregisterEvent(EAbyssEvent.AbyssGraphLoadEnd, OnBluePrintLoadEnd);
		m_AbyssMgr.UnregisterEvent(EAbyssEvent.AbyssSettle, OnAbyssSettle);
		AzurWorld.PlayTimerManager.FreeTimer(EPlayTimerType.Abyss);
		UIManager.Close<PageCommonDungeonTimer>();
	}

	private void OnRefreshTimerOperateType(EGraphSendEventType type, VarList args)
	{
		switch ((EAbyssTimerOperateType)args.GetInt(0))
		{
		case EAbyssTimerOperateType.Start:
			Init(args).Start(0L);
			break;
		case EAbyssTimerOperateType.Stop:
			AzurWorld.PlayTimerManager.GetTimer(EPlayTimerType.Abyss)?.Stop(0L);
			break;
		case EAbyssTimerOperateType.Pause:
			AzurWorld.PlayTimerManager.GetTimer(EPlayTimerType.Abyss)?.Pause();
			break;
		case EAbyssTimerOperateType.Resume:
			AzurWorld.PlayTimerManager.GetTimer(EPlayTimerType.Abyss)?.Resume();
			break;
		}
	}

	private void OnAbyssTimerOperate(EAbyssEvent type, VarList args)
	{
		if (type == EAbyssEvent.AbyssTimerOperate)
		{
			switch ((EAbyssTimerOperateType)args.GetInt(0))
			{
			case EAbyssTimerOperateType.Start:
				Init(args).Start(0L);
				break;
			case EAbyssTimerOperateType.Stop:
				AzurWorld.PlayTimerManager.GetTimer(EPlayTimerType.Abyss)?.Stop(0L);
				break;
			case EAbyssTimerOperateType.Pause:
				AzurWorld.PlayTimerManager.GetTimer(EPlayTimerType.Abyss)?.Pause();
				break;
			case EAbyssTimerOperateType.Resume:
				AzurWorld.PlayTimerManager.GetTimer(EPlayTimerType.Abyss)?.Resume();
				break;
			}
		}
	}

	private void OnAbyssSettle(EAbyssEvent ev, VarList args)
	{
		if (ev == EAbyssEvent.AbyssSettle)
		{
			AzurWorld.PlayTimerManager.GetTimer(EPlayTimerType.Abyss)?.Stop(0L);
		}
	}

	private void OnBluePrintLoadEnd(EAbyssEvent ev, VarList data)
	{
		AzurWorld.GraphOwnerMgr.UnRegisterGraphEvent(m_graphOwnerRid, EGraphSendEventType.RefreshTimerOperateType, OnRefreshTimerOperateType);
		AzurWorld.GraphOwnerMgr.RegisterGraphEvent(m_graphOwnerRid, EGraphSendEventType.RefreshTimerOperateType, OnRefreshTimerOperateType);
	}
}
