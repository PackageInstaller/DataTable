using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GamePlay;
using NetProtocol.POD;

namespace NetProtocol.Server;

public interface SNetItem : INetServerModule
{
	public class SellItemResult : MessageResult
	{
		public SellItemResult(Task<SellItemResult> future)
			: base(future)
		{
		}

		public SellItemResult(int code)
			: base(code)
		{
		}

		public new SellItemResult SetDelayCall(Action delayCall)
		{
			base.SetDelayCall(delayCall);
			return this;
		}

		public override MessageResult GetFutureResult(Task task)
		{
			return ((Task<SellItemResult>)task).Result;
		}

		public override int GetMessageId()
		{
			return 1607;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 1607;
			sendPackage.StartWrite();
			sendPackage.OutputStream.Write_int(code);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Item.SC_sellItemResult { ");
			stringBuilder.Append("code=");
			stringBuilder.Append(code);
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class UseItemResult : MessageResult
	{
		private UseItemResultPOD result;

		public UseItemResult(Task<UseItemResult> future)
			: base(future)
		{
		}

		public UseItemResult(int code)
			: base(code)
		{
		}

		public new UseItemResult SetDelayCall(Action delayCall)
		{
			base.SetDelayCall(delayCall);
			return this;
		}

		internal UseItemResult(int code, UseItemResultPOD result)
		{
			base.code = code;
			this.result = result;
		}

		public override MessageResult GetFutureResult(Task task)
		{
			return ((Task<UseItemResult>)task).Result;
		}

		public override int GetMessageId()
		{
			return 1608;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 1608;
			sendPackage.StartWrite();
			SOutputStream outputStream = sendPackage.OutputStream;
			outputStream.Write_int(code);
			outputStream.Write_pod(result);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Item.SC_useItemResult { ");
			stringBuilder.Append("code=");
			stringBuilder.Append(code);
			stringBuilder.Append(", result=");
			stringBuilder.Append(result);
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class ExchangeResult : MessageResult
	{
		private bool success;

		private List<ItemShowPOD> showItems;

		private Dictionary<int, int> exchangeRecords;

		private float critMultiple;

		public ExchangeResult(Task<ExchangeResult> future)
			: base(future)
		{
		}

		public ExchangeResult(int code)
			: base(code)
		{
		}

		public new ExchangeResult SetDelayCall(Action delayCall)
		{
			base.SetDelayCall(delayCall);
			return this;
		}

		internal ExchangeResult(int code, bool success, List<ItemShowPOD> showItems, Dictionary<int, int> exchangeRecords, float critMultiple)
		{
			base.code = code;
			this.success = success;
			this.showItems = ((showItems == null) ? null : new List<ItemShowPOD>(showItems));
			this.exchangeRecords = ((exchangeRecords == null) ? null : new Dictionary<int, int>(exchangeRecords));
			this.critMultiple = critMultiple;
		}

		public override MessageResult GetFutureResult(Task task)
		{
			return ((Task<ExchangeResult>)task).Result;
		}

		public override int GetMessageId()
		{
			return 1609;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 1609;
			sendPackage.StartWrite();
			SOutputStream outputStream = sendPackage.OutputStream;
			outputStream.Write_int(code);
			outputStream.Write_boolean(success);
			outputStream.Write_list_pod(showItems);
			outputStream.Write_map_int_int(exchangeRecords);
			outputStream.Write_float(critMultiple);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Item.SC_exchangeResult { ");
			stringBuilder.Append("code=");
			stringBuilder.Append(code);
			stringBuilder.Append(", success=");
			stringBuilder.Append(success);
			stringBuilder.Append(", showItems=");
			stringBuilder.Append(ListExtensions.ToString(showItems));
			stringBuilder.Append(", exchangeRecords=");
			stringBuilder.Append(DictionaryExtensions.ToString(exchangeRecords));
			stringBuilder.Append(", critMultiple=");
			stringBuilder.Append(critMultiple);
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class ExchangeBatchResult : MessageResult
	{
		private Dictionary<int, int> successInfo;

		private List<ItemShowPOD> showItems;

		private Dictionary<int, int> exchangeRecords;

		public ExchangeBatchResult(Task<ExchangeBatchResult> future)
			: base(future)
		{
		}

		public ExchangeBatchResult(int code)
			: base(code)
		{
		}

		public new ExchangeBatchResult SetDelayCall(Action delayCall)
		{
			base.SetDelayCall(delayCall);
			return this;
		}

		internal ExchangeBatchResult(int code, Dictionary<int, int> successInfo, List<ItemShowPOD> showItems, Dictionary<int, int> exchangeRecords)
		{
			base.code = code;
			this.successInfo = ((successInfo == null) ? null : new Dictionary<int, int>(successInfo));
			this.showItems = ((showItems == null) ? null : new List<ItemShowPOD>(showItems));
			this.exchangeRecords = ((exchangeRecords == null) ? null : new Dictionary<int, int>(exchangeRecords));
		}

		public override MessageResult GetFutureResult(Task task)
		{
			return ((Task<ExchangeBatchResult>)task).Result;
		}

		public override int GetMessageId()
		{
			return 1610;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 1610;
			sendPackage.StartWrite();
			SOutputStream outputStream = sendPackage.OutputStream;
			outputStream.Write_int(code);
			outputStream.Write_map_int_int(successInfo);
			outputStream.Write_list_pod(showItems);
			outputStream.Write_map_int_int(exchangeRecords);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Item.SC_exchangeBatchResult { ");
			stringBuilder.Append("code=");
			stringBuilder.Append(code);
			stringBuilder.Append(", successInfo=");
			stringBuilder.Append(DictionaryExtensions.ToString(successInfo));
			stringBuilder.Append(", showItems=");
			stringBuilder.Append(ListExtensions.ToString(showItems));
			stringBuilder.Append(", exchangeRecords=");
			stringBuilder.Append(DictionaryExtensions.ToString(exchangeRecords));
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class SetPortableItemResult : MessageResult
	{
		public SetPortableItemResult(Task<SetPortableItemResult> future)
			: base(future)
		{
		}

		public SetPortableItemResult(int code)
			: base(code)
		{
		}

		public new SetPortableItemResult SetDelayCall(Action delayCall)
		{
			base.SetDelayCall(delayCall);
			return this;
		}

		public override MessageResult GetFutureResult(Task task)
		{
			return ((Task<SetPortableItemResult>)task).Result;
		}

		public override int GetMessageId()
		{
			return 1611;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 1611;
			sendPackage.StartWrite();
			sendPackage.OutputStream.Write_int(code);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Item.SC_setPortableItemResult { ");
			stringBuilder.Append("code=");
			stringBuilder.Append(code);
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class NotifyItemChange : MessageNotify
	{
		private List<ItemPOD> updateList;

		public NotifyItemChange(List<ItemPOD> updateList)
		{
			this.updateList = ((updateList == null) ? null : new List<ItemPOD>(updateList));
		}

		public override int GetMessageId()
		{
			return 1612;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 1612;
			sendPackage.StartWrite();
			sendPackage.OutputStream.Write_list_pod(updateList);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Item.SC_notifyItemChange { ");
			stringBuilder.Append("updateList=");
			stringBuilder.Append(ListExtensions.ToString(updateList));
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class NotifyItemRemove : MessageNotify
	{
		private List<long> removeList;

		public NotifyItemRemove(List<long> removeList)
		{
			this.removeList = ((removeList == null) ? null : new List<long>(removeList));
		}

		public override int GetMessageId()
		{
			return 1613;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 1613;
			sendPackage.StartWrite();
			sendPackage.OutputStream.Write_list_long(removeList);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Item.SC_notifyItemRemove { ");
			stringBuilder.Append("removeList=");
			stringBuilder.Append(ListExtensions.ToString(removeList));
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class NotifyBasicItemChange : MessageNotify
	{
		private Dictionary<int, int> updateList;

		public NotifyBasicItemChange(Dictionary<int, int> updateList)
		{
			this.updateList = ((updateList == null) ? null : new Dictionary<int, int>(updateList));
		}

		public override int GetMessageId()
		{
			return 1614;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 1614;
			sendPackage.StartWrite();
			sendPackage.OutputStream.Write_map_int_int(updateList);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Item.SC_notifyBasicItemChange { ");
			stringBuilder.Append("updateList=");
			stringBuilder.Append(DictionaryExtensions.ToString(updateList));
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class NotifyItemDebts : MessageNotify
	{
		private Dictionary<int, int> itemDebts;

		public NotifyItemDebts(Dictionary<int, int> itemDebts)
		{
			this.itemDebts = ((itemDebts == null) ? null : new Dictionary<int, int>(itemDebts));
		}

		public override int GetMessageId()
		{
			return 1615;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 1615;
			sendPackage.StartWrite();
			sendPackage.OutputStream.Write_map_int_int(itemDebts);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Item.SC_notifyItemDebts { ");
			stringBuilder.Append("itemDebts=");
			stringBuilder.Append(DictionaryExtensions.ToString(itemDebts));
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class NotifyItemCdInfo : MessageNotify
	{
		private Dictionary<int, long> itemCdInfo;

		public NotifyItemCdInfo(Dictionary<int, long> itemCdInfo)
		{
			this.itemCdInfo = ((itemCdInfo == null) ? null : new Dictionary<int, long>(itemCdInfo));
		}

		public override int GetMessageId()
		{
			return 1616;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 1616;
			sendPackage.StartWrite();
			sendPackage.OutputStream.Write_map_int_long(itemCdInfo);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Item.SC_notifyItemCdInfo { ");
			stringBuilder.Append("itemCdInfo=");
			stringBuilder.Append(DictionaryExtensions.ToString(itemCdInfo));
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class NotifyUpdatePortableItem : MessageNotify
	{
		private long itemId;

		public NotifyUpdatePortableItem(long itemId)
		{
			this.itemId = itemId;
		}

		public override int GetMessageId()
		{
			return 1617;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 1617;
			sendPackage.StartWrite();
			sendPackage.OutputStream.Write_long(itemId);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Item.SC_notifyUpdatePortableItem { ");
			stringBuilder.Append("itemId=");
			stringBuilder.Append(itemId);
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class ViewPortableItemResult : MessageResult
	{
		public ViewPortableItemResult(Task<ViewPortableItemResult> future)
			: base(future)
		{
		}

		public ViewPortableItemResult(int code)
			: base(code)
		{
		}

		public new ViewPortableItemResult SetDelayCall(Action delayCall)
		{
			base.SetDelayCall(delayCall);
			return this;
		}

		public override MessageResult GetFutureResult(Task task)
		{
			return ((Task<ViewPortableItemResult>)task).Result;
		}

		public override int GetMessageId()
		{
			return 1619;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 1619;
			sendPackage.StartWrite();
			sendPackage.OutputStream.Write_int(code);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Item.SC_viewPortableItemResult { ");
			stringBuilder.Append("code=");
			stringBuilder.Append(code);
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	private class SellItemRequest : IReceiveMessage, IMessage
	{
		internal List<long> itemIds;

		internal Dictionary<int, int> basicItems;

		public void FromPackage(ReceivePackage package)
		{
			SInputStream inputStream = package.InputStream;
			itemIds = (inputStream.HasRemaining() ? inputStream.Read_list_long() : null);
			basicItems = (inputStream.HasRemaining() ? inputStream.Read_map_int_int() : null);
		}

		public int GetMessageId()
		{
			return 1602;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Item.sellItem");
			stringBuilder.Append(", itemIds=");
			stringBuilder.Append(ListExtensions.ToString(itemIds));
			stringBuilder.Append(", basicItems=");
			stringBuilder.Append(DictionaryExtensions.ToString(basicItems));
			return stringBuilder.ToString();
		}
	}

	private class UseItemRequest : IReceiveMessage, IMessage
	{
		internal UseItemRequestPOD request;

		public void FromPackage(ReceivePackage package)
		{
			SInputStream inputStream = package.InputStream;
			request = (inputStream.HasRemaining() ? inputStream.Read_pod(UseItemRequestPOD.DynamicFactory) : null);
		}

		public int GetMessageId()
		{
			return 1603;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Item.useItem");
			stringBuilder.Append(", request=");
			stringBuilder.Append(request);
			return stringBuilder.ToString();
		}
	}

	private class ExchangeRequest : IReceiveMessage, IMessage
	{
		internal int cid;

		internal int count;

		public void FromPackage(ReceivePackage package)
		{
			SInputStream inputStream = package.InputStream;
			cid = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
			count = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
		}

		public int GetMessageId()
		{
			return 1604;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Item.exchange");
			stringBuilder.Append(", cid=");
			stringBuilder.Append(cid);
			stringBuilder.Append(", count=");
			stringBuilder.Append(count);
			return stringBuilder.ToString();
		}
	}

	private class ExchangeBatchRequest : IReceiveMessage, IMessage
	{
		internal Dictionary<int, int> idCounts;

		public void FromPackage(ReceivePackage package)
		{
			SInputStream inputStream = package.InputStream;
			idCounts = (inputStream.HasRemaining() ? inputStream.Read_map_int_int() : null);
		}

		public int GetMessageId()
		{
			return 1605;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Item.exchangeBatch");
			stringBuilder.Append(", idCounts=");
			stringBuilder.Append(DictionaryExtensions.ToString(idCounts));
			return stringBuilder.ToString();
		}
	}

	private class SetPortableItemRequest : IReceiveMessage, IMessage
	{
		internal long itemId;

		public void FromPackage(ReceivePackage package)
		{
			SInputStream inputStream = package.InputStream;
			itemId = (inputStream.HasRemaining() ? inputStream.Read_long() : 0);
		}

		public int GetMessageId()
		{
			return 1606;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Item.setPortableItem");
			stringBuilder.Append(", itemId=");
			stringBuilder.Append(itemId);
			return stringBuilder.ToString();
		}
	}

	private class ViewPortableItemRequest : IReceiveMessage, IMessage
	{
		internal long itemId;

		public void FromPackage(ReceivePackage package)
		{
			SInputStream inputStream = package.InputStream;
			itemId = (inputStream.HasRemaining() ? inputStream.Read_long() : 0);
		}

		public int GetMessageId()
		{
			return 1618;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Item.viewPortableItem");
			stringBuilder.Append(", itemId=");
			stringBuilder.Append(itemId);
			return stringBuilder.ToString();
		}
	}

	Dictionary<int, MessageHandler> INetServerModule.GetModuleFunction()
	{
		return new Dictionary<int, MessageHandler>
		{
			{
				1602,
				(ISession session, IReceiveMessage data) =>
				{
					SellItemRequest sellItemRequest = (SellItemRequest)data;
					return CS_sellItem(session, sellItemRequest.itemIds, sellItemRequest.basicItems);
				}
			},
			{
				1603,
				(ISession session, IReceiveMessage data) =>
				{
					UseItemRequest useItemRequest = (UseItemRequest)data;
					return CS_useItem(session, useItemRequest.request);
				}
			},
			{
				1604,
				(ISession session, IReceiveMessage data) =>
				{
					ExchangeRequest exchangeRequest = (ExchangeRequest)data;
					return CS_exchange(session, exchangeRequest.cid, exchangeRequest.count);
				}
			},
			{
				1605,
				(ISession session, IReceiveMessage data) =>
				{
					ExchangeBatchRequest exchangeBatchRequest = (ExchangeBatchRequest)data;
					return CS_exchangeBatch(session, exchangeBatchRequest.idCounts);
				}
			},
			{
				1606,
				(ISession session, IReceiveMessage data) =>
				{
					SetPortableItemRequest setPortableItemRequest = (SetPortableItemRequest)data;
					return CS_setPortableItem(session, setPortableItemRequest.itemId);
				}
			},
			{
				1618,
				(ISession session, IReceiveMessage data) =>
				{
					ViewPortableItemRequest viewPortableItemRequest = (ViewPortableItemRequest)data;
					return CS_viewPortableItem(session, viewPortableItemRequest.itemId);
				}
			}
		};
	}

	Dictionary<int, Func<IReceiveMessage>> INetServerModule.GetModuleRequest()
	{
		return new Dictionary<int, Func<IReceiveMessage>>
		{
			{
				1602,
				() => new SellItemRequest()
			},
			{
				1603,
				() => new UseItemRequest()
			},
			{
				1604,
				() => new ExchangeRequest()
			},
			{
				1605,
				() => new ExchangeBatchRequest()
			},
			{
				1606,
				() => new SetPortableItemRequest()
			},
			{
				1618,
				() => new ViewPortableItemRequest()
			}
		};
	}

	protected SellItemResult CS_sellItem(ISession session, List<long> itemIds, Dictionary<int, int> basicItems);

	protected UseItemResult CS_useItem(ISession session, UseItemRequestPOD request);

	protected ExchangeResult CS_exchange(ISession session, int cid, int count);

	protected ExchangeBatchResult CS_exchangeBatch(ISession session, Dictionary<int, int> idCounts);

	protected SetPortableItemResult CS_setPortableItem(ISession session, long itemId);

	protected ViewPortableItemResult CS_viewPortableItem(ISession session, long itemId);

	SellItemResult SC_sellItemResult(Task<SellItemResult> future)
	{
		return new SellItemResult(future);
	}

	SellItemResult SC_sellItemResult(int code)
	{
		return new SellItemResult(code);
	}

	UseItemResult SC_useItemResult(Task<UseItemResult> future)
	{
		return new UseItemResult(future);
	}

	UseItemResult SC_useItemResult(int code, UseItemResultPOD result)
	{
		return new UseItemResult(code, result);
	}

	UseItemResult SC_useItemResult(int code)
	{
		return new UseItemResult(code);
	}

	ExchangeResult SC_exchangeResult(Task<ExchangeResult> future)
	{
		return new ExchangeResult(future);
	}

	ExchangeResult SC_exchangeResult(int code, bool success, List<ItemShowPOD> showItems, Dictionary<int, int> exchangeRecords, float critMultiple)
	{
		return new ExchangeResult(code, success, showItems, exchangeRecords, critMultiple);
	}

	ExchangeResult SC_exchangeResult(int code)
	{
		return new ExchangeResult(code);
	}

	ExchangeBatchResult SC_exchangeBatchResult(Task<ExchangeBatchResult> future)
	{
		return new ExchangeBatchResult(future);
	}

	ExchangeBatchResult SC_exchangeBatchResult(int code, Dictionary<int, int> successInfo, List<ItemShowPOD> showItems, Dictionary<int, int> exchangeRecords)
	{
		return new ExchangeBatchResult(code, successInfo, showItems, exchangeRecords);
	}

	ExchangeBatchResult SC_exchangeBatchResult(int code)
	{
		return new ExchangeBatchResult(code);
	}

	SetPortableItemResult SC_setPortableItemResult(Task<SetPortableItemResult> future)
	{
		return new SetPortableItemResult(future);
	}

	SetPortableItemResult SC_setPortableItemResult(int code)
	{
		return new SetPortableItemResult(code);
	}

	bool SC_notifyItemChange(ISession session, List<ItemPOD> updateList)
	{
		return NetProtocolHelper.SendMessage(session, new NotifyItemChange(updateList));
	}

	void SC_notifyItemChange_Broadcast(List<ISession> sessions, List<ItemPOD> updateList)
	{
		NetProtocolHelper.BroadcastMessage(sessions, new NotifyItemChange(updateList));
	}

	bool SC_notifyItemRemove(ISession session, List<long> removeList)
	{
		return NetProtocolHelper.SendMessage(session, new NotifyItemRemove(removeList));
	}

	void SC_notifyItemRemove_Broadcast(List<ISession> sessions, List<long> removeList)
	{
		NetProtocolHelper.BroadcastMessage(sessions, new NotifyItemRemove(removeList));
	}

	bool SC_notifyBasicItemChange(ISession session, Dictionary<int, int> updateList)
	{
		return NetProtocolHelper.SendMessage(session, new NotifyBasicItemChange(updateList));
	}

	void SC_notifyBasicItemChange_Broadcast(List<ISession> sessions, Dictionary<int, int> updateList)
	{
		NetProtocolHelper.BroadcastMessage(sessions, new NotifyBasicItemChange(updateList));
	}

	bool SC_notifyItemDebts(ISession session, Dictionary<int, int> itemDebts)
	{
		return NetProtocolHelper.SendMessage(session, new NotifyItemDebts(itemDebts));
	}

	void SC_notifyItemDebts_Broadcast(List<ISession> sessions, Dictionary<int, int> itemDebts)
	{
		NetProtocolHelper.BroadcastMessage(sessions, new NotifyItemDebts(itemDebts));
	}

	bool SC_notifyItemCdInfo(ISession session, Dictionary<int, long> itemCdInfo)
	{
		return NetProtocolHelper.SendMessage(session, new NotifyItemCdInfo(itemCdInfo));
	}

	void SC_notifyItemCdInfo_Broadcast(List<ISession> sessions, Dictionary<int, long> itemCdInfo)
	{
		NetProtocolHelper.BroadcastMessage(sessions, new NotifyItemCdInfo(itemCdInfo));
	}

	bool SC_notifyUpdatePortableItem(ISession session, long itemId)
	{
		return NetProtocolHelper.SendMessage(session, new NotifyUpdatePortableItem(itemId));
	}

	void SC_notifyUpdatePortableItem_Broadcast(List<ISession> sessions, long itemId)
	{
		NetProtocolHelper.BroadcastMessage(sessions, new NotifyUpdatePortableItem(itemId));
	}

	ViewPortableItemResult SC_viewPortableItemResult(Task<ViewPortableItemResult> future)
	{
		return new ViewPortableItemResult(future);
	}

	ViewPortableItemResult SC_viewPortableItemResult(int code)
	{
		return new ViewPortableItemResult(code);
	}
}
