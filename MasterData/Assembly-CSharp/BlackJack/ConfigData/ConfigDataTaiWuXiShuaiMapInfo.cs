using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataTaiWuXiShuaiMapInfo : IMessage<ConfigDataTaiWuXiShuaiMapInfo>, IMessage, IEquatable<ConfigDataTaiWuXiShuaiMapInfo>, IDeepCloneable<ConfigDataTaiWuXiShuaiMapInfo>
{
	private static readonly MessageParser<ConfigDataTaiWuXiShuaiMapInfo> _parser = new MessageParser<ConfigDataTaiWuXiShuaiMapInfo>(() => new ConfigDataTaiWuXiShuaiMapInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int CatchNodeIdsFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_CatchNodeIds_codec = FieldCodec.ForInt32(26u);

	private RepeatedField<int> CatchNodeIds_ = CommonFields.DefaultInts;

	public const int OtherNodeIdsFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_OtherNodeIds_codec = FieldCodec.ForInt32(34u);

	private RepeatedField<int> OtherNodeIds_ = CommonFields.DefaultInts;

	public const int UnlockConditionListFieldNumber = 5;

	private static readonly FieldCodec<ConditionInfo> _repeated_UnlockConditionList_codec = FieldCodec.ForMessage(42u, ConditionInfo.Parser);

	private RepeatedField<ConditionInfo> UnlockConditionList_ = CommonFields.DefaultConditionInfos;

	public const int LinkageMapClientIdFieldNumber = 6;

	private int LinkageMapClientId_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataTaiWuXiShuaiMapInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataTaiWuXiShuaiMapInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<int> CatchNodeIds => CatchNodeIds_;

	[DebuggerNonUserCode]
	public RepeatedField<int> OtherNodeIds => OtherNodeIds_;

	[DebuggerNonUserCode]
	public RepeatedField<ConditionInfo> UnlockConditionList => UnlockConditionList_;

	[DebuggerNonUserCode]
	public int LinkageMapClientId
	{
		get
		{
			return LinkageMapClientId_;
		}
		set
		{
			LinkageMapClientId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataTaiWuXiShuaiMapInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataTaiWuXiShuaiMapInfo(ConfigDataTaiWuXiShuaiMapInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		CatchNodeIds_ = p1.CatchNodeIds_.Clone();
		OtherNodeIds_ = p1.OtherNodeIds_.Clone();
		UnlockConditionList_ = p1.UnlockConditionList_.Clone();
		LinkageMapClientId_ = p1.LinkageMapClientId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataTaiWuXiShuaiMapInfo Clone()
	{
		return new ConfigDataTaiWuXiShuaiMapInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataTaiWuXiShuaiMapInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataTaiWuXiShuaiMapInfo p1)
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
		if (!CatchNodeIds_.Equals(p1.CatchNodeIds_))
		{
			return false;
		}
		if (!OtherNodeIds_.Equals(p1.OtherNodeIds_))
		{
			return false;
		}
		if (!UnlockConditionList_.Equals(p1.UnlockConditionList_))
		{
			return false;
		}
		if (LinkageMapClientId != p1.LinkageMapClientId)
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
		num ^= CatchNodeIds_.GetHashCode();
		num ^= OtherNodeIds_.GetHashCode();
		num ^= UnlockConditionList_.GetHashCode();
		if (LinkageMapClientId != 0)
		{
			num ^= LinkageMapClientId.GetHashCode();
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
		CatchNodeIds_.WriteTo(p1, _repeated_CatchNodeIds_codec);
		OtherNodeIds_.WriteTo(p1, _repeated_OtherNodeIds_codec);
		UnlockConditionList_.WriteTo(p1, _repeated_UnlockConditionList_codec);
		if (LinkageMapClientId != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(LinkageMapClientId);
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
		num += CatchNodeIds_.CalculateSize(_repeated_CatchNodeIds_codec);
		num += OtherNodeIds_.CalculateSize(_repeated_OtherNodeIds_codec);
		num += UnlockConditionList_.CalculateSize(_repeated_UnlockConditionList_codec);
		if (LinkageMapClientId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LinkageMapClientId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataTaiWuXiShuaiMapInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (CatchNodeIds_ == CommonFields.DefaultInts)
		{
			CatchNodeIds_ = CommonFields.TempInts;
			CatchNodeIds_.Add(p1.CatchNodeIds_);
			if (CatchNodeIds_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				CatchNodeIds_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			CatchNodeIds_.Add(p1.CatchNodeIds_);
		}
		if (OtherNodeIds_ == CommonFields.DefaultInts)
		{
			OtherNodeIds_ = CommonFields.TempInts;
			OtherNodeIds_.Add(p1.OtherNodeIds_);
			if (OtherNodeIds_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				OtherNodeIds_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			OtherNodeIds_.Add(p1.OtherNodeIds_);
		}
		if (UnlockConditionList_ == CommonFields.DefaultConditionInfos)
		{
			UnlockConditionList_ = CommonFields.TempConditionInfos;
			UnlockConditionList_.Add(p1.UnlockConditionList_);
			if (UnlockConditionList_.Count != 0)
			{
				CommonFields.TempConditionInfos = new RepeatedField<ConditionInfo>();
			}
			else
			{
				UnlockConditionList_ = CommonFields.DefaultConditionInfos;
			}
		}
		else
		{
			UnlockConditionList_.Add(p1.UnlockConditionList_);
		}
		if (p1.LinkageMapClientId != 0)
		{
			LinkageMapClientId = p1.LinkageMapClientId;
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
				if (CatchNodeIds_ == CommonFields.DefaultInts)
				{
					CatchNodeIds_ = CommonFields.TempInts;
					CatchNodeIds_.AddEntriesFrom(p1, _repeated_CatchNodeIds_codec);
					if (CatchNodeIds_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						CatchNodeIds_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					CatchNodeIds_.AddEntriesFrom(p1, _repeated_CatchNodeIds_codec);
				}
				break;
			case 32u:
			case 34u:
				if (OtherNodeIds_ == CommonFields.DefaultInts)
				{
					OtherNodeIds_ = CommonFields.TempInts;
					OtherNodeIds_.AddEntriesFrom(p1, _repeated_OtherNodeIds_codec);
					if (OtherNodeIds_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						OtherNodeIds_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					OtherNodeIds_.AddEntriesFrom(p1, _repeated_OtherNodeIds_codec);
				}
				break;
			case 42u:
				if (UnlockConditionList_ == CommonFields.DefaultConditionInfos)
				{
					UnlockConditionList_ = CommonFields.TempConditionInfos;
					UnlockConditionList_.AddEntriesFrom(p1, _repeated_UnlockConditionList_codec);
					if (UnlockConditionList_.Count != 0)
					{
						CommonFields.TempConditionInfos = new RepeatedField<ConditionInfo>();
					}
					else
					{
						UnlockConditionList_ = CommonFields.DefaultConditionInfos;
					}
				}
				else
				{
					UnlockConditionList_.AddEntriesFrom(p1, _repeated_UnlockConditionList_codec);
				}
				break;
			case 48u:
				LinkageMapClientId = p1.ReadInt32();
				break;
			}
		}
	}
}
