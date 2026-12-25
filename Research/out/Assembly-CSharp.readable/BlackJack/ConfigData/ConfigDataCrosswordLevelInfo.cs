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
	public ConfigDataCrosswordLevelInfo(ConfigDataCrosswordLevelInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		SceneId_ = p1.SceneId_;
		FirstEnergySuccess_ = p1.FirstEnergySuccess_;
		UnlockDay_ = p1.UnlockDay_;
		MapId_ = p1.MapId_;
		UnlockWordList_ = p1.UnlockWordList_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataCrosswordLevelInfo Clone()
	{
		return new ConfigDataCrosswordLevelInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataCrosswordLevelInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataCrosswordLevelInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (ID != p1.ID)
		{
			return false;
		}
		if (SceneId != p1.SceneId)
		{
			return false;
		}
		if (FirstEnergySuccess != p1.FirstEnergySuccess)
		{
			return false;
		}
		if (UnlockDay != p1.UnlockDay)
		{
			return false;
		}
		if (MapId != p1.MapId)
		{
			return false;
		}
		if (!UnlockWordList_.Equals(p1.UnlockWordList_))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		if (SceneId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(SceneId);
		}
		if (FirstEnergySuccess != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(FirstEnergySuccess);
		}
		if (UnlockDay != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(UnlockDay);
		}
		if (MapId != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(MapId);
		}
		UnlockWordList_.WriteTo(p1, _repeated_UnlockWordList_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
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
	public void MergeFrom(ConfigDataCrosswordLevelInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.SceneId != 0)
		{
			SceneId = p1.SceneId;
		}
		if (p1.FirstEnergySuccess != 0)
		{
			FirstEnergySuccess = p1.FirstEnergySuccess;
		}
		if (p1.UnlockDay != 0)
		{
			UnlockDay = p1.UnlockDay;
		}
		if (p1.MapId != 0)
		{
			MapId = p1.MapId;
		}
		if (UnlockWordList_ == CommonFields.DefaultCrosswordUnlockInfos)
		{
			UnlockWordList_ = CommonFields.TempCrosswordUnlockInfos;
			UnlockWordList_.Add(p1.UnlockWordList_);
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
			UnlockWordList_.Add(p1.UnlockWordList_);
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream p1)
	{
		uint num;
		while ((num = p1.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, p1);
				break;
			case 16u:
				ID = p1.ReadInt32();
				break;
			case 24u:
				SceneId = p1.ReadInt32();
				break;
			case 32u:
				FirstEnergySuccess = p1.ReadInt32();
				break;
			case 40u:
				UnlockDay = p1.ReadInt32();
				break;
			case 48u:
				MapId = p1.ReadInt32();
				break;
			case 58u:
				if (UnlockWordList_ == CommonFields.DefaultCrosswordUnlockInfos)
				{
					UnlockWordList_ = CommonFields.TempCrosswordUnlockInfos;
					UnlockWordList_.AddEntriesFrom(p1, _repeated_UnlockWordList_codec);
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
					UnlockWordList_.AddEntriesFrom(p1, _repeated_UnlockWordList_codec);
				}
				break;
			}
		}
	}
}
