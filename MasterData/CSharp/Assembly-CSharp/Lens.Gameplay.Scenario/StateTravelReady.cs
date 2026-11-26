using Azur.Gameplay.Core;
using Azur.Gameplay.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI.Scenario;
using Protocal.Cs;

namespace Lens.Gameplay.Scenario;

public class StateTravelReady : StateBase
{
	private bool m_isInEvent;

	private bool m_isEventRequestPending;

	private int m_eventRequestVersion;

	private (int eventID, int requestID) m_pendingEventRequest;

	public override void OnEnter()
	{
		m_eventRequestVersion++;
		m_isEventRequestPending = false;
		AzurWorld.scenarioManager.RegisterEvent(EScenarioEvent.VCTravelEnd, OnTravelEnd);
		AzurWorld.scenarioManager.RegisterEvent(EScenarioEvent.VCTravelEvent, OnTravelEvent);
		AzurWorld.scenarioManager.RegisterEvent(EScenarioEvent.VCTravelEventFinish, OnTravelEventFinish);
		AzurWorld.scenarioManager.RegisterEvent(EScenarioEvent.VCTravelShopBuy, OnTravelShopBuy);
		AzurWorld.scenarioManager.RegisterEvent(EScenarioEvent.CVTravelResumeRefresh, OnTravelResumeRefresh);
		OpenTravelPage();
		m_isInEvent = false;
	}

	public override void OnExit()
	{
		m_eventRequestVersion++;
		m_isEventRequestPending = false;
		AzurWorld.scenarioManager.UnregisterEvent(EScenarioEvent.VCTravelEventFinish, OnTravelEventFinish);
		AzurWorld.scenarioManager.UnregisterEvent(EScenarioEvent.VCTravelEvent, OnTravelEvent);
		AzurWorld.scenarioManager.UnregisterEvent(EScenarioEvent.VCTravelEnd, OnTravelEnd);
		AzurWorld.scenarioManager.UnregisterEvent(EScenarioEvent.VCTravelShopBuy, OnTravelShopBuy);
		AzurWorld.scenarioManager.UnregisterEvent(EScenarioEvent.CVTravelResumeRefresh, OnTravelResumeRefresh);
		CloseTravelPage();
		m_isInEvent = false;
	}

	private void OnTravelResumeRefresh(EScenarioEvent id, VarList args)
	{
		m_eventRequestVersion++;
		m_isEventRequestPending = false;
	}

	private void OpenTravelPage()
	{
		switch (AzurWorld.scenarioManager.RuntimeData.ActivityID)
		{
		case 60002:
			UIManager.Open<PageScenarioTravel_Qiandai>();
			break;
		case 60001:
			UIManager.Open<PageScenarioTravel>();
			break;
		}
	}

	private void CloseTravelPage()
	{
		switch (AzurWorld.scenarioManager.RuntimeData.ActivityID)
		{
		case 60002:
			UIManager.Close<PageScenarioTravel_Qiandai>();
			break;
		case 60001:
			UIManager.Close<PageScenarioTravel>();
			break;
		}
	}

	private void OnTravelEventFinish(EScenarioEvent id, VarList args)
	{
		int num = args.GetInt(0);
		RuntimeData runtimeData = AzurWorld.scenarioManager.RuntimeData;
		if (runtimeData.LastEventID == num)
		{
			runtimeData.LastEventID = 0u;
			runtimeData.LastEventOptions = null;
			runtimeData.LastEventStep = -1;
			AzurWorld.scenarioManager.DispatchEvent(EScenarioEvent.CVDataChange);
		}
		m_isInEvent = false;
	}

	private void OnTravelEnd(EScenarioEvent id, VarList args)
	{
		requester.ReqGropupTravelEnd();
		AzurWorld.scenarioManager.RuntimeData.ResetLastEventData();
	}

	private void OnTravelEvent(EScenarioEvent id, VarList args)
	{
		int eventID = args.GetInt(0);
		int optionID = args.GetInt(1);
		int requestID = args.GetInt(2);
		if (m_isEventRequestPending)
		{
			(int, int) pendingEventRequest = m_pendingEventRequest;
			int num = eventID;
			int num2 = requestID;
			if (pendingEventRequest.Item1 != num || pendingEventRequest.Item2 != num2)
			{
				DispatchTravelEventResult(null, success: false, eventID, optionID, requestID);
			}
		}
		else if (eventID <= 0 || optionID < 0 || requestID <= 0)
		{
			DispatchTravelEventResult(null, success: false, eventID, optionID, requestID);
		}
		else
		{
			int activityID = AzurWorld.scenarioManager.RuntimeData.ActivityID;
			int requestVersion = ++m_eventRequestVersion;
			m_pendingEventRequest = (eventID: eventID, requestID: requestID);
			m_isEventRequestPending = true;
			requester.ActivityGrowUpEventSelectReq((uint)eventID, (uint)optionID, (int errorCode, object data) =>
			{
				OnScenarioEventRsp(errorCode, data, eventID, optionID, requestID, activityID, requestVersion);
			});
		}
	}

	private void OnTravelShopBuy(EScenarioEvent id, VarList args)
	{
		if (m_isInEvent)
		{
			AzurWorld.FlymsgManager.ShowNormalMsgByKey("Cul104001_pageScenarioTravel_cul104001_1078");
			return;
		}
		int goodId = args.GetInt(0);
		int shopPriceByGoodId = AzurWorld.scenarioManager.EffectExcuter.GetShopPriceByGoodId(goodId);
		if (shopPriceByGoodId > 0 && AzurWorld.scenarioManager.RuntimeData.Currency < shopPriceByGoodId)
		{
			AzurWorld.FlymsgManager.ShowNormalMsgByKey("Cul_Scenario_pageScenarioShop_notEnoughCurrency");
		}
		else
		{
			AzurWorld.scenarioManager.Requester.ActivityGrowUpShopBuyReq((uint)goodId);
		}
	}

	private void OnScenarioEventRsp(int errorCode, object data, int eventID, int optionID, int requestID, int activityID, int requestVersion)
	{
		if (requestVersion == m_eventRequestVersion)
		{
			m_isEventRequestPending = false;
			SCActivityGrowUpEventSelectRsp sCActivityGrowUpEventSelectRsp = data as SCActivityGrowUpEventSelectRsp;
			bool flag = errorCode == 0 && sCActivityGrowUpEventSelectRsp != null && sCActivityGrowUpEventSelectRsp.activityId == activityID && activityID == AzurWorld.scenarioManager.RuntimeData.ActivityID && sCActivityGrowUpEventSelectRsp.eventId == eventID && sCActivityGrowUpEventSelectRsp.optionalId == optionID;
			if (flag)
			{
				m_isInEvent = true;
			}
			DispatchTravelEventResult(sCActivityGrowUpEventSelectRsp, flag, eventID, optionID, requestID);
		}
	}

	private void DispatchTravelEventResult(SCActivityGrowUpEventSelectRsp rsp, bool success, int eventID, int optionID, int requestID)
	{
		AzurWorld.scenarioManager.DispatchEvent(EScenarioEvent.CVTravelEvent, VarList.Get().AddObject(rsp).AddBool(success)
			.AddInt(eventID)
			.AddInt(optionID)
			.AddInt(requestID));
	}
}
