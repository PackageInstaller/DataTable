using System.Collections.Generic;
using System.Text;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GamePlay;

namespace NetProtocol.Client;

public interface CNetTower : INetClientModule
{
	public struct ClimbingTowerResultData : IReceiveMessage, IMessage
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
			return 3803;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Tower.climbingTowerResult");
			stringBuilder.Append(", code=");
			stringBuilder.Append(code);
			return stringBuilder.ToString();
		}
	}

	ISession GetSession();

	Dictionary<int, Package2MessageWrapper> INetClientModule.GetModuleFunction()
	{
		MessageWrapper.MessageFunction climbingTowerResult_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<ClimbingTowerResultData> messageWrapper = (MessageWrapper<ClimbingTowerResultData>)wrapper;
			SC_climbingTowerResult(session, ref messageWrapper.message);
			MessageWrapperPool<ClimbingTowerResultData>.Put(messageWrapper);
		};
		return new Dictionary<int, Package2MessageWrapper> { 
		{
			3803,
			(ISession session, ReceivePackage package) =>
			{
				MessageWrapper<ClimbingTowerResultData> messageWrapper = MessageWrapperPool<ClimbingTowerResultData>.Get();
				messageWrapper.Init(session, climbingTowerResult_Delegate);
				messageWrapper.FromPackage(package);
				return messageWrapper;
			}
		} };
	}

	void SC_climbingTowerResult(ISession session, ref ClimbingTowerResultData message)
	{
		_SC_climbingTowerResult(session, ref message);
	}

	void _SC_climbingTowerResult(ISession session, ref ClimbingTowerResultData message)
	{
		NetProtocolHelper.endCallRequest?.Invoke(3803, message.code);
		Singleton<MsgAsyncAwaiter<ClimbingTowerResultData>>.Instance.CompleteMsgAwait(ref message);
	}

	UniTask<ClimbingTowerResultData> CS_climbingTower(int towerFloorCid, int formId)
	{
		return _CS_climbingTower(towerFloorCid, formId);
	}

	UniTask<ClimbingTowerResultData> _CS_climbingTower(int towerFloorCid, int formId)
	{
		ISession session = GetSession();
		if (session == null)
		{
			return UniTask.FromResult<ClimbingTowerResultData>(default);
		}
		UniTask<ClimbingTowerResultData> result = Singleton<MsgAsyncAwaiter<ClimbingTowerResultData>>.Instance.AddMsgAwait();
		if (result.Status == UniTaskStatus.Pending)
		{
			session.SendPack(Pack_for_climbingTower(towerFloorCid, formId));
			NetProtocolHelper.beginCallRequest?.Invoke(3803);
		}
		return result;
	}

	static SendPackage Pack_for_climbingTower(int towerFloorCid, int formId)
	{
		SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
		sendPackage.Header.Messagid = 3802;
		sendPackage.StartWrite();
		SOutputStream outputStream = sendPackage.OutputStream;
		outputStream.Write_int(towerFloorCid);
		outputStream.Write_int(formId);
		return sendPackage;
	}
}
