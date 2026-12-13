using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataFaBaoSkillInfo : IMessage<ConfigDataFaBaoSkillInfo>, IMessage, IEquatable<ConfigDataFaBaoSkillInfo>, IDeepCloneable<ConfigDataFaBaoSkillInfo>
{
	private static readonly MessageParser<ConfigDataFaBaoSkillInfo> _parser = new MessageParser<ConfigDataFaBaoSkillInfo>(() => new ConfigDataFaBaoSkillInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int InitialSkillCDFieldNumber = 3;

	private int InitialSkillCD_;

	public const int SkillEnergyCostFieldNumber = 4;

	private int SkillEnergyCost_;

	public const int UnLockTipKeyFieldNumber = 5;

	private string UnLockTipKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataFaBaoSkillInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataFaBaoSkillInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int InitialSkillCD
	{
		get
		{
			return InitialSkillCD_;
		}
		set
		{
			InitialSkillCD_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SkillEnergyCost
	{
		get
		{
			return SkillEnergyCost_;
		}
		set
		{
			SkillEnergyCost_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string UnLockTipKey
	{
		get
		{
			return UnLockTipKey_;
		}
		set
		{
			UnLockTipKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string UnLockTips => ConfigDataUtils._0024kGb(UnLockTipKey);

	[DebuggerNonUserCode]
	public ConfigDataFaBaoSkillInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataFaBaoSkillInfo(ConfigDataFaBaoSkillInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		InitialSkillCD_ = _1.InitialSkillCD_;
		SkillEnergyCost_ = _1.SkillEnergyCost_;
		UnLockTipKey_ = _1.UnLockTipKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataFaBaoSkillInfo Clone()
	{
		return new ConfigDataFaBaoSkillInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataFaBaoSkillInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataFaBaoSkillInfo _1)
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
		if (InitialSkillCD != _1.InitialSkillCD)
		{
			return false;
		}
		if (SkillEnergyCost != _1.SkillEnergyCost)
		{
			return false;
		}
		if (UnLockTipKey != _1.UnLockTipKey)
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
		if (InitialSkillCD != 0)
		{
			num ^= InitialSkillCD.GetHashCode();
		}
		if (SkillEnergyCost != 0)
		{
			num ^= SkillEnergyCost.GetHashCode();
		}
		if (UnLockTipKey.Length != 0)
		{
			num ^= UnLockTipKey.GetHashCode();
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
		if (InitialSkillCD != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(InitialSkillCD);
		}
		if (SkillEnergyCost != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(SkillEnergyCost);
		}
		if (UnLockTipKey.Length != 0)
		{
			_1.WriteRawTag(42);
			_1.WriteString(UnLockTipKey);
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
		if (InitialSkillCD != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(InitialSkillCD);
		}
		if (SkillEnergyCost != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SkillEnergyCost);
		}
		if (UnLockTipKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(UnLockTipKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataFaBaoSkillInfo _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.InitialSkillCD != 0)
			{
				InitialSkillCD = _1.InitialSkillCD;
			}
			if (_1.SkillEnergyCost != 0)
			{
				SkillEnergyCost = _1.SkillEnergyCost;
			}
			if (_1.UnLockTipKey.Length != 0)
			{
				UnLockTipKey = _1.UnLockTipKey;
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
				InitialSkillCD = _1.ReadInt32();
				break;
			case 32u:
				SkillEnergyCost = _1.ReadInt32();
				break;
			case 42u:
				UnLockTipKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
