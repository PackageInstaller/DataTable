using System;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataSkillSwapInfo : IMessage<ConfigDataSkillSwapInfo>, IMessage, IEquatable<ConfigDataSkillSwapInfo>, IDeepCloneable<ConfigDataSkillSwapInfo>
{
	public List<ConfigDataSkillSwapCondInfo> SwapCondInfos = new List<ConfigDataSkillSwapCondInfo>();

	private static readonly MessageParser<ConfigDataSkillSwapInfo> _parser = new MessageParser<ConfigDataSkillSwapInfo>(() => new ConfigDataSkillSwapInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int SwapSkillFieldNumber = 3;

	private int SwapSkill_;

	public const int SwapCondIdsFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_SwapCondIds_codec = FieldCodec.ForInt32(34u);

	private RepeatedField<int> SwapCondIds_ = CommonFields.DefaultInts;

	public const int IsShowAnnounceFieldNumber = 5;

	private bool IsShowAnnounce_;

	public const int SkillSignIndexFieldNumber = 6;

	private int SkillSignIndex_;

	public const int IsInheritCoolDownFieldNumber = 7;

	private int IsInheritCoolDown_;

	public const int NeedSuccessiveCheckFieldNumber = 8;

	private bool NeedSuccessiveCheck_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataSkillSwapInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataSkillSwapInfoReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int ID
	{
		get
		{
			return ID_;
		}
		set
		{
			ID_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SwapSkill
	{
		get
		{
			return SwapSkill_;
		}
		set
		{
			SwapSkill_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> SwapCondIds => SwapCondIds_;

	[DebuggerNonUserCode]
	public bool IsShowAnnounce
	{
		get
		{
			return IsShowAnnounce_;
		}
		set
		{
			IsShowAnnounce_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SkillSignIndex
	{
		get
		{
			return SkillSignIndex_;
		}
		set
		{
			SkillSignIndex_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int IsInheritCoolDown
	{
		get
		{
			return IsInheritCoolDown_;
		}
		set
		{
			IsInheritCoolDown_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool NeedSuccessiveCheck
	{
		get
		{
			return NeedSuccessiveCheck_;
		}
		set
		{
			NeedSuccessiveCheck_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataSkillSwapInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataSkillSwapInfo(ConfigDataSkillSwapInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		SwapSkill_ = _1.SwapSkill_;
		SwapCondIds_ = _1.SwapCondIds_.Clone();
		IsShowAnnounce_ = _1.IsShowAnnounce_;
		SkillSignIndex_ = _1.SkillSignIndex_;
		IsInheritCoolDown_ = _1.IsInheritCoolDown_;
		NeedSuccessiveCheck_ = _1.NeedSuccessiveCheck_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataSkillSwapInfo Clone()
	{
		return new ConfigDataSkillSwapInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataSkillSwapInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataSkillSwapInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (ID != _1.ID)
		{
			return false;
		}
		if (SwapSkill != _1.SwapSkill)
		{
			return false;
		}
		if (!SwapCondIds_.Equals(_1.SwapCondIds_))
		{
			return false;
		}
		if (IsShowAnnounce != _1.IsShowAnnounce)
		{
			return false;
		}
		if (SkillSignIndex != _1.SkillSignIndex)
		{
			return false;
		}
		if (IsInheritCoolDown != _1.IsInheritCoolDown)
		{
			return false;
		}
		if (NeedSuccessiveCheck != _1.NeedSuccessiveCheck)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ID != 0)
		{
			num ^= ID.GetHashCode();
		}
		if (SwapSkill != 0)
		{
			num ^= SwapSkill.GetHashCode();
		}
		num ^= SwapCondIds_.GetHashCode();
		if (IsShowAnnounce)
		{
			num ^= IsShowAnnounce.GetHashCode();
		}
		if (SkillSignIndex != 0)
		{
			num ^= SkillSignIndex.GetHashCode();
		}
		if (IsInheritCoolDown != 0)
		{
			num ^= IsInheritCoolDown.GetHashCode();
		}
		if (NeedSuccessiveCheck)
		{
			num ^= NeedSuccessiveCheck.GetHashCode();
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
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (SwapSkill != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(SwapSkill);
		}
		SwapCondIds_.WriteTo(_1, _repeated_SwapCondIds_codec);
		if (IsShowAnnounce)
		{
			_1.WriteRawTag(40);
			_1.WriteBool(IsShowAnnounce);
		}
		if (SkillSignIndex != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(SkillSignIndex);
		}
		if (IsInheritCoolDown != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteInt32(IsInheritCoolDown);
		}
		if (NeedSuccessiveCheck)
		{
			_1.WriteRawTag(64);
			_1.WriteBool(NeedSuccessiveCheck);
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
		if (ID != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ID);
		}
		if (SwapSkill != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SwapSkill);
		}
		num += SwapCondIds_.CalculateSize(_repeated_SwapCondIds_codec);
		if (IsShowAnnounce)
		{
			num += 2;
		}
		if (SkillSignIndex != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SkillSignIndex);
		}
		if (IsInheritCoolDown != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(IsInheritCoolDown);
		}
		if (NeedSuccessiveCheck)
		{
			num += 2;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataSkillSwapInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.SwapSkill != 0)
		{
			SwapSkill = _1.SwapSkill;
		}
		if (SwapCondIds_ == CommonFields.DefaultInts)
		{
			SwapCondIds_ = CommonFields.TempInts;
			SwapCondIds_.Add(_1.SwapCondIds_);
			if (SwapCondIds_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				SwapCondIds_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			SwapCondIds_.Add(_1.SwapCondIds_);
		}
		if (_1.IsShowAnnounce)
		{
			IsShowAnnounce = _1.IsShowAnnounce;
		}
		if (_1.SkillSignIndex != 0)
		{
			SkillSignIndex = _1.SkillSignIndex;
		}
		if (_1.IsInheritCoolDown != 0)
		{
			IsInheritCoolDown = _1.IsInheritCoolDown;
		}
		if (_1.NeedSuccessiveCheck)
		{
			NeedSuccessiveCheck = _1.NeedSuccessiveCheck;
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
			case 16u:
				ID = _1.ReadInt32();
				break;
			case 24u:
				SwapSkill = _1.ReadInt32();
				break;
			case 32u:
			case 34u:
				if (SwapCondIds_ == CommonFields.DefaultInts)
				{
					SwapCondIds_ = CommonFields.TempInts;
					SwapCondIds_.AddEntriesFrom(_1, _repeated_SwapCondIds_codec);
					if (SwapCondIds_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						SwapCondIds_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					SwapCondIds_.AddEntriesFrom(_1, _repeated_SwapCondIds_codec);
				}
				break;
			case 40u:
				IsShowAnnounce = _1.ReadBool();
				break;
			case 48u:
				SkillSignIndex = _1.ReadInt32();
				break;
			case 56u:
				IsInheritCoolDown = _1.ReadInt32();
				break;
			case 64u:
				NeedSuccessiveCheck = _1.ReadBool();
				break;
			}
		}
	}
}
