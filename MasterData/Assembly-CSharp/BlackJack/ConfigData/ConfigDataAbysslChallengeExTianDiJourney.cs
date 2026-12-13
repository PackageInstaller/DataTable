using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataAbysslChallengeExTianDiJourney : IMessage<ConfigDataAbysslChallengeExTianDiJourney>, IMessage, IEquatable<ConfigDataAbysslChallengeExTianDiJourney>, IDeepCloneable<ConfigDataAbysslChallengeExTianDiJourney>
{
	private static readonly MessageParser<ConfigDataAbysslChallengeExTianDiJourney> _parser = new MessageParser<ConfigDataAbysslChallengeExTianDiJourney>(() => new ConfigDataAbysslChallengeExTianDiJourney());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int ItemIconFieldNumber = 3;

	private string ItemIcon_ = "";

	public const int ShowTextStrKeyFieldNumber = 4;

	private string ShowTextStrKey_ = "";

	public const int NameStrKeyFieldNumber = 5;

	private string NameStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataAbysslChallengeExTianDiJourney> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataAbysslChallengeExTianDiJourneyReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string ItemIcon
	{
		get
		{
			return ItemIcon_;
		}
		set
		{
			ItemIcon_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string ShowTextStrKey
	{
		get
		{
			return ShowTextStrKey_;
		}
		set
		{
			ShowTextStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string ShowText => ConfigDataUtils._0024MGb(ShowTextStrKey);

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
	public ConfigDataAbysslChallengeExTianDiJourney()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataAbysslChallengeExTianDiJourney(ConfigDataAbysslChallengeExTianDiJourney _1)
		: this()
	{
		ID_ = _1.ID_;
		ItemIcon_ = _1.ItemIcon_;
		ShowTextStrKey_ = _1.ShowTextStrKey_;
		NameStrKey_ = _1.NameStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataAbysslChallengeExTianDiJourney Clone()
	{
		return new ConfigDataAbysslChallengeExTianDiJourney(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataAbysslChallengeExTianDiJourney);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataAbysslChallengeExTianDiJourney _1)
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
		if (ItemIcon != _1.ItemIcon)
		{
			return false;
		}
		if (ShowTextStrKey != _1.ShowTextStrKey)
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
		if (ItemIcon.Length != 0)
		{
			num ^= ItemIcon.GetHashCode();
		}
		if (ShowTextStrKey.Length != 0)
		{
			num ^= ShowTextStrKey.GetHashCode();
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
		if (ItemIcon.Length != 0)
		{
			_1.WriteRawTag(26);
			_1.WriteString(ItemIcon);
		}
		if (ShowTextStrKey.Length != 0)
		{
			_1.WriteRawTag(34);
			_1.WriteString(ShowTextStrKey);
		}
		if (NameStrKey.Length != 0)
		{
			_1.WriteRawTag(42);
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
		if (ItemIcon.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ItemIcon);
		}
		if (ShowTextStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ShowTextStrKey);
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
	public void MergeFrom(ConfigDataAbysslChallengeExTianDiJourney _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.ItemIcon.Length != 0)
			{
				ItemIcon = _1.ItemIcon;
			}
			if (_1.ShowTextStrKey.Length != 0)
			{
				ShowTextStrKey = _1.ShowTextStrKey;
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
				ItemIcon = string.Intern(_1.ReadString());
				break;
			case 34u:
				ShowTextStrKey = string.Intern(_1.ReadString());
				break;
			case 42u:
				NameStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
