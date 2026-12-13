using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class CharActorList : IMessage<CharActorList>, IMessage, IEquatable<CharActorList>, IDeepCloneable<CharActorList>
{
	private static readonly MessageParser<CharActorList> _parser = new MessageParser<CharActorList>(() => new CharActorList());

	private UnknownFieldSet _unknownFields;

	public const int SignIdFieldNumber = 1;

	private ActorSign SignId_;

	public const int CareerIdFieldNumber = 2;

	private CareerType CareerId_;

	public const int ActorTypeFieldNumber = 3;

	private int ActorType_;

	[DebuggerNonUserCode]
	public static MessageParser<CharActorList> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SubDataDefineReflection.Descriptor.MessageTypes.get_Item(42);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public ActorSign SignId
	{
		get
		{
			return SignId_;
		}
		set
		{
			SignId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public CareerType CareerId
	{
		get
		{
			return CareerId_;
		}
		set
		{
			CareerId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ActorType
	{
		get
		{
			return ActorType_;
		}
		set
		{
			ActorType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public CharActorList()
	{
	}

	[DebuggerNonUserCode]
	public CharActorList(CharActorList _1)
		: this()
	{
		SignId_ = _1.SignId_;
		CareerId_ = _1.CareerId_;
		ActorType_ = _1.ActorType_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public CharActorList Clone()
	{
		return new CharActorList(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as CharActorList);
	}

	[DebuggerNonUserCode]
	public bool Equals(CharActorList _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (SignId != _1.SignId)
		{
			return false;
		}
		if (CareerId != _1.CareerId)
		{
			return false;
		}
		if (ActorType != _1.ActorType)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (SignId != ActorSign.ActorSign_Unknow)
		{
			num ^= SignId.GetHashCode();
		}
		if (CareerId != CareerType.CareerType_Swordsman)
		{
			num ^= CareerId.GetHashCode();
		}
		if (ActorType != 0)
		{
			num ^= ActorType.GetHashCode();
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
		if (SignId != ActorSign.ActorSign_Unknow)
		{
			_1.WriteRawTag(8);
			_1.WriteEnum((int)SignId);
		}
		if (CareerId != CareerType.CareerType_Swordsman)
		{
			_1.WriteRawTag(16);
			_1.WriteEnum((int)CareerId);
		}
		if (ActorType != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(ActorType);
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
		if (SignId != ActorSign.ActorSign_Unknow)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)SignId);
		}
		if (CareerId != CareerType.CareerType_Swordsman)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)CareerId);
		}
		if (ActorType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ActorType);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CharActorList _1)
	{
		if (_1 != null)
		{
			if (_1.SignId != ActorSign.ActorSign_Unknow)
			{
				SignId = _1.SignId;
			}
			if (_1.CareerId != CareerType.CareerType_Swordsman)
			{
				CareerId = _1.CareerId;
			}
			if (_1.ActorType != 0)
			{
				ActorType = _1.ActorType;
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
				SignId_ = (ActorSign)_1.ReadEnum();
				break;
			case 16u:
				CareerId_ = (CareerType)_1.ReadEnum();
				break;
			case 24u:
				ActorType = _1.ReadInt32();
				break;
			}
		}
	}
}
