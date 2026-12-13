using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataTearlessGateLevelGridBg : IMessage<ConfigDataTearlessGateLevelGridBg>, IMessage, IEquatable<ConfigDataTearlessGateLevelGridBg>, IDeepCloneable<ConfigDataTearlessGateLevelGridBg>
{
	private static readonly MessageParser<ConfigDataTearlessGateLevelGridBg> _parser = new MessageParser<ConfigDataTearlessGateLevelGridBg>(() => new ConfigDataTearlessGateLevelGridBg());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int ResFieldNumber = 3;

	private string Res_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataTearlessGateLevelGridBg> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataTearlessGateLevelGridBgReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string Res
	{
		get
		{
			return Res_;
		}
		set
		{
			Res_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataTearlessGateLevelGridBg()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataTearlessGateLevelGridBg(ConfigDataTearlessGateLevelGridBg _1)
		: this()
	{
		ID_ = _1.ID_;
		Res_ = _1.Res_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataTearlessGateLevelGridBg Clone()
	{
		return new ConfigDataTearlessGateLevelGridBg(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataTearlessGateLevelGridBg);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataTearlessGateLevelGridBg _1)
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
		if (Res != _1.Res)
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
		if (Res.Length != 0)
		{
			num ^= Res.GetHashCode();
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
		if (Res.Length != 0)
		{
			_1.WriteRawTag(26);
			_1.WriteString(Res);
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
		if (Res.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Res);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataTearlessGateLevelGridBg _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.Res.Length != 0)
			{
				Res = _1.Res;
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
				Res = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
