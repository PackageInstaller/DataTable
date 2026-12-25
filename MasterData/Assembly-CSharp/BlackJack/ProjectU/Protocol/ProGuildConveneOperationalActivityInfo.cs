using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProGuildConveneOperationalActivityInfo : IMessage<ProGuildConveneOperationalActivityInfo>, IMessage, IEquatable<ProGuildConveneOperationalActivityInfo>, IDeepCloneable<ProGuildConveneOperationalActivityInfo>
{
	private static readonly MessageParser<ProGuildConveneOperationalActivityInfo> _parser = new MessageParser<ProGuildConveneOperationalActivityInfo>(() => new ProGuildConveneOperationalActivityInfo());

	private UnknownFieldSet _unknownFields;

	public const int ActivityIdFieldNumber = 1;

	private int ActivityId_;

	public const int ActivityInsIdFieldNumber = 2;

	private ulong ActivityInsId_;

	public const int ContributionFieldNumber = 3;

	private int Contribution_;

	[DebuggerNonUserCode]
	public static MessageParser<ProGuildConveneOperationalActivityInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GuildReflection.Descriptor.MessageTypes.get_Item(20);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int ActivityId
	{
		get
		{
			return ActivityId_;
		}
		set
		{
			ActivityId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ulong ActivityInsId
	{
		get
		{
			return ActivityInsId_;
		}
		set
		{
			ActivityInsId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Contribution
	{
		get
		{
			return Contribution_;
		}
		set
		{
			Contribution_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProGuildConveneOperationalActivityInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProGuildConveneOperationalActivityInfo(ProGuildConveneOperationalActivityInfo p1)
		: this()
	{
		ActivityId_ = p1.ActivityId_;
		ActivityInsId_ = p1.ActivityInsId_;
		Contribution_ = p1.Contribution_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProGuildConveneOperationalActivityInfo Clone()
	{
		return new ProGuildConveneOperationalActivityInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProGuildConveneOperationalActivityInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProGuildConveneOperationalActivityInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (ActivityId != p1.ActivityId)
		{
			return false;
		}
		if (ActivityInsId != p1.ActivityInsId)
		{
			return false;
		}
		if (Contribution != p1.Contribution)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ActivityId != 0)
		{
			num ^= ActivityId.GetHashCode();
		}
		if (ActivityInsId != 0L)
		{
			num ^= ActivityInsId.GetHashCode();
		}
		if (Contribution != 0)
		{
			num ^= Contribution.GetHashCode();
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
		if (ActivityId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(ActivityId);
		}
		if (ActivityInsId != 0L)
		{
			p1.WriteRawTag(16);
			p1.WriteUInt64(ActivityInsId);
		}
		if (Contribution != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(Contribution);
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
		if (ActivityId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ActivityId);
		}
		if (ActivityInsId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(ActivityInsId);
		}
		if (Contribution != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Contribution);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProGuildConveneOperationalActivityInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ActivityId != 0)
			{
				ActivityId = p1.ActivityId;
			}
			if (p1.ActivityInsId != 0L)
			{
				ActivityInsId = p1.ActivityInsId;
			}
			if (p1.Contribution != 0)
			{
				Contribution = p1.Contribution;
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
				ActivityId = p1.ReadInt32();
				break;
			case 16u:
				ActivityInsId = p1.ReadUInt64();
				break;
			case 24u:
				Contribution = p1.ReadInt32();
				break;
			}
		}
	}
}
