using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataCareerInfo : IMessage<ConfigDataCareerInfo>, IMessage, IEquatable<ConfigDataCareerInfo>, IDeepCloneable<ConfigDataCareerInfo>
{
	private static readonly MessageParser<ConfigDataCareerInfo> _parser = new MessageParser<ConfigDataCareerInfo>(() => new ConfigDataCareerInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int NormalIconPathFieldNumber = 3;

	private string NormalIconPath_ = "";

	public const int BattleIconPathFieldNumber = 4;

	private string BattleIconPath_ = "";

	public const int RectIconPathFieldNumber = 5;

	private string RectIconPath_ = "";

	public const int ShowDescInBattleFieldNumber = 6;

	private bool ShowDescInBattle_;

	public const int NameStrKeyFieldNumber = 7;

	private string NameStrKey_ = "";

	public const int DescribleStrKeyFieldNumber = 8;

	private string DescribleStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataCareerInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataCareerInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string BattleIconPath
	{
		get
		{
			return BattleIconPath_;
		}
		set
		{
			BattleIconPath_ = ProtoPreconditions.CheckNotNull(value, "value");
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
	public bool ShowDescInBattle
	{
		get
		{
			return ShowDescInBattle_;
		}
		set
		{
			ShowDescInBattle_ = value;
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

	public string Name => ConfigDataUtils._0024Shb(NameStrKey);

	[DebuggerNonUserCode]
	public string DescribleStrKey
	{
		get
		{
			return DescribleStrKey_;
		}
		set
		{
			DescribleStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string Describle => ConfigDataUtils._0024Shb(DescribleStrKey);

	[DebuggerNonUserCode]
	public ConfigDataCareerInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataCareerInfo(ConfigDataCareerInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		NormalIconPath_ = p1.NormalIconPath_;
		BattleIconPath_ = p1.BattleIconPath_;
		RectIconPath_ = p1.RectIconPath_;
		ShowDescInBattle_ = p1.ShowDescInBattle_;
		NameStrKey_ = p1.NameStrKey_;
		DescribleStrKey_ = p1.DescribleStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataCareerInfo Clone()
	{
		return new ConfigDataCareerInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataCareerInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataCareerInfo p1)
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
		if (NormalIconPath != p1.NormalIconPath)
		{
			return false;
		}
		if (BattleIconPath != p1.BattleIconPath)
		{
			return false;
		}
		if (RectIconPath != p1.RectIconPath)
		{
			return false;
		}
		if (ShowDescInBattle != p1.ShowDescInBattle)
		{
			return false;
		}
		if (NameStrKey != p1.NameStrKey)
		{
			return false;
		}
		if (DescribleStrKey != p1.DescribleStrKey)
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
		if (NormalIconPath.Length != 0)
		{
			num ^= NormalIconPath.GetHashCode();
		}
		if (BattleIconPath.Length != 0)
		{
			num ^= BattleIconPath.GetHashCode();
		}
		if (RectIconPath.Length != 0)
		{
			num ^= RectIconPath.GetHashCode();
		}
		if (ShowDescInBattle)
		{
			num ^= ShowDescInBattle.GetHashCode();
		}
		if (NameStrKey.Length != 0)
		{
			num ^= NameStrKey.GetHashCode();
		}
		if (DescribleStrKey.Length != 0)
		{
			num ^= DescribleStrKey.GetHashCode();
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
		if (NormalIconPath.Length != 0)
		{
			p1.WriteRawTag(26);
			p1.WriteString(NormalIconPath);
		}
		if (BattleIconPath.Length != 0)
		{
			p1.WriteRawTag(34);
			p1.WriteString(BattleIconPath);
		}
		if (RectIconPath.Length != 0)
		{
			p1.WriteRawTag(42);
			p1.WriteString(RectIconPath);
		}
		if (ShowDescInBattle)
		{
			p1.WriteRawTag(48);
			p1.WriteBool(ShowDescInBattle);
		}
		if (NameStrKey.Length != 0)
		{
			p1.WriteRawTag(58);
			p1.WriteString(NameStrKey);
		}
		if (DescribleStrKey.Length != 0)
		{
			p1.WriteRawTag(66);
			p1.WriteString(DescribleStrKey);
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
		if (NormalIconPath.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NormalIconPath);
		}
		if (BattleIconPath.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(BattleIconPath);
		}
		if (RectIconPath.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(RectIconPath);
		}
		if (ShowDescInBattle)
		{
			num += 2;
		}
		if (NameStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NameStrKey);
		}
		if (DescribleStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DescribleStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataCareerInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.NormalIconPath.Length != 0)
			{
				NormalIconPath = p1.NormalIconPath;
			}
			if (p1.BattleIconPath.Length != 0)
			{
				BattleIconPath = p1.BattleIconPath;
			}
			if (p1.RectIconPath.Length != 0)
			{
				RectIconPath = p1.RectIconPath;
			}
			if (p1.ShowDescInBattle)
			{
				ShowDescInBattle = p1.ShowDescInBattle;
			}
			if (p1.NameStrKey.Length != 0)
			{
				NameStrKey = p1.NameStrKey;
			}
			if (p1.DescribleStrKey.Length != 0)
			{
				DescribleStrKey = p1.DescribleStrKey;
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
				NormalIconPath = string.Intern(p1.ReadString());
				break;
			case 34u:
				BattleIconPath = string.Intern(p1.ReadString());
				break;
			case 42u:
				RectIconPath = string.Intern(p1.ReadString());
				break;
			case 48u:
				ShowDescInBattle = p1.ReadBool();
				break;
			case 58u:
				NameStrKey = string.Intern(p1.ReadString());
				break;
			case 66u:
				DescribleStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
