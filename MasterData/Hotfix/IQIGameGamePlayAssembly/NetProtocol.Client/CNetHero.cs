using System.Collections.Generic;
using System.Text;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GamePlay;
using NetProtocol.POD;

namespace NetProtocol.Client;

public interface CNetHero : INetClientModule
{
	public struct UpLevelResultData : IReceiveMessage, IMessage
	{
		private int? _code;

		public HeroPOD heroPOD;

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
			heroPOD = (inputStream.HasRemaining() ? inputStream.Read_pod(HeroPOD.DynamicFactory) : null);
		}

		public int GetMessageId()
		{
			return 2910;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Hero.upLevelResult");
			stringBuilder.Append(", code=");
			stringBuilder.Append(code);
			stringBuilder.Append(", heroPOD=");
			stringBuilder.Append(heroPOD);
			return stringBuilder.ToString();
		}
	}

	public struct AwakenResultData : IReceiveMessage, IMessage
	{
		private int? _code;

		public HeroPOD heroPOD;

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
			heroPOD = (inputStream.HasRemaining() ? inputStream.Read_pod(HeroPOD.DynamicFactory) : null);
		}

		public int GetMessageId()
		{
			return 2911;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Hero.awakenResult");
			stringBuilder.Append(", code=");
			stringBuilder.Append(code);
			stringBuilder.Append(", heroPOD=");
			stringBuilder.Append(heroPOD);
			return stringBuilder.ToString();
		}
	}

	public struct UpStarResultData : IReceiveMessage, IMessage
	{
		private int? _code;

		public HeroPOD heroPOD;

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
			heroPOD = (inputStream.HasRemaining() ? inputStream.Read_pod(HeroPOD.DynamicFactory) : null);
		}

		public int GetMessageId()
		{
			return 2912;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Hero.upStarResult");
			stringBuilder.Append(", code=");
			stringBuilder.Append(code);
			stringBuilder.Append(", heroPOD=");
			stringBuilder.Append(heroPOD);
			return stringBuilder.ToString();
		}
	}

	public struct UpSkillResultData : IReceiveMessage, IMessage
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
			return 2913;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Hero.upSkillResult");
			stringBuilder.Append(", code=");
			stringBuilder.Append(code);
			return stringBuilder.ToString();
		}
	}

	public struct UpFateTrajectoryResultData : IReceiveMessage, IMessage
	{
		private int? _code;

		public HeroPOD heroPOD;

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
			heroPOD = (inputStream.HasRemaining() ? inputStream.Read_pod(HeroPOD.DynamicFactory) : null);
		}

		public int GetMessageId()
		{
			return 2914;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Hero.upFateTrajectoryResult");
			stringBuilder.Append(", code=");
			stringBuilder.Append(code);
			stringBuilder.Append(", heroPOD=");
			stringBuilder.Append(heroPOD);
			return stringBuilder.ToString();
		}
	}

	public struct WearEquipResultData : IReceiveMessage, IMessage
	{
		private int? _code;

		public HeroPOD heroPOD;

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
			heroPOD = (inputStream.HasRemaining() ? inputStream.Read_pod(HeroPOD.DynamicFactory) : null);
		}

		public int GetMessageId()
		{
			return 2915;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Hero.wearEquipResult");
			stringBuilder.Append(", code=");
			stringBuilder.Append(code);
			stringBuilder.Append(", heroPOD=");
			stringBuilder.Append(heroPOD);
			return stringBuilder.ToString();
		}
	}

	public struct WearPetResultData : IReceiveMessage, IMessage
	{
		private int? _code;

		public HeroPOD heroPOD;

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
			heroPOD = (inputStream.HasRemaining() ? inputStream.Read_pod(HeroPOD.DynamicFactory) : null);
		}

		public int GetMessageId()
		{
			return 2916;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Hero.wearPetResult");
			stringBuilder.Append(", code=");
			stringBuilder.Append(code);
			stringBuilder.Append(", heroPOD=");
			stringBuilder.Append(heroPOD);
			return stringBuilder.ToString();
		}
	}

	public struct ClearEquipResultData : IReceiveMessage, IMessage
	{
		private int? _code;

		public HeroPOD heroPOD;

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
			heroPOD = (inputStream.HasRemaining() ? inputStream.Read_pod(HeroPOD.DynamicFactory) : null);
		}

		public int GetMessageId()
		{
			return 2917;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Hero.clearEquipResult");
			stringBuilder.Append(", code=");
			stringBuilder.Append(code);
			stringBuilder.Append(", heroPOD=");
			stringBuilder.Append(heroPOD);
			return stringBuilder.ToString();
		}
	}

	public struct NotifyHeroActiveData : IReceiveMessage, IMessage
	{
		public HeroPOD heroPOD;

		public void FromPackage(ReceivePackage _package)
		{
			SInputStream inputStream = _package.InputStream;
			heroPOD = (inputStream.HasRemaining() ? inputStream.Read_pod(HeroPOD.DynamicFactory) : null);
		}

		public int GetMessageId()
		{
			return 2918;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Hero.notifyHeroActive");
			stringBuilder.Append(", heroPOD=");
			stringBuilder.Append(heroPOD);
			return stringBuilder.ToString();
		}
	}

	public struct NotifyHeroAttrsData : IReceiveMessage, IMessage
	{
		public HeroPOD heroPOD;

		public void FromPackage(ReceivePackage _package)
		{
			SInputStream inputStream = _package.InputStream;
			heroPOD = (inputStream.HasRemaining() ? inputStream.Read_pod(HeroPOD.DynamicFactory) : null);
		}

		public int GetMessageId()
		{
			return 2919;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Hero.notifyHeroAttrs");
			stringBuilder.Append(", heroPOD=");
			stringBuilder.Append(heroPOD);
			return stringBuilder.ToString();
		}
	}

	public struct WearAccessoryResultData : IReceiveMessage, IMessage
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
			return 2922;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Hero.wearAccessoryResult");
			stringBuilder.Append(", code=");
			stringBuilder.Append(code);
			return stringBuilder.ToString();
		}
	}

	public struct UnWearAccessoryResultData : IReceiveMessage, IMessage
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
			return 2923;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Hero.unWearAccessoryResult");
			stringBuilder.Append(", code=");
			stringBuilder.Append(code);
			return stringBuilder.ToString();
		}
	}

	public struct NotifyUnWearAccessoryData : IReceiveMessage, IMessage
	{
		public int heroCid;

		public int cid;

		public void FromPackage(ReceivePackage _package)
		{
			SInputStream inputStream = _package.InputStream;
			heroCid = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
			cid = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
		}

		public int GetMessageId()
		{
			return 2924;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Hero.notifyUnWearAccessory");
			stringBuilder.Append(", heroCid=");
			stringBuilder.Append(heroCid);
			stringBuilder.Append(", cid=");
			stringBuilder.Append(cid);
			return stringBuilder.ToString();
		}
	}

	ISession GetSession();

	Dictionary<int, Package2MessageWrapper> INetClientModule.GetModuleFunction()
	{
		MessageWrapper.MessageFunction upLevelResult_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<UpLevelResultData> messageWrapper = (MessageWrapper<UpLevelResultData>)wrapper;
			SC_upLevelResult(session, ref messageWrapper.message);
			MessageWrapperPool<UpLevelResultData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction awakenResult_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<AwakenResultData> messageWrapper = (MessageWrapper<AwakenResultData>)wrapper;
			SC_awakenResult(session, ref messageWrapper.message);
			MessageWrapperPool<AwakenResultData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction upStarResult_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<UpStarResultData> messageWrapper = (MessageWrapper<UpStarResultData>)wrapper;
			SC_upStarResult(session, ref messageWrapper.message);
			MessageWrapperPool<UpStarResultData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction upSkillResult_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<UpSkillResultData> messageWrapper = (MessageWrapper<UpSkillResultData>)wrapper;
			SC_upSkillResult(session, ref messageWrapper.message);
			MessageWrapperPool<UpSkillResultData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction upFateTrajectoryResult_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<UpFateTrajectoryResultData> messageWrapper = (MessageWrapper<UpFateTrajectoryResultData>)wrapper;
			SC_upFateTrajectoryResult(session, ref messageWrapper.message);
			MessageWrapperPool<UpFateTrajectoryResultData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction wearEquipResult_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<WearEquipResultData> messageWrapper = (MessageWrapper<WearEquipResultData>)wrapper;
			SC_wearEquipResult(session, ref messageWrapper.message);
			MessageWrapperPool<WearEquipResultData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction wearPetResult_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<WearPetResultData> messageWrapper = (MessageWrapper<WearPetResultData>)wrapper;
			SC_wearPetResult(session, ref messageWrapper.message);
			MessageWrapperPool<WearPetResultData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction clearEquipResult_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<ClearEquipResultData> messageWrapper = (MessageWrapper<ClearEquipResultData>)wrapper;
			SC_clearEquipResult(session, ref messageWrapper.message);
			MessageWrapperPool<ClearEquipResultData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction notifyHeroActive_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<NotifyHeroActiveData> messageWrapper = (MessageWrapper<NotifyHeroActiveData>)wrapper;
			SC_notifyHeroActive(session, messageWrapper.message.heroPOD);
			MessageWrapperPool<NotifyHeroActiveData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction notifyHeroAttrs_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<NotifyHeroAttrsData> messageWrapper = (MessageWrapper<NotifyHeroAttrsData>)wrapper;
			SC_notifyHeroAttrs(session, messageWrapper.message.heroPOD);
			MessageWrapperPool<NotifyHeroAttrsData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction wearAccessoryResult_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<WearAccessoryResultData> messageWrapper = (MessageWrapper<WearAccessoryResultData>)wrapper;
			SC_wearAccessoryResult(session, ref messageWrapper.message);
			MessageWrapperPool<WearAccessoryResultData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction unWearAccessoryResult_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<UnWearAccessoryResultData> messageWrapper = (MessageWrapper<UnWearAccessoryResultData>)wrapper;
			SC_unWearAccessoryResult(session, ref messageWrapper.message);
			MessageWrapperPool<UnWearAccessoryResultData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction notifyUnWearAccessory_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<NotifyUnWearAccessoryData> messageWrapper = (MessageWrapper<NotifyUnWearAccessoryData>)wrapper;
			SC_notifyUnWearAccessory(session, messageWrapper.message.heroCid, messageWrapper.message.cid);
			MessageWrapperPool<NotifyUnWearAccessoryData>.Put(messageWrapper);
		};
		return new Dictionary<int, Package2MessageWrapper>
		{
			{
				2910,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<UpLevelResultData> messageWrapper = MessageWrapperPool<UpLevelResultData>.Get();
					messageWrapper.Init(session, upLevelResult_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				2911,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<AwakenResultData> messageWrapper = MessageWrapperPool<AwakenResultData>.Get();
					messageWrapper.Init(session, awakenResult_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				2912,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<UpStarResultData> messageWrapper = MessageWrapperPool<UpStarResultData>.Get();
					messageWrapper.Init(session, upStarResult_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				2913,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<UpSkillResultData> messageWrapper = MessageWrapperPool<UpSkillResultData>.Get();
					messageWrapper.Init(session, upSkillResult_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				2914,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<UpFateTrajectoryResultData> messageWrapper = MessageWrapperPool<UpFateTrajectoryResultData>.Get();
					messageWrapper.Init(session, upFateTrajectoryResult_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				2915,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<WearEquipResultData> messageWrapper = MessageWrapperPool<WearEquipResultData>.Get();
					messageWrapper.Init(session, wearEquipResult_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				2916,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<WearPetResultData> messageWrapper = MessageWrapperPool<WearPetResultData>.Get();
					messageWrapper.Init(session, wearPetResult_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				2917,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<ClearEquipResultData> messageWrapper = MessageWrapperPool<ClearEquipResultData>.Get();
					messageWrapper.Init(session, clearEquipResult_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				2918,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<NotifyHeroActiveData> messageWrapper = MessageWrapperPool<NotifyHeroActiveData>.Get();
					messageWrapper.Init(session, notifyHeroActive_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				2919,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<NotifyHeroAttrsData> messageWrapper = MessageWrapperPool<NotifyHeroAttrsData>.Get();
					messageWrapper.Init(session, notifyHeroAttrs_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				2922,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<WearAccessoryResultData> messageWrapper = MessageWrapperPool<WearAccessoryResultData>.Get();
					messageWrapper.Init(session, wearAccessoryResult_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				2923,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<UnWearAccessoryResultData> messageWrapper = MessageWrapperPool<UnWearAccessoryResultData>.Get();
					messageWrapper.Init(session, unWearAccessoryResult_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				2924,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<NotifyUnWearAccessoryData> messageWrapper = MessageWrapperPool<NotifyUnWearAccessoryData>.Get();
					messageWrapper.Init(session, notifyUnWearAccessory_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			}
		};
	}

	void SC_upLevelResult(ISession session, ref UpLevelResultData message)
	{
		_SC_upLevelResult(session, ref message);
	}

	void _SC_upLevelResult(ISession session, ref UpLevelResultData message)
	{
		NetProtocolHelper.endCallRequest?.Invoke(2910, message.code);
		Singleton<MsgAsyncAwaiter<UpLevelResultData>>.Instance.CompleteMsgAwait(ref message);
	}

	void SC_awakenResult(ISession session, ref AwakenResultData message)
	{
		_SC_awakenResult(session, ref message);
	}

	void _SC_awakenResult(ISession session, ref AwakenResultData message)
	{
		NetProtocolHelper.endCallRequest?.Invoke(2911, message.code);
		Singleton<MsgAsyncAwaiter<AwakenResultData>>.Instance.CompleteMsgAwait(ref message);
	}

	void SC_upStarResult(ISession session, ref UpStarResultData message)
	{
		_SC_upStarResult(session, ref message);
	}

	void _SC_upStarResult(ISession session, ref UpStarResultData message)
	{
		NetProtocolHelper.endCallRequest?.Invoke(2912, message.code);
		Singleton<MsgAsyncAwaiter<UpStarResultData>>.Instance.CompleteMsgAwait(ref message);
	}

	void SC_upSkillResult(ISession session, ref UpSkillResultData message)
	{
		_SC_upSkillResult(session, ref message);
	}

	void _SC_upSkillResult(ISession session, ref UpSkillResultData message)
	{
		NetProtocolHelper.endCallRequest?.Invoke(2913, message.code);
		Singleton<MsgAsyncAwaiter<UpSkillResultData>>.Instance.CompleteMsgAwait(ref message);
	}

	void SC_upFateTrajectoryResult(ISession session, ref UpFateTrajectoryResultData message)
	{
		_SC_upFateTrajectoryResult(session, ref message);
	}

	void _SC_upFateTrajectoryResult(ISession session, ref UpFateTrajectoryResultData message)
	{
		NetProtocolHelper.endCallRequest?.Invoke(2914, message.code);
		Singleton<MsgAsyncAwaiter<UpFateTrajectoryResultData>>.Instance.CompleteMsgAwait(ref message);
	}

	void SC_wearEquipResult(ISession session, ref WearEquipResultData message)
	{
		_SC_wearEquipResult(session, ref message);
	}

	void _SC_wearEquipResult(ISession session, ref WearEquipResultData message)
	{
		NetProtocolHelper.endCallRequest?.Invoke(2915, message.code);
		Singleton<MsgAsyncAwaiter<WearEquipResultData>>.Instance.CompleteMsgAwait(ref message);
	}

	void SC_wearPetResult(ISession session, ref WearPetResultData message)
	{
		_SC_wearPetResult(session, ref message);
	}

	void _SC_wearPetResult(ISession session, ref WearPetResultData message)
	{
		NetProtocolHelper.endCallRequest?.Invoke(2916, message.code);
		Singleton<MsgAsyncAwaiter<WearPetResultData>>.Instance.CompleteMsgAwait(ref message);
	}

	void SC_clearEquipResult(ISession session, ref ClearEquipResultData message)
	{
		_SC_clearEquipResult(session, ref message);
	}

	void _SC_clearEquipResult(ISession session, ref ClearEquipResultData message)
	{
		NetProtocolHelper.endCallRequest?.Invoke(2917, message.code);
		Singleton<MsgAsyncAwaiter<ClearEquipResultData>>.Instance.CompleteMsgAwait(ref message);
	}

	protected void SC_notifyHeroActive(ISession session, HeroPOD heroPOD);

	protected void SC_notifyHeroAttrs(ISession session, HeroPOD heroPOD);

	void SC_wearAccessoryResult(ISession session, ref WearAccessoryResultData message)
	{
		_SC_wearAccessoryResult(session, ref message);
	}

	void _SC_wearAccessoryResult(ISession session, ref WearAccessoryResultData message)
	{
		NetProtocolHelper.endCallRequest?.Invoke(2922, message.code);
		Singleton<MsgAsyncAwaiter<WearAccessoryResultData>>.Instance.CompleteMsgAwait(ref message);
	}

	void SC_unWearAccessoryResult(ISession session, ref UnWearAccessoryResultData message)
	{
		_SC_unWearAccessoryResult(session, ref message);
	}

	void _SC_unWearAccessoryResult(ISession session, ref UnWearAccessoryResultData message)
	{
		NetProtocolHelper.endCallRequest?.Invoke(2923, message.code);
		Singleton<MsgAsyncAwaiter<UnWearAccessoryResultData>>.Instance.CompleteMsgAwait(ref message);
	}

	protected void SC_notifyUnWearAccessory(ISession session, int heroCid, int cid);

	UniTask<UpLevelResultData> CS_upLevel(int heroCid, Dictionary<int, int> items)
	{
		return _CS_upLevel(heroCid, items);
	}

	UniTask<UpLevelResultData> _CS_upLevel(int heroCid, Dictionary<int, int> items)
	{
		ISession session = GetSession();
		if (session == null)
		{
			return UniTask.FromResult<UpLevelResultData>(default);
		}
		UniTask<UpLevelResultData> result = Singleton<MsgAsyncAwaiter<UpLevelResultData>>.Instance.AddMsgAwait();
		if (result.Status == UniTaskStatus.Pending)
		{
			session.SendPack(Pack_for_upLevel(heroCid, items));
			NetProtocolHelper.beginCallRequest?.Invoke(2910);
		}
		return result;
	}

	static SendPackage Pack_for_upLevel(int heroCid, Dictionary<int, int> items)
	{
		SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
		sendPackage.Header.Messagid = 2902;
		sendPackage.StartWrite();
		SOutputStream outputStream = sendPackage.OutputStream;
		outputStream.Write_int(heroCid);
		outputStream.Write_map_int_int(items);
		return sendPackage;
	}

	UniTask<AwakenResultData> CS_awaken(int heroCid)
	{
		return _CS_awaken(heroCid);
	}

	UniTask<AwakenResultData> _CS_awaken(int heroCid)
	{
		ISession session = GetSession();
		if (session == null)
		{
			return UniTask.FromResult<AwakenResultData>(default);
		}
		UniTask<AwakenResultData> result = Singleton<MsgAsyncAwaiter<AwakenResultData>>.Instance.AddMsgAwait();
		if (result.Status == UniTaskStatus.Pending)
		{
			session.SendPack(Pack_for_awaken(heroCid));
			NetProtocolHelper.beginCallRequest?.Invoke(2911);
		}
		return result;
	}

	static SendPackage Pack_for_awaken(int heroCid)
	{
		SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
		sendPackage.Header.Messagid = 2903;
		sendPackage.StartWrite();
		sendPackage.OutputStream.Write_int(heroCid);
		return sendPackage;
	}

	UniTask<UpStarResultData> CS_upStar(int heroCid)
	{
		return _CS_upStar(heroCid);
	}

	UniTask<UpStarResultData> _CS_upStar(int heroCid)
	{
		ISession session = GetSession();
		if (session == null)
		{
			return UniTask.FromResult<UpStarResultData>(default);
		}
		UniTask<UpStarResultData> result = Singleton<MsgAsyncAwaiter<UpStarResultData>>.Instance.AddMsgAwait();
		if (result.Status == UniTaskStatus.Pending)
		{
			session.SendPack(Pack_for_upStar(heroCid));
			NetProtocolHelper.beginCallRequest?.Invoke(2912);
		}
		return result;
	}

	static SendPackage Pack_for_upStar(int heroCid)
	{
		SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
		sendPackage.Header.Messagid = 2904;
		sendPackage.StartWrite();
		sendPackage.OutputStream.Write_int(heroCid);
		return sendPackage;
	}

	UniTask<UpSkillResultData> CS_upSkill(int heroCid, int skillCid)
	{
		return _CS_upSkill(heroCid, skillCid);
	}

	UniTask<UpSkillResultData> _CS_upSkill(int heroCid, int skillCid)
	{
		ISession session = GetSession();
		if (session == null)
		{
			return UniTask.FromResult<UpSkillResultData>(default);
		}
		UniTask<UpSkillResultData> result = Singleton<MsgAsyncAwaiter<UpSkillResultData>>.Instance.AddMsgAwait();
		if (result.Status == UniTaskStatus.Pending)
		{
			session.SendPack(Pack_for_upSkill(heroCid, skillCid));
			NetProtocolHelper.beginCallRequest?.Invoke(2913);
		}
		return result;
	}

	static SendPackage Pack_for_upSkill(int heroCid, int skillCid)
	{
		SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
		sendPackage.Header.Messagid = 2905;
		sendPackage.StartWrite();
		SOutputStream outputStream = sendPackage.OutputStream;
		outputStream.Write_int(heroCid);
		outputStream.Write_int(skillCid);
		return sendPackage;
	}

	UniTask<UpFateTrajectoryResultData> CS_upFateTrajectory(int heroCid)
	{
		return _CS_upFateTrajectory(heroCid);
	}

	UniTask<UpFateTrajectoryResultData> _CS_upFateTrajectory(int heroCid)
	{
		ISession session = GetSession();
		if (session == null)
		{
			return UniTask.FromResult<UpFateTrajectoryResultData>(default);
		}
		UniTask<UpFateTrajectoryResultData> result = Singleton<MsgAsyncAwaiter<UpFateTrajectoryResultData>>.Instance.AddMsgAwait();
		if (result.Status == UniTaskStatus.Pending)
		{
			session.SendPack(Pack_for_upFateTrajectory(heroCid));
			NetProtocolHelper.beginCallRequest?.Invoke(2914);
		}
		return result;
	}

	static SendPackage Pack_for_upFateTrajectory(int heroCid)
	{
		SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
		sendPackage.Header.Messagid = 2906;
		sendPackage.StartWrite();
		sendPackage.OutputStream.Write_int(heroCid);
		return sendPackage;
	}

	UniTask<WearEquipResultData> CS_wearEquip(int heroCid, int slot, long equipId)
	{
		return _CS_wearEquip(heroCid, slot, equipId);
	}

	UniTask<WearEquipResultData> _CS_wearEquip(int heroCid, int slot, long equipId)
	{
		ISession session = GetSession();
		if (session == null)
		{
			return UniTask.FromResult<WearEquipResultData>(default);
		}
		UniTask<WearEquipResultData> result = Singleton<MsgAsyncAwaiter<WearEquipResultData>>.Instance.AddMsgAwait();
		if (result.Status == UniTaskStatus.Pending)
		{
			session.SendPack(Pack_for_wearEquip(heroCid, slot, equipId));
			NetProtocolHelper.beginCallRequest?.Invoke(2915);
		}
		return result;
	}

	static SendPackage Pack_for_wearEquip(int heroCid, int slot, long equipId)
	{
		SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
		sendPackage.Header.Messagid = 2907;
		sendPackage.StartWrite();
		SOutputStream outputStream = sendPackage.OutputStream;
		outputStream.Write_int(heroCid);
		outputStream.Write_int(slot);
		outputStream.Write_long(equipId);
		return sendPackage;
	}

	UniTask<WearPetResultData> CS_wearPet(int heroCid, long petId)
	{
		return _CS_wearPet(heroCid, petId);
	}

	UniTask<WearPetResultData> _CS_wearPet(int heroCid, long petId)
	{
		ISession session = GetSession();
		if (session == null)
		{
			return UniTask.FromResult<WearPetResultData>(default);
		}
		UniTask<WearPetResultData> result = Singleton<MsgAsyncAwaiter<WearPetResultData>>.Instance.AddMsgAwait();
		if (result.Status == UniTaskStatus.Pending)
		{
			session.SendPack(Pack_for_wearPet(heroCid, petId));
			NetProtocolHelper.beginCallRequest?.Invoke(2916);
		}
		return result;
	}

	static SendPackage Pack_for_wearPet(int heroCid, long petId)
	{
		SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
		sendPackage.Header.Messagid = 2908;
		sendPackage.StartWrite();
		SOutputStream outputStream = sendPackage.OutputStream;
		outputStream.Write_int(heroCid);
		outputStream.Write_long(petId);
		return sendPackage;
	}

	UniTask<ClearEquipResultData> CS_clearEquip(int heroCid)
	{
		return _CS_clearEquip(heroCid);
	}

	UniTask<ClearEquipResultData> _CS_clearEquip(int heroCid)
	{
		ISession session = GetSession();
		if (session == null)
		{
			return UniTask.FromResult<ClearEquipResultData>(default);
		}
		UniTask<ClearEquipResultData> result = Singleton<MsgAsyncAwaiter<ClearEquipResultData>>.Instance.AddMsgAwait();
		if (result.Status == UniTaskStatus.Pending)
		{
			session.SendPack(Pack_for_clearEquip(heroCid));
			NetProtocolHelper.beginCallRequest?.Invoke(2917);
		}
		return result;
	}

	static SendPackage Pack_for_clearEquip(int heroCid)
	{
		SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
		sendPackage.Header.Messagid = 2909;
		sendPackage.StartWrite();
		sendPackage.OutputStream.Write_int(heroCid);
		return sendPackage;
	}

	UniTask<WearAccessoryResultData> CS_wearAccessory(int heroCid, int cid)
	{
		return _CS_wearAccessory(heroCid, cid);
	}

	UniTask<WearAccessoryResultData> _CS_wearAccessory(int heroCid, int cid)
	{
		ISession session = GetSession();
		if (session == null)
		{
			return UniTask.FromResult<WearAccessoryResultData>(default);
		}
		UniTask<WearAccessoryResultData> result = Singleton<MsgAsyncAwaiter<WearAccessoryResultData>>.Instance.AddMsgAwait();
		if (result.Status == UniTaskStatus.Pending)
		{
			session.SendPack(Pack_for_wearAccessory(heroCid, cid));
			NetProtocolHelper.beginCallRequest?.Invoke(2922);
		}
		return result;
	}

	static SendPackage Pack_for_wearAccessory(int heroCid, int cid)
	{
		SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
		sendPackage.Header.Messagid = 2920;
		sendPackage.StartWrite();
		SOutputStream outputStream = sendPackage.OutputStream;
		outputStream.Write_int(heroCid);
		outputStream.Write_int(cid);
		return sendPackage;
	}

	UniTask<UnWearAccessoryResultData> CS_unWearAccessory(int heroCid, int cid)
	{
		return _CS_unWearAccessory(heroCid, cid);
	}

	UniTask<UnWearAccessoryResultData> _CS_unWearAccessory(int heroCid, int cid)
	{
		ISession session = GetSession();
		if (session == null)
		{
			return UniTask.FromResult<UnWearAccessoryResultData>(default);
		}
		UniTask<UnWearAccessoryResultData> result = Singleton<MsgAsyncAwaiter<UnWearAccessoryResultData>>.Instance.AddMsgAwait();
		if (result.Status == UniTaskStatus.Pending)
		{
			session.SendPack(Pack_for_unWearAccessory(heroCid, cid));
			NetProtocolHelper.beginCallRequest?.Invoke(2923);
		}
		return result;
	}

	static SendPackage Pack_for_unWearAccessory(int heroCid, int cid)
	{
		SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
		sendPackage.Header.Messagid = 2921;
		sendPackage.StartWrite();
		SOutputStream outputStream = sendPackage.OutputStream;
		outputStream.Write_int(heroCid);
		outputStream.Write_int(cid);
		return sendPackage;
	}
}
