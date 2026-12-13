using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataBanditInfo : IMessage<ConfigDataBanditInfo>, IMessage, IEquatable<ConfigDataBanditInfo>, IDeepCloneable<ConfigDataBanditInfo>
{
	private static readonly MessageParser<ConfigDataBanditInfo> _parser = new MessageParser<ConfigDataBanditInfo>(() => new ConfigDataBanditInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int CharIdFieldNumber = 3;

	private int CharId_;

	public const int GoldFieldNumber = 4;

	private int Gold_;

	public const int RarityFieldNumber = 5;

	private int Rarity_;

	public const int IconResourceFieldNumber = 6;

	private string IconResource_ = "";

	public const int IsBossFieldNumber = 7;

	private bool IsBoss_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataBanditInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataBanditInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int CharId
	{
		get
		{
			return CharId_;
		}
		set
		{
			CharId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Gold
	{
		get
		{
			return Gold_;
		}
		set
		{
			Gold_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Rarity
	{
		get
		{
			return Rarity_;
		}
		set
		{
			Rarity_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string IconResource
	{
		get
		{
			return IconResource_;
		}
		set
		{
			IconResource_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public bool IsBoss
	{
		get
		{
			return IsBoss_;
		}
		set
		{
			IsBoss_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataBanditInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataBanditInfo(ConfigDataBanditInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		CharId_ = _1.CharId_;
		Gold_ = _1.Gold_;
		Rarity_ = _1.Rarity_;
		IconResource_ = _1.IconResource_;
		IsBoss_ = _1.IsBoss_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataBanditInfo Clone()
	{
		return new ConfigDataBanditInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataBanditInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataBanditInfo _1)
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
		if (CharId != _1.CharId)
		{
			return false;
		}
		if (Gold != _1.Gold)
		{
			return false;
		}
		if (Rarity != _1.Rarity)
		{
			return false;
		}
		if (IconResource != _1.IconResource)
		{
			return false;
		}
		if (IsBoss != _1.IsBoss)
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
		if (CharId != 0)
		{
			num ^= CharId.GetHashCode();
		}
		if (Gold != 0)
		{
			num ^= Gold.GetHashCode();
		}
		if (Rarity != 0)
		{
			num ^= Rarity.GetHashCode();
		}
		if (IconResource.Length != 0)
		{
			num ^= IconResource.GetHashCode();
		}
		if (IsBoss)
		{
			num ^= IsBoss.GetHashCode();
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
		if (CharId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(CharId);
		}
		if (Gold != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(Gold);
		}
		if (Rarity != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(Rarity);
		}
		if (IconResource.Length != 0)
		{
			_1.WriteRawTag(50);
			_1.WriteString(IconResource);
		}
		if (IsBoss)
		{
			_1.WriteRawTag(56);
			_1.WriteBool(IsBoss);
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
		if (CharId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CharId);
		}
		if (Gold != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Gold);
		}
		if (Rarity != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Rarity);
		}
		if (IconResource.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(IconResource);
		}
		if (IsBoss)
		{
			num += 2;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataBanditInfo _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.CharId != 0)
			{
				CharId = _1.CharId;
			}
			if (_1.Gold != 0)
			{
				Gold = _1.Gold;
			}
			if (_1.Rarity != 0)
			{
				Rarity = _1.Rarity;
			}
			if (_1.IconResource.Length != 0)
			{
				IconResource = _1.IconResource;
			}
			if (_1.IsBoss)
			{
				IsBoss = _1.IsBoss;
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
				CharId = _1.ReadInt32();
				break;
			case 32u:
				Gold = _1.ReadInt32();
				break;
			case 40u:
				Rarity = _1.ReadInt32();
				break;
			case 50u:
				IconResource = string.Intern(_1.ReadString());
				break;
			case 56u:
				IsBoss = _1.ReadBool();
				break;
			}
		}
	}
}
