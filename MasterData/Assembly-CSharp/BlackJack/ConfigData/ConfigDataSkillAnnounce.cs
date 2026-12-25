using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataSkillAnnounce : IMessage<ConfigDataSkillAnnounce>, IMessage, IEquatable<ConfigDataSkillAnnounce>, IDeepCloneable<ConfigDataSkillAnnounce>
{
	private static readonly MessageParser<ConfigDataSkillAnnounce> _parser = new MessageParser<ConfigDataSkillAnnounce>(() => new ConfigDataSkillAnnounce());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int IsEnableCameraFieldNumber = 3;

	private bool IsEnableCamera_;

	public const int MotionNameFieldNumber = 4;

	private string MotionName_ = "";

	public const int EffectIdFieldNumber = 5;

	private int EffectId_;

	public const int IsEnableUIFieldNumber = 6;

	private bool IsEnableUI_;

	public const int SoundFieldNumber = 7;

	private string Sound_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataSkillAnnounce> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataSkillAnnounceReflection.Descriptor.MessageTypes.get_Item(0);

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
	public bool IsEnableCamera
	{
		get
		{
			return IsEnableCamera_;
		}
		set
		{
			IsEnableCamera_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string MotionName
	{
		get
		{
			return MotionName_;
		}
		set
		{
			MotionName_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int EffectId
	{
		get
		{
			return EffectId_;
		}
		set
		{
			EffectId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IsEnableUI
	{
		get
		{
			return IsEnableUI_;
		}
		set
		{
			IsEnableUI_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string Sound
	{
		get
		{
			return Sound_;
		}
		set
		{
			Sound_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataSkillAnnounce()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataSkillAnnounce(ConfigDataSkillAnnounce p1)
		: this()
	{
		ID_ = p1.ID_;
		IsEnableCamera_ = p1.IsEnableCamera_;
		MotionName_ = p1.MotionName_;
		EffectId_ = p1.EffectId_;
		IsEnableUI_ = p1.IsEnableUI_;
		Sound_ = p1.Sound_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataSkillAnnounce Clone()
	{
		return new ConfigDataSkillAnnounce(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataSkillAnnounce);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataSkillAnnounce p1)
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
		if (IsEnableCamera != p1.IsEnableCamera)
		{
			return false;
		}
		if (MotionName != p1.MotionName)
		{
			return false;
		}
		if (EffectId != p1.EffectId)
		{
			return false;
		}
		if (IsEnableUI != p1.IsEnableUI)
		{
			return false;
		}
		if (Sound != p1.Sound)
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
		if (IsEnableCamera)
		{
			num ^= IsEnableCamera.GetHashCode();
		}
		if (MotionName.Length != 0)
		{
			num ^= MotionName.GetHashCode();
		}
		if (EffectId != 0)
		{
			num ^= EffectId.GetHashCode();
		}
		if (IsEnableUI)
		{
			num ^= IsEnableUI.GetHashCode();
		}
		if (Sound.Length != 0)
		{
			num ^= Sound.GetHashCode();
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
		if (IsEnableCamera)
		{
			p1.WriteRawTag(24);
			p1.WriteBool(IsEnableCamera);
		}
		if (MotionName.Length != 0)
		{
			p1.WriteRawTag(34);
			p1.WriteString(MotionName);
		}
		if (EffectId != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(EffectId);
		}
		if (IsEnableUI)
		{
			p1.WriteRawTag(48);
			p1.WriteBool(IsEnableUI);
		}
		if (Sound.Length != 0)
		{
			p1.WriteRawTag(58);
			p1.WriteString(Sound);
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
		if (IsEnableCamera)
		{
			num += 2;
		}
		if (MotionName.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(MotionName);
		}
		if (EffectId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EffectId);
		}
		if (IsEnableUI)
		{
			num += 2;
		}
		if (Sound.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Sound);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataSkillAnnounce p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.IsEnableCamera)
			{
				IsEnableCamera = p1.IsEnableCamera;
			}
			if (p1.MotionName.Length != 0)
			{
				MotionName = p1.MotionName;
			}
			if (p1.EffectId != 0)
			{
				EffectId = p1.EffectId;
			}
			if (p1.IsEnableUI)
			{
				IsEnableUI = p1.IsEnableUI;
			}
			if (p1.Sound.Length != 0)
			{
				Sound = p1.Sound;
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
				IsEnableCamera = p1.ReadBool();
				break;
			case 34u:
				MotionName = string.Intern(p1.ReadString());
				break;
			case 40u:
				EffectId = p1.ReadInt32();
				break;
			case 48u:
				IsEnableUI = p1.ReadBool();
				break;
			case 58u:
				Sound = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
