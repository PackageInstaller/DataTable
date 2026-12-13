using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataFestiveHotSpring : IMessage<ConfigDataFestiveHotSpring>, IMessage, IEquatable<ConfigDataFestiveHotSpring>, IDeepCloneable<ConfigDataFestiveHotSpring>
{
	private static readonly MessageParser<ConfigDataFestiveHotSpring> _parser = new MessageParser<ConfigDataFestiveHotSpring>(() => new ConfigDataFestiveHotSpring());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int NeedFestiveLevelFieldNumber = 3;

	private int NeedFestiveLevel_;

	public const int SwimCharFieldNumber = 4;

	private static readonly FieldCodec<Id2Char> _repeated_SwimChar_codec = FieldCodec.ForMessage(34u, Id2Char.Parser);

	private RepeatedField<Id2Char> SwimChar_ = CommonFields.DefaultId2Chars;

	public const int SwimCharMaxFieldNumber = 5;

	private int SwimCharMax_;

	public const int WalkCharFieldNumber = 6;

	private static readonly FieldCodec<Id2Char> _repeated_WalkChar_codec = FieldCodec.ForMessage(50u, Id2Char.Parser);

	private RepeatedField<Id2Char> WalkChar_ = CommonFields.DefaultId2Chars;

	public const int WalkCharMaxFieldNumber = 7;

	private int WalkCharMax_;

	public const int RefreshTimeFieldNumber = 8;

	private int RefreshTime_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataFestiveHotSpring> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataFestiveHotSpringReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int NeedFestiveLevel
	{
		get
		{
			return NeedFestiveLevel_;
		}
		set
		{
			NeedFestiveLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<Id2Char> SwimChar => SwimChar_;

	[DebuggerNonUserCode]
	public int SwimCharMax
	{
		get
		{
			return SwimCharMax_;
		}
		set
		{
			SwimCharMax_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<Id2Char> WalkChar => WalkChar_;

	[DebuggerNonUserCode]
	public int WalkCharMax
	{
		get
		{
			return WalkCharMax_;
		}
		set
		{
			WalkCharMax_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int RefreshTime
	{
		get
		{
			return RefreshTime_;
		}
		set
		{
			RefreshTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataFestiveHotSpring()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataFestiveHotSpring(ConfigDataFestiveHotSpring _1)
		: this()
	{
		ID_ = _1.ID_;
		NeedFestiveLevel_ = _1.NeedFestiveLevel_;
		SwimChar_ = _1.SwimChar_.Clone();
		SwimCharMax_ = _1.SwimCharMax_;
		WalkChar_ = _1.WalkChar_.Clone();
		WalkCharMax_ = _1.WalkCharMax_;
		RefreshTime_ = _1.RefreshTime_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataFestiveHotSpring Clone()
	{
		return new ConfigDataFestiveHotSpring(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataFestiveHotSpring);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataFestiveHotSpring _1)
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
		if (NeedFestiveLevel != _1.NeedFestiveLevel)
		{
			return false;
		}
		if (!SwimChar_.Equals(_1.SwimChar_))
		{
			return false;
		}
		if (SwimCharMax != _1.SwimCharMax)
		{
			return false;
		}
		if (!WalkChar_.Equals(_1.WalkChar_))
		{
			return false;
		}
		if (WalkCharMax != _1.WalkCharMax)
		{
			return false;
		}
		if (RefreshTime != _1.RefreshTime)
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
		if (NeedFestiveLevel != 0)
		{
			num ^= NeedFestiveLevel.GetHashCode();
		}
		num ^= SwimChar_.GetHashCode();
		if (SwimCharMax != 0)
		{
			num ^= SwimCharMax.GetHashCode();
		}
		num ^= WalkChar_.GetHashCode();
		if (WalkCharMax != 0)
		{
			num ^= WalkCharMax.GetHashCode();
		}
		if (RefreshTime != 0)
		{
			num ^= RefreshTime.GetHashCode();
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (NeedFestiveLevel != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(NeedFestiveLevel);
		}
		SwimChar_.WriteTo(_1, _repeated_SwimChar_codec);
		if (SwimCharMax != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(SwimCharMax);
		}
		WalkChar_.WriteTo(_1, _repeated_WalkChar_codec);
		if (WalkCharMax != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteInt32(WalkCharMax);
		}
		if (RefreshTime != 0)
		{
			_1.WriteRawTag(64);
			_1.WriteInt32(RefreshTime);
		}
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
		if (NeedFestiveLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(NeedFestiveLevel);
		}
		num += SwimChar_.CalculateSize(_repeated_SwimChar_codec);
		if (SwimCharMax != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SwimCharMax);
		}
		num += WalkChar_.CalculateSize(_repeated_WalkChar_codec);
		if (WalkCharMax != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(WalkCharMax);
		}
		if (RefreshTime != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RefreshTime);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataFestiveHotSpring _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.NeedFestiveLevel != 0)
		{
			NeedFestiveLevel = _1.NeedFestiveLevel;
		}
		if (SwimChar_ == CommonFields.DefaultId2Chars)
		{
			SwimChar_ = CommonFields.TempId2Chars;
			SwimChar_.Add(_1.SwimChar_);
			if (SwimChar_.Count != 0)
			{
				CommonFields.TempId2Chars = new RepeatedField<Id2Char>();
			}
			else
			{
				SwimChar_ = CommonFields.DefaultId2Chars;
			}
		}
		else
		{
			SwimChar_.Add(_1.SwimChar_);
		}
		if (_1.SwimCharMax != 0)
		{
			SwimCharMax = _1.SwimCharMax;
		}
		if (WalkChar_ == CommonFields.DefaultId2Chars)
		{
			WalkChar_ = CommonFields.TempId2Chars;
			WalkChar_.Add(_1.WalkChar_);
			if (WalkChar_.Count != 0)
			{
				CommonFields.TempId2Chars = new RepeatedField<Id2Char>();
			}
			else
			{
				WalkChar_ = CommonFields.DefaultId2Chars;
			}
		}
		else
		{
			WalkChar_.Add(_1.WalkChar_);
		}
		if (_1.WalkCharMax != 0)
		{
			WalkCharMax = _1.WalkCharMax;
		}
		if (_1.RefreshTime != 0)
		{
			RefreshTime = _1.RefreshTime;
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
				NeedFestiveLevel = _1.ReadInt32();
				break;
			case 34u:
				if (SwimChar_ == CommonFields.DefaultId2Chars)
				{
					SwimChar_ = CommonFields.TempId2Chars;
					SwimChar_.AddEntriesFrom(_1, _repeated_SwimChar_codec);
					if (SwimChar_.Count != 0)
					{
						CommonFields.TempId2Chars = new RepeatedField<Id2Char>();
					}
					else
					{
						SwimChar_ = CommonFields.DefaultId2Chars;
					}
				}
				else
				{
					SwimChar_.AddEntriesFrom(_1, _repeated_SwimChar_codec);
				}
				break;
			case 40u:
				SwimCharMax = _1.ReadInt32();
				break;
			case 50u:
				if (WalkChar_ == CommonFields.DefaultId2Chars)
				{
					WalkChar_ = CommonFields.TempId2Chars;
					WalkChar_.AddEntriesFrom(_1, _repeated_WalkChar_codec);
					if (WalkChar_.Count != 0)
					{
						CommonFields.TempId2Chars = new RepeatedField<Id2Char>();
					}
					else
					{
						WalkChar_ = CommonFields.DefaultId2Chars;
					}
				}
				else
				{
					WalkChar_.AddEntriesFrom(_1, _repeated_WalkChar_codec);
				}
				break;
			case 56u:
				WalkCharMax = _1.ReadInt32();
				break;
			case 64u:
				RefreshTime = _1.ReadInt32();
				break;
			}
		}
	}
}
