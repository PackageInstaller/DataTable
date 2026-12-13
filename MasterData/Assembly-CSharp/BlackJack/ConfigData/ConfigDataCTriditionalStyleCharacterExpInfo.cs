using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataCTriditionalStyleCharacterExpInfo : IMessage<ConfigDataCTriditionalStyleCharacterExpInfo>, IMessage, IEquatable<ConfigDataCTriditionalStyleCharacterExpInfo>, IDeepCloneable<ConfigDataCTriditionalStyleCharacterExpInfo>
{
	private static readonly MessageParser<ConfigDataCTriditionalStyleCharacterExpInfo> _parser = new MessageParser<ConfigDataCTriditionalStyleCharacterExpInfo>(() => new ConfigDataCTriditionalStyleCharacterExpInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int KillExpFieldNumber = 3;

	private int KillExp_;

	public const int KillScoreFieldNumber = 4;

	private int KillScore_;

	public const int KillBufGroupListFieldNumber = 5;

	private static readonly FieldCodec<int> _repeated_KillBufGroupList_codec = FieldCodec.ForInt32(42u);

	private RepeatedField<int> KillBufGroupList_ = CommonFields.DefaultInts;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataCTriditionalStyleCharacterExpInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataCTriditionalStyleCharacterExpInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int KillExp
	{
		get
		{
			return KillExp_;
		}
		set
		{
			KillExp_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int KillScore
	{
		get
		{
			return KillScore_;
		}
		set
		{
			KillScore_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> KillBufGroupList => KillBufGroupList_;

	[DebuggerNonUserCode]
	public ConfigDataCTriditionalStyleCharacterExpInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataCTriditionalStyleCharacterExpInfo(ConfigDataCTriditionalStyleCharacterExpInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		KillExp_ = _1.KillExp_;
		KillScore_ = _1.KillScore_;
		KillBufGroupList_ = _1.KillBufGroupList_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataCTriditionalStyleCharacterExpInfo Clone()
	{
		return new ConfigDataCTriditionalStyleCharacterExpInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataCTriditionalStyleCharacterExpInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataCTriditionalStyleCharacterExpInfo _1)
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
		if (KillExp != _1.KillExp)
		{
			return false;
		}
		if (KillScore != _1.KillScore)
		{
			return false;
		}
		if (!KillBufGroupList_.Equals(_1.KillBufGroupList_))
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
		if (KillExp != 0)
		{
			num ^= KillExp.GetHashCode();
		}
		if (KillScore != 0)
		{
			num ^= KillScore.GetHashCode();
		}
		num ^= KillBufGroupList_.GetHashCode();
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
		if (KillExp != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(KillExp);
		}
		if (KillScore != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(KillScore);
		}
		KillBufGroupList_.WriteTo(_1, _repeated_KillBufGroupList_codec);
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
		if (KillExp != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(KillExp);
		}
		if (KillScore != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(KillScore);
		}
		num += KillBufGroupList_.CalculateSize(_repeated_KillBufGroupList_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataCTriditionalStyleCharacterExpInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.KillExp != 0)
		{
			KillExp = _1.KillExp;
		}
		if (_1.KillScore != 0)
		{
			KillScore = _1.KillScore;
		}
		if (KillBufGroupList_ == CommonFields.DefaultInts)
		{
			KillBufGroupList_ = CommonFields.TempInts;
			KillBufGroupList_.Add(_1.KillBufGroupList_);
			if (KillBufGroupList_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				KillBufGroupList_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			KillBufGroupList_.Add(_1.KillBufGroupList_);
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
				KillExp = _1.ReadInt32();
				break;
			case 32u:
				KillScore = _1.ReadInt32();
				break;
			case 40u:
			case 42u:
				if (KillBufGroupList_ == CommonFields.DefaultInts)
				{
					KillBufGroupList_ = CommonFields.TempInts;
					KillBufGroupList_.AddEntriesFrom(_1, _repeated_KillBufGroupList_codec);
					if (KillBufGroupList_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						KillBufGroupList_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					KillBufGroupList_.AddEntriesFrom(_1, _repeated_KillBufGroupList_codec);
				}
				break;
			}
		}
	}
}
