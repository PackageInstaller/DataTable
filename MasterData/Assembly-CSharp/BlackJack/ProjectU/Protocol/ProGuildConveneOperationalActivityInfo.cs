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
	public ProGuildConveneOperationalActivityInfo(ProGuildConveneOperationalActivityInfo _1)
		: this()
	{
		ActivityId_ = _1.ActivityId_;
		ActivityInsId_ = _1.ActivityInsId_;
		Contribution_ = _1.Contribution_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProGuildConveneOperationalActivityInfo Clone()
	{
		return new ProGuildConveneOperationalActivityInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProGuildConveneOperationalActivityInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProGuildConveneOperationalActivityInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (ActivityId != _1.ActivityId)
		{
			return false;
		}
		if (ActivityInsId != _1.ActivityInsId)
		{
			return false;
		}
		if (Contribution != _1.Contribution)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ActivityId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(ActivityId);
		}
		if (ActivityInsId != 0L)
		{
			_1.WriteRawTag(16);
			_1.WriteUInt64(ActivityInsId);
		}
		if (Contribution != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(Contribution);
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
	public void MergeFrom(ProGuildConveneOperationalActivityInfo _1)
	{
		if (_1 != null)
		{
			if (_1.ActivityId != 0)
			{
				ActivityId = _1.ActivityId;
			}
			if (_1.ActivityInsId != 0L)
			{
				ActivityInsId = _1.ActivityInsId;
			}
			if (_1.Contribution != 0)
			{
				Contribution = _1.Contribution;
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
				ActivityId = _1.ReadInt32();
				break;
			case 16u:
				ActivityInsId = _1.ReadUInt64();
				break;
			case 24u:
				Contribution = _1.ReadInt32();
				break;
			}
		}
	}
}
