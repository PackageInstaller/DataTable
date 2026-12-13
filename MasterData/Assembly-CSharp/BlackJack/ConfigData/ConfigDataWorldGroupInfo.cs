using System;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataWorldGroupInfo : IMessage<ConfigDataWorldGroupInfo>, IMessage, IEquatable<ConfigDataWorldGroupInfo>, IDeepCloneable<ConfigDataWorldGroupInfo>
{
	public List<ConfigDataWorldMapInfo> Worlds = new List<ConfigDataWorldMapInfo>();

	private static readonly MessageParser<ConfigDataWorldGroupInfo> _parser = new MessageParser<ConfigDataWorldGroupInfo>(() => new ConfigDataWorldGroupInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int NameFieldNumber = 3;

	private string Name_ = "";

	public const int DescFieldNumber = 4;

	private string Desc_ = "";

	public const int ProgressFieldNumber = 5;

	private static readonly FieldCodec<IntPair> _repeated_Progress_codec = FieldCodec.ForMessage(42u, IntPair.Parser);

	private RepeatedField<IntPair> Progress_ = CommonFields.DefaultIntPairs;

	public const int BattleEventProgressFieldNumber = 6;

	private static readonly FieldCodec<int> _repeated_BattleEventProgress_codec = FieldCodec.ForInt32(50u);

	private RepeatedField<int> BattleEventProgress_ = CommonFields.DefaultInts;

	public const int TreasureBoxEventProgressFieldNumber = 7;

	private static readonly FieldCodec<int> _repeated_TreasureBoxEventProgress_codec = FieldCodec.ForInt32(58u);

	private RepeatedField<int> TreasureBoxEventProgress_ = CommonFields.DefaultInts;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataWorldGroupInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataWorldGroupInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string Name
	{
		get
		{
			return Name_;
		}
		set
		{
			Name_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string Desc
	{
		get
		{
			return Desc_;
		}
		set
		{
			Desc_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<IntPair> Progress => Progress_;

	[DebuggerNonUserCode]
	public RepeatedField<int> BattleEventProgress => BattleEventProgress_;

	[DebuggerNonUserCode]
	public RepeatedField<int> TreasureBoxEventProgress => TreasureBoxEventProgress_;

	[DebuggerNonUserCode]
	public ConfigDataWorldGroupInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataWorldGroupInfo(ConfigDataWorldGroupInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		Name_ = _1.Name_;
		Desc_ = _1.Desc_;
		Progress_ = _1.Progress_.Clone();
		BattleEventProgress_ = _1.BattleEventProgress_.Clone();
		TreasureBoxEventProgress_ = _1.TreasureBoxEventProgress_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataWorldGroupInfo Clone()
	{
		return new ConfigDataWorldGroupInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataWorldGroupInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataWorldGroupInfo _1)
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
		if (Name != _1.Name)
		{
			return false;
		}
		if (Desc != _1.Desc)
		{
			return false;
		}
		if (!Progress_.Equals(_1.Progress_))
		{
			return false;
		}
		if (!BattleEventProgress_.Equals(_1.BattleEventProgress_))
		{
			return false;
		}
		if (!TreasureBoxEventProgress_.Equals(_1.TreasureBoxEventProgress_))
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
		if (Name.Length != 0)
		{
			num ^= Name.GetHashCode();
		}
		if (Desc.Length != 0)
		{
			num ^= Desc.GetHashCode();
		}
		num ^= Progress_.GetHashCode();
		num ^= BattleEventProgress_.GetHashCode();
		num ^= TreasureBoxEventProgress_.GetHashCode();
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
		if (Name.Length != 0)
		{
			_1.WriteRawTag(26);
			_1.WriteString(Name);
		}
		if (Desc.Length != 0)
		{
			_1.WriteRawTag(34);
			_1.WriteString(Desc);
		}
		Progress_.WriteTo(_1, _repeated_Progress_codec);
		BattleEventProgress_.WriteTo(_1, _repeated_BattleEventProgress_codec);
		TreasureBoxEventProgress_.WriteTo(_1, _repeated_TreasureBoxEventProgress_codec);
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
		if (Name.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Name);
		}
		if (Desc.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Desc);
		}
		num += Progress_.CalculateSize(_repeated_Progress_codec);
		num += BattleEventProgress_.CalculateSize(_repeated_BattleEventProgress_codec);
		num += TreasureBoxEventProgress_.CalculateSize(_repeated_TreasureBoxEventProgress_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataWorldGroupInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.Name.Length != 0)
		{
			Name = _1.Name;
		}
		if (_1.Desc.Length != 0)
		{
			Desc = _1.Desc;
		}
		if (Progress_ == CommonFields.DefaultIntPairs)
		{
			Progress_ = CommonFields.TempIntPairs;
			Progress_.Add(_1.Progress_);
			if (Progress_.Count != 0)
			{
				CommonFields.TempIntPairs = new RepeatedField<IntPair>();
			}
			else
			{
				Progress_ = CommonFields.DefaultIntPairs;
			}
		}
		else
		{
			Progress_.Add(_1.Progress_);
		}
		if (BattleEventProgress_ == CommonFields.DefaultInts)
		{
			BattleEventProgress_ = CommonFields.TempInts;
			BattleEventProgress_.Add(_1.BattleEventProgress_);
			if (BattleEventProgress_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				BattleEventProgress_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			BattleEventProgress_.Add(_1.BattleEventProgress_);
		}
		if (TreasureBoxEventProgress_ == CommonFields.DefaultInts)
		{
			TreasureBoxEventProgress_ = CommonFields.TempInts;
			TreasureBoxEventProgress_.Add(_1.TreasureBoxEventProgress_);
			if (TreasureBoxEventProgress_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				TreasureBoxEventProgress_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			TreasureBoxEventProgress_.Add(_1.TreasureBoxEventProgress_);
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
				Name = string.Intern(_1.ReadString());
				break;
			case 34u:
				Desc = string.Intern(_1.ReadString());
				break;
			case 42u:
				if (Progress_ == CommonFields.DefaultIntPairs)
				{
					Progress_ = CommonFields.TempIntPairs;
					Progress_.AddEntriesFrom(_1, _repeated_Progress_codec);
					if (Progress_.Count != 0)
					{
						CommonFields.TempIntPairs = new RepeatedField<IntPair>();
					}
					else
					{
						Progress_ = CommonFields.DefaultIntPairs;
					}
				}
				else
				{
					Progress_.AddEntriesFrom(_1, _repeated_Progress_codec);
				}
				break;
			case 48u:
			case 50u:
				if (BattleEventProgress_ == CommonFields.DefaultInts)
				{
					BattleEventProgress_ = CommonFields.TempInts;
					BattleEventProgress_.AddEntriesFrom(_1, _repeated_BattleEventProgress_codec);
					if (BattleEventProgress_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						BattleEventProgress_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					BattleEventProgress_.AddEntriesFrom(_1, _repeated_BattleEventProgress_codec);
				}
				break;
			case 56u:
			case 58u:
				if (TreasureBoxEventProgress_ == CommonFields.DefaultInts)
				{
					TreasureBoxEventProgress_ = CommonFields.TempInts;
					TreasureBoxEventProgress_.AddEntriesFrom(_1, _repeated_TreasureBoxEventProgress_codec);
					if (TreasureBoxEventProgress_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						TreasureBoxEventProgress_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					TreasureBoxEventProgress_.AddEntriesFrom(_1, _repeated_TreasureBoxEventProgress_codec);
				}
				break;
			}
		}
	}
}
