using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataCrosswordLevelInfo : IMessage<ConfigDataCrosswordLevelInfo>, IMessage, IEquatable<ConfigDataCrosswordLevelInfo>, IDeepCloneable<ConfigDataCrosswordLevelInfo>
{
	private static readonly MessageParser<ConfigDataCrosswordLevelInfo> _parser = new MessageParser<ConfigDataCrosswordLevelInfo>(() => new ConfigDataCrosswordLevelInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int SceneIdFieldNumber = 3;

	private int SceneId_;

	public const int FirstEnergySuccessFieldNumber = 4;

	private int FirstEnergySuccess_;

	public const int UnlockDayFieldNumber = 5;

	private int UnlockDay_;

	public const int MapIdFieldNumber = 6;

	private int MapId_;

	public const int UnlockWordListFieldNumber = 7;

	private static readonly FieldCodec<CrosswordUnlockInfo> _repeated_UnlockWordList_codec = FieldCodec.ForMessage(58u, CrosswordUnlockInfo.Parser);

	private RepeatedField<CrosswordUnlockInfo> UnlockWordList_ = CommonFields.DefaultCrosswordUnlockInfos;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataCrosswordLevelInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataCrosswordLevelInfoReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int ID
	{
		get
		{
			return ID_;
		}
		set
		{
			ID_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SceneId
	{
		get
		{
			return SceneId_;
		}
		set
		{
			SceneId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int FirstEnergySuccess
	{
		get
		{
			return FirstEnergySuccess_;
		}
		set
		{
			FirstEnergySuccess_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int UnlockDay
	{
		get
		{
			return UnlockDay_;
		}
		set
		{
			UnlockDay_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int MapId
	{
		get
		{
			return MapId_;
		}
		set
		{
			MapId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<CrosswordUnlockInfo> UnlockWordList => UnlockWordList_;

	[DebuggerNonUserCode]
	public ConfigDataCrosswordLevelInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataCrosswordLevelInfo(ConfigDataCrosswordLevelInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		SceneId_ = _1.SceneId_;
		FirstEnergySuccess_ = _1.FirstEnergySuccess_;
		UnlockDay_ = _1.UnlockDay_;
		MapId_ = _1.MapId_;
		UnlockWordList_ = _1.UnlockWordList_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataCrosswordLevelInfo Clone()
	{
		return new ConfigDataCrosswordLevelInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataCrosswordLevelInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataCrosswordLevelInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (ID != _1.ID)
		{
			return false;
		}
		if (SceneId != _1.SceneId)
		{
			return false;
		}
		if (FirstEnergySuccess != _1.FirstEnergySuccess)
		{
			return false;
		}
		if (UnlockDay != _1.UnlockDay)
		{
			return false;
		}
		if (MapId != _1.MapId)
		{
			return false;
		}
		if (!UnlockWordList_.Equals(_1.UnlockWordList_))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ID != 0)
		{
			num ^= ID.GetHashCode();
		}
		if (SceneId != 0)
		{
			num ^= SceneId.GetHashCode();
		}
		if (FirstEnergySuccess != 0)
		{
			num ^= FirstEnergySuccess.GetHashCode();
		}
		if (UnlockDay != 0)
		{
			num ^= UnlockDay.GetHashCode();
		}
		if (MapId != 0)
		{
			num ^= MapId.GetHashCode();
		}
		num ^= UnlockWordList_.GetHashCode();
		if (_unknownFields != null)
		{
			num ^= _unknownFields.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return JsonFormatter.ToDiagnosticString(this);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (SceneId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(SceneId);
		}
		if (FirstEnergySuccess != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(FirstEnergySuccess);
		}
		if (UnlockDay != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(UnlockDay);
		}
		if (MapId != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(MapId);
		}
		UnlockWordList_.WriteTo(_1, _repeated_UnlockWordList_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (ID != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ID);
		}
		if (SceneId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SceneId);
		}
		if (FirstEnergySuccess != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FirstEnergySuccess);
		}
		if (UnlockDay != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(UnlockDay);
		}
		if (MapId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MapId);
		}
		num += UnlockWordList_.CalculateSize(_repeated_UnlockWordList_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataCrosswordLevelInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.SceneId != 0)
		{
			SceneId = _1.SceneId;
		}
		if (_1.FirstEnergySuccess != 0)
		{
			FirstEnergySuccess = _1.FirstEnergySuccess;
		}
		if (_1.UnlockDay != 0)
		{
			UnlockDay = _1.UnlockDay;
		}
		if (_1.MapId != 0)
		{
			MapId = _1.MapId;
		}
		if (UnlockWordList_ == CommonFields.DefaultCrosswordUnlockInfos)
		{
			UnlockWordList_ = CommonFields.TempCrosswordUnlockInfos;
			UnlockWordList_.Add(_1.UnlockWordList_);
			if (UnlockWordList_.Count != 0)
			{
				CommonFields.TempCrosswordUnlockInfos = new RepeatedField<CrosswordUnlockInfo>();
			}
			else
			{
				UnlockWordList_ = CommonFields.DefaultCrosswordUnlockInfos;
			}
		}
		else
		{
			UnlockWordList_.Add(_1.UnlockWordList_);
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream _1)
	{
		uint num;
		while ((num = _1.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, _1);
				break;
			case 16u:
				ID = _1.ReadInt32();
				break;
			case 24u:
				SceneId = _1.ReadInt32();
				break;
			case 32u:
				FirstEnergySuccess = _1.ReadInt32();
				break;
			case 40u:
				UnlockDay = _1.ReadInt32();
				break;
			case 48u:
				MapId = _1.ReadInt32();
				break;
			case 58u:
				if (UnlockWordList_ == CommonFields.DefaultCrosswordUnlockInfos)
				{
					UnlockWordList_ = CommonFields.TempCrosswordUnlockInfos;
					UnlockWordList_.AddEntriesFrom(_1, _repeated_UnlockWordList_codec);
					if (UnlockWordList_.Count != 0)
					{
						CommonFields.TempCrosswordUnlockInfos = new RepeatedField<CrosswordUnlockInfo>();
					}
					else
					{
						UnlockWordList_ = CommonFields.DefaultCrosswordUnlockInfos;
					}
				}
				else
				{
					UnlockWordList_.AddEntriesFrom(_1, _repeated_UnlockWordList_codec);
				}
				break;
			}
		}
	}
}
