using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class SurveyDataSectionNtf : IMessage<SurveyDataSectionNtf>, IMessage, IEquatable<SurveyDataSectionNtf>, IDeepCloneable<SurveyDataSectionNtf>
{
	private static readonly MessageParser<SurveyDataSectionNtf> _parser = new MessageParser<SurveyDataSectionNtf>(() => new SurveyDataSectionNtf());

	private UnknownFieldSet _unknownFields;

	public const int VersionFieldNumber = 1;

	private uint Version_;

	public const int CurrentSurveysFieldNumber = 2;

	private static readonly FieldCodec<ProSurvey> _repeated_CurrentSurveys_codec = FieldCodec.ForMessage(18u, ProSurvey.Parser);

	private readonly RepeatedField<ProSurvey> CurrentSurveys_ = new RepeatedField<ProSurvey>();

	public const int FinishedSurveyIdsFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_FinishedSurveyIds_codec = FieldCodec.ForInt32(26u);

	private readonly RepeatedField<int> FinishedSurveyIds_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	public static MessageParser<SurveyDataSectionNtf> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GameServerDataSectionProtocolReflection.Descriptor.MessageTypes.get_Item(20);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public uint Version
	{
		get
		{
			return Version_;
		}
		set
		{
			Version_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProSurvey> CurrentSurveys => CurrentSurveys_;

	[DebuggerNonUserCode]
	public RepeatedField<int> FinishedSurveyIds => FinishedSurveyIds_;

	[DebuggerNonUserCode]
	public SurveyDataSectionNtf()
	{
	}

	[DebuggerNonUserCode]
	public SurveyDataSectionNtf(SurveyDataSectionNtf _1)
		: this()
	{
		Version_ = _1.Version_;
		CurrentSurveys_ = _1.CurrentSurveys_.Clone();
		FinishedSurveyIds_ = _1.FinishedSurveyIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SurveyDataSectionNtf Clone()
	{
		return new SurveyDataSectionNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as SurveyDataSectionNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(SurveyDataSectionNtf _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Version != _1.Version)
		{
			return false;
		}
		if (!CurrentSurveys_.Equals(_1.CurrentSurveys_))
		{
			return false;
		}
		if (!FinishedSurveyIds_.Equals(_1.FinishedSurveyIds_))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Version != 0)
		{
			num ^= Version.GetHashCode();
		}
		num ^= CurrentSurveys_.GetHashCode();
		num ^= FinishedSurveyIds_.GetHashCode();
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
		if (Version != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteUInt32(Version);
		}
		CurrentSurveys_.WriteTo(_1, _repeated_CurrentSurveys_codec);
		FinishedSurveyIds_.WriteTo(_1, _repeated_FinishedSurveyIds_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (Version != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(Version);
		}
		num += CurrentSurveys_.CalculateSize(_repeated_CurrentSurveys_codec);
		num += FinishedSurveyIds_.CalculateSize(_repeated_FinishedSurveyIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SurveyDataSectionNtf _1)
	{
		if (_1 != null)
		{
			if (_1.Version != 0)
			{
				Version = _1.Version;
			}
			CurrentSurveys_.Add(_1.CurrentSurveys_);
			FinishedSurveyIds_.Add(_1.FinishedSurveyIds_);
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
				Version = _1.ReadUInt32();
				break;
			case 18u:
				CurrentSurveys_.AddEntriesFrom(_1, _repeated_CurrentSurveys_codec);
				break;
			case 24u:
			case 26u:
				FinishedSurveyIds_.AddEntriesFrom(_1, _repeated_FinishedSurveyIds_codec);
				break;
			}
		}
	}
}
