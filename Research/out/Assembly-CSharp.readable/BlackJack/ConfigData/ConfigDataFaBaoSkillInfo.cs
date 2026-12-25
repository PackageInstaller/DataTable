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

	public string UnLockTips => ConfigDataUtils._0024Shb(UnLockTipKey);

	[DebuggerNonUserCode]
	public ConfigDataFaBaoSkillInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataFaBaoSkillInfo(ConfigDataFaBaoSkillInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		InitialSkillCD_ = p1.InitialSkillCD_;
		SkillEnergyCost_ = p1.SkillEnergyCost_;
		UnLockTipKey_ = p1.UnLockTipKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataFaBaoSkillInfo Clone()
	{
		return new ConfigDataFaBaoSkillInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataFaBaoSkillInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataFaBaoSkillInfo p1)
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
		if (InitialSkillCD != p1.InitialSkillCD)
		{
			return false;
		}
		if (SkillEnergyCost != p1.SkillEnergyCost)
		{
			return false;
		}
		if (UnLockTipKey != p1.UnLockTipKey)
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		if (InitialSkillCD != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(InitialSkillCD);
		}
		if (SkillEnergyCost != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(SkillEnergyCost);
		}
		if (UnLockTipKey.Length != 0)
		{
			p1.WriteRawTag(42);
			p1.WriteString(UnLockTipKey);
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
	public void MergeFrom(ConfigDataFaBaoSkillInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.InitialSkillCD != 0)
			{
				InitialSkillCD = p1.InitialSkillCD;
			}
			if (p1.SkillEnergyCost != 0)
			{
				SkillEnergyCost = p1.SkillEnergyCost;
			}
			if (p1.UnLockTipKey.Length != 0)
			{
				UnLockTipKey = p1.UnLockTipKey;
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
				InitialSkillCD = p1.ReadInt32();
				break;
			case 32u:
				SkillEnergyCost = p1.ReadInt32();
				break;
			case 42u:
				UnLockTipKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
