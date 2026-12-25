using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class BigStarStepLevelUpReq : IMessage<BigStarStepLevelUpReq>, IMessage, IEquatable<BigStarStepLevelUpReq>, IDeepCloneable<BigStarStepLevelUpReq>
{
	private static readonly MessageParser<BigStarStepLevelUpReq> _parser = new MessageParser<BigStarStepLevelUpReq>(() => new BigStarStepLevelUpReq());

	private UnknownFieldSet _unknownFields;

	public const int CharIdFieldNumber = 1;

	private int CharId_;

	public const int StepIdFieldNumber = 2;

	private int StepId_;

	[DebuggerNonUserCode]
	public static MessageParser<BigStarStepLevelUpReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CharacterReflection.Descriptor.MessageTypes.get_Item(28);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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
	public int StepId
	{
		get
		{
			return StepId_;
		}
		set
		{
			StepId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public BigStarStepLevelUpReq()
	{
	}

	[DebuggerNonUserCode]
	public BigStarStepLevelUpReq(BigStarStepLevelUpReq p1)
		: this()
	{
		CharId_ = p1.CharId_;
		StepId_ = p1.StepId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public BigStarStepLevelUpReq Clone()
	{
		return new BigStarStepLevelUpReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as BigStarStepLevelUpReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(BigStarStepLevelUpReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (CharId != p1.CharId)
		{
			return false;
		}
		if (StepId != p1.StepId)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (CharId != 0)
		{
			num ^= CharId.GetHashCode();
		}
		if (StepId != 0)
		{
			num ^= StepId.GetHashCode();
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
		if (CharId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(CharId);
		}
		if (StepId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(StepId);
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
		if (CharId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CharId);
		}
		if (StepId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(StepId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(BigStarStepLevelUpReq p1)
	{
		if (p1 != null)
		{
			if (p1.CharId != 0)
			{
				CharId = p1.CharId;
			}
			if (p1.StepId != 0)
			{
				StepId = p1.StepId;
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
				CharId = p1.ReadInt32();
				break;
			case 16u:
				StepId = p1.ReadInt32();
				break;
			}
		}
	}
}
