using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataDialogEffect : IMessage<ConfigDataDialogEffect>, IMessage, IEquatable<ConfigDataDialogEffect>, IDeepCloneable<ConfigDataDialogEffect>
{
	private static readonly MessageParser<ConfigDataDialogEffect> _parser = new MessageParser<ConfigDataDialogEffect>(() => new ConfigDataDialogEffect());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int LayerIndexFieldNumber = 3;

	private int LayerIndex_;

	public const int PathFieldNumber = 4;

	private string Path_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataDialogEffect> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataDialogEffectReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int LayerIndex
	{
		get
		{
			return LayerIndex_;
		}
		set
		{
			LayerIndex_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string Path
	{
		get
		{
			return Path_;
		}
		set
		{
			Path_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataDialogEffect()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataDialogEffect(ConfigDataDialogEffect _1)
		: this()
	{
		ID_ = _1.ID_;
		LayerIndex_ = _1.LayerIndex_;
		Path_ = _1.Path_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataDialogEffect Clone()
	{
		return new ConfigDataDialogEffect(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataDialogEffect);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataDialogEffect _1)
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
		if (LayerIndex != _1.LayerIndex)
		{
			return false;
		}
		if (Path != _1.Path)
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
		if (LayerIndex != 0)
		{
			num ^= LayerIndex.GetHashCode();
		}
		if (Path.Length != 0)
		{
			num ^= Path.GetHashCode();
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
		if (LayerIndex != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(LayerIndex);
		}
		if (Path.Length != 0)
		{
			_1.WriteRawTag(34);
			_1.WriteString(Path);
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
		if (LayerIndex != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LayerIndex);
		}
		if (Path.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Path);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataDialogEffect _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.LayerIndex != 0)
			{
				LayerIndex = _1.LayerIndex;
			}
			if (_1.Path.Length != 0)
			{
				Path = _1.Path;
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
				LayerIndex = _1.ReadInt32();
				break;
			case 34u:
				Path = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
