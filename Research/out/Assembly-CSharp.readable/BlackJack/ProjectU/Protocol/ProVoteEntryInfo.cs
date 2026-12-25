using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProVoteEntryInfo : IMessage<ProVoteEntryInfo>, IMessage, IEquatable<ProVoteEntryInfo>, IDeepCloneable<ProVoteEntryInfo>
{
	private static readonly MessageParser<ProVoteEntryInfo> _parser = new MessageParser<ProVoteEntryInfo>(() => new ProVoteEntryInfo());

	private UnknownFieldSet _unknownFields;

	public const int IdFieldNumber = 1;

	private int Id_;

	public const int HasVotePointFieldNumber = 2;

	private bool HasVotePoint_;

	public const int VoteTimeFieldNumber = 3;

	private int VoteTime_;

	[DebuggerNonUserCode]
	public static MessageParser<ProVoteEntryInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => VoteReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Id
	{
		get
		{
			return Id_;
		}
		set
		{
			Id_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool HasVotePoint
	{
		get
		{
			return HasVotePoint_;
		}
		set
		{
			HasVotePoint_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int VoteTime
	{
		get
		{
			return VoteTime_;
		}
		set
		{
			VoteTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProVoteEntryInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProVoteEntryInfo(ProVoteEntryInfo p1)
		: this()
	{
		Id_ = p1.Id_;
		HasVotePoint_ = p1.HasVotePoint_;
		VoteTime_ = p1.VoteTime_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProVoteEntryInfo Clone()
	{
		return new ProVoteEntryInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProVoteEntryInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProVoteEntryInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Id != p1.Id)
		{
			return false;
		}
		if (HasVotePoint != p1.HasVotePoint)
		{
			return false;
		}
		if (VoteTime != p1.VoteTime)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Id != 0)
		{
			num ^= Id.GetHashCode();
		}
		if (HasVotePoint)
		{
			num ^= HasVotePoint.GetHashCode();
		}
		if (VoteTime != 0)
		{
			num ^= VoteTime.GetHashCode();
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
		if (Id != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Id);
		}
		if (HasVotePoint)
		{
			p1.WriteRawTag(16);
			p1.WriteBool(HasVotePoint);
		}
		if (VoteTime != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(VoteTime);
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
		if (Id != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Id);
		}
		if (HasVotePoint)
		{
			num += 2;
		}
		if (VoteTime != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(VoteTime);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProVoteEntryInfo p1)
	{
		if (p1 != null)
		{
			if (p1.Id != 0)
			{
				Id = p1.Id;
			}
			if (p1.HasVotePoint)
			{
				HasVotePoint = p1.HasVotePoint;
			}
			if (p1.VoteTime != 0)
			{
				VoteTime = p1.VoteTime;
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
				Id = p1.ReadInt32();
				break;
			case 16u:
				HasVotePoint = p1.ReadBool();
				break;
			case 24u:
				VoteTime = p1.ReadInt32();
				break;
			}
		}
	}
}
