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
	public ConfigDataJiuRuProAffixGroupInfo(ConfigDataJiuRuProAffixGroupInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		AffixIds_ = _1.AffixIds_.Clone();
		LevelRange_ = _1.LevelRange_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataJiuRuProAffixGroupInfo Clone()
	{
		return new ConfigDataJiuRuProAffixGroupInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataJiuRuProAffixGroupInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataJiuRuProAffixGroupInfo _1)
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
		if (!AffixIds_.Equals(_1.AffixIds_))
		{
			return false;
		}
		if (!LevelRange_.Equals(_1.LevelRange_))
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		AffixIds_.WriteTo(_1, _repeated_AffixIds_codec);
		LevelRange_.WriteTo(_1, _repeated_LevelRange_codec);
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
		num += AffixIds_.CalculateSize(_repeated_AffixIds_codec);
		num += LevelRange_.CalculateSize(_repeated_LevelRange_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataJiuRuProAffixGroupInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (AffixIds_ == CommonFields.DefaultInts)
		{
			AffixIds_ = CommonFields.TempInts;
			AffixIds_.Add(_1.AffixIds_);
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
			AffixIds_.Add(_1.AffixIds_);
		}
		if (LevelRange_ == CommonFields.DefaultInts)
		{
			LevelRange_ = CommonFields.TempInts;
			LevelRange_.Add(_1.LevelRange_);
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
			LevelRange_.Add(_1.LevelRange_);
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
			case 26u:
				if (AffixIds_ == CommonFields.DefaultInts)
				{
					AffixIds_ = CommonFields.TempInts;
					AffixIds_.AddEntriesFrom(_1, _repeated_AffixIds_codec);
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
					AffixIds_.AddEntriesFrom(_1, _repeated_AffixIds_codec);
				}
				break;
			case 32u:
			case 34u:
				if (LevelRange_ == CommonFields.DefaultInts)
				{
					LevelRange_ = CommonFields.TempInts;
					LevelRange_.AddEntriesFrom(_1, _repeated_LevelRange_codec);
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
					LevelRange_.AddEntriesFrom(_1, _repeated_LevelRange_codec);
				}
				break;
			}
		}
	}
}
