using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataShrineWords : IMessage<ConfigDataShrineWords>, IMessage, IEquatable<ConfigDataShrineWords>, IDeepCloneable<ConfigDataShrineWords>
{
	private static readonly MessageParser<ConfigDataShrineWords> _parser = new MessageParser<ConfigDataShrineWords>(() => new ConfigDataShrineWords());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int StartTitleWordStrKeyFieldNumber = 3;

	private string StartTitleWordStrKey_ = "";

	public const int StartOption1WordStrKeyFieldNumber = 4;

	private string StartOption1WordStrKey_ = "";

	public const int StartOption2WordStrKeyFieldNumber = 5;

	private string StartOption2WordStrKey_ = "";

	public const int StartEndTitleWordWordStrKeyFieldNumber = 6;

	private string StartEndTitleWordWordStrKey_ = "";

	public const int StartEndConfirmWordWordStrKeyFieldNumber = 7;

	private string StartEndConfirmWordWordStrKey_ = "";

	public const int WorkTitleWordWordStrKeyFieldNumber = 8;

	private string WorkTitleWordWordStrKey_ = "";

	public const int GetRewardTitleWordWordStrKeyFieldNumber = 9;

	private string GetRewardTitleWordWordStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataShrineWords> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataShrineWordsReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string StartTitleWordStrKey
	{
		get
		{
			return StartTitleWordStrKey_;
		}
		set
		{
			StartTitleWordStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string StartTitleWord => ConfigDataUtils._0024Shb(StartTitleWordStrKey);

	[DebuggerNonUserCode]
	public string StartOption1WordStrKey
	{
		get
		{
			return StartOption1WordStrKey_;
		}
		set
		{
			StartOption1WordStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string StartOption1 => ConfigDataUtils._0024Shb(StartOption1WordStrKey);

	[DebuggerNonUserCode]
	public string StartOption2WordStrKey
	{
		get
		{
			return StartOption2WordStrKey_;
		}
		set
		{
			StartOption2WordStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string StartOption2 => ConfigDataUtils._0024Shb(StartOption2WordStrKey);

	[DebuggerNonUserCode]
	public string StartEndTitleWordWordStrKey
	{
		get
		{
			return StartEndTitleWordWordStrKey_;
		}
		set
		{
			StartEndTitleWordWordStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string StartEndTitleWord => ConfigDataUtils._0024Shb(StartEndTitleWordWordStrKey);

	[DebuggerNonUserCode]
	public string StartEndConfirmWordWordStrKey
	{
		get
		{
			return StartEndConfirmWordWordStrKey_;
		}
		set
		{
			StartEndConfirmWordWordStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string StartEndConfirmWord => ConfigDataUtils._0024Shb(StartEndConfirmWordWordStrKey);

	[DebuggerNonUserCode]
	public string WorkTitleWordWordStrKey
	{
		get
		{
			return WorkTitleWordWordStrKey_;
		}
		set
		{
			WorkTitleWordWordStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string WorkTitleWord => ConfigDataUtils._0024Shb(WorkTitleWordWordStrKey);

	[DebuggerNonUserCode]
	public string GetRewardTitleWordWordStrKey
	{
		get
		{
			return GetRewardTitleWordWordStrKey_;
		}
		set
		{
			GetRewardTitleWordWordStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string GetRewardTitleWord => ConfigDataUtils._0024Shb(GetRewardTitleWordWordStrKey);

	[DebuggerNonUserCode]
	public ConfigDataShrineWords()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataShrineWords(ConfigDataShrineWords p1)
		: this()
	{
		ID_ = p1.ID_;
		StartTitleWordStrKey_ = p1.StartTitleWordStrKey_;
		StartOption1WordStrKey_ = p1.StartOption1WordStrKey_;
		StartOption2WordStrKey_ = p1.StartOption2WordStrKey_;
		StartEndTitleWordWordStrKey_ = p1.StartEndTitleWordWordStrKey_;
		StartEndConfirmWordWordStrKey_ = p1.StartEndConfirmWordWordStrKey_;
		WorkTitleWordWordStrKey_ = p1.WorkTitleWordWordStrKey_;
		GetRewardTitleWordWordStrKey_ = p1.GetRewardTitleWordWordStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataShrineWords Clone()
	{
		return new ConfigDataShrineWords(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataShrineWords);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataShrineWords p1)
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
		if (StartTitleWordStrKey != p1.StartTitleWordStrKey)
		{
			return false;
		}
		if (StartOption1WordStrKey != p1.StartOption1WordStrKey)
		{
			return false;
		}
		if (StartOption2WordStrKey != p1.StartOption2WordStrKey)
		{
			return false;
		}
		if (StartEndTitleWordWordStrKey != p1.StartEndTitleWordWordStrKey)
		{
			return false;
		}
		if (StartEndConfirmWordWordStrKey != p1.StartEndConfirmWordWordStrKey)
		{
			return false;
		}
		if (WorkTitleWordWordStrKey != p1.WorkTitleWordWordStrKey)
		{
			return false;
		}
		if (GetRewardTitleWordWordStrKey != p1.GetRewardTitleWordWordStrKey)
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
		if (StartTitleWordStrKey.Length != 0)
		{
			num ^= StartTitleWordStrKey.GetHashCode();
		}
		if (StartOption1WordStrKey.Length != 0)
		{
			num ^= StartOption1WordStrKey.GetHashCode();
		}
		if (StartOption2WordStrKey.Length != 0)
		{
			num ^= StartOption2WordStrKey.GetHashCode();
		}
		if (StartEndTitleWordWordStrKey.Length != 0)
		{
			num ^= StartEndTitleWordWordStrKey.GetHashCode();
		}
		if (StartEndConfirmWordWordStrKey.Length != 0)
		{
			num ^= StartEndConfirmWordWordStrKey.GetHashCode();
		}
		if (WorkTitleWordWordStrKey.Length != 0)
		{
			num ^= WorkTitleWordWordStrKey.GetHashCode();
		}
		if (GetRewardTitleWordWordStrKey.Length != 0)
		{
			num ^= GetRewardTitleWordWordStrKey.GetHashCode();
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
		if (StartTitleWordStrKey.Length != 0)
		{
			p1.WriteRawTag(26);
			p1.WriteString(StartTitleWordStrKey);
		}
		if (StartOption1WordStrKey.Length != 0)
		{
			p1.WriteRawTag(34);
			p1.WriteString(StartOption1WordStrKey);
		}
		if (StartOption2WordStrKey.Length != 0)
		{
			p1.WriteRawTag(42);
			p1.WriteString(StartOption2WordStrKey);
		}
		if (StartEndTitleWordWordStrKey.Length != 0)
		{
			p1.WriteRawTag(50);
			p1.WriteString(StartEndTitleWordWordStrKey);
		}
		if (StartEndConfirmWordWordStrKey.Length != 0)
		{
			p1.WriteRawTag(58);
			p1.WriteString(StartEndConfirmWordWordStrKey);
		}
		if (WorkTitleWordWordStrKey.Length != 0)
		{
			p1.WriteRawTag(66);
			p1.WriteString(WorkTitleWordWordStrKey);
		}
		if (GetRewardTitleWordWordStrKey.Length != 0)
		{
			p1.WriteRawTag(74);
			p1.WriteString(GetRewardTitleWordWordStrKey);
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
		if (StartTitleWordStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(StartTitleWordStrKey);
		}
		if (StartOption1WordStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(StartOption1WordStrKey);
		}
		if (StartOption2WordStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(StartOption2WordStrKey);
		}
		if (StartEndTitleWordWordStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(StartEndTitleWordWordStrKey);
		}
		if (StartEndConfirmWordWordStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(StartEndConfirmWordWordStrKey);
		}
		if (WorkTitleWordWordStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(WorkTitleWordWordStrKey);
		}
		if (GetRewardTitleWordWordStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(GetRewardTitleWordWordStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataShrineWords p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.StartTitleWordStrKey.Length != 0)
			{
				StartTitleWordStrKey = p1.StartTitleWordStrKey;
			}
			if (p1.StartOption1WordStrKey.Length != 0)
			{
				StartOption1WordStrKey = p1.StartOption1WordStrKey;
			}
			if (p1.StartOption2WordStrKey.Length != 0)
			{
				StartOption2WordStrKey = p1.StartOption2WordStrKey;
			}
			if (p1.StartEndTitleWordWordStrKey.Length != 0)
			{
				StartEndTitleWordWordStrKey = p1.StartEndTitleWordWordStrKey;
			}
			if (p1.StartEndConfirmWordWordStrKey.Length != 0)
			{
				StartEndConfirmWordWordStrKey = p1.StartEndConfirmWordWordStrKey;
			}
			if (p1.WorkTitleWordWordStrKey.Length != 0)
			{
				WorkTitleWordWordStrKey = p1.WorkTitleWordWordStrKey;
			}
			if (p1.GetRewardTitleWordWordStrKey.Length != 0)
			{
				GetRewardTitleWordWordStrKey = p1.GetRewardTitleWordWordStrKey;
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
				StartTitleWordStrKey = string.Intern(p1.ReadString());
				break;
			case 34u:
				StartOption1WordStrKey = string.Intern(p1.ReadString());
				break;
			case 42u:
				StartOption2WordStrKey = string.Intern(p1.ReadString());
				break;
			case 50u:
				StartEndTitleWordWordStrKey = string.Intern(p1.ReadString());
				break;
			case 58u:
				StartEndConfirmWordWordStrKey = string.Intern(p1.ReadString());
				break;
			case 66u:
				WorkTitleWordWordStrKey = string.Intern(p1.ReadString());
				break;
			case 74u:
				GetRewardTitleWordWordStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
