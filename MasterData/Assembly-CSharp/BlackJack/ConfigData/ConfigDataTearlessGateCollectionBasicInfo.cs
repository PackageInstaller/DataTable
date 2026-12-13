using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataTearlessGateCollectionBasicInfo : IMessage<ConfigDataTearlessGateCollectionBasicInfo>, IMessage, IEquatable<ConfigDataTearlessGateCollectionBasicInfo>, IDeepCloneable<ConfigDataTearlessGateCollectionBasicInfo>
{
	private static readonly MessageParser<ConfigDataTearlessGateCollectionBasicInfo> _parser = new MessageParser<ConfigDataTearlessGateCollectionBasicInfo>(() => new ConfigDataTearlessGateCollectionBasicInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int ActivityIDFieldNumber = 3;

	private int ActivityID_;

	public const int GroupListFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_GroupList_codec = FieldCodec.ForInt32(34u);

	private RepeatedField<int> GroupList_ = CommonFields.DefaultInts;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataTearlessGateCollectionBasicInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataTearlessGateCollectionBasicInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<int> GroupList => GroupList_;

	[DebuggerNonUserCode]
	public ConfigDataTearlessGateCollectionBasicInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataTearlessGateCollectionBasicInfo(ConfigDataTearlessGateCollectionBasicInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		ActivityID_ = _1.ActivityID_;
		GroupList_ = _1.GroupList_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataTearlessGateCollectionBasicInfo Clone()
	{
		return new ConfigDataTearlessGateCollectionBasicInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataTearlessGateCollectionBasicInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataTearlessGateCollectionBasicInfo _1)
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
		if (ActivityID != _1.ActivityID)
		{
			return false;
		}
		if (!GroupList_.Equals(_1.GroupList_))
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
		if (ActivityID != 0)
		{
			num ^= ActivityID.GetHashCode();
		}
		num ^= GroupList_.GetHashCode();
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
		if (ActivityID != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(ActivityID);
		}
		GroupList_.WriteTo(_1, _repeated_GroupList_codec);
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
		if (ActivityID != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ActivityID);
		}
		num += GroupList_.CalculateSize(_repeated_GroupList_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataTearlessGateCollectionBasicInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.ActivityID != 0)
		{
			ActivityID = _1.ActivityID;
		}
		if (GroupList_ == CommonFields.DefaultInts)
		{
			GroupList_ = CommonFields.TempInts;
			GroupList_.Add(_1.GroupList_);
			if (GroupList_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				GroupList_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			GroupList_.Add(_1.GroupList_);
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
				ActivityID = _1.ReadInt32();
				break;
			case 32u:
			case 34u:
				if (GroupList_ == CommonFields.DefaultInts)
				{
					GroupList_ = CommonFields.TempInts;
					GroupList_.AddEntriesFrom(_1, _repeated_GroupList_codec);
					if (GroupList_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						GroupList_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					GroupList_.AddEntriesFrom(_1, _repeated_GroupList_codec);
				}
				break;
			}
		}
	}
}
