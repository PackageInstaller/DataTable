using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class CharacterFragmentLockReq : IMessage<CharacterFragmentLockReq>, IMessage, IEquatable<CharacterFragmentLockReq>, IDeepCloneable<CharacterFragmentLockReq>
{
	private static readonly MessageParser<CharacterFragmentLockReq> _parser = new MessageParser<CharacterFragmentLockReq>(() => new CharacterFragmentLockReq());

	private UnknownFieldSet _unknownFields;

	public const int FragmentIdFieldNumber = 2;

	private int FragmentId_;

	public const int LockedFieldNumber = 3;

	private bool Locked_;

	[DebuggerNonUserCode]
	public static MessageParser<CharacterFragmentLockReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BagReflection.Descriptor.MessageTypes.get_Item(30);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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
	public CharacterFragmentLockReq()
	{
	}

	[DebuggerNonUserCode]
	public CharacterFragmentLockReq(CharacterFragmentLockReq p1)
		: this()
	{
		FragmentId_ = p1.FragmentId_;
		Locked_ = p1.Locked_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public CharacterFragmentLockReq Clone()
	{
		return new CharacterFragmentLockReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as CharacterFragmentLockReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(CharacterFragmentLockReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (FragmentId != p1.FragmentId)
		{
			return false;
		}
		if (Locked != p1.Locked)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (FragmentId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(FragmentId);
		}
		if (Locked)
		{
			p1.WriteRawTag(24);
			p1.WriteBool(Locked);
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
	public void MergeFrom(CharacterFragmentLockReq p1)
	{
		if (p1 != null)
		{
			if (p1.FragmentId != 0)
			{
				FragmentId = p1.FragmentId;
			}
			if (p1.Locked)
			{
				Locked = p1.Locked;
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
			case 16u:
				FragmentId = p1.ReadInt32();
				break;
			case 24u:
				Locked = p1.ReadBool();
				break;
			}
		}
	}
}
