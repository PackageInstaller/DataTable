using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GamePlay;
using NetProtocol.POD;

namespace NetProtocol.Server;

public interface SNetSkin : INetServerModule
{
	public class SetKanbanListResult : MessageResult
	{
		public SetKanbanListResult(Task<SetKanbanListResult> future)
			: base(future)
		{
		}

		public SetKanbanListResult(int code)
			: base(code)
		{
		}

		public new SetKanbanListResult SetDelayCall(Action delayCall)
		{
			base.SetDelayCall(delayCall);
			return this;
		}

		public override MessageResult GetFutureResult(Task task)
		{
			return ((Task<SetKanbanListResult>)task).Result;
		}

		public override int GetMessageId()
		{
			return 1507;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 1507;
			sendPackage.StartWrite();
			sendPackage.OutputStream.Write_int(code);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Skin.SC_setKanbanListResult { ");
			stringBuilder.Append("code=");
			stringBuilder.Append(code);
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class SetHeroSkinResult : MessageResult
	{
		public SetHeroSkinResult(Task<SetHeroSkinResult> future)
			: base(future)
		{
		}

		public SetHeroSkinResult(int code)
			: base(code)
		{
		}

		public new SetHeroSkinResult SetDelayCall(Action delayCall)
		{
			base.SetDelayCall(delayCall);
			return this;
		}

		public override MessageResult GetFutureResult(Task task)
		{
			return ((Task<SetHeroSkinResult>)task).Result;
		}

		public override int GetMessageId()
		{
			return 1508;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 1508;
			sendPackage.StartWrite();
			sendPackage.OutputStream.Write_int(code);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Skin.SC_setHeroSkinResult { ");
			stringBuilder.Append("code=");
			stringBuilder.Append(code);
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class SetSoulSkinResult : MessageResult
	{
		public SetSoulSkinResult(Task<SetSoulSkinResult> future)
			: base(future)
		{
		}

		public SetSoulSkinResult(int code)
			: base(code)
		{
		}

		public new SetSoulSkinResult SetDelayCall(Action delayCall)
		{
			base.SetDelayCall(delayCall);
			return this;
		}

		public override MessageResult GetFutureResult(Task task)
		{
			return ((Task<SetSoulSkinResult>)task).Result;
		}

		public override int GetMessageId()
		{
			return 1509;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 1509;
			sendPackage.StartWrite();
			sendPackage.OutputStream.Write_int(code);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Skin.SC_setSoulSkinResult { ");
			stringBuilder.Append("code=");
			stringBuilder.Append(code);
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class SetSoulHomeSkinResult : MessageResult
	{
		public SetSoulHomeSkinResult(Task<SetSoulHomeSkinResult> future)
			: base(future)
		{
		}

		public SetSoulHomeSkinResult(int code)
			: base(code)
		{
		}

		public new SetSoulHomeSkinResult SetDelayCall(Action delayCall)
		{
			base.SetDelayCall(delayCall);
			return this;
		}

		public override MessageResult GetFutureResult(Task task)
		{
			return ((Task<SetSoulHomeSkinResult>)task).Result;
		}

		public override int GetMessageId()
		{
			return 1510;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 1510;
			sendPackage.StartWrite();
			sendPackage.OutputStream.Write_int(code);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Skin.SC_setSoulHomeSkinResult { ");
			stringBuilder.Append("code=");
			stringBuilder.Append(code);
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class ViewSkinResult : MessageResult
	{
		public ViewSkinResult(Task<ViewSkinResult> future)
			: base(future)
		{
		}

		public ViewSkinResult(int code)
			: base(code)
		{
		}

		public new ViewSkinResult SetDelayCall(Action delayCall)
		{
			base.SetDelayCall(delayCall);
			return this;
		}

		public override MessageResult GetFutureResult(Task task)
		{
			return ((Task<ViewSkinResult>)task).Result;
		}

		public override int GetMessageId()
		{
			return 1511;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 1511;
			sendPackage.StartWrite();
			sendPackage.OutputStream.Write_int(code);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Skin.SC_viewSkinResult { ");
			stringBuilder.Append("code=");
			stringBuilder.Append(code);
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class NotifyUpdateSkin : MessageNotify
	{
		private int type;

		private SkinPOD skin;

		public NotifyUpdateSkin(int type, SkinPOD skin)
		{
			this.type = type;
			this.skin = skin;
		}

		public override int GetMessageId()
		{
			return 1512;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 1512;
			sendPackage.StartWrite();
			SOutputStream outputStream = sendPackage.OutputStream;
			outputStream.Write_int(type);
			outputStream.Write_pod(skin);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Skin.SC_notifyUpdateSkin { ");
			stringBuilder.Append("type=");
			stringBuilder.Append(type);
			stringBuilder.Append(", skin=");
			stringBuilder.Append(skin);
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	private class SetKanbanListRequest : IReceiveMessage, IMessage
	{
		internal List<int> skinCids;

		public void FromPackage(ReceivePackage package)
		{
			SInputStream inputStream = package.InputStream;
			skinCids = (inputStream.HasRemaining() ? inputStream.Read_list_int() : null);
		}

		public int GetMessageId()
		{
			return 1502;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Skin.setKanbanList");
			stringBuilder.Append(", skinCids=");
			stringBuilder.Append(ListExtensions.ToString(skinCids));
			return stringBuilder.ToString();
		}
	}

	private class SetHeroSkinRequest : IReceiveMessage, IMessage
	{
		internal int heroCid;

		internal int skinCid;

		public void FromPackage(ReceivePackage package)
		{
			SInputStream inputStream = package.InputStream;
			heroCid = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
			skinCid = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
		}

		public int GetMessageId()
		{
			return 1503;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Skin.setHeroSkin");
			stringBuilder.Append(", heroCid=");
			stringBuilder.Append(heroCid);
			stringBuilder.Append(", skinCid=");
			stringBuilder.Append(skinCid);
			return stringBuilder.ToString();
		}
	}

	private class SetSoulSkinRequest : IReceiveMessage, IMessage
	{
		internal int soulCid;

		internal int skinCid;

		public void FromPackage(ReceivePackage package)
		{
			SInputStream inputStream = package.InputStream;
			soulCid = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
			skinCid = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
		}

		public int GetMessageId()
		{
			return 1504;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Skin.setSoulSkin");
			stringBuilder.Append(", soulCid=");
			stringBuilder.Append(soulCid);
			stringBuilder.Append(", skinCid=");
			stringBuilder.Append(skinCid);
			return stringBuilder.ToString();
		}
	}

	private class SetSoulHomeSkinRequest : IReceiveMessage, IMessage
	{
		internal int soulCid;

		internal int skinCid;

		public void FromPackage(ReceivePackage package)
		{
			SInputStream inputStream = package.InputStream;
			soulCid = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
			skinCid = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
		}

		public int GetMessageId()
		{
			return 1505;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Skin.setSoulHomeSkin");
			stringBuilder.Append(", soulCid=");
			stringBuilder.Append(soulCid);
			stringBuilder.Append(", skinCid=");
			stringBuilder.Append(skinCid);
			return stringBuilder.ToString();
		}
	}

	private class ViewSkinRequest : IReceiveMessage, IMessage
	{
		internal int skinCid;

		public void FromPackage(ReceivePackage package)
		{
			SInputStream inputStream = package.InputStream;
			skinCid = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
		}

		public int GetMessageId()
		{
			return 1506;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Skin.viewSkin");
			stringBuilder.Append(", skinCid=");
			stringBuilder.Append(skinCid);
			return stringBuilder.ToString();
		}
	}

	Dictionary<int, MessageHandler> INetServerModule.GetModuleFunction()
	{
		return new Dictionary<int, MessageHandler>
		{
			{
				1502,
				(ISession session, IReceiveMessage data) =>
				{
					SetKanbanListRequest setKanbanListRequest = (SetKanbanListRequest)data;
					return CS_setKanbanList(session, setKanbanListRequest.skinCids);
				}
			},
			{
				1503,
				(ISession session, IReceiveMessage data) =>
				{
					SetHeroSkinRequest setHeroSkinRequest = (SetHeroSkinRequest)data;
					return CS_setHeroSkin(session, setHeroSkinRequest.heroCid, setHeroSkinRequest.skinCid);
				}
			},
			{
				1504,
				(ISession session, IReceiveMessage data) =>
				{
					SetSoulSkinRequest setSoulSkinRequest = (SetSoulSkinRequest)data;
					return CS_setSoulSkin(session, setSoulSkinRequest.soulCid, setSoulSkinRequest.skinCid);
				}
			},
			{
				1505,
				(ISession session, IReceiveMessage data) =>
				{
					SetSoulHomeSkinRequest setSoulHomeSkinRequest = (SetSoulHomeSkinRequest)data;
					return CS_setSoulHomeSkin(session, setSoulHomeSkinRequest.soulCid, setSoulHomeSkinRequest.skinCid);
				}
			},
			{
				1506,
				(ISession session, IReceiveMessage data) =>
				{
					ViewSkinRequest viewSkinRequest = (ViewSkinRequest)data;
					return CS_viewSkin(session, viewSkinRequest.skinCid);
				}
			}
		};
	}

	Dictionary<int, Func<IReceiveMessage>> INetServerModule.GetModuleRequest()
	{
		return new Dictionary<int, Func<IReceiveMessage>>
		{
			{
				1502,
				() => new SetKanbanListRequest()
			},
			{
				1503,
				() => new SetHeroSkinRequest()
			},
			{
				1504,
				() => new SetSoulSkinRequest()
			},
			{
				1505,
				() => new SetSoulHomeSkinRequest()
			},
			{
				1506,
				() => new ViewSkinRequest()
			}
		};
	}

	protected SetKanbanListResult CS_setKanbanList(ISession session, List<int> skinCids);

	protected SetHeroSkinResult CS_setHeroSkin(ISession session, int heroCid, int skinCid);

	protected SetSoulSkinResult CS_setSoulSkin(ISession session, int soulCid, int skinCid);

	protected SetSoulHomeSkinResult CS_setSoulHomeSkin(ISession session, int soulCid, int skinCid);

	protected ViewSkinResult CS_viewSkin(ISession session, int skinCid);

	SetKanbanListResult SC_setKanbanListResult(Task<SetKanbanListResult> future)
	{
		return new SetKanbanListResult(future);
	}

	SetKanbanListResult SC_setKanbanListResult(int code)
	{
		return new SetKanbanListResult(code);
	}

	SetHeroSkinResult SC_setHeroSkinResult(Task<SetHeroSkinResult> future)
	{
		return new SetHeroSkinResult(future);
	}

	SetHeroSkinResult SC_setHeroSkinResult(int code)
	{
		return new SetHeroSkinResult(code);
	}

	SetSoulSkinResult SC_setSoulSkinResult(Task<SetSoulSkinResult> future)
	{
		return new SetSoulSkinResult(future);
	}

	SetSoulSkinResult SC_setSoulSkinResult(int code)
	{
		return new SetSoulSkinResult(code);
	}

	SetSoulHomeSkinResult SC_setSoulHomeSkinResult(Task<SetSoulHomeSkinResult> future)
	{
		return new SetSoulHomeSkinResult(future);
	}

	SetSoulHomeSkinResult SC_setSoulHomeSkinResult(int code)
	{
		return new SetSoulHomeSkinResult(code);
	}

	ViewSkinResult SC_viewSkinResult(Task<ViewSkinResult> future)
	{
		return new ViewSkinResult(future);
	}

	ViewSkinResult SC_viewSkinResult(int code)
	{
		return new ViewSkinResult(code);
	}

	bool SC_notifyUpdateSkin(ISession session, int type, SkinPOD skin)
	{
		return NetProtocolHelper.SendMessage(session, new NotifyUpdateSkin(type, skin));
	}

	void SC_notifyUpdateSkin_Broadcast(List<ISession> sessions, int type, SkinPOD skin)
	{
		NetProtocolHelper.BroadcastMessage(sessions, new NotifyUpdateSkin(type, skin));
	}
}
