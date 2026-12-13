using System;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataCelebrifyStorySpineGroupInfo : IMessage<ConfigDataCelebrifyStorySpineGroupInfo>, IMessage, IEquatable<ConfigDataCelebrifyStorySpineGroupInfo>, IDeepCloneable<ConfigDataCelebrifyStorySpineGroupInfo>
{
	private static Dictionary<int, List<ConfigDataCelebrifyStorySpineGroupInfo>> s_groupInfos = new Dictionary<int, List<ConfigDataCelebrifyStorySpineGroupInfo>>();

	private static readonly MessageParser<ConfigDataCelebrifyStorySpineGroupInfo> _parser = new MessageParser<ConfigDataCelebrifyStorySpineGroupInfo>(() => new ConfigDataCelebrifyStorySpineGroupInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int EntryGroupIdFieldNumber = 3;

	private int EntryGroupId_;

	public const int StartAgeFieldNumber = 4;

	private int StartAge_;

	public const int EndAgeFieldNumber = 5;

	private int EndAge_;

	public const int SpineIdsFieldNumber = 6;

	private static readonly FieldCodec<int> _repeated_SpineIds_codec = FieldCodec.ForInt32(50u);

	private RepeatedField<int> SpineIds_ = CommonFields.DefaultInts;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataCelebrifyStorySpineGroupInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataCelebrifyStorySpineGroupInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int EntryGroupId
	{
		get
		{
			return EntryGroupId_;
		}
		set
		{
			EntryGroupId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int StartAge
	{
		get
		{
			return StartAge_;
		}
		set
		{
			StartAge_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int EndAge
	{
		get
		{
			return EndAge_;
		}
		set
		{
			EndAge_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> SpineIds => SpineIds_;

	public static void RegistInfo(ConfigDataCelebrifyStorySpineGroupInfo _1)
	{
		if (!s_groupInfos.TryGetValue(_1.EntryGroupId, out var value))
		{
			value = new List<ConfigDataCelebrifyStorySpineGroupInfo>();
			s_groupInfos.set_Item(_1.EntryGroupId, value);
		}
		value.Add(_1);
		value.Sort((ConfigDataCelebrifyStorySpineGroupInfo configDataCelebrifyStorySpineGroupInfo, ConfigDataCelebrifyStorySpineGroupInfo configDataCelebrifyStorySpineGroupInfo2) => configDataCelebrifyStorySpineGroupInfo.ID - configDataCelebrifyStorySpineGroupInfo2.ID);
	}

	public static List<ConfigDataCelebrifyStorySpineGroupInfo> GetAllByGroup(int _1, int _1)
	{
		List<ConfigDataCelebrifyStorySpineGroupInfo> list = new List<ConfigDataCelebrifyStorySpineGroupInfo>();
		if (!s_groupInfos.TryGetValue(_1, out var value))
		{
			return list;
		}
		foreach (ConfigDataCelebrifyStorySpineGroupInfo item in value)
		{
			if (_1 >= item.StartAge && _1 <= item.EndAge)
			{
				list.Add(item);
			}
		}
		return list;
	}

	[DebuggerNonUserCode]
	public ConfigDataCelebrifyStorySpineGroupInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataCelebrifyStorySpineGroupInfo(ConfigDataCelebrifyStorySpineGroupInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		EntryGroupId_ = _1.EntryGroupId_;
		StartAge_ = _1.StartAge_;
		EndAge_ = _1.EndAge_;
		SpineIds_ = _1.SpineIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataCelebrifyStorySpineGroupInfo Clone()
	{
		return new ConfigDataCelebrifyStorySpineGroupInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataCelebrifyStorySpineGroupInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataCelebrifyStorySpineGroupInfo _1)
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
		if (EntryGroupId != _1.EntryGroupId)
		{
			return false;
		}
		if (StartAge != _1.StartAge)
		{
			return false;
		}
		if (EndAge != _1.EndAge)
		{
			return false;
		}
		if (!SpineIds_.Equals(_1.SpineIds_))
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
		if (EntryGroupId != 0)
		{
			num ^= EntryGroupId.GetHashCode();
		}
		if (StartAge != 0)
		{
			num ^= StartAge.GetHashCode();
		}
		if (EndAge != 0)
		{
			num ^= EndAge.GetHashCode();
		}
		num ^= SpineIds_.GetHashCode();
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
		if (EntryGroupId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(EntryGroupId);
		}
		if (StartAge != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(StartAge);
		}
		if (EndAge != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(EndAge);
		}
		SpineIds_.WriteTo(_1, _repeated_SpineIds_codec);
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
		if (EntryGroupId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EntryGroupId);
		}
		if (StartAge != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(StartAge);
		}
		if (EndAge != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EndAge);
		}
		num += SpineIds_.CalculateSize(_repeated_SpineIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataCelebrifyStorySpineGroupInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.EntryGroupId != 0)
		{
			EntryGroupId = _1.EntryGroupId;
		}
		if (_1.StartAge != 0)
		{
			StartAge = _1.StartAge;
		}
		if (_1.EndAge != 0)
		{
			EndAge = _1.EndAge;
		}
		if (SpineIds_ == CommonFields.DefaultInts)
		{
			SpineIds_ = CommonFields.TempInts;
			SpineIds_.Add(_1.SpineIds_);
			if (SpineIds_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				SpineIds_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			SpineIds_.Add(_1.SpineIds_);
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
				EntryGroupId = _1.ReadInt32();
				break;
			case 32u:
				StartAge = _1.ReadInt32();
				break;
			case 40u:
				EndAge = _1.ReadInt32();
				break;
			case 48u:
			case 50u:
				if (SpineIds_ == CommonFields.DefaultInts)
				{
					SpineIds_ = CommonFields.TempInts;
					SpineIds_.AddEntriesFrom(_1, _repeated_SpineIds_codec);
					if (SpineIds_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						SpineIds_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					SpineIds_.AddEntriesFrom(_1, _repeated_SpineIds_codec);
				}
				break;
			}
		}
	}
}
