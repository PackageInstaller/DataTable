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
	public ProSBSectCityChallengeInfo(ProSBSectCityChallengeInfo _1)
		: this()
	{
		Id_ = _1.Id_;
		Status_ = _1.Status_;
		Reputation_ = _1.Reputation_;
		GainAchievements_ = _1.GainAchievements_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProSBSectCityChallengeInfo Clone()
	{
		return new ProSBSectCityChallengeInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProSBSectCityChallengeInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProSBSectCityChallengeInfo _1)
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
		if (Status != _1.Status)
		{
			return false;
		}
		if (Reputation != _1.Reputation)
		{
			return false;
		}
		if (!GainAchievements_.Equals(_1.GainAchievements_))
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (Id != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Id);
		}
		if (Status != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(Status);
		}
		if (Reputation != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(Reputation);
		}
		GainAchievements_.WriteTo(_1, _repeated_GainAchievements_codec);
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
	public void MergeFrom(ProSBSectCityChallengeInfo _1)
	{
		if (_1 != null)
		{
			if (_1.Id != 0)
			{
				Id = _1.Id;
			}
			if (_1.Status != 0)
			{
				Status = _1.Status;
			}
			if (_1.Reputation != 0)
			{
				Reputation = _1.Reputation;
			}
			GainAchievements_.Add(_1.GainAchievements_);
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
				Status = _1.ReadInt32();
				break;
			case 24u:
				Reputation = _1.ReadInt32();
				break;
			case 32u:
			case 34u:
				GainAchievements_.AddEntriesFrom(_1, _repeated_GainAchievements_codec);
				break;
			}
		}
	}
}
