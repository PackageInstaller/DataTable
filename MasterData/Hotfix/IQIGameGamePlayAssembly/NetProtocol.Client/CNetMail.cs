using System.Collections.Generic;
using System.Text;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GamePlay;
using NetProtocol.POD;

namespace NetProtocol.Client;

public interface CNetMail : INetClientModule
{
	public struct GetMailsResultData : IReceiveMessage, IMessage
	{
		private int? _code;

		public List<MailSimplePOD> mailList;

		public int code
		{
			get
			{
				if (_code.HasValue)
				{
					return _code.Value;
				}
				return -1;
			}
			private set
			{
				_code = value;
			}
		}

		public bool IsFail
		{
			get
			{
				if (_code.HasValue)
				{
					return _code != 0;
				}
				return false;
			}
		}

		public bool IsSuccess
		{
			get
			{
				if (_code.HasValue)
				{
					return _code == 0;
				}
				return false;
			}
		}

		public bool IsCanceled => !_code.HasValue;

		public void FromPackage(ReceivePackage _package)
		{
			SInputStream inputStream = _package.InputStream;
			code = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
			mailList = (inputStream.HasRemaining() ? inputStream.Read_list_pod(MailSimplePOD.DynamicFactory) : null);
		}

		public int GetMessageId()
		{
			return 1706;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Mail.getMailsResult");
			stringBuilder.Append(", code=");
			stringBuilder.Append(code);
			stringBuilder.Append(", mailList=");
			stringBuilder.Append(ListExtensions.ToString(mailList));
			return stringBuilder.ToString();
		}
	}

	public struct ReadMailResultData : IReceiveMessage, IMessage
	{
		private int? _code;

		public MailPOD mail;

		public int code
		{
			get
			{
				if (_code.HasValue)
				{
					return _code.Value;
				}
				return -1;
			}
			private set
			{
				_code = value;
			}
		}

		public bool IsFail
		{
			get
			{
				if (_code.HasValue)
				{
					return _code != 0;
				}
				return false;
			}
		}

		public bool IsSuccess
		{
			get
			{
				if (_code.HasValue)
				{
					return _code == 0;
				}
				return false;
			}
		}

		public bool IsCanceled => !_code.HasValue;

		public void FromPackage(ReceivePackage _package)
		{
			SInputStream inputStream = _package.InputStream;
			code = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
			mail = (inputStream.HasRemaining() ? inputStream.Read_pod(MailPOD.DynamicFactory) : null);
		}

		public int GetMessageId()
		{
			return 1707;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Mail.readMailResult");
			stringBuilder.Append(", code=");
			stringBuilder.Append(code);
			stringBuilder.Append(", mail=");
			stringBuilder.Append(mail);
			return stringBuilder.ToString();
		}
	}

	public struct PickUpResultData : IReceiveMessage, IMessage
	{
		private int? _code;

		public List<long> pickedList;

		public List<ItemShowPOD> getItems;

		public int code
		{
			get
			{
				if (_code.HasValue)
				{
					return _code.Value;
				}
				return -1;
			}
			private set
			{
				_code = value;
			}
		}

		public bool IsFail
		{
			get
			{
				if (_code.HasValue)
				{
					return _code != 0;
				}
				return false;
			}
		}

		public bool IsSuccess
		{
			get
			{
				if (_code.HasValue)
				{
					return _code == 0;
				}
				return false;
			}
		}

		public bool IsCanceled => !_code.HasValue;

		public void FromPackage(ReceivePackage _package)
		{
			SInputStream inputStream = _package.InputStream;
			code = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
			pickedList = (inputStream.HasRemaining() ? inputStream.Read_list_long() : null);
			getItems = (inputStream.HasRemaining() ? inputStream.Read_list_pod(ItemShowPOD.DynamicFactory) : null);
		}

		public int GetMessageId()
		{
			return 1708;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Mail.pickUpResult");
			stringBuilder.Append(", code=");
			stringBuilder.Append(code);
			stringBuilder.Append(", pickedList=");
			stringBuilder.Append(ListExtensions.ToString(pickedList));
			stringBuilder.Append(", getItems=");
			stringBuilder.Append(ListExtensions.ToString(getItems));
			return stringBuilder.ToString();
		}
	}

	public struct DeleteMailResultData : IReceiveMessage, IMessage
	{
		private int? _code;

		public List<long> deletedList;

		public int code
		{
			get
			{
				if (_code.HasValue)
				{
					return _code.Value;
				}
				return -1;
			}
			private set
			{
				_code = value;
			}
		}

		public bool IsFail
		{
			get
			{
				if (_code.HasValue)
				{
					return _code != 0;
				}
				return false;
			}
		}

