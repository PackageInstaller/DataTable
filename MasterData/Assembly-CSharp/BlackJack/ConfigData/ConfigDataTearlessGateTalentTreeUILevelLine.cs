using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataTearlessGateTalentTreeUILevelLine : IMessage<ConfigDataTearlessGateTalentTreeUILevelLine>, IMessage, IEquatable<ConfigDataTearlessGateTalentTreeUILevelLine>, IDeepCloneable<ConfigDataTearlessGateTalentTreeUILevelLine>
{
	private static readonly MessageParser<ConfigDataTearlessGateTalentTreeUILevelLine> _parser = new MessageParser<ConfigDataTearlessGateTalentTreeUILevelLine>(() => new ConfigDataTearlessGateTalentTreeUILevelLine());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int UIPathFieldNumber = 3;

	private string UIPath_ = "";

	public const int GreyStateNameFieldNumber = 4;

	private string GreyStateName_ = "";

	public const int LightStateNameFieldNumber = 5;

	private string LightStateName_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataTearlessGateTalentTreeUILevelLine> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataTearlessGateTalentTreeUILevelLineReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string UIPath
	{
		get
		{
			return UIPath_;
		}
		set
		{
			UIPath_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string GreyStateName
	{
		get
		{
			return GreyStateName_;
		}
		set
		{
			GreyStateName_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string LightStateName
	{
		get
		{
			return LightStateName_;
		}
		set
		{
			LightStateName_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataTearlessGateTalentTreeUILevelLine()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataTearlessGateTalentTreeUILevelLine(ConfigDataTearlessGateTalentTreeUILevelLine p1)
		: this()
	{
		ID_ = p1.ID_;
		UIPath_ = p1.UIPath_;
		GreyStateName_ = p1.GreyStateName_;
		LightStateName_ = p1.LightStateName_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataTearlessGateTalentTreeUILevelLine Clone()
	{
		return new ConfigDataTearlessGateTalentTreeUILevelLine(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataTearlessGateTalentTreeUILevelLine);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataTearlessGateTalentTreeUILevelLine p1)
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
		if (UIPath != p1.UIPath)
		{
			return false;
		}
		if (GreyStateName != p1.GreyStateName)
		{
			return false;
		}
		if (LightStateName != p1.LightStateName)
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
		if (UIPath.Length != 0)
		{
			num ^= UIPath.GetHashCode();
		}
		if (GreyStateName.Length != 0)
		{
			num ^= GreyStateName.GetHashCode();
		}
		if (LightStateName.Length != 0)
		{
			num ^= LightStateName.GetHashCode();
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
		if (UIPath.Length != 0)
		{
			p1.WriteRawTag(26);
			p1.WriteString(UIPath);
		}
		if (GreyStateName.Length != 0)
		{
			p1.WriteRawTag(34);
			p1.WriteString(GreyStateName);
		}
		if (LightStateName.Length != 0)
		{
			p1.WriteRawTag(42);
			p1.WriteString(LightStateName);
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
		if (UIPath.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(UIPath);
		}
		if (GreyStateName.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(GreyStateName);
		}
		if (LightStateName.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(LightStateName);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataTearlessGateTalentTreeUILevelLine p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.UIPath.Length != 0)
			{
				UIPath = p1.UIPath;
			}
			if (p1.GreyStateName.Length != 0)
			{
				GreyStateName = p1.GreyStateName;
			}
			if (p1.LightStateName.Length != 0)
			{
				LightStateName = p1.LightStateName;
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
			case 26u:
				UIPath = string.Intern(p1.ReadString());
				break;
			case 34u:
				GreyStateName = string.Intern(p1.ReadString());
				break;
			case 42u:
				LightStateName = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
