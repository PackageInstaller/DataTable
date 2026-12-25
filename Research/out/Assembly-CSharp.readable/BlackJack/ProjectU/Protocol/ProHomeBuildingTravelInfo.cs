using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProHomeBuildingTravelInfo : IMessage<ProHomeBuildingTravelInfo>, IMessage, IEquatable<ProHomeBuildingTravelInfo>, IDeepCloneable<ProHomeBuildingTravelInfo>
{
	private static readonly MessageParser<ProHomeBuildingTravelInfo> _parser = new MessageParser<ProHomeBuildingTravelInfo>(() => new ProHomeBuildingTravelInfo());

	private UnknownFieldSet _unknownFields;

	public const int TravelsFieldNumber = 1;

	private static readonly FieldCodec<ProHomeTravelInfo> _repeated_Travels_codec = FieldCodec.ForMessage(10u, ProHomeTravelInfo.Parser);

	private readonly RepeatedField<ProHomeTravelInfo> Travels_ = new RepeatedField<ProHomeTravelInfo>();

	public const int CharactersFieldNumber = 2;

	private static readonly FieldCodec<ProHomeTravelCharacterInfo> _repeated_Characters_codec = FieldCodec.ForMessage(18u, ProHomeTravelCharacterInfo.Parser);

	private readonly RepeatedField<ProHomeTravelCharacterInfo> Characters_ = new RepeatedField<ProHomeTravelCharacterInfo>();

	public const int CitysFieldNumber = 3;

	private static readonly FieldCodec<ProHomeTravelCityInfo> _repeated_Citys_codec = FieldCodec.ForMessage(26u, ProHomeTravelCityInfo.Parser);

	private readonly RepeatedField<ProHomeTravelCityInfo> Citys_ = new RepeatedField<ProHomeTravelCityInfo>();

	public const int NotesFieldNumber = 4;

	private static readonly FieldCodec<ProHomeTravelNoteInfo> _repeated_Notes_codec = FieldCodec.ForMessage(34u, ProHomeTravelNoteInfo.Parser);

	private readonly RepeatedField<ProHomeTravelNoteInfo> Notes_ = new RepeatedField<ProHomeTravelNoteInfo>();

	public const int AchievementInfosFieldNumber = 5;

	private static readonly FieldCodec<ProHomeTravelNoteAchievementInfo> _repeated_AchievementInfos_codec = FieldCodec.ForMessage(42u, ProHomeTravelNoteAchievementInfo.Parser);

	private readonly RepeatedField<ProHomeTravelNoteAchievementInfo> AchievementInfos_ = new RepeatedField<ProHomeTravelNoteAchievementInfo>();

	public const int TravelHistorysFieldNumber = 6;

	private static readonly FieldCodec<ProHomeTravelHistoryInfo> _repeated_TravelHistorys_codec = FieldCodec.ForMessage(50u, ProHomeTravelHistoryInfo.Parser);

	private readonly RepeatedField<ProHomeTravelHistoryInfo> TravelHistorys_ = new RepeatedField<ProHomeTravelHistoryInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<ProHomeBuildingTravelInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(284);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<ProHomeTravelInfo> Travels => Travels_;

	[DebuggerNonUserCode]
	public RepeatedField<ProHomeTravelCharacterInfo> Characters => Characters_;

	[DebuggerNonUserCode]
	public RepeatedField<ProHomeTravelCityInfo> Citys => Citys_;

	[DebuggerNonUserCode]
	public RepeatedField<ProHomeTravelNoteInfo> Notes => Notes_;

	[DebuggerNonUserCode]
	public RepeatedField<ProHomeTravelNoteAchievementInfo> AchievementInfos => AchievementInfos_;

	[DebuggerNonUserCode]
	public RepeatedField<ProHomeTravelHistoryInfo> TravelHistorys => TravelHistorys_;

	[DebuggerNonUserCode]
	public ProHomeBuildingTravelInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProHomeBuildingTravelInfo(ProHomeBuildingTravelInfo p1)
		: this()
	{
		Travels_ = p1.Travels_.Clone();
		Characters_ = p1.Characters_.Clone();
		Citys_ = p1.Citys_.Clone();
		Notes_ = p1.Notes_.Clone();
		AchievementInfos_ = p1.AchievementInfos_.Clone();
		TravelHistorys_ = p1.TravelHistorys_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProHomeBuildingTravelInfo Clone()
	{
		return new ProHomeBuildingTravelInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProHomeBuildingTravelInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProHomeBuildingTravelInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (!Travels_.Equals(p1.Travels_))
		{
			return false;
		}
		if (!Characters_.Equals(p1.Characters_))
		{
			return false;
		}
		if (!Citys_.Equals(p1.Citys_))
		{
			return false;
		}
		if (!Notes_.Equals(p1.Notes_))
		{
			return false;
		}
		if (!AchievementInfos_.Equals(p1.AchievementInfos_))
		{
			return false;
		}
		if (!TravelHistorys_.Equals(p1.TravelHistorys_))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= Travels_.GetHashCode();
		num ^= Characters_.GetHashCode();
		num ^= Citys_.GetHashCode();
		num ^= Notes_.GetHashCode();
		num ^= AchievementInfos_.GetHashCode();
		num ^= TravelHistorys_.GetHashCode();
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
		Travels_.WriteTo(p1, _repeated_Travels_codec);
		Characters_.WriteTo(p1, _repeated_Characters_codec);
		Citys_.WriteTo(p1, _repeated_Citys_codec);
		Notes_.WriteTo(p1, _repeated_Notes_codec);
		AchievementInfos_.WriteTo(p1, _repeated_AchievementInfos_codec);
		TravelHistorys_.WriteTo(p1, _repeated_TravelHistorys_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += Travels_.CalculateSize(_repeated_Travels_codec);
		num += Characters_.CalculateSize(_repeated_Characters_codec);
		num += Citys_.CalculateSize(_repeated_Citys_codec);
		num += Notes_.CalculateSize(_repeated_Notes_codec);
		num += AchievementInfos_.CalculateSize(_repeated_AchievementInfos_codec);
		num += TravelHistorys_.CalculateSize(_repeated_TravelHistorys_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProHomeBuildingTravelInfo p1)
	{
		if (p1 != null)
		{
			Travels_.Add(p1.Travels_);
			Characters_.Add(p1.Characters_);
			Citys_.Add(p1.Citys_);
			Notes_.Add(p1.Notes_);
			AchievementInfos_.Add(p1.AchievementInfos_);
			TravelHistorys_.Add(p1.TravelHistorys_);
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
				Travels_.AddEntriesFrom(p1, _repeated_Travels_codec);
				break;
			case 18u:
				Characters_.AddEntriesFrom(p1, _repeated_Characters_codec);
				break;
			case 26u:
				Citys_.AddEntriesFrom(p1, _repeated_Citys_codec);
				break;
			case 34u:
				Notes_.AddEntriesFrom(p1, _repeated_Notes_codec);
				break;
			case 42u:
				AchievementInfos_.AddEntriesFrom(p1, _repeated_AchievementInfos_codec);
				break;
			case 50u:
				TravelHistorys_.AddEntriesFrom(p1, _repeated_TravelHistorys_codec);
				break;
			}
		}
	}
}
