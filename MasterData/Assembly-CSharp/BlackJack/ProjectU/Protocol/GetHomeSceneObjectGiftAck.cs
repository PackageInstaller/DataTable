using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class GetHomeSceneObjectGiftAck : IMessage<GetHomeSceneObjectGiftAck>, IMessage, IEquatable<GetHomeSceneObjectGiftAck>, IDeepCloneable<GetHomeSceneObjectGiftAck>
{
	private static readonly MessageParser<GetHomeSceneObjectGiftAck> _parser = new MessageParser<GetHomeSceneObjectGiftAck>(() => new GetHomeSceneObjectGiftAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int PosTypeFieldNumber = 2;

	private static readonly FieldCodec<int> _repeated_PosType_codec = FieldCodec.ForInt32(18u);

	private readonly RepeatedField<int> PosType_ = new RepeatedField<int>();

	public const int RewardFieldNumber = 3;

	private static readonly FieldCodec<ProBagItemInfo> _repeated_Reward_codec = FieldCodec.ForMessage(26u, ProBagItemInfo.Parser);

	private readonly RepeatedField<ProBagItemInfo> Reward_ = new RepeatedField<ProBagItemInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<GetHomeSceneObjectGiftAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => HomeReflection.Descriptor.MessageTypes.get_Item(56);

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
	public RepeatedField<int> PosType => PosType_;

	[DebuggerNonUserCode]
	public RepeatedField<ProBagItemInfo> Reward => Reward_;

	[DebuggerNonUserCode]
	public GetHomeSceneObjectGiftAck()
	{
	}

	[DebuggerNonUserCode]
	public GetHomeSceneObjectGiftAck(GetHomeSceneObjectGiftAck _1)
		: this()
	{
		Result_ = _1.Result_;
		PosType_ = _1.PosType_.Clone();
		Reward_ = _1.Reward_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public GetHomeSceneObjectGiftAck Clone()
	{
		return new GetHomeSceneObjectGiftAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as GetHomeSceneObjectGiftAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(GetHomeSceneObjectGiftAck _1)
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
		if (!PosType_.Equals(_1.PosType_))
		{
			return false;
		}
		if (!Reward_.Equals(_1.Reward_))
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
		num ^= PosType_.GetHashCode();
		num ^= Reward_.GetHashCode();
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
		PosType_.WriteTo(_1, _repeated_PosType_codec);
		Reward_.WriteTo(_1, _repeated_Reward_codec);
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
		num += PosType_.CalculateSize(_repeated_PosType_codec);
		num += Reward_.CalculateSize(_repeated_Reward_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GetHomeSceneObjectGiftAck _1)
	{
		if (_1 != null)
		{
			if (_1.Result != 0)
			{
				Result = _1.Result;
			}
			PosType_.Add(_1.PosType_);
			Reward_.Add(_1.Reward_);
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
				PosType_.AddEntriesFrom(_1, _repeated_PosType_codec);
				break;
			case 26u:
				Reward_.AddEntriesFrom(_1, _repeated_Reward_codec);
				break;
			}
		}
	}
}
