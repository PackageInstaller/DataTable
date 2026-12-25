using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataPresentFormInfo : IMessage<ConfigDataPresentFormInfo>, IMessage, IEquatable<ConfigDataPresentFormInfo>, IDeepCloneable<ConfigDataPresentFormInfo>
{
	private static readonly MessageParser<ConfigDataPresentFormInfo> _parser = new MessageParser<ConfigDataPresentFormInfo>(() => new ConfigDataPresentFormInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int SelectTimes2RewardDropIdFieldNumber = 3;

	private static readonly FieldCodec<PresentFormRewardInfo> _repeated_SelectTimes2RewardDropId_codec = FieldCodec.ForMessage(26u, PresentFormRewardInfo.Parser);

	private RepeatedField<PresentFormRewardInfo> SelectTimes2RewardDropId_ = CommonFields.DefaultPresentFormRewardInfos;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataPresentFormInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataPresentFormInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<PresentFormRewardInfo> SelectTimes2RewardDropId => SelectTimes2RewardDropId_;

	[DebuggerNonUserCode]
	public ConfigDataPresentFormInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataPresentFormInfo(ConfigDataPresentFormInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		SelectTimes2RewardDropId_ = p1.SelectTimes2RewardDropId_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataPresentFormInfo Clone()
	{
		return new ConfigDataPresentFormInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataPresentFormInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataPresentFormInfo p1)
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
		if (!SelectTimes2RewardDropId_.Equals(p1.SelectTimes2RewardDropId_))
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
		num ^= SelectTimes2RewardDropId_.GetHashCode();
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
		SelectTimes2RewardDropId_.WriteTo(p1, _repeated_SelectTimes2RewardDropId_codec);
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
		num += SelectTimes2RewardDropId_.CalculateSize(_repeated_SelectTimes2RewardDropId_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataPresentFormInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (SelectTimes2RewardDropId_ == CommonFields.DefaultPresentFormRewardInfos)
		{
			SelectTimes2RewardDropId_ = CommonFields.TempPresentFormRewardInfos;
			SelectTimes2RewardDropId_.Add(p1.SelectTimes2RewardDropId_);
			if (SelectTimes2RewardDropId_.Count != 0)
			{
				CommonFields.TempPresentFormRewardInfos = new RepeatedField<PresentFormRewardInfo>();
			}
			else
			{
				SelectTimes2RewardDropId_ = CommonFields.DefaultPresentFormRewardInfos;
			}
		}
		else
		{
			SelectTimes2RewardDropId_.Add(p1.SelectTimes2RewardDropId_);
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
			case 26u:
				if (SelectTimes2RewardDropId_ == CommonFields.DefaultPresentFormRewardInfos)
				{
					SelectTimes2RewardDropId_ = CommonFields.TempPresentFormRewardInfos;
					SelectTimes2RewardDropId_.AddEntriesFrom(p1, _repeated_SelectTimes2RewardDropId_codec);
					if (SelectTimes2RewardDropId_.Count != 0)
					{
						CommonFields.TempPresentFormRewardInfos = new RepeatedField<PresentFormRewardInfo>();
					}
					else
					{
						SelectTimes2RewardDropId_ = CommonFields.DefaultPresentFormRewardInfos;
					}
				}
				else
				{
					SelectTimes2RewardDropId_.AddEntriesFrom(p1, _repeated_SelectTimes2RewardDropId_codec);
				}
				break;
			}
		}
	}
}
