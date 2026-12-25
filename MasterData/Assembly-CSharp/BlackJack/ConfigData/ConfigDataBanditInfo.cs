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
	public ConfigDataBanditInfo(ConfigDataBanditInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		CharId_ = p1.CharId_;
		Gold_ = p1.Gold_;
		Rarity_ = p1.Rarity_;
		IconResource_ = p1.IconResource_;
		IsBoss_ = p1.IsBoss_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataBanditInfo Clone()
	{
		return new ConfigDataBanditInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataBanditInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataBanditInfo p1)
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
		if (CharId != p1.CharId)
		{
			return false;
		}
		if (Gold != p1.Gold)
		{
			return false;
		}
		if (Rarity != p1.Rarity)
		{
			return false;
		}
		if (IconResource != p1.IconResource)
		{
			return false;
		}
		if (IsBoss != p1.IsBoss)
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		if (CharId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(CharId);
		}
		if (Gold != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(Gold);
		}
		if (Rarity != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(Rarity);
		}
		if (IconResource.Length != 0)
		{
			p1.WriteRawTag(50);
			p1.WriteString(IconResource);
		}
		if (IsBoss)
		{
			p1.WriteRawTag(56);
			p1.WriteBool(IsBoss);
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
	public void MergeFrom(ConfigDataBanditInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.CharId != 0)
			{
				CharId = p1.CharId;
			}
			if (p1.Gold != 0)
			{
				Gold = p1.Gold;
			}
			if (p1.Rarity != 0)
			{
				Rarity = p1.Rarity;
			}
			if (p1.IconResource.Length != 0)
			{
				IconResource = p1.IconResource;
			}
			if (p1.IsBoss)
			{
				IsBoss = p1.IsBoss;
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
				CharId = p1.ReadInt32();
				break;
			case 32u:
				Gold = p1.ReadInt32();
				break;
			case 40u:
				Rarity = p1.ReadInt32();
				break;
			case 50u:
				IconResource = string.Intern(p1.ReadString());
				break;
			case 56u:
				IsBoss = p1.ReadBool();
				break;
			}
		}
	}
}
