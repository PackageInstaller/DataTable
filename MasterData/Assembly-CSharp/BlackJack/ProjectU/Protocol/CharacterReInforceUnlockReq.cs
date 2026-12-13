using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class CharacterReInforceUnlockReq : IMessage<CharacterReInforceUnlockReq>, IMessage, IEquatable<CharacterReInforceUnlockReq>, IDeepCloneable<CharacterReInforceUnlockReq>
{
	private static readonly MessageParser<CharacterReInforceUnlockReq> _parser = new MessageParser<CharacterReInforceUnlockReq>(() => new CharacterReInforceUnlockReq());

	private UnknownFieldSet _unknownFields;

	public const int CharIdFieldNumber = 2;

	private int CharId_;

	public const int ReInforceIdFieldNumber = 3;

	private int ReInforceId_;

	[DebuggerNonUserCode]
	public static MessageParser<CharacterReInforceUnlockReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CharacterReflection.Descriptor.MessageTypes.get_Item(94);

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
	public CharacterReInforceUnlockReq()
	{
	}

	[DebuggerNonUserCode]
	public CharacterReInforceUnlockReq(CharacterReInforceUnlockReq _1)
		: this()
	{
		CharId_ = _1.CharId_;
		ReInforceId_ = _1.ReInforceId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public CharacterReInforceUnlockReq Clone()
	{
		return new CharacterReInforceUnlockReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as CharacterReInforceUnlockReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(CharacterReInforceUnlockReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (CharId != _1.CharId)
		{
			return false;
		}
		if (ReInforceId != _1.ReInforceId)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (CharId != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(CharId);
		}
		if (ReInforceId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(ReInforceId);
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
	public void MergeFrom(CharacterReInforceUnlockReq _1)
	{
		if (_1 != null)
		{
			if (_1.CharId != 0)
			{
				CharId = _1.CharId;
			}
			if (_1.ReInforceId != 0)
			{
				ReInforceId = _1.ReInforceId;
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
			case 16u:
				CharId = _1.ReadInt32();
				break;
			case 24u:
				ReInforceId = _1.ReadInt32();
				break;
			}
		}
	}
}
