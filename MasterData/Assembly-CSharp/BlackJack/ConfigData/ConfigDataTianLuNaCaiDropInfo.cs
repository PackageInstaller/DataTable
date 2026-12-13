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
	public ConfigDataTianLuNaCaiDropInfo(ConfigDataTianLuNaCaiDropInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		Hp_ = _1.Hp_;
		Speed_ = _1.Speed_;
		CollectedEffect_ = _1.CollectedEffect_;
		CollectedValue_ = _1.CollectedValue_;
		Score_ = _1.Score_;
		SoundEffect_ = _1.SoundEffect_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataTianLuNaCaiDropInfo Clone()
	{
		return new ConfigDataTianLuNaCaiDropInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataTianLuNaCaiDropInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataTianLuNaCaiDropInfo _1)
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
		if (Hp != _1.Hp)
		{
			return false;
		}
		if (Speed != _1.Speed)
		{
			return false;
		}
		if (CollectedEffect != _1.CollectedEffect)
		{
			return false;
		}
		if (CollectedValue != _1.CollectedValue)
		{
			return false;
		}
		if (Score != _1.Score)
		{
			return false;
		}
		if (SoundEffect != _1.SoundEffect)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (Hp != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(Hp);
		}
		if (Speed != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(Speed);
		}
		if (CollectedEffect != CollectedEffectType.CollectedEffectType_Unknow)
		{
			_1.WriteRawTag(40);
			_1.WriteEnum((int)CollectedEffect);
		}
		if (CollectedValue != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(CollectedValue);
		}
		if (Score != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteInt32(Score);
		}
		if (SoundEffect.Length != 0)
		{
			_1.WriteRawTag(66);
			_1.WriteString(SoundEffect);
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
	public void MergeFrom(ConfigDataTianLuNaCaiDropInfo _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.Hp != 0)
			{
				Hp = _1.Hp;
			}
			if (_1.Speed != 0)
			{
				Speed = _1.Speed;
			}
			if (_1.CollectedEffect != CollectedEffectType.CollectedEffectType_Unknow)
			{
				CollectedEffect = _1.CollectedEffect;
			}
			if (_1.CollectedValue != 0)
			{
				CollectedValue = _1.CollectedValue;
			}
			if (_1.Score != 0)
			{
				Score = _1.Score;
			}
			if (_1.SoundEffect.Length != 0)
			{
				SoundEffect = _1.SoundEffect;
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
				Hp = _1.ReadInt32();
				break;
			case 32u:
				Speed = _1.ReadInt32();
				break;
			case 40u:
				CollectedEffect_ = (CollectedEffectType)_1.ReadEnum();
				break;
			case 48u:
				CollectedValue = _1.ReadInt32();
				break;
			case 56u:
				Score = _1.ReadInt32();
				break;
			case 66u:
				SoundEffect = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
