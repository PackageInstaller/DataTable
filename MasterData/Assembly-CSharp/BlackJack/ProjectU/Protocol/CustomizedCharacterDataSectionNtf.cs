using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class CustomizedCharacterDataSectionNtf : IMessage<CustomizedCharacterDataSectionNtf>, IMessage, IEquatable<CustomizedCharacterDataSectionNtf>, IDeepCloneable<CustomizedCharacterDataSectionNtf>
{
	private static readonly MessageParser<CustomizedCharacterDataSectionNtf> _parser = new MessageParser<CustomizedCharacterDataSectionNtf>(() => new CustomizedCharacterDataSectionNtf());

	private UnknownFieldSet _unknownFields;

	public const int VersionFieldNumber = 1;

	private uint Version_;

	public const int PVPCharListFieldNumber = 2;

	private static readonly FieldCodec<ProCustomizedCharacterInfo> _repeated_PVPCharList_codec = FieldCodec.ForMessage(18u, ProCustomizedCharacterInfo.Parser);

	private readonly RepeatedField<ProCustomizedCharacterInfo> PVPCharList_ = new RepeatedField<ProCustomizedCharacterInfo>();

	public const int PVPCharInitedFieldNumber = 3;

	private bool PVPCharInited_;

	[DebuggerNonUserCode]
	public static MessageParser<CustomizedCharacterDataSectionNtf> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GameServerDataSectionProtocolReflection.Descriptor.MessageTypes.get_Item(68);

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
	public RepeatedField<ProCustomizedCharacterInfo> PVPCharList => PVPCharList_;

	[DebuggerNonUserCode]
	public bool PVPCharInited
	{
		get
		{
			return PVPCharInited_;
		}
		set
		{
			PVPCharInited_ = value;
		}
	}

	[DebuggerNonUserCode]
	public CustomizedCharacterDataSectionNtf()
	{
	}

	[DebuggerNonUserCode]
	public CustomizedCharacterDataSectionNtf(CustomizedCharacterDataSectionNtf _1)
		: this()
	{
		Version_ = _1.Version_;
		PVPCharList_ = _1.PVPCharList_.Clone();
		PVPCharInited_ = _1.PVPCharInited_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public CustomizedCharacterDataSectionNtf Clone()
	{
		return new CustomizedCharacterDataSectionNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as CustomizedCharacterDataSectionNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(CustomizedCharacterDataSectionNtf _1)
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
		if (!PVPCharList_.Equals(_1.PVPCharList_))
		{
			return false;
		}
		if (PVPCharInited != _1.PVPCharInited)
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
		num ^= PVPCharList_.GetHashCode();
		if (PVPCharInited)
		{
			num ^= PVPCharInited.GetHashCode();
		}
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
		PVPCharList_.WriteTo(_1, _repeated_PVPCharList_codec);
		if (PVPCharInited)
		{
			_1.WriteRawTag(24);
			_1.WriteBool(PVPCharInited);
		}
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
		num += PVPCharList_.CalculateSize(_repeated_PVPCharList_codec);
		if (PVPCharInited)
		{
			num += 2;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CustomizedCharacterDataSectionNtf _1)
	{
		if (_1 != null)
		{
			if (_1.Version != 0)
			{
				Version = _1.Version;
			}
			PVPCharList_.Add(_1.PVPCharList_);
			if (_1.PVPCharInited)
			{
				PVPCharInited = _1.PVPCharInited;
			}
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
				PVPCharList_.AddEntriesFrom(_1, _repeated_PVPCharList_codec);
				break;
			case 24u:
				PVPCharInited = _1.ReadBool();
				break;
			}
		}
	}
}
