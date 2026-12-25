using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class SBSectSeasonInitNtf : IMessage<SBSectSeasonInitNtf>, IMessage, IEquatable<SBSectSeasonInitNtf>, IDeepCloneable<SBSectSeasonInitNtf>
{
	private static readonly MessageParser<SBSectSeasonInitNtf> _parser = new MessageParser<SBSectSeasonInitNtf>(() => new SBSectSeasonInitNtf());

	private UnknownFieldSet _unknownFields;

	public const int SeasonIdFieldNumber = 1;

	private int SeasonId_;

	public const int StageFieldNumber = 2;

	private int Stage_;

	public const int ForceFieldNumber = 3;

	private int Force_;

	public const int IsInChallengeFieldNumber = 4;

	private bool IsInChallenge_;

	[DebuggerNonUserCode]
	public static MessageParser<SBSectSeasonInitNtf> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SelfBuildSectReflection.Descriptor.MessageTypes.get_Item(32);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int SeasonId
	{
		get
		{
			return SeasonId_;
		}
		set
		{
			SeasonId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Stage
	{
		get
		{
			return Stage_;
		}
		set
		{
			Stage_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Force
	{
		get
		{
			return Force_;
		}
		set
		{
			Force_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IsInChallenge
	{
		get
		{
			return IsInChallenge_;
		}
		set
		{
			IsInChallenge_ = value;
		}
	}

	[DebuggerNonUserCode]
	public SBSectSeasonInitNtf()
	{
	}

	[DebuggerNonUserCode]
	public SBSectSeasonInitNtf(SBSectSeasonInitNtf p1)
		: this()
	{
		SeasonId_ = p1.SeasonId_;
		Stage_ = p1.Stage_;
		Force_ = p1.Force_;
		IsInChallenge_ = p1.IsInChallenge_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SBSectSeasonInitNtf Clone()
	{
		return new SBSectSeasonInitNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as SBSectSeasonInitNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(SBSectSeasonInitNtf p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (SeasonId != p1.SeasonId)
		{
			return false;
		}
		if (Stage != p1.Stage)
		{
			return false;
		}
		if (Force != p1.Force)
		{
			return false;
		}
		if (IsInChallenge != p1.IsInChallenge)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (SeasonId != 0)
		{
			num ^= SeasonId.GetHashCode();
		}
		if (Stage != 0)
		{
			num ^= Stage.GetHashCode();
		}
		if (Force != 0)
		{
			num ^= Force.GetHashCode();
		}
		if (IsInChallenge)
		{
			num ^= IsInChallenge.GetHashCode();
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
		if (SeasonId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(SeasonId);
		}
		if (Stage != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(Stage);
		}
		if (Force != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(Force);
		}
		if (IsInChallenge)
		{
			p1.WriteRawTag(32);
			p1.WriteBool(IsInChallenge);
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
		if (SeasonId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SeasonId);
		}
		if (Stage != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Stage);
		}
		if (Force != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Force);
		}
		if (IsInChallenge)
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
	public void MergeFrom(SBSectSeasonInitNtf p1)
	{
		if (p1 != null)
		{
			if (p1.SeasonId != 0)
			{
				SeasonId = p1.SeasonId;
			}
			if (p1.Stage != 0)
			{
				Stage = p1.Stage;
			}
			if (p1.Force != 0)
			{
				Force = p1.Force;
			}
			if (p1.IsInChallenge)
			{
				IsInChallenge = p1.IsInChallenge;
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
				SeasonId = p1.ReadInt32();
				break;
			case 16u:
				Stage = p1.ReadInt32();
				break;
			case 24u:
				Force = p1.ReadInt32();
				break;
			case 32u:
				IsInChallenge = p1.ReadBool();
				break;
			}
		}
	}
}
