using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace ProtoObject;

public sealed class MatchScoreInfo : IMessage<MatchScoreInfo>, IMessage, IEquatable<MatchScoreInfo>, IDeepCloneable<MatchScoreInfo>
{
	private static readonly MessageParser<MatchScoreInfo> _parser = new MessageParser<MatchScoreInfo>(() => new MatchScoreInfo());

	private UnknownFieldSet _unknownFields;

	public const int MatchScoreRuleIdFieldNumber = 1;

	private int matchScoreRuleId_;

	public const int CurScoreFieldNumber = 2;

	private int curScore_;

	[DebuggerNonUserCode]
	public static MessageParser<MatchScoreInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BattleMatchReflection.Descriptor.MessageTypes.get_Item(6);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int MatchScoreRuleId
	{
		get
		{
			return matchScoreRuleId_;
		}
		set
		{
			matchScoreRuleId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int CurScore
	{
		get
		{
			return curScore_;
		}
		set
		{
			curScore_ = value;
		}
	}

	[DebuggerNonUserCode]
	public MatchScoreInfo()
	{
	}

	[DebuggerNonUserCode]
	public MatchScoreInfo(MatchScoreInfo other)
		: this()
	{
		matchScoreRuleId_ = other.matchScoreRuleId_;
		curScore_ = other.curScore_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public MatchScoreInfo Clone()
	{
		return new MatchScoreInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as MatchScoreInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(MatchScoreInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (MatchScoreRuleId != other.MatchScoreRuleId)
		{
			return false;
		}
		if (CurScore != other.CurScore)
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (MatchScoreRuleId != 0)
		{
			num ^= MatchScoreRuleId.GetHashCode();
		}
		if (CurScore != 0)
		{
			num ^= CurScore.GetHashCode();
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
	public void WriteTo(CodedOutputStream output)
	{
		if (MatchScoreRuleId != 0)
		{
			output.WriteRawTag(8);
			output.WriteInt32(MatchScoreRuleId);
		}
		if (CurScore != 0)
		{
			output.WriteRawTag(16);
			output.WriteInt32(CurScore);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(output);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (MatchScoreRuleId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MatchScoreRuleId);
		}
		if (CurScore != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CurScore);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(MatchScoreInfo other)
	{
		if (other != null)
		{
			if (other.MatchScoreRuleId != 0)
			{
				MatchScoreRuleId = other.MatchScoreRuleId;
			}
			if (other.CurScore != 0)
			{
				CurScore = other.CurScore;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream input)
	{
		uint num;
		while ((num = input.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, input);
				break;
			case 8u:
				MatchScoreRuleId = input.ReadInt32();
				break;
			case 16u:
				CurScore = input.ReadInt32();
				break;
			}
		}
	}
}
