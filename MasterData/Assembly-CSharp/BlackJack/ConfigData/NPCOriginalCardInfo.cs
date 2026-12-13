using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class NPCOriginalCardInfo : IMessage<NPCOriginalCardInfo>, IMessage, IEquatable<NPCOriginalCardInfo>, IDeepCloneable<NPCOriginalCardInfo>
{
	private static readonly MessageParser<NPCOriginalCardInfo> _parser = new MessageParser<NPCOriginalCardInfo>(() => new NPCOriginalCardInfo());

	private UnknownFieldSet _unknownFields;

	public const int CardIdFieldNumber = 1;

	private int CardId_;

	public const int CardNumFieldNumber = 2;

	private int CardNum_;

	[DebuggerNonUserCode]
	public static MessageParser<NPCOriginalCardInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SubDataDefineReflection.Descriptor.MessageTypes.get_Item(158);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int CardId
	{
		get
		{
			return CardId_;
		}
		set
		{
			CardId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int CardNum
	{
		get
		{
			return CardNum_;
		}
		set
		{
			CardNum_ = value;
		}
	}

	[DebuggerNonUserCode]
	public NPCOriginalCardInfo()
	{
	}

	[DebuggerNonUserCode]
	public NPCOriginalCardInfo(NPCOriginalCardInfo _1)
		: this()
	{
		CardId_ = _1.CardId_;
		CardNum_ = _1.CardNum_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public NPCOriginalCardInfo Clone()
	{
		return new NPCOriginalCardInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as NPCOriginalCardInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(NPCOriginalCardInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (CardId != _1.CardId)
		{
			return false;
		}
		if (CardNum != _1.CardNum)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (CardId != 0)
		{
			num ^= CardId.GetHashCode();
		}
		if (CardNum != 0)
		{
			num ^= CardNum.GetHashCode();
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
		if (CardId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(CardId);
		}
		if (CardNum != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(CardNum);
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
		if (CardId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CardId);
		}
		if (CardNum != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CardNum);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(NPCOriginalCardInfo _1)
	{
		if (_1 != null)
		{
			if (_1.CardId != 0)
			{
				CardId = _1.CardId;
			}
			if (_1.CardNum != 0)
			{
				CardNum = _1.CardNum;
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
				CardId = _1.ReadInt32();
				break;
			case 16u:
				CardNum = _1.ReadInt32();
				break;
			}
		}
	}
}
