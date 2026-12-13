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
	public SBSectSeasonInitNtf(SBSectSeasonInitNtf _1)
		: this()
	{
		SeasonId_ = _1.SeasonId_;
		Stage_ = _1.Stage_;
		Force_ = _1.Force_;
		IsInChallenge_ = _1.IsInChallenge_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SBSectSeasonInitNtf Clone()
	{
		return new SBSectSeasonInitNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as SBSectSeasonInitNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(SBSectSeasonInitNtf _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (SeasonId != _1.SeasonId)
		{
			return false;
		}
		if (Stage != _1.Stage)
		{
			return false;
		}
		if (Force != _1.Force)
		{
			return false;
		}
		if (IsInChallenge != _1.IsInChallenge)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (SeasonId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(SeasonId);
		}
		if (Stage != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(Stage);
		}
		if (Force != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(Force);
		}
		if (IsInChallenge)
		{
			_1.WriteRawTag(32);
			_1.WriteBool(IsInChallenge);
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
	public void MergeFrom(SBSectSeasonInitNtf _1)
	{
		if (_1 != null)
		{
			if (_1.SeasonId != 0)
			{
				SeasonId = _1.SeasonId;
			}
			if (_1.Stage != 0)
			{
				Stage = _1.Stage;
			}
			if (_1.Force != 0)
			{
				Force = _1.Force;
			}
			if (_1.IsInChallenge)
			{
				IsInChallenge = _1.IsInChallenge;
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
				SeasonId = _1.ReadInt32();
				break;
			case 16u:
				Stage = _1.ReadInt32();
				break;
			case 24u:
				Force = _1.ReadInt32();
				break;
			case 32u:
				IsInChallenge = _1.ReadBool();
				break;
			}
		}
	}
}
