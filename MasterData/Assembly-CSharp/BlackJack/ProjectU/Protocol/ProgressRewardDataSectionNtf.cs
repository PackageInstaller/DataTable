using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProgressRewardDataSectionNtf : IMessage<ProgressRewardDataSectionNtf>, IMessage, IEquatable<ProgressRewardDataSectionNtf>, IDeepCloneable<ProgressRewardDataSectionNtf>
{
	private static readonly MessageParser<ProgressRewardDataSectionNtf> _parser = new MessageParser<ProgressRewardDataSectionNtf>(() => new ProgressRewardDataSectionNtf());

	private UnknownFieldSet _unknownFields;

	public const int VersionFieldNumber = 1;

	private uint Version_;

	public const int ProgressRewardInfosFieldNumber = 2;

	private static readonly FieldCodec<ProProgressRewardInfo> _repeated_ProgressRewardInfos_codec = FieldCodec.ForMessage(18u, ProProgressRewardInfo.Parser);

	private readonly RepeatedField<ProProgressRewardInfo> ProgressRewardInfos_ = new RepeatedField<ProProgressRewardInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<ProgressRewardDataSectionNtf> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GameServerDataSectionProtocolReflection.Descriptor.MessageTypes.get_Item(67);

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
	public RepeatedField<ProProgressRewardInfo> ProgressRewardInfos => ProgressRewardInfos_;

	[DebuggerNonUserCode]
	public ProgressRewardDataSectionNtf()
	{
	}

	[DebuggerNonUserCode]
	public ProgressRewardDataSectionNtf(ProgressRewardDataSectionNtf _1)
		: this()
	{
		Version_ = _1.Version_;
		ProgressRewardInfos_ = _1.ProgressRewardInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProgressRewardDataSectionNtf Clone()
	{
		return new ProgressRewardDataSectionNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProgressRewardDataSectionNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProgressRewardDataSectionNtf _1)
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
		if (!ProgressRewardInfos_.Equals(_1.ProgressRewardInfos_))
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
		num ^= ProgressRewardInfos_.GetHashCode();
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
		ProgressRewardInfos_.WriteTo(_1, _repeated_ProgressRewardInfos_codec);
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
		num += ProgressRewardInfos_.CalculateSize(_repeated_ProgressRewardInfos_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProgressRewardDataSectionNtf _1)
	{
		if (_1 != null)
		{
			if (_1.Version != 0)
			{
				Version = _1.Version;
			}
			ProgressRewardInfos_.Add(_1.ProgressRewardInfos_);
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
				ProgressRewardInfos_.AddEntriesFrom(_1, _repeated_ProgressRewardInfos_codec);
				break;
			}
		}
	}
}
