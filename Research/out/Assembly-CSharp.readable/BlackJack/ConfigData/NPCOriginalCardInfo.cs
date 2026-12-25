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
	public static MessageDescriptor Descriptor => SubDataDefineReflection.Descriptor.MessageTypes.get_Item(161);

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
	public NPCOriginalCardInfo(NPCOriginalCardInfo p1)
		: this()
	{
		CardId_ = p1.CardId_;
		CardNum_ = p1.CardNum_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public NPCOriginalCardInfo Clone()
	{
		return new NPCOriginalCardInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as NPCOriginalCardInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(NPCOriginalCardInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (CardId != p1.CardId)
		{
			return false;
		}
		if (CardNum != p1.CardNum)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (CardId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(CardId);
		}
		if (CardNum != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(CardNum);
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
	public void MergeFrom(NPCOriginalCardInfo p1)
	{
		if (p1 != null)
		{
			if (p1.CardId != 0)
			{
				CardId = p1.CardId;
			}
			if (p1.CardNum != 0)
			{
				CardNum = p1.CardNum;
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
				CardId = p1.ReadInt32();
				break;
			case 16u:
				CardNum = p1.ReadInt32();
				break;
			}
		}
	}
}
