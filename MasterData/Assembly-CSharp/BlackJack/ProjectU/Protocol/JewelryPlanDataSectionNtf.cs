using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class JewelryPlanDataSectionNtf : IMessage<JewelryPlanDataSectionNtf>, IMessage, IEquatable<JewelryPlanDataSectionNtf>, IDeepCloneable<JewelryPlanDataSectionNtf>
{
	private static readonly MessageParser<JewelryPlanDataSectionNtf> _parser = new MessageParser<JewelryPlanDataSectionNtf>(() => new JewelryPlanDataSectionNtf());

	private UnknownFieldSet _unknownFields;

	public const int VersionFieldNumber = 1;

	private uint Version_;

	public const int JewelryPlanInfosFieldNumber = 2;

	private static readonly FieldCodec<ProJewelryPlanInfo> _repeated_JewelryPlanInfos_codec = FieldCodec.ForMessage(18u, ProJewelryPlanInfo.Parser);

	private readonly RepeatedField<ProJewelryPlanInfo> JewelryPlanInfos_ = new RepeatedField<ProJewelryPlanInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<JewelryPlanDataSectionNtf> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GameServerDataSectionProtocolReflection.Descriptor.MessageTypes.get_Item(58);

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
	public RepeatedField<ProJewelryPlanInfo> JewelryPlanInfos => JewelryPlanInfos_;

	[DebuggerNonUserCode]
	public JewelryPlanDataSectionNtf()
	{
	}

	[DebuggerNonUserCode]
	public JewelryPlanDataSectionNtf(JewelryPlanDataSectionNtf p1)
		: this()
	{
		Version_ = p1.Version_;
		JewelryPlanInfos_ = p1.JewelryPlanInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public JewelryPlanDataSectionNtf Clone()
	{
		return new JewelryPlanDataSectionNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as JewelryPlanDataSectionNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(JewelryPlanDataSectionNtf p1)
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
		if (!JewelryPlanInfos_.Equals(p1.JewelryPlanInfos_))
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
		num ^= JewelryPlanInfos_.GetHashCode();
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
		JewelryPlanInfos_.WriteTo(p1, _repeated_JewelryPlanInfos_codec);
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
		num += JewelryPlanInfos_.CalculateSize(_repeated_JewelryPlanInfos_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(JewelryPlanDataSectionNtf p1)
	{
		if (p1 != null)
		{
			if (p1.Version != 0)
			{
				Version = p1.Version;
			}
			JewelryPlanInfos_.Add(p1.JewelryPlanInfos_);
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
				JewelryPlanInfos_.AddEntriesFrom(p1, _repeated_JewelryPlanInfos_codec);
				break;
			}
		}
	}
}
