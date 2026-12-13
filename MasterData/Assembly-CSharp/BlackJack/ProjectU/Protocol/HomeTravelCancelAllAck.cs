using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class HomeTravelCancelAllAck : IMessage<HomeTravelCancelAllAck>, IMessage, IEquatable<HomeTravelCancelAllAck>, IDeepCloneable<HomeTravelCancelAllAck>
{
	private static readonly MessageParser<HomeTravelCancelAllAck> _parser = new MessageParser<HomeTravelCancelAllAck>(() => new HomeTravelCancelAllAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int RewardFieldNumber = 2;

	private static readonly FieldCodec<ProBagItemInfo> _repeated_Reward_codec = FieldCodec.ForMessage(18u, ProBagItemInfo.Parser);

	private readonly RepeatedField<ProBagItemInfo> Reward_ = new RepeatedField<ProBagItemInfo>();

	public const int CityExpDictFieldNumber = 3;

	private static readonly MapField<int, int>.Codec _map_CityExpDict_codec = new MapField<int, int>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForInt32(16u), 26u);

	private readonly MapField<int, int> CityExpDict_ = new MapField<int, int>();

	public const int CityCharacterExpDictFieldNumber = 4;

	private static readonly MapField<int, int>.Codec _map_CityCharacterExpDict_codec = new MapField<int, int>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForInt32(16u), 34u);

	private readonly MapField<int, int> CityCharacterExpDict_ = new MapField<int, int>();

	[DebuggerNonUserCode]
	public static MessageParser<HomeTravelCancelAllAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => HomeReflection.Descriptor.MessageTypes.get_Item(47);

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
	public RepeatedField<ProBagItemInfo> Reward => Reward_;

	[DebuggerNonUserCode]
	public MapField<int, int> CityExpDict => CityExpDict_;

	[DebuggerNonUserCode]
	public MapField<int, int> CityCharacterExpDict => CityCharacterExpDict_;

	[DebuggerNonUserCode]
	public HomeTravelCancelAllAck()
	{
	}

	[DebuggerNonUserCode]
	public HomeTravelCancelAllAck(HomeTravelCancelAllAck _1)
		: this()
	{
		Result_ = _1.Result_;
		Reward_ = _1.Reward_.Clone();
		CityExpDict_ = _1.CityExpDict_.Clone();
		CityCharacterExpDict_ = _1.CityCharacterExpDict_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public HomeTravelCancelAllAck Clone()
	{
		return new HomeTravelCancelAllAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as HomeTravelCancelAllAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(HomeTravelCancelAllAck _1)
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
		if (!Reward_.Equals(_1.Reward_))
		{
			return false;
		}
		if (!CityExpDict.Equals(_1.CityExpDict))
		{
			return false;
		}
		if (!CityCharacterExpDict.Equals(_1.CityCharacterExpDict))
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
		num ^= Reward_.GetHashCode();
		num ^= CityExpDict.GetHashCode();
		num ^= CityCharacterExpDict.GetHashCode();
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
		Reward_.WriteTo(_1, _repeated_Reward_codec);
		CityExpDict_.WriteTo(_1, _map_CityExpDict_codec);
		CityCharacterExpDict_.WriteTo(_1, _map_CityCharacterExpDict_codec);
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
		num += Reward_.CalculateSize(_repeated_Reward_codec);
		num += CityExpDict_.CalculateSize(_map_CityExpDict_codec);
		num += CityCharacterExpDict_.CalculateSize(_map_CityCharacterExpDict_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(HomeTravelCancelAllAck _1)
	{
		if (_1 != null)
		{
			if (_1.Result != 0)
			{
				Result = _1.Result;
			}
			Reward_.Add(_1.Reward_);
			CityExpDict_.Add(_1.CityExpDict_);
			CityCharacterExpDict_.Add(_1.CityCharacterExpDict_);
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
			case 18u:
				Reward_.AddEntriesFrom(_1, _repeated_Reward_codec);
				break;
			case 26u:
				CityExpDict_.AddEntriesFrom(_1, _map_CityExpDict_codec);
				break;
			case 34u:
				CityCharacterExpDict_.AddEntriesFrom(_1, _map_CityCharacterExpDict_codec);
				break;
			}
		}
	}
}
