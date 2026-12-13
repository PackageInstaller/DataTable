using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataXiyouWayPointInfo : IMessage<ConfigDataXiyouWayPointInfo>, IMessage, IEquatable<ConfigDataXiyouWayPointInfo>, IDeepCloneable<ConfigDataXiyouWayPointInfo>
{
	private static readonly MessageParser<ConfigDataXiyouWayPointInfo> _parser = new MessageParser<ConfigDataXiyouWayPointInfo>(() => new ConfigDataXiyouWayPointInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int TypeFieldNumber = 3;

	private XiyouWayPointType Type_;

	public const int EventFieldNumber = 4;

	private int Event_;

	public const int MutualPointIdListFieldNumber = 5;

	private static readonly FieldCodec<int> _repeated_MutualPointIdList_codec = FieldCodec.ForInt32(42u);

	private RepeatedField<int> MutualPointIdList_ = CommonFields.DefaultInts;

	public const int DescStrKeyFieldNumber = 6;

	private string DescStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataXiyouWayPointInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataXiyouWayPointInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public XiyouWayPointType Type
	{
		get
		{
			return Type_;
		}
		set
		{
			Type_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Event
	{
		get
		{
			return Event_;
		}
		set
		{
			Event_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> MutualPointIdList => MutualPointIdList_;

	[DebuggerNonUserCode]
	public string DescStrKey
	{
		get
		{
			return DescStrKey_;
		}
		set
		{
			DescStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string Desc => ConfigDataUtils._0024MGb(DescStrKey);

	[DebuggerNonUserCode]
	public ConfigDataXiyouWayPointInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataXiyouWayPointInfo(ConfigDataXiyouWayPointInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		Type_ = _1.Type_;
		Event_ = _1.Event_;
		MutualPointIdList_ = _1.MutualPointIdList_.Clone();
		DescStrKey_ = _1.DescStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataXiyouWayPointInfo Clone()
	{
		return new ConfigDataXiyouWayPointInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataXiyouWayPointInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataXiyouWayPointInfo _1)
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
		if (Type != _1.Type)
		{
			return false;
		}
		if (Event != _1.Event)
		{
			return false;
		}
		if (!MutualPointIdList_.Equals(_1.MutualPointIdList_))
		{
			return false;
		}
		if (DescStrKey != _1.DescStrKey)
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
		if (Type != XiyouWayPointType.XiyouWayPointType_None)
		{
			num ^= Type.GetHashCode();
		}
		if (Event != 0)
		{
			num ^= Event.GetHashCode();
		}
		num ^= MutualPointIdList_.GetHashCode();
		if (DescStrKey.Length != 0)
		{
			num ^= DescStrKey.GetHashCode();
		}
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
		if (Type != XiyouWayPointType.XiyouWayPointType_None)
		{
			_1.WriteRawTag(24);
			_1.WriteEnum((int)Type);
		}
		if (Event != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(Event);
		}
		MutualPointIdList_.WriteTo(_1, _repeated_MutualPointIdList_codec);
		if (DescStrKey.Length != 0)
		{
			_1.WriteRawTag(50);
			_1.WriteString(DescStrKey);
		}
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
		if (Type != XiyouWayPointType.XiyouWayPointType_None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Type);
		}
		if (Event != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Event);
		}
		num += MutualPointIdList_.CalculateSize(_repeated_MutualPointIdList_codec);
		if (DescStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DescStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataXiyouWayPointInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.Type != XiyouWayPointType.XiyouWayPointType_None)
		{
			Type = _1.Type;
		}
		if (_1.Event != 0)
		{
			Event = _1.Event;
		}
		if (MutualPointIdList_ == CommonFields.DefaultInts)
		{
			MutualPointIdList_ = CommonFields.TempInts;
			MutualPointIdList_.Add(_1.MutualPointIdList_);
			if (MutualPointIdList_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				MutualPointIdList_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			MutualPointIdList_.Add(_1.MutualPointIdList_);
		}
		if (_1.DescStrKey.Length != 0)
		{
			DescStrKey = _1.DescStrKey;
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
				Type_ = (XiyouWayPointType)_1.ReadEnum();
				break;
			case 32u:
				Event = _1.ReadInt32();
				break;
			case 40u:
			case 42u:
				if (MutualPointIdList_ == CommonFields.DefaultInts)
				{
					MutualPointIdList_ = CommonFields.TempInts;
					MutualPointIdList_.AddEntriesFrom(_1, _repeated_MutualPointIdList_codec);
					if (MutualPointIdList_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						MutualPointIdList_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					MutualPointIdList_.AddEntriesFrom(_1, _repeated_MutualPointIdList_codec);
				}
				break;
			case 50u:
				DescStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
