using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GamePlay;
using NetProtocol.POD;

namespace NetProtocol.Server;

public interface SNetSoul : INetServerModule
{
	public class NotifySoulActive : MessageNotify
	{
		private SoulPOD soulPOD;

		public NotifySoulActive(SoulPOD soulPOD)
		{
			this.soulPOD = soulPOD;
		}

		public override int GetMessageId()
		{
			return 2802;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 2802;
			sendPackage.StartWrite();
			sendPackage.OutputStream.Write_pod(soulPOD);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Soul.SC_notifySoulActive { ");
			stringBuilder.Append("soulPOD=");
			stringBuilder.Append(soulPOD);
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class NotifySoulFavorChange : MessageNotify
	{
		private int soulCid;

		private int favor;

		private int favorLevel;

		private int favorMaxLv;

		public NotifySoulFavorChange(int soulCid, int favor, int favorLevel, int favorMaxLv)
		{
			this.soulCid = soulCid;
			this.favor = favor;
			this.favorLevel = favorLevel;
			this.favorMaxLv = favorMaxLv;
		}

		public override int GetMessageId()
		{
			return 2803;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 2803;
			sendPackage.StartWrite();
			SOutputStream outputStream = sendPackage.OutputStream;
			outputStream.Write_int(soulCid);
			outputStream.Write_int(favor);
			outputStream.Write_int(favorLevel);
			outputStream.Write_int(favorMaxLv);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Soul.SC_notifySoulFavorChange { ");
			stringBuilder.Append("soulCid=");
			stringBuilder.Append(soulCid);
			stringBuilder.Append(", favor=");
			stringBuilder.Append(favor);
			stringBuilder.Append(", favorLevel=");
			stringBuilder.Append(favorLevel);
			stringBuilder.Append(", favorMaxLv=");
			stringBuilder.Append(favorMaxLv);
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class SetSoulBackgroundResult : MessageResult
	{
		public SetSoulBackgroundResult(Task<SetSoulBackgroundResult> future)
			: base(future)
		{
		}

		public SetSoulBackgroundResult(int code)
			: base(code)
		{
		}

		public new SetSoulBackgroundResult SetDelayCall(Action delayCall)
		{
			base.SetDelayCall(delayCall);
			return this;
		}

		public override MessageResult GetFutureResult(Task task)
		{
			return ((Task<SetSoulBackgroundResult>)task).Result;
		}

		public override int GetMessageId()
		{
			return 2805;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 2805;
			sendPackage.StartWrite();
			sendPackage.OutputStream.Write_int(code);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Soul.SC_setSoulBackgroundResult { ");
			stringBuilder.Append("code=");
			stringBuilder.Append(code);
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class GiveGiftResult : MessageResult
	{
		private bool spAddition;

		private int addFavor;

		public GiveGiftResult(Task<GiveGiftResult> future)
			: base(future)
		{
		}

		public GiveGiftResult(int code)
			: base(code)
		{
		}

		public new GiveGiftResult SetDelayCall(Action delayCall)
		{
			base.SetDelayCall(delayCall);
			return this;
		}

		internal GiveGiftResult(int code, bool spAddition, int addFavor)
		{
			base.code = code;
			this.spAddition = spAddition;
			this.addFavor = addFavor;
		}

		public override MessageResult GetFutureResult(Task task)
		{
			return ((Task<GiveGiftResult>)task).Result;
		}

		public override int GetMessageId()
		{
			return 2807;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 2807;
			sendPackage.StartWrite();
			SOutputStream outputStream = sendPackage.OutputStream;
			outputStream.Write_int(code);
			outputStream.Write_boolean(spAddition);
			outputStream.Write_int(addFavor);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Soul.SC_giveGiftResult { ");
			stringBuilder.Append("code=");
			stringBuilder.Append(code);
			stringBuilder.Append(", spAddition=");
			stringBuilder.Append(spAddition);
			stringBuilder.Append(", addFavor=");
			stringBuilder.Append(addFavor);
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class ActiveMemoryResult : MessageResult
	{
		public ActiveMemoryResult(Task<ActiveMemoryResult> future)
			: base(future)
		{
		}

		public ActiveMemoryResult(int code)
			: base(code)
		{
		}

		public new ActiveMemoryResult SetDelayCall(Action delayCall)
		{
			base.SetDelayCall(delayCall);
			return this;
		}

		public override MessageResult GetFutureResult(Task task)
		{
			return ((Task<ActiveMemoryResult>)task).Result;
		}

		public override int GetMessageId()
		{
			return 2810;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 2810;
			sendPackage.StartWrite();
			sendPackage.OutputStream.Write_int(code);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Soul.SC_activeMemoryResult { ");
			stringBuilder.Append("code=");
			stringBuilder.Append(code);
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class GetMemoryRewardsResult : MessageResult
	{
		private List<ItemShowPOD> showRewards;

		public GetMemoryRewardsResult(Task<GetMemoryRewardsResult> future)
			: base(future)
		{
		}

		public GetMemoryRewardsResult(int code)
			: base(code)
		{
		}

		public new GetMemoryRewardsResult SetDelayCall(Action delayCall)
		{
			base.SetDelayCall(delayCall);
			return this;
		}

		internal GetMemoryRewardsResult(int code, List<ItemShowPOD> showRewards)
		{
			base.code = code;
			this.showRewards = ((showRewards == null) ? null : new List<ItemShowPOD>(showRewards));
		}

		public override MessageResult GetFutureResult(Task task)
		{
			return ((Task<GetMemoryRewardsResult>)task).Result;
		}

		public override int GetMessageId()
		{
			return 2811;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 2811;
			sendPackage.StartWrite();
			SOutputStream outputStream = sendPackage.OutputStream;
			outputStream.Write_int(code);
			outputStream.Write_list_pod(showRewards);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Soul.SC_getMemoryRewardsResult { ");
			stringBuilder.Append("code=");
			stringBuilder.Append(code);
			stringBuilder.Append(", showRewards=");
			stringBuilder.Append(ListExtensions.ToString(showRewards));
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class ActivePlotGroupResult : MessageResult
	{
		public ActivePlotGroupResult(Task<ActivePlotGroupResult> future)
			: base(future)
		{
		}

		public ActivePlotGroupResult(int code)
			: base(code)
		{
		}

		public new ActivePlotGroupResult SetDelayCall(Action delayCall)
		{
			base.SetDelayCall(delayCall);
			return this;
		}

		public override MessageResult GetFutureResult(Task task)
		{
			return ((Task<ActivePlotGroupResult>)task).Result;
		}

		public override int GetMessageId()
		{
			return 2815;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 2815;
			sendPackage.StartWrite();
			sendPackage.OutputStream.Write_int(code);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Soul.SC_activePlotGroupResult { ");
			stringBuilder.Append("code=");
			stringBuilder.Append(code);
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class AcceptPlotChapterQuestResult : MessageResult
	{
		public AcceptPlotChapterQuestResult(Task<AcceptPlotChapterQuestResult> future)
			: base(future)
		{
		}

		public AcceptPlotChapterQuestResult(int code)
			: base(code)
		{
		}

		public new AcceptPlotChapterQuestResult SetDelayCall(Action delayCall)
		{
			base.SetDelayCall(delayCall);
			return this;
		}

		public override MessageResult GetFutureResult(Task task)
		{
			return ((Task<AcceptPlotChapterQuestResult>)task).Result;
		}

		public override int GetMessageId()
		{
			return 2816;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 2816;
			sendPackage.StartWrite();
			sendPackage.OutputStream.Write_int(code);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Soul.SC_acceptPlotChapterQuestResult { ");
			stringBuilder.Append("code=");
			stringBuilder.Append(code);
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class CompletedPlotChapterResult : MessageResult
	{
		private List<ItemShowPOD> showRewards;

		public CompletedPlotChapterResult(Task<CompletedPlotChapterResult> future)
			: base(future)
		{
		}

		public CompletedPlotChapterResult(int code)
			: base(code)
		{
		}

		public new CompletedPlotChapterResult SetDelayCall(Action delayCall)
		{
			base.SetDelayCall(delayCall);
			return this;
		}

		internal CompletedPlotChapterResult(int code, List<ItemShowPOD> showRewards)
		{
			base.code = code;
			this.showRewards = ((showRewards == null) ? null : new List<ItemShowPOD>(showRewards));
		}

		public override MessageResult GetFutureResult(Task task)
		{
			return ((Task<CompletedPlotChapterResult>)task).Result;
		}

		public override int GetMessageId()
		{
			return 2817;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 2817;
			sendPackage.StartWrite();
			SOutputStream outputStream = sendPackage.OutputStream;
			outputStream.Write_int(code);
			outputStream.Write_list_pod(showRewards);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Soul.SC_completedPlotChapterResult { ");
			stringBuilder.Append("code=");
			stringBuilder.Append(code);
			stringBuilder.Append(", showRewards=");
			stringBuilder.Append(ListExtensions.ToString(showRewards));
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class DatingResult : MessageResult
	{
		private int datingCid;

		public DatingResult(Task<DatingResult> future)
			: base(future)
		{
		}

		public DatingResult(int code)
			: base(code)
		{
		}

		public new DatingResult SetDelayCall(Action delayCall)
		{
			base.SetDelayCall(delayCall);
			return this;
		}

		internal DatingResult(int code, int datingCid)
		{
			base.code = code;
			this.datingCid = datingCid;
		}

		public override MessageResult GetFutureResult(Task task)
		{
			return ((Task<DatingResult>)task).Result;
		}

		public override int GetMessageId()
		{
			return 2819;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 2819;
			sendPackage.StartWrite();
			SOutputStream outputStream = sendPackage.OutputStream;
			outputStream.Write_int(code);
			outputStream.Write_int(datingCid);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Soul.SC_datingResult { ");
			stringBuilder.Append("code=");
			stringBuilder.Append(code);
			stringBuilder.Append(", datingCid=");
			stringBuilder.Append(datingCid);
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	private class SetSoulBackgroundRequest : IReceiveMessage, IMessage
	{
		internal int cid;

		public void FromPackage(ReceivePackage package)
		{
			SInputStream inputStream = package.InputStream;
			cid = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
		}

		public int GetMessageId()
		{
			return 2804;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Soul.setSoulBackground");
			stringBuilder.Append(", cid=");
			stringBuilder.Append(cid);
			return stringBuilder.ToString();
		}
	}

	private class GiveGiftRequest : IReceiveMessage, IMessage
	{
		internal int soulCid;

		internal int giftCid;

		internal int count;

		public void FromPackage(ReceivePackage package)
		{
			SInputStream inputStream = package.InputStream;
			soulCid = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
			giftCid = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
			count = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
		}

		public int GetMessageId()
		{
			return 2806;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Soul.giveGift");
			stringBuilder.Append(", soulCid=");
			stringBuilder.Append(soulCid);
			stringBuilder.Append(", giftCid=");
			stringBuilder.Append(giftCid);
			stringBuilder.Append(", count=");
			stringBuilder.Append(count);
			return stringBuilder.ToString();
		}
	}

	private class ActiveMemoryRequest : IReceiveMessage, IMessage
	{
		internal int chapterCid;

		public void FromPackage(ReceivePackage package)
		{
			SInputStream inputStream = package.InputStream;
			chapterCid = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
		}

		public int GetMessageId()
		{
			return 2808;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Soul.activeMemory");
			stringBuilder.Append(", chapterCid=");
			stringBuilder.Append(chapterCid);
			return stringBuilder.ToString();
		}
	}

	private class GetMemoryRewardsRequest : IReceiveMessage, IMessage
	{
		internal int chapterCid;

		public void FromPackage(ReceivePackage package)
		{
			SInputStream inputStream = package.InputStream;
			chapterCid = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
		}

		public int GetMessageId()
		{
			return 2809;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Soul.getMemoryRewards");
			stringBuilder.Append(", chapterCid=");
			stringBuilder.Append(chapterCid);
			return stringBuilder.ToString();
		}
	}

	private class ActivePlotGroupRequest : IReceiveMessage, IMessage
	{
		internal int groupCid;

		public void FromPackage(ReceivePackage package)
		{
			SInputStream inputStream = package.InputStream;
			groupCid = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
		}

		public int GetMessageId()
		{
			return 2812;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Soul.activePlotGroup");
			stringBuilder.Append(", groupCid=");
			stringBuilder.Append(groupCid);
			return stringBuilder.ToString();
		}
	}

	private class AcceptPlotChapterQuestRequest : IReceiveMessage, IMessage
	{
		internal int plotCid;

		public void FromPackage(ReceivePackage package)
		{
			SInputStream inputStream = package.InputStream;
			plotCid = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
		}

		public int GetMessageId()
		{
			return 2813;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Soul.acceptPlotChapterQuest");
			stringBuilder.Append(", plotCid=");
			stringBuilder.Append(plotCid);
			return stringBuilder.ToString();
		}
	}

	private class CompletedPlotChapterRequest : IReceiveMessage, IMessage
	{
		internal int plotCid;

		public void FromPackage(ReceivePackage package)
		{
			SInputStream inputStream = package.InputStream;
			plotCid = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
		}

		public int GetMessageId()
		{
			return 2814;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Soul.completedPlotChapter");
			stringBuilder.Append(", plotCid=");
			stringBuilder.Append(plotCid);
			return stringBuilder.ToString();
		}
	}

	private class DatingRequest : IReceiveMessage, IMessage
	{
		internal int soulCid;

		internal int placeCid;

		public void FromPackage(ReceivePackage package)
		{
			SInputStream inputStream = package.InputStream;
			soulCid = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
			placeCid = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
		}

		public int GetMessageId()
		{
			return 2818;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Soul.dating");
			stringBuilder.Append(", soulCid=");
			stringBuilder.Append(soulCid);
			stringBuilder.Append(", placeCid=");
			stringBuilder.Append(placeCid);
			return stringBuilder.ToString();
		}
	}

	Dictionary<int, MessageHandler> INetServerModule.GetModuleFunction()
	{
		return new Dictionary<int, MessageHandler>
		{
			{
				2804,
				(ISession session, IReceiveMessage data) =>
				{
					SetSoulBackgroundRequest setSoulBackgroundRequest = (SetSoulBackgroundRequest)data;
					return CS_setSoulBackground(session, setSoulBackgroundRequest.cid);
				}
			},
			{
				2806,
				(ISession session, IReceiveMessage data) =>
				{
					GiveGiftRequest giveGiftRequest = (GiveGiftRequest)data;
					return CS_giveGift(session, giveGiftRequest.soulCid, giveGiftRequest.giftCid, giveGiftRequest.count);
				}
			},
			{
				2808,
				(ISession session, IReceiveMessage data) =>
				{
					ActiveMemoryRequest activeMemoryRequest = (ActiveMemoryRequest)data;
					return CS_activeMemory(session, activeMemoryRequest.chapterCid);
				}
			},
			{
				2809,
				(ISession session, IReceiveMessage data) =>
				{
					GetMemoryRewardsRequest getMemoryRewardsRequest = (GetMemoryRewardsRequest)data;
					return CS_getMemoryRewards(session, getMemoryRewardsRequest.chapterCid);
				}
			},
			{
				2812,
				(ISession session, IReceiveMessage data) =>
				{
					ActivePlotGroupRequest activePlotGroupRequest = (ActivePlotGroupRequest)data;
					return CS_activePlotGroup(session, activePlotGroupRequest.groupCid);
				}
			},
			{
				2813,
				(ISession session, IReceiveMessage data) =>
				{
					AcceptPlotChapterQuestRequest acceptPlotChapterQuestRequest = (AcceptPlotChapterQuestRequest)data;
					return CS_acceptPlotChapterQuest(session, acceptPlotChapterQuestRequest.plotCid);
				}
			},
			{
				2814,
				(ISession session, IReceiveMessage data) =>
				{
					CompletedPlotChapterRequest completedPlotChapterRequest = (CompletedPlotChapterRequest)data;
					return CS_completedPlotChapter(session, completedPlotChapterRequest.plotCid);
				}
			},
			{
				2818,
				(ISession session, IReceiveMessage data) =>
				{
					DatingRequest datingRequest = (DatingRequest)data;
					return CS_dating(session, datingRequest.soulCid, datingRequest.placeCid);
				}
			}
		};
	}

	Dictionary<int, Func<IReceiveMessage>> INetServerModule.GetModuleRequest()
	{
		return new Dictionary<int, Func<IReceiveMessage>>
		{
			{
				2804,
				() => new SetSoulBackgroundRequest()
			},
			{
				2806,
				() => new GiveGiftRequest()
			},
			{
				2808,
				() => new ActiveMemoryRequest()
			},
			{
				2809,
				() => new GetMemoryRewardsRequest()
			},
			{
				2812,
				() => new ActivePlotGroupRequest()
			},
			{
				2813,
				() => new AcceptPlotChapterQuestRequest()
			},
			{
				2814,
				() => new CompletedPlotChapterRequest()
			},
			{
				2818,
				() => new DatingRequest()
			}
		};
	}

	protected SetSoulBackgroundResult CS_setSoulBackground(ISession session, int cid);

	protected GiveGiftResult CS_giveGift(ISession session, int soulCid, int giftCid, int count);

	protected ActiveMemoryResult CS_activeMemory(ISession session, int chapterCid);

	protected GetMemoryRewardsResult CS_getMemoryRewards(ISession session, int chapterCid);

	protected ActivePlotGroupResult CS_activePlotGroup(ISession session, int groupCid);

	protected AcceptPlotChapterQuestResult CS_acceptPlotChapterQuest(ISession session, int plotCid);

	protected CompletedPlotChapterResult CS_completedPlotChapter(ISession session, int plotCid);

	protected DatingResult CS_dating(ISession session, int soulCid, int placeCid);

	bool SC_notifySoulActive(ISession session, SoulPOD soulPOD)
	{
		return NetProtocolHelper.SendMessage(session, new NotifySoulActive(soulPOD));
	}

	void SC_notifySoulActive_Broadcast(List<ISession> sessions, SoulPOD soulPOD)
	{
		NetProtocolHelper.BroadcastMessage(sessions, new NotifySoulActive(soulPOD));
	}

	bool SC_notifySoulFavorChange(ISession session, int soulCid, int favor, int favorLevel, int favorMaxLv)
	{
		return NetProtocolHelper.SendMessage(session, new NotifySoulFavorChange(soulCid, favor, favorLevel, favorMaxLv));
	}

	void SC_notifySoulFavorChange_Broadcast(List<ISession> sessions, int soulCid, int favor, int favorLevel, int favorMaxLv)
	{
		NetProtocolHelper.BroadcastMessage(sessions, new NotifySoulFavorChange(soulCid, favor, favorLevel, favorMaxLv));
	}

	SetSoulBackgroundResult SC_setSoulBackgroundResult(Task<SetSoulBackgroundResult> future)
	{
		return new SetSoulBackgroundResult(future);
	}

	SetSoulBackgroundResult SC_setSoulBackgroundResult(int code)
	{
		return new SetSoulBackgroundResult(code);
	}

	GiveGiftResult SC_giveGiftResult(Task<GiveGiftResult> future)
	{
		return new GiveGiftResult(future);
	}

	GiveGiftResult SC_giveGiftResult(int code, bool spAddition, int addFavor)
	{
		return new GiveGiftResult(code, spAddition, addFavor);
	}

	GiveGiftResult SC_giveGiftResult(int code)
	{
		return new GiveGiftResult(code);
	}

	ActiveMemoryResult SC_activeMemoryResult(Task<ActiveMemoryResult> future)
	{
		return new ActiveMemoryResult(future);
	}

	ActiveMemoryResult SC_activeMemoryResult(int code)
	{
		return new ActiveMemoryResult(code);
	}

	GetMemoryRewardsResult SC_getMemoryRewardsResult(Task<GetMemoryRewardsResult> future)
	{
		return new GetMemoryRewardsResult(future);
	}

	GetMemoryRewardsResult SC_getMemoryRewardsResult(int code, List<ItemShowPOD> showRewards)
	{
		return new GetMemoryRewardsResult(code, showRewards);
	}

	GetMemoryRewardsResult SC_getMemoryRewardsResult(int code)
	{
		return new GetMemoryRewardsResult(code);
	}

	ActivePlotGroupResult SC_activePlotGroupResult(Task<ActivePlotGroupResult> future)
	{
		return new ActivePlotGroupResult(future);
	}

	ActivePlotGroupResult SC_activePlotGroupResult(int code)
	{
		return new ActivePlotGroupResult(code);
	}

	AcceptPlotChapterQuestResult SC_acceptPlotChapterQuestResult(Task<AcceptPlotChapterQuestResult> future)
	{
		return new AcceptPlotChapterQuestResult(future);
	}

	AcceptPlotChapterQuestResult SC_acceptPlotChapterQuestResult(int code)
	{
		return new AcceptPlotChapterQuestResult(code);
	}

	CompletedPlotChapterResult SC_completedPlotChapterResult(Task<CompletedPlotChapterResult> future)
	{
		return new CompletedPlotChapterResult(future);
	}

	CompletedPlotChapterResult SC_completedPlotChapterResult(int code, List<ItemShowPOD> showRewards)
	{
		return new CompletedPlotChapterResult(code, showRewards);
	}

	CompletedPlotChapterResult SC_completedPlotChapterResult(int code)
	{
		return new CompletedPlotChapterResult(code);
	}

	DatingResult SC_datingResult(Task<DatingResult> future)
	{
		return new DatingResult(future);
	}

	DatingResult SC_datingResult(int code, int datingCid)
	{
		return new DatingResult(code, datingCid);
	}

	DatingResult SC_datingResult(int code)
	{
		return new DatingResult(code);
	}
}
