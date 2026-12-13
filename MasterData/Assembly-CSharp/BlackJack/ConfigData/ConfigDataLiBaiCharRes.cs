using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataLiBaiCharRes : IMessage<ConfigDataLiBaiCharRes>, IMessage, IEquatable<ConfigDataLiBaiCharRes>, IDeepCloneable<ConfigDataLiBaiCharRes>
{
	private static readonly MessageParser<ConfigDataLiBaiCharRes> _parser = new MessageParser<ConfigDataLiBaiCharRes>(() => new ConfigDataLiBaiCharRes());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int ModelResPathFieldNumber = 3;

	private string ModelResPath_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataLiBaiCharRes> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataLiBaiCharResReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string ModelResPath
	{
		get
		{
			return ModelResPath_;
		}
		set
		{
			ModelResPath_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataLiBaiCharRes()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataLiBaiCharRes(ConfigDataLiBaiCharRes _1)
		: this()
	{
		ID_ = _1.ID_;
		ModelResPath_ = _1.ModelResPath_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataLiBaiCharRes Clone()
	{
		return new ConfigDataLiBaiCharRes(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataLiBaiCharRes);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataLiBaiCharRes _1)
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
		if (ModelResPath != _1.ModelResPath)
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
		if (ModelResPath.Length != 0)
		{
			num ^= ModelResPath.GetHashCode();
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
		if (ModelResPath.Length != 0)
		{
			_1.WriteRawTag(26);
			_1.WriteString(ModelResPath);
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
		if (ModelResPath.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ModelResPath);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataLiBaiCharRes _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.ModelResPath.Length != 0)
			{
				ModelResPath = _1.ModelResPath;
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
				ModelResPath = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
