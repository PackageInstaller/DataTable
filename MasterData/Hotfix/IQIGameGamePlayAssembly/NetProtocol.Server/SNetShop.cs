using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GamePlay;
using NetProtocol.POD;

namespace NetProtocol.Server;

public interface SNetShop : INetServerModule
{
	public class BuyResult : MessageResult
	{
		private int shopCid;

		private int index;

		public BuyResult(Task<BuyResult> future)
			: base(future)
		{
		}

		public BuyResult(int code)
			: base(code)
		{
		}

		public new BuyResult SetDelayCall(Action delayCall)
		{
			base.SetDelayCall(delayCall);
			return this;
		}

		internal BuyResult(int code, int shopCid, int index)
		{
			base.code = code;
			this.shopCid = shopCid;
			this.index = index;
		}

		public override MessageResult GetFutureResult(Task task)
		{
			return ((Task<BuyResult>)task).Result;
		}

		public override int GetMessageId()
		{
			return 1904;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 1904;
			sendPackage.StartWrite();
			SOutputStream outputStream = sendPackage.OutputStream;
			outputStream.Write_int(code);
			outputStream.Write_int(shopCid);
			outputStream.Write_int(index);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Shop.SC_buyResult { ");
			stringBuilder.Append("code=");
			stringBuilder.Append(code);
			stringBuilder.Append(", shopCid=");
			stringBuilder.Append(shopCid);
			stringBuilder.Append(", index=");
			stringBuilder.Append(index);
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class RefreshResult : MessageResult
	{
		private int shopCid;

		private int type;

		public RefreshResult(Task<RefreshResult> future)
			: base(future)
		{
		}

		public RefreshResult(int code)
			: base(code)
		{
		}

		public new RefreshResult SetDelayCall(Action delayCall)
		{
			base.SetDelayCall(delayCall);
			return this;
		}

		internal RefreshResult(int code, int shopCid, int type)
		{
			base.code = code;
			this.shopCid = shopCid;
			this.type = type;
		}

		public override MessageResult GetFutureResult(Task task)
		{
			return ((Task<RefreshResult>)task).Result;
		}

		public override int GetMessageId()
		{
			return 1905;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 1905;
			sendPackage.StartWrite();
			SOutputStream outputStream = sendPackage.OutputStream;
			outputStream.Write_int(code);
			outputStream.Write_int(shopCid);
			outputStream.Write_int(type);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Shop.SC_refreshResult { ");
			stringBuilder.Append("code=");
			stringBuilder.Append(code);
			stringBuilder.Append(", shopCid=");
			stringBuilder.Append(shopCid);
			stringBuilder.Append(", type=");
			stringBuilder.Append(type);
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class UpdateShop : MessageNotify
	{
		private ShopPOD shop;

		public UpdateShop(ShopPOD shop)
		{
			this.shop = shop;
		}

		public override int GetMessageId()
		{
			return 1906;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 1906;
			sendPackage.StartWrite();
			sendPackage.OutputStream.Write_pod(shop);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Shop.SC_updateShop { ");
			stringBuilder.Append("shop=");
			stringBuilder.Append(shop);
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	private class BuyRequest : IReceiveMessage, IMessage
	{
		internal int shopCid;

		internal int index;

		public void FromPackage(ReceivePackage package)
		{
			SInputStream inputStream = package.InputStream;
			shopCid = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
			index = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
		}

		public int GetMessageId()
		{
			return 1902;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Shop.buy");
			stringBuilder.Append(", shopCid=");
			stringBuilder.Append(shopCid);
			stringBuilder.Append(", index=");
			stringBuilder.Append(index);
			return stringBuilder.ToString();
		}
	}

	private class RefreshRequest : IReceiveMessage, IMessage
	{
		internal int shopCid;

		internal int type;

		public void FromPackage(ReceivePackage package)
		{
			SInputStream inputStream = package.InputStream;
			shopCid = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
			type = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
		}

		public int GetMessageId()
		{
			return 1903;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Shop.refresh");
			stringBuilder.Append(", shopCid=");
			stringBuilder.Append(shopCid);
			stringBuilder.Append(", type=");
			stringBuilder.Append(type);
			return stringBuilder.ToString();
		}
	}

	Dictionary<int, MessageHandler> INetServerModule.GetModuleFunction()
	{
		return new Dictionary<int, MessageHandler>
		{
			{
				1902,
				(ISession session, IReceiveMessage data) =>
				{
					BuyRequest buyRequest = (BuyRequest)data;
					return CS_buy(session, buyRequest.shopCid, buyRequest.index);
				}
			},
			{
				1903,
				(ISession session, IReceiveMessage data) =>
				{
					RefreshRequest refreshRequest = (RefreshRequest)data;
					return CS_refresh(session, refreshRequest.shopCid, refreshRequest.type);
				}
			}
		};
	}

	Dictionary<int, Func<IReceiveMessage>> INetServerModule.GetModuleRequest()
	{
		return new Dictionary<int, Func<IReceiveMessage>>
		{
			{
				1902,
				() => new BuyRequest()
			},
			{
				1903,
				() => new RefreshRequest()
			}
		};
	}

	protected BuyResult CS_buy(ISession session, int shopCid, int index);

	protected RefreshResult CS_refresh(ISession session, int shopCid, int type);

	BuyResult SC_buyResult(Task<BuyResult> future)
	{
		return new BuyResult(future);
	}

	BuyResult SC_buyResult(int code, int shopCid, int index)
	{
		return new BuyResult(code, shopCid, index);
	}

	BuyResult SC_buyResult(int code)
	{
		return new BuyResult(code);
	}

	RefreshResult SC_refreshResult(Task<RefreshResult> future)
	{
		return new RefreshResult(future);
	}

	RefreshResult SC_refreshResult(int code, int shopCid, int type)
	{
		return new RefreshResult(code, shopCid, type);
	}

	RefreshResult SC_refreshResult(int code)
	{
		return new RefreshResult(code);
	}

	bool SC_updateShop(ISession session, ShopPOD shop)
	{
		return NetProtocolHelper.SendMessage(session, new UpdateShop(shop));
	}

	void SC_updateShop_Broadcast(List<ISession> sessions, ShopPOD shop)
	{
		NetProtocolHelper.BroadcastMessage(sessions, new UpdateShop(shop));
	}
}
