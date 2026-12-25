using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class PreviewLevelDataSectionNtf : IMessage<PreviewLevelDataSectionNtf>, IMessage, IEquatable<PreviewLevelDataSectionNtf>, IDeepCloneable<PreviewLevelDataSectionNtf>
{
	private static readonly MessageParser<PreviewLevelDataSectionNtf> _parser = new MessageParser<PreviewLevelDataSectionNtf>(() => new PreviewLevelDataSectionNtf());

	private UnknownFieldSet _unknownFields;

	public const int VersionFieldNumber = 1;

	private uint Version_;

	public const int PassLevelIdsFieldNumber = 2;

	private static readonly FieldCodec<int> _repeated_PassLevelIds_codec = FieldCodec.ForInt32(18u);

	private readonly RepeatedField<int> PassLevelIds_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	public static MessageParser<PreviewLevelDataSectionNtf> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GameServerDataSectionProtocolReflection.Descriptor.MessageTypes.get_Item(70);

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
	public RepeatedField<int> PassLevelIds => PassLevelIds_;

	[DebuggerNonUserCode]
	public PreviewLevelDataSectionNtf()
	{
	}

	[DebuggerNonUserCode]
	public PreviewLevelDataSectionNtf(PreviewLevelDataSectionNtf p1)
		: this()
	{
		Version_ = p1.Version_;
		PassLevelIds_ = p1.PassLevelIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public PreviewLevelDataSectionNtf Clone()
	{
		return new PreviewLevelDataSectionNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as PreviewLevelDataSectionNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(PreviewLevelDataSectionNtf p1)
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
		if (!PassLevelIds_.Equals(p1.PassLevelIds_))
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
		num ^= PassLevelIds_.GetHashCode();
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
		PassLevelIds_.WriteTo(p1, _repeated_PassLevelIds_codec);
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
		num += PassLevelIds_.CalculateSize(_repeated_PassLevelIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(PreviewLevelDataSectionNtf p1)
	{
		if (p1 != null)
		{
			if (p1.Version != 0)
			{
				Version = p1.Version;
			}
			PassLevelIds_.Add(p1.PassLevelIds_);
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
			case 18u:
				PassLevelIds_.AddEntriesFrom(p1, _repeated_PassLevelIds_codec);
				break;
			}
		}
	}
}
