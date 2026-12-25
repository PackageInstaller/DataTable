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
	public ConfigDataTearlessGateCollectionBasicInfo(ConfigDataTearlessGateCollectionBasicInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		ActivityID_ = p1.ActivityID_;
		GroupList_ = p1.GroupList_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataTearlessGateCollectionBasicInfo Clone()
	{
		return new ConfigDataTearlessGateCollectionBasicInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataTearlessGateCollectionBasicInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataTearlessGateCollectionBasicInfo p1)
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
		if (ActivityID != p1.ActivityID)
		{
			return false;
		}
		if (!GroupList_.Equals(p1.GroupList_))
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		if (ActivityID != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(ActivityID);
		}
		GroupList_.WriteTo(p1, _repeated_GroupList_codec);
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
	public void MergeFrom(ConfigDataTearlessGateCollectionBasicInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.ActivityID != 0)
		{
			ActivityID = p1.ActivityID;
		}
		if (GroupList_ == CommonFields.DefaultInts)
		{
			GroupList_ = CommonFields.TempInts;
			GroupList_.Add(p1.GroupList_);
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
			GroupList_.Add(p1.GroupList_);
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
				ActivityID = p1.ReadInt32();
				break;
			case 32u:
			case 34u:
				if (GroupList_ == CommonFields.DefaultInts)
				{
					GroupList_ = CommonFields.TempInts;
					GroupList_.AddEntriesFrom(p1, _repeated_GroupList_codec);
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
					GroupList_.AddEntriesFrom(p1, _repeated_GroupList_codec);
				}
				break;
			}
		}
	}
}
