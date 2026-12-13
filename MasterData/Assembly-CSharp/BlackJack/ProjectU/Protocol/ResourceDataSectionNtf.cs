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
	public ResourceDataSectionNtf(ResourceDataSectionNtf _1)
		: this()
	{
		Version_ = _1.Version_;
		MonthCards_ = _1.MonthCards_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ResourceDataSectionNtf Clone()
	{
		return new ResourceDataSectionNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ResourceDataSectionNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(ResourceDataSectionNtf _1)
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
		if (!MonthCards_.Equals(_1.MonthCards_))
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (Version != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Version);
		}
		MonthCards_.WriteTo(_1, _repeated_MonthCards_codec);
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
		num += MonthCards_.CalculateSize(_repeated_MonthCards_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ResourceDataSectionNtf _1)
	{
		if (_1 != null)
		{
			if (_1.Version != 0)
			{
				Version = _1.Version;
			}
			MonthCards_.Add(_1.MonthCards_);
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
			case 18u:
				MonthCards_.AddEntriesFrom(_1, _repeated_MonthCards_codec);
				break;
			}
		}
	}
}
