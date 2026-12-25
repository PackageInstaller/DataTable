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
	public ConfigDataFestiveHotSpring(ConfigDataFestiveHotSpring p1)
		: this()
	{
		ID_ = p1.ID_;
		NeedFestiveLevel_ = p1.NeedFestiveLevel_;
		SwimChar_ = p1.SwimChar_.Clone();
		SwimCharMax_ = p1.SwimCharMax_;
		WalkChar_ = p1.WalkChar_.Clone();
		WalkCharMax_ = p1.WalkCharMax_;
		RefreshTime_ = p1.RefreshTime_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataFestiveHotSpring Clone()
	{
		return new ConfigDataFestiveHotSpring(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataFestiveHotSpring);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataFestiveHotSpring p1)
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
		if (NeedFestiveLevel != p1.NeedFestiveLevel)
		{
			return false;
		}
		if (!SwimChar_.Equals(p1.SwimChar_))
		{
			return false;
		}
		if (SwimCharMax != p1.SwimCharMax)
		{
			return false;
		}
		if (!WalkChar_.Equals(p1.WalkChar_))
		{
			return false;
		}
		if (WalkCharMax != p1.WalkCharMax)
		{
			return false;
		}
		if (RefreshTime != p1.RefreshTime)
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		if (NeedFestiveLevel != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(NeedFestiveLevel);
		}
		SwimChar_.WriteTo(p1, _repeated_SwimChar_codec);
		if (SwimCharMax != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(SwimCharMax);
		}
		WalkChar_.WriteTo(p1, _repeated_WalkChar_codec);
		if (WalkCharMax != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(WalkCharMax);
		}
		if (RefreshTime != 0)
		{
			p1.WriteRawTag(64);
			p1.WriteInt32(RefreshTime);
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
	public void MergeFrom(ConfigDataFestiveHotSpring p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.NeedFestiveLevel != 0)
		{
			NeedFestiveLevel = p1.NeedFestiveLevel;
		}
		if (SwimChar_ == CommonFields.DefaultId2Chars)
		{
			SwimChar_ = CommonFields.TempId2Chars;
			SwimChar_.Add(p1.SwimChar_);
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
			SwimChar_.Add(p1.SwimChar_);
		}
		if (p1.SwimCharMax != 0)
		{
			SwimCharMax = p1.SwimCharMax;
		}
		if (WalkChar_ == CommonFields.DefaultId2Chars)
		{
			WalkChar_ = CommonFields.TempId2Chars;
			WalkChar_.Add(p1.WalkChar_);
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
			WalkChar_.Add(p1.WalkChar_);
		}
		if (p1.WalkCharMax != 0)
		{
			WalkCharMax = p1.WalkCharMax;
		}
		if (p1.RefreshTime != 0)
		{
			RefreshTime = p1.RefreshTime;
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
				NeedFestiveLevel = p1.ReadInt32();
				break;
			case 34u:
				if (SwimChar_ == CommonFields.DefaultId2Chars)
				{
					SwimChar_ = CommonFields.TempId2Chars;
					SwimChar_.AddEntriesFrom(p1, _repeated_SwimChar_codec);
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
					SwimChar_.AddEntriesFrom(p1, _repeated_SwimChar_codec);
				}
				break;
			case 40u:
				SwimCharMax = p1.ReadInt32();
				break;
			case 50u:
				if (WalkChar_ == CommonFields.DefaultId2Chars)
				{
					WalkChar_ = CommonFields.TempId2Chars;
					WalkChar_.AddEntriesFrom(p1, _repeated_WalkChar_codec);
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
					WalkChar_.AddEntriesFrom(p1, _repeated_WalkChar_codec);
				}
				break;
			case 56u:
				WalkCharMax = p1.ReadInt32();
				break;
			case 64u:
				RefreshTime = p1.ReadInt32();
				break;
			}
		}
	}
}
