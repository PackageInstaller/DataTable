using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataActorSignInfo : IMessage<ConfigDataActorSignInfo>, IMessage, IEquatable<ConfigDataActorSignInfo>, IDeepCloneable<ConfigDataActorSignInfo>
{
	private static readonly MessageParser<ConfigDataActorSignInfo> _parser = new MessageParser<ConfigDataActorSignInfo>(() => new ConfigDataActorSignInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int NormalIconPathFieldNumber = 3;

	private string NormalIconPath_ = "";

	public const int LLRIconPathFieldNumber = 4;

	private string LLRIconPath_ = "";

	public const int RectIconPathFieldNumber = 5;

	private string RectIconPath_ = "";

	public const int NormalSignIconPathFieldNumber = 6;

	private string NormalSignIconPath_ = "";

	public const int SmallRectIconPathFieldNumber = 7;

	private string SmallRectIconPath_ = "";

	public const int EscortBgRectIconPathFieldNumber = 8;

	private string EscortBgRectIconPath_ = "";

	public const int NameStrKeyFieldNumber = 9;

	private string NameStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataActorSignInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataActorSignInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string NormalIconPath
	{
		get
		{
			return NormalIconPath_;
		}
		set
		{
			NormalIconPath_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string LLRIconPath
	{
		get
		{
			return LLRIconPath_;
		}
		set
		{
			LLRIconPath_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string RectIconPath
	{
		get
		{
			return RectIconPath_;
		}
		set
		{
			RectIconPath_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string NormalSignIconPath
	{
		get
		{
			return NormalSignIconPath_;
		}
		set
		{
			NormalSignIconPath_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string SmallRectIconPath
	{
		get
		{
			return SmallRectIconPath_;
		}
		set
		{
			SmallRectIconPath_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string EscortBgRectIconPath
	{
		get
		{
			return EscortBgRectIconPath_;
		}
		set
		{
			EscortBgRectIconPath_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string NameStrKey
	{
		get
		{
			return NameStrKey_;
		}
		set
		{
			NameStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string Name => ConfigDataUtils._0024kGb(NameStrKey);

	[DebuggerNonUserCode]
	public ConfigDataActorSignInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataActorSignInfo(ConfigDataActorSignInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		NormalIconPath_ = _1.NormalIconPath_;
		LLRIconPath_ = _1.LLRIconPath_;
		RectIconPath_ = _1.RectIconPath_;
		NormalSignIconPath_ = _1.NormalSignIconPath_;
		SmallRectIconPath_ = _1.SmallRectIconPath_;
		EscortBgRectIconPath_ = _1.EscortBgRectIconPath_;
		NameStrKey_ = _1.NameStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataActorSignInfo Clone()
	{
		return new ConfigDataActorSignInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataActorSignInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataActorSignInfo _1)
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
		if (NormalIconPath != _1.NormalIconPath)
		{
			return false;
		}
		if (LLRIconPath != _1.LLRIconPath)
		{
			return false;
		}
		if (RectIconPath != _1.RectIconPath)
		{
			return false;
		}
		if (NormalSignIconPath != _1.NormalSignIconPath)
		{
			return false;
		}
		if (SmallRectIconPath != _1.SmallRectIconPath)
		{
			return false;
		}
		if (EscortBgRectIconPath != _1.EscortBgRectIconPath)
		{
			return false;
		}
		if (NameStrKey != _1.NameStrKey)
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
		if (NormalIconPath.Length != 0)
		{
			num ^= NormalIconPath.GetHashCode();
		}
		if (LLRIconPath.Length != 0)
		{
			num ^= LLRIconPath.GetHashCode();
		}
		if (RectIconPath.Length != 0)
		{
			num ^= RectIconPath.GetHashCode();
		}
		if (NormalSignIconPath.Length != 0)
		{
			num ^= NormalSignIconPath.GetHashCode();
		}
		if (SmallRectIconPath.Length != 0)
		{
			num ^= SmallRectIconPath.GetHashCode();
		}
		if (EscortBgRectIconPath.Length != 0)
		{
			num ^= EscortBgRectIconPath.GetHashCode();
		}
		if (NameStrKey.Length != 0)
		{
			num ^= NameStrKey.GetHashCode();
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
		if (NormalIconPath.Length != 0)
		{
			_1.WriteRawTag(26);
			_1.WriteString(NormalIconPath);
		}
		if (LLRIconPath.Length != 0)
		{
			_1.WriteRawTag(34);
			_1.WriteString(LLRIconPath);
		}
		if (RectIconPath.Length != 0)
		{
			_1.WriteRawTag(42);
			_1.WriteString(RectIconPath);
		}
		if (NormalSignIconPath.Length != 0)
		{
			_1.WriteRawTag(50);
			_1.WriteString(NormalSignIconPath);
		}
		if (SmallRectIconPath.Length != 0)
		{
			_1.WriteRawTag(58);
			_1.WriteString(SmallRectIconPath);
		}
		if (EscortBgRectIconPath.Length != 0)
		{
			_1.WriteRawTag(66);
			_1.WriteString(EscortBgRectIconPath);
		}
		if (NameStrKey.Length != 0)
		{
			_1.WriteRawTag(74);
			_1.WriteString(NameStrKey);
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
		if (NormalIconPath.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NormalIconPath);
		}
		if (LLRIconPath.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(LLRIconPath);
		}
		if (RectIconPath.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(RectIconPath);
		}
		if (NormalSignIconPath.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NormalSignIconPath);
		}
		if (SmallRectIconPath.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(SmallRectIconPath);
		}
		if (EscortBgRectIconPath.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(EscortBgRectIconPath);
		}
		if (NameStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NameStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataActorSignInfo _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.NormalIconPath.Length != 0)
			{
				NormalIconPath = _1.NormalIconPath;
			}
			if (_1.LLRIconPath.Length != 0)
			{
				LLRIconPath = _1.LLRIconPath;
			}
			if (_1.RectIconPath.Length != 0)
			{
				RectIconPath = _1.RectIconPath;
			}
			if (_1.NormalSignIconPath.Length != 0)
			{
				NormalSignIconPath = _1.NormalSignIconPath;
			}
			if (_1.SmallRectIconPath.Length != 0)
			{
				SmallRectIconPath = _1.SmallRectIconPath;
			}
			if (_1.EscortBgRectIconPath.Length != 0)
			{
				EscortBgRectIconPath = _1.EscortBgRectIconPath;
			}
			if (_1.NameStrKey.Length != 0)
			{
				NameStrKey = _1.NameStrKey;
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
				NormalIconPath = string.Intern(_1.ReadString());
				break;
			case 34u:
				LLRIconPath = string.Intern(_1.ReadString());
				break;
			case 42u:
				RectIconPath = string.Intern(_1.ReadString());
				break;
			case 50u:
				NormalSignIconPath = string.Intern(_1.ReadString());
				break;
			case 58u:
				SmallRectIconPath = string.Intern(_1.ReadString());
				break;
			case 66u:
				EscortBgRectIconPath = string.Intern(_1.ReadString());
				break;
			case 74u:
				NameStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
