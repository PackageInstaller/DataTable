using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class SBSectHuanShouCrystalGainFragRewardAck : IMessage<SBSectHuanShouCrystalGainFragRewardAck>, IMessage, IEquatable<SBSectHuanShouCrystalGainFragRewardAck>, IDeepCloneable<SBSectHuanShouCrystalGainFragRewardAck>
{
	private static readonly MessageParser<SBSectHuanShouCrystalGainFragRewardAck> _parser = new MessageParser<SBSectHuanShouCrystalGainFragRewardAck>(() => new SBSectHuanShouCrystalGainFragRewardAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int RewardIdxFieldNumber = 2;

	private int RewardIdx_;

	public const int OutputFieldNumber = 3;

	private static readonly FieldCodec<ProBagItemInfo> _repeated_Output_codec = FieldCodec.ForMessage(26u, ProBagItemInfo.Parser);

	private readonly RepeatedField<ProBagItemInfo> Output_ = new RepeatedField<ProBagItemInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<SBSectHuanShouCrystalGainFragRewardAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SBSectHuanShouReflection.Descriptor.MessageTypes.get_Item(11);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Result
	{
		get
		{
			return Result_;
		}
		set
		{
			Result_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int RewardIdx
	{
		get
		{
			return RewardIdx_;
		}
		set
		{
			RewardIdx_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProBagItemInfo> Output => Output_;

	[DebuggerNonUserCode]
	public SBSectHuanShouCrystalGainFragRewardAck()
	{
	}

	[DebuggerNonUserCode]
	public SBSectHuanShouCrystalGainFragRewardAck(SBSectHuanShouCrystalGainFragRewardAck _1)
		: this()
	{
		Result_ = _1.Result_;
		RewardIdx_ = _1.RewardIdx_;
		Output_ = _1.Output_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SBSectHuanShouCrystalGainFragRewardAck Clone()
	{
		return new SBSectHuanShouCrystalGainFragRewardAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as SBSectHuanShouCrystalGainFragRewardAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(SBSectHuanShouCrystalGainFragRewardAck _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Result != _1.Result)
		{
			return false;
		}
		if (RewardIdx != _1.RewardIdx)
		{
			return false;
		}
		if (!Output_.Equals(_1.Output_))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Result != 0)
		{
			num ^= Result.GetHashCode();
		}
		if (RewardIdx != 0)
		{
			num ^= RewardIdx.GetHashCode();
		}
		num ^= Output_.GetHashCode();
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
		if (Result != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Result);
		}
		if (RewardIdx != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(RewardIdx);
		}
		Output_.WriteTo(_1, _repeated_Output_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (Result != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Result);
		}
		if (RewardIdx != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RewardIdx);
		}
		num += Output_.CalculateSize(_repeated_Output_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SBSectHuanShouCrystalGainFragRewardAck _1)
	{
		if (_1 != null)
		{
			if (_1.Result != 0)
			{
				Result = _1.Result;
			}
			if (_1.RewardIdx != 0)
			{
				RewardIdx = _1.RewardIdx;
			}
			Output_.Add(_1.Output_);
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
				Result = _1.ReadInt32();
				break;
			case 16u:
				RewardIdx = _1.ReadInt32();
				break;
			case 26u:
				Output_.AddEntriesFrom(_1, _repeated_Output_codec);
				break;
			}
		}
	}
}
