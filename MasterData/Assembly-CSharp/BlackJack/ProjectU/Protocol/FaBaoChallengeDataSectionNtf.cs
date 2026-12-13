using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class FaBaoChallengeDataSectionNtf : IMessage<FaBaoChallengeDataSectionNtf>, IMessage, IEquatable<FaBaoChallengeDataSectionNtf>, IDeepCloneable<FaBaoChallengeDataSectionNtf>
{
	private static readonly MessageParser<FaBaoChallengeDataSectionNtf> _parser = new MessageParser<FaBaoChallengeDataSectionNtf>(() => new FaBaoChallengeDataSectionNtf());

	private UnknownFieldSet _unknownFields;

	public const int VersionFieldNumber = 1;

	private uint Version_;

	public const int DifficultyInfosFieldNumber = 2;

	private static readonly FieldCodec<ProFaBaoChallengeDifficultyInfo> _repeated_DifficultyInfos_codec = FieldCodec.ForMessage(18u, ProFaBaoChallengeDifficultyInfo.Parser);

	private readonly RepeatedField<ProFaBaoChallengeDifficultyInfo> DifficultyInfos_ = new RepeatedField<ProFaBaoChallengeDifficultyInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<FaBaoChallengeDataSectionNtf> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GameServerDataSectionProtocolReflection.Descriptor.MessageTypes.get_Item(82);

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
	public RepeatedField<ProFaBaoChallengeDifficultyInfo> DifficultyInfos => DifficultyInfos_;

	[DebuggerNonUserCode]
	public FaBaoChallengeDataSectionNtf()
	{
	}

	[DebuggerNonUserCode]
	public FaBaoChallengeDataSectionNtf(FaBaoChallengeDataSectionNtf _1)
		: this()
	{
		Version_ = _1.Version_;
		DifficultyInfos_ = _1.DifficultyInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public FaBaoChallengeDataSectionNtf Clone()
	{
		return new FaBaoChallengeDataSectionNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as FaBaoChallengeDataSectionNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(FaBaoChallengeDataSectionNtf _1)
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
		if (!DifficultyInfos_.Equals(_1.DifficultyInfos_))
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
		num ^= DifficultyInfos_.GetHashCode();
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
		DifficultyInfos_.WriteTo(_1, _repeated_DifficultyInfos_codec);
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
		num += DifficultyInfos_.CalculateSize(_repeated_DifficultyInfos_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(FaBaoChallengeDataSectionNtf _1)
	{
		if (_1 != null)
		{
			if (_1.Version != 0)
			{
				Version = _1.Version;
			}
			DifficultyInfos_.Add(_1.DifficultyInfos_);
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
				DifficultyInfos_.AddEntriesFrom(_1, _repeated_DifficultyInfos_codec);
				break;
			}
		}
	}
}
