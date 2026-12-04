using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GamePlay;
using NetProtocol.POD;

namespace NetProtocol.Server;

public interface SNetOpEventGachaPool : INetServerModule
{
	public class DrawResult : MessageResult
	{
		private int awardsId;

		private List<ItemShowPOD> list;

		private OperationEventDataPOD pod;

		public DrawResult(Task<DrawResult> future)
			: base(future)
		{
		}

		public DrawResult(int code)
			: base(code)
		{
		}

		public new DrawResult SetDelayCall(Action delayCall)
		{
			base.SetDelayCall(delayCall);
			return this;
		}

		internal DrawResult(int code, int awardsId, List<ItemShowPOD> list, OperationEventDataPOD pod)
		{
			base.code = code;
			this.awardsId = awardsId;
			this.list = ((list == null) ? null : new List<ItemShowPOD>(list));
			this.pod = pod;
		}

		public override MessageResult GetFutureResult(Task task)
		{
			return ((Task<DrawResult>)task).Result;
		}

		public override int GetMessageId()
		{
			return 10203;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 10203;
			sendPackage.StartWrite();
			SOutputStream outputStream = sendPackage.OutputStream;
			outputStream.Write_int(code);
			outputStream.Write_int(awardsId);
			outputStream.Write_list_pod(list);
			outputStream.Write_pod(pod);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("OpEventGachaPool.SC_drawResult { ");
			stringBuilder.Append("code=");
			stringBuilder.Append(code);
			stringBuilder.Append(", awardsId=");
			stringBuilder.Append(awardsId);
			stringBuilder.Append(", list=");
			stringBuilder.Append(ListExtensions.ToString(list));
			stringBuilder.Append(", pod=");
			stringBuilder.Append(pod);
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class RefreshResult : MessageResult
	{
		private OperationEventDataPOD pod;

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

		internal RefreshResult(int code, OperationEventDataPOD pod)
		{
			base.code = code;
			this.pod = pod;
		}

		public override MessageResult GetFutureResult(Task task)
		{
			return ((Task<RefreshResult>)task).Result;
		}

		public override int GetMessageId()
		{
			return 10205;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 10205;
			sendPackage.StartWrite();
			SOutputStream outputStream = sendPackage.OutputStream;
			outputStream.Write_int(code);
			outputStream.Write_pod(pod);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("OpEventGachaPool.SC_refreshResult { ");
			stringBuilder.Append("code=");
			stringBuilder.Append(code);
			stringBuilder.Append(", pod=");
			stringBuilder.Append(pod);
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	private class DrawRequest : IReceiveMessage, IMessage
	{
		internal int eventId;

		public void FromPackage(ReceivePackage package)
		{
			SInputStream inputStream = package.InputStream;
			eventId = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
		}

		public int GetMessageId()
		{
			return 10202;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("OpEventGachaPool.draw");
			stringBuilder.Append(", eventId=");
			stringBuilder.Append(eventId);
			return stringBuilder.ToString();
		}
	}

	private class RefreshRequest : IReceiveMessage, IMessage
	{
		internal int eventId;

		public void FromPackage(ReceivePackage package)
		{
			SInputStream inputStream = package.InputStream;
			eventId = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
		}

		public int GetMessageId()
		{
			return 10204;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("OpEventGachaPool.refresh");
			stringBuilder.Append(", eventId=");
			stringBuilder.Append(eventId);
			return stringBuilder.ToString();
		}
	}

	Dictionary<int, MessageHandler> INetServerModule.GetModuleFunction()
	{
		return new Dictionary<int, MessageHandler>
		{
			{
				10202,
				(ISession session, IReceiveMessage data) =>
				{
					DrawRequest drawRequest = (DrawRequest)data;
					return CS_draw(session, drawRequest.eventId);
				}
			},
			{
				10204,
				(ISession session, IReceiveMessage data) =>
				{
					RefreshRequest refreshRequest = (RefreshRequest)data;
					return CS_refresh(session, refreshRequest.eventId);
				}
			}
		};
	}

	Dictionary<int, Func<IReceiveMessage>> INetServerModule.GetModuleRequest()
	{
		return new Dictionary<int, Func<IReceiveMessage>>
		{
			{
				10202,
				() => new DrawRequest()
			},
			{
				10204,
				() => new RefreshRequest()
			}
		};
	}

	protected DrawResult CS_draw(ISession session, int eventId);

	protected RefreshResult CS_refresh(ISession session, int eventId);

	DrawResult SC_drawResult(Task<DrawResult> future)
	{
		return new DrawResult(future);
	}

	DrawResult SC_drawResult(int code, int awardsId, List<ItemShowPOD> list, OperationEventDataPOD pod)
	{
		return new DrawResult(code, awardsId, list, pod);
	}

	DrawResult SC_drawResult(int code)
	{
		return new DrawResult(code);
	}

	RefreshResult SC_refreshResult(Task<RefreshResult> future)
	{
		return new RefreshResult(future);
	}

	RefreshResult SC_refreshResult(int code, OperationEventDataPOD pod)
	{
		return new RefreshResult(code, pod);
	}

	RefreshResult SC_refreshResult(int code)
	{
		return new RefreshResult(code);
	}
}
