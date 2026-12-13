using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class CliqueManualDataSectionNtf : IMessage<CliqueManualDataSectionNtf>, IMessage, IEquatable<CliqueManualDataSectionNtf>, IDeepCloneable<CliqueManualDataSectionNtf>
{
	private static readonly MessageParser<CliqueManualDataSectionNtf> _parser = new MessageParser<CliqueManualDataSectionNtf>(() => new CliqueManualDataSectionNtf());

	private UnknownFieldSet _unknownFields;

	public const int VersionFieldNumber = 1;

	private int Version_;

	public const int UnlockMnaualIdsFieldNumber = 2;

	private static readonly FieldCodec<int> _repeated_UnlockMnaualIds_codec = FieldCodec.ForInt32(18u);

	private readonly RepeatedField<int> UnlockMnaualIds_ = new RepeatedField<int>();

	public const int UnlockCharacterIdsFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_UnlockCharacterIds_codec = FieldCodec.ForInt32(26u);

	private readonly RepeatedField<int> UnlockCharacterIds_ = new RepeatedField<int>();

	public const int UnlockMissionInfosFieldNumber = 4;

	private static readonly FieldCodec<ProCliqueMissionInfo> _repeated_UnlockMissionInfos_codec = FieldCodec.ForMessage(34u, ProCliqueMissionInfo.Parser);

	private readonly RepeatedField<ProCliqueMissionInfo> UnlockMissionInfos_ = new RepeatedField<ProCliqueMissionInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<CliqueManualDataSectionNtf> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GameServerDataSectionProtocolReflection.Descriptor.MessageTypes.get_Item(25);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Version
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
	public RepeatedField<int> UnlockMnaualIds => UnlockMnaualIds_;

	[DebuggerNonUserCode]
	public RepeatedField<int> UnlockCharacterIds => UnlockCharacterIds_;

	[DebuggerNonUserCode]
	public RepeatedField<ProCliqueMissionInfo> UnlockMissionInfos => UnlockMissionInfos_;

	[DebuggerNonUserCode]
	public CliqueManualDataSectionNtf()
	{
	}

	[DebuggerNonUserCode]
	public CliqueManualDataSectionNtf(CliqueManualDataSectionNtf _1)
		: this()
	{
		Version_ = _1.Version_;
		UnlockMnaualIds_ = _1.UnlockMnaualIds_.Clone();
		UnlockCharacterIds_ = _1.UnlockCharacterIds_.Clone();
		UnlockMissionInfos_ = _1.UnlockMissionInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public CliqueManualDataSectionNtf Clone()
	{
		return new CliqueManualDataSectionNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as CliqueManualDataSectionNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(CliqueManualDataSectionNtf _1)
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
		if (!UnlockMnaualIds_.Equals(_1.UnlockMnaualIds_))
		{
			return false;
		}
		if (!UnlockCharacterIds_.Equals(_1.UnlockCharacterIds_))
		{
			return false;
		}
		if (!UnlockMissionInfos_.Equals(_1.UnlockMissionInfos_))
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
		num ^= UnlockMnaualIds_.GetHashCode();
		num ^= UnlockCharacterIds_.GetHashCode();
		num ^= UnlockMissionInfos_.GetHashCode();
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
			_1.WriteInt32(Version);
		}
		UnlockMnaualIds_.WriteTo(_1, _repeated_UnlockMnaualIds_codec);
		UnlockCharacterIds_.WriteTo(_1, _repeated_UnlockCharacterIds_codec);
		UnlockMissionInfos_.WriteTo(_1, _repeated_UnlockMissionInfos_codec);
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
			num += 1 + CodedOutputStream.ComputeInt32Size(Version);
		}
		num += UnlockMnaualIds_.CalculateSize(_repeated_UnlockMnaualIds_codec);
		num += UnlockCharacterIds_.CalculateSize(_repeated_UnlockCharacterIds_codec);
		num += UnlockMissionInfos_.CalculateSize(_repeated_UnlockMissionInfos_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CliqueManualDataSectionNtf _1)
	{
		if (_1 != null)
		{
			if (_1.Version != 0)
			{
				Version = _1.Version;
			}
			UnlockMnaualIds_.Add(_1.UnlockMnaualIds_);
			UnlockCharacterIds_.Add(_1.UnlockCharacterIds_);
			UnlockMissionInfos_.Add(_1.UnlockMissionInfos_);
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
				Version = _1.ReadInt32();
				break;
			case 16u:
			case 18u:
				UnlockMnaualIds_.AddEntriesFrom(_1, _repeated_UnlockMnaualIds_codec);
				break;
			case 24u:
			case 26u:
				UnlockCharacterIds_.AddEntriesFrom(_1, _repeated_UnlockCharacterIds_codec);
				break;
			case 34u:
				UnlockMissionInfos_.AddEntriesFrom(_1, _repeated_UnlockMissionInfos_codec);
				break;
			}
		}
	}
}
