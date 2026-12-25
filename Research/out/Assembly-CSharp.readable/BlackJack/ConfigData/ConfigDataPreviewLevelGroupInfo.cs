using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataPreviewLevelGroupInfo : IMessage<ConfigDataPreviewLevelGroupInfo>, IMessage, IEquatable<ConfigDataPreviewLevelGroupInfo>, IDeepCloneable<ConfigDataPreviewLevelGroupInfo>
{
	private static readonly MessageParser<ConfigDataPreviewLevelGroupInfo> _parser = new MessageParser<ConfigDataPreviewLevelGroupInfo>(() => new ConfigDataPreviewLevelGroupInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int LevelIdListFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_LevelIdList_codec = FieldCodec.ForInt32(26u);

	private RepeatedField<int> LevelIdList_ = CommonFields.DefaultInts;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataPreviewLevelGroupInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataPreviewLevelGroupInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<int> LevelIdList => LevelIdList_;

	[DebuggerNonUserCode]
	public ConfigDataPreviewLevelGroupInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataPreviewLevelGroupInfo(ConfigDataPreviewLevelGroupInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		LevelIdList_ = p1.LevelIdList_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataPreviewLevelGroupInfo Clone()
	{
		return new ConfigDataPreviewLevelGroupInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataPreviewLevelGroupInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataPreviewLevelGroupInfo p1)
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
		if (!LevelIdList_.Equals(p1.LevelIdList_))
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
		num ^= LevelIdList_.GetHashCode();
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
		LevelIdList_.WriteTo(p1, _repeated_LevelIdList_codec);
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
		num += LevelIdList_.CalculateSize(_repeated_LevelIdList_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataPreviewLevelGroupInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (LevelIdList_ == CommonFields.DefaultInts)
		{
			LevelIdList_ = CommonFields.TempInts;
			LevelIdList_.Add(p1.LevelIdList_);
			if (LevelIdList_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				LevelIdList_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			LevelIdList_.Add(p1.LevelIdList_);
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
			case 26u:
				if (LevelIdList_ == CommonFields.DefaultInts)
				{
					LevelIdList_ = CommonFields.TempInts;
					LevelIdList_.AddEntriesFrom(p1, _repeated_LevelIdList_codec);
					if (LevelIdList_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						LevelIdList_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					LevelIdList_.AddEntriesFrom(p1, _repeated_LevelIdList_codec);
				}
				break;
			}
		}
	}
}
