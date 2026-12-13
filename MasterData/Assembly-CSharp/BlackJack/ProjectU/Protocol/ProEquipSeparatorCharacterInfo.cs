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
	public ProEquipSeparatorCharacterInfo(ProEquipSeparatorCharacterInfo _1)
		: this()
	{
		CharId_ = _1.CharId_;
		ActiveSkillIds_ = _1.ActiveSkillIds_.Clone();
		PassiveSkillIds_ = _1.PassiveSkillIds_.Clone();
		SoulInstanceIds_ = _1.SoulInstanceIds_.Clone();
		EquipInfos_ = _1.EquipInfos_.Clone();
		EnhanceFabaoId_ = _1.EnhanceFabaoId_;
		EnhanceSlot_ = _1.EnhanceSlot_;
		BigStarStepId_ = _1.BigStarStepId_;
		GodDemonInfo_ = ((_1.GodDemonInfo_ != null) ? _1.GodDemonInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProEquipSeparatorCharacterInfo Clone()
	{
		return new ProEquipSeparatorCharacterInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProEquipSeparatorCharacterInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProEquipSeparatorCharacterInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (CharId != _1.CharId)
		{
			return false;
		}
		if (!ActiveSkillIds_.Equals(_1.ActiveSkillIds_))
		{
			return false;
		}
		if (!PassiveSkillIds_.Equals(_1.PassiveSkillIds_))
		{
			return false;
		}
		if (!SoulInstanceIds_.Equals(_1.SoulInstanceIds_))
		{
			return false;
		}
		if (!EquipInfos_.Equals(_1.EquipInfos_))
		{
			return false;
		}
		if (EnhanceFabaoId != _1.EnhanceFabaoId)
		{
			return false;
		}
		if (EnhanceSlot != _1.EnhanceSlot)
		{
			return false;
		}
		if (BigStarStepId != _1.BigStarStepId)
		{
			return false;
		}
		if (!object.Equals(GodDemonInfo, _1.GodDemonInfo))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (CharId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(CharId);
		}
		ActiveSkillIds_.WriteTo(_1, _repeated_ActiveSkillIds_codec);
		PassiveSkillIds_.WriteTo(_1, _repeated_PassiveSkillIds_codec);
		SoulInstanceIds_.WriteTo(_1, _repeated_SoulInstanceIds_codec);
		EquipInfos_.WriteTo(_1, _repeated_EquipInfos_codec);
		if (EnhanceFabaoId != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(EnhanceFabaoId);
		}
		if (EnhanceSlot != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteInt32(EnhanceSlot);
		}
		if (BigStarStepId != 0)
		{
			_1.WriteRawTag(64);
			_1.WriteInt32(BigStarStepId);
		}
		if (GodDemonInfo_ != null)
		{
			_1.WriteRawTag(74);
			_1.WriteMessage(GodDemonInfo);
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
	public void MergeFrom(ProEquipSeparatorCharacterInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.CharId != 0)
		{
			CharId = _1.CharId;
		}
		ActiveSkillIds_.Add(_1.ActiveSkillIds_);
		PassiveSkillIds_.Add(_1.PassiveSkillIds_);
		SoulInstanceIds_.Add(_1.SoulInstanceIds_);
		EquipInfos_.Add(_1.EquipInfos_);
		if (_1.EnhanceFabaoId != 0)
		{
			EnhanceFabaoId = _1.EnhanceFabaoId;
		}
		if (_1.EnhanceSlot != 0)
		{
			EnhanceSlot = _1.EnhanceSlot;
		}
		if (_1.BigStarStepId != 0)
		{
			BigStarStepId = _1.BigStarStepId;
		}
		if (_1.GodDemonInfo_ != null)
		{
			if (GodDemonInfo_ == null)
			{
				GodDemonInfo_ = new ProCharacterGodDemonRefInfo();
			}
			GodDemonInfo.MergeFrom(_1.GodDemonInfo);
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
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
				CharId = _1.ReadInt32();
				break;
			case 16u:
			case 18u:
				ActiveSkillIds_.AddEntriesFrom(_1, _repeated_ActiveSkillIds_codec);
				break;
			case 24u:
			case 26u:
				PassiveSkillIds_.AddEntriesFrom(_1, _repeated_PassiveSkillIds_codec);
				break;
			case 32u:
			case 34u:
				SoulInstanceIds_.AddEntriesFrom(_1, _repeated_SoulInstanceIds_codec);
				break;
			case 42u:
				EquipInfos_.AddEntriesFrom(_1, _repeated_EquipInfos_codec);
				break;
			case 48u:
				EnhanceFabaoId = _1.ReadInt32();
				break;
			case 56u:
				EnhanceSlot = _1.ReadInt32();
				break;
			case 64u:
				BigStarStepId = _1.ReadInt32();
				break;
			case 74u:
				if (GodDemonInfo_ == null)
				{
					GodDemonInfo_ = new ProCharacterGodDemonRefInfo();
				}
				_1.ReadMessage(GodDemonInfo_);
				break;
			}
		}
	}
}
