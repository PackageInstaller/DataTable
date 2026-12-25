using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataBuddhaOurAffixIdsUnlockInfo : IMessage<ConfigDataBuddhaOurAffixIdsUnlockInfo>, IMessage, IEquatable<ConfigDataBuddhaOurAffixIdsUnlockInfo>, IDeepCloneable<ConfigDataBuddhaOurAffixIdsUnlockInfo>
{
	private static readonly MessageParser<ConfigDataBuddhaOurAffixIdsUnlockInfo> _parser = new MessageParser<ConfigDataBuddhaOurAffixIdsUnlockInfo>(() => new ConfigDataBuddhaOurAffixIdsUnlockInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int SelectNumFieldNumber = 3;

	private int SelectNum_;

	public const int UnlockScoreFieldNumber = 4;

	private int UnlockScore_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataBuddhaOurAffixIdsUnlockInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataBuddhaOurAffixIdsUnlockInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int SelectNum
	{
		get
		{
			return SelectNum_;
		}
		set
		{
			SelectNum_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int UnlockScore
	{
		get
		{
			return UnlockScore_;
		}
		set
		{
			UnlockScore_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataBuddhaOurAffixIdsUnlockInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataBuddhaOurAffixIdsUnlockInfo(ConfigDataBuddhaOurAffixIdsUnlockInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		SelectNum_ = p1.SelectNum_;
		UnlockScore_ = p1.UnlockScore_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataBuddhaOurAffixIdsUnlockInfo Clone()
	{
		return new ConfigDataBuddhaOurAffixIdsUnlockInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataBuddhaOurAffixIdsUnlockInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataBuddhaOurAffixIdsUnlockInfo p1)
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
		if (SelectNum != p1.SelectNum)
		{
			return false;
		}
		if (UnlockScore != p1.UnlockScore)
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
		if (SelectNum != 0)
		{
			num ^= SelectNum.GetHashCode();
		}
		if (UnlockScore != 0)
		{
			num ^= UnlockScore.GetHashCode();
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
		if (SelectNum != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(SelectNum);
		}
		if (UnlockScore != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(UnlockScore);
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
		if (SelectNum != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SelectNum);
		}
		if (UnlockScore != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(UnlockScore);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataBuddhaOurAffixIdsUnlockInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.SelectNum != 0)
			{
				SelectNum = p1.SelectNum;
			}
			if (p1.UnlockScore != 0)
			{
				UnlockScore = p1.UnlockScore;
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
				SelectNum = p1.ReadInt32();
				break;
			case 32u:
				UnlockScore = p1.ReadInt32();
				break;
			}
		}
	}
}
