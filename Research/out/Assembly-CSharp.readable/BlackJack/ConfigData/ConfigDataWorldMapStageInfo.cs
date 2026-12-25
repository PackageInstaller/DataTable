using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataWorldMapStageInfo : IMessage<ConfigDataWorldMapStageInfo>, IMessage, IEquatable<ConfigDataWorldMapStageInfo>, IDeepCloneable<ConfigDataWorldMapStageInfo>
{
	private static readonly MessageParser<ConfigDataWorldMapStageInfo> _parser = new MessageParser<ConfigDataWorldMapStageInfo>(() => new ConfigDataWorldMapStageInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int GroundResFieldNumber = 3;

	private string GroundRes_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataWorldMapStageInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataWorldMapStageInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string GroundRes
	{
		get
		{
			return GroundRes_;
		}
		set
		{
			GroundRes_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataWorldMapStageInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataWorldMapStageInfo(ConfigDataWorldMapStageInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		GroundRes_ = p1.GroundRes_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataWorldMapStageInfo Clone()
	{
		return new ConfigDataWorldMapStageInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataWorldMapStageInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataWorldMapStageInfo p1)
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
		if (GroundRes != p1.GroundRes)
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
		if (GroundRes.Length != 0)
		{
			num ^= GroundRes.GetHashCode();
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
		if (GroundRes.Length != 0)
		{
			p1.WriteRawTag(26);
			p1.WriteString(GroundRes);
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
		if (GroundRes.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(GroundRes);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataWorldMapStageInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.GroundRes.Length != 0)
			{
				GroundRes = p1.GroundRes;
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
				GroundRes = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
