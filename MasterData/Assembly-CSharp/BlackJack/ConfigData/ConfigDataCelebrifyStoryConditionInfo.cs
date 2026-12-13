using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataCelebrifyStoryConditionInfo : IMessage<ConfigDataCelebrifyStoryConditionInfo>, IMessage, IEquatable<ConfigDataCelebrifyStoryConditionInfo>, IDeepCloneable<ConfigDataCelebrifyStoryConditionInfo>
{
	private static readonly MessageParser<ConfigDataCelebrifyStoryConditionInfo> _parser = new MessageParser<ConfigDataCelebrifyStoryConditionInfo>(() => new ConfigDataCelebrifyStoryConditionInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int PropCondsFieldNumber = 3;

	private static readonly FieldCodec<CSPropCondInfo> _repeated_PropConds_codec = FieldCodec.ForMessage(26u, CSPropCondInfo.Parser);

	private RepeatedField<CSPropCondInfo> PropConds_ = CommonFields.DefaultCSPropCondInfos;

	public const int EventCondsFieldNumber = 4;

	private static readonly FieldCodec<CSEventCondInfo> _repeated_EventConds_codec = FieldCodec.ForMessage(34u, CSEventCondInfo.Parser);

	private RepeatedField<CSEventCondInfo> EventConds_ = CommonFields.DefaultCSEventCondInfos;

	public const int GameTimesFieldNumber = 5;

	private int GameTimes_;

	public const int OriginCondsFieldNumber = 6;

	private static readonly FieldCodec<CSOriginCondInfo> _repeated_OriginConds_codec = FieldCodec.ForMessage(50u, CSOriginCondInfo.Parser);

	private RepeatedField<CSOriginCondInfo> OriginConds_ = CommonFields.DefaultCSOriginCondInfos;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataCelebrifyStoryConditionInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataCelebrifyStoryConditionInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<CSPropCondInfo> PropConds => PropConds_;

	[DebuggerNonUserCode]
	public RepeatedField<CSEventCondInfo> EventConds => EventConds_;

	[DebuggerNonUserCode]
	public int GameTimes
	{
		get
		{
			return GameTimes_;
		}
		set
		{
			GameTimes_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<CSOriginCondInfo> OriginConds => OriginConds_;

	[DebuggerNonUserCode]
	public ConfigDataCelebrifyStoryConditionInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataCelebrifyStoryConditionInfo(ConfigDataCelebrifyStoryConditionInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		PropConds_ = _1.PropConds_.Clone();
		EventConds_ = _1.EventConds_.Clone();
		GameTimes_ = _1.GameTimes_;
		OriginConds_ = _1.OriginConds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataCelebrifyStoryConditionInfo Clone()
	{
		return new ConfigDataCelebrifyStoryConditionInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataCelebrifyStoryConditionInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataCelebrifyStoryConditionInfo _1)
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
		if (!PropConds_.Equals(_1.PropConds_))
		{
			return false;
		}
		if (!EventConds_.Equals(_1.EventConds_))
		{
			return false;
		}
		if (GameTimes != _1.GameTimes)
		{
			return false;
		}
		if (!OriginConds_.Equals(_1.OriginConds_))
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
		num ^= PropConds_.GetHashCode();
		num ^= EventConds_.GetHashCode();
		if (GameTimes != 0)
		{
			num ^= GameTimes.GetHashCode();
		}
		num ^= OriginConds_.GetHashCode();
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
		PropConds_.WriteTo(_1, _repeated_PropConds_codec);
		EventConds_.WriteTo(_1, _repeated_EventConds_codec);
		if (GameTimes != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(GameTimes);
		}
		OriginConds_.WriteTo(_1, _repeated_OriginConds_codec);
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
		num += PropConds_.CalculateSize(_repeated_PropConds_codec);
		num += EventConds_.CalculateSize(_repeated_EventConds_codec);
		if (GameTimes != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GameTimes);
		}
		num += OriginConds_.CalculateSize(_repeated_OriginConds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataCelebrifyStoryConditionInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (PropConds_ == CommonFields.DefaultCSPropCondInfos)
		{
			PropConds_ = CommonFields.TempCSPropCondInfos;
			PropConds_.Add(_1.PropConds_);
			if (PropConds_.Count != 0)
			{
				CommonFields.TempCSPropCondInfos = new RepeatedField<CSPropCondInfo>();
			}
			else
			{
				PropConds_ = CommonFields.DefaultCSPropCondInfos;
			}
		}
		else
		{
			PropConds_.Add(_1.PropConds_);
		}
		if (EventConds_ == CommonFields.DefaultCSEventCondInfos)
		{
			EventConds_ = CommonFields.TempCSEventCondInfos;
			EventConds_.Add(_1.EventConds_);
			if (EventConds_.Count != 0)
			{
				CommonFields.TempCSEventCondInfos = new RepeatedField<CSEventCondInfo>();
			}
			else
			{
				EventConds_ = CommonFields.DefaultCSEventCondInfos;
			}
		}
		else
		{
			EventConds_.Add(_1.EventConds_);
		}
		if (_1.GameTimes != 0)
		{
			GameTimes = _1.GameTimes;
		}
		if (OriginConds_ == CommonFields.DefaultCSOriginCondInfos)
		{
			OriginConds_ = CommonFields.TempCSOriginCondInfos;
			OriginConds_.Add(_1.OriginConds_);
			if (OriginConds_.Count != 0)
			{
				CommonFields.TempCSOriginCondInfos = new RepeatedField<CSOriginCondInfo>();
			}
			else
			{
				OriginConds_ = CommonFields.DefaultCSOriginCondInfos;
			}
		}
		else
		{
			OriginConds_.Add(_1.OriginConds_);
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
			case 26u:
				if (PropConds_ == CommonFields.DefaultCSPropCondInfos)
				{
					PropConds_ = CommonFields.TempCSPropCondInfos;
					PropConds_.AddEntriesFrom(_1, _repeated_PropConds_codec);
					if (PropConds_.Count != 0)
					{
						CommonFields.TempCSPropCondInfos = new RepeatedField<CSPropCondInfo>();
					}
					else
					{
						PropConds_ = CommonFields.DefaultCSPropCondInfos;
					}
				}
				else
				{
					PropConds_.AddEntriesFrom(_1, _repeated_PropConds_codec);
				}
				break;
			case 34u:
				if (EventConds_ == CommonFields.DefaultCSEventCondInfos)
				{
					EventConds_ = CommonFields.TempCSEventCondInfos;
					EventConds_.AddEntriesFrom(_1, _repeated_EventConds_codec);
					if (EventConds_.Count != 0)
					{
						CommonFields.TempCSEventCondInfos = new RepeatedField<CSEventCondInfo>();
					}
					else
					{
						EventConds_ = CommonFields.DefaultCSEventCondInfos;
					}
				}
				else
				{
					EventConds_.AddEntriesFrom(_1, _repeated_EventConds_codec);
				}
				break;
			case 40u:
				GameTimes = _1.ReadInt32();
				break;
			case 50u:
				if (OriginConds_ == CommonFields.DefaultCSOriginCondInfos)
				{
					OriginConds_ = CommonFields.TempCSOriginCondInfos;
					OriginConds_.AddEntriesFrom(_1, _repeated_OriginConds_codec);
					if (OriginConds_.Count != 0)
					{
						CommonFields.TempCSOriginCondInfos = new RepeatedField<CSOriginCondInfo>();
					}
					else
					{
						OriginConds_ = CommonFields.DefaultCSOriginCondInfos;
					}
				}
				else
				{
					OriginConds_.AddEntriesFrom(_1, _repeated_OriginConds_codec);
				}
				break;
			}
		}
	}
}
