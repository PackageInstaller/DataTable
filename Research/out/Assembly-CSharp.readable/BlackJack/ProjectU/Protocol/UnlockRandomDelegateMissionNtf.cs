using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class UnlockRandomDelegateMissionNtf : IMessage<UnlockRandomDelegateMissionNtf>, IMessage, IEquatable<UnlockRandomDelegateMissionNtf>, IDeepCloneable<UnlockRandomDelegateMissionNtf>
{
	private static readonly MessageParser<UnlockRandomDelegateMissionNtf> _parser = new MessageParser<UnlockRandomDelegateMissionNtf>(() => new UnlockRandomDelegateMissionNtf());

	private UnknownFieldSet _unknownFields;

	public const int DelegateMissionIdFieldNumber = 1;

	private int DelegateMissionId_;

	public const int AddOrRemoveFieldNumber = 2;

	private bool AddOrRemove_;

	[DebuggerNonUserCode]
	public static MessageParser<UnlockRandomDelegateMissionNtf> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => DelegateMissionReflection.Descriptor.MessageTypes.get_Item(20);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int DelegateMissionId
	{
		get
		{
			return DelegateMissionId_;
		}
		set
		{
			DelegateMissionId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool AddOrRemove
	{
		get
		{
			return AddOrRemove_;
		}
		set
		{
			AddOrRemove_ = value;
		}
	}

	[DebuggerNonUserCode]
	public UnlockRandomDelegateMissionNtf()
	{
	}

	[DebuggerNonUserCode]
	public UnlockRandomDelegateMissionNtf(UnlockRandomDelegateMissionNtf p1)
		: this()
	{
		DelegateMissionId_ = p1.DelegateMissionId_;
		AddOrRemove_ = p1.AddOrRemove_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public UnlockRandomDelegateMissionNtf Clone()
	{
		return new UnlockRandomDelegateMissionNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as UnlockRandomDelegateMissionNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(UnlockRandomDelegateMissionNtf p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (DelegateMissionId != p1.DelegateMissionId)
		{
			return false;
		}
		if (AddOrRemove != p1.AddOrRemove)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (DelegateMissionId != 0)
		{
			num ^= DelegateMissionId.GetHashCode();
		}
		if (AddOrRemove)
		{
			num ^= AddOrRemove.GetHashCode();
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
		if (DelegateMissionId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(DelegateMissionId);
		}
		if (AddOrRemove)
		{
			p1.WriteRawTag(16);
			p1.WriteBool(AddOrRemove);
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
		if (DelegateMissionId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DelegateMissionId);
		}
		if (AddOrRemove)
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
	public void MergeFrom(UnlockRandomDelegateMissionNtf p1)
	{
		if (p1 != null)
		{
			if (p1.DelegateMissionId != 0)
			{
				DelegateMissionId = p1.DelegateMissionId;
			}
			if (p1.AddOrRemove)
			{
				AddOrRemove = p1.AddOrRemove;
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
				DelegateMissionId = p1.ReadInt32();
				break;
			case 16u:
				AddOrRemove = p1.ReadBool();
				break;
			}
		}
	}
}
