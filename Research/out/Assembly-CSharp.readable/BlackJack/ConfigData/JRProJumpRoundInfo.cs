using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class JRProJumpRoundInfo : IMessage<JRProJumpRoundInfo>, IMessage, IEquatable<JRProJumpRoundInfo>, IDeepCloneable<JRProJumpRoundInfo>
{
	private static readonly MessageParser<JRProJumpRoundInfo> _parser = new MessageParser<JRProJumpRoundInfo>(() => new JRProJumpRoundInfo());

	private UnknownFieldSet _unknownFields;

	public const int RoundFieldNumber = 1;

	private int Round_;

	public const int LevelIncFieldNumber = 2;

	private int LevelInc_;

	[DebuggerNonUserCode]
	public static MessageParser<JRProJumpRoundInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SubDataDefineReflection.Descriptor.MessageTypes.get_Item(131);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Round
	{
		get
		{
			return Round_;
		}
		set
		{
			Round_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int LevelInc
	{
		get
		{
			return LevelInc_;
		}
		set
		{
			LevelInc_ = value;
		}
	}

	[DebuggerNonUserCode]
	public JRProJumpRoundInfo()
	{
	}

	[DebuggerNonUserCode]
	public JRProJumpRoundInfo(JRProJumpRoundInfo p1)
		: this()
	{
		Round_ = p1.Round_;
		LevelInc_ = p1.LevelInc_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public JRProJumpRoundInfo Clone()
	{
		return new JRProJumpRoundInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as JRProJumpRoundInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(JRProJumpRoundInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Round != p1.Round)
		{
			return false;
		}
		if (LevelInc != p1.LevelInc)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Round != 0)
		{
			num ^= Round.GetHashCode();
		}
		if (LevelInc != 0)
		{
			num ^= LevelInc.GetHashCode();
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
		if (Round != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Round);
		}
		if (LevelInc != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(LevelInc);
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
		if (Round != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Round);
		}
		if (LevelInc != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LevelInc);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(JRProJumpRoundInfo p1)
	{
		if (p1 != null)
		{
			if (p1.Round != 0)
			{
				Round = p1.Round;
			}
			if (p1.LevelInc != 0)
			{
				LevelInc = p1.LevelInc;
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
				Round = p1.ReadInt32();
				break;
			case 16u:
				LevelInc = p1.ReadInt32();
				break;
			}
		}
	}
}
