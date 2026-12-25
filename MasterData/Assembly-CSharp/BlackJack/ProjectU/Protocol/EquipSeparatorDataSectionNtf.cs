using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class EquipSeparatorDataSectionNtf : IMessage<EquipSeparatorDataSectionNtf>, IMessage, IEquatable<EquipSeparatorDataSectionNtf>, IDeepCloneable<EquipSeparatorDataSectionNtf>
{
	private static readonly MessageParser<EquipSeparatorDataSectionNtf> _parser = new MessageParser<EquipSeparatorDataSectionNtf>(() => new EquipSeparatorDataSectionNtf());

	private UnknownFieldSet _unknownFields;

	public const int VersionFieldNumber = 1;

	private uint Version_;

	public const int AllEntityInfosFieldNumber = 2;

	private static readonly FieldCodec<ProEquipSeparatorEntityInfo> _repeated_AllEntityInfos_codec = FieldCodec.ForMessage(18u, ProEquipSeparatorEntityInfo.Parser);

	private readonly RepeatedField<ProEquipSeparatorEntityInfo> AllEntityInfos_ = new RepeatedField<ProEquipSeparatorEntityInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<EquipSeparatorDataSectionNtf> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GameServerDataSectionProtocolReflection.Descriptor.MessageTypes.get_Item(76);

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
	public RepeatedField<ProEquipSeparatorEntityInfo> AllEntityInfos => AllEntityInfos_;

	[DebuggerNonUserCode]
	public EquipSeparatorDataSectionNtf()
	{
	}

	[DebuggerNonUserCode]
	public EquipSeparatorDataSectionNtf(EquipSeparatorDataSectionNtf p1)
		: this()
	{
		Version_ = p1.Version_;
		AllEntityInfos_ = p1.AllEntityInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public EquipSeparatorDataSectionNtf Clone()
	{
		return new EquipSeparatorDataSectionNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as EquipSeparatorDataSectionNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(EquipSeparatorDataSectionNtf p1)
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
		if (!AllEntityInfos_.Equals(p1.AllEntityInfos_))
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
		num ^= AllEntityInfos_.GetHashCode();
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
		AllEntityInfos_.WriteTo(p1, _repeated_AllEntityInfos_codec);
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
		num += AllEntityInfos_.CalculateSize(_repeated_AllEntityInfos_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(EquipSeparatorDataSectionNtf p1)
	{
		if (p1 != null)
		{
			if (p1.Version != 0)
			{
				Version = p1.Version;
			}
			AllEntityInfos_.Add(p1.AllEntityInfos_);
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
				AllEntityInfos_.AddEntriesFrom(p1, _repeated_AllEntityInfos_codec);
				break;
			}
		}
	}
}
