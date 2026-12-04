using System.Collections.Generic;
using System.Text;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GamePlay;
using NetProtocol.POD;

namespace NetProtocol.Client;

public interface CNetShop : INetClientModule
{
	public struct BuyResultData : IReceiveMessage, IMessage
	{
		private int? _code;

		public int shopCid;

		public int index;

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
			shopCid = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
			index = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
		}

		public int GetMessageId()
		{
			return 1904;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Shop.buyResult");
			stringBuilder.Append(", code=");
			stringBuilder.Append(code);
			stringBuilder.Append(", shopCid=");
			stringBuilder.Append(shopCid);
			stringBuilder.Append(", index=");
			stringBuilder.Append(index);
			return stringBuilder.ToString();
		}
	}

	public struct RefreshResultData : IReceiveMessage, IMessage
	{
		private int? _code;

		public int shopCid;

		public int type;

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
			shopCid = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
			type = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
		}

		public int GetMessageId()
		{
			return 1905;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Shop.refreshResult");
			stringBuilder.Append(", code=");
			stringBuilder.Append(code);
			stringBuilder.Append(", shopCid=");
			stringBuilder.Append(shopCid);
			stringBuilder.Append(", type=");
			stringBuilder.Append(type);
			return stringBuilder.ToString();
		}
	}

	public struct UpdateShopData : IReceiveMessage, IMessage
	{
		public ShopPOD shop;

		public void FromPackage(ReceivePackage _package)
		{
			SInputStream inputStream = _package.InputStream;
			shop = (inputStream.HasRemaining() ? inputStream.Read_pod(ShopPOD.DynamicFactory) : null);
		}

		public int GetMessageId()
		{
			return 1906;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Shop.updateShop");
			stringBuilder.Append(", shop=");
			stringBuilder.Append(shop);
			return stringBuilder.ToString();
		}
	}

	ISession GetSession();

	Dictionary<int, Package2MessageWrapper> INetClientModule.GetModuleFunction()
	{
		MessageWrapper.MessageFunction buyResult_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<BuyResultData> messageWrapper = (MessageWrapper<BuyResultData>)wrapper;
			SC_buyResult(session, ref messageWrapper.message);
			MessageWrapperPool<BuyResultData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction refreshResult_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<RefreshResultData> messageWrapper = (MessageWrapper<RefreshResultData>)wrapper;
			SC_refreshResult(session, ref messageWrapper.message);
			MessageWrapperPool<RefreshResultData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction updateShop_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<UpdateShopData> messageWrapper = (MessageWrapper<UpdateShopData>)wrapper;
			SC_updateShop(session, messageWrapper.message.shop);
			MessageWrapperPool<UpdateShopData>.Put(messageWrapper);
		};
		return new Dictionary<int, Package2MessageWrapper>
		{
			{
				1904,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<BuyResultData> messageWrapper = MessageWrapperPool<BuyResultData>.Get();
					messageWrapper.Init(session, buyResult_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				1905,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<RefreshResultData> messageWrapper = MessageWrapperPool<RefreshResultData>.Get();
					messageWrapper.Init(session, refreshResult_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				1906,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<UpdateShopData> messageWrapper = MessageWrapperPool<UpdateShopData>.Get();
					messageWrapper.Init(session, updateShop_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			}
		};
	}

	void SC_buyResult(ISession session, ref BuyResultData message)
	{
		_SC_buyResult(session, ref message);
	}

	void _SC_buyResult(ISession session, ref BuyResultData message)
	{
		NetProtocolHelper.endCallRequest?.Invoke(1904, message.code);
		Singleton<MsgAsyncAwaiter<BuyResultData>>.Instance.CompleteMsgAwait(ref message);
	}

	void SC_refreshResult(ISession session, ref RefreshResultData message)
	{
		_SC_refreshResult(session, ref message);
	}

	void _SC_refreshResult(ISession session, ref RefreshResultData message)
	{
		NetProtocolHelper.endCallRequest?.Invoke(1905, message.code);
		Singleton<MsgAsyncAwaiter<RefreshResultData>>.Instance.CompleteMsgAwait(ref message);
	}

	protected void SC_updateShop(ISession session, ShopPOD shop);

	UniTask<BuyResultData> CS_buy(int shopCid, int index)
	{
		return _CS_buy(shopCid, index);
	}

	UniTask<BuyResultData> _CS_buy(int shopCid, int index)
	{
		ISession session = GetSession();
		if (session == null)
		{
			return UniTask.FromResult<BuyResultData>(default);
		}
		UniTask<BuyResultData> result = Singleton<MsgAsyncAwaiter<BuyResultData>>.Instance.AddMsgAwait();
		if (result.Status == UniTaskStatus.Pending)
		{
			session.SendPack(Pack_for_buy(shopCid, index));
			NetProtocolHelper.beginCallRequest?.Invoke(1904);
		}
		return result;
	}

	static SendPackage Pack_for_buy(int shopCid, int index)
	{
		SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
		sendPackage.Header.Messagid = 1902;
		sendPackage.StartWrite();
		SOutputStream outputStream = sendPackage.OutputStream;
		outputStream.Write_int(shopCid);
		outputStream.Write_int(index);
		return sendPackage;
	}

	UniTask<RefreshResultData> CS_refresh(int shopCid, int type)
	{
		return _CS_refresh(shopCid, type);
	}

	UniTask<RefreshResultData> _CS_refresh(int shopCid, int type)
	{
		ISession session = GetSession();
		if (session == null)
		{
			return UniTask.FromResult<RefreshResultData>(default);
		}
		UniTask<RefreshResultData> result = Singleton<MsgAsyncAwaiter<RefreshResultData>>.Instance.AddMsgAwait();
		if (result.Status == UniTaskStatus.Pending)
		{
			session.SendPack(Pack_for_refresh(shopCid, type));
			NetProtocolHelper.beginCallRequest?.Invoke(1905);
		}
		return result;
	}

	static SendPackage Pack_for_refresh(int shopCid, int type)
	{
		SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
		sendPackage.Header.Messagid = 1903;
		sendPackage.StartWrite();
		SOutputStream outputStream = sendPackage.OutputStream;
		outputStream.Write_int(shopCid);
		outputStream.Write_int(type);
		return sendPackage;
	}
}
