using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class CharacterInnerPowerOneClickUpgradeAck : IMessage<CharacterInnerPowerOneClickUpgradeAck>, IMessage, IEquatable<CharacterInnerPowerOneClickUpgradeAck>, IDeepCloneable<CharacterInnerPowerOneClickUpgradeAck>
{
	private static readonly MessageParser<CharacterInnerPowerOneClickUpgradeAck> _parser = new MessageParser<CharacterInnerPowerOneClickUpgradeAck>(() => new CharacterInnerPowerOneClickUpgradeAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int CharacterIdFieldNumber = 2;

	private int CharacterId_;

	public const int InnerPowerBranchFieldNumber = 3;

	private int InnerPowerBranch_;

	public const int DestinationPointConfIdFieldNumber = 4;

	private int DestinationPointConfId_;

	[DebuggerNonUserCode]
	public static MessageParser<CharacterInnerPowerOneClickUpgradeAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CharacterReflection.Descriptor.MessageTypes.get_Item(71);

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
	public int CharacterId
	{
		get
		{
			return CharacterId_;
		}
		set
		{
			CharacterId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int InnerPowerBranch
	{
		get
		{
			return InnerPowerBranch_;
		}
		set
		{
			InnerPowerBranch_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int DestinationPointConfId
	{
		get
		{
			return DestinationPointConfId_;
		}
		set
		{
			DestinationPointConfId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public CharacterInnerPowerOneClickUpgradeAck()
	{
	}

	[DebuggerNonUserCode]
	public CharacterInnerPowerOneClickUpgradeAck(CharacterInnerPowerOneClickUpgradeAck p1)
		: this()
	{
		Result_ = p1.Result_;
		CharacterId_ = p1.CharacterId_;
		InnerPowerBranch_ = p1.InnerPowerBranch_;
		DestinationPointConfId_ = p1.DestinationPointConfId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public CharacterInnerPowerOneClickUpgradeAck Clone()
	{
		return new CharacterInnerPowerOneClickUpgradeAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as CharacterInnerPowerOneClickUpgradeAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(CharacterInnerPowerOneClickUpgradeAck p1)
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
		if (CharacterId != p1.CharacterId)
		{
			return false;
		}
		if (InnerPowerBranch != p1.InnerPowerBranch)
		{
			return false;
		}
		if (DestinationPointConfId != p1.DestinationPointConfId)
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
		if (CharacterId != 0)
		{
			num ^= CharacterId.GetHashCode();
		}
		if (InnerPowerBranch != 0)
		{
			num ^= InnerPowerBranch.GetHashCode();
		}
		if (DestinationPointConfId != 0)
		{
			num ^= DestinationPointConfId.GetHashCode();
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
		if (CharacterId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(CharacterId);
		}
		if (InnerPowerBranch != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(InnerPowerBranch);
		}
		if (DestinationPointConfId != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(DestinationPointConfId);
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
		if (CharacterId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CharacterId);
		}
		if (InnerPowerBranch != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(InnerPowerBranch);
		}
		if (DestinationPointConfId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DestinationPointConfId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CharacterInnerPowerOneClickUpgradeAck p1)
	{
		if (p1 != null)
		{
			if (p1.Result != 0)
			{
				Result = p1.Result;
			}
			if (p1.CharacterId != 0)
			{
				CharacterId = p1.CharacterId;
			}
			if (p1.InnerPowerBranch != 0)
			{
				InnerPowerBranch = p1.InnerPowerBranch;
			}
			if (p1.DestinationPointConfId != 0)
			{
				DestinationPointConfId = p1.DestinationPointConfId;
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
				CharacterId = p1.ReadInt32();
				break;
			case 24u:
				InnerPowerBranch = p1.ReadInt32();
				break;
			case 32u:
				DestinationPointConfId = p1.ReadInt32();
				break;
			}
		}
	}
}
