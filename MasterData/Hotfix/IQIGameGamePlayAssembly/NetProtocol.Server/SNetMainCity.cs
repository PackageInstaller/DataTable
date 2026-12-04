using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GamePlay;
using NetProtocol.POD;

namespace NetProtocol.Server;

public interface SNetMainCity : INetServerModule
{
	public class NotifyWeather : MessageNotify
	{
		private int weatherCid;

		public NotifyWeather(int weatherCid)
		{
			this.weatherCid = weatherCid;
		}

		public override int GetMessageId()
		{
			return 2103;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 2103;
			sendPackage.StartWrite();
			sendPackage.OutputStream.Write_int(weatherCid);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("MainCity.SC_notifyWeather { ");
			stringBuilder.Append("weatherCid=");
			stringBuilder.Append(weatherCid);
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class NotifyNpcUpdate : MessageNotify
	{
		private int regionCid;

		private MainCityNpcPOD npcData;

		private int excutionId;

		public NotifyNpcUpdate(int regionCid, MainCityNpcPOD npcData, int excutionId)
		{
			this.regionCid = regionCid;
			this.npcData = npcData;
			this.excutionId = excutionId;
		}

		public override int GetMessageId()
		{
			return 2105;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 2105;
			sendPackage.StartWrite();
			SOutputStream outputStream = sendPackage.OutputStream;
			outputStream.Write_int(regionCid);
			outputStream.Write_pod(npcData);
			outputStream.Write_int(excutionId);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("MainCity.SC_notifyNpcUpdate { ");
			stringBuilder.Append("regionCid=");
			stringBuilder.Append(regionCid);
			stringBuilder.Append(", npcData=");
			stringBuilder.Append(npcData);
			stringBuilder.Append(", excutionId=");
			stringBuilder.Append(excutionId);
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class NotifyNpcDrop : MessageNotify
	{
		private int regionCid;

		private int npcId;

		private List<ItemShowPOD> awards;

		private int excutionId;

		public NotifyNpcDrop(int regionCid, int npcId, List<ItemShowPOD> awards, int excutionId)
		{
			this.regionCid = regionCid;
			this.npcId = npcId;
			this.awards = ((awards == null) ? null : new List<ItemShowPOD>(awards));
			this.excutionId = excutionId;
		}

		public override int GetMessageId()
		{
			return 2106;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 2106;
			sendPackage.StartWrite();
			SOutputStream outputStream = sendPackage.OutputStream;
			outputStream.Write_int(regionCid);
			outputStream.Write_int(npcId);
			outputStream.Write_list_pod(awards);
			outputStream.Write_int(excutionId);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("MainCity.SC_notifyNpcDrop { ");
			stringBuilder.Append("regionCid=");
			stringBuilder.Append(regionCid);
			stringBuilder.Append(", npcId=");
			stringBuilder.Append(npcId);
			stringBuilder.Append(", awards=");
			stringBuilder.Append(ListExtensions.ToString(awards));
			stringBuilder.Append(", excutionId=");
			stringBuilder.Append(excutionId);
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class NotifyExecution : MessageNotify
	{
		private int regionCid;

		private int triggerNpcId;

		private int excutionId;

		public NotifyExecution(int regionCid, int triggerNpcId, int excutionId)
		{
			this.regionCid = regionCid;
			this.triggerNpcId = triggerNpcId;
			this.excutionId = excutionId;
		}

		public override int GetMessageId()
		{
			return 2107;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 2107;
			sendPackage.StartWrite();
			SOutputStream outputStream = sendPackage.OutputStream;
			outputStream.Write_int(regionCid);
			outputStream.Write_int(triggerNpcId);
			outputStream.Write_int(excutionId);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("MainCity.SC_notifyExecution { ");
			stringBuilder.Append("regionCid=");
			stringBuilder.Append(regionCid);
			stringBuilder.Append(", triggerNpcId=");
			stringBuilder.Append(triggerNpcId);
			stringBuilder.Append(", excutionId=");
			stringBuilder.Append(excutionId);
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class UploadMainCityHourResult : MessageResult
	{
		public UploadMainCityHourResult(Task<UploadMainCityHourResult> future)
			: base(future)
		{
		}

		public UploadMainCityHourResult(int code)
			: base(code)
		{
		}

		public new UploadMainCityHourResult SetDelayCall(Action delayCall)
		{
			base.SetDelayCall(delayCall);
			return this;
		}

		public override MessageResult GetFutureResult(Task task)
		{
			return ((Task<UploadMainCityHourResult>)task).Result;
		}

		public override int GetMessageId()
		{
			return 2109;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 2109;
			sendPackage.StartWrite();
			sendPackage.OutputStream.Write_int(code);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("MainCity.SC_uploadMainCityHourResult { ");
			stringBuilder.Append("code=");
			stringBuilder.Append(code);
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	private class UploadPlayerPosRequest : IReceiveMessage, IMessage
	{
		internal int regionCid;

		internal float x;

		internal float y;

		internal float z;

		public void FromPackage(ReceivePackage package)
		{
			SInputStream inputStream = package.InputStream;
			regionCid = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
			x = (inputStream.HasRemaining() ? inputStream.Read_float() : 0f);
			y = (inputStream.HasRemaining() ? inputStream.Read_float() : 0f);
			z = (inputStream.HasRemaining() ? inputStream.Read_float() : 0f);
		}

		public int GetMessageId()
		{
			return 2102;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("MainCity.uploadPlayerPos");
			stringBuilder.Append(", regionCid=");
			stringBuilder.Append(regionCid);
			stringBuilder.Append(", x=");
			stringBuilder.Append(x);
			stringBuilder.Append(", y=");
			stringBuilder.Append(y);
			stringBuilder.Append(", z=");
			stringBuilder.Append(z);
			return stringBuilder.ToString();
		}
	}

	private class RequestExeServiceRequest : IReceiveMessage, IMessage
	{
		internal int npcId;

		internal int index;

		public void FromPackage(ReceivePackage package)
		{
			SInputStream inputStream = package.InputStream;
			npcId = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
			index = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
		}

		public int GetMessageId()
		{
			return 2104;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("MainCity.requestExeService");
			stringBuilder.Append(", npcId=");
			stringBuilder.Append(npcId);
			stringBuilder.Append(", index=");
			stringBuilder.Append(index);
			return stringBuilder.ToString();
		}
	}

	private class UploadMainCityHourRequest : IReceiveMessage, IMessage
	{
		internal int mainCityHour;

		public void FromPackage(ReceivePackage package)
		{
			SInputStream inputStream = package.InputStream;
			mainCityHour = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
		}

		public int GetMessageId()
		{
			return 2108;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("MainCity.uploadMainCityHour");
			stringBuilder.Append(", mainCityHour=");
			stringBuilder.Append(mainCityHour);
			return stringBuilder.ToString();
		}
	}

	Dictionary<int, MessageHandler> INetServerModule.GetModuleFunction()
	{
		return new Dictionary<int, MessageHandler>
		{
			{
				2102,
				(ISession session, IReceiveMessage data) =>
				{
					UploadPlayerPosRequest uploadPlayerPosRequest = (UploadPlayerPosRequest)data;
					CS_uploadPlayerPos(session, uploadPlayerPosRequest.regionCid, uploadPlayerPosRequest.x, uploadPlayerPosRequest.y, uploadPlayerPosRequest.z);
					return VoidMessageResult.Instance;
				}
			},
			{
				2104,
				(ISession session, IReceiveMessage data) =>
				{
					RequestExeServiceRequest requestExeServiceRequest = (RequestExeServiceRequest)data;
					CS_requestExeService(session, requestExeServiceRequest.npcId, requestExeServiceRequest.index);
					return VoidMessageResult.Instance;
				}
			},
			{
				2108,
				(ISession session, IReceiveMessage data) =>
				{
					UploadMainCityHourRequest uploadMainCityHourRequest = (UploadMainCityHourRequest)data;
					return CS_uploadMainCityHour(session, uploadMainCityHourRequest.mainCityHour);
				}
			}
		};
	}

	Dictionary<int, Func<IReceiveMessage>> INetServerModule.GetModuleRequest()
	{
		return new Dictionary<int, Func<IReceiveMessage>>
		{
			{
				2102,
				() => new UploadPlayerPosRequest()
			},
			{
				2104,
				() => new RequestExeServiceRequest()
			},
			{
				2108,
				() => new UploadMainCityHourRequest()
			}
		};
	}

	protected bool CS_uploadPlayerPos(ISession session, int regionCid, float x, float y, float z);

	protected bool CS_requestExeService(ISession session, int npcId, int index);

	protected UploadMainCityHourResult CS_uploadMainCityHour(ISession session, int mainCityHour);

	bool SC_notifyWeather(ISession session, int weatherCid)
	{
		return NetProtocolHelper.SendMessage(session, new NotifyWeather(weatherCid));
	}

	void SC_notifyWeather_Broadcast(List<ISession> sessions, int weatherCid)
	{
		NetProtocolHelper.BroadcastMessage(sessions, new NotifyWeather(weatherCid));
	}

	bool SC_notifyNpcUpdate(ISession session, int regionCid, MainCityNpcPOD npcData, int excutionId)
	{
		return NetProtocolHelper.SendMessage(session, new NotifyNpcUpdate(regionCid, npcData, excutionId));
	}

	void SC_notifyNpcUpdate_Broadcast(List<ISession> sessions, int regionCid, MainCityNpcPOD npcData, int excutionId)
	{
		NetProtocolHelper.BroadcastMessage(sessions, new NotifyNpcUpdate(regionCid, npcData, excutionId));
	}

	bool SC_notifyNpcDrop(ISession session, int regionCid, int npcId, List<ItemShowPOD> awards, int excutionId)
	{
		return NetProtocolHelper.SendMessage(session, new NotifyNpcDrop(regionCid, npcId, awards, excutionId));
	}

	void SC_notifyNpcDrop_Broadcast(List<ISession> sessions, int regionCid, int npcId, List<ItemShowPOD> awards, int excutionId)
	{
		NetProtocolHelper.BroadcastMessage(sessions, new NotifyNpcDrop(regionCid, npcId, awards, excutionId));
	}

	bool SC_notifyExecution(ISession session, int regionCid, int triggerNpcId, int excutionId)
	{
		return NetProtocolHelper.SendMessage(session, new NotifyExecution(regionCid, triggerNpcId, excutionId));
	}

	void SC_notifyExecution_Broadcast(List<ISession> sessions, int regionCid, int triggerNpcId, int excutionId)
	{
		NetProtocolHelper.BroadcastMessage(sessions, new NotifyExecution(regionCid, triggerNpcId, excutionId));
	}

	UploadMainCityHourResult SC_uploadMainCityHourResult(Task<UploadMainCityHourResult> future)
	{
		return new UploadMainCityHourResult(future);
	}

	UploadMainCityHourResult SC_uploadMainCityHourResult(int code)
	{
		return new UploadMainCityHourResult(code);
	}
}
