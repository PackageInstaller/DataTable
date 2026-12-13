using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class SBSectHuanShouCrystalGainFragRewardReq : IMessage<SBSectHuanShouCrystalGainFragRewardReq>, IMessage, IEquatable<SBSectHuanShouCrystalGainFragRewardReq>, IDeepCloneable<SBSectHuanShouCrystalGainFragRewardReq>
{
	private static readonly MessageParser<SBSectHuanShouCrystalGainFragRewardReq> _parser = new MessageParser<SBSectHuanShouCrystalGainFragRewardReq>(() => new SBSectHuanShouCrystalGainFragRewardReq());

	private UnknownFieldSet _unknownFields;

	public const int RewardIdxFieldNumber = 1;

	private int RewardIdx_;

	[DebuggerNonUserCode]
	public static MessageParser<SBSectHuanShouCrystalGainFragRewardReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SBSectHuanShouReflection.Descriptor.MessageTypes.get_Item(10);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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
	public SBSectHuanShouCrystalGainFragRewardReq()
	{
	}

	[DebuggerNonUserCode]
	public SBSectHuanShouCrystalGainFragRewardReq(SBSectHuanShouCrystalGainFragRewardReq _1)
		: this()
	{
		RewardIdx_ = _1.RewardIdx_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SBSectHuanShouCrystalGainFragRewardReq Clone()
	{
		return new SBSectHuanShouCrystalGainFragRewardReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as SBSectHuanShouCrystalGainFragRewardReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(SBSectHuanShouCrystalGainFragRewardReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (RewardIdx != _1.RewardIdx)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (RewardIdx != 0)
		{
			num ^= RewardIdx.GetHashCode();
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
		if (RewardIdx != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(RewardIdx);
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
		if (RewardIdx != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RewardIdx);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SBSectHuanShouCrystalGainFragRewardReq _1)
	{
		if (_1 != null)
		{
			if (_1.RewardIdx != 0)
			{
				RewardIdx = _1.RewardIdx;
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
			if (num != 8)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, _1);
			}
			else
			{
				RewardIdx = _1.ReadInt32();
			}
		}
	}
}
