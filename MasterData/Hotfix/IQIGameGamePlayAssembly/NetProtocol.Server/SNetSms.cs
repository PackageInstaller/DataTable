using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GamePlay;
using NetProtocol.POD;

namespace NetProtocol.Server;

public interface SNetSms : INetServerModule
{
	public class ActiveSMSResult : MessageResult
	{
		private SMSPOD smsPOD;

		public ActiveSMSResult(Task<ActiveSMSResult> future)
			: base(future)
		{
		}

		public ActiveSMSResult(int code)
			: base(code)
		{
		}

		public new ActiveSMSResult SetDelayCall(Action delayCall)
		{
			base.SetDelayCall(delayCall);
			return this;
		}

		internal ActiveSMSResult(int code, SMSPOD smsPOD)
		{
			base.code = code;
			this.smsPOD = smsPOD;
		}

		public override MessageResult GetFutureResult(Task task)
		{
			return ((Task<ActiveSMSResult>)task).Result;
		}

		public override int GetMessageId()
		{
			return 4007;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 4007;
			sendPackage.StartWrite();
			SOutputStream outputStream = sendPackage.OutputStream;
			outputStream.Write_int(code);
			outputStream.Write_pod(smsPOD);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Sms.SC_activeSMSResult { ");
			stringBuilder.Append("code=");
			stringBuilder.Append(code);
			stringBuilder.Append(", smsPOD=");
			stringBuilder.Append(smsPOD);
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class ReadResult : MessageResult
	{
		public ReadResult(Task<ReadResult> future)
			: base(future)
		{
		}

		public ReadResult(int code)
			: base(code)
		{
		}

		public new ReadResult SetDelayCall(Action delayCall)
		{
			base.SetDelayCall(delayCall);
			return this;
		}

		public override MessageResult GetFutureResult(Task task)
		{
			return ((Task<ReadResult>)task).Result;
		}

		public override int GetMessageId()
		{
			return 4008;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 4008;
			sendPackage.StartWrite();
			sendPackage.OutputStream.Write_int(code);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Sms.SC_readResult { ");
			stringBuilder.Append("code=");
			stringBuilder.Append(code);
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class SendResult : MessageResult
	{
		public SendResult(Task<SendResult> future)
			: base(future)
		{
		}

		public SendResult(int code)
			: base(code)
		{
		}

		public new SendResult SetDelayCall(Action delayCall)
		{
			base.SetDelayCall(delayCall);
			return this;
		}

		public override MessageResult GetFutureResult(Task task)
		{
			return ((Task<SendResult>)task).Result;
		}

		public override int GetMessageId()
		{
			return 4009;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 4009;
			sendPackage.StartWrite();
			sendPackage.OutputStream.Write_int(code);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Sms.SC_sendResult { ");
			stringBuilder.Append("code=");
			stringBuilder.Append(code);
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class CompleteResult : MessageResult
	{
		private List<ItemShowPOD> showItems;

		public CompleteResult(Task<CompleteResult> future)
			: base(future)
		{
		}

		public CompleteResult(int code)
			: base(code)
		{
		}

		public new CompleteResult SetDelayCall(Action delayCall)
		{
			base.SetDelayCall(delayCall);
			return this;
		}

		internal CompleteResult(int code, List<ItemShowPOD> showItems)
		{
			base.code = code;
			this.showItems = ((showItems == null) ? null : new List<ItemShowPOD>(showItems));
		}

		public override MessageResult GetFutureResult(Task task)
		{
			return ((Task<CompleteResult>)task).Result;
		}

		public override int GetMessageId()
		{
			return 4010;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 4010;
			sendPackage.StartWrite();
			SOutputStream outputStream = sendPackage.OutputStream;
			outputStream.Write_int(code);
			outputStream.Write_list_pod(showItems);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Sms.SC_completeResult { ");
			stringBuilder.Append("code=");
			stringBuilder.Append(code);
			stringBuilder.Append(", showItems=");
			stringBuilder.Append(ListExtensions.ToString(showItems));
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class NotifySMSUpdate : MessageNotify
	{
		private SMSPOD smsPOD;

		public NotifySMSUpdate(SMSPOD smsPOD)
		{
			this.smsPOD = smsPOD;
		}

		public override int GetMessageId()
		{
			return 4011;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 4011;
			sendPackage.StartWrite();
			sendPackage.OutputStream.Write_pod(smsPOD);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Sms.SC_notifySMSUpdate { ");
			stringBuilder.Append("smsPOD=");
			stringBuilder.Append(smsPOD);
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class CareSoulResult : MessageResult
	{
		public CareSoulResult(Task<CareSoulResult> future)
			: base(future)
		{
		}

		public CareSoulResult(int code)
			: base(code)
		{
		}

		public new CareSoulResult SetDelayCall(Action delayCall)
		{
			base.SetDelayCall(delayCall);
			return this;
		}

		public override MessageResult GetFutureResult(Task task)
		{
			return ((Task<CareSoulResult>)task).Result;
		}

		public override int GetMessageId()
		{
			return 4012;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 4012;
			sendPackage.StartWrite();
			sendPackage.OutputStream.Write_int(code);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Sms.SC_careSoulResult { ");
			stringBuilder.Append("code=");
			stringBuilder.Append(code);
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	private class ActiveSMSRequest : IReceiveMessage, IMessage
	{
		internal int cid;

		public void FromPackage(ReceivePackage package)
		{
			SInputStream inputStream = package.InputStream;
			cid = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
		}

		public int GetMessageId()
		{
			return 4002;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Sms.activeSMS");
			stringBuilder.Append(", cid=");
			stringBuilder.Append(cid);
			return stringBuilder.ToString();
		}
	}

	private class ReadRequest : IReceiveMessage, IMessage
	{
		internal int cid;

		public void FromPackage(ReceivePackage package)
		{
			SInputStream inputStream = package.InputStream;
			cid = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
		}

		public int GetMessageId()
		{
			return 4003;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Sms.read");
			stringBuilder.Append(", cid=");
			stringBuilder.Append(cid);
			return stringBuilder.ToString();
		}
	}

	private class SendRequest : IReceiveMessage, IMessage
	{
		internal int cid;

		internal int count;

		internal int index;

		public void FromPackage(ReceivePackage package)
		{
			SInputStream inputStream = package.InputStream;
			cid = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
			count = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
			index = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
		}

		public int GetMessageId()
		{
			return 4004;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Sms.send");
			stringBuilder.Append(", cid=");
			stringBuilder.Append(cid);
			stringBuilder.Append(", count=");
			stringBuilder.Append(count);
			stringBuilder.Append(", index=");
			stringBuilder.Append(index);
			return stringBuilder.ToString();
		}
	}

	private class CompleteRequest : IReceiveMessage, IMessage
	{
		internal int cid;

		public void FromPackage(ReceivePackage package)
		{
			SInputStream inputStream = package.InputStream;
			cid = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
		}

		public int GetMessageId()
		{
			return 4005;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Sms.complete");
			stringBuilder.Append(", cid=");
			stringBuilder.Append(cid);
			return stringBuilder.ToString();
		}
	}

	private class CareSoulRequest : IReceiveMessage, IMessage
	{
		internal int soulCid;

		internal bool enable;

		public void FromPackage(ReceivePackage package)
		{
			SInputStream inputStream = package.InputStream;
			soulCid = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
			enable = inputStream.HasRemaining() && inputStream.Read_boolean();
		}

		public int GetMessageId()
		{
			return 4006;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Sms.careSoul");
			stringBuilder.Append(", soulCid=");
			stringBuilder.Append(soulCid);
			stringBuilder.Append(", enable=");
			stringBuilder.Append(enable);
			return stringBuilder.ToString();
		}
	}

	Dictionary<int, MessageHandler> INetServerModule.GetModuleFunction()
	{
		return new Dictionary<int, MessageHandler>
		{
			{
				4002,
				(ISession session, IReceiveMessage data) =>
				{
					ActiveSMSRequest activeSMSRequest = (ActiveSMSRequest)data;
					return CS_activeSMS(session, activeSMSRequest.cid);
				}
			},
			{
				4003,
				(ISession session, IReceiveMessage data) =>
				{
					ReadRequest readRequest = (ReadRequest)data;
					return CS_read(session, readRequest.cid);
				}
			},
			{
				4004,
				(ISession session, IReceiveMessage data) =>
				{
					SendRequest sendRequest = (SendRequest)data;
					return CS_send(session, sendRequest.cid, sendRequest.count, sendRequest.index);
				}
			},
			{
				4005,
				(ISession session, IReceiveMessage data) =>
				{
					CompleteRequest completeRequest = (CompleteRequest)data;
					return CS_complete(session, completeRequest.cid);
				}
			},
			{
				4006,
				(ISession session, IReceiveMessage data) =>
				{
					CareSoulRequest careSoulRequest = (CareSoulRequest)data;
					return CS_careSoul(session, careSoulRequest.soulCid, careSoulRequest.enable);
				}
			}
		};
	}

	Dictionary<int, Func<IReceiveMessage>> INetServerModule.GetModuleRequest()
	{
		return new Dictionary<int, Func<IReceiveMessage>>
		{
			{
				4002,
				() => new ActiveSMSRequest()
			},
			{
				4003,
				() => new ReadRequest()
			},
			{
				4004,
				() => new SendRequest()
			},
			{
				4005,
				() => new CompleteRequest()
			},
			{
				4006,
				() => new CareSoulRequest()
			}
		};
	}

	protected ActiveSMSResult CS_activeSMS(ISession session, int cid);

	protected ReadResult CS_read(ISession session, int cid);

	protected SendResult CS_send(ISession session, int cid, int count, int index);

	protected CompleteResult CS_complete(ISession session, int cid);

	protected CareSoulResult CS_careSoul(ISession session, int soulCid, bool enable);

	ActiveSMSResult SC_activeSMSResult(Task<ActiveSMSResult> future)
	{
		return new ActiveSMSResult(future);
	}

	ActiveSMSResult SC_activeSMSResult(int code, SMSPOD smsPOD)
	{
		return new ActiveSMSResult(code, smsPOD);
	}

	ActiveSMSResult SC_activeSMSResult(int code)
	{
		return new ActiveSMSResult(code);
	}

	ReadResult SC_readResult(Task<ReadResult> future)
	{
		return new ReadResult(future);
	}

	ReadResult SC_readResult(int code)
	{
		return new ReadResult(code);
	}

	SendResult SC_sendResult(Task<SendResult> future)
	{
		return new SendResult(future);
	}

	SendResult SC_sendResult(int code)
	{
		return new SendResult(code);
	}

	CompleteResult SC_completeResult(Task<CompleteResult> future)
	{
		return new CompleteResult(future);
	}

	CompleteResult SC_completeResult(int code, List<ItemShowPOD> showItems)
	{
		return new CompleteResult(code, showItems);
	}

	CompleteResult SC_completeResult(int code)
	{
		return new CompleteResult(code);
	}

	bool SC_notifySMSUpdate(ISession session, SMSPOD smsPOD)
	{
		return NetProtocolHelper.SendMessage(session, new NotifySMSUpdate(smsPOD));
	}

	void SC_notifySMSUpdate_Broadcast(List<ISession> sessions, SMSPOD smsPOD)
	{
		NetProtocolHelper.BroadcastMessage(sessions, new NotifySMSUpdate(smsPOD));
	}

	CareSoulResult SC_careSoulResult(Task<CareSoulResult> future)
	{
		return new CareSoulResult(future);
	}

	CareSoulResult SC_careSoulResult(int code)
	{
		return new CareSoulResult(code);
	}
}
