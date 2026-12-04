using System.Collections.Generic;
using System.Text;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GamePlay;
using NetProtocol.POD;

namespace NetProtocol.Client;

public interface CNetItem : INetClientModule
{
	public struct SellItemResultData : IReceiveMessage, IMessage
	{
		private int? _code;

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
		}

		public int GetMessageId()
		{
			return 1607;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Item.sellItemResult");
			stringBuilder.Append(", code=");
			stringBuilder.Append(code);
			return stringBuilder.ToString();
		}
	}

	public struct UseItemResultData : IReceiveMessage, IMessage
	{
		private int? _code;

		public UseItemResultPOD result;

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
			result = (inputStream.HasRemaining() ? inputStream.Read_pod(UseItemResultPOD.DynamicFactory) : null);
		}

		public int GetMessageId()
		{
			return 1608;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Item.useItemResult");
			stringBuilder.Append(", code=");
			stringBuilder.Append(code);
			stringBuilder.Append(", result=");
			stringBuilder.Append(result);
			return stringBuilder.ToString();
		}
	}

	public struct ExchangeResultData : IReceiveMessage, IMessage
	{
		private int? _code;

		public bool success;

		public List<ItemShowPOD> showItems;

		public Dictionary<int, int> exchangeRecords;

		public float critMultiple;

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
			success = inputStream.HasRemaining() && inputStream.Read_boolean();
			showItems = (inputStream.HasRemaining() ? inputStream.Read_list_pod(ItemShowPOD.DynamicFactory) : null);
			exchangeRecords = (inputStream.HasRemaining() ? inputStream.Read_map_int_int() : null);
			critMultiple = (inputStream.HasRemaining() ? inputStream.Read_float() : 0f);
		}

		public int GetMessageId()
		{
			return 1609;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Item.exchangeResult");
			stringBuilder.Append(", code=");
			stringBuilder.Append(code);
			stringBuilder.Append(", success=");
			stringBuilder.Append(success);
			stringBuilder.Append(", showItems=");
			stringBuilder.Append(ListExtensions.ToString(showItems));
			stringBuilder.Append(", exchangeRecords=");
			stringBuilder.Append(DictionaryExtensions.ToString(exchangeRecords));
			stringBuilder.Append(", critMultiple=");
			stringBuilder.Append(critMultiple);
			return stringBuilder.ToString();
		}
	}

	public struct ExchangeBatchResultData : IReceiveMessage, IMessage
	{
		private int? _code;

		public Dictionary<int, int> successInfo;

		public List<ItemShowPOD> showItems;

		public Dictionary<int, int> exchangeRecords;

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
			successInfo = (inputStream.HasRemaining() ? inputStream.Read_map_int_int() : null);
			showItems = (inputStream.HasRemaining() ? inputStream.Read_list_pod(ItemShowPOD.DynamicFactory) : null);
			exchangeRecords = (inputStream.HasRemaining() ? inputStream.Read_map_int_int() : null);
		}

		public int GetMessageId()
		{
			return 1610;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Item.exchangeBatchResult");
			stringBuilder.Append(", code=");
			stringBuilder.Append(code);
			stringBuilder.Append(", successInfo=");
			stringBuilder.Append(DictionaryExtensions.ToString(successInfo));
			stringBuilder.Append(", showItems=");
			stringBuilder.Append(ListExtensions.ToString(showItems));
			stringBuilder.Append(", exchangeRecords=");
			stringBuilder.Append(DictionaryExtensions.ToString(exchangeRecords));
			return stringBuilder.ToString();
		}
	}

	public struct SetPortableItemResultData : IReceiveMessage, IMessage
	{
		private int? _code;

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
		}

		public int GetMessageId()
		{
			return 1611;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Item.setPortableItemResult");
			stringBuilder.Append(", code=");
			stringBuilder.Append(code);
			return stringBuilder.ToString();
		}
	}

	public struct NotifyItemChangeData : IReceiveMessage, IMessage
	{
		public List<ItemPOD> updateList;

		public void FromPackage(ReceivePackage _package)
		{
			SInputStream inputStream = _package.InputStream;
			updateList = (inputStream.HasRemaining() ? inputStream.Read_list_pod(ItemPOD.DynamicFactory) : null);
		}

		public int GetMessageId()
		{
			return 1612;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Item.notifyItemChange");
			stringBuilder.Append(", updateList=");
			stringBuilder.Append(ListExtensions.ToString(updateList));
			return stringBuilder.ToString();
		}
	}

	public struct NotifyItemRemoveData : IReceiveMessage, IMessage
	{
		public List<long> removeList;

		public void FromPackage(ReceivePackage _package)
		{
			SInputStream inputStream = _package.InputStream;
			removeList = (inputStream.HasRemaining() ? inputStream.Read_list_long() : null);
		}

		public int GetMessageId()
		{
			return 1613;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Item.notifyItemRemove");
			stringBuilder.Append(", removeList=");
			stringBuilder.Append(ListExtensions.ToString(removeList));
			return stringBuilder.ToString();
		}
	}

	public struct NotifyBasicItemChangeData : IReceiveMessage, IMessage
	{
		public Dictionary<int, int> updateList;

		public void FromPackage(ReceivePackage _package)
		{
			SInputStream inputStream = _package.InputStream;
			updateList = (inputStream.HasRemaining() ? inputStream.Read_map_int_int() : null);
		}

		public int GetMessageId()
		{
			return 1614;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Item.notifyBasicItemChange");
			stringBuilder.Append(", updateList=");
			stringBuilder.Append(DictionaryExtensions.ToString(updateList));
			return stringBuilder.ToString();
		}
	}

	public struct NotifyItemDebtsData : IReceiveMessage, IMessage
	{
		public Dictionary<int, int> itemDebts;

		public void FromPackage(ReceivePackage _package)
		{
			SInputStream inputStream = _package.InputStream;
			itemDebts = (inputStream.HasRemaining() ? inputStream.Read_map_int_int() : null);
		}

		public int GetMessageId()
		{
			return 1615;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Item.notifyItemDebts");
			stringBuilder.Append(", itemDebts=");
			stringBuilder.Append(DictionaryExtensions.ToString(itemDebts));
			return stringBuilder.ToString();
		}
	}

	public struct NotifyItemCdInfoData : IReceiveMessage, IMessage
	{
		public Dictionary<int, long> itemCdInfo;

		public void FromPackage(ReceivePackage _package)
		{
			SInputStream inputStream = _package.InputStream;
			itemCdInfo = (inputStream.HasRemaining() ? inputStream.Read_map_int_long() : null);
		}

		public int GetMessageId()
		{
			return 1616;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Item.notifyItemCdInfo");
			stringBuilder.Append(", itemCdInfo=");
			stringBuilder.Append(DictionaryExtensions.ToString(itemCdInfo));
			return stringBuilder.ToString();
		}
	}

	public struct NotifyUpdatePortableItemData : IReceiveMessage, IMessage
	{
		public long itemId;

		public void FromPackage(ReceivePackage _package)
		{
			SInputStream inputStream = _package.InputStream;
			itemId = (inputStream.HasRemaining() ? inputStream.Read_long() : 0);
		}

		public int GetMessageId()
		{
			return 1617;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Item.notifyUpdatePortableItem");
			stringBuilder.Append(", itemId=");
			stringBuilder.Append(itemId);
			return stringBuilder.ToString();
		}
	}

	public struct ViewPortableItemResultData : IReceiveMessage, IMessage
	{
		private int? _code;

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
		}

		public int GetMessageId()
		{
			return 1619;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Item.viewPortableItemResult");
			stringBuilder.Append(", code=");
			stringBuilder.Append(code);
			return stringBuilder.ToString();
		}
	}

	ISession GetSession();

	Dictionary<int, Package2MessageWrapper> INetClientModule.GetModuleFunction()
	{
		MessageWrapper.MessageFunction sellItemResult_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<SellItemResultData> messageWrapper = (MessageWrapper<SellItemResultData>)wrapper;
			SC_sellItemResult(session, ref messageWrapper.message);
			MessageWrapperPool<SellItemResultData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction useItemResult_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<UseItemResultData> messageWrapper = (MessageWrapper<UseItemResultData>)wrapper;
			SC_useItemResult(session, ref messageWrapper.message);
			MessageWrapperPool<UseItemResultData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction exchangeResult_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<ExchangeResultData> messageWrapper = (MessageWrapper<ExchangeResultData>)wrapper;
			SC_exchangeResult(session, ref messageWrapper.message);
			MessageWrapperPool<ExchangeResultData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction exchangeBatchResult_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<ExchangeBatchResultData> messageWrapper = (MessageWrapper<ExchangeBatchResultData>)wrapper;
			SC_exchangeBatchResult(session, ref messageWrapper.message);
			MessageWrapperPool<ExchangeBatchResultData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction setPortableItemResult_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<SetPortableItemResultData> messageWrapper = (MessageWrapper<SetPortableItemResultData>)wrapper;
			SC_setPortableItemResult(session, ref messageWrapper.message);
			MessageWrapperPool<SetPortableItemResultData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction notifyItemChange_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<NotifyItemChangeData> messageWrapper = (MessageWrapper<NotifyItemChangeData>)wrapper;
			SC_notifyItemChange(session, messageWrapper.message.updateList);
			MessageWrapperPool<NotifyItemChangeData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction notifyItemRemove_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<NotifyItemRemoveData> messageWrapper = (MessageWrapper<NotifyItemRemoveData>)wrapper;
			SC_notifyItemRemove(session, messageWrapper.message.removeList);
			MessageWrapperPool<NotifyItemRemoveData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction notifyBasicItemChange_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<NotifyBasicItemChangeData> messageWrapper = (MessageWrapper<NotifyBasicItemChangeData>)wrapper;
			SC_notifyBasicItemChange(session, messageWrapper.message.updateList);
			MessageWrapperPool<NotifyBasicItemChangeData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction notifyItemDebts_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<NotifyItemDebtsData> messageWrapper = (MessageWrapper<NotifyItemDebtsData>)wrapper;
			SC_notifyItemDebts(session, messageWrapper.message.itemDebts);
			MessageWrapperPool<NotifyItemDebtsData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction notifyItemCdInfo_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<NotifyItemCdInfoData> messageWrapper = (MessageWrapper<NotifyItemCdInfoData>)wrapper;
			SC_notifyItemCdInfo(session, messageWrapper.message.itemCdInfo);
			MessageWrapperPool<NotifyItemCdInfoData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction notifyUpdatePortableItem_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<NotifyUpdatePortableItemData> messageWrapper = (MessageWrapper<NotifyUpdatePortableItemData>)wrapper;
			SC_notifyUpdatePortableItem(session, messageWrapper.message.itemId);
			MessageWrapperPool<NotifyUpdatePortableItemData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction viewPortableItemResult_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<ViewPortableItemResultData> messageWrapper = (MessageWrapper<ViewPortableItemResultData>)wrapper;
			SC_viewPortableItemResult(session, ref messageWrapper.message);
			MessageWrapperPool<ViewPortableItemResultData>.Put(messageWrapper);
		};
		return new Dictionary<int, Package2MessageWrapper>
		{
			{
				1607,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<SellItemResultData> messageWrapper = MessageWrapperPool<SellItemResultData>.Get();
					messageWrapper.Init(session, sellItemResult_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				1608,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<UseItemResultData> messageWrapper = MessageWrapperPool<UseItemResultData>.Get();
					messageWrapper.Init(session, useItemResult_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				1609,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<ExchangeResultData> messageWrapper = MessageWrapperPool<ExchangeResultData>.Get();
					messageWrapper.Init(session, exchangeResult_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				1610,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<ExchangeBatchResultData> messageWrapper = MessageWrapperPool<ExchangeBatchResultData>.Get();
					messageWrapper.Init(session, exchangeBatchResult_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				1611,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<SetPortableItemResultData> messageWrapper = MessageWrapperPool<SetPortableItemResultData>.Get();
					messageWrapper.Init(session, setPortableItemResult_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				1612,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<NotifyItemChangeData> messageWrapper = MessageWrapperPool<NotifyItemChangeData>.Get();
					messageWrapper.Init(session, notifyItemChange_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				1613,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<NotifyItemRemoveData> messageWrapper = MessageWrapperPool<NotifyItemRemoveData>.Get();
					messageWrapper.Init(session, notifyItemRemove_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				1614,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<NotifyBasicItemChangeData> messageWrapper = MessageWrapperPool<NotifyBasicItemChangeData>.Get();
					messageWrapper.Init(session, notifyBasicItemChange_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				1615,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<NotifyItemDebtsData> messageWrapper = MessageWrapperPool<NotifyItemDebtsData>.Get();
					messageWrapper.Init(session, notifyItemDebts_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				1616,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<NotifyItemCdInfoData> messageWrapper = MessageWrapperPool<NotifyItemCdInfoData>.Get();
					messageWrapper.Init(session, notifyItemCdInfo_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				1617,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<NotifyUpdatePortableItemData> messageWrapper = MessageWrapperPool<NotifyUpdatePortableItemData>.Get();
					messageWrapper.Init(session, notifyUpdatePortableItem_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				1619,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<ViewPortableItemResultData> messageWrapper = MessageWrapperPool<ViewPortableItemResultData>.Get();
					messageWrapper.Init(session, viewPortableItemResult_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			}
		};
	}

	void SC_sellItemResult(ISession session, ref SellItemResultData message)
	{
		_SC_sellItemResult(session, ref message);
	}

	void _SC_sellItemResult(ISession session, ref SellItemResultData message)
	{
		NetProtocolHelper.endCallRequest?.Invoke(1607, message.code);
		Singleton<MsgAsyncAwaiter<SellItemResultData>>.Instance.CompleteMsgAwait(ref message);
	}

	void SC_useItemResult(ISession session, ref UseItemResultData message)
	{
		_SC_useItemResult(session, ref message);
	}

	void _SC_useItemResult(ISession session, ref UseItemResultData message)
	{
		NetProtocolHelper.endCallRequest?.Invoke(1608, message.code);
		Singleton<MsgAsyncAwaiter<UseItemResultData>>.Instance.CompleteMsgAwait(ref message);
	}

	void SC_exchangeResult(ISession session, ref ExchangeResultData message)
	{
		_SC_exchangeResult(session, ref message);
	}

	void _SC_exchangeResult(ISession session, ref ExchangeResultData message)
	{
		NetProtocolHelper.endCallRequest?.Invoke(1609, message.code);
		Singleton<MsgAsyncAwaiter<ExchangeResultData>>.Instance.CompleteMsgAwait(ref message);
	}

	void SC_exchangeBatchResult(ISession session, ref ExchangeBatchResultData message)
	{
		_SC_exchangeBatchResult(session, ref message);
	}

	void _SC_exchangeBatchResult(ISession session, ref ExchangeBatchResultData message)
	{
		NetProtocolHelper.endCallRequest?.Invoke(1610, message.code);
		Singleton<MsgAsyncAwaiter<ExchangeBatchResultData>>.Instance.CompleteMsgAwait(ref message);
	}

	void SC_setPortableItemResult(ISession session, ref SetPortableItemResultData message)
	{
		_SC_setPortableItemResult(session, ref message);
	}

	void _SC_setPortableItemResult(ISession session, ref SetPortableItemResultData message)
	{
		NetProtocolHelper.endCallRequest?.Invoke(1611, message.code);
		Singleton<MsgAsyncAwaiter<SetPortableItemResultData>>.Instance.CompleteMsgAwait(ref message);
	}

	protected void SC_notifyItemChange(ISession session, List<ItemPOD> updateList);

	protected void SC_notifyItemRemove(ISession session, List<long> removeList);

	protected void SC_notifyBasicItemChange(ISession session, Dictionary<int, int> updateList);

	protected void SC_notifyItemDebts(ISession session, Dictionary<int, int> itemDebts);

	protected void SC_notifyItemCdInfo(ISession session, Dictionary<int, long> itemCdInfo);

	protected void SC_notifyUpdatePortableItem(ISession session, long itemId);

	void SC_viewPortableItemResult(ISession session, ref ViewPortableItemResultData message)
	{
		_SC_viewPortableItemResult(session, ref message);
	}

	void _SC_viewPortableItemResult(ISession session, ref ViewPortableItemResultData message)
	{
		NetProtocolHelper.endCallRequest?.Invoke(1619, message.code);
		Singleton<MsgAsyncAwaiter<ViewPortableItemResultData>>.Instance.CompleteMsgAwait(ref message);
	}

	UniTask<SellItemResultData> CS_sellItem(List<long> itemIds, Dictionary<int, int> basicItems)
	{
		return _CS_sellItem(itemIds, basicItems);
	}

	UniTask<SellItemResultData> _CS_sellItem(List<long> itemIds, Dictionary<int, int> basicItems)
	{
		ISession session = GetSession();
		if (session == null)
		{
			return UniTask.FromResult<SellItemResultData>(default);
		}
		UniTask<SellItemResultData> result = Singleton<MsgAsyncAwaiter<SellItemResultData>>.Instance.AddMsgAwait();
		if (result.Status == UniTaskStatus.Pending)
		{
			session.SendPack(Pack_for_sellItem(itemIds, basicItems));
			NetProtocolHelper.beginCallRequest?.Invoke(1607);
		}
		return result;
	}

	static SendPackage Pack_for_sellItem(List<long> itemIds, Dictionary<int, int> basicItems)
	{
		SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
		sendPackage.Header.Messagid = 1602;
		sendPackage.StartWrite();
		SOutputStream outputStream = sendPackage.OutputStream;
		outputStream.Write_list_long(itemIds);
		outputStream.Write_map_int_int(basicItems);
		return sendPackage;
	}

	UniTask<UseItemResultData> CS_useItem(UseItemRequestPOD request)
	{
		return _CS_useItem(request);
	}

	UniTask<UseItemResultData> _CS_useItem(UseItemRequestPOD request)
	{
		ISession session = GetSession();
		if (session == null)
		{
			return UniTask.FromResult<UseItemResultData>(default);
		}
		UniTask<UseItemResultData> result = Singleton<MsgAsyncAwaiter<UseItemResultData>>.Instance.AddMsgAwait();
		if (result.Status == UniTaskStatus.Pending)
		{
			session.SendPack(Pack_for_useItem(request));
			NetProtocolHelper.beginCallRequest?.Invoke(1608);
		}
		return result;
	}

	static SendPackage Pack_for_useItem(UseItemRequestPOD request)
	{
		SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
		sendPackage.Header.Messagid = 1603;
		sendPackage.StartWrite();
		sendPackage.OutputStream.Write_pod(request);
		return sendPackage;
	}

	UniTask<ExchangeResultData> CS_exchange(int cid, int count)
	{
		return _CS_exchange(cid, count);
	}

	UniTask<ExchangeResultData> _CS_exchange(int cid, int count)
	{
		ISession session = GetSession();
		if (session == null)
		{
			return UniTask.FromResult<ExchangeResultData>(default);
		}
		UniTask<ExchangeResultData> result = Singleton<MsgAsyncAwaiter<ExchangeResultData>>.Instance.AddMsgAwait();
		if (result.Status == UniTaskStatus.Pending)
		{
			session.SendPack(Pack_for_exchange(cid, count));
			NetProtocolHelper.beginCallRequest?.Invoke(1609);
		}
		return result;
	}

	static SendPackage Pack_for_exchange(int cid, int count)
	{
		SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
		sendPackage.Header.Messagid = 1604;
		sendPackage.StartWrite();
		SOutputStream outputStream = sendPackage.OutputStream;
		outputStream.Write_int(cid);
		outputStream.Write_int(count);
		return sendPackage;
	}

	UniTask<ExchangeBatchResultData> CS_exchangeBatch(Dictionary<int, int> idCounts)
	{
		return _CS_exchangeBatch(idCounts);
	}

	UniTask<ExchangeBatchResultData> _CS_exchangeBatch(Dictionary<int, int> idCounts)
	{
		ISession session = GetSession();
		if (session == null)
		{
			return UniTask.FromResult<ExchangeBatchResultData>(default);
		}
		UniTask<ExchangeBatchResultData> result = Singleton<MsgAsyncAwaiter<ExchangeBatchResultData>>.Instance.AddMsgAwait();
		if (result.Status == UniTaskStatus.Pending)
		{
			session.SendPack(Pack_for_exchangeBatch(idCounts));
			NetProtocolHelper.beginCallRequest?.Invoke(1610);
		}
		return result;
	}

	static SendPackage Pack_for_exchangeBatch(Dictionary<int, int> idCounts)
	{
		SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
		sendPackage.Header.Messagid = 1605;
		sendPackage.StartWrite();
		sendPackage.OutputStream.Write_map_int_int(idCounts);
		return sendPackage;
	}

	UniTask<SetPortableItemResultData> CS_setPortableItem(long itemId)
	{
		return _CS_setPortableItem(itemId);
	}

	UniTask<SetPortableItemResultData> _CS_setPortableItem(long itemId)
	{
		ISession session = GetSession();
		if (session == null)
		{
			return UniTask.FromResult<SetPortableItemResultData>(default);
		}
		UniTask<SetPortableItemResultData> result = Singleton<MsgAsyncAwaiter<SetPortableItemResultData>>.Instance.AddMsgAwait();
		if (result.Status == UniTaskStatus.Pending)
		{
			session.SendPack(Pack_for_setPortableItem(itemId));
			NetProtocolHelper.beginCallRequest?.Invoke(1611);
		}
		return result;
	}

	static SendPackage Pack_for_setPortableItem(long itemId)
	{
		SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
		sendPackage.Header.Messagid = 1606;
		sendPackage.StartWrite();
		sendPackage.OutputStream.Write_long(itemId);
		return sendPackage;
	}

	UniTask<ViewPortableItemResultData> CS_viewPortableItem(long itemId)
	{
		return _CS_viewPortableItem(itemId);
	}

	UniTask<ViewPortableItemResultData> _CS_viewPortableItem(long itemId)
	{
		ISession session = GetSession();
		if (session == null)
		{
			return UniTask.FromResult<ViewPortableItemResultData>(default);
		}
		UniTask<ViewPortableItemResultData> result = Singleton<MsgAsyncAwaiter<ViewPortableItemResultData>>.Instance.AddMsgAwait();
		if (result.Status == UniTaskStatus.Pending)
		{
			session.SendPack(Pack_for_viewPortableItem(itemId));
			NetProtocolHelper.beginCallRequest?.Invoke(1619);
		}
		return result;
	}

	static SendPackage Pack_for_viewPortableItem(long itemId)
	{
		SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
		sendPackage.Header.Messagid = 1618;
		sendPackage.StartWrite();
		sendPackage.OutputStream.Write_long(itemId);
		return sendPackage;
	}
}
