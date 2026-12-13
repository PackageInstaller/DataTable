using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class HomeTravelGmTestResultNtf : IMessage<HomeTravelGmTestResultNtf>, IMessage, IEquatable<HomeTravelGmTestResultNtf>, IDeepCloneable<HomeTravelGmTestResultNtf>
{
	private static readonly MessageParser<HomeTravelGmTestResultNtf> _parser = new MessageParser<HomeTravelGmTestResultNtf>(() => new HomeTravelGmTestResultNtf());

	private UnknownFieldSet _unknownFields;

	public const int CityIdFieldNumber = 1;

	private int CityId_;

	public const int CharactersFieldNumber = 2;

	private static readonly FieldCodec<int> _repeated_Characters_codec = FieldCodec.ForInt32(18u);

	private readonly RepeatedField<int> Characters_ = new RepeatedField<int>();

	public const int TimesFieldNumber = 3;

	private int Times_;

	public const int EventInfosFieldNumber = 4;

	private static readonly FieldCodec<ProHomeTravelGmEventResultInfo> _repeated_EventInfos_codec = FieldCodec.ForMessage(34u, ProHomeTravelGmEventResultInfo.Parser);

	private readonly RepeatedField<ProHomeTravelGmEventResultInfo> EventInfos_ = new RepeatedField<ProHomeTravelGmEventResultInfo>();

	public const int NeedDetailInfoFieldNumber = 5;

	private bool NeedDetailInfo_;

	public const int TravelInfosFieldNumber = 6;

	private static readonly FieldCodec<ProHomeTravelInfo> _repeated_TravelInfos_codec = FieldCodec.ForMessage(50u, ProHomeTravelInfo.Parser);

	private readonly RepeatedField<ProHomeTravelInfo> TravelInfos_ = new RepeatedField<ProHomeTravelInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<HomeTravelGmTestResultNtf> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => HomeReflection.Descriptor.MessageTypes.get_Item(53);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int CityId
	{
		get
		{
			return CityId_;
		}
		set
		{
			CityId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> Characters => Characters_;

	[DebuggerNonUserCode]
	public int Times
	{
		get
		{
			return Times_;
		}
		set
		{
			Times_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProHomeTravelGmEventResultInfo> EventInfos => EventInfos_;

	[DebuggerNonUserCode]
	public bool NeedDetailInfo
	{
		get
		{
			return NeedDetailInfo_;
		}
		set
		{
			NeedDetailInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProHomeTravelInfo> TravelInfos => TravelInfos_;

	[DebuggerNonUserCode]
	public HomeTravelGmTestResultNtf()
	{
	}

	[DebuggerNonUserCode]
	public HomeTravelGmTestResultNtf(HomeTravelGmTestResultNtf _1)
		: this()
	{
		CityId_ = _1.CityId_;
		Characters_ = _1.Characters_.Clone();
		Times_ = _1.Times_;
		EventInfos_ = _1.EventInfos_.Clone();
		NeedDetailInfo_ = _1.NeedDetailInfo_;
		TravelInfos_ = _1.TravelInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public HomeTravelGmTestResultNtf Clone()
	{
		return new HomeTravelGmTestResultNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as HomeTravelGmTestResultNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(HomeTravelGmTestResultNtf _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (CityId != _1.CityId)
		{
			return false;
		}
		if (!Characters_.Equals(_1.Characters_))
		{
			return false;
		}
		if (Times != _1.Times)
		{
			return false;
		}
		if (!EventInfos_.Equals(_1.EventInfos_))
		{
			return false;
		}
		if (NeedDetailInfo != _1.NeedDetailInfo)
		{
			return false;
		}
		if (!TravelInfos_.Equals(_1.TravelInfos_))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (CityId != 0)
		{
			num ^= CityId.GetHashCode();
		}
		num ^= Characters_.GetHashCode();
		if (Times != 0)
		{
			num ^= Times.GetHashCode();
		}
		num ^= EventInfos_.GetHashCode();
		if (NeedDetailInfo)
		{
			num ^= NeedDetailInfo.GetHashCode();
		}
		num ^= TravelInfos_.GetHashCode();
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
		if (CityId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(CityId);
		}
		Characters_.WriteTo(_1, _repeated_Characters_codec);
		if (Times != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(Times);
		}
		EventInfos_.WriteTo(_1, _repeated_EventInfos_codec);
		if (NeedDetailInfo)
		{
			_1.WriteRawTag(40);
			_1.WriteBool(NeedDetailInfo);
		}
		TravelInfos_.WriteTo(_1, _repeated_TravelInfos_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (CityId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CityId);
		}
		num += Characters_.CalculateSize(_repeated_Characters_codec);
		if (Times != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Times);
		}
		num += EventInfos_.CalculateSize(_repeated_EventInfos_codec);
		if (NeedDetailInfo)
		{
			num += 2;
		}
		num += TravelInfos_.CalculateSize(_repeated_TravelInfos_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(HomeTravelGmTestResultNtf _1)
	{
		if (_1 != null)
		{
			if (_1.CityId != 0)
			{
				CityId = _1.CityId;
			}
			Characters_.Add(_1.Characters_);
			if (_1.Times != 0)
			{
				Times = _1.Times;
			}
			EventInfos_.Add(_1.EventInfos_);
			if (_1.NeedDetailInfo)
			{
				NeedDetailInfo = _1.NeedDetailInfo;
			}
			TravelInfos_.Add(_1.TravelInfos_);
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
				CityId = _1.ReadInt32();
				break;
			case 16u:
			case 18u:
				Characters_.AddEntriesFrom(_1, _repeated_Characters_codec);
				break;
			case 24u:
				Times = _1.ReadInt32();
				break;
			case 34u:
				EventInfos_.AddEntriesFrom(_1, _repeated_EventInfos_codec);
				break;
			case 40u:
				NeedDetailInfo = _1.ReadBool();
				break;
			case 50u:
				TravelInfos_.AddEntriesFrom(_1, _repeated_TravelInfos_codec);
				break;
			}
		}
	}
}
