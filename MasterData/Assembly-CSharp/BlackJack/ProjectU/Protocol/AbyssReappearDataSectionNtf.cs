using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class AbyssReappearDataSectionNtf : IMessage<AbyssReappearDataSectionNtf>, IMessage, IEquatable<AbyssReappearDataSectionNtf>, IDeepCloneable<AbyssReappearDataSectionNtf>
{
	private static readonly MessageParser<AbyssReappearDataSectionNtf> _parser = new MessageParser<AbyssReappearDataSectionNtf>(() => new AbyssReappearDataSectionNtf());

	private UnknownFieldSet _unknownFields;

	public const int VersionFieldNumber = 1;

	private uint Version_;

	public const int LevelInfosFieldNumber = 2;

	private static readonly FieldCodec<ProAbyssReappearLevelInfo> _repeated_LevelInfos_codec = FieldCodec.ForMessage(18u, ProAbyssReappearLevelInfo.Parser);

	private readonly RepeatedField<ProAbyssReappearLevelInfo> LevelInfos_ = new RepeatedField<ProAbyssReappearLevelInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<AbyssReappearDataSectionNtf> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GameServerDataSectionProtocolReflection.Descriptor.MessageTypes.get_Item(86);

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
	public RepeatedField<ProAbyssReappearLevelInfo> LevelInfos => LevelInfos_;

	[DebuggerNonUserCode]
	public AbyssReappearDataSectionNtf()
	{
	}

	[DebuggerNonUserCode]
	public AbyssReappearDataSectionNtf(AbyssReappearDataSectionNtf _1)
		: this()
	{
		Version_ = _1.Version_;
		LevelInfos_ = _1.LevelInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public AbyssReappearDataSectionNtf Clone()
	{
		return new AbyssReappearDataSectionNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as AbyssReappearDataSectionNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(AbyssReappearDataSectionNtf _1)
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
		if (!LevelInfos_.Equals(_1.LevelInfos_))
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
		num ^= LevelInfos_.GetHashCode();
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
		LevelInfos_.WriteTo(_1, _repeated_LevelInfos_codec);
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
		num += LevelInfos_.CalculateSize(_repeated_LevelInfos_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(AbyssReappearDataSectionNtf _1)
	{
		if (_1 != null)
		{
			if (_1.Version != 0)
			{
				Version = _1.Version;
			}
			LevelInfos_.Add(_1.LevelInfos_);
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
				LevelInfos_.AddEntriesFrom(_1, _repeated_LevelInfos_codec);
				break;
			}
		}
	}
}
