using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GamePlay;
using NetProtocol.POD;

namespace NetProtocol.Server;

public interface SNetFormation : INetServerModule
{
	public class NotifyFormation : MessageNotify
	{
		private FormationPOD formationPOD;

		public NotifyFormation(FormationPOD formationPOD)
		{
			this.formationPOD = formationPOD;
		}

		public override int GetMessageId()
		{
			return 3006;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 3006;
			sendPackage.StartWrite();
			sendPackage.OutputStream.Write_pod(formationPOD);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Formation.SC_notifyFormation { ");
			stringBuilder.Append("formationPOD=");
			stringBuilder.Append(formationPOD);
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class SetHeroResult : MessageResult
	{
		public SetHeroResult(Task<SetHeroResult> future)
			: base(future)
		{
		}

		public SetHeroResult(int code)
			: base(code)
		{
		}

		public new SetHeroResult SetDelayCall(Action delayCall)
		{
			base.SetDelayCall(delayCall);
			return this;
		}

		public override MessageResult GetFutureResult(Task task)
		{
			return ((Task<SetHeroResult>)task).Result;
		}

		public override int GetMessageId()
		{
			return 3007;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 3007;
			sendPackage.StartWrite();
			sendPackage.OutputStream.Write_int(code);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Formation.SC_setHeroResult { ");
			stringBuilder.Append("code=");
			stringBuilder.Append(code);
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class SetFormNameResult : MessageResult
	{
		public SetFormNameResult(Task<SetFormNameResult> future)
			: base(future)
		{
		}

		public SetFormNameResult(int code)
			: base(code)
		{
		}

		public new SetFormNameResult SetDelayCall(Action delayCall)
		{
			base.SetDelayCall(delayCall);
			return this;
		}

		public override MessageResult GetFutureResult(Task task)
		{
			return ((Task<SetFormNameResult>)task).Result;
		}

		public override int GetMessageId()
		{
			return 3008;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 3008;
			sendPackage.StartWrite();
			sendPackage.OutputStream.Write_int(code);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Formation.SC_setFormNameResult { ");
			stringBuilder.Append("code=");
			stringBuilder.Append(code);
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class SetDefaultResult : MessageResult
	{
		private int formId;

		public SetDefaultResult(Task<SetDefaultResult> future)
			: base(future)
		{
		}

		public SetDefaultResult(int code)
			: base(code)
		{
		}

		public new SetDefaultResult SetDelayCall(Action delayCall)
		{
			base.SetDelayCall(delayCall);
			return this;
		}

		internal SetDefaultResult(int code, int formId)
		{
			base.code = code;
			this.formId = formId;
		}

		public override MessageResult GetFutureResult(Task task)
		{
			return ((Task<SetDefaultResult>)task).Result;
		}

		public override int GetMessageId()
		{
			return 3009;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 3009;
			sendPackage.StartWrite();
			SOutputStream outputStream = sendPackage.OutputStream;
			outputStream.Write_int(code);
			outputStream.Write_int(formId);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Formation.SC_setDefaultResult { ");
			stringBuilder.Append("code=");
			stringBuilder.Append(code);
			stringBuilder.Append(", formId=");
			stringBuilder.Append(formId);
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class SaveFormationResult : MessageResult
	{
		public SaveFormationResult(Task<SaveFormationResult> future)
			: base(future)
		{
		}

		public SaveFormationResult(int code)
			: base(code)
		{
		}

		public new SaveFormationResult SetDelayCall(Action delayCall)
		{
			base.SetDelayCall(delayCall);
			return this;
		}

		public override MessageResult GetFutureResult(Task task)
		{
			return ((Task<SaveFormationResult>)task).Result;
		}

		public override int GetMessageId()
		{
			return 3011;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 3011;
			sendPackage.StartWrite();
			sendPackage.OutputStream.Write_int(code);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Formation.SC_saveFormationResult { ");
			stringBuilder.Append("code=");
			stringBuilder.Append(code);
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	private class SetCaptainRequest : IReceiveMessage, IMessage
	{
		internal int formId;

		internal int heroCid;

		public void FromPackage(ReceivePackage package)
		{
			SInputStream inputStream = package.InputStream;
			formId = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
			heroCid = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
		}

		public int GetMessageId()
		{
			return 3002;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Formation.setCaptain");
			stringBuilder.Append(", formId=");
			stringBuilder.Append(formId);
			stringBuilder.Append(", heroCid=");
			stringBuilder.Append(heroCid);
			return stringBuilder.ToString();
		}
	}

	private class SetHeroRequest : IReceiveMessage, IMessage
	{
		internal int formId;

		internal int pos;

		internal int heroCid;

		public void FromPackage(ReceivePackage package)
		{
			SInputStream inputStream = package.InputStream;
			formId = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
			pos = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
			heroCid = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
		}

		public int GetMessageId()
		{
			return 3003;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Formation.setHero");
			stringBuilder.Append(", formId=");
			stringBuilder.Append(formId);
			stringBuilder.Append(", pos=");
			stringBuilder.Append(pos);
			stringBuilder.Append(", heroCid=");
			stringBuilder.Append(heroCid);
			return stringBuilder.ToString();
		}
	}

	private class SetFormNameRequest : IReceiveMessage, IMessage
	{
		internal int formId;

		internal string name;

		public void FromPackage(ReceivePackage package)
		{
			SInputStream inputStream = package.InputStream;
			formId = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
			name = (inputStream.HasRemaining() ? inputStream.Read_string() : null);
		}

		public int GetMessageId()
		{
			return 3004;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Formation.setFormName");
			stringBuilder.Append(", formId=");
			stringBuilder.Append(formId);
			stringBuilder.Append(", name=");
			stringBuilder.Append(name);
			return stringBuilder.ToString();
		}
	}

	private class SetDefaultRequest : IReceiveMessage, IMessage
	{
		internal int formId;

		public void FromPackage(ReceivePackage package)
		{
			SInputStream inputStream = package.InputStream;
			formId = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
		}

		public int GetMessageId()
		{
			return 3005;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Formation.setDefault");
			stringBuilder.Append(", formId=");
			stringBuilder.Append(formId);
			return stringBuilder.ToString();
		}
	}

	private class SaveFormationRequest : IReceiveMessage, IMessage
	{
		internal FormationPOD formationPOD;

		public void FromPackage(ReceivePackage package)
		{
			SInputStream inputStream = package.InputStream;
			formationPOD = (inputStream.HasRemaining() ? inputStream.Read_pod(FormationPOD.DynamicFactory) : null);
		}

		public int GetMessageId()
		{
			return 3010;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Formation.saveFormation");
			stringBuilder.Append(", formationPOD=");
			stringBuilder.Append(formationPOD);
			return stringBuilder.ToString();
		}
	}

	Dictionary<int, MessageHandler> INetServerModule.GetModuleFunction()
	{
		return new Dictionary<int, MessageHandler>
		{
			{
				3002,
				(ISession session, IReceiveMessage data) =>
				{
					SetCaptainRequest setCaptainRequest = (SetCaptainRequest)data;
					CS_setCaptain(session, setCaptainRequest.formId, setCaptainRequest.heroCid);
					return VoidMessageResult.Instance;
				}
			},
			{
				3003,
				(ISession session, IReceiveMessage data) =>
				{
					SetHeroRequest setHeroRequest = (SetHeroRequest)data;
					return CS_setHero(session, setHeroRequest.formId, setHeroRequest.pos, setHeroRequest.heroCid);
				}
			},
			{
				3004,
				(ISession session, IReceiveMessage data) =>
				{
					SetFormNameRequest setFormNameRequest = (SetFormNameRequest)data;
					return CS_setFormName(session, setFormNameRequest.formId, setFormNameRequest.name);
				}
			},
			{
				3005,
				(ISession session, IReceiveMessage data) =>
				{
					SetDefaultRequest setDefaultRequest = (SetDefaultRequest)data;
					return CS_setDefault(session, setDefaultRequest.formId);
				}
			},
			{
				3010,
				(ISession session, IReceiveMessage data) =>
				{
					SaveFormationRequest saveFormationRequest = (SaveFormationRequest)data;
					return CS_saveFormation(session, saveFormationRequest.formationPOD);
				}
			}
		};
	}

	Dictionary<int, Func<IReceiveMessage>> INetServerModule.GetModuleRequest()
	{
		return new Dictionary<int, Func<IReceiveMessage>>
		{
			{
				3002,
				() => new SetCaptainRequest()
			},
			{
				3003,
				() => new SetHeroRequest()
			},
			{
				3004,
				() => new SetFormNameRequest()
			},
			{
				3005,
				() => new SetDefaultRequest()
			},
			{
				3010,
				() => new SaveFormationRequest()
			}
		};
	}

	protected bool CS_setCaptain(ISession session, int formId, int heroCid);

	protected SetHeroResult CS_setHero(ISession session, int formId, int pos, int heroCid);

	protected SetFormNameResult CS_setFormName(ISession session, int formId, string name);

	protected SetDefaultResult CS_setDefault(ISession session, int formId);

	protected SaveFormationResult CS_saveFormation(ISession session, FormationPOD formationPOD);

	bool SC_notifyFormation(ISession session, FormationPOD formationPOD)
	{
		return NetProtocolHelper.SendMessage(session, new NotifyFormation(formationPOD));
	}

	void SC_notifyFormation_Broadcast(List<ISession> sessions, FormationPOD formationPOD)
	{
		NetProtocolHelper.BroadcastMessage(sessions, new NotifyFormation(formationPOD));
	}

	SetHeroResult SC_setHeroResult(Task<SetHeroResult> future)
	{
		return new SetHeroResult(future);
	}

	SetHeroResult SC_setHeroResult(int code)
	{
		return new SetHeroResult(code);
	}

	SetFormNameResult SC_setFormNameResult(Task<SetFormNameResult> future)
	{
		return new SetFormNameResult(future);
	}

	SetFormNameResult SC_setFormNameResult(int code)
	{
		return new SetFormNameResult(code);
	}

	SetDefaultResult SC_setDefaultResult(Task<SetDefaultResult> future)
	{
		return new SetDefaultResult(future);
	}

	SetDefaultResult SC_setDefaultResult(int code, int formId)
	{
		return new SetDefaultResult(code, formId);
	}

	SetDefaultResult SC_setDefaultResult(int code)
	{
		return new SetDefaultResult(code);
	}

	SaveFormationResult SC_saveFormationResult(Task<SaveFormationResult> future)
	{
		return new SaveFormationResult(future);
	}

	SaveFormationResult SC_saveFormationResult(int code)
	{
		return new SaveFormationResult(code);
	}
}
