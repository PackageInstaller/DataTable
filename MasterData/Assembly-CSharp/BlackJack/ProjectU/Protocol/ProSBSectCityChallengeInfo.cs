using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProSBSectCityChallengeInfo : IMessage<ProSBSectCityChallengeInfo>, IMessage, IEquatable<ProSBSectCityChallengeInfo>, IDeepCloneable<ProSBSectCityChallengeInfo>
{
	private static readonly MessageParser<ProSBSectCityChallengeInfo> _parser = new MessageParser<ProSBSectCityChallengeInfo>(() => new ProSBSectCityChallengeInfo());

	private UnknownFieldSet _unknownFields;

	public const int IdFieldNumber = 1;

	private int Id_;

	public const int StatusFieldNumber = 2;

	private int Status_;

	public const int ReputationFieldNumber = 3;

	private int Reputation_;

	public const int GainAchievementsFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_GainAchievements_codec = FieldCodec.ForInt32(34u);

	private readonly RepeatedField<int> GainAchievements_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	public static MessageParser<ProSBSectCityChallengeInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SelfBuildSectReflection.Descriptor.MessageTypes.get_Item(4);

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
	public int Status
	{
		get
		{
			return Status_;
		}
		set
		{
			Status_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Reputation
	{
		get
		{
			return Reputation_;
		}
		set
		{
			Reputation_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> GainAchievements => GainAchievements_;

	[DebuggerNonUserCode]
	public ProSBSectCityChallengeInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProSBSectCityChallengeInfo(ProSBSectCityChallengeInfo p1)
		: this()
	{
		Id_ = p1.Id_;
		Status_ = p1.Status_;
		Reputation_ = p1.Reputation_;
		GainAchievements_ = p1.GainAchievements_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProSBSectCityChallengeInfo Clone()
	{
		return new ProSBSectCityChallengeInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProSBSectCityChallengeInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProSBSectCityChallengeInfo p1)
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
		if (Status != p1.Status)
		{
			return false;
		}
		if (Reputation != p1.Reputation)
		{
			return false;
		}
		if (!GainAchievements_.Equals(p1.GainAchievements_))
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
		if (Status != 0)
		{
			num ^= Status.GetHashCode();
		}
		if (Reputation != 0)
		{
			num ^= Reputation.GetHashCode();
		}
		num ^= GainAchievements_.GetHashCode();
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
		if (Status != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(Status);
		}
		if (Reputation != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(Reputation);
		}
		GainAchievements_.WriteTo(p1, _repeated_GainAchievements_codec);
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
		if (Status != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Status);
		}
		if (Reputation != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Reputation);
		}
		num += GainAchievements_.CalculateSize(_repeated_GainAchievements_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProSBSectCityChallengeInfo p1)
	{
		if (p1 != null)
		{
			if (p1.Id != 0)
			{
				Id = p1.Id;
			}
			if (p1.Status != 0)
			{
				Status = p1.Status;
			}
			if (p1.Reputation != 0)
			{
				Reputation = p1.Reputation;
			}
			GainAchievements_.Add(p1.GainAchievements_);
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
				Status = p1.ReadInt32();
				break;
			case 24u:
				Reputation = p1.ReadInt32();
				break;
			case 32u:
			case 34u:
				GainAchievements_.AddEntriesFrom(p1, _repeated_GainAchievements_codec);
				break;
			}
		}
	}
}