		public bool IsSuccess
		{
			get
			{
				if (_code.HasValue)
				{
					return _code == 0;
				}
				return false;
			}
		}

		public bool IsCanceled => !_code.HasValue;

		public void FromPackage(ReceivePackage _package)
		{
			SInputStream inputStream = _package.InputStream;
			code = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
			deletedList = (inputStream.HasRemaining() ? inputStream.Read_list_long() : null);
		}

		public int GetMessageId()
		{
			return 1709;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Mail.deleteMailResult");
			stringBuilder.Append(", code=");
			stringBuilder.Append(code);
			stringBuilder.Append(", deletedList=");
			stringBuilder.Append(ListExtensions.ToString(deletedList));
			return stringBuilder.ToString();
		}
	}

	public struct NotifyNewMailData : IReceiveMessage, IMessage
	{
		public int newMailCount;

		public void FromPackage(ReceivePackage _package)
		{
			SInputStream inputStream = _package.InputStream;
			newMailCount = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
		}

		public int GetMessageId()
		{
			return 1710;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Mail.notifyNewMail");
			stringBuilder.Append(", newMailCount=");
			stringBuilder.Append(newMailCount);
			return stringBuilder.ToString();
		}
	}

	ISession GetSession();

	Dictionary<int, Package2MessageWrapper> INetClientModule.GetModuleFunction()
	{
		MessageWrapper.MessageFunction getMailsResult_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<GetMailsResultData> messageWrapper = (MessageWrapper<GetMailsResultData>)wrapper;
			SC_getMailsResult(session, ref messageWrapper.message);
			MessageWrapperPool<GetMailsResultData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction readMailResult_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<ReadMailResultData> messageWrapper = (MessageWrapper<ReadMailResultData>)wrapper;
			SC_readMailResult(session, ref messageWrapper.message);
			MessageWrapperPool<ReadMailResultData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction pickUpResult_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<PickUpResultData> messageWrapper = (MessageWrapper<PickUpResultData>)wrapper;
			SC_pickUpResult(session, ref messageWrapper.message);
			MessageWrapperPool<PickUpResultData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction deleteMailResult_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<DeleteMailResultData> messageWrapper = (MessageWrapper<DeleteMailResultData>)wrapper;
			SC_deleteMailResult(session, ref messageWrapper.message);
			MessageWrapperPool<DeleteMailResultData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction notifyNewMail_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<NotifyNewMailData> messageWrapper = (MessageWrapper<NotifyNewMailData>)wrapper;
			SC_notifyNewMail(session, messageWrapper.message.newMailCount);
			MessageWrapperPool<NotifyNewMailData>.Put(messageWrapper);
		};
		return new Dictionary<int, Package2MessageWrapper>
		{
			{
				1706,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<GetMailsResultData> messageWrapper = MessageWrapperPool<GetMailsResultData>.Get();
					messageWrapper.Init(session, getMailsResult_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				1707,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<ReadMailResultData> messageWrapper = MessageWrapperPool<ReadMailResultData>.Get();
					messageWrapper.Init(session, readMailResult_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				1708,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<PickUpResultData> messageWrapper = MessageWrapperPool<PickUpResultData>.Get();
					messageWrapper.Init(session, pickUpResult_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				1709,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<DeleteMailResultData> messageWrapper = MessageWrapperPool<DeleteMailResultData>.Get();
					messageWrapper.Init(session, deleteMailResult_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				1710,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<NotifyNewMailData> messageWrapper = MessageWrapperPool<NotifyNewMailData>.Get();
					messageWrapper.Init(session, notifyNewMail_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			}
		};
	}

	void SC_getMailsResult(ISession session, ref GetMailsResultData message)
	{
		_SC_getMailsResult(session, ref message);
	}

	void _SC_getMailsResult(ISession session, ref GetMailsResultData message)
	{
		NetProtocolHelper.endCallRequest?.Invoke(1706, message.code);
		Singleton<MsgAsyncAwaiter<GetMailsResultData>>.Instance.CompleteMsgAwait(ref message);
	}

	void SC_readMailResult(ISession session, ref ReadMailResultData message)
	{
		_SC_readMailResult(session, ref message);
	}

	void _SC_readMailResult(ISession session, ref ReadMailResultData message)
	{
		NetProtocolHelper.endCallRequest?.Invoke(1707, message.code);
		Singleton<MsgAsyncAwaiter<ReadMailResultData>>.Instance.CompleteMsgAwait(ref message);
	}

	void SC_pickUpResult(ISession session, ref PickUpResultData message)
	{
		_SC_pickUpResult(session, ref message);
	}

	void _SC_pickUpResult(ISession session, ref PickUpResultData message)
	{
		NetProtocolHelper.endCallRequest?.Invoke(1708, message.code);
		Singleton<MsgAsyncAwaiter<PickUpResultData>>.Instance.CompleteMsgAwait(ref message);
	}

	void SC_deleteMailResult(ISession session, ref DeleteMailResultData message)
	{
		_SC_deleteMailResult(session, ref message);
	}

	void _SC_deleteMailResult(ISession session, ref DeleteMailResultData message)
	{
		NetProtocolHelper.endCallRequest?.Invoke(1709, message.code);
		Singleton<MsgAsyncAwaiter<DeleteMailResultData>>.Instance.CompleteMsgAwait(ref message);
	}

	protected void SC_notifyNewMail(ISession session, int newMailCount);

	UniTask<GetMailsResultData> CS_getMails(int mailType)
	{
		return _CS_getMails(mailType);
	}

	UniTask<GetMailsResultData> _CS_getMails(int mailType)
	{
		ISession session = GetSession();
		if (session == null)
		{
			return UniTask.FromResult<GetMailsResultData>(default);
		}
		UniTask<GetMailsResultData> result = Singleton<MsgAsyncAwaiter<GetMailsResultData>>.Instance.AddMsgAwait();
		if (result.Status == UniTaskStatus.Pending)
		{
			session.SendPack(Pack_for_getMails(mailType));
			NetProtocolHelper.beginCallRequest?.Invoke(1706);
		}
		return result;
	}

	static SendPackage Pack_for_getMails(int mailType)
	{
		SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
		sendPackage.Header.Messagid = 1702;
		sendPackage.StartWrite();
		sendPackage.OutputStream.Write_int(mailType);
		return sendPackage;
	}

	UniTask<ReadMailResultData> CS_readMail(long mailId)
	{
		return _CS_readMail(mailId);
	}

	UniTask<ReadMailResultData> _CS_readMail(long mailId)
	{
		ISession session = GetSession();
		if (session == null)
		{
			return UniTask.FromResult<ReadMailResultData>(default);
		}
		UniTask<ReadMailResultData> result = Singleton<MsgAsyncAwaiter<ReadMailResultData>>.Instance.AddMsgAwait();
		if (result.Status == UniTaskStatus.Pending)
		{
			session.SendPack(Pack_for_readMail(mailId));
			NetProtocolHelper.beginCallRequest?.Invoke(1707);
		}
		return result;
	}

	static SendPackage Pack_for_readMail(long mailId)
	{
		SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
		sendPackage.Header.Messagid = 1703;
		sendPackage.StartWrite();
		sendPackage.OutputStream.Write_long(mailId);
		return sendPackage;
	}

	UniTask<PickUpResultData> CS_pickUp(List<long> mailIdList)
	{
		return _CS_pickUp(mailIdList);
	}

	UniTask<PickUpResultData> _CS_pickUp(List<long> mailIdList)
	{
		ISession session = GetSession();
		if (session == null)
		{
			return UniTask.FromResult<PickUpResultData>(default);
		}
		UniTask<PickUpResultData> result = Singleton<MsgAsyncAwaiter<PickUpResultData>>.Instance.AddMsgAwait();
		if (result.Status == UniTaskStatus.Pending)
		{
			session.SendPack(Pack_for_pickUp(mailIdList));
			NetProtocolHelper.beginCallRequest?.Invoke(1708);
		}
		return result;
	}

	static SendPackage Pack_for_pickUp(List<long> mailIdList)
	{
		SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
		sendPackage.Header.Messagid = 1704;
		sendPackage.StartWrite();
		sendPackage.OutputStream.Write_list_long(mailIdList);
		return sendPackage;
	}

	UniTask<DeleteMailResultData> CS_deleteMail(List<long> mailIdList)
	{
		return _CS_deleteMail(mailIdList);
	}

	UniTask<DeleteMailResultData> _CS_deleteMail(List<long> mailIdList)
	{
		ISession session = GetSession();
		if (session == null)
		{
			return UniTask.FromResult<DeleteMailResultData>(default);
		}
		UniTask<DeleteMailResultData> result = Singleton<MsgAsyncAwaiter<DeleteMailResultData>>.Instance.AddMsgAwait();
		if (result.Status == UniTaskStatus.Pending)
		{
			session.SendPack(Pack_for_deleteMail(mailIdList));
			NetProtocolHelper.beginCallRequest?.Invoke(1709);
		}
		return result;
	}

	static SendPackage Pack_for_deleteMail(List<long> mailIdList)
	{
		SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
		sendPackage.Header.Messagid = 1705;
		sendPackage.StartWrite();
		sendPackage.OutputStream.Write_list_long(mailIdList);
		return sendPackage;
	}
}
