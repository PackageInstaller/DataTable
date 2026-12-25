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
	public SurveyDataSectionNtf(SurveyDataSectionNtf p1)
		: this()
	{
		Version_ = p1.Version_;
		CurrentSurveys_ = p1.CurrentSurveys_.Clone();
		FinishedSurveyIds_ = p1.FinishedSurveyIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SurveyDataSectionNtf Clone()
	{
		return new SurveyDataSectionNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as SurveyDataSectionNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(SurveyDataSectionNtf p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Version != p1.Version)
		{
			return false;
		}
		if (!CurrentSurveys_.Equals(p1.CurrentSurveys_))
		{
			return false;
		}
		if (!FinishedSurveyIds_.Equals(p1.FinishedSurveyIds_))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (Version != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteUInt32(Version);
		}
		CurrentSurveys_.WriteTo(p1, _repeated_CurrentSurveys_codec);
		FinishedSurveyIds_.WriteTo(p1, _repeated_FinishedSurveyIds_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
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
	public void MergeFrom(SurveyDataSectionNtf p1)
	{
		if (p1 != null)
		{
			if (p1.Version != 0)
			{
				Version = p1.Version;
			}
			CurrentSurveys_.Add(p1.CurrentSurveys_);
			FinishedSurveyIds_.Add(p1.FinishedSurveyIds_);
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
				Version = p1.ReadUInt32();
				break;
			case 18u:
				CurrentSurveys_.AddEntriesFrom(p1, _repeated_CurrentSurveys_codec);
				break;
			case 24u:
			case 26u:
				FinishedSurveyIds_.AddEntriesFrom(p1, _repeated_FinishedSurveyIds_codec);
				break;
			}
		}
	}
}
