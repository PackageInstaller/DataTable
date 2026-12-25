using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class CliqueChallengeCollectAck : IMessage<CliqueChallengeCollectAck>, IMessage, IEquatable<CliqueChallengeCollectAck>, IDeepCloneable<CliqueChallengeCollectAck>
{
	private static readonly MessageParser<CliqueChallengeCollectAck> _parser = new MessageParser<CliqueChallengeCollectAck>(() => new CliqueChallengeCollectAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int CliqueTypeFieldNumber = 2;

	private static readonly FieldCodec<int> _repeated_CliqueType_codec = FieldCodec.ForInt32(18u);

	private readonly RepeatedField<int> CliqueType_ = new RepeatedField<int>();

	public const int MaterialContainerIdxFieldNumber = 3;

	private int MaterialContainerIdx_;

	public const int CompletedRewardsFieldNumber = 4;

	private static readonly FieldCodec<ProBagItemInfo> _repeated_CompletedRewards_codec = FieldCodec.ForMessage(34u, ProBagItemInfo.Parser);

	private readonly RepeatedField<ProBagItemInfo> CompletedRewards_ = new RepeatedField<ProBagItemInfo>();

	public const int HasRarityDropFieldNumber = 5;

	private bool HasRarityDrop_;

	[DebuggerNonUserCode]
	public static MessageParser<CliqueChallengeCollectAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CliqueChallengeReflection.Descriptor.MessageTypes.get_Item(6);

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
	public RepeatedField<int> CliqueType => CliqueType_;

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
	public CliqueChallengeCollectAck()
	{
	}

	[DebuggerNonUserCode]
	public CliqueChallengeCollectAck(CliqueChallengeCollectAck p1)
		: this()
	{
		Result_ = p1.Result_;
		CliqueType_ = p1.CliqueType_.Clone();
		MaterialContainerIdx_ = p1.MaterialContainerIdx_;
		CompletedRewards_ = p1.CompletedRewards_.Clone();
		HasRarityDrop_ = p1.HasRarityDrop_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public CliqueChallengeCollectAck Clone()
	{
		return new CliqueChallengeCollectAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as CliqueChallengeCollectAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(CliqueChallengeCollectAck p1)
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
		if (!CliqueType_.Equals(p1.CliqueType_))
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
		num ^= CliqueType_.GetHashCode();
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
		CliqueType_.WriteTo(p1, _repeated_CliqueType_codec);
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
		num += CliqueType_.CalculateSize(_repeated_CliqueType_codec);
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
	public void MergeFrom(CliqueChallengeCollectAck p1)
	{
		if (p1 != null)
		{
			if (p1.Result != 0)
			{
				Result = p1.Result;
			}
			CliqueType_.Add(p1.CliqueType_);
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
			case 18u:
				CliqueType_.AddEntriesFrom(p1, _repeated_CliqueType_codec);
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
