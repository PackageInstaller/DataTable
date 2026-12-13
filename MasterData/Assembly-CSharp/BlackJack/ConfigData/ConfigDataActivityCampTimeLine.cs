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
	public ConfigDataActivityCampTimeLine(ConfigDataActivityCampTimeLine _1)
		: this()
	{
		ID_ = _1.ID_;
		TriggerTimes_ = _1.TriggerTimes_;
		Prefab_ = _1.Prefab_;
		HideCharacter_ = _1.HideCharacter_;
		BindCharacterPos_ = _1.BindCharacterPos_;
		EffectTip_ = _1.EffectTip_;
		CameraBlend_ = _1.CameraBlend_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataActivityCampTimeLine Clone()
	{
		return new ConfigDataActivityCampTimeLine(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataActivityCampTimeLine);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataActivityCampTimeLine _1)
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
		if (TriggerTimes != _1.TriggerTimes)
		{
			return false;
		}
		if (Prefab != _1.Prefab)
		{
			return false;
		}
		if (HideCharacter != _1.HideCharacter)
		{
			return false;
		}
		if (BindCharacterPos != _1.BindCharacterPos)
		{
			return false;
		}
		if (EffectTip != _1.EffectTip)
		{
			return false;
		}
		if (CameraBlend != _1.CameraBlend)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (TriggerTimes != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(TriggerTimes);
		}
		if (Prefab.Length != 0)
		{
			_1.WriteRawTag(34);
			_1.WriteString(Prefab);
		}
		if (HideCharacter)
		{
			_1.WriteRawTag(40);
			_1.WriteBool(HideCharacter);
		}
		if (BindCharacterPos)
		{
			_1.WriteRawTag(48);
			_1.WriteBool(BindCharacterPos);
		}
		if (EffectTip != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteInt32(EffectTip);
		}
		if (CameraBlend)
		{
			_1.WriteRawTag(64);
			_1.WriteBool(CameraBlend);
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
	public void MergeFrom(ConfigDataActivityCampTimeLine _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.TriggerTimes != 0)
			{
				TriggerTimes = _1.TriggerTimes;
			}
			if (_1.Prefab.Length != 0)
			{
				Prefab = _1.Prefab;
			}
			if (_1.HideCharacter)
			{
				HideCharacter = _1.HideCharacter;
			}
			if (_1.BindCharacterPos)
			{
				BindCharacterPos = _1.BindCharacterPos;
			}
			if (_1.EffectTip != 0)
			{
				EffectTip = _1.EffectTip;
			}
			if (_1.CameraBlend)
			{
				CameraBlend = _1.CameraBlend;
			}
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
			case 16u:
				ID = _1.ReadInt32();
				break;
			case 24u:
				TriggerTimes = _1.ReadInt32();
				break;
			case 34u:
				Prefab = string.Intern(_1.ReadString());
				break;
			case 40u:
				HideCharacter = _1.ReadBool();
				break;
			case 48u:
				BindCharacterPos = _1.ReadBool();
				break;
			case 56u:
				EffectTip = _1.ReadInt32();
				break;
			case 64u:
				CameraBlend = _1.ReadBool();
				break;
			}
		}
	}
}
