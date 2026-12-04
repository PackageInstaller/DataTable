using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GamePlay;
using NetProtocol.POD;

namespace NetProtocol.Server;

public interface SNetMail : INetServerModule
{
	public class GetMailsResult : MessageResult
	{
		private List<MailSimplePOD> mailList;

		public GetMailsResult(Task<GetMailsResult> future)
			: base(future)
		{
		}

		public GetMailsResult(int code)
			: base(code)
		{
		}

		public new GetMailsResult SetDelayCall(Action delayCall)
		{
			base.SetDelayCall(delayCall);
			return this;
		}

		internal GetMailsResult(int code, List<MailSimplePOD> mailList)
		{
			base.code = code;
			this.mailList = ((mailList == null) ? null : new List<MailSimplePOD>(mailList));
		}

		public override MessageResult GetFutureResult(Task task)
		{
			return ((Task<GetMailsResult>)task).Result;
		}

		public override int GetMessageId()
		{
			return 1706;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 1706;
			sendPackage.StartWrite();
			SOutputStream outputStream = sendPackage.OutputStream;
			outputStream.Write_int(code);
			outputStream.Write_list_pod(mailList);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Mail.SC_getMailsResult { ");
			stringBuilder.Append("code=");
			stringBuilder.Append(code);
			stringBuilder.Append(", mailList=");
			stringBuilder.Append(ListExtensions.ToString(mailList));
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class ReadMailResult : MessageResult
	{
		private MailPOD mail;

		public ReadMailResult(Task<ReadMailResult> future)
			: base(future)
		{
		}

		public ReadMailResult(int code)
			: base(code)
		{
		}

		public new ReadMailResult SetDelayCall(Action delayCall)
		{
			base.SetDelayCall(delayCall);
			return this;
		}

		internal ReadMailResult(int code, MailPOD mail)
		{
			base.code = code;
			this.mail = mail;
		}

		public override MessageResult GetFutureResult(Task task)
		{
			return ((Task<ReadMailResult>)task).Result;
		}

		public override int GetMessageId()
		{
			return 1707;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 1707;
			sendPackage.StartWrite();
			SOutputStream outputStream = sendPackage.OutputStream;
			outputStream.Write_int(code);
			outputStream.Write_pod(mail);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Mail.SC_readMailResult { ");
			stringBuilder.Append("code=");
			stringBuilder.Append(code);
			stringBuilder.Append(", mail=");
			stringBuilder.Append(mail);
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class PickUpResult : MessageResult
	{
		private List<long> pickedList;

		private List<ItemShowPOD> getItems;

		public PickUpResult(Task<PickUpResult> future)
			: base(future)
		{
		}

		public PickUpResult(int code)
			: base(code)
		{
		}

		public new PickUpResult SetDelayCall(Action delayCall)
		{
			base.SetDelayCall(delayCall);
			return this;
		}

		internal PickUpResult(int code, List<long> pickedList, List<ItemShowPOD> getItems)
		{
			base.code = code;
			this.pickedList = ((pickedList == null) ? null : new List<long>(pickedList));
			this.getItems = ((getItems == null) ? null : new List<ItemShowPOD>(getItems));
		}

		public override MessageResult GetFutureResult(Task task)
		{
			return ((Task<PickUpResult>)task).Result;
		}

		public override int GetMessageId()
		{
			return 1708;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 1708;
			sendPackage.StartWrite();
			SOutputStream outputStream = sendPackage.OutputStream;
			outputStream.Write_int(code);
			outputStream.Write_list_long(pickedList);
			outputStream.Write_list_pod(getItems);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Mail.SC_pickUpResult { ");
			stringBuilder.Append("code=");
			stringBuilder.Append(code);
			stringBuilder.Append(", pickedList=");
			stringBuilder.Append(ListExtensions.ToString(pickedList));
			stringBuilder.Append(", getItems=");
			stringBuilder.Append(ListExtensions.ToString(getItems));
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class DeleteMailResult : MessageResult
	{
		private List<long> deletedList;

		public DeleteMailResult(Task<DeleteMailResult> future)
			: base(future)
		{
		}

		public DeleteMailResult(int code)
			: base(code)
		{
		}

		public new DeleteMailResult SetDelayCall(Action delayCall)
		{
			base.SetDelayCall(delayCall);
			return this;
		}

		internal DeleteMailResult(int code, List<long> deletedList)
		{
			base.code = code;
			this.deletedList = ((deletedList == null) ? null : new List<long>(deletedList));
		}

		public override MessageResult GetFutureResult(Task task)
		{
			return ((Task<DeleteMailResult>)task).Result;
		}

		public override int GetMessageId()
		{
			return 1709;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 1709;
			sendPackage.StartWrite();
			SOutputStream outputStream = sendPackage.OutputStream;
			outputStream.Write_int(code);
			outputStream.Write_list_long(deletedList);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Mail.SC_deleteMailResult { ");
			stringBuilder.Append("code=");
			stringBuilder.Append(code);
			stringBuilder.Append(", deletedList=");
			stringBuilder.Append(ListExtensions.ToString(deletedList));
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class NotifyNewMail : MessageNotify
	{
		private int newMailCount;

		public NotifyNewMail(int newMailCount)
		{
			this.newMailCount = newMailCount;
		}

		public override int GetMessageId()
		{
			return 1710;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 1710;
			sendPackage.StartWrite();
			sendPackage.OutputStream.Write_int(newMailCount);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Mail.SC_notifyNewMail { ");
			stringBuilder.Append("newMailCount=");
			stringBuilder.Append(newMailCount);
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	private class GetMailsRequest : IReceiveMessage, IMessage
	{
		internal int mailType;

		public void FromPackage(ReceivePackage package)
		{
			SInputStream inputStream = package.InputStream;
			mailType = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
		}

		public int GetMessageId()
		{
			return 1702;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Mail.getMails");
			stringBuilder.Append(", mailType=");
			stringBuilder.Append(mailType);
			return stringBuilder.ToString();
		}
	}

	private class ReadMailRequest : IReceiveMessage, IMessage
	{
		internal long mailId;

		public void FromPackage(ReceivePackage package)
		{
			SInputStream inputStream = package.InputStream;
			mailId = (inputStream.HasRemaining() ? inputStream.Read_long() : 0);
		}

		public int GetMessageId()
		{
			return 1703;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Mail.readMail");
			stringBuilder.Append(", mailId=");
			stringBuilder.Append(mailId);
			return stringBuilder.ToString();
		}
	}

	private class PickUpRequest : IReceiveMessage, IMessage
	{
		internal List<long> mailIdList;

		public void FromPackage(ReceivePackage package)
		{
			SInputStream inputStream = package.InputStream;
			mailIdList = (inputStream.HasRemaining() ? inputStream.Read_list_long() : null);
		}

		public int GetMessageId()
		{
			return 1704;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Mail.pickUp");
			stringBuilder.Append(", mailIdList=");
			stringBuilder.Append(ListExtensions.ToString(mailIdList));
			return stringBuilder.ToString();
		}
	}

	private class DeleteMailRequest : IReceiveMessage, IMessage
	{
		internal List<long> mailIdList;

		public void FromPackage(ReceivePackage package)
		{
			SInputStream inputStream = package.InputStream;
			mailIdList = (inputStream.HasRemaining() ? inputStream.Read_list_long() : null);
		}

		public int GetMessageId()
		{
			return 1705;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Mail.deleteMail");
			stringBuilder.Append(", mailIdList=");
			stringBuilder.Append(ListExtensions.ToString(mailIdList));
			return stringBuilder.ToString();
		}
	}

	Dictionary<int, MessageHandler> INetServerModule.GetModuleFunction()
	{
		return new Dictionary<int, MessageHandler>
		{
			{
				1702,
				(ISession session, IReceiveMessage data) =>
				{
					GetMailsRequest getMailsRequest = (GetMailsRequest)data;
					return CS_getMails(session, getMailsRequest.mailType);
				}
			},
			{
				1703,
				(ISession session, IReceiveMessage data) =>
				{
					ReadMailRequest readMailRequest = (ReadMailRequest)data;
					return CS_readMail(session, readMailRequest.mailId);
				}
			},
			{
				1704,
				(ISession session, IReceiveMessage data) =>
				{
					PickUpRequest pickUpRequest = (PickUpRequest)data;
					return CS_pickUp(session, pickUpRequest.mailIdList);
				}
			},
			{
				1705,
				(ISession session, IReceiveMessage data) =>
				{
					DeleteMailRequest deleteMailRequest = (DeleteMailRequest)data;
					return CS_deleteMail(session, deleteMailRequest.mailIdList);
				}
			}
		};
	}

	Dictionary<int, Func<IReceiveMessage>> INetServerModule.GetModuleRequest()
	{
		return new Dictionary<int, Func<IReceiveMessage>>
		{
			{
				1702,
				() => new GetMailsRequest()
			},
			{
				1703,
				() => new ReadMailRequest()
			},
			{
				1704,
				() => new PickUpRequest()
			},
			{
				1705,
				() => new DeleteMailRequest()
			}
		};
	}

	protected GetMailsResult CS_getMails(ISession session, int mailType);

	protected ReadMailResult CS_readMail(ISession session, long mailId);

	protected PickUpResult CS_pickUp(ISession session, List<long> mailIdList);

	protected DeleteMailResult CS_deleteMail(ISession session, List<long> mailIdList);

	GetMailsResult SC_getMailsResult(Task<GetMailsResult> future)
	{
		return new GetMailsResult(future);
	}

	GetMailsResult SC_getMailsResult(int code, List<MailSimplePOD> mailList)
	{
		return new GetMailsResult(code, mailList);
	}

	GetMailsResult SC_getMailsResult(int code)
	{
		return new GetMailsResult(code);
	}

	ReadMailResult SC_readMailResult(Task<ReadMailResult> future)
	{
		return new ReadMailResult(future);
	}

	ReadMailResult SC_readMailResult(int code, MailPOD mail)
	{
		return new ReadMailResult(code, mail);
	}

	ReadMailResult SC_readMailResult(int code)
	{
		return new ReadMailResult(code);
	}

	PickUpResult SC_pickUpResult(Task<PickUpResult> future)
	{
		return new PickUpResult(future);
	}

	PickUpResult SC_pickUpResult(int code, List<long> pickedList, List<ItemShowPOD> getItems)
	{
		return new PickUpResult(code, pickedList, getItems);
	}

	PickUpResult SC_pickUpResult(int code)
	{
		return new PickUpResult(code);
	}

	DeleteMailResult SC_deleteMailResult(Task<DeleteMailResult> future)
	{
		return new DeleteMailResult(future);
	}

	DeleteMailResult SC_deleteMailResult(int code, List<long> deletedList)
	{
		return new DeleteMailResult(code, deletedList);
	}

	DeleteMailResult SC_deleteMailResult(int code)
	{
		return new DeleteMailResult(code);
	}

	bool SC_notifyNewMail(ISession session, int newMailCount)
	{
		return NetProtocolHelper.SendMessage(session, new NotifyNewMail(newMailCount));
	}

	void SC_notifyNewMail_Broadcast(List<ISession> sessions, int newMailCount)
	{
		NetProtocolHelper.BroadcastMessage(sessions, new NotifyNewMail(newMailCount));
	}
}
