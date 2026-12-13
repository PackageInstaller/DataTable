using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class GiveHomeCharacterGiftReq : IMessage<GiveHomeCharacterGiftReq>, IMessage, IEquatable<GiveHomeCharacterGiftReq>, IDeepCloneable<GiveHomeCharacterGiftReq>
{
	private static readonly MessageParser<GiveHomeCharacterGiftReq> _parser = new MessageParser<GiveHomeCharacterGiftReq>(() => new GiveHomeCharacterGiftReq());

	private UnknownFieldSet _unknownFields;

	public const int CharacterIdFieldNumber = 1;

	private int CharacterId_;

	public const int GiftFieldNumber = 2;

	private ProBagItemInfo Gift_;

	[DebuggerNonUserCode]
	public static MessageParser<GiveHomeCharacterGiftReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => HomeReflection.Descriptor.MessageTypes.get_Item(62);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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
	public GiveHomeCharacterGiftReq()
	{
	}

	[DebuggerNonUserCode]
	public GiveHomeCharacterGiftReq(GiveHomeCharacterGiftReq _1)
		: this()
	{
		CharacterId_ = _1.CharacterId_;
		Gift_ = ((_1.Gift_ != null) ? _1.Gift_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public GiveHomeCharacterGiftReq Clone()
	{
		return new GiveHomeCharacterGiftReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as GiveHomeCharacterGiftReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(GiveHomeCharacterGiftReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (CharacterId != _1.CharacterId)
		{
			return false;
		}
		if (!object.Equals(Gift, _1.Gift))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (CharacterId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(CharacterId);
		}
		if (Gift_ != null)
		{
			_1.WriteRawTag(18);
			_1.WriteMessage(Gift);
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
	public void MergeFrom(GiveHomeCharacterGiftReq _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.CharacterId != 0)
		{
			CharacterId = _1.CharacterId;
		}
		if (_1.Gift_ != null)
		{
			if (Gift_ == null)
			{
				Gift_ = new ProBagItemInfo();
			}
			Gift.MergeFrom(_1.Gift);
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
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
				CharacterId = _1.ReadInt32();
				break;
			case 18u:
				if (Gift_ == null)
				{
					Gift_ = new ProBagItemInfo();
				}
				_1.ReadMessage(Gift_);
				break;
			}
		}
	}
}
