using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class AddNewUnlockDelegateMissionNtf : IMessage<AddNewUnlockDelegateMissionNtf>, IMessage, IEquatable<AddNewUnlockDelegateMissionNtf>, IDeepCloneable<AddNewUnlockDelegateMissionNtf>
{
	private static readonly MessageParser<AddNewUnlockDelegateMissionNtf> _parser = new MessageParser<AddNewUnlockDelegateMissionNtf>(() => new AddNewUnlockDelegateMissionNtf());

	private UnknownFieldSet _unknownFields;

	public const int idFieldNumber = 1;

	private int id_;

	[DebuggerNonUserCode]
	public static MessageParser<AddNewUnlockDelegateMissionNtf> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => DelegateMissionReflection.Descriptor.MessageTypes.get_Item(7);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int id
	{
		get
		{
			return id_;
		}
		set
		{
			id_ = value;
		}
	}

	[DebuggerNonUserCode]
	public AddNewUnlockDelegateMissionNtf()
	{
	}

	[DebuggerNonUserCode]
	public AddNewUnlockDelegateMissionNtf(AddNewUnlockDelegateMissionNtf p1)
		: this()
	{
		id_ = p1.id_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public AddNewUnlockDelegateMissionNtf Clone()
	{
		return new AddNewUnlockDelegateMissionNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as AddNewUnlockDelegateMissionNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(AddNewUnlockDelegateMissionNtf p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (id != p1.id)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (id != 0)
		{
			num ^= id.GetHashCode();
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
		if (id != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(id);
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
		if (id != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(id);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(AddNewUnlockDelegateMissionNtf p1)
	{
		if (p1 != null)
		{
			if (p1.id != 0)
			{
				id = p1.id;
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
			if (num != 8)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, p1);
			}
			else
			{
				id = p1.ReadInt32();
			}
		}
	}
}
