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
	public ConfigDataSkillAnnounce(ConfigDataSkillAnnounce _1)
		: this()
	{
		ID_ = _1.ID_;
		IsEnableCamera_ = _1.IsEnableCamera_;
		MotionName_ = _1.MotionName_;
		EffectId_ = _1.EffectId_;
		IsEnableUI_ = _1.IsEnableUI_;
		Sound_ = _1.Sound_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataSkillAnnounce Clone()
	{
		return new ConfigDataSkillAnnounce(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataSkillAnnounce);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataSkillAnnounce _1)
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
		if (IsEnableCamera != _1.IsEnableCamera)
		{
			return false;
		}
		if (MotionName != _1.MotionName)
		{
			return false;
		}
		if (EffectId != _1.EffectId)
		{
			return false;
		}
		if (IsEnableUI != _1.IsEnableUI)
		{
			return false;
		}
		if (Sound != _1.Sound)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (IsEnableCamera)
		{
			_1.WriteRawTag(24);
			_1.WriteBool(IsEnableCamera);
		}
		if (MotionName.Length != 0)
		{
			_1.WriteRawTag(34);
			_1.WriteString(MotionName);
		}
		if (EffectId != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(EffectId);
		}
		if (IsEnableUI)
		{
			_1.WriteRawTag(48);
			_1.WriteBool(IsEnableUI);
		}
		if (Sound.Length != 0)
		{
			_1.WriteRawTag(58);
			_1.WriteString(Sound);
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
	public void MergeFrom(ConfigDataSkillAnnounce _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.IsEnableCamera)
			{
				IsEnableCamera = _1.IsEnableCamera;
			}
			if (_1.MotionName.Length != 0)
			{
				MotionName = _1.MotionName;
			}
			if (_1.EffectId != 0)
			{
				EffectId = _1.EffectId;
			}
			if (_1.IsEnableUI)
			{
				IsEnableUI = _1.IsEnableUI;
			}
			if (_1.Sound.Length != 0)
			{
				Sound = _1.Sound;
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
				IsEnableCamera = _1.ReadBool();
				break;
			case 34u:
				MotionName = string.Intern(_1.ReadString());
				break;
			case 40u:
				EffectId = _1.ReadInt32();
				break;
			case 48u:
				IsEnableUI = _1.ReadBool();
				break;
			case 58u:
				Sound = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
