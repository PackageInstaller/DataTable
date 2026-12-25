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

	public string MapPointName => ConfigDataUtils._0024Shb(MapPointNameStrKey);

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

	public string GroupName => ConfigDataUtils._0024Shb(GroupNameStrKey);

	[DebuggerNonUserCode]
	public ConfigDataUnrealSeaCTriditionalStyleMapPointInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataUnrealSeaCTriditionalStyleMapPointInfo(ConfigDataUnrealSeaCTriditionalStyleMapPointInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		DummyName_ = p1.DummyName_;
		CameraPointName_ = p1.CameraPointName_;
		SelectFxName_ = p1.SelectFxName_;
		AttentionFxName_ = p1.AttentionFxName_;
		MapPointNameStrKey_ = p1.MapPointNameStrKey_;
		GroupNameStrKey_ = p1.GroupNameStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataUnrealSeaCTriditionalStyleMapPointInfo Clone()
	{
		return new ConfigDataUnrealSeaCTriditionalStyleMapPointInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataUnrealSeaCTriditionalStyleMapPointInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataUnrealSeaCTriditionalStyleMapPointInfo p1)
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
		if (DummyName != p1.DummyName)
		{
			return false;
		}
		if (CameraPointName != p1.CameraPointName)
		{
			return false;
		}
		if (SelectFxName != p1.SelectFxName)
		{
			return false;
		}
		if (AttentionFxName != p1.AttentionFxName)
		{
			return false;
		}
		if (MapPointNameStrKey != p1.MapPointNameStrKey)
		{
			return false;
		}
		if (GroupNameStrKey != p1.GroupNameStrKey)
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		if (DummyName.Length != 0)
		{
			p1.WriteRawTag(26);
			p1.WriteString(DummyName);
		}
		if (CameraPointName.Length != 0)
		{
			p1.WriteRawTag(34);
			p1.WriteString(CameraPointName);
		}
		if (SelectFxName.Length != 0)
		{
			p1.WriteRawTag(42);
			p1.WriteString(SelectFxName);
		}
		if (AttentionFxName.Length != 0)
		{
			p1.WriteRawTag(50);
			p1.WriteString(AttentionFxName);
		}
		if (MapPointNameStrKey.Length != 0)
		{
			p1.WriteRawTag(58);
			p1.WriteString(MapPointNameStrKey);
		}
		if (GroupNameStrKey.Length != 0)
		{
			p1.WriteRawTag(66);
			p1.WriteString(GroupNameStrKey);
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
	public void MergeFrom(ConfigDataUnrealSeaCTriditionalStyleMapPointInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.DummyName.Length != 0)
			{
				DummyName = p1.DummyName;
			}
			if (p1.CameraPointName.Length != 0)
			{
				CameraPointName = p1.CameraPointName;
			}
			if (p1.SelectFxName.Length != 0)
			{
				SelectFxName = p1.SelectFxName;
			}
			if (p1.AttentionFxName.Length != 0)
			{
				AttentionFxName = p1.AttentionFxName;
			}
			if (p1.MapPointNameStrKey.Length != 0)
			{
				MapPointNameStrKey = p1.MapPointNameStrKey;
			}
			if (p1.GroupNameStrKey.Length != 0)
			{
				GroupNameStrKey = p1.GroupNameStrKey;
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
				DummyName = string.Intern(p1.ReadString());
				break;
			case 34u:
				CameraPointName = string.Intern(p1.ReadString());
				break;
			case 42u:
				SelectFxName = string.Intern(p1.ReadString());
				break;
			case 50u:
				AttentionFxName = string.Intern(p1.ReadString());
				break;
			case 58u:
				MapPointNameStrKey = string.Intern(p1.ReadString());
				break;
			case 66u:
				GroupNameStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
