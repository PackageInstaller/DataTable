using System;
using Framework.Data;
using Framework.Helper;
using Framework.Signal;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.OnlineModule;
using GameLogic.GameModules.PlayerModule;
using HttpProto;

namespace GameLogic.Model;

public class BountyEventModel : IDataModel
{
	private ProtoData_BountyEvent_Info protoData_BountyEvent_Info;

	public ProtoData_BountyEvent ProtoData_BountyEvent { get; private set; }

	public void Reset()
	{
	}

	public void Dispose()
	{
	}

	public void Proto_BountyEvent_Info(Action finishAction)
	{
		string url = HttpProto.Proto_BountyEvent_Info.GetUrl();
		Singleton<GameOnlineManager>.Get().ApiRequest(url, (Proto_BountyEvent_Info proto, string errorOrText) =>
		{
			if (proto != null && proto.RESULT == 1 && proto.DATA != null)
			{
				protoData_BountyEvent_Info = proto.DATA;
				finishAction?.Invoke();
				Singleton<SignalManager>.Get()?.Find<RedUpdate_BountyEvent_TimesRed>()?.Invoke();
			}
			else
			{
				Debug.LogError("Response error: " + errorOrText);
			}
		});
	}

	public void Proto_BountyEvent_Roll(int pos, Action finishAction)
	{
		string url = HttpProto.Proto_BountyEvent_Roll.GetUrl();
		Singleton<GameOnlineManager>.Get().ApiRequest(url, (Proto_BountyEvent_Roll proto, string errorOrText) =>
		{
			if (proto != null && proto.RESULT == 1 && proto.DATA != null)
			{
				if (protoData_BountyEvent_Info != null && protoData_BountyEvent_Info.list != null)
				{
					for (int i = 0; i < protoData_BountyEvent_Info.list.Length; i++)
					{
						if (protoData_BountyEvent_Info.list[i].pos == pos)
						{
							protoData_BountyEvent_Info.list[i] = proto.DATA.info;
							break;
						}
					}
				}
				protoData_BountyEvent_Info.rollCount = proto.DATA.rollCount;
				finishAction?.Invoke();
			}
			else
			{
				Debug.LogError("Response error: " + errorOrText);
			}
		}, pos);
	}

	public ProtoData_BountyEvent[] GetBountyEvents()
	{
		if (protoData_BountyEvent_Info != null)
		{
			return protoData_BountyEvent_Info.list;
		}
		return null;
	}

	public int GetBountyRefreshTimes()
	{
		if (protoData_BountyEvent_Info != null)
		{
			return protoData_BountyEvent_Info.rollCount;
		}
		return 0;
	}

	public int GetBountyDailyChallengeTimes()
	{
		if (protoData_BountyEvent_Info != null)
		{
			return protoData_BountyEvent_Info.postCount_1;
		}
		return 0;
	}

	public int GetBountySuitChallengeTimes()
	{
		if (protoData_BountyEvent_Info != null)
		{
			return protoData_BountyEvent_Info.postCount_2;
		}
		return 0;
	}

	public void UpdateBountyEventTimes(ProtoData_BountyEvent bountyEvent, int dailyTimes, int suitTimes)
	{
		if (bountyEvent == null)
		{
			return;
		}
		GameData_WantedDungeon data = Singleton<DataHub>.Get().GetData<GameData_WantedDungeon>(bountyEvent.wantedId);
		if (data != null)
		{
			if (protoData_BountyEvent_Info != null && data.OutputType != 5)
			{
				protoData_BountyEvent_Info.postCount_1 = dailyTimes;
			}
			if (protoData_BountyEvent_Info != null && data.OutputType == 5)
			{
				protoData_BountyEvent_Info.postCount_2 = suitTimes;
			}
		}
	}

	public void SetCurrentBountyEvent(ProtoData_BountyEvent bountyEvent)
	{
		ProtoData_BountyEvent = bountyEvent;
	}
}
