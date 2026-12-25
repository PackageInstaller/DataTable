using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProTianDiJourneySBSectSeasonRecord : IMessage<ProTianDiJourneySBSectSeasonRecord>, IMessage, IEquatable<ProTianDiJourneySBSectSeasonRecord>, IDeepCloneable<ProTianDiJourneySBSectSeasonRecord>
{
	private static readonly MessageParser<ProTianDiJourneySBSectSeasonRecord> _parser = new MessageParser<ProTianDiJourneySBSectSeasonRecord>(() => new ProTianDiJourneySBSectSeasonRecord());

	private UnknownFieldSet _unknownFields;

	public const int SeasonIdFieldNumber = 1;

	private int SeasonId_;

	public const int ForceFieldNumber = 2;

	private int Force_;

	public const int RankFieldNumber = 3;

	private int Rank_;

	[DebuggerNonUserCode]
	public static MessageParser<ProTianDiJourneySBSectSeasonRecord> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => TianDiJourneyReflection.Descriptor.MessageTypes.get_Item(10);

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
	public int Rank
	{
		get
		{
			return Rank_;
		}
		set
		{
			Rank_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProTianDiJourneySBSectSeasonRecord()
	{
	}

	[DebuggerNonUserCode]
	public ProTianDiJourneySBSectSeasonRecord(ProTianDiJourneySBSectSeasonRecord p1)
		: this()
	{
		SeasonId_ = p1.SeasonId_;
		Force_ = p1.Force_;
		Rank_ = p1.Rank_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProTianDiJourneySBSectSeasonRecord Clone()
	{
		return new ProTianDiJourneySBSectSeasonRecord(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProTianDiJourneySBSectSeasonRecord);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProTianDiJourneySBSectSeasonRecord p1)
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
		if (Force != p1.Force)
		{
			return false;
		}
		if (Rank != p1.Rank)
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
		if (Force != 0)
		{
			num ^= Force.GetHashCode();
		}
		if (Rank != 0)
		{
			num ^= Rank.GetHashCode();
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
		if (Force != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(Force);
		}
		if (Rank != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(Rank);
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
		if (Force != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Force);
		}
		if (Rank != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Rank);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProTianDiJourneySBSectSeasonRecord p1)
	{
		if (p1 != null)
		{
			if (p1.SeasonId != 0)
			{
				SeasonId = p1.SeasonId;
			}
			if (p1.Force != 0)
			{
				Force = p1.Force;
			}
			if (p1.Rank != 0)
			{
				Rank = p1.Rank;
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
				Force = p1.ReadInt32();
				break;
			case 24u:
				Rank = p1.ReadInt32();
				break;
			}
		}
	}
}
