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
	public SBSectHuanShouCrystalGainFragRewardReq(SBSectHuanShouCrystalGainFragRewardReq p1)
		: this()
	{
		RewardIdx_ = p1.RewardIdx_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SBSectHuanShouCrystalGainFragRewardReq Clone()
	{
		return new SBSectHuanShouCrystalGainFragRewardReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as SBSectHuanShouCrystalGainFragRewardReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(SBSectHuanShouCrystalGainFragRewardReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (RewardIdx != p1.RewardIdx)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (RewardIdx != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(RewardIdx);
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
	public void MergeFrom(SBSectHuanShouCrystalGainFragRewardReq p1)
	{
		if (p1 != null)
		{
			if (p1.RewardIdx != 0)
			{
				RewardIdx = p1.RewardIdx;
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
			if (num != 8)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, p1);
			}
			else
			{
				RewardIdx = p1.ReadInt32();
			}
		}
	}
}
