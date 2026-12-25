using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class MotseTheoryDataSectionNtf : IMessage<MotseTheoryDataSectionNtf>, IMessage, IEquatable<MotseTheoryDataSectionNtf>, IDeepCloneable<MotseTheoryDataSectionNtf>
{
	private static readonly MessageParser<MotseTheoryDataSectionNtf> _parser = new MessageParser<MotseTheoryDataSectionNtf>(() => new MotseTheoryDataSectionNtf());

	private UnknownFieldSet _unknownFields;

	public const int VersionFieldNumber = 1;

	private uint Version_;

	public const int UnitInfosFieldNumber = 2;

	private static readonly FieldCodec<ProMotseTheoryUnit> _repeated_UnitInfos_codec = FieldCodec.ForMessage(18u, ProMotseTheoryUnit.Parser);

	private readonly RepeatedField<ProMotseTheoryUnit> UnitInfos_ = new RepeatedField<ProMotseTheoryUnit>();

	[DebuggerNonUserCode]
	public static MessageParser<MotseTheoryDataSectionNtf> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GameServerDataSectionProtocolReflection.Descriptor.MessageTypes.get_Item(36);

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
	public RepeatedField<ProMotseTheoryUnit> UnitInfos => UnitInfos_;

	[DebuggerNonUserCode]
	public MotseTheoryDataSectionNtf()
	{
	}

	[DebuggerNonUserCode]
	public MotseTheoryDataSectionNtf(MotseTheoryDataSectionNtf p1)
		: this()
	{
		Version_ = p1.Version_;
		UnitInfos_ = p1.UnitInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public MotseTheoryDataSectionNtf Clone()
	{
		return new MotseTheoryDataSectionNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as MotseTheoryDataSectionNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(MotseTheoryDataSectionNtf p1)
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
		if (!UnitInfos_.Equals(p1.UnitInfos_))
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
		num ^= UnitInfos_.GetHashCode();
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
		UnitInfos_.WriteTo(p1, _repeated_UnitInfos_codec);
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
		num += UnitInfos_.CalculateSize(_repeated_UnitInfos_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(MotseTheoryDataSectionNtf p1)
	{
		if (p1 != null)
		{
			if (p1.Version != 0)
			{
				Version = p1.Version;
			}
			UnitInfos_.Add(p1.UnitInfos_);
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
				UnitInfos_.AddEntriesFrom(p1, _repeated_UnitInfos_codec);
				break;
			}
		}
	}
}
