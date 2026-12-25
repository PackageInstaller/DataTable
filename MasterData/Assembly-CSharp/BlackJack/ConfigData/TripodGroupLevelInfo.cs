using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class TripodGroupLevelInfo : IMessage<TripodGroupLevelInfo>, IMessage, IEquatable<TripodGroupLevelInfo>, IDeepCloneable<TripodGroupLevelInfo>
{
	private static readonly MessageParser<TripodGroupLevelInfo> _parser = new MessageParser<TripodGroupLevelInfo>(() => new TripodGroupLevelInfo());

	private UnknownFieldSet _unknownFields;

	public const int GroupIdFieldNumber = 1;

	private int GroupId_;

	public const int LevelFieldNumber = 2;

	private int Level_;

	[DebuggerNonUserCode]
	public static MessageParser<TripodGroupLevelInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SubDataDefineReflection.Descriptor.MessageTypes.get_Item(229);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int GroupId
	{
		get
		{
			return GroupId_;
		}
		set
		{
			GroupId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Level
	{
		get
		{
			return Level_;
		}
		set
		{
			Level_ = value;
		}
	}

	[DebuggerNonUserCode]
	public TripodGroupLevelInfo()
	{
	}

	[DebuggerNonUserCode]
	public TripodGroupLevelInfo(TripodGroupLevelInfo p1)
		: this()
	{
		GroupId_ = p1.GroupId_;
		Level_ = p1.Level_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public TripodGroupLevelInfo Clone()
	{
		return new TripodGroupLevelInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as TripodGroupLevelInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(TripodGroupLevelInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (GroupId != p1.GroupId)
		{
			return false;
		}
		if (Level != p1.Level)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (GroupId != 0)
		{
			num ^= GroupId.GetHashCode();
		}
		if (Level != 0)
		{
			num ^= Level.GetHashCode();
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (GroupId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(GroupId);
		}
		if (Level != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(Level);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (GroupId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GroupId);
		}
		if (Level != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Level);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(TripodGroupLevelInfo p1)
	{
		if (p1 != null)
		{
			if (p1.GroupId != 0)
			{
				GroupId = p1.GroupId;
			}
			if (p1.Level != 0)
			{
				Level = p1.Level;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
		}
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
			case 8u:
				GroupId = p1.ReadInt32();
				break;
			case 16u:
				Level = p1.ReadInt32();
				break;
			}
		}
	}
}
