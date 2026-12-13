using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataTearlessGateMonsterGroupInfo : IMessage<ConfigDataTearlessGateMonsterGroupInfo>, IMessage, IEquatable<ConfigDataTearlessGateMonsterGroupInfo>, IDeepCloneable<ConfigDataTearlessGateMonsterGroupInfo>
{
	private static readonly MessageParser<ConfigDataTearlessGateMonsterGroupInfo> _parser = new MessageParser<ConfigDataTearlessGateMonsterGroupInfo>(() => new ConfigDataTearlessGateMonsterGroupInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int BattleEventsFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_BattleEvents_codec = FieldCodec.ForInt32(26u);

	private RepeatedField<int> BattleEvents_ = CommonFields.DefaultInts;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataTearlessGateMonsterGroupInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataTearlessGateMonsterGroupInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<int> BattleEvents => BattleEvents_;

	[DebuggerNonUserCode]
	public ConfigDataTearlessGateMonsterGroupInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataTearlessGateMonsterGroupInfo(ConfigDataTearlessGateMonsterGroupInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		BattleEvents_ = _1.BattleEvents_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataTearlessGateMonsterGroupInfo Clone()
	{
		return new ConfigDataTearlessGateMonsterGroupInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataTearlessGateMonsterGroupInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataTearlessGateMonsterGroupInfo _1)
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
		if (!BattleEvents_.Equals(_1.BattleEvents_))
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
		num ^= BattleEvents_.GetHashCode();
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
		BattleEvents_.WriteTo(_1, _repeated_BattleEvents_codec);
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
		num += BattleEvents_.CalculateSize(_repeated_BattleEvents_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataTearlessGateMonsterGroupInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (BattleEvents_ == CommonFields.DefaultInts)
		{
			BattleEvents_ = CommonFields.TempInts;
			BattleEvents_.Add(_1.BattleEvents_);
			if (BattleEvents_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				BattleEvents_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			BattleEvents_.Add(_1.BattleEvents_);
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
				if (BattleEvents_ == CommonFields.DefaultInts)
				{
					BattleEvents_ = CommonFields.TempInts;
					BattleEvents_.AddEntriesFrom(_1, _repeated_BattleEvents_codec);
					if (BattleEvents_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						BattleEvents_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					BattleEvents_.AddEntriesFrom(_1, _repeated_BattleEvents_codec);
				}
				break;
			}
		}
	}
}
