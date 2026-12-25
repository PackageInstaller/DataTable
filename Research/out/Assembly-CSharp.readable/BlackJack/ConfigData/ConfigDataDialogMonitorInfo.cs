using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataDialogMonitorInfo : IMessage<ConfigDataDialogMonitorInfo>, IMessage, IEquatable<ConfigDataDialogMonitorInfo>, IDeepCloneable<ConfigDataDialogMonitorInfo>
{
	private static readonly MessageParser<ConfigDataDialogMonitorInfo> _parser = new MessageParser<ConfigDataDialogMonitorInfo>(() => new ConfigDataDialogMonitorInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int FireEventIdFieldNumber = 3;

	private int FireEventId_;

	public const int IsCompleteFieldNumber = 4;

	private bool IsComplete_;

	public const int DialogIdListFieldNumber = 5;

	private static readonly FieldCodec<int> _repeated_DialogIdList_codec = FieldCodec.ForInt32(42u);

	private RepeatedField<int> DialogIdList_ = CommonFields.DefaultInts;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataDialogMonitorInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataDialogMonitorInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int FireEventId
	{
		get
		{
			return FireEventId_;
		}
		set
		{
			FireEventId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IsComplete
	{
		get
		{
			return IsComplete_;
		}
		set
		{
			IsComplete_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> DialogIdList => DialogIdList_;

	[DebuggerNonUserCode]
	public ConfigDataDialogMonitorInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataDialogMonitorInfo(ConfigDataDialogMonitorInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		FireEventId_ = p1.FireEventId_;
		IsComplete_ = p1.IsComplete_;
		DialogIdList_ = p1.DialogIdList_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataDialogMonitorInfo Clone()
	{
		return new ConfigDataDialogMonitorInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataDialogMonitorInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataDialogMonitorInfo p1)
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
		if (FireEventId != p1.FireEventId)
		{
			return false;
		}
		if (IsComplete != p1.IsComplete)
		{
			return false;
		}
		if (!DialogIdList_.Equals(p1.DialogIdList_))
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
		if (FireEventId != 0)
		{
			num ^= FireEventId.GetHashCode();
		}
		if (IsComplete)
		{
			num ^= IsComplete.GetHashCode();
		}
		num ^= DialogIdList_.GetHashCode();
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
		if (FireEventId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(FireEventId);
		}
		if (IsComplete)
		{
			p1.WriteRawTag(32);
			p1.WriteBool(IsComplete);
		}
		DialogIdList_.WriteTo(p1, _repeated_DialogIdList_codec);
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
		if (FireEventId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FireEventId);
		}
		if (IsComplete)
		{
			num += 2;
		}
		num += DialogIdList_.CalculateSize(_repeated_DialogIdList_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataDialogMonitorInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.FireEventId != 0)
		{
			FireEventId = p1.FireEventId;
		}
		if (p1.IsComplete)
		{
			IsComplete = p1.IsComplete;
		}
		if (DialogIdList_ == CommonFields.DefaultInts)
		{
			DialogIdList_ = CommonFields.TempInts;
			DialogIdList_.Add(p1.DialogIdList_);
			if (DialogIdList_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				DialogIdList_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			DialogIdList_.Add(p1.DialogIdList_);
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
				FireEventId = p1.ReadInt32();
				break;
			case 32u:
				IsComplete = p1.ReadBool();
				break;
			case 40u:
			case 42u:
				if (DialogIdList_ == CommonFields.DefaultInts)
				{
					DialogIdList_ = CommonFields.TempInts;
					DialogIdList_.AddEntriesFrom(p1, _repeated_DialogIdList_codec);
					if (DialogIdList_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						DialogIdList_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					DialogIdList_.AddEntriesFrom(p1, _repeated_DialogIdList_codec);
				}
				break;
			}
		}
	}
}
