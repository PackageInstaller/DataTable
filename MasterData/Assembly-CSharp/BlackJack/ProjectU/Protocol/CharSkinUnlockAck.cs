using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class CharSkinUnlockAck : IMessage<CharSkinUnlockAck>, IMessage, IEquatable<CharSkinUnlockAck>, IDeepCloneable<CharSkinUnlockAck>
{
	private static readonly MessageParser<CharSkinUnlockAck> _parser = new MessageParser<CharSkinUnlockAck>(() => new CharSkinUnlockAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int CharIdFieldNumber = 2;

	private int CharId_;

	public const int SkinIdFieldNumber = 3;

	private int SkinId_;

	[DebuggerNonUserCode]
	public static MessageParser<CharSkinUnlockAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CharacterReflection.Descriptor.MessageTypes.get_Item(41);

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
	public int SkinId
	{
		get
		{
			return SkinId_;
		}
		set
		{
			SkinId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public CharSkinUnlockAck()
	{
	}

	[DebuggerNonUserCode]
	public CharSkinUnlockAck(CharSkinUnlockAck _1)
		: this()
	{
		Result_ = _1.Result_;
		CharId_ = _1.CharId_;
		SkinId_ = _1.SkinId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public CharSkinUnlockAck Clone()
	{
		return new CharSkinUnlockAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as CharSkinUnlockAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(CharSkinUnlockAck _1)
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
		if (CharId != _1.CharId)
		{
			return false;
		}
		if (SkinId != _1.SkinId)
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
		if (CharId != 0)
		{
			num ^= CharId.GetHashCode();
		}
		if (SkinId != 0)
		{
			num ^= SkinId.GetHashCode();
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
		if (CharId != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(CharId);
		}
		if (SkinId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(SkinId);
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
		if (CharId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CharId);
		}
		if (SkinId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SkinId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CharSkinUnlockAck _1)
	{
		if (_1 != null)
		{
			if (_1.Result != 0)
			{
				Result = _1.Result;
			}
			if (_1.CharId != 0)
			{
				CharId = _1.CharId;
			}
			if (_1.SkinId != 0)
			{
				SkinId = _1.SkinId;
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
				CharId = _1.ReadInt32();
				break;
			case 24u:
				SkinId = _1.ReadInt32();
				break;
			}
		}
	}
}
