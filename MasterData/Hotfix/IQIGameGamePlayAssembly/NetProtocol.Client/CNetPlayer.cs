using System.Collections.Generic;
using System.Text;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GamePlay;
using NetProtocol.Enum;
using NetProtocol.POD;

namespace NetProtocol.Client;

public interface CNetPlayer : INetClientModule
{
	public struct ChangeNameResultData : IReceiveMessage, IMessage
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
			return 1312;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Player.changeNameResult");
			stringBuilder.Append(", code=");
			stringBuilder.Append(code);
			return stringBuilder.ToString();
		}
	}

	public struct SetIntroResultData : IReceiveMessage, IMessage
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
			return 1313;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Player.setIntroResult");
			stringBuilder.Append(", code=");
			stringBuilder.Append(code);
			return stringBuilder.ToString();
		}
	}

	public struct SetAvatarResultData : IReceiveMessage, IMessage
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
			return 1314;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Player.setAvatarResult");
			stringBuilder.Append(", code=");
			stringBuilder.Append(code);
			return stringBuilder.ToString();
		}
	}

	public struct SetAvatarFrameResultData : IReceiveMessage, IMessage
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
			return 1315;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Player.setAvatarFrameResult");
			stringBuilder.Append(", code=");
			stringBuilder.Append(code);
			return stringBuilder.ToString();
		}
	}

	public struct SetTitleResultData : IReceiveMessage, IMessage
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
			return 1316;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Player.setTitleResult");
			stringBuilder.Append(", code=");
			stringBuilder.Append(code);
			return stringBuilder.ToString();
		}
	}

	public struct GetPlayerProfileResultData : IReceiveMessage, IMessage
	{
		private int? _code;

		public PlayerProfilePOD playerShow;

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
			playerShow = (inputStream.HasRemaining() ? inputStream.Read_pod(PlayerProfilePOD.DynamicFactory) : null);
		}

		public int GetMessageId()
		{
			return 1317;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Player.getPlayerProfileResult");
			stringBuilder.Append(", code=");
			stringBuilder.Append(code);
			stringBuilder.Append(", playerShow=");
			stringBuilder.Append(playerShow);
			return stringBuilder.ToString();
		}
	}

	public struct UseGiftCodeResultData : IReceiveMessage, IMessage
	{
		private int? _code;

		public List<ItemShowPOD> items;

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
			items = (inputStream.HasRemaining() ? inputStream.Read_list_pod(ItemShowPOD.DynamicFactory) : null);
		}

		public int GetMessageId()
		{
			return 1318;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Player.useGiftCodeResult");
			stringBuilder.Append(", code=");
			stringBuilder.Append(code);
			stringBuilder.Append(", items=");
			stringBuilder.Append(ListExtensions.ToString(items));
			return stringBuilder.ToString();
		}
	}

	public struct RefreshRedDotResultData : IReceiveMessage, IMessage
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
			return 1319;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Player.refreshRedDotResult");
			stringBuilder.Append(", code=");
			stringBuilder.Append(code);
			return stringBuilder.ToString();
		}
	}

	public struct SaveSettingDataResultData : IReceiveMessage, IMessage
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
			return 1320;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Player.saveSettingDataResult");
			stringBuilder.Append(", code=");
			stringBuilder.Append(code);
			return stringBuilder.ToString();
		}
	}

	public struct UpdatePlayerInfoData : IReceiveMessage, IMessage
	{
		public UpdatePlayerInfoPOD update;

		public void FromPackage(ReceivePackage _package)
		{
			SInputStream inputStream = _package.InputStream;
			update = (inputStream.HasRemaining() ? inputStream.Read_pod(UpdatePlayerInfoPOD.DynamicFactory) : null);
		}

		public int GetMessageId()
		{
			return 1321;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Player.updatePlayerInfo");
			stringBuilder.Append(", update=");
			stringBuilder.Append(update);
			return stringBuilder.ToString();
		}
	}

	public struct NotifyFunctionTypeOpenData : IReceiveMessage, IMessage
	{
		public int functionTypeId;

		public void FromPackage(ReceivePackage _package)
		{
			SInputStream inputStream = _package.InputStream;
			functionTypeId = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
		}

		public int GetMessageId()
		{
			return 1322;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Player.notifyFunctionTypeOpen");
			stringBuilder.Append(", functionTypeId=");
			stringBuilder.Append(functionTypeId);
			return stringBuilder.ToString();
		}
	}

	public struct NotifyUnlockEventData : IReceiveMessage, IMessage
	{
		public int eventCid;

		public void FromPackage(ReceivePackage _package)
		{
			SInputStream inputStream = _package.InputStream;
			eventCid = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
		}

		public int GetMessageId()
		{
			return 1323;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Player.notifyUnlockEvent");
			stringBuilder.Append(", eventCid=");
			stringBuilder.Append(eventCid);
			return stringBuilder.ToString();
		}
	}

	public struct NotifyEnergyRecoveryData : IReceiveMessage, IMessage
	{
		public int energy;

		public int nextRecoveryEnergyTime;

		public void FromPackage(ReceivePackage _package)
		{
			SInputStream inputStream = _package.InputStream;
			energy = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
			nextRecoveryEnergyTime = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
		}

		public int GetMessageId()
		{
			return 1324;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Player.notifyEnergyRecovery");
			stringBuilder.Append(", energy=");
			stringBuilder.Append(energy);
			stringBuilder.Append(", nextRecoveryEnergyTime=");
			stringBuilder.Append(nextRecoveryEnergyTime);
			return stringBuilder.ToString();
		}
	}

	public struct UpdatePlayerGlobalBuffData : IReceiveMessage, IMessage
	{
		public List<GlobalBuffPOD> globalBuffs;

		public void FromPackage(ReceivePackage _package)
		{
			SInputStream inputStream = _package.InputStream;
			globalBuffs = (inputStream.HasRemaining() ? inputStream.Read_list_pod(GlobalBuffPOD.DynamicFactory) : null);
		}

		public int GetMessageId()
		{
			return 1325;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Player.updatePlayerGlobalBuff");
			stringBuilder.Append(", globalBuffs=");
			stringBuilder.Append(ListExtensions.ToString(globalBuffs));
			return stringBuilder.ToString();
		}
	}

	public struct NotifyUnLockAvatarData : IReceiveMessage, IMessage
	{
		public int avatarId;

		public bool remove;

		public void FromPackage(ReceivePackage _package)
		{
			SInputStream inputStream = _package.InputStream;
			avatarId = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
			remove = inputStream.HasRemaining() && inputStream.Read_boolean();
		}

		public int GetMessageId()
		{
			return 1326;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Player.notifyUnLockAvatar");
			stringBuilder.Append(", avatarId=");
			stringBuilder.Append(avatarId);
			stringBuilder.Append(", remove=");
			stringBuilder.Append(remove);
			return stringBuilder.ToString();
		}
	}

	public struct NotifyRedDotData : IReceiveMessage, IMessage
	{
		public Dictionary<int, int> redDots;

		public void FromPackage(ReceivePackage _package)
		{
			SInputStream inputStream = _package.InputStream;
			redDots = (inputStream.HasRemaining() ? inputStream.Read_map_int_int() : null);
		}

		public int GetMessageId()
		{
			return 1327;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Player.notifyRedDot");
			stringBuilder.Append(", redDots=");
			stringBuilder.Append(DictionaryExtensions.ToString(redDots));
			return stringBuilder.ToString();
		}
	}

	public struct NotifyUpdatePlayerParamsData : IReceiveMessage, IMessage
	{
		public int paramID;

		public int value;

		public void FromPackage(ReceivePackage _package)
		{
			SInputStream inputStream = _package.InputStream;
			paramID = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
			value = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
		}

		public int GetMessageId()
		{
			return 1328;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Player.notifyUpdatePlayerParams");
			stringBuilder.Append(", paramID=");
			stringBuilder.Append(paramID);
			stringBuilder.Append(", value=");
			stringBuilder.Append(value);
			return stringBuilder.ToString();
		}
	}

	public struct NotifyEffectNoticeData : IReceiveMessage, IMessage
	{
		public int effectType;

		public List<int> effectParams;

		public int num;

		public void FromPackage(ReceivePackage _package)
		{
			SInputStream inputStream = _package.InputStream;
			effectType = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
			effectParams = (inputStream.HasRemaining() ? inputStream.Read_list_int() : null);
			num = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
		}

		public int GetMessageId()
		{
			return 1329;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Player.notifyEffectNotice");
			stringBuilder.Append(", effectType=");
			stringBuilder.Append(effectType);
			stringBuilder.Append(", effectParams=");
			stringBuilder.Append(ListExtensions.ToString(effectParams));
			stringBuilder.Append(", num=");
			stringBuilder.Append(num);
			return stringBuilder.ToString();
		}
	}

	public struct NotifyDailyResetData : IReceiveMessage, IMessage
	{
		public DailyResetPOD dailyReset;

		public void FromPackage(ReceivePackage _package)
		{
			SInputStream inputStream = _package.InputStream;
			dailyReset = (inputStream.HasRemaining() ? inputStream.Read_pod(DailyResetPOD.DynamicFactory) : null);
		}

		public int GetMessageId()
		{
			return 1330;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Player.notifyDailyReset");
			stringBuilder.Append(", dailyReset=");
			stringBuilder.Append(dailyReset);
			return stringBuilder.ToString();
		}
	}

	public struct NotifyUnLockAvatarFrameData : IReceiveMessage, IMessage
	{
		public int avatarFrame;

		public bool remove;

		public void FromPackage(ReceivePackage _package)
		{
			SInputStream inputStream = _package.InputStream;
			avatarFrame = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
			remove = inputStream.HasRemaining() && inputStream.Read_boolean();
		}

		public int GetMessageId()
		{
			return 1331;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Player.notifyUnLockAvatarFrame");
			stringBuilder.Append(", avatarFrame=");
			stringBuilder.Append(avatarFrame);
			stringBuilder.Append(", remove=");
			stringBuilder.Append(remove);
			return stringBuilder.ToString();
		}
	}

	public struct NotifyUnLockTitleData : IReceiveMessage, IMessage
	{
		public int title;

		public bool remove;

		public void FromPackage(ReceivePackage _package)
		{
			SInputStream inputStream = _package.InputStream;
			title = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
			remove = inputStream.HasRemaining() && inputStream.Read_boolean();
		}

		public int GetMessageId()
		{
			return 1332;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Player.notifyUnLockTitle");
			stringBuilder.Append(", title=");
			stringBuilder.Append(title);
			stringBuilder.Append(", remove=");
			stringBuilder.Append(remove);
			return stringBuilder.ToString();
		}
	}

	public struct NotifyExecutionData : IReceiveMessage, IMessage
	{
		public int id;

		public void FromPackage(ReceivePackage _package)
		{
			SInputStream inputStream = _package.InputStream;
			id = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
		}

		public int GetMessageId()
		{
			return 1333;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Player.notifyExecution");
			stringBuilder.Append(", id=");
			stringBuilder.Append(id);
			return stringBuilder.ToString();
		}
	}

	public struct NotifyAvatarTimelimitData : IReceiveMessage, IMessage
	{
		public Dictionary<int, int> avatarTimelimit;

		public void FromPackage(ReceivePackage _package)
		{
			SInputStream inputStream = _package.InputStream;
			avatarTimelimit = (inputStream.HasRemaining() ? inputStream.Read_map_int_int() : null);
		}

		public int GetMessageId()
		{
			return 1334;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Player.notifyAvatarTimelimit");
			stringBuilder.Append(", avatarTimelimit=");
			stringBuilder.Append(DictionaryExtensions.ToString(avatarTimelimit));
			return stringBuilder.ToString();
		}
	}

	public struct NotifyAvatarFrameTimelimitData : IReceiveMessage, IMessage
	{
		public Dictionary<int, int> avatarFrameTimelimit;

		public void FromPackage(ReceivePackage _package)
		{
			SInputStream inputStream = _package.InputStream;
			avatarFrameTimelimit = (inputStream.HasRemaining() ? inputStream.Read_map_int_int() : null);
		}

		public int GetMessageId()
		{
			return 1335;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Player.notifyAvatarFrameTimelimit");
			stringBuilder.Append(", avatarFrameTimelimit=");
			stringBuilder.Append(DictionaryExtensions.ToString(avatarFrameTimelimit));
			return stringBuilder.ToString();
		}
	}

	public struct NotifyTitleTimelimitData : IReceiveMessage, IMessage
	{
		public Dictionary<int, int> titleTimelimit;

		public void FromPackage(ReceivePackage _package)
		{
			SInputStream inputStream = _package.InputStream;
			titleTimelimit = (inputStream.HasRemaining() ? inputStream.Read_map_int_int() : null);
		}

		public int GetMessageId()
		{
			return 1336;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Player.notifyTitleTimelimit");
			stringBuilder.Append(", titleTimelimit=");
			stringBuilder.Append(DictionaryExtensions.ToString(titleTimelimit));
			return stringBuilder.ToString();
		}
	}

	public struct SetFavorMusicResultData : IReceiveMessage, IMessage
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
			return 1342;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Player.setFavorMusicResult");
			stringBuilder.Append(", code=");
			stringBuilder.Append(code);
			return stringBuilder.ToString();
		}
	}

	public struct SetFavorMusicSortResultData : IReceiveMessage, IMessage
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
			return 1343;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Player.setFavorMusicSortResult");
			stringBuilder.Append(", code=");
			stringBuilder.Append(code);
			return stringBuilder.ToString();
		}
	}

	public struct SetPhoneBackgroundResultData : IReceiveMessage, IMessage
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
			return 1344;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Player.setPhoneBackgroundResult");
			stringBuilder.Append(", code=");
			stringBuilder.Append(code);
			return stringBuilder.ToString();
		}
	}

	public struct NotifyUnlockMusicData : IReceiveMessage, IMessage
	{
		public int cid;

		public void FromPackage(ReceivePackage _package)
		{
			SInputStream inputStream = _package.InputStream;
			cid = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
		}

		public int GetMessageId()
		{
			return 1345;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Player.notifyUnlockMusic");
			stringBuilder.Append(", cid=");
			stringBuilder.Append(cid);
			return stringBuilder.ToString();
		}
	}

	public struct NotifyUnlockCustomUIBGData : IReceiveMessage, IMessage
	{
		public int cid;

		public void FromPackage(ReceivePackage _package)
		{
			SInputStream inputStream = _package.InputStream;
			cid = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
		}

		public int GetMessageId()
		{
			return 1346;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Player.notifyUnlockCustomUIBG");
			stringBuilder.Append(", cid=");
			stringBuilder.Append(cid);
			return stringBuilder.ToString();
		}
	}

	public struct SetChatFrameResultData : IReceiveMessage, IMessage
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
			return 1348;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Player.setChatFrameResult");
			stringBuilder.Append(", code=");
			stringBuilder.Append(code);
			return stringBuilder.ToString();
		}
	}

	public struct NotifyUnlockChatEmojiGroupData : IReceiveMessage, IMessage
	{
		public int group;

		public void FromPackage(ReceivePackage _package)
		{
			SInputStream inputStream = _package.InputStream;
			group = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
		}

		public int GetMessageId()
		{
			return 1349;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Player.notifyUnlockChatEmojiGroup");
			stringBuilder.Append(", group=");
			stringBuilder.Append(group);
			return stringBuilder.ToString();
		}
	}

	public struct NotifyUnlockChatFramesData : IReceiveMessage, IMessage
	{
		public int cid;

		public void FromPackage(ReceivePackage _package)
		{
			SInputStream inputStream = _package.InputStream;
			cid = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
		}

		public int GetMessageId()
		{
			return 1350;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Player.notifyUnlockChatFrames");
			stringBuilder.Append(", cid=");
			stringBuilder.Append(cid);
			return stringBuilder.ToString();
		}
	}

	public struct SetBirthdayResultData : IReceiveMessage, IMessage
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
			return 1352;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Player.setBirthdayResult");
			stringBuilder.Append(", code=");
			stringBuilder.Append(code);
			return stringBuilder.ToString();
		}
	}

	public struct NotifyUnlockAccessoryData : IReceiveMessage, IMessage
	{
		public int cid;

		public void FromPackage(ReceivePackage _package)
		{
			SInputStream inputStream = _package.InputStream;
			cid = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
		}

		public int GetMessageId()
		{
			return 1353;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Player.notifyUnlockAccessory");
			stringBuilder.Append(", cid=");
			stringBuilder.Append(cid);
			return stringBuilder.ToString();
		}
	}

	public struct TriggerSmallTheaterResultData : IReceiveMessage, IMessage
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
			return 1355;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Player.triggerSmallTheaterResult");
			stringBuilder.Append(", code=");
			stringBuilder.Append(code);
			return stringBuilder.ToString();
		}
	}

	public struct SetProfileCardThemeResultData : IReceiveMessage, IMessage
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
			return 1360;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Player.setProfileCardThemeResult");
			stringBuilder.Append(", code=");
			stringBuilder.Append(code);
			return stringBuilder.ToString();
		}
	}

	public struct SetProfileShowHeroesResultData : IReceiveMessage, IMessage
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
			return 1361;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Player.setProfileShowHeroesResult");
			stringBuilder.Append(", code=");
			stringBuilder.Append(code);
			return stringBuilder.ToString();
		}
	}

	public struct NotifyUnlockProfileThemeData : IReceiveMessage, IMessage
	{
		public int id;

		public void FromPackage(ReceivePackage _package)
		{
			SInputStream inputStream = _package.InputStream;
			id = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
		}

		public int GetMessageId()
		{
			return 1362;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Player.notifyUnlockProfileTheme");
			stringBuilder.Append(", id=");
			stringBuilder.Append(id);
			return stringBuilder.ToString();
		}
	}

	public struct NotifyUpdateWorldBossHighestRankData : IReceiveMessage, IMessage
	{
		public int type;

		public int value;

		public void FromPackage(ReceivePackage _package)
		{
			SInputStream inputStream = _package.InputStream;
			type = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
			value = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
		}

		public int GetMessageId()
		{
			return 1363;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Player.notifyUpdateWorldBossHighestRank");
			stringBuilder.Append(", type=");
			stringBuilder.Append(type);
			stringBuilder.Append(", value=");
			stringBuilder.Append(value);
			return stringBuilder.ToString();
		}
	}

	ISession GetSession();

	Dictionary<int, Package2MessageWrapper> INetClientModule.GetModuleFunction()
	{
		MessageWrapper.MessageFunction changeNameResult_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<ChangeNameResultData> messageWrapper = (MessageWrapper<ChangeNameResultData>)wrapper;
			SC_changeNameResult(session, ref messageWrapper.message);
			MessageWrapperPool<ChangeNameResultData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction setIntroResult_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<SetIntroResultData> messageWrapper = (MessageWrapper<SetIntroResultData>)wrapper;
			SC_setIntroResult(session, ref messageWrapper.message);
			MessageWrapperPool<SetIntroResultData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction setAvatarResult_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<SetAvatarResultData> messageWrapper = (MessageWrapper<SetAvatarResultData>)wrapper;
			SC_setAvatarResult(session, ref messageWrapper.message);
			MessageWrapperPool<SetAvatarResultData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction setAvatarFrameResult_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<SetAvatarFrameResultData> messageWrapper = (MessageWrapper<SetAvatarFrameResultData>)wrapper;
			SC_setAvatarFrameResult(session, ref messageWrapper.message);
			MessageWrapperPool<SetAvatarFrameResultData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction setTitleResult_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<SetTitleResultData> messageWrapper = (MessageWrapper<SetTitleResultData>)wrapper;
			SC_setTitleResult(session, ref messageWrapper.message);
			MessageWrapperPool<SetTitleResultData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction getPlayerProfileResult_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<GetPlayerProfileResultData> messageWrapper = (MessageWrapper<GetPlayerProfileResultData>)wrapper;
			SC_getPlayerProfileResult(session, ref messageWrapper.message);
			MessageWrapperPool<GetPlayerProfileResultData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction useGiftCodeResult_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<UseGiftCodeResultData> messageWrapper = (MessageWrapper<UseGiftCodeResultData>)wrapper;
			SC_useGiftCodeResult(session, ref messageWrapper.message);
			MessageWrapperPool<UseGiftCodeResultData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction refreshRedDotResult_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<RefreshRedDotResultData> messageWrapper = (MessageWrapper<RefreshRedDotResultData>)wrapper;
			SC_refreshRedDotResult(session, ref messageWrapper.message);
			MessageWrapperPool<RefreshRedDotResultData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction saveSettingDataResult_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<SaveSettingDataResultData> messageWrapper = (MessageWrapper<SaveSettingDataResultData>)wrapper;
			SC_saveSettingDataResult(session, ref messageWrapper.message);
			MessageWrapperPool<SaveSettingDataResultData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction updatePlayerInfo_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<UpdatePlayerInfoData> messageWrapper = (MessageWrapper<UpdatePlayerInfoData>)wrapper;
			SC_updatePlayerInfo(session, messageWrapper.message.update);
			MessageWrapperPool<UpdatePlayerInfoData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction notifyFunctionTypeOpen_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<NotifyFunctionTypeOpenData> messageWrapper = (MessageWrapper<NotifyFunctionTypeOpenData>)wrapper;
			SC_notifyFunctionTypeOpen(session, messageWrapper.message.functionTypeId);
			MessageWrapperPool<NotifyFunctionTypeOpenData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction notifyUnlockEvent_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<NotifyUnlockEventData> messageWrapper = (MessageWrapper<NotifyUnlockEventData>)wrapper;
			SC_notifyUnlockEvent(session, messageWrapper.message.eventCid);
			MessageWrapperPool<NotifyUnlockEventData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction notifyEnergyRecovery_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<NotifyEnergyRecoveryData> messageWrapper = (MessageWrapper<NotifyEnergyRecoveryData>)wrapper;
			SC_notifyEnergyRecovery(session, messageWrapper.message.energy, messageWrapper.message.nextRecoveryEnergyTime);
			MessageWrapperPool<NotifyEnergyRecoveryData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction updatePlayerGlobalBuff_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<UpdatePlayerGlobalBuffData> messageWrapper = (MessageWrapper<UpdatePlayerGlobalBuffData>)wrapper;
			SC_updatePlayerGlobalBuff(session, messageWrapper.message.globalBuffs);
			MessageWrapperPool<UpdatePlayerGlobalBuffData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction notifyUnLockAvatar_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<NotifyUnLockAvatarData> messageWrapper = (MessageWrapper<NotifyUnLockAvatarData>)wrapper;
			SC_notifyUnLockAvatar(session, messageWrapper.message.avatarId, messageWrapper.message.remove);
			MessageWrapperPool<NotifyUnLockAvatarData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction notifyRedDot_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<NotifyRedDotData> messageWrapper = (MessageWrapper<NotifyRedDotData>)wrapper;
			SC_notifyRedDot(session, messageWrapper.message.redDots);
			MessageWrapperPool<NotifyRedDotData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction notifyUpdatePlayerParams_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<NotifyUpdatePlayerParamsData> messageWrapper = (MessageWrapper<NotifyUpdatePlayerParamsData>)wrapper;
			SC_notifyUpdatePlayerParams(session, messageWrapper.message.paramID, messageWrapper.message.value);
			MessageWrapperPool<NotifyUpdatePlayerParamsData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction notifyEffectNotice_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<NotifyEffectNoticeData> messageWrapper = (MessageWrapper<NotifyEffectNoticeData>)wrapper;
			SC_notifyEffectNotice(session, messageWrapper.message.effectType, messageWrapper.message.effectParams, messageWrapper.message.num);
			MessageWrapperPool<NotifyEffectNoticeData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction notifyDailyReset_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<NotifyDailyResetData> messageWrapper = (MessageWrapper<NotifyDailyResetData>)wrapper;
			SC_notifyDailyReset(session, messageWrapper.message.dailyReset);
			MessageWrapperPool<NotifyDailyResetData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction notifyUnLockAvatarFrame_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<NotifyUnLockAvatarFrameData> messageWrapper = (MessageWrapper<NotifyUnLockAvatarFrameData>)wrapper;
			SC_notifyUnLockAvatarFrame(session, messageWrapper.message.avatarFrame, messageWrapper.message.remove);
			MessageWrapperPool<NotifyUnLockAvatarFrameData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction notifyUnLockTitle_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<NotifyUnLockTitleData> messageWrapper = (MessageWrapper<NotifyUnLockTitleData>)wrapper;
			SC_notifyUnLockTitle(session, messageWrapper.message.title, messageWrapper.message.remove);
			MessageWrapperPool<NotifyUnLockTitleData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction notifyExecution_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<NotifyExecutionData> messageWrapper = (MessageWrapper<NotifyExecutionData>)wrapper;
			SC_notifyExecution(session, messageWrapper.message.id);
			MessageWrapperPool<NotifyExecutionData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction notifyAvatarTimelimit_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<NotifyAvatarTimelimitData> messageWrapper = (MessageWrapper<NotifyAvatarTimelimitData>)wrapper;
			SC_notifyAvatarTimelimit(session, messageWrapper.message.avatarTimelimit);
			MessageWrapperPool<NotifyAvatarTimelimitData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction notifyAvatarFrameTimelimit_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<NotifyAvatarFrameTimelimitData> messageWrapper = (MessageWrapper<NotifyAvatarFrameTimelimitData>)wrapper;
			SC_notifyAvatarFrameTimelimit(session, messageWrapper.message.avatarFrameTimelimit);
			MessageWrapperPool<NotifyAvatarFrameTimelimitData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction notifyTitleTimelimit_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<NotifyTitleTimelimitData> messageWrapper = (MessageWrapper<NotifyTitleTimelimitData>)wrapper;
			SC_notifyTitleTimelimit(session, messageWrapper.message.titleTimelimit);
			MessageWrapperPool<NotifyTitleTimelimitData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction setFavorMusicResult_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<SetFavorMusicResultData> messageWrapper = (MessageWrapper<SetFavorMusicResultData>)wrapper;
			SC_setFavorMusicResult(session, ref messageWrapper.message);
			MessageWrapperPool<SetFavorMusicResultData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction setFavorMusicSortResult_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<SetFavorMusicSortResultData> messageWrapper = (MessageWrapper<SetFavorMusicSortResultData>)wrapper;
			SC_setFavorMusicSortResult(session, ref messageWrapper.message);
			MessageWrapperPool<SetFavorMusicSortResultData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction setPhoneBackgroundResult_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<SetPhoneBackgroundResultData> messageWrapper = (MessageWrapper<SetPhoneBackgroundResultData>)wrapper;
			SC_setPhoneBackgroundResult(session, ref messageWrapper.message);
			MessageWrapperPool<SetPhoneBackgroundResultData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction notifyUnlockMusic_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<NotifyUnlockMusicData> messageWrapper = (MessageWrapper<NotifyUnlockMusicData>)wrapper;
			SC_notifyUnlockMusic(session, messageWrapper.message.cid);
			MessageWrapperPool<NotifyUnlockMusicData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction notifyUnlockCustomUIBG_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<NotifyUnlockCustomUIBGData> messageWrapper = (MessageWrapper<NotifyUnlockCustomUIBGData>)wrapper;
			SC_notifyUnlockCustomUIBG(session, messageWrapper.message.cid);
			MessageWrapperPool<NotifyUnlockCustomUIBGData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction setChatFrameResult_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<SetChatFrameResultData> messageWrapper = (MessageWrapper<SetChatFrameResultData>)wrapper;
			SC_setChatFrameResult(session, ref messageWrapper.message);
			MessageWrapperPool<SetChatFrameResultData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction notifyUnlockChatEmojiGroup_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<NotifyUnlockChatEmojiGroupData> messageWrapper = (MessageWrapper<NotifyUnlockChatEmojiGroupData>)wrapper;
			SC_notifyUnlockChatEmojiGroup(session, messageWrapper.message.group);
			MessageWrapperPool<NotifyUnlockChatEmojiGroupData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction notifyUnlockChatFrames_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<NotifyUnlockChatFramesData> messageWrapper = (MessageWrapper<NotifyUnlockChatFramesData>)wrapper;
			SC_notifyUnlockChatFrames(session, messageWrapper.message.cid);
			MessageWrapperPool<NotifyUnlockChatFramesData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction setBirthdayResult_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<SetBirthdayResultData> messageWrapper = (MessageWrapper<SetBirthdayResultData>)wrapper;
			SC_setBirthdayResult(session, ref messageWrapper.message);
			MessageWrapperPool<SetBirthdayResultData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction notifyUnlockAccessory_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<NotifyUnlockAccessoryData> messageWrapper = (MessageWrapper<NotifyUnlockAccessoryData>)wrapper;
			SC_notifyUnlockAccessory(session, messageWrapper.message.cid);
			MessageWrapperPool<NotifyUnlockAccessoryData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction triggerSmallTheaterResult_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<TriggerSmallTheaterResultData> messageWrapper = (MessageWrapper<TriggerSmallTheaterResultData>)wrapper;
			SC_triggerSmallTheaterResult(session, ref messageWrapper.message);
			MessageWrapperPool<TriggerSmallTheaterResultData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction setProfileCardThemeResult_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<SetProfileCardThemeResultData> messageWrapper = (MessageWrapper<SetProfileCardThemeResultData>)wrapper;
			SC_setProfileCardThemeResult(session, ref messageWrapper.message);
			MessageWrapperPool<SetProfileCardThemeResultData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction setProfileShowHeroesResult_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<SetProfileShowHeroesResultData> messageWrapper = (MessageWrapper<SetProfileShowHeroesResultData>)wrapper;
			SC_setProfileShowHeroesResult(session, ref messageWrapper.message);
			MessageWrapperPool<SetProfileShowHeroesResultData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction notifyUnlockProfileTheme_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<NotifyUnlockProfileThemeData> messageWrapper = (MessageWrapper<NotifyUnlockProfileThemeData>)wrapper;
			SC_notifyUnlockProfileTheme(session, messageWrapper.message.id);
			MessageWrapperPool<NotifyUnlockProfileThemeData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction notifyUpdateWorldBossHighestRank_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<NotifyUpdateWorldBossHighestRankData> messageWrapper = (MessageWrapper<NotifyUpdateWorldBossHighestRankData>)wrapper;
			SC_notifyUpdateWorldBossHighestRank(session, messageWrapper.message.type, messageWrapper.message.value);
			MessageWrapperPool<NotifyUpdateWorldBossHighestRankData>.Put(messageWrapper);
		};
		return new Dictionary<int, Package2MessageWrapper>
		{
			{
				1312,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<ChangeNameResultData> messageWrapper = MessageWrapperPool<ChangeNameResultData>.Get();
					messageWrapper.Init(session, changeNameResult_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				1313,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<SetIntroResultData> messageWrapper = MessageWrapperPool<SetIntroResultData>.Get();
					messageWrapper.Init(session, setIntroResult_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				1314,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<SetAvatarResultData> messageWrapper = MessageWrapperPool<SetAvatarResultData>.Get();
					messageWrapper.Init(session, setAvatarResult_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				1315,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<SetAvatarFrameResultData> messageWrapper = MessageWrapperPool<SetAvatarFrameResultData>.Get();
					messageWrapper.Init(session, setAvatarFrameResult_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				1316,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<SetTitleResultData> messageWrapper = MessageWrapperPool<SetTitleResultData>.Get();
					messageWrapper.Init(session, setTitleResult_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				1317,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<GetPlayerProfileResultData> messageWrapper = MessageWrapperPool<GetPlayerProfileResultData>.Get();
					messageWrapper.Init(session, getPlayerProfileResult_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				1318,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<UseGiftCodeResultData> messageWrapper = MessageWrapperPool<UseGiftCodeResultData>.Get();
					messageWrapper.Init(session, useGiftCodeResult_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				1319,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<RefreshRedDotResultData> messageWrapper = MessageWrapperPool<RefreshRedDotResultData>.Get();
					messageWrapper.Init(session, refreshRedDotResult_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				1320,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<SaveSettingDataResultData> messageWrapper = MessageWrapperPool<SaveSettingDataResultData>.Get();
					messageWrapper.Init(session, saveSettingDataResult_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				1321,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<UpdatePlayerInfoData> messageWrapper = MessageWrapperPool<UpdatePlayerInfoData>.Get();
					messageWrapper.Init(session, updatePlayerInfo_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				1322,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<NotifyFunctionTypeOpenData> messageWrapper = MessageWrapperPool<NotifyFunctionTypeOpenData>.Get();
					messageWrapper.Init(session, notifyFunctionTypeOpen_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				1323,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<NotifyUnlockEventData> messageWrapper = MessageWrapperPool<NotifyUnlockEventData>.Get();
					messageWrapper.Init(session, notifyUnlockEvent_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				1324,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<NotifyEnergyRecoveryData> messageWrapper = MessageWrapperPool<NotifyEnergyRecoveryData>.Get();
					messageWrapper.Init(session, notifyEnergyRecovery_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				1325,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<UpdatePlayerGlobalBuffData> messageWrapper = MessageWrapperPool<UpdatePlayerGlobalBuffData>.Get();
					messageWrapper.Init(session, updatePlayerGlobalBuff_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				1326,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<NotifyUnLockAvatarData> messageWrapper = MessageWrapperPool<NotifyUnLockAvatarData>.Get();
					messageWrapper.Init(session, notifyUnLockAvatar_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				1327,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<NotifyRedDotData> messageWrapper = MessageWrapperPool<NotifyRedDotData>.Get();
					messageWrapper.Init(session, notifyRedDot_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				1328,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<NotifyUpdatePlayerParamsData> messageWrapper = MessageWrapperPool<NotifyUpdatePlayerParamsData>.Get();
					messageWrapper.Init(session, notifyUpdatePlayerParams_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				1329,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<NotifyEffectNoticeData> messageWrapper = MessageWrapperPool<NotifyEffectNoticeData>.Get();
					messageWrapper.Init(session, notifyEffectNotice_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				1330,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<NotifyDailyResetData> messageWrapper = MessageWrapperPool<NotifyDailyResetData>.Get();
					messageWrapper.Init(session, notifyDailyReset_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				1331,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<NotifyUnLockAvatarFrameData> messageWrapper = MessageWrapperPool<NotifyUnLockAvatarFrameData>.Get();
					messageWrapper.Init(session, notifyUnLockAvatarFrame_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				1332,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<NotifyUnLockTitleData> messageWrapper = MessageWrapperPool<NotifyUnLockTitleData>.Get();
					messageWrapper.Init(session, notifyUnLockTitle_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				1333,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<NotifyExecutionData> messageWrapper = MessageWrapperPool<NotifyExecutionData>.Get();
					messageWrapper.Init(session, notifyExecution_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				1334,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<NotifyAvatarTimelimitData> messageWrapper = MessageWrapperPool<NotifyAvatarTimelimitData>.Get();
					messageWrapper.Init(session, notifyAvatarTimelimit_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				1335,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<NotifyAvatarFrameTimelimitData> messageWrapper = MessageWrapperPool<NotifyAvatarFrameTimelimitData>.Get();
					messageWrapper.Init(session, notifyAvatarFrameTimelimit_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				1336,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<NotifyTitleTimelimitData> messageWrapper = MessageWrapperPool<NotifyTitleTimelimitData>.Get();
					messageWrapper.Init(session, notifyTitleTimelimit_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				1342,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<SetFavorMusicResultData> messageWrapper = MessageWrapperPool<SetFavorMusicResultData>.Get();
					messageWrapper.Init(session, setFavorMusicResult_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				1343,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<SetFavorMusicSortResultData> messageWrapper = MessageWrapperPool<SetFavorMusicSortResultData>.Get();
					messageWrapper.Init(session, setFavorMusicSortResult_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				1344,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<SetPhoneBackgroundResultData> messageWrapper = MessageWrapperPool<SetPhoneBackgroundResultData>.Get();
					messageWrapper.Init(session, setPhoneBackgroundResult_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				1345,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<NotifyUnlockMusicData> messageWrapper = MessageWrapperPool<NotifyUnlockMusicData>.Get();
					messageWrapper.Init(session, notifyUnlockMusic_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				1346,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<NotifyUnlockCustomUIBGData> messageWrapper = MessageWrapperPool<NotifyUnlockCustomUIBGData>.Get();
					messageWrapper.Init(session, notifyUnlockCustomUIBG_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				1348,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<SetChatFrameResultData> messageWrapper = MessageWrapperPool<SetChatFrameResultData>.Get();
					messageWrapper.Init(session, setChatFrameResult_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				1349,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<NotifyUnlockChatEmojiGroupData> messageWrapper = MessageWrapperPool<NotifyUnlockChatEmojiGroupData>.Get();
					messageWrapper.Init(session, notifyUnlockChatEmojiGroup_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				1350,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<NotifyUnlockChatFramesData> messageWrapper = MessageWrapperPool<NotifyUnlockChatFramesData>.Get();
					messageWrapper.Init(session, notifyUnlockChatFrames_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				1352,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<SetBirthdayResultData> messageWrapper = MessageWrapperPool<SetBirthdayResultData>.Get();
					messageWrapper.Init(session, setBirthdayResult_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				1353,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<NotifyUnlockAccessoryData> messageWrapper = MessageWrapperPool<NotifyUnlockAccessoryData>.Get();
					messageWrapper.Init(session, notifyUnlockAccessory_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				1355,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<TriggerSmallTheaterResultData> messageWrapper = MessageWrapperPool<TriggerSmallTheaterResultData>.Get();
					messageWrapper.Init(session, triggerSmallTheaterResult_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				1360,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<SetProfileCardThemeResultData> messageWrapper = MessageWrapperPool<SetProfileCardThemeResultData>.Get();
					messageWrapper.Init(session, setProfileCardThemeResult_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				1361,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<SetProfileShowHeroesResultData> messageWrapper = MessageWrapperPool<SetProfileShowHeroesResultData>.Get();
					messageWrapper.Init(session, setProfileShowHeroesResult_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				1362,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<NotifyUnlockProfileThemeData> messageWrapper = MessageWrapperPool<NotifyUnlockProfileThemeData>.Get();
					messageWrapper.Init(session, notifyUnlockProfileTheme_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				1363,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<NotifyUpdateWorldBossHighestRankData> messageWrapper = MessageWrapperPool<NotifyUpdateWorldBossHighestRankData>.Get();
					messageWrapper.Init(session, notifyUpdateWorldBossHighestRank_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			}
		};
	}

	void SC_changeNameResult(ISession session, ref ChangeNameResultData message)
	{
		_SC_changeNameResult(session, ref message);
	}

	void _SC_changeNameResult(ISession session, ref ChangeNameResultData message)
	{
		NetProtocolHelper.endCallRequest?.Invoke(1312, message.code);
		Singleton<MsgAsyncAwaiter<ChangeNameResultData>>.Instance.CompleteMsgAwait(ref message);
	}

	void SC_setIntroResult(ISession session, ref SetIntroResultData message)
	{
		_SC_setIntroResult(session, ref message);
	}

	void _SC_setIntroResult(ISession session, ref SetIntroResultData message)
	{
		NetProtocolHelper.endCallRequest?.Invoke(1313, message.code);
		Singleton<MsgAsyncAwaiter<SetIntroResultData>>.Instance.CompleteMsgAwait(ref message);
	}

	void SC_setAvatarResult(ISession session, ref SetAvatarResultData message)
	{
		_SC_setAvatarResult(session, ref message);
	}

	void _SC_setAvatarResult(ISession session, ref SetAvatarResultData message)
	{
		NetProtocolHelper.endCallRequest?.Invoke(1314, message.code);
		Singleton<MsgAsyncAwaiter<SetAvatarResultData>>.Instance.CompleteMsgAwait(ref message);
	}

	void SC_setAvatarFrameResult(ISession session, ref SetAvatarFrameResultData message)
	{
		_SC_setAvatarFrameResult(session, ref message);
	}

	void _SC_setAvatarFrameResult(ISession session, ref SetAvatarFrameResultData message)
	{
		NetProtocolHelper.endCallRequest?.Invoke(1315, message.code);
		Singleton<MsgAsyncAwaiter<SetAvatarFrameResultData>>.Instance.CompleteMsgAwait(ref message);
	}

	void SC_setTitleResult(ISession session, ref SetTitleResultData message)
	{
		_SC_setTitleResult(session, ref message);
	}

	void _SC_setTitleResult(ISession session, ref SetTitleResultData message)
	{
		NetProtocolHelper.endCallRequest?.Invoke(1316, message.code);
		Singleton<MsgAsyncAwaiter<SetTitleResultData>>.Instance.CompleteMsgAwait(ref message);
	}

	void SC_getPlayerProfileResult(ISession session, ref GetPlayerProfileResultData message)
	{
		_SC_getPlayerProfileResult(session, ref message);
	}

	void _SC_getPlayerProfileResult(ISession session, ref GetPlayerProfileResultData message)
	{
		NetProtocolHelper.endCallRequest?.Invoke(1317, message.code);
		Singleton<MsgAsyncAwaiter<GetPlayerProfileResultData>>.Instance.CompleteMsgAwait(ref message);
	}

	void SC_useGiftCodeResult(ISession session, ref UseGiftCodeResultData message)
	{
		_SC_useGiftCodeResult(session, ref message);
	}

	void _SC_useGiftCodeResult(ISession session, ref UseGiftCodeResultData message)
	{
		NetProtocolHelper.endCallRequest?.Invoke(1318, message.code);
		Singleton<MsgAsyncAwaiter<UseGiftCodeResultData>>.Instance.CompleteMsgAwait(ref message);
	}

	void SC_refreshRedDotResult(ISession session, ref RefreshRedDotResultData message)
	{
		_SC_refreshRedDotResult(session, ref message);
	}

	void _SC_refreshRedDotResult(ISession session, ref RefreshRedDotResultData message)
	{
		NetProtocolHelper.endCallRequest?.Invoke(1319, message.code);
		Singleton<MsgAsyncAwaiter<RefreshRedDotResultData>>.Instance.CompleteMsgAwait(ref message);
	}

	void SC_saveSettingDataResult(ISession session, ref SaveSettingDataResultData message)
	{
		_SC_saveSettingDataResult(session, ref message);
	}

	void _SC_saveSettingDataResult(ISession session, ref SaveSettingDataResultData message)
	{
		NetProtocolHelper.endCallRequest?.Invoke(1320, message.code);
		Singleton<MsgAsyncAwaiter<SaveSettingDataResultData>>.Instance.CompleteMsgAwait(ref message);
	}

	protected void SC_updatePlayerInfo(ISession session, UpdatePlayerInfoPOD update);

	protected void SC_notifyFunctionTypeOpen(ISession session, int functionTypeId);

	protected void SC_notifyUnlockEvent(ISession session, int eventCid);

	protected void SC_notifyEnergyRecovery(ISession session, int energy, int nextRecoveryEnergyTime);

	protected void SC_updatePlayerGlobalBuff(ISession session, List<GlobalBuffPOD> globalBuffs);

	protected void SC_notifyUnLockAvatar(ISession session, int avatarId, bool remove);

	protected void SC_notifyRedDot(ISession session, Dictionary<int, int> redDots);

	protected void SC_notifyUpdatePlayerParams(ISession session, int paramID, int value);

	protected void SC_notifyEffectNotice(ISession session, int effectType, List<int> effectParams, int num);

	protected void SC_notifyDailyReset(ISession session, DailyResetPOD dailyReset);

	protected void SC_notifyUnLockAvatarFrame(ISession session, int avatarFrame, bool remove);

	protected void SC_notifyUnLockTitle(ISession session, int title, bool remove);

	protected void SC_notifyExecution(ISession session, int id);

	protected void SC_notifyAvatarTimelimit(ISession session, Dictionary<int, int> avatarTimelimit);

	protected void SC_notifyAvatarFrameTimelimit(ISession session, Dictionary<int, int> avatarFrameTimelimit);

	protected void SC_notifyTitleTimelimit(ISession session, Dictionary<int, int> titleTimelimit);

	void SC_setFavorMusicResult(ISession session, ref SetFavorMusicResultData message)
	{
		_SC_setFavorMusicResult(session, ref message);
	}

	void _SC_setFavorMusicResult(ISession session, ref SetFavorMusicResultData message)
	{
		NetProtocolHelper.endCallRequest?.Invoke(1342, message.code);
		Singleton<MsgAsyncAwaiter<SetFavorMusicResultData>>.Instance.CompleteMsgAwait(ref message);
	}

	void SC_setFavorMusicSortResult(ISession session, ref SetFavorMusicSortResultData message)
	{
		_SC_setFavorMusicSortResult(session, ref message);
	}

	void _SC_setFavorMusicSortResult(ISession session, ref SetFavorMusicSortResultData message)
	{
		NetProtocolHelper.endCallRequest?.Invoke(1343, message.code);
		Singleton<MsgAsyncAwaiter<SetFavorMusicSortResultData>>.Instance.CompleteMsgAwait(ref message);
	}

	void SC_setPhoneBackgroundResult(ISession session, ref SetPhoneBackgroundResultData message)
	{
		_SC_setPhoneBackgroundResult(session, ref message);
	}

	void _SC_setPhoneBackgroundResult(ISession session, ref SetPhoneBackgroundResultData message)
	{
		NetProtocolHelper.endCallRequest?.Invoke(1344, message.code);
		Singleton<MsgAsyncAwaiter<SetPhoneBackgroundResultData>>.Instance.CompleteMsgAwait(ref message);
	}

	protected void SC_notifyUnlockMusic(ISession session, int cid);

	protected void SC_notifyUnlockCustomUIBG(ISession session, int cid);

	void SC_setChatFrameResult(ISession session, ref SetChatFrameResultData message)
	{
		_SC_setChatFrameResult(session, ref message);
	}

	void _SC_setChatFrameResult(ISession session, ref SetChatFrameResultData message)
	{
		NetProtocolHelper.endCallRequest?.Invoke(1348, message.code);
		Singleton<MsgAsyncAwaiter<SetChatFrameResultData>>.Instance.CompleteMsgAwait(ref message);
	}

	protected void SC_notifyUnlockChatEmojiGroup(ISession session, int group);

	protected void SC_notifyUnlockChatFrames(ISession session, int cid);

	void SC_setBirthdayResult(ISession session, ref SetBirthdayResultData message)
	{
		_SC_setBirthdayResult(session, ref message);
	}

	void _SC_setBirthdayResult(ISession session, ref SetBirthdayResultData message)
	{
		NetProtocolHelper.endCallRequest?.Invoke(1352, message.code);
		Singleton<MsgAsyncAwaiter<SetBirthdayResultData>>.Instance.CompleteMsgAwait(ref message);
	}

	protected void SC_notifyUnlockAccessory(ISession session, int cid);

	void SC_triggerSmallTheaterResult(ISession session, ref TriggerSmallTheaterResultData message)
	{
		_SC_triggerSmallTheaterResult(session, ref message);
	}

	void _SC_triggerSmallTheaterResult(ISession session, ref TriggerSmallTheaterResultData message)
	{
		NetProtocolHelper.endCallRequest?.Invoke(1355, message.code);
		Singleton<MsgAsyncAwaiter<TriggerSmallTheaterResultData>>.Instance.CompleteMsgAwait(ref message);
	}

	void SC_setProfileCardThemeResult(ISession session, ref SetProfileCardThemeResultData message)
	{
		_SC_setProfileCardThemeResult(session, ref message);
	}

	void _SC_setProfileCardThemeResult(ISession session, ref SetProfileCardThemeResultData message)
	{
		NetProtocolHelper.endCallRequest?.Invoke(1360, message.code);
		Singleton<MsgAsyncAwaiter<SetProfileCardThemeResultData>>.Instance.CompleteMsgAwait(ref message);
	}

	void SC_setProfileShowHeroesResult(ISession session, ref SetProfileShowHeroesResultData message)
	{
		_SC_setProfileShowHeroesResult(session, ref message);
	}

	void _SC_setProfileShowHeroesResult(ISession session, ref SetProfileShowHeroesResultData message)
	{
		NetProtocolHelper.endCallRequest?.Invoke(1361, message.code);
		Singleton<MsgAsyncAwaiter<SetProfileShowHeroesResultData>>.Instance.CompleteMsgAwait(ref message);
	}

	protected void SC_notifyUnlockProfileTheme(ISession session, int id);

	protected void SC_notifyUpdateWorldBossHighestRank(ISession session, int type, int value);

	UniTask<ChangeNameResultData> CS_changeName(string newName)
	{
		return _CS_changeName(newName);
	}

	UniTask<ChangeNameResultData> _CS_changeName(string newName)
	{
		ISession session = GetSession();
		if (session == null)
		{
			return UniTask.FromResult<ChangeNameResultData>(default);
		}
		UniTask<ChangeNameResultData> result = Singleton<MsgAsyncAwaiter<ChangeNameResultData>>.Instance.AddMsgAwait();
		if (result.Status == UniTaskStatus.Pending)
		{
			session.SendPack(Pack_for_changeName(newName));
			NetProtocolHelper.beginCallRequest?.Invoke(1312);
		}
		return result;
	}

	static SendPackage Pack_for_changeName(string newName)
	{
		SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
		sendPackage.Header.Messagid = 1302;
		sendPackage.StartWrite();
		sendPackage.OutputStream.Write_string(newName);
		return sendPackage;
	}

	UniTask<SetIntroResultData> CS_setIntro(string content)
	{
		return _CS_setIntro(content);
	}

	UniTask<SetIntroResultData> _CS_setIntro(string content)
	{
		ISession session = GetSession();
		if (session == null)
		{
			return UniTask.FromResult<SetIntroResultData>(default);
		}
		UniTask<SetIntroResultData> result = Singleton<MsgAsyncAwaiter<SetIntroResultData>>.Instance.AddMsgAwait();
		if (result.Status == UniTaskStatus.Pending)
		{
			session.SendPack(Pack_for_setIntro(content));
			NetProtocolHelper.beginCallRequest?.Invoke(1313);
		}
		return result;
	}

	static SendPackage Pack_for_setIntro(string content)
	{
		SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
		sendPackage.Header.Messagid = 1303;
		sendPackage.StartWrite();
		sendPackage.OutputStream.Write_string(content);
		return sendPackage;
	}

	UniTask<SetAvatarResultData> CS_setAvatar(int cid)
	{
		return _CS_setAvatar(cid);
	}

	UniTask<SetAvatarResultData> _CS_setAvatar(int cid)
	{
		ISession session = GetSession();
		if (session == null)
		{
			return UniTask.FromResult<SetAvatarResultData>(default);
		}
		UniTask<SetAvatarResultData> result = Singleton<MsgAsyncAwaiter<SetAvatarResultData>>.Instance.AddMsgAwait();
		if (result.Status == UniTaskStatus.Pending)
		{
			session.SendPack(Pack_for_setAvatar(cid));
			NetProtocolHelper.beginCallRequest?.Invoke(1314);
		}
		return result;
	}

	static SendPackage Pack_for_setAvatar(int cid)
	{
		SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
		sendPackage.Header.Messagid = 1304;
		sendPackage.StartWrite();
		sendPackage.OutputStream.Write_int(cid);
		return sendPackage;
	}

	UniTask<SetAvatarFrameResultData> CS_setAvatarFrame(int cid)
	{
		return _CS_setAvatarFrame(cid);
	}

	UniTask<SetAvatarFrameResultData> _CS_setAvatarFrame(int cid)
	{
		ISession session = GetSession();
		if (session == null)
		{
			return UniTask.FromResult<SetAvatarFrameResultData>(default);
		}
		UniTask<SetAvatarFrameResultData> result = Singleton<MsgAsyncAwaiter<SetAvatarFrameResultData>>.Instance.AddMsgAwait();
		if (result.Status == UniTaskStatus.Pending)
		{
			session.SendPack(Pack_for_setAvatarFrame(cid));
			NetProtocolHelper.beginCallRequest?.Invoke(1315);
		}
		return result;
	}

	static SendPackage Pack_for_setAvatarFrame(int cid)
	{
		SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
		sendPackage.Header.Messagid = 1305;
		sendPackage.StartWrite();
		sendPackage.OutputStream.Write_int(cid);
		return sendPackage;
	}

	UniTask<SetTitleResultData> CS_setTitle(int cid)
	{
		return _CS_setTitle(cid);
	}

	UniTask<SetTitleResultData> _CS_setTitle(int cid)
	{
		ISession session = GetSession();
		if (session == null)
		{
			return UniTask.FromResult<SetTitleResultData>(default);
		}
		UniTask<SetTitleResultData> result = Singleton<MsgAsyncAwaiter<SetTitleResultData>>.Instance.AddMsgAwait();
		if (result.Status == UniTaskStatus.Pending)
		{
			session.SendPack(Pack_for_setTitle(cid));
			NetProtocolHelper.beginCallRequest?.Invoke(1316);
		}
		return result;
	}

	static SendPackage Pack_for_setTitle(int cid)
	{
		SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
		sendPackage.Header.Messagid = 1306;
		sendPackage.StartWrite();
		sendPackage.OutputStream.Write_int(cid);
		return sendPackage;
	}

	UniTask<GetPlayerProfileResultData> CS_getPlayerProfile(string targetServerId, long targetPid)
	{
		return _CS_getPlayerProfile(targetServerId, targetPid);
	}

	UniTask<GetPlayerProfileResultData> _CS_getPlayerProfile(string targetServerId, long targetPid)
	{
		ISession session = GetSession();
		if (session == null)
		{
			return UniTask.FromResult<GetPlayerProfileResultData>(default);
		}
		UniTask<GetPlayerProfileResultData> result = Singleton<MsgAsyncAwaiter<GetPlayerProfileResultData>>.Instance.AddMsgAwait();
		if (result.Status == UniTaskStatus.Pending)
		{
			session.SendPack(Pack_for_getPlayerProfile(targetServerId, targetPid));
			NetProtocolHelper.beginCallRequest?.Invoke(1317);
		}
		return result;
	}

	static SendPackage Pack_for_getPlayerProfile(string targetServerId, long targetPid)
	{
		SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
		sendPackage.Header.Messagid = 1307;
		sendPackage.StartWrite();
		SOutputStream outputStream = sendPackage.OutputStream;
		outputStream.Write_string(targetServerId);
		outputStream.Write_long(targetPid);
		return sendPackage;
	}

	UniTask<UseGiftCodeResultData> CS_useGiftCode(string code)
	{
		return _CS_useGiftCode(code);
	}

	UniTask<UseGiftCodeResultData> _CS_useGiftCode(string code)
	{
		ISession session = GetSession();
		if (session == null)
		{
			return UniTask.FromResult<UseGiftCodeResultData>(default);
		}
		UniTask<UseGiftCodeResultData> result = Singleton<MsgAsyncAwaiter<UseGiftCodeResultData>>.Instance.AddMsgAwait();
		if (result.Status == UniTaskStatus.Pending)
		{
			session.SendPack(Pack_for_useGiftCode(code));
			NetProtocolHelper.beginCallRequest?.Invoke(1318);
		}
		return result;
	}

	static SendPackage Pack_for_useGiftCode(string code)
	{
		SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
		sendPackage.Header.Messagid = 1308;
		sendPackage.StartWrite();
		sendPackage.OutputStream.Write_string(code);
		return sendPackage;
	}

	bool CS_uploadGuideStatus(int id, int step, TriggerGuideType type)
	{
		return _CS_uploadGuideStatus(id, step, type);
	}

	bool _CS_uploadGuideStatus(int id, int step, TriggerGuideType type)
	{
		return GetSession()?.SendPack(Pack_for_uploadGuideStatus(id, step, type)) ?? false;
	}

	static SendPackage Pack_for_uploadGuideStatus(int id, int step, TriggerGuideType type)
	{
		SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
		sendPackage.Header.Messagid = 1309;
		sendPackage.StartWrite();
		SOutputStream outputStream = sendPackage.OutputStream;
		outputStream.Write_int(id);
		outputStream.Write_int(step);
		outputStream.Write_byte((sbyte)type);
		return sendPackage;
	}

	UniTask<RefreshRedDotResultData> CS_refreshRedDot(int type)
	{
		return _CS_refreshRedDot(type);
	}

	UniTask<RefreshRedDotResultData> _CS_refreshRedDot(int type)
	{
		ISession session = GetSession();
		if (session == null)
		{
			return UniTask.FromResult<RefreshRedDotResultData>(default);
		}
		UniTask<RefreshRedDotResultData> result = Singleton<MsgAsyncAwaiter<RefreshRedDotResultData>>.Instance.AddMsgAwait();
		if (result.Status == UniTaskStatus.Pending)
		{
			session.SendPack(Pack_for_refreshRedDot(type));
			NetProtocolHelper.beginCallRequest?.Invoke(1319);
		}
		return result;
	}

	static SendPackage Pack_for_refreshRedDot(int type)
	{
		SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
		sendPackage.Header.Messagid = 1310;
		sendPackage.StartWrite();
		sendPackage.OutputStream.Write_int(type);
		return sendPackage;
	}

	UniTask<SaveSettingDataResultData> CS_saveSettingData(string key, string value)
	{
		return _CS_saveSettingData(key, value);
	}

	UniTask<SaveSettingDataResultData> _CS_saveSettingData(string key, string value)
	{
		ISession session = GetSession();
		if (session == null)
		{
			return UniTask.FromResult<SaveSettingDataResultData>(default);
		}
		UniTask<SaveSettingDataResultData> result = Singleton<MsgAsyncAwaiter<SaveSettingDataResultData>>.Instance.AddMsgAwait();
		if (result.Status == UniTaskStatus.Pending)
		{
			session.SendPack(Pack_for_saveSettingData(key, value));
			NetProtocolHelper.beginCallRequest?.Invoke(1320);
		}
		return result;
	}

	static SendPackage Pack_for_saveSettingData(string key, string value)
	{
		SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
		sendPackage.Header.Messagid = 1311;
		sendPackage.StartWrite();
		SOutputStream outputStream = sendPackage.OutputStream;
		outputStream.Write_string(key);
		outputStream.Write_string(value);
		return sendPackage;
	}

	bool CS_uploadStoryCompleted(GamePlayAreaType areaType, int storyCid)
	{
		return _CS_uploadStoryCompleted(areaType, storyCid);
	}

	bool _CS_uploadStoryCompleted(GamePlayAreaType areaType, int storyCid)
	{
		return GetSession()?.SendPack(Pack_for_uploadStoryCompleted(areaType, storyCid)) ?? false;
	}

	static SendPackage Pack_for_uploadStoryCompleted(GamePlayAreaType areaType, int storyCid)
	{
		SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
		sendPackage.Header.Messagid = 1337;
		sendPackage.StartWrite();
		SOutputStream outputStream = sendPackage.OutputStream;
		outputStream.Write_byte((sbyte)areaType);
		outputStream.Write_int(storyCid);
		return sendPackage;
	}

	bool CS_uploadForewordProgress(int progress)
	{
		return _CS_uploadForewordProgress(progress);
	}

	bool _CS_uploadForewordProgress(int progress)
	{
		return GetSession()?.SendPack(Pack_for_uploadForewordProgress(progress)) ?? false;
	}

	static SendPackage Pack_for_uploadForewordProgress(int progress)
	{
		SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
		sendPackage.Header.Messagid = 1338;
		sendPackage.StartWrite();
		sendPackage.OutputStream.Write_int(progress);
		return sendPackage;
	}

	UniTask<SetFavorMusicResultData> CS_setFavorMusic(int cid, bool favor)
	{
		return _CS_setFavorMusic(cid, favor);
	}

	UniTask<SetFavorMusicResultData> _CS_setFavorMusic(int cid, bool favor)
	{
		ISession session = GetSession();
		if (session == null)
		{
			return UniTask.FromResult<SetFavorMusicResultData>(default);
		}
		UniTask<SetFavorMusicResultData> result = Singleton<MsgAsyncAwaiter<SetFavorMusicResultData>>.Instance.AddMsgAwait();
		if (result.Status == UniTaskStatus.Pending)
		{
			session.SendPack(Pack_for_setFavorMusic(cid, favor));
			NetProtocolHelper.beginCallRequest?.Invoke(1342);
		}
		return result;
	}

	static SendPackage Pack_for_setFavorMusic(int cid, bool favor)
	{
		SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
		sendPackage.Header.Messagid = 1339;
		sendPackage.StartWrite();
		SOutputStream outputStream = sendPackage.OutputStream;
		outputStream.Write_int(cid);
		outputStream.Write_boolean(favor);
		return sendPackage;
	}

	UniTask<SetFavorMusicSortResultData> CS_setFavorMusicSort(int cid, int index)
	{
		return _CS_setFavorMusicSort(cid, index);
	}

	UniTask<SetFavorMusicSortResultData> _CS_setFavorMusicSort(int cid, int index)
	{
		ISession session = GetSession();
		if (session == null)
		{
			return UniTask.FromResult<SetFavorMusicSortResultData>(default);
		}
		UniTask<SetFavorMusicSortResultData> result = Singleton<MsgAsyncAwaiter<SetFavorMusicSortResultData>>.Instance.AddMsgAwait();
		if (result.Status == UniTaskStatus.Pending)
		{
			session.SendPack(Pack_for_setFavorMusicSort(cid, index));
			NetProtocolHelper.beginCallRequest?.Invoke(1343);
		}
		return result;
	}

	static SendPackage Pack_for_setFavorMusicSort(int cid, int index)
	{
		SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
		sendPackage.Header.Messagid = 1340;
		sendPackage.StartWrite();
		SOutputStream outputStream = sendPackage.OutputStream;
		outputStream.Write_int(cid);
		outputStream.Write_int(index);
		return sendPackage;
	}

	UniTask<SetPhoneBackgroundResultData> CS_setPhoneBackground(int cid)
	{
		return _CS_setPhoneBackground(cid);
	}

	UniTask<SetPhoneBackgroundResultData> _CS_setPhoneBackground(int cid)
	{
		ISession session = GetSession();
		if (session == null)
		{
			return UniTask.FromResult<SetPhoneBackgroundResultData>(default);
		}
		UniTask<SetPhoneBackgroundResultData> result = Singleton<MsgAsyncAwaiter<SetPhoneBackgroundResultData>>.Instance.AddMsgAwait();
		if (result.Status == UniTaskStatus.Pending)
		{
			session.SendPack(Pack_for_setPhoneBackground(cid));
			NetProtocolHelper.beginCallRequest?.Invoke(1344);
		}
		return result;
	}

	static SendPackage Pack_for_setPhoneBackground(int cid)
	{
		SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
		sendPackage.Header.Messagid = 1341;
		sendPackage.StartWrite();
		sendPackage.OutputStream.Write_int(cid);
		return sendPackage;
	}

	UniTask<SetChatFrameResultData> CS_setChatFrame(int cid)
	{
		return _CS_setChatFrame(cid);
	}

	UniTask<SetChatFrameResultData> _CS_setChatFrame(int cid)
	{
		ISession session = GetSession();
		if (session == null)
		{
			return UniTask.FromResult<SetChatFrameResultData>(default);
		}
		UniTask<SetChatFrameResultData> result = Singleton<MsgAsyncAwaiter<SetChatFrameResultData>>.Instance.AddMsgAwait();
		if (result.Status == UniTaskStatus.Pending)
		{
			session.SendPack(Pack_for_setChatFrame(cid));
			NetProtocolHelper.beginCallRequest?.Invoke(1348);
		}
		return result;
	}

	static SendPackage Pack_for_setChatFrame(int cid)
	{
		SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
		sendPackage.Header.Messagid = 1347;
		sendPackage.StartWrite();
		sendPackage.OutputStream.Write_int(cid);
		return sendPackage;
	}

	UniTask<SetBirthdayResultData> CS_setBirthday(int time)
	{
		return _CS_setBirthday(time);
	}

	UniTask<SetBirthdayResultData> _CS_setBirthday(int time)
	{
		ISession session = GetSession();
		if (session == null)
		{
			return UniTask.FromResult<SetBirthdayResultData>(default);
		}
		UniTask<SetBirthdayResultData> result = Singleton<MsgAsyncAwaiter<SetBirthdayResultData>>.Instance.AddMsgAwait();
		if (result.Status == UniTaskStatus.Pending)
		{
			session.SendPack(Pack_for_setBirthday(time));
			NetProtocolHelper.beginCallRequest?.Invoke(1352);
		}
		return result;
	}

	static SendPackage Pack_for_setBirthday(int time)
	{
		SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
		sendPackage.Header.Messagid = 1351;
		sendPackage.StartWrite();
		sendPackage.OutputStream.Write_int(time);
		return sendPackage;
	}

	UniTask<TriggerSmallTheaterResultData> CS_triggerSmallTheater(int id)
	{
		return _CS_triggerSmallTheater(id);
	}

	UniTask<TriggerSmallTheaterResultData> _CS_triggerSmallTheater(int id)
	{
		ISession session = GetSession();
		if (session == null)
		{
			return UniTask.FromResult<TriggerSmallTheaterResultData>(default);
		}
		UniTask<TriggerSmallTheaterResultData> result = Singleton<MsgAsyncAwaiter<TriggerSmallTheaterResultData>>.Instance.AddMsgAwait();
		if (result.Status == UniTaskStatus.Pending)
		{
			session.SendPack(Pack_for_triggerSmallTheater(id));
			NetProtocolHelper.beginCallRequest?.Invoke(1355);
		}
		return result;
	}

	static SendPackage Pack_for_triggerSmallTheater(int id)
	{
		SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
		sendPackage.Header.Messagid = 1354;
		sendPackage.StartWrite();
		sendPackage.OutputStream.Write_int(id);
		return sendPackage;
	}

	bool CS_unlockKeyword(int id)
	{
		return _CS_unlockKeyword(id);
	}

	bool _CS_unlockKeyword(int id)
	{
		return GetSession()?.SendPack(Pack_for_unlockKeyword(id)) ?? false;
	}

	static SendPackage Pack_for_unlockKeyword(int id)
	{
		SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
		sendPackage.Header.Messagid = 1356;
		sendPackage.StartWrite();
		sendPackage.OutputStream.Write_int(id);
		return sendPackage;
	}

	bool CS_viewKeyword(int id)
	{
		return _CS_viewKeyword(id);
	}

	bool _CS_viewKeyword(int id)
	{
		return GetSession()?.SendPack(Pack_for_viewKeyword(id)) ?? false;
	}

	static SendPackage Pack_for_viewKeyword(int id)
	{
		SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
		sendPackage.Header.Messagid = 1357;
		sendPackage.StartWrite();
		sendPackage.OutputStream.Write_int(id);
		return sendPackage;
	}

	UniTask<SetProfileCardThemeResultData> CS_setProfileCardTheme(int id)
	{
		return _CS_setProfileCardTheme(id);
	}

	UniTask<SetProfileCardThemeResultData> _CS_setProfileCardTheme(int id)
	{
		ISession session = GetSession();
		if (session == null)
		{
			return UniTask.FromResult<SetProfileCardThemeResultData>(default);
		}
		UniTask<SetProfileCardThemeResultData> result = Singleton<MsgAsyncAwaiter<SetProfileCardThemeResultData>>.Instance.AddMsgAwait();
		if (result.Status == UniTaskStatus.Pending)
		{
			session.SendPack(Pack_for_setProfileCardTheme(id));
			NetProtocolHelper.beginCallRequest?.Invoke(1360);
		}
		return result;
	}

	static SendPackage Pack_for_setProfileCardTheme(int id)
	{
		SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
		sendPackage.Header.Messagid = 1358;
		sendPackage.StartWrite();
		sendPackage.OutputStream.Write_int(id);
		return sendPackage;
	}

	UniTask<SetProfileShowHeroesResultData> CS_setProfileShowHeroes(Dictionary<int, int> heroes)
	{
		return _CS_setProfileShowHeroes(heroes);
	}

	UniTask<SetProfileShowHeroesResultData> _CS_setProfileShowHeroes(Dictionary<int, int> heroes)
	{
		ISession session = GetSession();
		if (session == null)
		{
			return UniTask.FromResult<SetProfileShowHeroesResultData>(default);
		}
		UniTask<SetProfileShowHeroesResultData> result = Singleton<MsgAsyncAwaiter<SetProfileShowHeroesResultData>>.Instance.AddMsgAwait();
		if (result.Status == UniTaskStatus.Pending)
		{
			session.SendPack(Pack_for_setProfileShowHeroes(heroes));
			NetProtocolHelper.beginCallRequest?.Invoke(1361);
		}
		return result;
	}

	static SendPackage Pack_for_setProfileShowHeroes(Dictionary<int, int> heroes)
	{
		SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
		sendPackage.Header.Messagid = 1359;
		sendPackage.StartWrite();
		sendPackage.OutputStream.Write_map_int_int(heroes);
		return sendPackage;
	}
}
