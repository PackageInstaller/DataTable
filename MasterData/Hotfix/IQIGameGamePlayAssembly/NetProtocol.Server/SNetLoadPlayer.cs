using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GamePlay;
using NetProtocol.POD;

namespace NetProtocol.Server;

public interface SNetLoadPlayer : INetServerModule
{
	public class GetRoleListResult : MessageResult
	{
		private List<RoleInfoPOD> roleList;

		public GetRoleListResult(Task<GetRoleListResult> future)
			: base(future)
		{
		}

		public GetRoleListResult(int code)
			: base(code)
		{
		}

		public new GetRoleListResult SetDelayCall(Action delayCall)
		{
			base.SetDelayCall(delayCall);
			return this;
		}

		internal GetRoleListResult(int code, List<RoleInfoPOD> roleList)
		{
			base.code = code;
			this.roleList = ((roleList == null) ? null : new List<RoleInfoPOD>(roleList));
		}

		public override MessageResult GetFutureResult(Task task)
		{
			return ((Task<GetRoleListResult>)task).Result;
		}

		public override int GetMessageId()
		{
			return 1206;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 1206;
			sendPackage.StartWrite();
			SOutputStream outputStream = sendPackage.OutputStream;
			outputStream.Write_int(code);
			outputStream.Write_list_pod(roleList);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("LoadPlayer.SC_getRoleListResult { ");
			stringBuilder.Append("code=");
			stringBuilder.Append(code);
			stringBuilder.Append(", roleList=");
			stringBuilder.Append(ListExtensions.ToString(roleList));
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class ChooseRoleResult : MessageResult
	{
		private string message;

		public ChooseRoleResult(Task<ChooseRoleResult> future)
			: base(future)
		{
		}

		public ChooseRoleResult(int code)
			: base(code)
		{
		}

		public new ChooseRoleResult SetDelayCall(Action delayCall)
		{
			base.SetDelayCall(delayCall);
			return this;
		}

		internal ChooseRoleResult(int code, string message)
		{
			base.code = code;
			this.message = message;
		}

		public override MessageResult GetFutureResult(Task task)
		{
			return ((Task<ChooseRoleResult>)task).Result;
		}

		public override int GetMessageId()
		{
			return 1207;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 1207;
			sendPackage.StartWrite();
			SOutputStream outputStream = sendPackage.OutputStream;
			outputStream.Write_int(code);
			outputStream.Write_string(message);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("LoadPlayer.SC_chooseRoleResult { ");
			stringBuilder.Append("code=");
			stringBuilder.Append(code);
			stringBuilder.Append(", message=");
			stringBuilder.Append(message);
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class CreateRoleResult : MessageResult
	{
		private RoleInfoPOD role;

		public CreateRoleResult(Task<CreateRoleResult> future)
			: base(future)
		{
		}

		public CreateRoleResult(int code)
			: base(code)
		{
		}

		public new CreateRoleResult SetDelayCall(Action delayCall)
		{
			base.SetDelayCall(delayCall);
			return this;
		}

		internal CreateRoleResult(int code, RoleInfoPOD role)
		{
			base.code = code;
			this.role = role;
		}

		public override MessageResult GetFutureResult(Task task)
		{
			return ((Task<CreateRoleResult>)task).Result;
		}

		public override int GetMessageId()
		{
			return 1208;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 1208;
			sendPackage.StartWrite();
			SOutputStream outputStream = sendPackage.OutputStream;
			outputStream.Write_int(code);
			outputStream.Write_pod(role);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("LoadPlayer.SC_createRoleResult { ");
			stringBuilder.Append("code=");
			stringBuilder.Append(code);
			stringBuilder.Append(", role=");
			stringBuilder.Append(role);
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class LoadPlayerResult : MessageResult
	{
		private PlayerPOD player;

		public LoadPlayerResult(Task<LoadPlayerResult> future)
			: base(future)
		{
		}

		public LoadPlayerResult(int code)
			: base(code)
		{
		}

		public new LoadPlayerResult SetDelayCall(Action delayCall)
		{
			base.SetDelayCall(delayCall);
			return this;
		}

		internal LoadPlayerResult(int code, PlayerPOD player)
		{
			base.code = code;
			this.player = player;
		}

		public override MessageResult GetFutureResult(Task task)
		{
			return ((Task<LoadPlayerResult>)task).Result;
		}

		public override int GetMessageId()
		{
			return 1209;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 1209;
			sendPackage.StartWrite();
			SOutputStream outputStream = sendPackage.OutputStream;
			outputStream.Write_int(code);
			outputStream.Write_pod(player);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("LoadPlayer.SC_loadPlayerResult { ");
			stringBuilder.Append("code=");
			stringBuilder.Append(code);
			stringBuilder.Append(", player=");
			stringBuilder.Append(player);
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	private class GetRoleListRequest : IReceiveMessage, IMessage
	{
		public void FromPackage(ReceivePackage package)
		{
			_ = package.InputStream;
		}

		public int GetMessageId()
		{
			return 1202;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("LoadPlayer.getRoleList");
			return stringBuilder.ToString();
		}
	}

	private class ChooseRoleRequest : IReceiveMessage, IMessage
	{
		internal long pid;

		public void FromPackage(ReceivePackage package)
		{
			SInputStream inputStream = package.InputStream;
			pid = (inputStream.HasRemaining() ? inputStream.Read_long() : 0);
		}

		public int GetMessageId()
		{
			return 1203;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("LoadPlayer.chooseRole");
			stringBuilder.Append(", pid=");
			stringBuilder.Append(pid);
			return stringBuilder.ToString();
		}
	}

	private class CreateRoleRequest : IReceiveMessage, IMessage
	{
		internal int roleCid;

		internal string name;

		public void FromPackage(ReceivePackage package)
		{
			SInputStream inputStream = package.InputStream;
			roleCid = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
			name = (inputStream.HasRemaining() ? inputStream.Read_string() : null);
		}

		public int GetMessageId()
		{
			return 1204;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("LoadPlayer.createRole");
			stringBuilder.Append(", roleCid=");
			stringBuilder.Append(roleCid);
			stringBuilder.Append(", name=");
			stringBuilder.Append(name);
			return stringBuilder.ToString();
		}
	}

	private class LoadPlayerRequest : IReceiveMessage, IMessage
	{
		public void FromPackage(ReceivePackage package)
		{
			_ = package.InputStream;
		}

		public int GetMessageId()
		{
			return 1205;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("LoadPlayer.loadPlayer");
			return stringBuilder.ToString();
		}
	}

	Dictionary<int, MessageHandler> INetServerModule.GetModuleFunction()
	{
		return new Dictionary<int, MessageHandler>
		{
			{
				1202,
				(ISession session, IReceiveMessage data) =>
				{
					_ = (GetRoleListRequest)data;
					return CS_getRoleList(session);
				}
			},
			{
				1203,
				(ISession session, IReceiveMessage data) =>
				{
					ChooseRoleRequest chooseRoleRequest = (ChooseRoleRequest)data;
					return CS_chooseRole(session, chooseRoleRequest.pid);
				}
			},
			{
				1204,
				(ISession session, IReceiveMessage data) =>
				{
					CreateRoleRequest createRoleRequest = (CreateRoleRequest)data;
					return CS_createRole(session, createRoleRequest.roleCid, createRoleRequest.name);
				}
			},
			{
				1205,
				(ISession session, IReceiveMessage data) =>
				{
					_ = (LoadPlayerRequest)data;
					return CS_loadPlayer(session);
				}
			}
		};
	}

	Dictionary<int, Func<IReceiveMessage>> INetServerModule.GetModuleRequest()
	{
		return new Dictionary<int, Func<IReceiveMessage>>
		{
			{
				1202,
				() => new GetRoleListRequest()
			},
			{
				1203,
				() => new ChooseRoleRequest()
			},
			{
				1204,
				() => new CreateRoleRequest()
			},
			{
				1205,
				() => new LoadPlayerRequest()
			}
		};
	}

	protected GetRoleListResult CS_getRoleList(ISession session);

	protected ChooseRoleResult CS_chooseRole(ISession session, long pid);

	protected CreateRoleResult CS_createRole(ISession session, int roleCid, string name);

	protected LoadPlayerResult CS_loadPlayer(ISession session);

	GetRoleListResult SC_getRoleListResult(Task<GetRoleListResult> future)
	{
		return new GetRoleListResult(future);
	}

	GetRoleListResult SC_getRoleListResult(int code, List<RoleInfoPOD> roleList)
	{
		return new GetRoleListResult(code, roleList);
	}

	GetRoleListResult SC_getRoleListResult(int code)
	{
		return new GetRoleListResult(code);
	}

	ChooseRoleResult SC_chooseRoleResult(Task<ChooseRoleResult> future)
	{
		return new ChooseRoleResult(future);
	}

	ChooseRoleResult SC_chooseRoleResult(int code, string message)
	{
		return new ChooseRoleResult(code, message);
	}

	ChooseRoleResult SC_chooseRoleResult(int code)
	{
		return new ChooseRoleResult(code);
	}

	CreateRoleResult SC_createRoleResult(Task<CreateRoleResult> future)
	{
		return new CreateRoleResult(future);
	}

	CreateRoleResult SC_createRoleResult(int code, RoleInfoPOD role)
	{
		return new CreateRoleResult(code, role);
	}

	CreateRoleResult SC_createRoleResult(int code)
	{
		return new CreateRoleResult(code);
	}

	LoadPlayerResult SC_loadPlayerResult(Task<LoadPlayerResult> future)
	{
		return new LoadPlayerResult(future);
	}

	LoadPlayerResult SC_loadPlayerResult(int code, PlayerPOD player)
	{
		return new LoadPlayerResult(code, player);
	}

	LoadPlayerResult SC_loadPlayerResult(int code)
	{
		return new LoadPlayerResult(code);
	}
}
