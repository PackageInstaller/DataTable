using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class InnerForceRefinedUnitLightAck : IMessage<InnerForceRefinedUnitLightAck>, IMessage, IEquatable<InnerForceRefinedUnitLightAck>, IDeepCloneable<InnerForceRefinedUnitLightAck>
{
	private static readonly MessageParser<InnerForceRefinedUnitLightAck> _parser = new MessageParser<InnerForceRefinedUnitLightAck>(() => new InnerForceRefinedUnitLightAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int CharacterIdFieldNumber = 2;

	private int CharacterId_;

	public const int SlotIdFieldNumber = 3;

	private int SlotId_;

	public const int IsSuccessFieldNumber = 4;

	private bool IsSuccess_;

	[DebuggerNonUserCode]
	public static MessageParser<InnerForceRefinedUnitLightAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CharacterReflection.Descriptor.MessageTypes.get_Item(77);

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
	public int SlotId
	{
		get
		{
			return SlotId_;
		}
		set
		{
			SlotId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IsSuccess
	{
		get
		{
			return IsSuccess_;
		}
		set
		{
			IsSuccess_ = value;
		}
	}

	[DebuggerNonUserCode]
	public InnerForceRefinedUnitLightAck()
	{
	}

	[DebuggerNonUserCode]
	public InnerForceRefinedUnitLightAck(InnerForceRefinedUnitLightAck _1)
		: this()
	{
		Result_ = _1.Result_;
		CharacterId_ = _1.CharacterId_;
		SlotId_ = _1.SlotId_;
		IsSuccess_ = _1.IsSuccess_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public InnerForceRefinedUnitLightAck Clone()
	{
		return new InnerForceRefinedUnitLightAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as InnerForceRefinedUnitLightAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(InnerForceRefinedUnitLightAck _1)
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
		if (SlotId != _1.SlotId)
		{
			return false;
		}
		if (IsSuccess != _1.IsSuccess)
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
		if (SlotId != 0)
		{
			num ^= SlotId.GetHashCode();
		}
		if (IsSuccess)
		{
			num ^= IsSuccess.GetHashCode();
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
		if (SlotId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(SlotId);
		}
		if (IsSuccess)
		{
			_1.WriteRawTag(32);
			_1.WriteBool(IsSuccess);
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
		if (SlotId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SlotId);
		}
		if (IsSuccess)
		{
			num += 2;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(InnerForceRefinedUnitLightAck _1)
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
			if (_1.SlotId != 0)
			{
				SlotId = _1.SlotId;
			}
			if (_1.IsSuccess)
			{
				IsSuccess = _1.IsSuccess;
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
				SlotId = _1.ReadInt32();
				break;
			case 32u:
				IsSuccess = _1.ReadBool();
				break;
			}
		}
	}
}
