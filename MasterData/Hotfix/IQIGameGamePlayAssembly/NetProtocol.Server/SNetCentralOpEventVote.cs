using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GamePlay;
using NetProtocol.POD;

namespace NetProtocol.Server;

public interface SNetCentralOpEventVote : INetServerModule
{
	public class GetVoteInfoResult : MessageResult
	{
		private CentralVoteDataPOD centralVoteDataPOD;

		public GetVoteInfoResult(Task<GetVoteInfoResult> future)
			: base(future)
		{
		}

		public GetVoteInfoResult(int code)
			: base(code)
		{
		}

		public new GetVoteInfoResult SetDelayCall(Action delayCall)
		{
			base.SetDelayCall(delayCall);
			return this;
		}

		internal GetVoteInfoResult(int code, CentralVoteDataPOD centralVoteDataPOD)
		{
			base.code = code;
			this.centralVoteDataPOD = centralVoteDataPOD;
		}

		public override MessageResult GetFutureResult(Task task)
		{
			return ((Task<GetVoteInfoResult>)task).Result;
		}

		public override int GetMessageId()
		{
			return 100303;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 100303;
			sendPackage.StartWrite();
			SOutputStream outputStream = sendPackage.OutputStream;
			outputStream.Write_int(code);
			outputStream.Write_pod(centralVoteDataPOD);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("CentralOpEventVote.SC_getVoteInfoResult { ");
			stringBuilder.Append("code=");
			stringBuilder.Append(code);
			stringBuilder.Append(", centralVoteDataPOD=");
			stringBuilder.Append(centralVoteDataPOD);
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	private class GetVoteInfoRequest : IReceiveMessage, IMessage
	{
		internal int eventId;

		public void FromPackage(ReceivePackage package)
		{
			SInputStream inputStream = package.InputStream;
			eventId = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
		}

		public int GetMessageId()
		{
			return 100302;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("CentralOpEventVote.getVoteInfo");
			stringBuilder.Append(", eventId=");
			stringBuilder.Append(eventId);
			return stringBuilder.ToString();
		}
	}

	Dictionary<int, MessageHandler> INetServerModule.GetModuleFunction()
	{
		return new Dictionary<int, MessageHandler> { 
		{
			100302,
			(ISession session, IReceiveMessage data) =>
			{
				GetVoteInfoRequest getVoteInfoRequest = (GetVoteInfoRequest)data;
				return CS_getVoteInfo(session, getVoteInfoRequest.eventId);
			}
		} };
	}

	Dictionary<int, Func<IReceiveMessage>> INetServerModule.GetModuleRequest()
	{
		return new Dictionary<int, Func<IReceiveMessage>> { 
		{
			100302,
			() => new GetVoteInfoRequest()
		} };
	}

	protected GetVoteInfoResult CS_getVoteInfo(ISession session, int eventId);

	GetVoteInfoResult SC_getVoteInfoResult(Task<GetVoteInfoResult> future)
	{
		return new GetVoteInfoResult(future);
	}

	GetVoteInfoResult SC_getVoteInfoResult(int code, CentralVoteDataPOD centralVoteDataPOD)
	{
		return new GetVoteInfoResult(code, centralVoteDataPOD);
	}

	GetVoteInfoResult SC_getVoteInfoResult(int code)
	{
		return new GetVoteInfoResult(code);
	}
}
