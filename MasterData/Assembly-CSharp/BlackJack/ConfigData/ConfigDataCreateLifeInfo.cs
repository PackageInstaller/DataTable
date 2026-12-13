using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataCreateLifeInfo : IMessage<ConfigDataCreateLifeInfo>, IMessage, IEquatable<ConfigDataCreateLifeInfo>, IDeepCloneable<ConfigDataCreateLifeInfo>
{
	private static readonly MessageParser<ConfigDataCreateLifeInfo> _parser = new MessageParser<ConfigDataCreateLifeInfo>(() => new ConfigDataCreateLifeInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int LevelListFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_LevelList_codec = FieldCodec.ForInt32(26u);

	private RepeatedField<int> LevelList_ = CommonFields.DefaultInts;

	public const int StartTimeListFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_StartTimeList_codec = FieldCodec.ForInt32(34u);

	private RepeatedField<int> StartTimeList_ = CommonFields.DefaultInts;

	public const int SuperioritySignActorsFieldNumber = 5;

	private static readonly FieldCodec<ActorSign> _repeated_SuperioritySignActors_codec = FieldCodec.ForEnum(42u, (ActorSign result) => (int)result, (int result) => (ActorSign)result);

	private RepeatedField<ActorSign> SuperioritySignActors_ = CommonFields.DefaultActorSigns;

	public const int SpineCharIdFieldNumber = 6;

	private int SpineCharId_;

	public const int FxFieldNumber = 7;

	private string Fx_ = "";

	public const int SoulGroupFieldNumber = 8;

	private static readonly FieldCodec<int> _repeated_SoulGroup_codec = FieldCodec.ForInt32(66u);

	private RepeatedField<int> SoulGroup_ = CommonFields.DefaultInts;

	public const int NameStrKeyFieldNumber = 9;

	private string NameStrKey_ = "";

	public const int DescStrKeyFieldNumber = 10;

	private string DescStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataCreateLifeInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataCreateLifeInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<int> LevelList => LevelList_;

	[DebuggerNonUserCode]
	public RepeatedField<int> StartTimeList => StartTimeList_;

	[DebuggerNonUserCode]
	public RepeatedField<ActorSign> SuperioritySignActors => SuperioritySignActors_;

	[DebuggerNonUserCode]
	public int SpineCharId
	{
		get
		{
			return SpineCharId_;
		}
		set
		{
			SpineCharId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string Fx
	{
		get
		{
			return Fx_;
		}
		set
		{
			Fx_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> SoulGroup => SoulGroup_;

	[DebuggerNonUserCode]
	public string NameStrKey
	{
		get
		{
			return NameStrKey_;
		}
		set
		{
			NameStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string Name => ConfigDataUtils._0024MGb(NameStrKey);

	[DebuggerNonUserCode]
	public string DescStrKey
	{
		get
		{
			return DescStrKey_;
		}
		set
		{
			DescStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string Desc => ConfigDataUtils._0024MGb(DescStrKey);

	[DebuggerNonUserCode]
	public ConfigDataCreateLifeInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataCreateLifeInfo(ConfigDataCreateLifeInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		LevelList_ = _1.LevelList_.Clone();
		StartTimeList_ = _1.StartTimeList_.Clone();
		SuperioritySignActors_ = _1.SuperioritySignActors_.Clone();
		SpineCharId_ = _1.SpineCharId_;
		Fx_ = _1.Fx_;
		SoulGroup_ = _1.SoulGroup_.Clone();
		NameStrKey_ = _1.NameStrKey_;
		DescStrKey_ = _1.DescStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataCreateLifeInfo Clone()
	{
		return new ConfigDataCreateLifeInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataCreateLifeInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataCreateLifeInfo _1)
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
		if (!LevelList_.Equals(_1.LevelList_))
		{
			return false;
		}
		if (!StartTimeList_.Equals(_1.StartTimeList_))
		{
			return false;
		}
		if (!SuperioritySignActors_.Equals(_1.SuperioritySignActors_))
		{
			return false;
		}
		if (SpineCharId != _1.SpineCharId)
		{
			return false;
		}
		if (Fx != _1.Fx)
		{
			return false;
		}
		if (!SoulGroup_.Equals(_1.SoulGroup_))
		{
			return false;
		}
		if (NameStrKey != _1.NameStrKey)
		{
			return false;
		}
		if (DescStrKey != _1.DescStrKey)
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
		num ^= LevelList_.GetHashCode();
		num ^= StartTimeList_.GetHashCode();
		num ^= SuperioritySignActors_.GetHashCode();
		if (SpineCharId != 0)
		{
			num ^= SpineCharId.GetHashCode();
		}
		if (Fx.Length != 0)
		{
			num ^= Fx.GetHashCode();
		}
		num ^= SoulGroup_.GetHashCode();
		if (NameStrKey.Length != 0)
		{
			num ^= NameStrKey.GetHashCode();
		}
		if (DescStrKey.Length != 0)
		{
			num ^= DescStrKey.GetHashCode();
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
		LevelList_.WriteTo(_1, _repeated_LevelList_codec);
		StartTimeList_.WriteTo(_1, _repeated_StartTimeList_codec);
		SuperioritySignActors_.WriteTo(_1, _repeated_SuperioritySignActors_codec);
		if (SpineCharId != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(SpineCharId);
		}
		if (Fx.Length != 0)
		{
			_1.WriteRawTag(58);
			_1.WriteString(Fx);
		}
		SoulGroup_.WriteTo(_1, _repeated_SoulGroup_codec);
		if (NameStrKey.Length != 0)
		{
			_1.WriteRawTag(74);
			_1.WriteString(NameStrKey);
		}
		if (DescStrKey.Length != 0)
		{
			_1.WriteRawTag(82);
			_1.WriteString(DescStrKey);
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
		num += LevelList_.CalculateSize(_repeated_LevelList_codec);
		num += StartTimeList_.CalculateSize(_repeated_StartTimeList_codec);
		num += SuperioritySignActors_.CalculateSize(_repeated_SuperioritySignActors_codec);
		if (SpineCharId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SpineCharId);
		}
		if (Fx.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Fx);
		}
		num += SoulGroup_.CalculateSize(_repeated_SoulGroup_codec);
		if (NameStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NameStrKey);
		}
		if (DescStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DescStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataCreateLifeInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (LevelList_ == CommonFields.DefaultInts)
		{
			LevelList_ = CommonFields.TempInts;
			LevelList_.Add(_1.LevelList_);
			if (LevelList_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				LevelList_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			LevelList_.Add(_1.LevelList_);
		}
		if (StartTimeList_ == CommonFields.DefaultInts)
		{
			StartTimeList_ = CommonFields.TempInts;
			StartTimeList_.Add(_1.StartTimeList_);
			if (StartTimeList_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				StartTimeList_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			StartTimeList_.Add(_1.StartTimeList_);
		}
		if (SuperioritySignActors_ == CommonFields.DefaultActorSigns)
		{
			SuperioritySignActors_ = CommonFields.TempActorSigns;
			SuperioritySignActors_.Add(_1.SuperioritySignActors_);
			if (SuperioritySignActors_.Count != 0)
			{
				CommonFields.TempActorSigns = new RepeatedField<ActorSign>();
			}
			else
			{
				SuperioritySignActors_ = CommonFields.DefaultActorSigns;
			}
		}
		else
		{
			SuperioritySignActors_.Add(_1.SuperioritySignActors_);
		}
		if (_1.SpineCharId != 0)
		{
			SpineCharId = _1.SpineCharId;
		}
		if (_1.Fx.Length != 0)
		{
			Fx = _1.Fx;
		}
		if (SoulGroup_ == CommonFields.DefaultInts)
		{
			SoulGroup_ = CommonFields.TempInts;
			SoulGroup_.Add(_1.SoulGroup_);
			if (SoulGroup_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				SoulGroup_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			SoulGroup_.Add(_1.SoulGroup_);
		}
		if (_1.NameStrKey.Length != 0)
		{
			NameStrKey = _1.NameStrKey;
		}
		if (_1.DescStrKey.Length != 0)
		{
			DescStrKey = _1.DescStrKey;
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
				if (LevelList_ == CommonFields.DefaultInts)
				{
					LevelList_ = CommonFields.TempInts;
					LevelList_.AddEntriesFrom(_1, _repeated_LevelList_codec);
					if (LevelList_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						LevelList_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					LevelList_.AddEntriesFrom(_1, _repeated_LevelList_codec);
				}
				break;
			case 32u:
			case 34u:
				if (StartTimeList_ == CommonFields.DefaultInts)
				{
					StartTimeList_ = CommonFields.TempInts;
					StartTimeList_.AddEntriesFrom(_1, _repeated_StartTimeList_codec);
					if (StartTimeList_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						StartTimeList_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					StartTimeList_.AddEntriesFrom(_1, _repeated_StartTimeList_codec);
				}
				break;
			case 40u:
			case 42u:
				if (SuperioritySignActors_ == CommonFields.DefaultActorSigns)
				{
					SuperioritySignActors_ = CommonFields.TempActorSigns;
					SuperioritySignActors_.AddEntriesFrom(_1, _repeated_SuperioritySignActors_codec);
					if (SuperioritySignActors_.Count != 0)
					{
						CommonFields.TempActorSigns = new RepeatedField<ActorSign>();
					}
					else
					{
						SuperioritySignActors_ = CommonFields.DefaultActorSigns;
					}
				}
				else
				{
					SuperioritySignActors_.AddEntriesFrom(_1, _repeated_SuperioritySignActors_codec);
				}
				break;
			case 48u:
				SpineCharId = _1.ReadInt32();
				break;
			case 58u:
				Fx = string.Intern(_1.ReadString());
				break;
			case 64u:
			case 66u:
				if (SoulGroup_ == CommonFields.DefaultInts)
				{
					SoulGroup_ = CommonFields.TempInts;
					SoulGroup_.AddEntriesFrom(_1, _repeated_SoulGroup_codec);
					if (SoulGroup_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						SoulGroup_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					SoulGroup_.AddEntriesFrom(_1, _repeated_SoulGroup_codec);
				}
				break;
			case 74u:
				NameStrKey = string.Intern(_1.ReadString());
				break;
			case 82u:
				DescStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
