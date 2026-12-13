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
	public MotseTheoryDataSectionNtf(MotseTheoryDataSectionNtf _1)
		: this()
	{
		Version_ = _1.Version_;
		UnitInfos_ = _1.UnitInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public MotseTheoryDataSectionNtf Clone()
	{
		return new MotseTheoryDataSectionNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as MotseTheoryDataSectionNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(MotseTheoryDataSectionNtf _1)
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
		if (!UnitInfos_.Equals(_1.UnitInfos_))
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (Version != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteUInt32(Version);
		}
		UnitInfos_.WriteTo(_1, _repeated_UnitInfos_codec);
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
		num += UnitInfos_.CalculateSize(_repeated_UnitInfos_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(MotseTheoryDataSectionNtf _1)
	{
		if (_1 != null)
		{
			if (_1.Version != 0)
			{
				Version = _1.Version;
			}
			UnitInfos_.Add(_1.UnitInfos_);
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
				UnitInfos_.AddEntriesFrom(_1, _repeated_UnitInfos_codec);
				break;
			}
		}
	}
}
