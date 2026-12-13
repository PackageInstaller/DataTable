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
	public CliqueChallengeCollectAck(CliqueChallengeCollectAck _1)
		: this()
	{
		Result_ = _1.Result_;
		CliqueType_ = _1.CliqueType_.Clone();
		MaterialContainerIdx_ = _1.MaterialContainerIdx_;
		CompletedRewards_ = _1.CompletedRewards_.Clone();
		HasRarityDrop_ = _1.HasRarityDrop_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public CliqueChallengeCollectAck Clone()
	{
		return new CliqueChallengeCollectAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as CliqueChallengeCollectAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(CliqueChallengeCollectAck _1)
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
		if (!CliqueType_.Equals(_1.CliqueType_))
		{
			return false;
		}
		if (MaterialContainerIdx != _1.MaterialContainerIdx)
		{
			return false;
		}
		if (!CompletedRewards_.Equals(_1.CompletedRewards_))
		{
			return false;
		}
		if (HasRarityDrop != _1.HasRarityDrop)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (Result != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Result);
		}
		CliqueType_.WriteTo(_1, _repeated_CliqueType_codec);
		if (MaterialContainerIdx != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(MaterialContainerIdx);
		}
		CompletedRewards_.WriteTo(_1, _repeated_CompletedRewards_codec);
		if (HasRarityDrop)
		{
			_1.WriteRawTag(40);
			_1.WriteBool(HasRarityDrop);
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
	public void MergeFrom(CliqueChallengeCollectAck _1)
	{
		if (_1 != null)
		{
			if (_1.Result != 0)
			{
				Result = _1.Result;
			}
			CliqueType_.Add(_1.CliqueType_);
			if (_1.MaterialContainerIdx != 0)
			{
				MaterialContainerIdx = _1.MaterialContainerIdx;
			}
			CompletedRewards_.Add(_1.CompletedRewards_);
			if (_1.HasRarityDrop)
			{
				HasRarityDrop = _1.HasRarityDrop;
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
				Result = _1.ReadInt32();
				break;
			case 16u:
			case 18u:
				CliqueType_.AddEntriesFrom(_1, _repeated_CliqueType_codec);
				break;
			case 24u:
				MaterialContainerIdx = _1.ReadInt32();
				break;
			case 34u:
				CompletedRewards_.AddEntriesFrom(_1, _repeated_CompletedRewards_codec);
				break;
			case 40u:
				HasRarityDrop = _1.ReadBool();
				break;
			}
		}
	}
}
