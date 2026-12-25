using System;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataJiuRuProAffixGroupInfo : IMessage<ConfigDataJiuRuProAffixGroupInfo>, IMessage, IEquatable<ConfigDataJiuRuProAffixGroupInfo>, IDeepCloneable<ConfigDataJiuRuProAffixGroupInfo>
{
	public List<ConfigDataJiuRuProAffixInfo> AffixInfos = new List<ConfigDataJiuRuProAffixInfo>();

	private static readonly MessageParser<ConfigDataJiuRuProAffixGroupInfo> _parser = new MessageParser<ConfigDataJiuRuProAffixGroupInfo>(() => new ConfigDataJiuRuProAffixGroupInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int AffixIdsFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_AffixIds_codec = FieldCodec.ForInt32(26u);

	private RepeatedField<int> AffixIds_ = CommonFields.DefaultInts;

	public const int LevelRangeFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_LevelRange_codec = FieldCodec.ForInt32(34u);

	private RepeatedField<int> LevelRange_ = CommonFields.DefaultInts;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataJiuRuProAffixGroupInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataJiuRuProAffixGroupInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<int> AffixIds => AffixIds_;

	[DebuggerNonUserCode]
	public RepeatedField<int> LevelRange => LevelRange_;

	[DebuggerNonUserCode]
	public ConfigDataJiuRuProAffixGroupInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataJiuRuProAffixGroupInfo(ConfigDataJiuRuProAffixGroupInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		AffixIds_ = p1.AffixIds_.Clone();
		LevelRange_ = p1.LevelRange_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataJiuRuProAffixGroupInfo Clone()
	{
		return new ConfigDataJiuRuProAffixGroupInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataJiuRuProAffixGroupInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataJiuRuProAffixGroupInfo p1)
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
		if (!AffixIds_.Equals(p1.AffixIds_))
		{
			return false;
		}
		if (!LevelRange_.Equals(p1.LevelRange_))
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
		num ^= AffixIds_.GetHashCode();
		num ^= LevelRange_.GetHashCode();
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
		AffixIds_.WriteTo(p1, _repeated_AffixIds_codec);
		LevelRange_.WriteTo(p1, _repeated_LevelRange_codec);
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
		num += AffixIds_.CalculateSize(_repeated_AffixIds_codec);
		num += LevelRange_.CalculateSize(_repeated_LevelRange_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataJiuRuProAffixGroupInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (AffixIds_ == CommonFields.DefaultInts)
		{
			AffixIds_ = CommonFields.TempInts;
			AffixIds_.Add(p1.AffixIds_);
			if (AffixIds_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				AffixIds_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			AffixIds_.Add(p1.AffixIds_);
		}
		if (LevelRange_ == CommonFields.DefaultInts)
		{
			LevelRange_ = CommonFields.TempInts;
			LevelRange_.Add(p1.LevelRange_);
			if (LevelRange_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				LevelRange_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			LevelRange_.Add(p1.LevelRange_);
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
				if (AffixIds_ == CommonFields.DefaultInts)
				{
					AffixIds_ = CommonFields.TempInts;
					AffixIds_.AddEntriesFrom(p1, _repeated_AffixIds_codec);
					if (AffixIds_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						AffixIds_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					AffixIds_.AddEntriesFrom(p1, _repeated_AffixIds_codec);
				}
				break;
			case 32u:
			case 34u:
				if (LevelRange_ == CommonFields.DefaultInts)
				{
					LevelRange_ = CommonFields.TempInts;
					LevelRange_.AddEntriesFrom(p1, _repeated_LevelRange_codec);
					if (LevelRange_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						LevelRange_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					LevelRange_.AddEntriesFrom(p1, _repeated_LevelRange_codec);
				}
				break;
			}
		}
	}
}
