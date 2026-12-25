using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class LevelInfo : IMessage<LevelInfo>, IMessage, IEquatable<LevelInfo>, IDeepCloneable<LevelInfo>
{
	private static readonly MessageParser<LevelInfo> _parser = new MessageParser<LevelInfo>(() => new LevelInfo());

	private UnknownFieldSet _unknownFields;

	public const int LevelFieldNumber = 1;

	private int Level_;

	public const int LevelConfigIdFieldNumber = 2;

	private int LevelConfigId_;

	[DebuggerNonUserCode]
	public static MessageParser<LevelInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SubDataDefineReflection.Descriptor.MessageTypes.get_Item(136);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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
	public int LevelConfigId
	{
		get
		{
			return LevelConfigId_;
		}
		set
		{
			LevelConfigId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public LevelInfo()
	{
	}

	[DebuggerNonUserCode]
	public LevelInfo(LevelInfo p1)
		: this()
	{
		Level_ = p1.Level_;
		LevelConfigId_ = p1.LevelConfigId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public LevelInfo Clone()
	{
		return new LevelInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as LevelInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(LevelInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Level != p1.Level)
		{
			return false;
		}
		if (LevelConfigId != p1.LevelConfigId)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Level != 0)
		{
			num ^= Level.GetHashCode();
		}
		if (LevelConfigId != 0)
		{
			num ^= LevelConfigId.GetHashCode();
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
		if (Level != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Level);
		}
		if (LevelConfigId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(LevelConfigId);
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
		if (Level != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Level);
		}
		if (LevelConfigId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LevelConfigId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(LevelInfo p1)
	{
		if (p1 != null)
		{
			if (p1.Level != 0)
			{
				Level = p1.Level;
			}
			if (p1.LevelConfigId != 0)
			{
				LevelConfigId = p1.LevelConfigId;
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
				Level = p1.ReadInt32();
				break;
			case 16u:
				LevelConfigId = p1.ReadInt32();
				break;
			}
		}
	}
}
