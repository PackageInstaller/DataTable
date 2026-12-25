using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataTianLuNaCaiDropInfo : IMessage<ConfigDataTianLuNaCaiDropInfo>, IMessage, IEquatable<ConfigDataTianLuNaCaiDropInfo>, IDeepCloneable<ConfigDataTianLuNaCaiDropInfo>
{
	private static readonly MessageParser<ConfigDataTianLuNaCaiDropInfo> _parser = new MessageParser<ConfigDataTianLuNaCaiDropInfo>(() => new ConfigDataTianLuNaCaiDropInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int HpFieldNumber = 3;

	private int Hp_;

	public const int SpeedFieldNumber = 4;

	private int Speed_;

	public const int CollectedEffectFieldNumber = 5;

	private CollectedEffectType CollectedEffect_;

	public const int CollectedValueFieldNumber = 6;

	private int CollectedValue_;

	public const int ScoreFieldNumber = 7;

	private int Score_;

	public const int SoundEffectFieldNumber = 8;

	private string SoundEffect_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataTianLuNaCaiDropInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataTianLuNaCaiDropInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int Hp
	{
		get
		{
			return Hp_;
		}
		set
		{
			Hp_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Speed
	{
		get
		{
			return Speed_;
		}
		set
		{
			Speed_ = value;
		}
	}

	[DebuggerNonUserCode]
	public CollectedEffectType CollectedEffect
	{
		get
		{
			return CollectedEffect_;
		}
		set
		{
			CollectedEffect_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int CollectedValue
	{
		get
		{
			return CollectedValue_;
		}
		set
		{
			CollectedValue_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Score
	{
		get
		{
			return Score_;
		}
		set
		{
			Score_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string SoundEffect
	{
		get
		{
			return SoundEffect_;
		}
		set
		{
			SoundEffect_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataTianLuNaCaiDropInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataTianLuNaCaiDropInfo(ConfigDataTianLuNaCaiDropInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		Hp_ = p1.Hp_;
		Speed_ = p1.Speed_;
		CollectedEffect_ = p1.CollectedEffect_;
		CollectedValue_ = p1.CollectedValue_;
		Score_ = p1.Score_;
		SoundEffect_ = p1.SoundEffect_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataTianLuNaCaiDropInfo Clone()
	{
		return new ConfigDataTianLuNaCaiDropInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataTianLuNaCaiDropInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataTianLuNaCaiDropInfo p1)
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
		if (Hp != p1.Hp)
		{
			return false;
		}
		if (Speed != p1.Speed)
		{
			return false;
		}
		if (CollectedEffect != p1.CollectedEffect)
		{
			return false;
		}
		if (CollectedValue != p1.CollectedValue)
		{
			return false;
		}
		if (Score != p1.Score)
		{
			return false;
		}
		if (SoundEffect != p1.SoundEffect)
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
		if (Hp != 0)
		{
			num ^= Hp.GetHashCode();
		}
		if (Speed != 0)
		{
			num ^= Speed.GetHashCode();
		}
		if (CollectedEffect != CollectedEffectType.CollectedEffectType_Unknow)
		{
			num ^= CollectedEffect.GetHashCode();
		}
		if (CollectedValue != 0)
		{
			num ^= CollectedValue.GetHashCode();
		}
		if (Score != 0)
		{
			num ^= Score.GetHashCode();
		}
		if (SoundEffect.Length != 0)
		{
			num ^= SoundEffect.GetHashCode();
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
		if (Hp != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(Hp);
		}
		if (Speed != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(Speed);
		}
		if (CollectedEffect != CollectedEffectType.CollectedEffectType_Unknow)
		{
			p1.WriteRawTag(40);
			p1.WriteEnum((int)CollectedEffect);
		}
		if (CollectedValue != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(CollectedValue);
		}
		if (Score != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(Score);
		}
		if (SoundEffect.Length != 0)
		{
			p1.WriteRawTag(66);
			p1.WriteString(SoundEffect);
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
		if (Hp != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Hp);
		}
		if (Speed != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Speed);
		}
		if (CollectedEffect != CollectedEffectType.CollectedEffectType_Unknow)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)CollectedEffect);
		}
		if (CollectedValue != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CollectedValue);
		}
		if (Score != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Score);
		}
		if (SoundEffect.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(SoundEffect);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataTianLuNaCaiDropInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.Hp != 0)
			{
				Hp = p1.Hp;
			}
			if (p1.Speed != 0)
			{
				Speed = p1.Speed;
			}
			if (p1.CollectedEffect != CollectedEffectType.CollectedEffectType_Unknow)
			{
				CollectedEffect = p1.CollectedEffect;
			}
			if (p1.CollectedValue != 0)
			{
				CollectedValue = p1.CollectedValue;
			}
			if (p1.Score != 0)
			{
				Score = p1.Score;
			}
			if (p1.SoundEffect.Length != 0)
			{
				SoundEffect = p1.SoundEffect;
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
				Hp = p1.ReadInt32();
				break;
			case 32u:
				Speed = p1.ReadInt32();
				break;
			case 40u:
				CollectedEffect_ = (CollectedEffectType)p1.ReadEnum();
				break;
			case 48u:
				CollectedValue = p1.ReadInt32();
				break;
			case 56u:
				Score = p1.ReadInt32();
				break;
			case 66u:
				SoundEffect = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
