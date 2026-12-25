using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class CliqueChallengeSweepAck : IMessage<CliqueChallengeSweepAck>, IMessage, IEquatable<CliqueChallengeSweepAck>, IDeepCloneable<CliqueChallengeSweepAck>
{
	private static readonly MessageParser<CliqueChallengeSweepAck> _parser = new MessageParser<CliqueChallengeSweepAck>(() => new CliqueChallengeSweepAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int CliqueTypeFieldNumber = 2;

	private int CliqueType_;

	public const int MaterialContainerIdxFieldNumber = 3;

	private int MaterialContainerIdx_;

	public const int CompletedRewardsFieldNumber = 4;

	private static readonly FieldCodec<ProBagItemInfo> _repeated_CompletedRewards_codec = FieldCodec.ForMessage(34u, ProBagItemInfo.Parser);

	private readonly RepeatedField<ProBagItemInfo> CompletedRewards_ = new RepeatedField<ProBagItemInfo>();

	public const int HasRarityDropFieldNumber = 5;

	private bool HasRarityDrop_;

	[DebuggerNonUserCode]
	public static MessageParser<CliqueChallengeSweepAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CliqueChallengeReflection.Descriptor.MessageTypes.get_Item(4);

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
	public int MaterialContainerIdx
	{
		get
		{
			return MaterialContainerIdx_;
		}
		set
		{
			MaterialContainerIdx_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProBagItemInfo> CompletedRewards => CompletedRewards_;

	[DebuggerNonUserCode]
	public bool HasRarityDrop
	{
		get
		{
			return HasRarityDrop_;
		}
		set
		{
			HasRarityDrop_ = value;
		}
	}

	[DebuggerNonUserCode]
	public CliqueChallengeSweepAck()
	{
	}

	[DebuggerNonUserCode]
	public CliqueChallengeSweepAck(CliqueChallengeSweepAck p1)
		: this()
	{
		Result_ = p1.Result_;
		CliqueType_ = p1.CliqueType_;
		MaterialContainerIdx_ = p1.MaterialContainerIdx_;
		CompletedRewards_ = p1.CompletedRewards_.Clone();
		HasRarityDrop_ = p1.HasRarityDrop_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public CliqueChallengeSweepAck Clone()
	{
		return new CliqueChallengeSweepAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as CliqueChallengeSweepAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(CliqueChallengeSweepAck p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Result != p1.Result)
		{
			return false;
		}
		if (CliqueType != p1.CliqueType)
		{
			return false;
		}
		if (MaterialContainerIdx != p1.MaterialContainerIdx)
		{
			return false;
		}
		if (!CompletedRewards_.Equals(p1.CompletedRewards_))
		{
			return false;
		}
		if (HasRarityDrop != p1.HasRarityDrop)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Result != 0)
		{
			num ^= Result.GetHashCode();
		}
		if (CliqueType != 0)
		{
			num ^= CliqueType.GetHashCode();
		}
		if (MaterialContainerIdx != 0)
		{
			num ^= MaterialContainerIdx.GetHashCode();
		}
		num ^= CompletedRewards_.GetHashCode();
		if (HasRarityDrop)
		{
			num ^= HasRarityDrop.GetHashCode();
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
		if (Result != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Result);
		}
		if (CliqueType != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(CliqueType);
		}
		if (MaterialContainerIdx != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(MaterialContainerIdx);
		}
		CompletedRewards_.WriteTo(p1, _repeated_CompletedRewards_codec);
		if (HasRarityDrop)
		{
			p1.WriteRawTag(40);
			p1.WriteBool(HasRarityDrop);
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
		if (Result != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Result);
		}
		if (CliqueType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CliqueType);
		}
		if (MaterialContainerIdx != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MaterialContainerIdx);
		}
		num += CompletedRewards_.CalculateSize(_repeated_CompletedRewards_codec);
		if (HasRarityDrop)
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
	public void MergeFrom(CliqueChallengeSweepAck p1)
	{
		if (p1 != null)
		{
			if (p1.Result != 0)
			{
				Result = p1.Result;
			}
			if (p1.CliqueType != 0)
			{
				CliqueType = p1.CliqueType;
			}
			if (p1.MaterialContainerIdx != 0)
			{
				MaterialContainerIdx = p1.MaterialContainerIdx;
			}
			CompletedRewards_.Add(p1.CompletedRewards_);
			if (p1.HasRarityDrop)
			{
				HasRarityDrop = p1.HasRarityDrop;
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
				Result = p1.ReadInt32();
				break;
			case 16u:
				CliqueType = p1.ReadInt32();
				break;
			case 24u:
				MaterialContainerIdx = p1.ReadInt32();
				break;
			case 34u:
				CompletedRewards_.AddEntriesFrom(p1, _repeated_CompletedRewards_codec);
				break;
			case 40u:
				HasRarityDrop = p1.ReadBool();
				break;
			}
		}
	}
}
