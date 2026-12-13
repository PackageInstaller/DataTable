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
	public ProVoteEntryInfo(ProVoteEntryInfo _1)
		: this()
	{
		Id_ = _1.Id_;
		HasVotePoint_ = _1.HasVotePoint_;
		VoteTime_ = _1.VoteTime_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProVoteEntryInfo Clone()
	{
		return new ProVoteEntryInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProVoteEntryInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProVoteEntryInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Id != _1.Id)
		{
			return false;
		}
		if (HasVotePoint != _1.HasVotePoint)
		{
			return false;
		}
		if (VoteTime != _1.VoteTime)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (Id != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Id);
		}
		if (HasVotePoint)
		{
			_1.WriteRawTag(16);
			_1.WriteBool(HasVotePoint);
		}
		if (VoteTime != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(VoteTime);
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
	public void MergeFrom(ProVoteEntryInfo _1)
	{
		if (_1 != null)
		{
			if (_1.Id != 0)
			{
				Id = _1.Id;
			}
			if (_1.HasVotePoint)
			{
				HasVotePoint = _1.HasVotePoint;
			}
			if (_1.VoteTime != 0)
			{
				VoteTime = _1.VoteTime;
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
				Id = _1.ReadInt32();
				break;
			case 16u:
				HasVotePoint = _1.ReadBool();
				break;
			case 24u:
				VoteTime = _1.ReadInt32();
				break;
			}
		}
	}
}
