using System.Collections.Generic;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Newtonsoft.Json;
using Protocal.Cs;
using Protocal.ProtoID;

namespace Azur.Gameplay.PlayerModule;

public class AnniversaryManager : BasePlay<EHeroEvent>
{
	private HashSet<int> _recordPhotoHeros = new HashSet<int>();

	public void Req_AnnivReportStackPlay(uint unlimitScore = 0u)
	{
		CSAnnivStatReport cSAnnivStatReport = ProtoFactory.Get<CSAnnivStatReport>();
		AnnivClientEvent annivClientEvent = ProtoFactory.Get<AnnivClientEvent>();
		annivClientEvent.eventId = AnnivClientEventId.AnnivClientEventStackPlay;
		annivClientEvent.entityId = 0uL;
		annivClientEvent.value = 1L;
		cSAnnivStatReport.events.Add(annivClientEvent);
		if (unlimitScore != 0)
		{
			AnnivClientEvent annivClientEvent2 = ProtoFactory.Get<AnnivClientEvent>();
			annivClientEvent2.eventId = AnnivClientEventId.AnnivClientEventStackEndlessHighScore;
			annivClientEvent2.entityId = 0uL;
			annivClientEvent2.value = unlimitScore;
			cSAnnivStatReport.events.Add(annivClientEvent2);
		}
		NetManager.SendMessage(CSProtoIDType.CSProtoAnnivClientReport, cSAnnivStatReport);
	}

	public void Req_AnnivReportStackEscRestart()
	{
		CSAnnivStatReport cSAnnivStatReport = ProtoFactory.Get<CSAnnivStatReport>();
		AnnivClientEvent annivClientEvent = ProtoFactory.Get<AnnivClientEvent>();
		annivClientEvent.eventId = AnnivClientEventId.AnnivClientEventStackEscRestart;
		annivClientEvent.entityId = 0uL;
		annivClientEvent.value = 1L;
		cSAnnivStatReport.events.Add(annivClientEvent);
		NetManager.SendMessage(CSProtoIDType.CSProtoAnnivClientReport, cSAnnivStatReport);
	}

	public void Req_AnnivReportPhotoTake(int mapId, string location, List<int> heroIds)
	{
		CSAnnivStatReport cSAnnivStatReport = ProtoFactory.Get<CSAnnivStatReport>();
		AnnivClientEvent annivClientEvent = ProtoFactory.Get<AnnivClientEvent>();
		annivClientEvent.eventId = AnnivClientEventId.AnnivClientEventPhotoTake;
		annivClientEvent.entityId = 0uL;
		annivClientEvent.value = 1L;
		annivClientEvent.strValue = TimeUtility.GetTimeStringWithFormat(TimeUtility.NowServer);
		cSAnnivStatReport.events.Add(annivClientEvent);
		if (heroIds != null)
		{
			foreach (int heroId in heroIds)
			{
				if (heroId != 0 && !_recordPhotoHeros.Contains(heroId))
				{
					AnnivClientEvent annivClientEvent2 = ProtoFactory.Get<AnnivClientEvent>();
					annivClientEvent2.eventId = AnnivClientEventId.AnnivClientEventPhotoCharacterFirst;
					annivClientEvent2.entityId = (ulong)heroId;
					Dictionary<string, string> value = new Dictionary<string, string>
					{
						["mapId"] = mapId.ToString(),
						["location"] = location,
						["heroId"] = heroId.ToString(),
						["date"] = annivClientEvent.strValue
					};
					annivClientEvent2.strValue = JsonConvert.SerializeObject(value);
					cSAnnivStatReport.events.Add(annivClientEvent2);
					_recordPhotoHeros.Add(heroId);
				}
			}
		}
		NetManager.SendMessage(CSProtoIDType.CSProtoAnnivClientReport, cSAnnivStatReport);
	}

	public void Req_AnnivReportNpcDialog(int entityId, AnnivStatNpcDialogType type, string name)
	{
		CSAnnivStatReport cSAnnivStatReport = ProtoFactory.Get<CSAnnivStatReport>();
		AnnivClientEvent annivClientEvent = ProtoFactory.Get<AnnivClientEvent>();
		annivClientEvent.eventId = AnnivClientEventId.AnnivClientEventNpcDialog;
		annivClientEvent.entityId = 0uL;
		Dictionary<string, string> value = new Dictionary<string, string>
		{
			["entityId"] = entityId.ToString(),
			["type"] = type.ToString(),
			["name"] = name
		};
		annivClientEvent.strValue = JsonConvert.SerializeObject(value);
		cSAnnivStatReport.events.Add(annivClientEvent);
		NetManager.SendMessage(CSProtoIDType.CSProtoAnnivClientReport, cSAnnivStatReport);
	}

	public void Req_AnnivReportDormInteract(int heroId, int furnitureId = 0)
	{
		CSAnnivStatReport cSAnnivStatReport = ProtoFactory.Get<CSAnnivStatReport>();
		AnnivClientEvent annivClientEvent = ProtoFactory.Get<AnnivClientEvent>();
		annivClientEvent.eventId = AnnivClientEventId.AnnivClientEventDormInteract;
		annivClientEvent.entityId = 0uL;
		if (TDBaseTable<TDHeroTable, TDHero, int>.GetData(heroId) == null)
		{
			MJLog.LogError("Req_AnnivReportDormInteract上报heroId有误，heroId: {0}", heroId, ELogModule.Home);
			return;
		}
		string value = TDBaseTable<TDHeroTable, TDHero, int>.GetData(heroId).name.value;
		string value2 = "";
		if (furnitureId > 0)
		{
			TDHomeDormFurniture data = TDBaseTable<TDHomeDormFurnitureTable, TDHomeDormFurniture, int>.GetData(furnitureId);
			if (data == null)
			{
				MJLog.LogError("Req_AnnivReportDormInteract上报furnitureId有误，furnitureId: {0}", furnitureId, ELogModule.Home);
				return;
			}
			value2 = data.name.value;
		}
		Dictionary<string, string> value3 = new Dictionary<string, string>
		{
			["heroId"] = heroId.ToString(),
			["heroName"] = value,
			["furnitureId"] = furnitureId.ToString(),
			["furnitureName"] = value2,
			["date"] = TimeUtility.GetTimeStringWithFormat(TimeUtility.NowServer)
		};
		annivClientEvent.strValue = JsonConvert.SerializeObject(value3);
		cSAnnivStatReport.events.Add(annivClientEvent);
		NetManager.SendMessage(CSProtoIDType.CSProtoAnnivClientReport, cSAnnivStatReport);
	}

	public void Req_AnnivReportSocialAction(int actionId)
	{
		CSAnnivStatReport cSAnnivStatReport = ProtoFactory.Get<CSAnnivStatReport>();
		AnnivClientEvent annivClientEvent = ProtoFactory.Get<AnnivClientEvent>();
		annivClientEvent.eventId = AnnivClientEventId.AnnivClientEventSocialAction;
		annivClientEvent.entityId = (ulong)actionId;
		annivClientEvent.value = 1L;
		cSAnnivStatReport.events.Add(annivClientEvent);
		NetManager.SendMessage(CSProtoIDType.CSProtoAnnivClientReport, cSAnnivStatReport);
	}
}
