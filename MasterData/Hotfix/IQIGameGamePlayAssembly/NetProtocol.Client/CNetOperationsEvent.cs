using System.Collections.Generic;
using System.Text;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using NetProtocol.POD;

namespace NetProtocol.Client;

public interface CNetOperationsEvent : INetClientModule
{
	public struct NotifyAllEventStatusData : IReceiveMessage, IMessage
	{
		public List<OperationEventInfoPOD> list;

		public void FromPackage(ReceivePackage _package)
		{
			SInputStream inputStream = _package.InputStream;
			list = (inputStream.HasRemaining() ? inputStream.Read_list_pod(OperationEventInfoPOD.DynamicFactory) : null);
		}

		public int GetMessageId()
		{
			return 10002;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("OperationsEvent.notifyAllEventStatus");
			stringBuilder.Append(", list=");
			stringBuilder.Append(ListExtensions.ToString(list));
			return stringBuilder.ToString();
		}
	}

	public struct NotifyOperationsEventDataData : IReceiveMessage, IMessage
	{
		public OperationEventDataPOD pod;

		public void FromPackage(ReceivePackage _package)
		{
			SInputStream inputStream = _package.InputStream;
			pod = (inputStream.HasRemaining() ? inputStream.Read_pod(OperationEventDataPOD.DynamicFactory) : null);
		}

		public int GetMessageId()
		{
			return 10003;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("OperationsEvent.notifyOperationsEventData");
			stringBuilder.Append(", pod=");
			stringBuilder.Append(pod);
			return stringBuilder.ToString();
		}
	}

	ISession GetSession();

	Dictionary<int, Package2MessageWrapper> INetClientModule.GetModuleFunction()
	{
		MessageWrapper.MessageFunction notifyAllEventStatus_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<NotifyAllEventStatusData> messageWrapper = (MessageWrapper<NotifyAllEventStatusData>)wrapper;
			SC_notifyAllEventStatus(session, messageWrapper.message.list);
			MessageWrapperPool<NotifyAllEventStatusData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction notifyOperationsEventData_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<NotifyOperationsEventDataData> messageWrapper = (MessageWrapper<NotifyOperationsEventDataData>)wrapper;
			SC_notifyOperationsEventData(session, messageWrapper.message.pod);
			MessageWrapperPool<NotifyOperationsEventDataData>.Put(messageWrapper);
		};
		return new Dictionary<int, Package2MessageWrapper>
		{
			{
				10002,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<NotifyAllEventStatusData> messageWrapper = MessageWrapperPool<NotifyAllEventStatusData>.Get();
					messageWrapper.Init(session, notifyAllEventStatus_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				10003,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<NotifyOperationsEventDataData> messageWrapper = MessageWrapperPool<NotifyOperationsEventDataData>.Get();
					messageWrapper.Init(session, notifyOperationsEventData_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			}
		};
	}

	protected void SC_notifyAllEventStatus(ISession session, List<OperationEventInfoPOD> list);

	protected void SC_notifyOperationsEventData(ISession session, OperationEventDataPOD pod);
}
