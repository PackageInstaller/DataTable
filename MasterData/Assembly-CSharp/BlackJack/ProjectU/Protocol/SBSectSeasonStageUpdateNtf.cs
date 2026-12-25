using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class SBSectSeasonStageUpdateNtf : IMessage<SBSectSeasonStageUpdateNtf>, IMessage, IEquatable<SBSectSeasonStageUpdateNtf>, IDeepCloneable<SBSectSeasonStageUpdateNtf>
{
	private static readonly MessageParser<SBSectSeasonStageUpdateNtf> _parser = new MessageParser<SBSectSeasonStageUpdateNtf>(() => new SBSectSeasonStageUpdateNtf());

	private UnknownFieldSet _unknownFields;

	public const int SeasonIdFieldNumber = 1;

	private int SeasonId_;

	public const int StageFieldNumber = 2;

	private int Stage_;

	[DebuggerNonUserCode]
	public static MessageParser<SBSectSeasonStageUpdateNtf> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SelfBuildSectReflection.Descriptor.MessageTypes.get_Item(35);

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
	public SBSectSeasonStageUpdateNtf()
	{
	}

	[DebuggerNonUserCode]
	public SBSectSeasonStageUpdateNtf(SBSectSeasonStageUpdateNtf p1)
		: this()
	{
		SeasonId_ = p1.SeasonId_;
		Stage_ = p1.Stage_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SBSectSeasonStageUpdateNtf Clone()
	{
		return new SBSectSeasonStageUpdateNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as SBSectSeasonStageUpdateNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(SBSectSeasonStageUpdateNtf p1)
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
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SBSectSeasonStageUpdateNtf p1)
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
			}
		}
	}
}
