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
	public ConfigDataSkillSwapInfo(ConfigDataSkillSwapInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		SwapSkill_ = p1.SwapSkill_;
		SwapCondIds_ = p1.SwapCondIds_.Clone();
		IsShowAnnounce_ = p1.IsShowAnnounce_;
		SkillSignIndex_ = p1.SkillSignIndex_;
		IsInheritCoolDown_ = p1.IsInheritCoolDown_;
		NeedSuccessiveCheck_ = p1.NeedSuccessiveCheck_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataSkillSwapInfo Clone()
	{
		return new ConfigDataSkillSwapInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataSkillSwapInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataSkillSwapInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (ID != p1.ID)
		{
			return false;
		}
		if (SwapSkill != p1.SwapSkill)
		{
			return false;
		}
		if (!SwapCondIds_.Equals(p1.SwapCondIds_))
		{
			return false;
		}
		if (IsShowAnnounce != p1.IsShowAnnounce)
		{
			return false;
		}
		if (SkillSignIndex != p1.SkillSignIndex)
		{
			return false;
		}
		if (IsInheritCoolDown != p1.IsInheritCoolDown)
		{
			return false;
		}
		if (NeedSuccessiveCheck != p1.NeedSuccessiveCheck)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		if (SwapSkill != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(SwapSkill);
		}
		SwapCondIds_.WriteTo(p1, _repeated_SwapCondIds_codec);
		if (IsShowAnnounce)
		{
			p1.WriteRawTag(40);
			p1.WriteBool(IsShowAnnounce);
		}
		if (SkillSignIndex != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(SkillSignIndex);
		}
		if (IsInheritCoolDown != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(IsInheritCoolDown);
		}
		if (NeedSuccessiveCheck)
		{
			p1.WriteRawTag(64);
			p1.WriteBool(NeedSuccessiveCheck);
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
	public void MergeFrom(ConfigDataSkillSwapInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.SwapSkill != 0)
		{
			SwapSkill = p1.SwapSkill;
		}
		if (SwapCondIds_ == CommonFields.DefaultInts)
		{
			SwapCondIds_ = CommonFields.TempInts;
			SwapCondIds_.Add(p1.SwapCondIds_);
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
			SwapCondIds_.Add(p1.SwapCondIds_);
		}
		if (p1.IsShowAnnounce)
		{
			IsShowAnnounce = p1.IsShowAnnounce;
		}
		if (p1.SkillSignIndex != 0)
		{
			SkillSignIndex = p1.SkillSignIndex;
		}
		if (p1.IsInheritCoolDown != 0)
		{
			IsInheritCoolDown = p1.IsInheritCoolDown;
		}
		if (p1.NeedSuccessiveCheck)
		{
			NeedSuccessiveCheck = p1.NeedSuccessiveCheck;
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
			case 16u:
				ID = p1.ReadInt32();
				break;
			case 24u:
				SwapSkill = p1.ReadInt32();
				break;
			case 32u:
			case 34u:
				if (SwapCondIds_ == CommonFields.DefaultInts)
				{
					SwapCondIds_ = CommonFields.TempInts;
					SwapCondIds_.AddEntriesFrom(p1, _repeated_SwapCondIds_codec);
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
					SwapCondIds_.AddEntriesFrom(p1, _repeated_SwapCondIds_codec);
				}
				break;
			case 40u:
				IsShowAnnounce = p1.ReadBool();
				break;
			case 48u:
				SkillSignIndex = p1.ReadInt32();
				break;
			case 56u:
				IsInheritCoolDown = p1.ReadInt32();
				break;
			case 64u:
				NeedSuccessiveCheck = p1.ReadBool();
				break;
			}
		}
	}
}
