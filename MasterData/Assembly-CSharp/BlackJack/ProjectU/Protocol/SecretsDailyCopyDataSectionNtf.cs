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
	public SecretsDailyCopyDataSectionNtf(SecretsDailyCopyDataSectionNtf p1)
		: this()
	{
		Version_ = p1.Version_;
		DailySweepTimes_ = p1.DailySweepTimes_;
		CopyInfos_ = p1.CopyInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SecretsDailyCopyDataSectionNtf Clone()
	{
		return new SecretsDailyCopyDataSectionNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as SecretsDailyCopyDataSectionNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(SecretsDailyCopyDataSectionNtf p1)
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
		if (DailySweepTimes != p1.DailySweepTimes)
		{
			return false;
		}
		if (!CopyInfos_.Equals(p1.CopyInfos_))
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (Version != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteUInt32(Version);
		}
		if (DailySweepTimes != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(DailySweepTimes);
		}
		CopyInfos_.WriteTo(p1, _repeated_CopyInfos_codec);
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
	public void MergeFrom(SecretsDailyCopyDataSectionNtf p1)
	{
		if (p1 != null)
		{
			if (p1.Version != 0)
			{
				Version = p1.Version;
			}
			if (p1.DailySweepTimes != 0)
			{
				DailySweepTimes = p1.DailySweepTimes;
			}
			CopyInfos_.Add(p1.CopyInfos_);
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
			case 16u:
				DailySweepTimes = p1.ReadInt32();
				break;
			case 26u:
				CopyInfos_.AddEntriesFrom(p1, _repeated_CopyInfos_codec);
				break;
			}
		}
	}
}
