using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProEquipSeparatorCharacterInfo : IMessage<ProEquipSeparatorCharacterInfo>, IMessage, IEquatable<ProEquipSeparatorCharacterInfo>, IDeepCloneable<ProEquipSeparatorCharacterInfo>
{
	private static readonly MessageParser<ProEquipSeparatorCharacterInfo> _parser = new MessageParser<ProEquipSeparatorCharacterInfo>(() => new ProEquipSeparatorCharacterInfo());

	private UnknownFieldSet _unknownFields;

	public const int CharIdFieldNumber = 1;

	private int CharId_;

	public const int ActiveSkillIdsFieldNumber = 2;

	private static readonly FieldCodec<int> _repeated_ActiveSkillIds_codec = FieldCodec.ForInt32(18u);

	private readonly RepeatedField<int> ActiveSkillIds_ = new RepeatedField<int>();

	public const int PassiveSkillIdsFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_PassiveSkillIds_codec = FieldCodec.ForInt32(26u);

	private readonly RepeatedField<int> PassiveSkillIds_ = new RepeatedField<int>();

	public const int SoulInstanceIdsFieldNumber = 4;

	private static readonly FieldCodec<long> _repeated_SoulInstanceIds_codec = FieldCodec.ForInt64(34u);

	private readonly RepeatedField<long> SoulInstanceIds_ = new RepeatedField<long>();

	public const int EquipInfosFieldNumber = 5;

	private static readonly FieldCodec<ProEquipSeparatorEquipInfo> _repeated_EquipInfos_codec = FieldCodec.ForMessage(42u, ProEquipSeparatorEquipInfo.Parser);

	private readonly RepeatedField<ProEquipSeparatorEquipInfo> EquipInfos_ = new RepeatedField<ProEquipSeparatorEquipInfo>();

	public const int EnhanceFabaoIdFieldNumber = 6;

	private int EnhanceFabaoId_;

	public const int EnhanceSlotFieldNumber = 7;

	private int EnhanceSlot_;

	public const int BigStarStepIdFieldNumber = 8;

	private int BigStarStepId_;

	public const int GodDemonInfoFieldNumber = 9;

	private ProCharacterGodDemonRefInfo GodDemonInfo_;

	[DebuggerNonUserCode]
	public static MessageParser<ProEquipSeparatorCharacterInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => EquipSeparatorReflection.Descriptor.MessageTypes.get_Item(1);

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
	public RepeatedField<int> ActiveSkillIds => ActiveSkillIds_;

	[DebuggerNonUserCode]
	public RepeatedField<int> PassiveSkillIds => PassiveSkillIds_;

	[DebuggerNonUserCode]
	public RepeatedField<long> SoulInstanceIds => SoulInstanceIds_;

	[DebuggerNonUserCode]
	public RepeatedField<ProEquipSeparatorEquipInfo> EquipInfos => EquipInfos_;

	[DebuggerNonUserCode]
	public int EnhanceFabaoId
	{
		get
		{
			return EnhanceFabaoId_;
		}
		set
		{
			EnhanceFabaoId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int EnhanceSlot
	{
		get
		{
			return EnhanceSlot_;
		}
		set
		{
			EnhanceSlot_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int BigStarStepId
	{
		get
		{
			return BigStarStepId_;
		}
		set
		{
			BigStarStepId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProCharacterGodDemonRefInfo GodDemonInfo
	{
		get
		{
			return GodDemonInfo_;
		}
		set
		{
			GodDemonInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProEquipSeparatorCharacterInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProEquipSeparatorCharacterInfo(ProEquipSeparatorCharacterInfo p1)
		: this()
	{
		CharId_ = p1.CharId_;
		ActiveSkillIds_ = p1.ActiveSkillIds_.Clone();
		PassiveSkillIds_ = p1.PassiveSkillIds_.Clone();
		SoulInstanceIds_ = p1.SoulInstanceIds_.Clone();
		EquipInfos_ = p1.EquipInfos_.Clone();
		EnhanceFabaoId_ = p1.EnhanceFabaoId_;
		EnhanceSlot_ = p1.EnhanceSlot_;
		BigStarStepId_ = p1.BigStarStepId_;
		GodDemonInfo_ = ((p1.GodDemonInfo_ != null) ? p1.GodDemonInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProEquipSeparatorCharacterInfo Clone()
	{
		return new ProEquipSeparatorCharacterInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProEquipSeparatorCharacterInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProEquipSeparatorCharacterInfo p1)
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
		if (!ActiveSkillIds_.Equals(p1.ActiveSkillIds_))
		{
			return false;
		}
		if (!PassiveSkillIds_.Equals(p1.PassiveSkillIds_))
		{
			return false;
		}
		if (!SoulInstanceIds_.Equals(p1.SoulInstanceIds_))
		{
			return false;
		}
		if (!EquipInfos_.Equals(p1.EquipInfos_))
		{
			return false;
		}
		if (EnhanceFabaoId != p1.EnhanceFabaoId)
		{
			return false;
		}
		if (EnhanceSlot != p1.EnhanceSlot)
		{
			return false;
		}
		if (BigStarStepId != p1.BigStarStepId)
		{
			return false;
		}
		if (!object.Equals(GodDemonInfo, p1.GodDemonInfo))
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
		num ^= ActiveSkillIds_.GetHashCode();
		num ^= PassiveSkillIds_.GetHashCode();
		num ^= SoulInstanceIds_.GetHashCode();
		num ^= EquipInfos_.GetHashCode();
		if (EnhanceFabaoId != 0)
		{
			num ^= EnhanceFabaoId.GetHashCode();
		}
		if (EnhanceSlot != 0)
		{
			num ^= EnhanceSlot.GetHashCode();
		}
		if (BigStarStepId != 0)
		{
			num ^= BigStarStepId.GetHashCode();
		}
		if (GodDemonInfo_ != null)
		{
			num ^= GodDemonInfo.GetHashCode();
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (CharId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(CharId);
		}
		ActiveSkillIds_.WriteTo(p1, _repeated_ActiveSkillIds_codec);
		PassiveSkillIds_.WriteTo(p1, _repeated_PassiveSkillIds_codec);
		SoulInstanceIds_.WriteTo(p1, _repeated_SoulInstanceIds_codec);
		EquipInfos_.WriteTo(p1, _repeated_EquipInfos_codec);
		if (EnhanceFabaoId != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(EnhanceFabaoId);
		}
		if (EnhanceSlot != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(EnhanceSlot);
		}
		if (BigStarStepId != 0)
		{
			p1.WriteRawTag(64);
			p1.WriteInt32(BigStarStepId);
		}
		if (GodDemonInfo_ != null)
		{
			p1.WriteRawTag(74);
			p1.WriteMessage(GodDemonInfo);
		}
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
		num += ActiveSkillIds_.CalculateSize(_repeated_ActiveSkillIds_codec);
		num += PassiveSkillIds_.CalculateSize(_repeated_PassiveSkillIds_codec);
		num += SoulInstanceIds_.CalculateSize(_repeated_SoulInstanceIds_codec);
		num += EquipInfos_.CalculateSize(_repeated_EquipInfos_codec);
		if (EnhanceFabaoId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EnhanceFabaoId);
		}
		if (EnhanceSlot != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EnhanceSlot);
		}
		if (BigStarStepId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BigStarStepId);
		}
		if (GodDemonInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(GodDemonInfo);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProEquipSeparatorCharacterInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.CharId != 0)
		{
			CharId = p1.CharId;
		}
		ActiveSkillIds_.Add(p1.ActiveSkillIds_);
		PassiveSkillIds_.Add(p1.PassiveSkillIds_);
		SoulInstanceIds_.Add(p1.SoulInstanceIds_);
		EquipInfos_.Add(p1.EquipInfos_);
		if (p1.EnhanceFabaoId != 0)
		{
			EnhanceFabaoId = p1.EnhanceFabaoId;
		}
		if (p1.EnhanceSlot != 0)
		{
			EnhanceSlot = p1.EnhanceSlot;
		}
		if (p1.BigStarStepId != 0)
		{
			BigStarStepId = p1.BigStarStepId;
		}
		if (p1.GodDemonInfo_ != null)
		{
			if (GodDemonInfo_ == null)
			{
				GodDemonInfo_ = new ProCharacterGodDemonRefInfo();
			}
			GodDemonInfo.MergeFrom(p1.GodDemonInfo);
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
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
				ActiveSkillIds_.AddEntriesFrom(p1, _repeated_ActiveSkillIds_codec);
				break;
			case 24u:
			case 26u:
				PassiveSkillIds_.AddEntriesFrom(p1, _repeated_PassiveSkillIds_codec);
				break;
			case 32u:
			case 34u:
				SoulInstanceIds_.AddEntriesFrom(p1, _repeated_SoulInstanceIds_codec);
				break;
			case 42u:
				EquipInfos_.AddEntriesFrom(p1, _repeated_EquipInfos_codec);
				break;
			case 48u:
				EnhanceFabaoId = p1.ReadInt32();
				break;
			case 56u:
				EnhanceSlot = p1.ReadInt32();
				break;
			case 64u:
				BigStarStepId = p1.ReadInt32();
				break;
			case 74u:
				if (GodDemonInfo_ == null)
				{
					GodDemonInfo_ = new ProCharacterGodDemonRefInfo();
				}
				p1.ReadMessage(GodDemonInfo_);
				break;
			}
		}
	}
}
