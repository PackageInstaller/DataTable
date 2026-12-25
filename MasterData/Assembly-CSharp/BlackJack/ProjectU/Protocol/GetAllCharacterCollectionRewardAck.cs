using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class GetAllCharacterCollectionRewardAck : IMessage<GetAllCharacterCollectionRewardAck>, IMessage, IEquatable<GetAllCharacterCollectionRewardAck>, IDeepCloneable<GetAllCharacterCollectionRewardAck>
{
	private static readonly MessageParser<GetAllCharacterCollectionRewardAck> _parser = new MessageParser<GetAllCharacterCollectionRewardAck>(() => new GetAllCharacterCollectionRewardAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int RewardsFieldNumber = 2;

	private static readonly FieldCodec<ProBagItemInfo> _repeated_Rewards_codec = FieldCodec.ForMessage(18u, ProBagItemInfo.Parser);

	private readonly RepeatedField<ProBagItemInfo> Rewards_ = new RepeatedField<ProBagItemInfo>();

	public const int CollectionCharIdsFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_CollectionCharIds_codec = FieldCodec.ForInt32(26u);

	private readonly RepeatedField<int> CollectionCharIds_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	public static MessageParser<GetAllCharacterCollectionRewardAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CharacterReflection.Descriptor.MessageTypes.get_Item(47);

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
	public RepeatedField<ProBagItemInfo> Rewards => Rewards_;

	[DebuggerNonUserCode]
	public RepeatedField<int> CollectionCharIds => CollectionCharIds_;

	[DebuggerNonUserCode]
	public GetAllCharacterCollectionRewardAck()
	{
	}

	[DebuggerNonUserCode]
	public GetAllCharacterCollectionRewardAck(GetAllCharacterCollectionRewardAck p1)
		: this()
	{
		Result_ = p1.Result_;
		Rewards_ = p1.Rewards_.Clone();
		CollectionCharIds_ = p1.CollectionCharIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public GetAllCharacterCollectionRewardAck Clone()
	{
		return new GetAllCharacterCollectionRewardAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as GetAllCharacterCollectionRewardAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(GetAllCharacterCollectionRewardAck p1)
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
		if (!Rewards_.Equals(p1.Rewards_))
		{
			return false;
		}
		if (!CollectionCharIds_.Equals(p1.CollectionCharIds_))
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
		num ^= Rewards_.GetHashCode();
		num ^= CollectionCharIds_.GetHashCode();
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
		Rewards_.WriteTo(p1, _repeated_Rewards_codec);
		CollectionCharIds_.WriteTo(p1, _repeated_CollectionCharIds_codec);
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
		num += Rewards_.CalculateSize(_repeated_Rewards_codec);
		num += CollectionCharIds_.CalculateSize(_repeated_CollectionCharIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GetAllCharacterCollectionRewardAck p1)
	{
		if (p1 != null)
		{
			if (p1.Result != 0)
			{
				Result = p1.Result;
			}
			Rewards_.Add(p1.Rewards_);
			CollectionCharIds_.Add(p1.CollectionCharIds_);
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
			case 18u:
				Rewards_.AddEntriesFrom(p1, _repeated_Rewards_codec);
				break;
			case 24u:
			case 26u:
				CollectionCharIds_.AddEntriesFrom(p1, _repeated_CollectionCharIds_codec);
				break;
			}
		}
	}
}
