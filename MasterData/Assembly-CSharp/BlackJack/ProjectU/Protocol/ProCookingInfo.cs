using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProCookingInfo : IMessage<ProCookingInfo>, IMessage, IEquatable<ProCookingInfo>, IDeepCloneable<ProCookingInfo>
{
	private static readonly MessageParser<ProCookingInfo> _parser = new MessageParser<ProCookingInfo>(() => new ProCookingInfo());

	private UnknownFieldSet _unknownFields;

	public const int FoodInfosFieldNumber = 1;

	private static readonly FieldCodec<ProFoodInfo> _repeated_FoodInfos_codec = FieldCodec.ForMessage(10u, ProFoodInfo.Parser);

	private readonly RepeatedField<ProFoodInfo> FoodInfos_ = new RepeatedField<ProFoodInfo>();

	public const int UnlockFoodIdsFieldNumber = 2;

	private static readonly FieldCodec<int> _repeated_UnlockFoodIds_codec = FieldCodec.ForInt32(18u);

	private readonly RepeatedField<int> UnlockFoodIds_ = new RepeatedField<int>();

	public const int UnlockSeasoningsFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_UnlockSeasonings_codec = FieldCodec.ForInt32(26u);

	private readonly RepeatedField<int> UnlockSeasonings_ = new RepeatedField<int>();

	public const int DailyCookingDeliciousCountFieldNumber = 4;

	private int DailyCookingDeliciousCount_;

	[DebuggerNonUserCode]
	public static MessageParser<ProCookingInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(276);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<ProFoodInfo> FoodInfos => FoodInfos_;

	[DebuggerNonUserCode]
	public RepeatedField<int> UnlockFoodIds => UnlockFoodIds_;

	[DebuggerNonUserCode]
	public RepeatedField<int> UnlockSeasonings => UnlockSeasonings_;

	[DebuggerNonUserCode]
	public int DailyCookingDeliciousCount
	{
		get
		{
			return DailyCookingDeliciousCount_;
		}
		set
		{
			DailyCookingDeliciousCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProCookingInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProCookingInfo(ProCookingInfo _1)
		: this()
	{
		FoodInfos_ = _1.FoodInfos_.Clone();
		UnlockFoodIds_ = _1.UnlockFoodIds_.Clone();
		UnlockSeasonings_ = _1.UnlockSeasonings_.Clone();
		DailyCookingDeliciousCount_ = _1.DailyCookingDeliciousCount_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProCookingInfo Clone()
	{
		return new ProCookingInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProCookingInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProCookingInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (!FoodInfos_.Equals(_1.FoodInfos_))
		{
			return false;
		}
		if (!UnlockFoodIds_.Equals(_1.UnlockFoodIds_))
		{
			return false;
		}
		if (!UnlockSeasonings_.Equals(_1.UnlockSeasonings_))
		{
			return false;
		}
		if (DailyCookingDeliciousCount != _1.DailyCookingDeliciousCount)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= FoodInfos_.GetHashCode();
		num ^= UnlockFoodIds_.GetHashCode();
		num ^= UnlockSeasonings_.GetHashCode();
		if (DailyCookingDeliciousCount != 0)
		{
			num ^= DailyCookingDeliciousCount.GetHashCode();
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
		FoodInfos_.WriteTo(_1, _repeated_FoodInfos_codec);
		UnlockFoodIds_.WriteTo(_1, _repeated_UnlockFoodIds_codec);
		UnlockSeasonings_.WriteTo(_1, _repeated_UnlockSeasonings_codec);
		if (DailyCookingDeliciousCount != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(DailyCookingDeliciousCount);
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
		num += FoodInfos_.CalculateSize(_repeated_FoodInfos_codec);
		num += UnlockFoodIds_.CalculateSize(_repeated_UnlockFoodIds_codec);
		num += UnlockSeasonings_.CalculateSize(_repeated_UnlockSeasonings_codec);
		if (DailyCookingDeliciousCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DailyCookingDeliciousCount);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProCookingInfo _1)
	{
		if (_1 != null)
		{
			FoodInfos_.Add(_1.FoodInfos_);
			UnlockFoodIds_.Add(_1.UnlockFoodIds_);
			UnlockSeasonings_.Add(_1.UnlockSeasonings_);
			if (_1.DailyCookingDeliciousCount != 0)
			{
				DailyCookingDeliciousCount = _1.DailyCookingDeliciousCount;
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
			case 10u:
				FoodInfos_.AddEntriesFrom(_1, _repeated_FoodInfos_codec);
				break;
			case 16u:
			case 18u:
				UnlockFoodIds_.AddEntriesFrom(_1, _repeated_UnlockFoodIds_codec);
				break;
			case 24u:
			case 26u:
				UnlockSeasonings_.AddEntriesFrom(_1, _repeated_UnlockSeasonings_codec);
				break;
			case 32u:
				DailyCookingDeliciousCount = _1.ReadInt32();
				break;
			}
		}
	}
}
