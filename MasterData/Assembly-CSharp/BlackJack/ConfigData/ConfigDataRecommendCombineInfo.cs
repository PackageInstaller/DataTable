using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataRecommendCombineInfo : IMessage<ConfigDataRecommendCombineInfo>, IMessage, IEquatable<ConfigDataRecommendCombineInfo>, IDeepCloneable<ConfigDataRecommendCombineInfo>
{
	private static readonly MessageParser<ConfigDataRecommendCombineInfo> _parser = new MessageParser<ConfigDataRecommendCombineInfo>(() => new ConfigDataRecommendCombineInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int RecHeroListFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_RecHeroList_codec = FieldCodec.ForInt32(26u);

	private RepeatedField<int> RecHeroList_ = CommonFields.DefaultInts;

	public const int ContainHeroMinCountFieldNumber = 4;

	private int ContainHeroMinCount_;

	public const int RecTypeStateFieldNumber = 5;

	private string RecTypeState_ = "";

	public const int RecReasonStrKeyFieldNumber = 6;

	private string RecReasonStrKey_ = "";

	public const int SuitedPlayPatternStrKeyFieldNumber = 7;

	private string SuitedPlayPatternStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataRecommendCombineInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataRecommendCombineInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<int> RecHeroList => RecHeroList_;

	[DebuggerNonUserCode]
	public int ContainHeroMinCount
	{
		get
		{
			return ContainHeroMinCount_;
		}
		set
		{
			ContainHeroMinCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string RecTypeState
	{
		get
		{
			return RecTypeState_;
		}
		set
		{
			RecTypeState_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string RecReasonStrKey
	{
		get
		{
			return RecReasonStrKey_;
		}
		set
		{
			RecReasonStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string RecReason => ConfigDataUtils._0024Shb(RecReasonStrKey);

	[DebuggerNonUserCode]
	public string SuitedPlayPatternStrKey
	{
		get
		{
			return SuitedPlayPatternStrKey_;
		}
		set
		{
			SuitedPlayPatternStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string SuitedPlayPattern => ConfigDataUtils._0024Shb(SuitedPlayPatternStrKey);

	[DebuggerNonUserCode]
	public ConfigDataRecommendCombineInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataRecommendCombineInfo(ConfigDataRecommendCombineInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		RecHeroList_ = p1.RecHeroList_.Clone();
		ContainHeroMinCount_ = p1.ContainHeroMinCount_;
		RecTypeState_ = p1.RecTypeState_;
		RecReasonStrKey_ = p1.RecReasonStrKey_;
		SuitedPlayPatternStrKey_ = p1.SuitedPlayPatternStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataRecommendCombineInfo Clone()
	{
		return new ConfigDataRecommendCombineInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataRecommendCombineInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataRecommendCombineInfo p1)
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
		if (!RecHeroList_.Equals(p1.RecHeroList_))
		{
			return false;
		}
		if (ContainHeroMinCount != p1.ContainHeroMinCount)
		{
			return false;
		}
		if (RecTypeState != p1.RecTypeState)
		{
			return false;
		}
		if (RecReasonStrKey != p1.RecReasonStrKey)
		{
			return false;
		}
		if (SuitedPlayPatternStrKey != p1.SuitedPlayPatternStrKey)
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
		num ^= RecHeroList_.GetHashCode();
		if (ContainHeroMinCount != 0)
		{
			num ^= ContainHeroMinCount.GetHashCode();
		}
		if (RecTypeState.Length != 0)
		{
			num ^= RecTypeState.GetHashCode();
		}
		if (RecReasonStrKey.Length != 0)
		{
			num ^= RecReasonStrKey.GetHashCode();
		}
		if (SuitedPlayPatternStrKey.Length != 0)
		{
			num ^= SuitedPlayPatternStrKey.GetHashCode();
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
		RecHeroList_.WriteTo(p1, _repeated_RecHeroList_codec);
		if (ContainHeroMinCount != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(ContainHeroMinCount);
		}
		if (RecTypeState.Length != 0)
		{
			p1.WriteRawTag(42);
			p1.WriteString(RecTypeState);
		}
		if (RecReasonStrKey.Length != 0)
		{
			p1.WriteRawTag(50);
			p1.WriteString(RecReasonStrKey);
		}
		if (SuitedPlayPatternStrKey.Length != 0)
		{
			p1.WriteRawTag(58);
			p1.WriteString(SuitedPlayPatternStrKey);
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
		num += RecHeroList_.CalculateSize(_repeated_RecHeroList_codec);
		if (ContainHeroMinCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ContainHeroMinCount);
		}
		if (RecTypeState.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(RecTypeState);
		}
		if (RecReasonStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(RecReasonStrKey);
		}
		if (SuitedPlayPatternStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(SuitedPlayPatternStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataRecommendCombineInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (RecHeroList_ == CommonFields.DefaultInts)
		{
			RecHeroList_ = CommonFields.TempInts;
			RecHeroList_.Add(p1.RecHeroList_);
			if (RecHeroList_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				RecHeroList_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			RecHeroList_.Add(p1.RecHeroList_);
		}
		if (p1.ContainHeroMinCount != 0)
		{
			ContainHeroMinCount = p1.ContainHeroMinCount;
		}
		if (p1.RecTypeState.Length != 0)
		{
			RecTypeState = p1.RecTypeState;
		}
		if (p1.RecReasonStrKey.Length != 0)
		{
			RecReasonStrKey = p1.RecReasonStrKey;
		}
		if (p1.SuitedPlayPatternStrKey.Length != 0)
		{
			SuitedPlayPatternStrKey = p1.SuitedPlayPatternStrKey;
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
				if (RecHeroList_ == CommonFields.DefaultInts)
				{
					RecHeroList_ = CommonFields.TempInts;
					RecHeroList_.AddEntriesFrom(p1, _repeated_RecHeroList_codec);
					if (RecHeroList_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						RecHeroList_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					RecHeroList_.AddEntriesFrom(p1, _repeated_RecHeroList_codec);
				}
				break;
			case 32u:
				ContainHeroMinCount = p1.ReadInt32();
				break;
			case 42u:
				RecTypeState = string.Intern(p1.ReadString());
				break;
			case 50u:
				RecReasonStrKey = string.Intern(p1.ReadString());
				break;
			case 58u:
				SuitedPlayPatternStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
