using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataUnrealSeaCTriditionalStyleMapPointInfo : IMessage<ConfigDataUnrealSeaCTriditionalStyleMapPointInfo>, IMessage, IEquatable<ConfigDataUnrealSeaCTriditionalStyleMapPointInfo>, IDeepCloneable<ConfigDataUnrealSeaCTriditionalStyleMapPointInfo>
{
	private static readonly MessageParser<ConfigDataUnrealSeaCTriditionalStyleMapPointInfo> _parser = new MessageParser<ConfigDataUnrealSeaCTriditionalStyleMapPointInfo>(() => new ConfigDataUnrealSeaCTriditionalStyleMapPointInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int DummyNameFieldNumber = 3;

	private string DummyName_ = "";

	public const int CameraPointNameFieldNumber = 4;

	private string CameraPointName_ = "";

	public const int SelectFxNameFieldNumber = 5;

	private string SelectFxName_ = "";

	public const int AttentionFxNameFieldNumber = 6;

	private string AttentionFxName_ = "";

	public const int MapPointNameStrKeyFieldNumber = 7;

	private string MapPointNameStrKey_ = "";

	public const int GroupNameStrKeyFieldNumber = 8;

	private string GroupNameStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataUnrealSeaCTriditionalStyleMapPointInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataUnrealSeaCTriditionalStyleMapPointInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string DummyName
	{
		get
		{
			return DummyName_;
		}
		set
		{
			DummyName_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string CameraPointName
	{
		get
		{
			return CameraPointName_;
		}
		set
		{
			CameraPointName_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string SelectFxName
	{
		get
		{
			return SelectFxName_;
		}
		set
		{
			SelectFxName_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string AttentionFxName
	{
		get
		{
			return AttentionFxName_;
		}
		set
		{
			AttentionFxName_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string MapPointNameStrKey
	{
		get
		{
			return MapPointNameStrKey_;
		}
		set
		{
			MapPointNameStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string MapPointName => ConfigDataUtils._0024kGb(MapPointNameStrKey);

	[DebuggerNonUserCode]
	public string GroupNameStrKey
	{
		get
		{
			return GroupNameStrKey_;
		}
		set
		{
			GroupNameStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string GroupName => ConfigDataUtils._0024kGb(GroupNameStrKey);

	[DebuggerNonUserCode]
	public ConfigDataUnrealSeaCTriditionalStyleMapPointInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataUnrealSeaCTriditionalStyleMapPointInfo(ConfigDataUnrealSeaCTriditionalStyleMapPointInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		DummyName_ = _1.DummyName_;
		CameraPointName_ = _1.CameraPointName_;
		SelectFxName_ = _1.SelectFxName_;
		AttentionFxName_ = _1.AttentionFxName_;
		MapPointNameStrKey_ = _1.MapPointNameStrKey_;
		GroupNameStrKey_ = _1.GroupNameStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataUnrealSeaCTriditionalStyleMapPointInfo Clone()
	{
		return new ConfigDataUnrealSeaCTriditionalStyleMapPointInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataUnrealSeaCTriditionalStyleMapPointInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataUnrealSeaCTriditionalStyleMapPointInfo _1)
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
		if (DummyName != _1.DummyName)
		{
			return false;
		}
		if (CameraPointName != _1.CameraPointName)
		{
			return false;
		}
		if (SelectFxName != _1.SelectFxName)
		{
			return false;
		}
		if (AttentionFxName != _1.AttentionFxName)
		{
			return false;
		}
		if (MapPointNameStrKey != _1.MapPointNameStrKey)
		{
			return false;
		}
		if (GroupNameStrKey != _1.GroupNameStrKey)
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
		if (DummyName.Length != 0)
		{
			num ^= DummyName.GetHashCode();
		}
		if (CameraPointName.Length != 0)
		{
			num ^= CameraPointName.GetHashCode();
		}
		if (SelectFxName.Length != 0)
		{
			num ^= SelectFxName.GetHashCode();
		}
		if (AttentionFxName.Length != 0)
		{
			num ^= AttentionFxName.GetHashCode();
		}
		if (MapPointNameStrKey.Length != 0)
		{
			num ^= MapPointNameStrKey.GetHashCode();
		}
		if (GroupNameStrKey.Length != 0)
		{
			num ^= GroupNameStrKey.GetHashCode();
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
		if (DummyName.Length != 0)
		{
			_1.WriteRawTag(26);
			_1.WriteString(DummyName);
		}
		if (CameraPointName.Length != 0)
		{
			_1.WriteRawTag(34);
			_1.WriteString(CameraPointName);
		}
		if (SelectFxName.Length != 0)
		{
			_1.WriteRawTag(42);
			_1.WriteString(SelectFxName);
		}
		if (AttentionFxName.Length != 0)
		{
			_1.WriteRawTag(50);
			_1.WriteString(AttentionFxName);
		}
		if (MapPointNameStrKey.Length != 0)
		{
			_1.WriteRawTag(58);
			_1.WriteString(MapPointNameStrKey);
		}
		if (GroupNameStrKey.Length != 0)
		{
			_1.WriteRawTag(66);
			_1.WriteString(GroupNameStrKey);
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
		if (DummyName.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DummyName);
		}
		if (CameraPointName.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(CameraPointName);
		}
		if (SelectFxName.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(SelectFxName);
		}
		if (AttentionFxName.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(AttentionFxName);
		}
		if (MapPointNameStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(MapPointNameStrKey);
		}
		if (GroupNameStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(GroupNameStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataUnrealSeaCTriditionalStyleMapPointInfo _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.DummyName.Length != 0)
			{
				DummyName = _1.DummyName;
			}
			if (_1.CameraPointName.Length != 0)
			{
				CameraPointName = _1.CameraPointName;
			}
			if (_1.SelectFxName.Length != 0)
			{
				SelectFxName = _1.SelectFxName;
			}
			if (_1.AttentionFxName.Length != 0)
			{
				AttentionFxName = _1.AttentionFxName;
			}
			if (_1.MapPointNameStrKey.Length != 0)
			{
				MapPointNameStrKey = _1.MapPointNameStrKey;
			}
			if (_1.GroupNameStrKey.Length != 0)
			{
				GroupNameStrKey = _1.GroupNameStrKey;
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
				DummyName = string.Intern(_1.ReadString());
				break;
			case 34u:
				CameraPointName = string.Intern(_1.ReadString());
				break;
			case 42u:
				SelectFxName = string.Intern(_1.ReadString());
				break;
			case 50u:
				AttentionFxName = string.Intern(_1.ReadString());
				break;
			case 58u:
				MapPointNameStrKey = string.Intern(_1.ReadString());
				break;
			case 66u:
				GroupNameStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
