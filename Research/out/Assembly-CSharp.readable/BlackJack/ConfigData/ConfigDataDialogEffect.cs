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
	public ConfigDataDialogEffect(ConfigDataDialogEffect p1)
		: this()
	{
		ID_ = p1.ID_;
		LayerIndex_ = p1.LayerIndex_;
		Path_ = p1.Path_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataDialogEffect Clone()
	{
		return new ConfigDataDialogEffect(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataDialogEffect);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataDialogEffect p1)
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
		if (LayerIndex != p1.LayerIndex)
		{
			return false;
		}
		if (Path != p1.Path)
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		if (LayerIndex != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(LayerIndex);
		}
		if (Path.Length != 0)
		{
			p1.WriteRawTag(34);
			p1.WriteString(Path);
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
	public void MergeFrom(ConfigDataDialogEffect p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.LayerIndex != 0)
			{
				LayerIndex = p1.LayerIndex;
			}
			if (p1.Path.Length != 0)
			{
				Path = p1.Path;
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
				LayerIndex = p1.ReadInt32();
				break;
			case 34u:
				Path = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
