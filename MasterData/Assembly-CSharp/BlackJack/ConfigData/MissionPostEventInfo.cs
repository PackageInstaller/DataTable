using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class MissionPostEventInfo : IMessage<MissionPostEventInfo>, IMessage, IEquatable<MissionPostEventInfo>, IDeepCloneable<MissionPostEventInfo>
{
	private static readonly MessageParser<MissionPostEventInfo> _parser = new MessageParser<MissionPostEventInfo>(() => new MissionPostEventInfo());

	private UnknownFieldSet _unknownFields;

	public const int PostEventTypeFieldNumber = 1;

	private MissionPostEventType PostEventType_;

	public const int P1FieldNumber = 2;

	private int P1_;

	public const int P2FieldNumber = 3;

	private int P2_;

	[DebuggerNonUserCode]
	public static MessageParser<MissionPostEventInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SubDataDefineReflection.Descriptor.MessageTypes.get_Item(150);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public MissionPostEventType PostEventType
	{
		get
		{
			return PostEventType_;
		}
		set
		{
			PostEventType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int P1
	{
		get
		{
			return P1_;
		}
		set
		{
			P1_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int P2
	{
		get
		{
			return P2_;
		}
		set
		{
			P2_ = value;
		}
	}

	[DebuggerNonUserCode]
	public MissionPostEventInfo()
	{
	}

	[DebuggerNonUserCode]
	public MissionPostEventInfo(MissionPostEventInfo _1)
		: this()
	{
		PostEventType_ = _1.PostEventType_;
		P1_ = _1.P1_;
		P2_ = _1.P2_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public MissionPostEventInfo Clone()
	{
		return new MissionPostEventInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as MissionPostEventInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(MissionPostEventInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (PostEventType != _1.PostEventType)
		{
			return false;
		}
		if (P1 != _1.P1)
		{
			return false;
		}
		if (P2 != _1.P2)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (PostEventType != MissionPostEventType.MissionPostEventType_None)
		{
			num ^= PostEventType.GetHashCode();
		}
		if (P1 != 0)
		{
			num ^= P1.GetHashCode();
		}
		if (P2 != 0)
		{
			num ^= P2.GetHashCode();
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
		if (PostEventType != MissionPostEventType.MissionPostEventType_None)
		{
			_1.WriteRawTag(8);
			_1.WriteEnum((int)PostEventType);
		}
		if (P1 != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(P1);
		}
		if (P2 != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(P2);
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
		if (PostEventType != MissionPostEventType.MissionPostEventType_None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)PostEventType);
		}
		if (P1 != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(P1);
		}
		if (P2 != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(P2);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(MissionPostEventInfo _1)
	{
		if (_1 != null)
		{
			if (_1.PostEventType != MissionPostEventType.MissionPostEventType_None)
			{
				PostEventType = _1.PostEventType;
			}
			if (_1.P1 != 0)
			{
				P1 = _1.P1;
			}
			if (_1.P2 != 0)
			{
				P2 = _1.P2;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
		}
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
			case 8u:
				PostEventType_ = (MissionPostEventType)_1.ReadEnum();
				break;
			case 16u:
				P1 = _1.ReadInt32();
				break;
			case 24u:
				P2 = _1.ReadInt32();
				break;
			}
		}
	}
}
