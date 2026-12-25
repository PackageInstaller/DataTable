using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataTearlessGateFaBaoFacultyMissionEffectInfo : IMessage<ConfigDataTearlessGateFaBaoFacultyMissionEffectInfo>, IMessage, IEquatable<ConfigDataTearlessGateFaBaoFacultyMissionEffectInfo>, IDeepCloneable<ConfigDataTearlessGateFaBaoFacultyMissionEffectInfo>
{
	private static readonly MessageParser<ConfigDataTearlessGateFaBaoFacultyMissionEffectInfo> _parser = new MessageParser<ConfigDataTearlessGateFaBaoFacultyMissionEffectInfo>(() => new ConfigDataTearlessGateFaBaoFacultyMissionEffectInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int EffectIdFieldNumber = 3;

	private int EffectId_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataTearlessGateFaBaoFacultyMissionEffectInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataTearlessGateFaBaoFacultyMissionEffectInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public ConfigDataTearlessGateFaBaoFacultyMissionEffectInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataTearlessGateFaBaoFacultyMissionEffectInfo(ConfigDataTearlessGateFaBaoFacultyMissionEffectInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		EffectId_ = p1.EffectId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataTearlessGateFaBaoFacultyMissionEffectInfo Clone()
	{
		return new ConfigDataTearlessGateFaBaoFacultyMissionEffectInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataTearlessGateFaBaoFacultyMissionEffectInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataTearlessGateFaBaoFacultyMissionEffectInfo p1)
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
		if (EffectId != p1.EffectId)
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
		if (EffectId != 0)
		{
			num ^= EffectId.GetHashCode();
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
		if (EffectId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(EffectId);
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
		if (EffectId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EffectId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataTearlessGateFaBaoFacultyMissionEffectInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.EffectId != 0)
			{
				EffectId = p1.EffectId;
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
				EffectId = p1.ReadInt32();
				break;
			}
		}
	}
}
