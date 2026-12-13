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
	public CharacterInnerPowerOneClickUpgradeAck(CharacterInnerPowerOneClickUpgradeAck _1)
		: this()
	{
		Result_ = _1.Result_;
		CharacterId_ = _1.CharacterId_;
		InnerPowerBranch_ = _1.InnerPowerBranch_;
		DestinationPointConfId_ = _1.DestinationPointConfId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public CharacterInnerPowerOneClickUpgradeAck Clone()
	{
		return new CharacterInnerPowerOneClickUpgradeAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as CharacterInnerPowerOneClickUpgradeAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(CharacterInnerPowerOneClickUpgradeAck _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Result != _1.Result)
		{
			return false;
		}
		if (CharacterId != _1.CharacterId)
		{
			return false;
		}
		if (InnerPowerBranch != _1.InnerPowerBranch)
		{
			return false;
		}
		if (DestinationPointConfId != _1.DestinationPointConfId)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (Result != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Result);
		}
		if (CharacterId != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(CharacterId);
		}
		if (InnerPowerBranch != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(InnerPowerBranch);
		}
		if (DestinationPointConfId != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(DestinationPointConfId);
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
	public void MergeFrom(CharacterInnerPowerOneClickUpgradeAck _1)
	{
		if (_1 != null)
		{
			if (_1.Result != 0)
			{
				Result = _1.Result;
			}
			if (_1.CharacterId != 0)
			{
				CharacterId = _1.CharacterId;
			}
			if (_1.InnerPowerBranch != 0)
			{
				InnerPowerBranch = _1.InnerPowerBranch;
			}
			if (_1.DestinationPointConfId != 0)
			{
				DestinationPointConfId = _1.DestinationPointConfId;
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
				Result = _1.ReadInt32();
				break;
			case 16u:
				CharacterId = _1.ReadInt32();
				break;
			case 24u:
				InnerPowerBranch = _1.ReadInt32();
				break;
			case 32u:
				DestinationPointConfId = _1.ReadInt32();
				break;
			}
		}
	}
}
