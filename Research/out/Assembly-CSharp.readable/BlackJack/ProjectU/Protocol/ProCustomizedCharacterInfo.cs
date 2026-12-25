using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProCustomizedCharacterInfo : IMessage<ProCustomizedCharacterInfo>, IMessage, IEquatable<ProCustomizedCharacterInfo>, IDeepCloneable<ProCustomizedCharacterInfo>
{
	private static readonly MessageParser<ProCustomizedCharacterInfo> _parser = new MessageParser<ProCustomizedCharacterInfo>(() => new ProCustomizedCharacterInfo());

	private UnknownFieldSet _unknownFields;

	public const int CharIdFieldNumber = 1;

	private int CharId_;

	public const int SelectedActiveSkillIdsFieldNumber = 2;

	private static readonly FieldCodec<int> _repeated_SelectedActiveSkillIds_codec = FieldCodec.ForInt32(18u);

	private readonly RepeatedField<int> SelectedActiveSkillIds_ = new RepeatedField<int>();

	public const int SelectedPassiveSkillIdsFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_SelectedPassiveSkillIds_codec = FieldCodec.ForInt32(26u);

	private readonly RepeatedField<int> SelectedPassiveSkillIds_ = new RepeatedField<int>();

	public const int SoulStoneInstanceIdsFieldNumber = 4;

	private static readonly FieldCodec<long> _repeated_SoulStoneInstanceIds_codec = FieldCodec.ForInt64(34u);

	private readonly RepeatedField<long> SoulStoneInstanceIds_ = new RepeatedField<long>();

	public const int EquipInfosFieldNumber = 5;

	private static readonly FieldCodec<ProCustomizedCharacterEquipInfo> _repeated_EquipInfos_codec = FieldCodec.ForMessage(42u, ProCustomizedCharacterEquipInfo.Parser);

	private readonly RepeatedField<ProCustomizedCharacterEquipInfo> EquipInfos_ = new RepeatedField<ProCustomizedCharacterEquipInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<ProCustomizedCharacterInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CustomizedCharacterReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int CharId
	{
		get
		{
			return CharId_;
		}
		set
		{
			CharId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> SelectedActiveSkillIds => SelectedActiveSkillIds_;

	[DebuggerNonUserCode]
	public RepeatedField<int> SelectedPassiveSkillIds => SelectedPassiveSkillIds_;

	[DebuggerNonUserCode]
	public RepeatedField<long> SoulStoneInstanceIds => SoulStoneInstanceIds_;

	[DebuggerNonUserCode]
	public RepeatedField<ProCustomizedCharacterEquipInfo> EquipInfos => EquipInfos_;

	[DebuggerNonUserCode]
	public ProCustomizedCharacterInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProCustomizedCharacterInfo(ProCustomizedCharacterInfo p1)
		: this()
	{
		CharId_ = p1.CharId_;
		SelectedActiveSkillIds_ = p1.SelectedActiveSkillIds_.Clone();
		SelectedPassiveSkillIds_ = p1.SelectedPassiveSkillIds_.Clone();
		SoulStoneInstanceIds_ = p1.SoulStoneInstanceIds_.Clone();
		EquipInfos_ = p1.EquipInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProCustomizedCharacterInfo Clone()
	{
		return new ProCustomizedCharacterInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProCustomizedCharacterInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProCustomizedCharacterInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (CharId != p1.CharId)
		{
			return false;
		}
		if (!SelectedActiveSkillIds_.Equals(p1.SelectedActiveSkillIds_))
		{
			return false;
		}
		if (!SelectedPassiveSkillIds_.Equals(p1.SelectedPassiveSkillIds_))
		{
			return false;
		}
		if (!SoulStoneInstanceIds_.Equals(p1.SoulStoneInstanceIds_))
		{
			return false;
		}
		if (!EquipInfos_.Equals(p1.EquipInfos_))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (CharId != 0)
		{
			num ^= CharId.GetHashCode();
		}
		num ^= SelectedActiveSkillIds_.GetHashCode();
		num ^= SelectedPassiveSkillIds_.GetHashCode();
		num ^= SoulStoneInstanceIds_.GetHashCode();
		num ^= EquipInfos_.GetHashCode();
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
		if (CharId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(CharId);
		}
		SelectedActiveSkillIds_.WriteTo(p1, _repeated_SelectedActiveSkillIds_codec);
		SelectedPassiveSkillIds_.WriteTo(p1, _repeated_SelectedPassiveSkillIds_codec);
		SoulStoneInstanceIds_.WriteTo(p1, _repeated_SoulStoneInstanceIds_codec);
		EquipInfos_.WriteTo(p1, _repeated_EquipInfos_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (CharId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CharId);
		}
		num += SelectedActiveSkillIds_.CalculateSize(_repeated_SelectedActiveSkillIds_codec);
		num += SelectedPassiveSkillIds_.CalculateSize(_repeated_SelectedPassiveSkillIds_codec);
		num += SoulStoneInstanceIds_.CalculateSize(_repeated_SoulStoneInstanceIds_codec);
		num += EquipInfos_.CalculateSize(_repeated_EquipInfos_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProCustomizedCharacterInfo p1)
	{
		if (p1 != null)
		{
			if (p1.CharId != 0)
			{
				CharId = p1.CharId;
			}
			SelectedActiveSkillIds_.Add(p1.SelectedActiveSkillIds_);
			SelectedPassiveSkillIds_.Add(p1.SelectedPassiveSkillIds_);
			SoulStoneInstanceIds_.Add(p1.SoulStoneInstanceIds_);
			EquipInfos_.Add(p1.EquipInfos_);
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
				CharId = p1.ReadInt32();
				break;
			case 16u:
			case 18u:
				SelectedActiveSkillIds_.AddEntriesFrom(p1, _repeated_SelectedActiveSkillIds_codec);
				break;
			case 24u:
			case 26u:
				SelectedPassiveSkillIds_.AddEntriesFrom(p1, _repeated_SelectedPassiveSkillIds_codec);
				break;
			case 32u:
			case 34u:
				SoulStoneInstanceIds_.AddEntriesFrom(p1, _repeated_SoulStoneInstanceIds_codec);
				break;
			case 42u:
				EquipInfos_.AddEntriesFrom(p1, _repeated_EquipInfos_codec);
				break;
			}
		}
	}
}
