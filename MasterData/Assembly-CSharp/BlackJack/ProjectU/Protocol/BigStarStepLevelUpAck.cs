using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class BigStarStepLevelUpAck : IMessage<BigStarStepLevelUpAck>, IMessage, IEquatable<BigStarStepLevelUpAck>, IDeepCloneable<BigStarStepLevelUpAck>
{
	private static readonly MessageParser<BigStarStepLevelUpAck> _parser = new MessageParser<BigStarStepLevelUpAck>(() => new BigStarStepLevelUpAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int CharIdFieldNumber = 2;

	private int CharId_;

	public const int StepIDFieldNumber = 3;

	private int StepID_;

	[DebuggerNonUserCode]
	public static MessageParser<BigStarStepLevelUpAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CharacterReflection.Descriptor.MessageTypes.get_Item(29);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Result
	{
		get
		{
			return Result_;
		}
		set
		{
			Result_ = value;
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
	public int StepID
	{
		get
		{
			return StepID_;
		}
		set
		{
			StepID_ = value;
		}
	}

	[DebuggerNonUserCode]
	public BigStarStepLevelUpAck()
	{
	}

	[DebuggerNonUserCode]
	public BigStarStepLevelUpAck(BigStarStepLevelUpAck p1)
		: this()
	{
		Result_ = p1.Result_;
		CharId_ = p1.CharId_;
		StepID_ = p1.StepID_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public BigStarStepLevelUpAck Clone()
	{
		return new BigStarStepLevelUpAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as BigStarStepLevelUpAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(BigStarStepLevelUpAck p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Result != p1.Result)
		{
			return false;
		}
		if (CharId != p1.CharId)
		{
			return false;
		}
		if (StepID != p1.StepID)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Result != 0)
		{
			num ^= Result.GetHashCode();
		}
		if (CharId != 0)
		{
			num ^= CharId.GetHashCode();
		}
		if (StepID != 0)
		{
			num ^= StepID.GetHashCode();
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
		if (Result != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Result);
		}
		if (CharId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(CharId);
		}
		if (StepID != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(StepID);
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
		if (Result != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Result);
		}
		if (CharId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CharId);
		}
		if (StepID != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(StepID);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(BigStarStepLevelUpAck p1)
	{
		if (p1 != null)
		{
			if (p1.Result != 0)
			{
				Result = p1.Result;
			}
			if (p1.CharId != 0)
			{
				CharId = p1.CharId;
			}
			if (p1.StepID != 0)
			{
				StepID = p1.StepID;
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
				Result = p1.ReadInt32();
				break;
			case 16u:
				CharId = p1.ReadInt32();
				break;
			case 24u:
				StepID = p1.ReadInt32();
				break;
			}
		}
	}
}
