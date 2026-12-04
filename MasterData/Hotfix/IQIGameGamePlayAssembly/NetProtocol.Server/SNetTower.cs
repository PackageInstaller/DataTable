using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GamePlay;

namespace NetProtocol.Server;

public interface SNetTower : INetServerModule
{
	public class ClimbingTowerResult : MessageResult
	{
		public ClimbingTowerResult(Task<ClimbingTowerResult> future)
			: base(future)
		{
		}

		public ClimbingTowerResult(int code)
			: base(code)
		{
		}

		public new ClimbingTowerResult SetDelayCall(Action delayCall)
		{
			base.SetDelayCall(delayCall);
			return this;
		}

		public override MessageResult GetFutureResult(Task task)
		{
			return ((Task<ClimbingTowerResult>)task).Result;
		}

		public override int GetMessageId()
		{
			return 3803;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 3803;
			sendPackage.StartWrite();
			sendPackage.OutputStream.Write_int(code);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Tower.SC_climbingTowerResult { ");
			stringBuilder.Append("code=");
			stringBuilder.Append(code);
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	private class ClimbingTowerRequest : IReceiveMessage, IMessage
	{
		internal int towerFloorCid;

		internal int formId;

		public void FromPackage(ReceivePackage package)
		{
			SInputStream inputStream = package.InputStream;
			towerFloorCid = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
			formId = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
		}

		public int GetMessageId()
		{
			return 3802;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Tower.climbingTower");
			stringBuilder.Append(", towerFloorCid=");
			stringBuilder.Append(towerFloorCid);
			stringBuilder.Append(", formId=");
			stringBuilder.Append(formId);
			return stringBuilder.ToString();
		}
	}

	Dictionary<int, MessageHandler> INetServerModule.GetModuleFunction()
	{
		return new Dictionary<int, MessageHandler> { 
		{
			3802,
			(ISession session, IReceiveMessage data) =>
			{
				ClimbingTowerRequest climbingTowerRequest = (ClimbingTowerRequest)data;
				return CS_climbingTower(session, climbingTowerRequest.towerFloorCid, climbingTowerRequest.formId);
			}
		} };
	}

	Dictionary<int, Func<IReceiveMessage>> INetServerModule.GetModuleRequest()
	{
		return new Dictionary<int, Func<IReceiveMessage>> { 
		{
			3802,
			() => new ClimbingTowerRequest()
		} };
	}

	protected ClimbingTowerResult CS_climbingTower(ISession session, int towerFloorCid, int formId);

	ClimbingTowerResult SC_climbingTowerResult(Task<ClimbingTowerResult> future)
	{
		return new ClimbingTowerResult(future);
	}

	ClimbingTowerResult SC_climbingTowerResult(int code)
	{
		return new ClimbingTowerResult(code);
	}
}
