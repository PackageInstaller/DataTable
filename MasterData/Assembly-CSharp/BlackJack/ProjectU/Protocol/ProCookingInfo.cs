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
	public ProCookingInfo(ProCookingInfo p1)
		: this()
	{
		FoodInfos_ = p1.FoodInfos_.Clone();
		UnlockFoodIds_ = p1.UnlockFoodIds_.Clone();
		UnlockSeasonings_ = p1.UnlockSeasonings_.Clone();
		DailyCookingDeliciousCount_ = p1.DailyCookingDeliciousCount_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProCookingInfo Clone()
	{
		return new ProCookingInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProCookingInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProCookingInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (!FoodInfos_.Equals(p1.FoodInfos_))
		{
			return false;
		}
		if (!UnlockFoodIds_.Equals(p1.UnlockFoodIds_))
		{
			return false;
		}
		if (!UnlockSeasonings_.Equals(p1.UnlockSeasonings_))
		{
			return false;
		}
		if (DailyCookingDeliciousCount != p1.DailyCookingDeliciousCount)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		FoodInfos_.WriteTo(p1, _repeated_FoodInfos_codec);
		UnlockFoodIds_.WriteTo(p1, _repeated_UnlockFoodIds_codec);
		UnlockSeasonings_.WriteTo(p1, _repeated_UnlockSeasonings_codec);
		if (DailyCookingDeliciousCount != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(DailyCookingDeliciousCount);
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
	public void MergeFrom(ProCookingInfo p1)
	{
		if (p1 != null)
		{
			FoodInfos_.Add(p1.FoodInfos_);
			UnlockFoodIds_.Add(p1.UnlockFoodIds_);
			UnlockSeasonings_.Add(p1.UnlockSeasonings_);
			if (p1.DailyCookingDeliciousCount != 0)
			{
				DailyCookingDeliciousCount = p1.DailyCookingDeliciousCount;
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
			case 10u:
				FoodInfos_.AddEntriesFrom(p1, _repeated_FoodInfos_codec);
				break;
			case 16u:
			case 18u:
				UnlockFoodIds_.AddEntriesFrom(p1, _repeated_UnlockFoodIds_codec);
				break;
			case 24u:
			case 26u:
				UnlockSeasonings_.AddEntriesFrom(p1, _repeated_UnlockSeasonings_codec);
				break;
			case 32u:
				DailyCookingDeliciousCount = p1.ReadInt32();
				break;
			}
		}
	}
}
