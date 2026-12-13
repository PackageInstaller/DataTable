using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataPeakArenaBattleInfo : IMessage<ConfigDataPeakArenaBattleInfo>, IMessage, IEquatable<ConfigDataPeakArenaBattleInfo>, IDeepCloneable<ConfigDataPeakArenaBattleInfo>
{
	private static readonly MessageParser<ConfigDataPeakArenaBattleInfo> _parser = new MessageParser<ConfigDataPeakArenaBattleInfo>(() => new ConfigDataPeakArenaBattleInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int BattleScene_IDFieldNumber = 3;

	private int BattleScene_ID_;

	public const int MapImageFieldNumber = 4;

	private string MapImage_ = "";

	public const int DefendCameraXFieldNumber = 5;

	private int DefendCameraX_;

	public const int DefendCameraYFieldNumber = 6;

	private int DefendCameraY_;

	public const int BanFieldNumber = 7;

	private bool Ban_;

	public const int NameStrKeyFieldNumber = 8;

	private string NameStrKey_ = "";

	public const int DescStrKeyFieldNumber = 9;

	private string DescStrKey_ = "";

	public const int WinDescStrKeyFieldNumber = 10;

	private string WinDescStrKey_ = "";

	public const int LoseDescStrKeyFieldNumber = 11;

	private string LoseDescStrKey_ = "";

	public const int MapNameStrKeyFieldNumber = 12;

	private string MapNameStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataPeakArenaBattleInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataPeakArenaBattleInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int BattleScene_ID
	{
		get
		{
			return BattleScene_ID_;
		}
		set
		{
			BattleScene_ID_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string MapImage
	{
		get
		{
			return MapImage_;
		}
		set
		{
			MapImage_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int DefendCameraX
	{
		get
		{
			return DefendCameraX_;
		}
		set
		{
			DefendCameraX_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int DefendCameraY
	{
		get
		{
			return DefendCameraY_;
		}
		set
		{
			DefendCameraY_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool Ban
	{
		get
		{
			return Ban_;
		}
		set
		{
			Ban_ = value;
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

	public string Name => ConfigDataUtils._0024MGb(NameStrKey);

	[DebuggerNonUserCode]
	public string DescStrKey
	{
		get
		{
			return DescStrKey_;
		}
		set
		{
			DescStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string Desc => ConfigDataUtils._0024MGb(DescStrKey);

	[DebuggerNonUserCode]
	public string WinDescStrKey
	{
		get
		{
			return WinDescStrKey_;
		}
		set
		{
			WinDescStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string WinDesc => ConfigDataUtils._0024MGb(WinDescStrKey);

	[DebuggerNonUserCode]
	public string LoseDescStrKey
	{
		get
		{
			return LoseDescStrKey_;
		}
		set
		{
			LoseDescStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string LoseDesc => ConfigDataUtils._0024MGb(LoseDescStrKey);

	[DebuggerNonUserCode]
	public string MapNameStrKey
	{
		get
		{
			return MapNameStrKey_;
		}
		set
		{
			MapNameStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string MapName => ConfigDataUtils._0024MGb(MapNameStrKey);

	[DebuggerNonUserCode]
	public ConfigDataPeakArenaBattleInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataPeakArenaBattleInfo(ConfigDataPeakArenaBattleInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		BattleScene_ID_ = _1.BattleScene_ID_;
		MapImage_ = _1.MapImage_;
		DefendCameraX_ = _1.DefendCameraX_;
		DefendCameraY_ = _1.DefendCameraY_;
		Ban_ = _1.Ban_;
		NameStrKey_ = _1.NameStrKey_;
		DescStrKey_ = _1.DescStrKey_;
		WinDescStrKey_ = _1.WinDescStrKey_;
		LoseDescStrKey_ = _1.LoseDescStrKey_;
		MapNameStrKey_ = _1.MapNameStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataPeakArenaBattleInfo Clone()
	{
		return new ConfigDataPeakArenaBattleInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataPeakArenaBattleInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataPeakArenaBattleInfo _1)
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
		if (BattleScene_ID != _1.BattleScene_ID)
		{
			return false;
		}
		if (MapImage != _1.MapImage)
		{
			return false;
		}
		if (DefendCameraX != _1.DefendCameraX)
		{
			return false;
		}
		if (DefendCameraY != _1.DefendCameraY)
		{
			return false;
		}
		if (Ban != _1.Ban)
		{
			return false;
		}
		if (NameStrKey != _1.NameStrKey)
		{
			return false;
		}
		if (DescStrKey != _1.DescStrKey)
		{
			return false;
		}
		if (WinDescStrKey != _1.WinDescStrKey)
		{
			return false;
		}
		if (LoseDescStrKey != _1.LoseDescStrKey)
		{
			return false;
		}
		if (MapNameStrKey != _1.MapNameStrKey)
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
		if (BattleScene_ID != 0)
		{
			num ^= BattleScene_ID.GetHashCode();
		}
		if (MapImage.Length != 0)
		{
			num ^= MapImage.GetHashCode();
		}
		if (DefendCameraX != 0)
		{
			num ^= DefendCameraX.GetHashCode();
		}
		if (DefendCameraY != 0)
		{
			num ^= DefendCameraY.GetHashCode();
		}
		if (Ban)
		{
			num ^= Ban.GetHashCode();
		}
		if (NameStrKey.Length != 0)
		{
			num ^= NameStrKey.GetHashCode();
		}
		if (DescStrKey.Length != 0)
		{
			num ^= DescStrKey.GetHashCode();
		}
		if (WinDescStrKey.Length != 0)
		{
			num ^= WinDescStrKey.GetHashCode();
		}
		if (LoseDescStrKey.Length != 0)
		{
			num ^= LoseDescStrKey.GetHashCode();
		}
		if (MapNameStrKey.Length != 0)
		{
			num ^= MapNameStrKey.GetHashCode();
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
		if (BattleScene_ID != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(BattleScene_ID);
		}
		if (MapImage.Length != 0)
		{
			_1.WriteRawTag(34);
			_1.WriteString(MapImage);
		}
		if (DefendCameraX != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(DefendCameraX);
		}
		if (DefendCameraY != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(DefendCameraY);
		}
		if (Ban)
		{
			_1.WriteRawTag(56);
			_1.WriteBool(Ban);
		}
		if (NameStrKey.Length != 0)
		{
			_1.WriteRawTag(66);
			_1.WriteString(NameStrKey);
		}
		if (DescStrKey.Length != 0)
		{
			_1.WriteRawTag(74);
			_1.WriteString(DescStrKey);
		}
		if (WinDescStrKey.Length != 0)
		{
			_1.WriteRawTag(82);
			_1.WriteString(WinDescStrKey);
		}
		if (LoseDescStrKey.Length != 0)
		{
			_1.WriteRawTag(90);
			_1.WriteString(LoseDescStrKey);
		}
		if (MapNameStrKey.Length != 0)
		{
			_1.WriteRawTag(98);
			_1.WriteString(MapNameStrKey);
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
		if (BattleScene_ID != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BattleScene_ID);
		}
		if (MapImage.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(MapImage);
		}
		if (DefendCameraX != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DefendCameraX);
		}
		if (DefendCameraY != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DefendCameraY);
		}
		if (Ban)
		{
			num += 2;
		}
		if (NameStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NameStrKey);
		}
		if (DescStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DescStrKey);
		}
		if (WinDescStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(WinDescStrKey);
		}
		if (LoseDescStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(LoseDescStrKey);
		}
		if (MapNameStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(MapNameStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataPeakArenaBattleInfo _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.BattleScene_ID != 0)
			{
				BattleScene_ID = _1.BattleScene_ID;
			}
			if (_1.MapImage.Length != 0)
			{
				MapImage = _1.MapImage;
			}
			if (_1.DefendCameraX != 0)
			{
				DefendCameraX = _1.DefendCameraX;
			}
			if (_1.DefendCameraY != 0)
			{
				DefendCameraY = _1.DefendCameraY;
			}
			if (_1.Ban)
			{
				Ban = _1.Ban;
			}
			if (_1.NameStrKey.Length != 0)
			{
				NameStrKey = _1.NameStrKey;
			}
			if (_1.DescStrKey.Length != 0)
			{
				DescStrKey = _1.DescStrKey;
			}
			if (_1.WinDescStrKey.Length != 0)
			{
				WinDescStrKey = _1.WinDescStrKey;
			}
			if (_1.LoseDescStrKey.Length != 0)
			{
				LoseDescStrKey = _1.LoseDescStrKey;
			}
			if (_1.MapNameStrKey.Length != 0)
			{
				MapNameStrKey = _1.MapNameStrKey;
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
				BattleScene_ID = _1.ReadInt32();
				break;
			case 34u:
				MapImage = string.Intern(_1.ReadString());
				break;
			case 40u:
				DefendCameraX = _1.ReadInt32();
				break;
			case 48u:
				DefendCameraY = _1.ReadInt32();
				break;
			case 56u:
				Ban = _1.ReadBool();
				break;
			case 66u:
				NameStrKey = string.Intern(_1.ReadString());
				break;
			case 74u:
				DescStrKey = string.Intern(_1.ReadString());
				break;
			case 82u:
				WinDescStrKey = string.Intern(_1.ReadString());
				break;
			case 90u:
				LoseDescStrKey = string.Intern(_1.ReadString());
				break;
			case 98u:
				MapNameStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
