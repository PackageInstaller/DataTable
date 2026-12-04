using System;
using System.Collections.Generic;
using System.Text;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GamePlay;
using NetProtocol.POD;

namespace NetProtocol.Server;

public interface SNetOperationsEvent : INetServerModule
{
	public class NotifyAllEventStatus : MessageNotify
	{
		private List<OperationEventInfoPOD> list;

		public NotifyAllEventStatus(List<OperationEventInfoPOD> list)
		{
			this.list = ((list == null) ? null : new List<OperationEventInfoPOD>(list));
		}

		public override int GetMessageId()
		{
			return 10002;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 10002;
			sendPackage.StartWrite();
			sendPackage.OutputStream.Write_list_pod(list);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("OperationsEvent.SC_notifyAllEventStatus { ");
			stringBuilder.Append("list=");
			stringBuilder.Append(ListExtensions.ToString(list));
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class NotifyOperationsEventData : MessageNotify
	{
		private OperationEventDataPOD pod;

		public NotifyOperationsEventData(OperationEventDataPOD pod)
		{
			this.pod = pod;
		}

		public override int GetMessageId()
		{
			return 10003;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 10003;
			sendPackage.StartWrite();
			sendPackage.OutputStream.Write_pod(pod);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("OperationsEvent.SC_notifyOperationsEventData { ");
			stringBuilder.Append("pod=");
			stringBuilder.Append(pod);
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	Dictionary<int, MessageHandler> INetServerModule.GetModuleFunction()
	{
		return new Dictionary<int, MessageHandler>();
	}

	Dictionary<int, Func<IReceiveMessage>> INetServerModule.GetModuleRequest()
	{
		return new Dictionary<int, Func<IReceiveMessage>>();
	}

	bool SC_notifyAllEventStatus(ISession session, List<OperationEventInfoPOD> list)
	{
		return NetProtocolHelper.SendMessage(session, new NotifyAllEventStatus(list));
	}

	void SC_notifyAllEventStatus_Broadcast(List<ISession> sessions, List<OperationEventInfoPOD> list)
	{
		NetProtocolHelper.BroadcastMessage(sessions, new NotifyAllEventStatus(list));
	}

	bool SC_notifyOperationsEventData(ISession session, OperationEventDataPOD pod)
	{
		return NetProtocolHelper.SendMessage(session, new NotifyOperationsEventData(pod));
	}

	void SC_notifyOperationsEventData_Broadcast(List<ISession> sessions, OperationEventDataPOD pod)
	{
		NetProtocolHelper.BroadcastMessage(sessions, new NotifyOperationsEventData(pod));
	}
}
