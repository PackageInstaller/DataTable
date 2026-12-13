using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class SecretsDailyCopyDataSectionNtf : IMessage<SecretsDailyCopyDataSectionNtf>, IMessage, IEquatable<SecretsDailyCopyDataSectionNtf>, IDeepCloneable<SecretsDailyCopyDataSectionNtf>
{
	private static readonly MessageParser<SecretsDailyCopyDataSectionNtf> _parser = new MessageParser<SecretsDailyCopyDataSectionNtf>(() => new SecretsDailyCopyDataSectionNtf());

	private UnknownFieldSet _unknownFields;

	public const int VersionFieldNumber = 1;

	private uint Version_;

	public const int DailySweepTimesFieldNumber = 2;

	private int DailySweepTimes_;

	public const int CopyInfosFieldNumber = 3;

	private static readonly FieldCodec<ProSecretsDailyCopyInfo> _repeated_CopyInfos_codec = FieldCodec.ForMessage(26u, ProSecretsDailyCopyInfo.Parser);

	private readonly RepeatedField<ProSecretsDailyCopyInfo> CopyInfos_ = new RepeatedField<ProSecretsDailyCopyInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<SecretsDailyCopyDataSectionNtf> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GameServerDataSectionProtocolReflection.Descriptor.MessageTypes.get_Item(18);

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
	public int DailySweepTimes
	{
		get
		{
			return DailySweepTimes_;
		}
		set
		{
			DailySweepTimes_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProSecretsDailyCopyInfo> CopyInfos => CopyInfos_;

	[DebuggerNonUserCode]
	public SecretsDailyCopyDataSectionNtf()
	{
	}

	[DebuggerNonUserCode]
	public SecretsDailyCopyDataSectionNtf(SecretsDailyCopyDataSectionNtf _1)
		: this()
	{
		Version_ = _1.Version_;
		DailySweepTimes_ = _1.DailySweepTimes_;
		CopyInfos_ = _1.CopyInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SecretsDailyCopyDataSectionNtf Clone()
	{
		return new SecretsDailyCopyDataSectionNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as SecretsDailyCopyDataSectionNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(SecretsDailyCopyDataSectionNtf _1)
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
		if (DailySweepTimes != _1.DailySweepTimes)
		{
			return false;
		}
		if (!CopyInfos_.Equals(_1.CopyInfos_))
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
		if (DailySweepTimes != 0)
		{
			num ^= DailySweepTimes.GetHashCode();
		}
		num ^= CopyInfos_.GetHashCode();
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
		if (DailySweepTimes != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(DailySweepTimes);
		}
		CopyInfos_.WriteTo(_1, _repeated_CopyInfos_codec);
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
		if (DailySweepTimes != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DailySweepTimes);
		}
		num += CopyInfos_.CalculateSize(_repeated_CopyInfos_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SecretsDailyCopyDataSectionNtf _1)
	{
		if (_1 != null)
		{
			if (_1.Version != 0)
			{
				Version = _1.Version;
			}
			if (_1.DailySweepTimes != 0)
			{
				DailySweepTimes = _1.DailySweepTimes;
			}
			CopyInfos_.Add(_1.CopyInfos_);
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
			case 16u:
				DailySweepTimes = _1.ReadInt32();
				break;
			case 26u:
				CopyInfos_.AddEntriesFrom(_1, _repeated_CopyInfos_codec);
				break;
			}
		}
	}
}
