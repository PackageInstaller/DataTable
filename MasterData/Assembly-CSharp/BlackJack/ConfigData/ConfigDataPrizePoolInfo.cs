using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataPrizePoolInfo : IMessage<ConfigDataPrizePoolInfo>, IMessage, IEquatable<ConfigDataPrizePoolInfo>, IDeepCloneable<ConfigDataPrizePoolInfo>
{
	private static readonly MessageParser<ConfigDataPrizePoolInfo> _parser = new MessageParser<ConfigDataPrizePoolInfo>(() => new ConfigDataPrizePoolInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int PrizePoolGroupIdFieldNumber = 3;

	private int PrizePoolGroupId_;

	public const int NextPrizePoolIdFieldNumber = 4;

	private int NextPrizePoolId_;

	public const int IsUnlimitPoolFieldNumber = 5;

	private bool IsUnlimitPool_;

	public const int StartTimeOffsetFieldNumber = 6;

	private int StartTimeOffset_;

	public const int EndTimeOffsetFieldNumber = 7;

	private int EndTimeOffset_;

	public const int GrandPrizeCountFieldNumber = 8;

	private int GrandPrizeCount_;

	public const int RemarkStrKeyFieldNumber = 9;

	private string RemarkStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataPrizePoolInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataPrizePoolInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int PrizePoolGroupId
	{
		get
		{
			return PrizePoolGroupId_;
		}
		set
		{
			PrizePoolGroupId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int NextPrizePoolId
	{
		get
		{
			return NextPrizePoolId_;
		}
		set
		{
			NextPrizePoolId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IsUnlimitPool
	{
		get
		{
			return IsUnlimitPool_;
		}
		set
		{
			IsUnlimitPool_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int StartTimeOffset
	{
		get
		{
			return StartTimeOffset_;
		}
		set
		{
			StartTimeOffset_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int EndTimeOffset
	{
		get
		{
			return EndTimeOffset_;
		}
		set
		{
			EndTimeOffset_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int GrandPrizeCount
	{
		get
		{
			return GrandPrizeCount_;
		}
		set
		{
			GrandPrizeCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string RemarkStrKey
	{
		get
		{
			return RemarkStrKey_;
		}
		set
		{
			RemarkStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string Remark => ConfigDataUtils._0024MGb(RemarkStrKey);

	[DebuggerNonUserCode]
	public ConfigDataPrizePoolInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataPrizePoolInfo(ConfigDataPrizePoolInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		PrizePoolGroupId_ = _1.PrizePoolGroupId_;
		NextPrizePoolId_ = _1.NextPrizePoolId_;
		IsUnlimitPool_ = _1.IsUnlimitPool_;
		StartTimeOffset_ = _1.StartTimeOffset_;
		EndTimeOffset_ = _1.EndTimeOffset_;
		GrandPrizeCount_ = _1.GrandPrizeCount_;
		RemarkStrKey_ = _1.RemarkStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataPrizePoolInfo Clone()
	{
		return new ConfigDataPrizePoolInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataPrizePoolInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataPrizePoolInfo _1)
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
		if (PrizePoolGroupId != _1.PrizePoolGroupId)
		{
			return false;
		}
		if (NextPrizePoolId != _1.NextPrizePoolId)
		{
			return false;
		}
		if (IsUnlimitPool != _1.IsUnlimitPool)
		{
			return false;
		}
		if (StartTimeOffset != _1.StartTimeOffset)
		{
			return false;
		}
		if (EndTimeOffset != _1.EndTimeOffset)
		{
			return false;
		}
		if (GrandPrizeCount != _1.GrandPrizeCount)
		{
			return false;
		}
		if (RemarkStrKey != _1.RemarkStrKey)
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
		if (PrizePoolGroupId != 0)
		{
			num ^= PrizePoolGroupId.GetHashCode();
		}
		if (NextPrizePoolId != 0)
		{
			num ^= NextPrizePoolId.GetHashCode();
		}
		if (IsUnlimitPool)
		{
			num ^= IsUnlimitPool.GetHashCode();
		}
		if (StartTimeOffset != 0)
		{
			num ^= StartTimeOffset.GetHashCode();
		}
		if (EndTimeOffset != 0)
		{
			num ^= EndTimeOffset.GetHashCode();
		}
		if (GrandPrizeCount != 0)
		{
			num ^= GrandPrizeCount.GetHashCode();
		}
		if (RemarkStrKey.Length != 0)
		{
			num ^= RemarkStrKey.GetHashCode();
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
		if (PrizePoolGroupId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(PrizePoolGroupId);
		}
		if (NextPrizePoolId != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(NextPrizePoolId);
		}
		if (IsUnlimitPool)
		{
			_1.WriteRawTag(40);
			_1.WriteBool(IsUnlimitPool);
		}
		if (StartTimeOffset != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(StartTimeOffset);
		}
		if (EndTimeOffset != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteInt32(EndTimeOffset);
		}
		if (GrandPrizeCount != 0)
		{
			_1.WriteRawTag(64);
			_1.WriteInt32(GrandPrizeCount);
		}
		if (RemarkStrKey.Length != 0)
		{
			_1.WriteRawTag(74);
			_1.WriteString(RemarkStrKey);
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
		if (PrizePoolGroupId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PrizePoolGroupId);
		}
		if (NextPrizePoolId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(NextPrizePoolId);
		}
		if (IsUnlimitPool)
		{
			num += 2;
		}
		if (StartTimeOffset != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(StartTimeOffset);
		}
		if (EndTimeOffset != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EndTimeOffset);
		}
		if (GrandPrizeCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GrandPrizeCount);
		}
		if (RemarkStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(RemarkStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataPrizePoolInfo _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.PrizePoolGroupId != 0)
			{
				PrizePoolGroupId = _1.PrizePoolGroupId;
			}
			if (_1.NextPrizePoolId != 0)
			{
				NextPrizePoolId = _1.NextPrizePoolId;
			}
			if (_1.IsUnlimitPool)
			{
				IsUnlimitPool = _1.IsUnlimitPool;
			}
			if (_1.StartTimeOffset != 0)
			{
				StartTimeOffset = _1.StartTimeOffset;
			}
			if (_1.EndTimeOffset != 0)
			{
				EndTimeOffset = _1.EndTimeOffset;
			}
			if (_1.GrandPrizeCount != 0)
			{
				GrandPrizeCount = _1.GrandPrizeCount;
			}
			if (_1.RemarkStrKey.Length != 0)
			{
				RemarkStrKey = _1.RemarkStrKey;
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
				PrizePoolGroupId = _1.ReadInt32();
				break;
			case 32u:
				NextPrizePoolId = _1.ReadInt32();
				break;
			case 40u:
				IsUnlimitPool = _1.ReadBool();
				break;
			case 48u:
				StartTimeOffset = _1.ReadInt32();
				break;
			case 56u:
				EndTimeOffset = _1.ReadInt32();
				break;
			case 64u:
				GrandPrizeCount = _1.ReadInt32();
				break;
			case 74u:
				RemarkStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
