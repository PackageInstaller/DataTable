using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using Framework.Signal;
using GameLogic.Data;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Model;
using GameLogic.UI;
using HttpProto;

namespace GameLogic.Controller;

public class Ctrl_Abyss : UIController<AbyssModel>
{
	protected override void SubscribeSignal()
	{
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_AbyssClearScore_Clear>(RequestData);
	}

	protected override void UnsubscribeSignal()
	{
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_AbyssClearScore_Clear>(RequestData);
	}

	public void RequestData()
	{
		Model.Reset();
		FlushData_RefreshPanel();
		if (Singleton<AbyssManager>.Get().IsAbyssSeasonPrepare())
		{
			Singleton<AbyssManager>.Get().protoData_Abyss_getLastPhaseInfo((ProtoData_Abyss_phaseInfo rank, ProtoData_Abyss_phaseInfo total) =>
			{
				FlushData_RefreshTop(rank.top);
			});
		}
		else
		{
			Singleton<AbyssManager>.Get().protoData_Abyss_getPhaseInfo((ProtoData_Abyss_phaseInfo rank, ProtoData_Abyss_phaseInfo total) =>
			{
				FlushData_RefreshTop(rank.top);
			});
		}
	}

	public void RP_ShowView()
	{
		if (Model.SeasonInfo != null)
		{
			GameData_AbyssRank data = Singleton<DataHub>.Get().GetData<GameData_AbyssRank>(Model.SeasonInfo.rank);
			if (data != null)
			{
				MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UIPop_AbyssGroupInfo });
				Singleton<SignalManager>.Get().Find<Signal_Flush_AbyssGroupInfo_RefreshPanel>()?.Invoke(Model.AbyssGroupPlayers, data);
			}
		}
	}

	public void RP_ShowTopTank()
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_AbyssTopRank });
	}

	public void RP_RequestAreaRankData()
	{
		if (Singleton<AbyssManager>.Get().IsAbyssSeasonPrepare())
		{
			Singleton<AbyssManager>.Get().protoData_Abyss_getLastPhaseInfo((ProtoData_Abyss_phaseInfo rank, ProtoData_Abyss_phaseInfo total) =>
			{
				if (rank.list.Length != 0)
				{
					FlushData_RefreshTopRank(rank, total: false);
					FlushData_RefreshTop3(rank);
				}
				else
				{
					List<ProtoData_Abyss_groupPlayerInfo> playerDataList = new List<ProtoData_Abyss_groupPlayerInfo>();
					ProtoData_Abyss_groupPlayerInfo selfData = new ProtoData_Abyss_groupPlayerInfo
					{
						user_name = Singleton<PlayerManager>.Get().Master.Name,
						user_code = Singleton<PlayerManager>.Get().Master.Code,
						portrait_0 = Singleton<PlayerManager>.Get().Master.Portrait_headId,
						abyss_score = 0
					};
					Singleton<SignalManager>.Get().Find<Signal_Flush_AbyssTopRank_RefreshPanel>()?.Invoke(playerDataList);
					Singleton<SignalManager>.Get().Find<Signal_Flush_AbyssTopRank_RefreshSelf>()?.Invoke(selfData, isInTop: false, -1);
				}
			});
			Singleton<SignalManager>.Get().Find<Signal_Flush_AbyssTopRank_ShowLast>()?.Invoke(isLast: true);
		}
		else
		{
			Singleton<AbyssManager>.Get().protoData_Abyss_getPhaseInfo((ProtoData_Abyss_phaseInfo rank, ProtoData_Abyss_phaseInfo total) =>
			{
				FlushData_RefreshTopRank(rank, total: false);
				FlushData_RefreshTop3(rank);
			});
			Singleton<SignalManager>.Get().Find<Signal_Flush_AbyssTopRank_ShowLast>()?.Invoke(isLast: false);
		}
	}

	public void RP_RequestTotalRankData()
	{
		if (Singleton<AbyssManager>.Get().IsAbyssSeasonPrepare())
		{
			Singleton<AbyssManager>.Get().protoData_Abyss_getLastPhaseInfo((ProtoData_Abyss_phaseInfo rank, ProtoData_Abyss_phaseInfo total) =>
			{
				if (total.list.Length != 0)
				{
					FlushData_RefreshTopRank(total, total: true);
					FlushData_RefreshTop3(total);
				}
				else
				{
					List<ProtoData_Abyss_groupPlayerInfo> playerDataList = new List<ProtoData_Abyss_groupPlayerInfo>();
					ProtoData_Abyss_groupPlayerInfo selfData = new ProtoData_Abyss_groupPlayerInfo
					{
						user_name = Singleton<PlayerManager>.Get().Master.Name,
						user_code = Singleton<PlayerManager>.Get().Master.Code,
						portrait_0 = Singleton<PlayerManager>.Get().Master.Portrait_headId,
						abyss_score = 0
					};
					Singleton<SignalManager>.Get().Find<Signal_Flush_AbyssTopRank_RefreshPanel>()?.Invoke(playerDataList);
					Singleton<SignalManager>.Get().Find<Signal_Flush_AbyssTopRank_RefreshSelf>()?.Invoke(selfData, isInTop: false, -1);
				}
			});
			Singleton<SignalManager>.Get().Find<Signal_Flush_AbyssTopRank_ShowLast>()?.Invoke(isLast: true);
		}
		else
		{
			Singleton<AbyssManager>.Get().protoData_Abyss_getPhaseInfo((ProtoData_Abyss_phaseInfo rank, ProtoData_Abyss_phaseInfo total) =>
			{
				FlushData_RefreshTopRank(total, total: true);
				FlushData_RefreshTop3(total);
			});
			Singleton<SignalManager>.Get().Find<Signal_Flush_AbyssTopRank_ShowLast>()?.Invoke(isLast: false);
		}
	}

	private void FlushData_RefreshTop(int top)
	{
		Singleton<SignalManager>.Get().Find<Signal_Flush_Abyss_RefreshTop>()?.Invoke(top);
	}

	private void FlushData_RefreshTopRank(ProtoData_Abyss_phaseInfo Data, bool total)
	{
		List<ProtoData_Abyss_groupPlayerInfo> list = new List<ProtoData_Abyss_groupPlayerInfo>();
		if (Data != null)
		{
			for (int i = 3; i < Data.list.Length; i++)
			{
				list.Add(Data.list[i]);
			}
		}
		bool flag = false;
		int top = Data.top;
		ProtoData_Abyss_groupPlayerInfo protoData_Abyss_groupPlayerInfo = new ProtoData_Abyss_groupPlayerInfo();
		for (int j = 0; j < list.Count; j++)
		{
			if (list.get_Item(j).user_id == Singleton<PlayerManager>.Get().Master.UserID)
			{
				flag = true;
				protoData_Abyss_groupPlayerInfo = list.get_Item(j);
				break;
			}
		}
		if (!flag)
		{
			protoData_Abyss_groupPlayerInfo.user_name = Singleton<PlayerManager>.Get().Master.Name;
			protoData_Abyss_groupPlayerInfo.user_code = Singleton<PlayerManager>.Get().Master.Code;
			protoData_Abyss_groupPlayerInfo.portrait_0 = Singleton<PlayerManager>.Get().Master.Portrait_headId;
			if (Model.SeasonInfo != null)
			{
				if (total)
				{
					protoData_Abyss_groupPlayerInfo.abyss_score = Model.SeasonInfo.score;
				}
				else
				{
					protoData_Abyss_groupPlayerInfo.abyss_score = Singleton<AbyssManager>.Get().GetAbyssRankScore(Model.SeasonInfo.rank);
				}
			}
			else
			{
				protoData_Abyss_groupPlayerInfo.abyss_score = 0;
			}
		}
		Singleton<SignalManager>.Get().Find<Signal_Flush_AbyssTopRank_RefreshPanel>()?.Invoke(list);
		Singleton<SignalManager>.Get().Find<Signal_Flush_AbyssTopRank_RefreshSelf>()?.Invoke(protoData_Abyss_groupPlayerInfo, flag, top);
	}

	private void FlushData_RefreshPanel()
	{
		Singleton<SignalManager>.Get().Find<Signal_Flush_Abyss_RefreshPanel>()?.Invoke(Model.SeasonInfo, Model.AbyssGroupPlayers, Model.GetMyGroupRank());
	}

	private void FlushData_RefreshTop3(ProtoData_Abyss_phaseInfo Data)
	{
		List<ProtoData_Abyss_groupPlayerInfo> list = new List<ProtoData_Abyss_groupPlayerInfo>();
		if (Data != null)
		{
			for (int i = 0; i < Data.list.Length && i < 3; i++)
			{
				list.Add(Data.list[i]);
			}
		}
		Singleton<SignalManager>.Get().Find<Signal_Flush_AbyssTopRank_RefreshTop>()?.Invoke(list);
	}
}
