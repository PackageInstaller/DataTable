using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class LockItemReq : IMessage<LockItemReq>, IMessage, IEquatable<LockItemReq>, IDeepCloneable<LockItemReq>
{
	private static readonly MessageParser<LockItemReq> _parser = new MessageParser<LockItemReq>(() => new LockItemReq());

	private UnknownFieldSet _unknownFields;

	public const int InstanceIdsFieldNumber = 1;

	private static readonly FieldCodec<long> _repeated_InstanceIds_codec = FieldCodec.ForInt64(10u);

	private readonly RepeatedField<long> InstanceIds_ = new RepeatedField<long>();

	public const int IsLockFieldNumber = 2;

	private bool IsLock_;

	[DebuggerNonUserCode]
	public static MessageParser<LockItemReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BagReflection.Descriptor.MessageTypes.get_Item(12);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<long> InstanceIds => InstanceIds_;

	[DebuggerNonUserCode]
	public bool IsLock
	{
		get
		{
			return IsLock_;
		}
		set
		{
			IsLock_ = value;
		}
	}

	[DebuggerNonUserCode]
	public LockItemReq()
	{
	}

	[DebuggerNonUserCode]
	public LockItemReq(LockItemReq p1)
		: this()
	{
		InstanceIds_ = p1.InstanceIds_.Clone();
		IsLock_ = p1.IsLock_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public LockItemReq Clone()
	{
		return new LockItemReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as LockItemReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(LockItemReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (!InstanceIds_.Equals(p1.InstanceIds_))
		{
			return false;
		}
		if (IsLock != p1.IsLock)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= InstanceIds_.GetHashCode();
		if (IsLock)
		{
			num ^= IsLock.GetHashCode();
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
		InstanceIds_.WriteTo(p1, _repeated_InstanceIds_codec);
		if (IsLock)
		{
			p1.WriteRawTag(16);
			p1.WriteBool(IsLock);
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
		num += InstanceIds_.CalculateSize(_repeated_InstanceIds_codec);
		if (IsLock)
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
	public void MergeFrom(LockItemReq p1)
	{
		if (p1 != null)
		{
			InstanceIds_.Add(p1.InstanceIds_);
			if (p1.IsLock)
			{
				IsLock = p1.IsLock;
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
			case 10u:
				InstanceIds_.AddEntriesFrom(p1, _repeated_InstanceIds_codec);
				break;
			case 16u:
				IsLock = p1.ReadBool();
				break;
			}
		}
	}
}
