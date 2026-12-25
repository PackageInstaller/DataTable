using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class GiveHomeCharacterGiftAck : IMessage<GiveHomeCharacterGiftAck>, IMessage, IEquatable<GiveHomeCharacterGiftAck>, IDeepCloneable<GiveHomeCharacterGiftAck>
{
	private static readonly MessageParser<GiveHomeCharacterGiftAck> _parser = new MessageParser<GiveHomeCharacterGiftAck>(() => new GiveHomeCharacterGiftAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int CharacterIdFieldNumber = 2;

	private int CharacterId_;

	public const int GiftFieldNumber = 3;

	private ProBagItemInfo Gift_;

	[DebuggerNonUserCode]
	public static MessageParser<GiveHomeCharacterGiftAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => HomeReflection.Descriptor.MessageTypes.get_Item(63);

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
	public ProBagItemInfo Gift
	{
		get
		{
			return Gift_;
		}
		set
		{
			Gift_ = value;
		}
	}

	[DebuggerNonUserCode]
	public GiveHomeCharacterGiftAck()
	{
	}

	[DebuggerNonUserCode]
	public GiveHomeCharacterGiftAck(GiveHomeCharacterGiftAck p1)
		: this()
	{
		Result_ = p1.Result_;
		CharacterId_ = p1.CharacterId_;
		Gift_ = ((p1.Gift_ != null) ? p1.Gift_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public GiveHomeCharacterGiftAck Clone()
	{
		return new GiveHomeCharacterGiftAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as GiveHomeCharacterGiftAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(GiveHomeCharacterGiftAck p1)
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
		if (!object.Equals(Gift, p1.Gift))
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
		if (Gift_ != null)
		{
			num ^= Gift.GetHashCode();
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
		if (Gift_ != null)
		{
			p1.WriteRawTag(26);
			p1.WriteMessage(Gift);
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
		if (Gift_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(Gift);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GiveHomeCharacterGiftAck p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.Result != 0)
		{
			Result = p1.Result;
		}
		if (p1.CharacterId != 0)
		{
			CharacterId = p1.CharacterId;
		}
		if (p1.Gift_ != null)
		{
			if (Gift_ == null)
			{
				Gift_ = new ProBagItemInfo();
			}
			Gift.MergeFrom(p1.Gift);
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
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
			case 26u:
				if (Gift_ == null)
				{
					Gift_ = new ProBagItemInfo();
				}
				p1.ReadMessage(Gift_);
				break;
			}
		}
	}
}
