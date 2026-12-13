using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataFengShenRelationInfo : IMessage<ConfigDataFengShenRelationInfo>, IMessage, IEquatable<ConfigDataFengShenRelationInfo>, IDeepCloneable<ConfigDataFengShenRelationInfo>
{
	private static readonly MessageParser<ConfigDataFengShenRelationInfo> _parser = new MessageParser<ConfigDataFengShenRelationInfo>(() => new ConfigDataFengShenRelationInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int CharIdFieldNumber = 3;

	private int CharId_;

	public const int RoundIdFieldNumber = 4;

	private int RoundId_;

	public const int LoopFieldNumber = 5;

	private int Loop_;

	public const int ScheduleFieldNumber = 6;

	private int Schedule_;

	public const int MapEventRandomIdFieldNumber = 7;

	private int MapEventRandomId_;

	public const int FixedMapEventsFieldNumber = 8;

	private static readonly FieldCodec<IntPair> _repeated_FixedMapEvents_codec = FieldCodec.ForMessage(66u, IntPair.Parser);

	private RepeatedField<IntPair> FixedMapEvents_ = CommonFields.DefaultIntPairs;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataFengShenRelationInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataFengShenRelationInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int CharId
	{
		get
		{
			return CharId_;
		}
		set
		{
			CharId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int RoundId
	{
		get
		{
			return RoundId_;
		}
		set
		{
			RoundId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Loop
	{
		get
		{
			return Loop_;
		}
		set
		{
			Loop_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Schedule
	{
		get
		{
			return Schedule_;
		}
		set
		{
			Schedule_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int MapEventRandomId
	{
		get
		{
			return MapEventRandomId_;
		}
		set
		{
			MapEventRandomId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<IntPair> FixedMapEvents => FixedMapEvents_;

	[DebuggerNonUserCode]
	public ConfigDataFengShenRelationInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataFengShenRelationInfo(ConfigDataFengShenRelationInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		CharId_ = _1.CharId_;
		RoundId_ = _1.RoundId_;
		Loop_ = _1.Loop_;
		Schedule_ = _1.Schedule_;
		MapEventRandomId_ = _1.MapEventRandomId_;
		FixedMapEvents_ = _1.FixedMapEvents_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataFengShenRelationInfo Clone()
	{
		return new ConfigDataFengShenRelationInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataFengShenRelationInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataFengShenRelationInfo _1)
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
		if (CharId != _1.CharId)
		{
			return false;
		}
		if (RoundId != _1.RoundId)
		{
			return false;
		}
		if (Loop != _1.Loop)
		{
			return false;
		}
		if (Schedule != _1.Schedule)
		{
			return false;
		}
		if (MapEventRandomId != _1.MapEventRandomId)
		{
			return false;
		}
		if (!FixedMapEvents_.Equals(_1.FixedMapEvents_))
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
		if (CharId != 0)
		{
			num ^= CharId.GetHashCode();
		}
		if (RoundId != 0)
		{
			num ^= RoundId.GetHashCode();
		}
		if (Loop != 0)
		{
			num ^= Loop.GetHashCode();
		}
		if (Schedule != 0)
		{
			num ^= Schedule.GetHashCode();
		}
		if (MapEventRandomId != 0)
		{
			num ^= MapEventRandomId.GetHashCode();
		}
		num ^= FixedMapEvents_.GetHashCode();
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
		if (CharId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(CharId);
		}
		if (RoundId != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(RoundId);
		}
		if (Loop != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(Loop);
		}
		if (Schedule != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(Schedule);
		}
		if (MapEventRandomId != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteInt32(MapEventRandomId);
		}
		FixedMapEvents_.WriteTo(_1, _repeated_FixedMapEvents_codec);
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
		if (CharId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CharId);
		}
		if (RoundId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RoundId);
		}
		if (Loop != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Loop);
		}
		if (Schedule != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Schedule);
		}
		if (MapEventRandomId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MapEventRandomId);
		}
		num += FixedMapEvents_.CalculateSize(_repeated_FixedMapEvents_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataFengShenRelationInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.CharId != 0)
		{
			CharId = _1.CharId;
		}
		if (_1.RoundId != 0)
		{
			RoundId = _1.RoundId;
		}
		if (_1.Loop != 0)
		{
			Loop = _1.Loop;
		}
		if (_1.Schedule != 0)
		{
			Schedule = _1.Schedule;
		}
		if (_1.MapEventRandomId != 0)
		{
			MapEventRandomId = _1.MapEventRandomId;
		}
		if (FixedMapEvents_ == CommonFields.DefaultIntPairs)
		{
			FixedMapEvents_ = CommonFields.TempIntPairs;
			FixedMapEvents_.Add(_1.FixedMapEvents_);
			if (FixedMapEvents_.Count != 0)
			{
				CommonFields.TempIntPairs = new RepeatedField<IntPair>();
			}
			else
			{
				FixedMapEvents_ = CommonFields.DefaultIntPairs;
			}
		}
		else
		{
			FixedMapEvents_.Add(_1.FixedMapEvents_);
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
				CharId = _1.ReadInt32();
				break;
			case 32u:
				RoundId = _1.ReadInt32();
				break;
			case 40u:
				Loop = _1.ReadInt32();
				break;
			case 48u:
				Schedule = _1.ReadInt32();
				break;
			case 56u:
				MapEventRandomId = _1.ReadInt32();
				break;
			case 66u:
				if (FixedMapEvents_ == CommonFields.DefaultIntPairs)
				{
					FixedMapEvents_ = CommonFields.TempIntPairs;
					FixedMapEvents_.AddEntriesFrom(_1, _repeated_FixedMapEvents_codec);
					if (FixedMapEvents_.Count != 0)
					{
						CommonFields.TempIntPairs = new RepeatedField<IntPair>();
					}
					else
					{
						FixedMapEvents_ = CommonFields.DefaultIntPairs;
					}
				}
				else
				{
					FixedMapEvents_.AddEntriesFrom(_1, _repeated_FixedMapEvents_codec);
				}
				break;
			}
		}
	}
}
