using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ResourceDataSectionNtf : IMessage<ResourceDataSectionNtf>, IMessage, IEquatable<ResourceDataSectionNtf>, IDeepCloneable<ResourceDataSectionNtf>
{
	private static readonly MessageParser<ResourceDataSectionNtf> _parser = new MessageParser<ResourceDataSectionNtf>(() => new ResourceDataSectionNtf());

	private UnknownFieldSet _unknownFields;

	public const int VersionFieldNumber = 1;

	private int Version_;

	public const int MonthCardsFieldNumber = 2;

	private static readonly FieldCodec<ProMonthCard> _repeated_MonthCards_codec = FieldCodec.ForMessage(18u, ProMonthCard.Parser);

	private readonly RepeatedField<ProMonthCard> MonthCards_ = new RepeatedField<ProMonthCard>();

	[DebuggerNonUserCode]
	public static MessageParser<ResourceDataSectionNtf> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GameServerDataSectionProtocolReflection.Descriptor.MessageTypes.get_Item(31);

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
	public RepeatedField<ProMonthCard> MonthCards => MonthCards_;

	[DebuggerNonUserCode]
	public ResourceDataSectionNtf()
	{
	}

	[DebuggerNonUserCode]
	public ResourceDataSectionNtf(ResourceDataSectionNtf p1)
		: this()
	{
		Version_ = p1.Version_;
		MonthCards_ = p1.MonthCards_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ResourceDataSectionNtf Clone()
	{
		return new ResourceDataSectionNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ResourceDataSectionNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(ResourceDataSectionNtf p1)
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
		if (!MonthCards_.Equals(p1.MonthCards_))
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
		num ^= MonthCards_.GetHashCode();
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
			p1.WriteInt32(Version);
		}
		MonthCards_.WriteTo(p1, _repeated_MonthCards_codec);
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
			num += 1 + CodedOutputStream.ComputeInt32Size(Version);
		}
		num += MonthCards_.CalculateSize(_repeated_MonthCards_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ResourceDataSectionNtf p1)
	{
		if (p1 != null)
		{
			if (p1.Version != 0)
			{
				Version = p1.Version;
			}
			MonthCards_.Add(p1.MonthCards_);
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
				Version = p1.ReadInt32();
				break;
			case 18u:
				MonthCards_.AddEntriesFrom(p1, _repeated_MonthCards_codec);
				break;
			}
		}
	}
}
