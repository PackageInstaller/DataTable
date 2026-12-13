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
	public ConfigDataDialogMonitorInfo(ConfigDataDialogMonitorInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		FireEventId_ = _1.FireEventId_;
		IsComplete_ = _1.IsComplete_;
		DialogIdList_ = _1.DialogIdList_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataDialogMonitorInfo Clone()
	{
		return new ConfigDataDialogMonitorInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataDialogMonitorInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataDialogMonitorInfo _1)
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
		if (FireEventId != _1.FireEventId)
		{
			return false;
		}
		if (IsComplete != _1.IsComplete)
		{
			return false;
		}
		if (!DialogIdList_.Equals(_1.DialogIdList_))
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (FireEventId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(FireEventId);
		}
		if (IsComplete)
		{
			_1.WriteRawTag(32);
			_1.WriteBool(IsComplete);
		}
		DialogIdList_.WriteTo(_1, _repeated_DialogIdList_codec);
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
	public void MergeFrom(ConfigDataDialogMonitorInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.FireEventId != 0)
		{
			FireEventId = _1.FireEventId;
		}
		if (_1.IsComplete)
		{
			IsComplete = _1.IsComplete;
		}
		if (DialogIdList_ == CommonFields.DefaultInts)
		{
			DialogIdList_ = CommonFields.TempInts;
			DialogIdList_.Add(_1.DialogIdList_);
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
			DialogIdList_.Add(_1.DialogIdList_);
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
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
				FireEventId = _1.ReadInt32();
				break;
			case 32u:
				IsComplete = _1.ReadBool();
				break;
			case 40u:
			case 42u:
				if (DialogIdList_ == CommonFields.DefaultInts)
				{
					DialogIdList_ = CommonFields.TempInts;
					DialogIdList_.AddEntriesFrom(_1, _repeated_DialogIdList_codec);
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
					DialogIdList_.AddEntriesFrom(_1, _repeated_DialogIdList_codec);
				}
				break;
			}
		}
	}
}
