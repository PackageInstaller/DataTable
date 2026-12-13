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
	public JRProJumpRoundInfo(JRProJumpRoundInfo _1)
		: this()
	{
		Round_ = _1.Round_;
		LevelInc_ = _1.LevelInc_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public JRProJumpRoundInfo Clone()
	{
		return new JRProJumpRoundInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as JRProJumpRoundInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(JRProJumpRoundInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Round != _1.Round)
		{
			return false;
		}
		if (LevelInc != _1.LevelInc)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (Round != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Round);
		}
		if (LevelInc != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(LevelInc);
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
	public void MergeFrom(JRProJumpRoundInfo _1)
	{
		if (_1 != null)
		{
			if (_1.Round != 0)
			{
				Round = _1.Round;
			}
			if (_1.LevelInc != 0)
			{
				LevelInc = _1.LevelInc;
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
				Round = _1.ReadInt32();
				break;
			case 16u:
				LevelInc = _1.ReadInt32();
				break;
			}
		}
	}
}
