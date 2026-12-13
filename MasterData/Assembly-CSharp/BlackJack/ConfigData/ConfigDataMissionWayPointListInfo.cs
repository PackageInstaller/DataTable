using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataMissionWayPointListInfo : IMessage<ConfigDataMissionWayPointListInfo>, IMessage, IEquatable<ConfigDataMissionWayPointListInfo>, IDeepCloneable<ConfigDataMissionWayPointListInfo>
{
	private static readonly MessageParser<ConfigDataMissionWayPointListInfo> _parser = new MessageParser<ConfigDataMissionWayPointListInfo>(() => new ConfigDataMissionWayPointListInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int WayPointListFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_WayPointList_codec = FieldCodec.ForInt32(26u);

	private RepeatedField<int> WayPointList_ = CommonFields.DefaultInts;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataMissionWayPointListInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataMissionWayPointListInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<int> WayPointList => WayPointList_;

	[DebuggerNonUserCode]
	public ConfigDataMissionWayPointListInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataMissionWayPointListInfo(ConfigDataMissionWayPointListInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		WayPointList_ = _1.WayPointList_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataMissionWayPointListInfo Clone()
	{
		return new ConfigDataMissionWayPointListInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataMissionWayPointListInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataMissionWayPointListInfo _1)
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
		if (!WayPointList_.Equals(_1.WayPointList_))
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
		num ^= WayPointList_.GetHashCode();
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
		WayPointList_.WriteTo(_1, _repeated_WayPointList_codec);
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
		num += WayPointList_.CalculateSize(_repeated_WayPointList_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataMissionWayPointListInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (WayPointList_ == CommonFields.DefaultInts)
		{
			WayPointList_ = CommonFields.TempInts;
			WayPointList_.Add(_1.WayPointList_);
			if (WayPointList_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				WayPointList_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			WayPointList_.Add(_1.WayPointList_);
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
			case 26u:
				if (WayPointList_ == CommonFields.DefaultInts)
				{
					WayPointList_ = CommonFields.TempInts;
					WayPointList_.AddEntriesFrom(_1, _repeated_WayPointList_codec);
					if (WayPointList_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						WayPointList_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					WayPointList_.AddEntriesFrom(_1, _repeated_WayPointList_codec);
				}
				break;
			}
		}
	}
}
