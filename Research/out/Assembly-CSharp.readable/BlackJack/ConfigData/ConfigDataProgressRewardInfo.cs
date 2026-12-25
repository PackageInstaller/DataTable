using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataProgressRewardInfo : IMessage<ConfigDataProgressRewardInfo>, IMessage, IEquatable<ConfigDataProgressRewardInfo>, IDeepCloneable<ConfigDataProgressRewardInfo>
{
	private static readonly MessageParser<ConfigDataProgressRewardInfo> _parser = new MessageParser<ConfigDataProgressRewardInfo>(() => new ConfigDataProgressRewardInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int ProgressRewardTypeFieldNumber = 3;

	private ProgressRewardType ProgressRewardType_;

	public const int GameFunctionTypeFieldNumber = 4;

	private GameFunctionType GameFunctionType_;

	public const int ProgressFieldNumber = 5;

	private static readonly FieldCodec<int> _repeated_Progress_codec = FieldCodec.ForInt32(42u);

	private RepeatedField<int> Progress_ = CommonFields.DefaultInts;

	public const int RewardsFieldNumber = 6;

	private static readonly FieldCodec<int> _repeated_Rewards_codec = FieldCodec.ForInt32(50u);

	private RepeatedField<int> Rewards_ = CommonFields.DefaultInts;

	public const int ActivityIDFieldNumber = 7;

	private int ActivityID_;

	public const int MailIdFieldNumber = 8;

	private int MailId_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataProgressRewardInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataProgressRewardInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public ProgressRewardType ProgressRewardType
	{
		get
		{
			return ProgressRewardType_;
		}
		set
		{
			ProgressRewardType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public GameFunctionType GameFunctionType
	{
		get
		{
			return GameFunctionType_;
		}
		set
		{
			GameFunctionType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> Progress => Progress_;

	[DebuggerNonUserCode]
	public RepeatedField<int> Rewards => Rewards_;

	[DebuggerNonUserCode]
	public int ActivityID
	{
		get
		{
			return ActivityID_;
		}
		set
		{
			ActivityID_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int MailId
	{
		get
		{
			return MailId_;
		}
		set
		{
			MailId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataProgressRewardInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataProgressRewardInfo(ConfigDataProgressRewardInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		ProgressRewardType_ = p1.ProgressRewardType_;
		GameFunctionType_ = p1.GameFunctionType_;
		Progress_ = p1.Progress_.Clone();
		Rewards_ = p1.Rewards_.Clone();
		ActivityID_ = p1.ActivityID_;
		MailId_ = p1.MailId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataProgressRewardInfo Clone()
	{
		return new ConfigDataProgressRewardInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataProgressRewardInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataProgressRewardInfo p1)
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
		if (ProgressRewardType != p1.ProgressRewardType)
		{
			return false;
		}
		if (GameFunctionType != p1.GameFunctionType)
		{
			return false;
		}
		if (!Progress_.Equals(p1.Progress_))
		{
			return false;
		}
		if (!Rewards_.Equals(p1.Rewards_))
		{
			return false;
		}
		if (ActivityID != p1.ActivityID)
		{
			return false;
		}
		if (MailId != p1.MailId)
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
		if (ProgressRewardType != ProgressRewardType.ProgressRewardType_None)
		{
			num ^= ProgressRewardType.GetHashCode();
		}
		if (GameFunctionType != GameFunctionType.GameFunctionType_None)
		{
			num ^= GameFunctionType.GetHashCode();
		}
		num ^= Progress_.GetHashCode();
		num ^= Rewards_.GetHashCode();
		if (ActivityID != 0)
		{
			num ^= ActivityID.GetHashCode();
		}
		if (MailId != 0)
		{
			num ^= MailId.GetHashCode();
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
		if (ProgressRewardType != ProgressRewardType.ProgressRewardType_None)
		{
			p1.WriteRawTag(24);
			p1.WriteEnum((int)ProgressRewardType);
		}
		if (GameFunctionType != GameFunctionType.GameFunctionType_None)
		{
			p1.WriteRawTag(32);
			p1.WriteEnum((int)GameFunctionType);
		}
		Progress_.WriteTo(p1, _repeated_Progress_codec);
		Rewards_.WriteTo(p1, _repeated_Rewards_codec);
		if (ActivityID != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(ActivityID);
		}
		if (MailId != 0)
		{
			p1.WriteRawTag(64);
			p1.WriteInt32(MailId);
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
		if (ProgressRewardType != ProgressRewardType.ProgressRewardType_None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)ProgressRewardType);
		}
		if (GameFunctionType != GameFunctionType.GameFunctionType_None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)GameFunctionType);
		}
		num += Progress_.CalculateSize(_repeated_Progress_codec);
		num += Rewards_.CalculateSize(_repeated_Rewards_codec);
		if (ActivityID != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ActivityID);
		}
		if (MailId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MailId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataProgressRewardInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.ProgressRewardType != ProgressRewardType.ProgressRewardType_None)
		{
			ProgressRewardType = p1.ProgressRewardType;
		}
		if (p1.GameFunctionType != GameFunctionType.GameFunctionType_None)
		{
			GameFunctionType = p1.GameFunctionType;
		}
		if (Progress_ == CommonFields.DefaultInts)
		{
			Progress_ = CommonFields.TempInts;
			Progress_.Add(p1.Progress_);
			if (Progress_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				Progress_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			Progress_.Add(p1.Progress_);
		}
		if (Rewards_ == CommonFields.DefaultInts)
		{
			Rewards_ = CommonFields.TempInts;
			Rewards_.Add(p1.Rewards_);
			if (Rewards_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				Rewards_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			Rewards_.Add(p1.Rewards_);
		}
		if (p1.ActivityID != 0)
		{
			ActivityID = p1.ActivityID;
		}
		if (p1.MailId != 0)
		{
			MailId = p1.MailId;
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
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
				ProgressRewardType_ = (ProgressRewardType)p1.ReadEnum();
				break;
			case 32u:
				GameFunctionType_ = (GameFunctionType)p1.ReadEnum();
				break;
			case 40u:
			case 42u:
				if (Progress_ == CommonFields.DefaultInts)
				{
					Progress_ = CommonFields.TempInts;
					Progress_.AddEntriesFrom(p1, _repeated_Progress_codec);
					if (Progress_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						Progress_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					Progress_.AddEntriesFrom(p1, _repeated_Progress_codec);
				}
				break;
			case 48u:
			case 50u:
				if (Rewards_ == CommonFields.DefaultInts)
				{
					Rewards_ = CommonFields.TempInts;
					Rewards_.AddEntriesFrom(p1, _repeated_Rewards_codec);
					if (Rewards_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						Rewards_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					Rewards_.AddEntriesFrom(p1, _repeated_Rewards_codec);
				}
				break;
			case 56u:
				ActivityID = p1.ReadInt32();
				break;
			case 64u:
				MailId = p1.ReadInt32();
				break;
			}
		}
	}
}
