using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GamePlay;
using NetProtocol.POD;

namespace NetProtocol.Server;

public interface SNetHome : INetServerModule
{
	public class EnterHomeResult : MessageResult
	{
		private HomePOD homePOD;

		public EnterHomeResult(Task<EnterHomeResult> future)
			: base(future)
		{
		}

		public EnterHomeResult(int code)
			: base(code)
		{
		}

		public new EnterHomeResult SetDelayCall(Action delayCall)
		{
			base.SetDelayCall(delayCall);
			return this;
		}

		internal EnterHomeResult(int code, HomePOD homePOD)
		{
			base.code = code;
			this.homePOD = homePOD;
		}

		public override MessageResult GetFutureResult(Task task)
		{
			return ((Task<EnterHomeResult>)task).Result;
		}

		public override int GetMessageId()
		{
			return 4107;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 4107;
			sendPackage.StartWrite();
			SOutputStream outputStream = sendPackage.OutputStream;
			outputStream.Write_int(code);
			outputStream.Write_pod(homePOD);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Home.SC_enterHomeResult { ");
			stringBuilder.Append("code=");
			stringBuilder.Append(code);
			stringBuilder.Append(", homePOD=");
			stringBuilder.Append(homePOD);
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class ExitHomeResult : MessageResult
	{
		public ExitHomeResult(Task<ExitHomeResult> future)
			: base(future)
		{
		}

		public ExitHomeResult(int code)
			: base(code)
		{
		}

		public new ExitHomeResult SetDelayCall(Action delayCall)
		{
			base.SetDelayCall(delayCall);
			return this;
		}

		public override MessageResult GetFutureResult(Task task)
		{
			return ((Task<ExitHomeResult>)task).Result;
		}

		public override int GetMessageId()
		{
			return 4108;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 4108;
			sendPackage.StartWrite();
			sendPackage.OutputStream.Write_int(code);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Home.SC_exitHomeResult { ");
			stringBuilder.Append("code=");
			stringBuilder.Append(code);
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class SaveEntitysResult : MessageResult
	{
		public SaveEntitysResult(Task<SaveEntitysResult> future)
			: base(future)
		{
		}

		public SaveEntitysResult(int code)
			: base(code)
		{
		}

		public new SaveEntitysResult SetDelayCall(Action delayCall)
		{
			base.SetDelayCall(delayCall);
			return this;
		}

		public override MessageResult GetFutureResult(Task task)
		{
			return ((Task<SaveEntitysResult>)task).Result;
		}

		public override int GetMessageId()
		{
			return 4109;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 4109;
			sendPackage.StartWrite();
			sendPackage.OutputStream.Write_int(code);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Home.SC_saveEntitysResult { ");
			stringBuilder.Append("code=");
			stringBuilder.Append(code);
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class SaveNpcsResult : MessageResult
	{
		public SaveNpcsResult(Task<SaveNpcsResult> future)
			: base(future)
		{
		}

		public SaveNpcsResult(int code)
			: base(code)
		{
		}

		public new SaveNpcsResult SetDelayCall(Action delayCall)
		{
			base.SetDelayCall(delayCall);
			return this;
		}

		public override MessageResult GetFutureResult(Task task)
		{
			return ((Task<SaveNpcsResult>)task).Result;
		}

		public override int GetMessageId()
		{
			return 4110;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 4110;
			sendPackage.StartWrite();
			sendPackage.OutputStream.Write_int(code);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Home.SC_saveNpcsResult { ");
			stringBuilder.Append("code=");
			stringBuilder.Append(code);
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class SaveFloorTilesResult : MessageResult
	{
		public SaveFloorTilesResult(Task<SaveFloorTilesResult> future)
			: base(future)
		{
		}

		public SaveFloorTilesResult(int code)
			: base(code)
		{
		}

		public new SaveFloorTilesResult SetDelayCall(Action delayCall)
		{
			base.SetDelayCall(delayCall);
			return this;
		}

		public override MessageResult GetFutureResult(Task task)
		{
			return ((Task<SaveFloorTilesResult>)task).Result;
		}

		public override int GetMessageId()
		{
			return 4111;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 4111;
			sendPackage.StartWrite();
			sendPackage.OutputStream.Write_int(code);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Home.SC_saveFloorTilesResult { ");
			stringBuilder.Append("code=");
			stringBuilder.Append(code);
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	private class EnterHomeRequest : IReceiveMessage, IMessage
	{
		public void FromPackage(ReceivePackage package)
		{
			_ = package.InputStream;
		}

		public int GetMessageId()
		{
			return 4102;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Home.enterHome");
			return stringBuilder.ToString();
		}
	}

	private class ExitHomeRequest : IReceiveMessage, IMessage
	{
		public void FromPackage(ReceivePackage package)
		{
			_ = package.InputStream;
		}

		public int GetMessageId()
		{
			return 4103;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Home.exitHome");
			return stringBuilder.ToString();
		}
	}

	private class SaveEntitysRequest : IReceiveMessage, IMessage
	{
		internal List<HomeEntityPOD> addEntitys;

		internal List<HomeEntityPOD> updateEntitys;

		internal List<int> deleteEntitys;

		public void FromPackage(ReceivePackage package)
		{
			SInputStream inputStream = package.InputStream;
			addEntitys = (inputStream.HasRemaining() ? inputStream.Read_list_pod(HomeEntityPOD.DynamicFactory) : null);
			updateEntitys = (inputStream.HasRemaining() ? inputStream.Read_list_pod(HomeEntityPOD.DynamicFactory) : null);
			deleteEntitys = (inputStream.HasRemaining() ? inputStream.Read_list_int() : null);
		}

		public int GetMessageId()
		{
			return 4104;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Home.saveEntitys");
			stringBuilder.Append(", addEntitys=");
			stringBuilder.Append(ListExtensions.ToString(addEntitys));
			stringBuilder.Append(", updateEntitys=");
			stringBuilder.Append(ListExtensions.ToString(updateEntitys));
			stringBuilder.Append(", deleteEntitys=");
			stringBuilder.Append(ListExtensions.ToString(deleteEntitys));
			return stringBuilder.ToString();
		}
	}

	private class SaveNpcsRequest : IReceiveMessage, IMessage
	{
		internal List<HomeNPCPOD> updateNpcs;

		public void FromPackage(ReceivePackage package)
		{
			SInputStream inputStream = package.InputStream;
			updateNpcs = (inputStream.HasRemaining() ? inputStream.Read_list_pod(HomeNPCPOD.DynamicFactory) : null);
		}

		public int GetMessageId()
		{
			return 4105;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Home.saveNpcs");
			stringBuilder.Append(", updateNpcs=");
			stringBuilder.Append(ListExtensions.ToString(updateNpcs));
			return stringBuilder.ToString();
		}
	}

	private class SaveFloorTilesRequest : IReceiveMessage, IMessage
	{
		internal Dictionary<int, int> floorList;

		public void FromPackage(ReceivePackage package)
		{
			SInputStream inputStream = package.InputStream;
			floorList = (inputStream.HasRemaining() ? inputStream.Read_map_int_int() : null);
		}

		public int GetMessageId()
		{
			return 4106;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Home.saveFloorTiles");
			stringBuilder.Append(", floorList=");
			stringBuilder.Append(DictionaryExtensions.ToString(floorList));
			return stringBuilder.ToString();
		}
	}

	Dictionary<int, MessageHandler> INetServerModule.GetModuleFunction()
	{
		return new Dictionary<int, MessageHandler>
		{
			{
				4102,
				(ISession session, IReceiveMessage data) =>
				{
					_ = (EnterHomeRequest)data;
					return CS_enterHome(session);
				}
			},
			{
				4103,
				(ISession session, IReceiveMessage data) =>
				{
					_ = (ExitHomeRequest)data;
					return CS_exitHome(session);
				}
			},
			{
				4104,
				(ISession session, IReceiveMessage data) =>
				{
					SaveEntitysRequest saveEntitysRequest = (SaveEntitysRequest)data;
					return CS_saveEntitys(session, saveEntitysRequest.addEntitys, saveEntitysRequest.updateEntitys, saveEntitysRequest.deleteEntitys);
				}
			},
			{
				4105,
				(ISession session, IReceiveMessage data) =>
				{
					SaveNpcsRequest saveNpcsRequest = (SaveNpcsRequest)data;
					return CS_saveNpcs(session, saveNpcsRequest.updateNpcs);
				}
			},
			{
				4106,
				(ISession session, IReceiveMessage data) =>
				{
					SaveFloorTilesRequest saveFloorTilesRequest = (SaveFloorTilesRequest)data;
					return CS_saveFloorTiles(session, saveFloorTilesRequest.floorList);
				}
			}
		};
	}

	Dictionary<int, Func<IReceiveMessage>> INetServerModule.GetModuleRequest()
	{
		return new Dictionary<int, Func<IReceiveMessage>>
		{
			{
				4102,
				() => new EnterHomeRequest()
			},
			{
				4103,
				() => new ExitHomeRequest()
			},
			{
				4104,
				() => new SaveEntitysRequest()
			},
			{
				4105,
				() => new SaveNpcsRequest()
			},
			{
				4106,
				() => new SaveFloorTilesRequest()
			}
		};
	}

	protected EnterHomeResult CS_enterHome(ISession session);

	protected ExitHomeResult CS_exitHome(ISession session);

	protected SaveEntitysResult CS_saveEntitys(ISession session, List<HomeEntityPOD> addEntitys, List<HomeEntityPOD> updateEntitys, List<int> deleteEntitys);

	protected SaveNpcsResult CS_saveNpcs(ISession session, List<HomeNPCPOD> updateNpcs);

	protected SaveFloorTilesResult CS_saveFloorTiles(ISession session, Dictionary<int, int> floorList);

	EnterHomeResult SC_enterHomeResult(Task<EnterHomeResult> future)
	{
		return new EnterHomeResult(future);
	}

	EnterHomeResult SC_enterHomeResult(int code, HomePOD homePOD)
	{
		return new EnterHomeResult(code, homePOD);
	}

	EnterHomeResult SC_enterHomeResult(int code)
	{
		return new EnterHomeResult(code);
	}

	ExitHomeResult SC_exitHomeResult(Task<ExitHomeResult> future)
	{
		return new ExitHomeResult(future);
	}

	ExitHomeResult SC_exitHomeResult(int code)
	{
		return new ExitHomeResult(code);
	}

	SaveEntitysResult SC_saveEntitysResult(Task<SaveEntitysResult> future)
	{
		return new SaveEntitysResult(future);
	}

	SaveEntitysResult SC_saveEntitysResult(int code)
	{
		return new SaveEntitysResult(code);
	}

	SaveNpcsResult SC_saveNpcsResult(Task<SaveNpcsResult> future)
	{
		return new SaveNpcsResult(future);
	}

	SaveNpcsResult SC_saveNpcsResult(int code)
	{
		return new SaveNpcsResult(code);
	}

	SaveFloorTilesResult SC_saveFloorTilesResult(Task<SaveFloorTilesResult> future)
	{
		return new SaveFloorTilesResult(future);
	}

	SaveFloorTilesResult SC_saveFloorTilesResult(int code)
	{
		return new SaveFloorTilesResult(code);
	}
}
