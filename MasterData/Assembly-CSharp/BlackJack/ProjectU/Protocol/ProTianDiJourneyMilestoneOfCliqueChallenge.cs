using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProTianDiJourneyMilestoneOfCliqueChallenge : IMessage<ProTianDiJourneyMilestoneOfCliqueChallenge>, IMessage, IEquatable<ProTianDiJourneyMilestoneOfCliqueChallenge>, IDeepCloneable<ProTianDiJourneyMilestoneOfCliqueChallenge>
{
	private static readonly MessageParser<ProTianDiJourneyMilestoneOfCliqueChallenge> _parser = new MessageParser<ProTianDiJourneyMilestoneOfCliqueChallenge>(() => new ProTianDiJourneyMilestoneOfCliqueChallenge());

	private UnknownFieldSet _unknownFields;

	public const int CliqueTypeFieldNumber = 1;

	private int CliqueType_;

	public const int ModeFieldNumber = 2;

	private int Mode_;

	[DebuggerNonUserCode]
	public static MessageParser<ProTianDiJourneyMilestoneOfCliqueChallenge> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => TianDiJourneyReflection.Descriptor.MessageTypes.get_Item(8);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int CliqueType
	{
		get
		{
			return CliqueType_;
		}
		set
		{
			CliqueType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Mode
	{
		get
		{
			return Mode_;
		}
		set
		{
			Mode_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProTianDiJourneyMilestoneOfCliqueChallenge()
	{
	}

	[DebuggerNonUserCode]
	public ProTianDiJourneyMilestoneOfCliqueChallenge(ProTianDiJourneyMilestoneOfCliqueChallenge p1)
		: this()
	{
		CliqueType_ = p1.CliqueType_;
		Mode_ = p1.Mode_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProTianDiJourneyMilestoneOfCliqueChallenge Clone()
	{
		return new ProTianDiJourneyMilestoneOfCliqueChallenge(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProTianDiJourneyMilestoneOfCliqueChallenge);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProTianDiJourneyMilestoneOfCliqueChallenge p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (CliqueType != p1.CliqueType)
		{
			return false;
		}
		if (Mode != p1.Mode)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (CliqueType != 0)
		{
			num ^= CliqueType.GetHashCode();
		}
		if (Mode != 0)
		{
			num ^= Mode.GetHashCode();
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
		if (CliqueType != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(CliqueType);
		}
		if (Mode != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(Mode);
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
		if (CliqueType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CliqueType);
		}
		if (Mode != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Mode);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProTianDiJourneyMilestoneOfCliqueChallenge p1)
	{
		if (p1 != null)
		{
			if (p1.CliqueType != 0)
			{
				CliqueType = p1.CliqueType;
			}
			if (p1.Mode != 0)
			{
				Mode = p1.Mode;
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
				CliqueType = p1.ReadInt32();
				break;
			case 16u:
				Mode = p1.ReadInt32();
				break;
			}
		}
	}
}
