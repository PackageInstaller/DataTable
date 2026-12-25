using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class CharacterReInforceUnlockAck : IMessage<CharacterReInforceUnlockAck>, IMessage, IEquatable<CharacterReInforceUnlockAck>, IDeepCloneable<CharacterReInforceUnlockAck>
{
	private static readonly MessageParser<CharacterReInforceUnlockAck> _parser = new MessageParser<CharacterReInforceUnlockAck>(() => new CharacterReInforceUnlockAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int CharIdFieldNumber = 2;

	private int CharId_;

	public const int ReInforceIdFieldNumber = 3;

	private int ReInforceId_;

	[DebuggerNonUserCode]
	public static MessageParser<CharacterReInforceUnlockAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CharacterReflection.Descriptor.MessageTypes.get_Item(95);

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
	public int ReInforceId
	{
		get
		{
			return ReInforceId_;
		}
		set
		{
			ReInforceId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public CharacterReInforceUnlockAck()
	{
	}

	[DebuggerNonUserCode]
	public CharacterReInforceUnlockAck(CharacterReInforceUnlockAck p1)
		: this()
	{
		Result_ = p1.Result_;
		CharId_ = p1.CharId_;
		ReInforceId_ = p1.ReInforceId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public CharacterReInforceUnlockAck Clone()
	{
		return new CharacterReInforceUnlockAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as CharacterReInforceUnlockAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(CharacterReInforceUnlockAck p1)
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
		if (ReInforceId != p1.ReInforceId)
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
		if (ReInforceId != 0)
		{
			num ^= ReInforceId.GetHashCode();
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
		if (ReInforceId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(ReInforceId);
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
		if (ReInforceId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ReInforceId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CharacterReInforceUnlockAck p1)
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
			if (p1.ReInforceId != 0)
			{
				ReInforceId = p1.ReInforceId;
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
				ReInforceId = p1.ReadInt32();
				break;
			}
		}
	}
}
