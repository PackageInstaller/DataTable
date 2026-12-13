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
	public ProTianDiJourneyMilestoneOfCliqueChallenge(ProTianDiJourneyMilestoneOfCliqueChallenge _1)
		: this()
	{
		CliqueType_ = _1.CliqueType_;
		Mode_ = _1.Mode_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProTianDiJourneyMilestoneOfCliqueChallenge Clone()
	{
		return new ProTianDiJourneyMilestoneOfCliqueChallenge(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProTianDiJourneyMilestoneOfCliqueChallenge);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProTianDiJourneyMilestoneOfCliqueChallenge _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (CliqueType != _1.CliqueType)
		{
			return false;
		}
		if (Mode != _1.Mode)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (CliqueType != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(CliqueType);
		}
		if (Mode != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(Mode);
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
	public void MergeFrom(ProTianDiJourneyMilestoneOfCliqueChallenge _1)
	{
		if (_1 != null)
		{
			if (_1.CliqueType != 0)
			{
				CliqueType = _1.CliqueType;
			}
			if (_1.Mode != 0)
			{
				Mode = _1.Mode;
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
				CliqueType = _1.ReadInt32();
				break;
			case 16u:
				Mode = _1.ReadInt32();
				break;
			}
		}
	}
}
