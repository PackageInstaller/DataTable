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

	public string StartTitleWord => ConfigDataUtils._0024MGb(StartTitleWordStrKey);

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

	public string StartOption1 => ConfigDataUtils._0024MGb(StartOption1WordStrKey);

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

	public string StartOption2 => ConfigDataUtils._0024MGb(StartOption2WordStrKey);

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

	public string StartEndTitleWord => ConfigDataUtils._0024MGb(StartEndTitleWordWordStrKey);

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

	public string StartEndConfirmWord => ConfigDataUtils._0024MGb(StartEndConfirmWordWordStrKey);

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

	public string WorkTitleWord => ConfigDataUtils._0024MGb(WorkTitleWordWordStrKey);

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

	public string GetRewardTitleWord => ConfigDataUtils._0024MGb(GetRewardTitleWordWordStrKey);

	[DebuggerNonUserCode]
	public ConfigDataShrineWords()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataShrineWords(ConfigDataShrineWords _1)
		: this()
	{
		ID_ = _1.ID_;
		StartTitleWordStrKey_ = _1.StartTitleWordStrKey_;
		StartOption1WordStrKey_ = _1.StartOption1WordStrKey_;
		StartOption2WordStrKey_ = _1.StartOption2WordStrKey_;
		StartEndTitleWordWordStrKey_ = _1.StartEndTitleWordWordStrKey_;
		StartEndConfirmWordWordStrKey_ = _1.StartEndConfirmWordWordStrKey_;
		WorkTitleWordWordStrKey_ = _1.WorkTitleWordWordStrKey_;
		GetRewardTitleWordWordStrKey_ = _1.GetRewardTitleWordWordStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataShrineWords Clone()
	{
		return new ConfigDataShrineWords(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataShrineWords);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataShrineWords _1)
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
		if (StartTitleWordStrKey != _1.StartTitleWordStrKey)
		{
			return false;
		}
		if (StartOption1WordStrKey != _1.StartOption1WordStrKey)
		{
			return false;
		}
		if (StartOption2WordStrKey != _1.StartOption2WordStrKey)
		{
			return false;
		}
		if (StartEndTitleWordWordStrKey != _1.StartEndTitleWordWordStrKey)
		{
			return false;
		}
		if (StartEndConfirmWordWordStrKey != _1.StartEndConfirmWordWordStrKey)
		{
			return false;
		}
		if (WorkTitleWordWordStrKey != _1.WorkTitleWordWordStrKey)
		{
			return false;
		}
		if (GetRewardTitleWordWordStrKey != _1.GetRewardTitleWordWordStrKey)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (StartTitleWordStrKey.Length != 0)
		{
			_1.WriteRawTag(26);
			_1.WriteString(StartTitleWordStrKey);
		}
		if (StartOption1WordStrKey.Length != 0)
		{
			_1.WriteRawTag(34);
			_1.WriteString(StartOption1WordStrKey);
		}
		if (StartOption2WordStrKey.Length != 0)
		{
			_1.WriteRawTag(42);
			_1.WriteString(StartOption2WordStrKey);
		}
		if (StartEndTitleWordWordStrKey.Length != 0)
		{
			_1.WriteRawTag(50);
			_1.WriteString(StartEndTitleWordWordStrKey);
		}
		if (StartEndConfirmWordWordStrKey.Length != 0)
		{
			_1.WriteRawTag(58);
			_1.WriteString(StartEndConfirmWordWordStrKey);
		}
		if (WorkTitleWordWordStrKey.Length != 0)
		{
			_1.WriteRawTag(66);
			_1.WriteString(WorkTitleWordWordStrKey);
		}
		if (GetRewardTitleWordWordStrKey.Length != 0)
		{
			_1.WriteRawTag(74);
			_1.WriteString(GetRewardTitleWordWordStrKey);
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
	public void MergeFrom(ConfigDataShrineWords _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.StartTitleWordStrKey.Length != 0)
			{
				StartTitleWordStrKey = _1.StartTitleWordStrKey;
			}
			if (_1.StartOption1WordStrKey.Length != 0)
			{
				StartOption1WordStrKey = _1.StartOption1WordStrKey;
			}
			if (_1.StartOption2WordStrKey.Length != 0)
			{
				StartOption2WordStrKey = _1.StartOption2WordStrKey;
			}
			if (_1.StartEndTitleWordWordStrKey.Length != 0)
			{
				StartEndTitleWordWordStrKey = _1.StartEndTitleWordWordStrKey;
			}
			if (_1.StartEndConfirmWordWordStrKey.Length != 0)
			{
				StartEndConfirmWordWordStrKey = _1.StartEndConfirmWordWordStrKey;
			}
			if (_1.WorkTitleWordWordStrKey.Length != 0)
			{
				WorkTitleWordWordStrKey = _1.WorkTitleWordWordStrKey;
			}
			if (_1.GetRewardTitleWordWordStrKey.Length != 0)
			{
				GetRewardTitleWordWordStrKey = _1.GetRewardTitleWordWordStrKey;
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
				StartTitleWordStrKey = string.Intern(_1.ReadString());
				break;
			case 34u:
				StartOption1WordStrKey = string.Intern(_1.ReadString());
				break;
			case 42u:
				StartOption2WordStrKey = string.Intern(_1.ReadString());
				break;
			case 50u:
				StartEndTitleWordWordStrKey = string.Intern(_1.ReadString());
				break;
			case 58u:
				StartEndConfirmWordWordStrKey = string.Intern(_1.ReadString());
				break;
			case 66u:
				WorkTitleWordWordStrKey = string.Intern(_1.ReadString());
				break;
			case 74u:
				GetRewardTitleWordWordStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
