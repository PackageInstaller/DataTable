using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataAbysslChallengeFormationSetInfo : IMessage<ConfigDataAbysslChallengeFormationSetInfo>, IMessage, IEquatable<ConfigDataAbysslChallengeFormationSetInfo>, IDeepCloneable<ConfigDataAbysslChallengeFormationSetInfo>
{
	private static readonly MessageParser<ConfigDataAbysslChallengeFormationSetInfo> _parser = new MessageParser<ConfigDataAbysslChallengeFormationSetInfo>(() => new ConfigDataAbysslChallengeFormationSetInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int FirstHalfSignsFieldNumber = 3;

	private static readonly FieldCodec<ActorSign> _repeated_FirstHalfSigns_codec = FieldCodec.ForEnum(26u, (ActorSign result) => (int)result, (int result) => (ActorSign)result);

	private RepeatedField<ActorSign> FirstHalfSigns_ = CommonFields.DefaultActorSigns;

	public const int SecondHalfFormationMaxFieldNumber = 4;

	private int SecondHalfFormationMax_;

	public const int SecondHalfPosFieldNumber = 5;

	private static readonly FieldCodec<SHalfPosInfo> _repeated_SecondHalfPos_codec = FieldCodec.ForMessage(42u, SHalfPosInfo.Parser);

	private RepeatedField<SHalfPosInfo> SecondHalfPos_ = CommonFields.DefaultSHalfPosInfos;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataAbysslChallengeFormationSetInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataAbysslChallengeFormationSetInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<ActorSign> FirstHalfSigns => FirstHalfSigns_;

	[DebuggerNonUserCode]
	public int SecondHalfFormationMax
	{
		get
		{
			return SecondHalfFormationMax_;
		}
		set
		{
			SecondHalfFormationMax_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<SHalfPosInfo> SecondHalfPos => SecondHalfPos_;

	[DebuggerNonUserCode]
	public ConfigDataAbysslChallengeFormationSetInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataAbysslChallengeFormationSetInfo(ConfigDataAbysslChallengeFormationSetInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		FirstHalfSigns_ = _1.FirstHalfSigns_.Clone();
		SecondHalfFormationMax_ = _1.SecondHalfFormationMax_;
		SecondHalfPos_ = _1.SecondHalfPos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataAbysslChallengeFormationSetInfo Clone()
	{
		return new ConfigDataAbysslChallengeFormationSetInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataAbysslChallengeFormationSetInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataAbysslChallengeFormationSetInfo _1)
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
		if (!FirstHalfSigns_.Equals(_1.FirstHalfSigns_))
		{
			return false;
		}
		if (SecondHalfFormationMax != _1.SecondHalfFormationMax)
		{
			return false;
		}
		if (!SecondHalfPos_.Equals(_1.SecondHalfPos_))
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
		num ^= FirstHalfSigns_.GetHashCode();
		if (SecondHalfFormationMax != 0)
		{
			num ^= SecondHalfFormationMax.GetHashCode();
		}
		num ^= SecondHalfPos_.GetHashCode();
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
		FirstHalfSigns_.WriteTo(_1, _repeated_FirstHalfSigns_codec);
		if (SecondHalfFormationMax != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(SecondHalfFormationMax);
		}
		SecondHalfPos_.WriteTo(_1, _repeated_SecondHalfPos_codec);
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
		num += FirstHalfSigns_.CalculateSize(_repeated_FirstHalfSigns_codec);
		if (SecondHalfFormationMax != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SecondHalfFormationMax);
		}
		num += SecondHalfPos_.CalculateSize(_repeated_SecondHalfPos_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataAbysslChallengeFormationSetInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (FirstHalfSigns_ == CommonFields.DefaultActorSigns)
		{
			FirstHalfSigns_ = CommonFields.TempActorSigns;
			FirstHalfSigns_.Add(_1.FirstHalfSigns_);
			if (FirstHalfSigns_.Count != 0)
			{
				CommonFields.TempActorSigns = new RepeatedField<ActorSign>();
			}
			else
			{
				FirstHalfSigns_ = CommonFields.DefaultActorSigns;
			}
		}
		else
		{
			FirstHalfSigns_.Add(_1.FirstHalfSigns_);
		}
		if (_1.SecondHalfFormationMax != 0)
		{
			SecondHalfFormationMax = _1.SecondHalfFormationMax;
		}
		if (SecondHalfPos_ == CommonFields.DefaultSHalfPosInfos)
		{
			SecondHalfPos_ = CommonFields.TempSHalfPosInfos;
			SecondHalfPos_.Add(_1.SecondHalfPos_);
			if (SecondHalfPos_.Count != 0)
			{
				CommonFields.TempSHalfPosInfos = new RepeatedField<SHalfPosInfo>();
			}
			else
			{
				SecondHalfPos_ = CommonFields.DefaultSHalfPosInfos;
			}
		}
		else
		{
			SecondHalfPos_.Add(_1.SecondHalfPos_);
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
				if (FirstHalfSigns_ == CommonFields.DefaultActorSigns)
				{
					FirstHalfSigns_ = CommonFields.TempActorSigns;
					FirstHalfSigns_.AddEntriesFrom(_1, _repeated_FirstHalfSigns_codec);
					if (FirstHalfSigns_.Count != 0)
					{
						CommonFields.TempActorSigns = new RepeatedField<ActorSign>();
					}
					else
					{
						FirstHalfSigns_ = CommonFields.DefaultActorSigns;
					}
				}
				else
				{
					FirstHalfSigns_.AddEntriesFrom(_1, _repeated_FirstHalfSigns_codec);
				}
				break;
			case 32u:
				SecondHalfFormationMax = _1.ReadInt32();
				break;
			case 42u:
				if (SecondHalfPos_ == CommonFields.DefaultSHalfPosInfos)
				{
					SecondHalfPos_ = CommonFields.TempSHalfPosInfos;
					SecondHalfPos_.AddEntriesFrom(_1, _repeated_SecondHalfPos_codec);
					if (SecondHalfPos_.Count != 0)
					{
						CommonFields.TempSHalfPosInfos = new RepeatedField<SHalfPosInfo>();
					}
					else
					{
						SecondHalfPos_ = CommonFields.DefaultSHalfPosInfos;
					}
				}
				else
				{
					SecondHalfPos_.AddEntriesFrom(_1, _repeated_SecondHalfPos_codec);
				}
				break;
			}
		}
	}
}
