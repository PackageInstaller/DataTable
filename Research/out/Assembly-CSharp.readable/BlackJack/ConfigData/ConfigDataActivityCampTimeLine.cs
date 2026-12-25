using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataActivityCampTimeLine : IMessage<ConfigDataActivityCampTimeLine>, IMessage, IEquatable<ConfigDataActivityCampTimeLine>, IDeepCloneable<ConfigDataActivityCampTimeLine>
{
	private static readonly MessageParser<ConfigDataActivityCampTimeLine> _parser = new MessageParser<ConfigDataActivityCampTimeLine>(() => new ConfigDataActivityCampTimeLine());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int TriggerTimesFieldNumber = 3;

	private int TriggerTimes_;

	public const int PrefabFieldNumber = 4;

	private string Prefab_ = "";

	public const int HideCharacterFieldNumber = 5;

	private bool HideCharacter_;

	public const int BindCharacterPosFieldNumber = 6;

	private bool BindCharacterPos_;

	public const int EffectTipFieldNumber = 7;

	private int EffectTip_;

	public const int CameraBlendFieldNumber = 8;

	private bool CameraBlend_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataActivityCampTimeLine> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataActivityCampTimeLineReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int TriggerTimes
	{
		get
		{
			return TriggerTimes_;
		}
		set
		{
			TriggerTimes_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string Prefab
	{
		get
		{
			return Prefab_;
		}
		set
		{
			Prefab_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public bool HideCharacter
	{
		get
		{
			return HideCharacter_;
		}
		set
		{
			HideCharacter_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool BindCharacterPos
	{
		get
		{
			return BindCharacterPos_;
		}
		set
		{
			BindCharacterPos_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int EffectTip
	{
		get
		{
			return EffectTip_;
		}
		set
		{
			EffectTip_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool CameraBlend
	{
		get
		{
			return CameraBlend_;
		}
		set
		{
			CameraBlend_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataActivityCampTimeLine()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataActivityCampTimeLine(ConfigDataActivityCampTimeLine p1)
		: this()
	{
		ID_ = p1.ID_;
		TriggerTimes_ = p1.TriggerTimes_;
		Prefab_ = p1.Prefab_;
		HideCharacter_ = p1.HideCharacter_;
		BindCharacterPos_ = p1.BindCharacterPos_;
		EffectTip_ = p1.EffectTip_;
		CameraBlend_ = p1.CameraBlend_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataActivityCampTimeLine Clone()
	{
		return new ConfigDataActivityCampTimeLine(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataActivityCampTimeLine);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataActivityCampTimeLine p1)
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
		if (TriggerTimes != p1.TriggerTimes)
		{
			return false;
		}
		if (Prefab != p1.Prefab)
		{
			return false;
		}
		if (HideCharacter != p1.HideCharacter)
		{
			return false;
		}
		if (BindCharacterPos != p1.BindCharacterPos)
		{
			return false;
		}
		if (EffectTip != p1.EffectTip)
		{
			return false;
		}
		if (CameraBlend != p1.CameraBlend)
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
		if (TriggerTimes != 0)
		{
			num ^= TriggerTimes.GetHashCode();
		}
		if (Prefab.Length != 0)
		{
			num ^= Prefab.GetHashCode();
		}
		if (HideCharacter)
		{
			num ^= HideCharacter.GetHashCode();
		}
		if (BindCharacterPos)
		{
			num ^= BindCharacterPos.GetHashCode();
		}
		if (EffectTip != 0)
		{
			num ^= EffectTip.GetHashCode();
		}
		if (CameraBlend)
		{
			num ^= CameraBlend.GetHashCode();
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
		if (TriggerTimes != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(TriggerTimes);
		}
		if (Prefab.Length != 0)
		{
			p1.WriteRawTag(34);
			p1.WriteString(Prefab);
		}
		if (HideCharacter)
		{
			p1.WriteRawTag(40);
			p1.WriteBool(HideCharacter);
		}
		if (BindCharacterPos)
		{
			p1.WriteRawTag(48);
			p1.WriteBool(BindCharacterPos);
		}
		if (EffectTip != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(EffectTip);
		}
		if (CameraBlend)
		{
			p1.WriteRawTag(64);
			p1.WriteBool(CameraBlend);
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
		if (TriggerTimes != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TriggerTimes);
		}
		if (Prefab.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Prefab);
		}
		if (HideCharacter)
		{
			num += 2;
		}
		if (BindCharacterPos)
		{
			num += 2;
		}
		if (EffectTip != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EffectTip);
		}
		if (CameraBlend)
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
	public void MergeFrom(ConfigDataActivityCampTimeLine p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.TriggerTimes != 0)
			{
				TriggerTimes = p1.TriggerTimes;
			}
			if (p1.Prefab.Length != 0)
			{
				Prefab = p1.Prefab;
			}
			if (p1.HideCharacter)
			{
				HideCharacter = p1.HideCharacter;
			}
			if (p1.BindCharacterPos)
			{
				BindCharacterPos = p1.BindCharacterPos;
			}
			if (p1.EffectTip != 0)
			{
				EffectTip = p1.EffectTip;
			}
			if (p1.CameraBlend)
			{
				CameraBlend = p1.CameraBlend;
			}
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
			case 16u:
				ID = p1.ReadInt32();
				break;
			case 24u:
				TriggerTimes = p1.ReadInt32();
				break;
			case 34u:
				Prefab = string.Intern(p1.ReadString());
				break;
			case 40u:
				HideCharacter = p1.ReadBool();
				break;
			case 48u:
				BindCharacterPos = p1.ReadBool();
				break;
			case 56u:
				EffectTip = p1.ReadInt32();
				break;
			case 64u:
				CameraBlend = p1.ReadBool();
				break;
			}
		}
	}
}
