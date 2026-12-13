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
	public ConfigDataTearlessGateTalentTreeUILevelLine(ConfigDataTearlessGateTalentTreeUILevelLine _1)
		: this()
	{
		ID_ = _1.ID_;
		UIPath_ = _1.UIPath_;
		GreyStateName_ = _1.GreyStateName_;
		LightStateName_ = _1.LightStateName_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataTearlessGateTalentTreeUILevelLine Clone()
	{
		return new ConfigDataTearlessGateTalentTreeUILevelLine(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataTearlessGateTalentTreeUILevelLine);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataTearlessGateTalentTreeUILevelLine _1)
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
		if (UIPath != _1.UIPath)
		{
			return false;
		}
		if (GreyStateName != _1.GreyStateName)
		{
			return false;
		}
		if (LightStateName != _1.LightStateName)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (UIPath.Length != 0)
		{
			_1.WriteRawTag(26);
			_1.WriteString(UIPath);
		}
		if (GreyStateName.Length != 0)
		{
			_1.WriteRawTag(34);
			_1.WriteString(GreyStateName);
		}
		if (LightStateName.Length != 0)
		{
			_1.WriteRawTag(42);
			_1.WriteString(LightStateName);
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
	public void MergeFrom(ConfigDataTearlessGateTalentTreeUILevelLine _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.UIPath.Length != 0)
			{
				UIPath = _1.UIPath;
			}
			if (_1.GreyStateName.Length != 0)
			{
				GreyStateName = _1.GreyStateName;
			}
			if (_1.LightStateName.Length != 0)
			{
				LightStateName = _1.LightStateName;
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
			case 26u:
				UIPath = string.Intern(_1.ReadString());
				break;
			case 34u:
				GreyStateName = string.Intern(_1.ReadString());
				break;
			case 42u:
				LightStateName = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
