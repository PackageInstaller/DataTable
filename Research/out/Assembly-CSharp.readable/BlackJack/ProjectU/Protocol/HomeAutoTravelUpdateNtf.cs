using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class HomeAutoTravelUpdateNtf : IMessage<HomeAutoTravelUpdateNtf>, IMessage, IEquatable<HomeAutoTravelUpdateNtf>, IDeepCloneable<HomeAutoTravelUpdateNtf>
{
	private static readonly MessageParser<HomeAutoTravelUpdateNtf> _parser = new MessageParser<HomeAutoTravelUpdateNtf>(() => new HomeAutoTravelUpdateNtf());

	private UnknownFieldSet _unknownFields;

	public const int TravelInfosFieldNumber = 1;

	private static readonly FieldCodec<ProHomeTravelInfo> _repeated_TravelInfos_codec = FieldCodec.ForMessage(10u, ProHomeTravelInfo.Parser);

	private readonly RepeatedField<ProHomeTravelInfo> TravelInfos_ = new RepeatedField<ProHomeTravelInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<HomeAutoTravelUpdateNtf> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => HomeReflection.Descriptor.MessageTypes.get_Item(78);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<ProHomeTravelInfo> TravelInfos => TravelInfos_;

	[DebuggerNonUserCode]
	public HomeAutoTravelUpdateNtf()
	{
	}

	[DebuggerNonUserCode]
	public HomeAutoTravelUpdateNtf(HomeAutoTravelUpdateNtf p1)
		: this()
	{
		TravelInfos_ = p1.TravelInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public HomeAutoTravelUpdateNtf Clone()
	{
		return new HomeAutoTravelUpdateNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as HomeAutoTravelUpdateNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(HomeAutoTravelUpdateNtf p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (!TravelInfos_.Equals(p1.TravelInfos_))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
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
	public void WriteTo(CodedOutputStream p1)
	{
		TravelInfos_.WriteTo(p1, _repeated_TravelInfos_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += TravelInfos_.CalculateSize(_repeated_TravelInfos_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(HomeAutoTravelUpdateNtf p1)
	{
		if (p1 != null)
		{
			TravelInfos_.Add(p1.TravelInfos_);
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream p1)
	{
		uint num;
		while ((num = p1.ReadTag()) != 0)
		{
			if (num != 10)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, p1);
			}
			else
			{
				TravelInfos_.AddEntriesFrom(p1, _repeated_TravelInfos_codec);
			}
		}
	}
}
