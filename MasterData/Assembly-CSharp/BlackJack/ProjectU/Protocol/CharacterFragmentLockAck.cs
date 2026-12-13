using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class CharacterFragmentLockAck : IMessage<CharacterFragmentLockAck>, IMessage, IEquatable<CharacterFragmentLockAck>, IDeepCloneable<CharacterFragmentLockAck>
{
	private static readonly MessageParser<CharacterFragmentLockAck> _parser = new MessageParser<CharacterFragmentLockAck>(() => new CharacterFragmentLockAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int FragmentIdFieldNumber = 2;

	private int FragmentId_;

	public const int LockedFieldNumber = 3;

	private bool Locked_;

	[DebuggerNonUserCode]
	public static MessageParser<CharacterFragmentLockAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BagReflection.Descriptor.MessageTypes.get_Item(31);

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
	public int FragmentId
	{
		get
		{
			return FragmentId_;
		}
		set
		{
			FragmentId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool Locked
	{
		get
		{
			return Locked_;
		}
		set
		{
			Locked_ = value;
		}
	}

	[DebuggerNonUserCode]
	public CharacterFragmentLockAck()
	{
	}

	[DebuggerNonUserCode]
	public CharacterFragmentLockAck(CharacterFragmentLockAck _1)
		: this()
	{
		Result_ = _1.Result_;
		FragmentId_ = _1.FragmentId_;
		Locked_ = _1.Locked_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public CharacterFragmentLockAck Clone()
	{
		return new CharacterFragmentLockAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as CharacterFragmentLockAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(CharacterFragmentLockAck _1)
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
		if (FragmentId != _1.FragmentId)
		{
			return false;
		}
		if (Locked != _1.Locked)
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
		if (FragmentId != 0)
		{
			num ^= FragmentId.GetHashCode();
		}
		if (Locked)
		{
			num ^= Locked.GetHashCode();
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
		if (FragmentId != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(FragmentId);
		}
		if (Locked)
		{
			_1.WriteRawTag(24);
			_1.WriteBool(Locked);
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
		if (FragmentId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FragmentId);
		}
		if (Locked)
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
	public void MergeFrom(CharacterFragmentLockAck _1)
	{
		if (_1 != null)
		{
			if (_1.Result != 0)
			{
				Result = _1.Result;
			}
			if (_1.FragmentId != 0)
			{
				FragmentId = _1.FragmentId;
			}
			if (_1.Locked)
			{
				Locked = _1.Locked;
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
				FragmentId = _1.ReadInt32();
				break;
			case 24u:
				Locked = _1.ReadBool();
				break;
			}
		}
	}
}
