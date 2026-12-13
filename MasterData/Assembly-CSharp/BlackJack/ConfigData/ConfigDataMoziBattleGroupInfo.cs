using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataMoziBattleGroupInfo : IMessage<ConfigDataMoziBattleGroupInfo>, IMessage, IEquatable<ConfigDataMoziBattleGroupInfo>, IDeepCloneable<ConfigDataMoziBattleGroupInfo>
{
	private static readonly MessageParser<ConfigDataMoziBattleGroupInfo> _parser = new MessageParser<ConfigDataMoziBattleGroupInfo>(() => new ConfigDataMoziBattleGroupInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int BattleSceneListFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_BattleSceneList_codec = FieldCodec.ForInt32(26u);

	private RepeatedField<int> BattleSceneList_ = CommonFields.DefaultInts;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataMoziBattleGroupInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataMoziBattleGroupInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<int> BattleSceneList => BattleSceneList_;

	[DebuggerNonUserCode]
	public ConfigDataMoziBattleGroupInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataMoziBattleGroupInfo(ConfigDataMoziBattleGroupInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		BattleSceneList_ = _1.BattleSceneList_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataMoziBattleGroupInfo Clone()
	{
		return new ConfigDataMoziBattleGroupInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataMoziBattleGroupInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataMoziBattleGroupInfo _1)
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
		if (!BattleSceneList_.Equals(_1.BattleSceneList_))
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
		num ^= BattleSceneList_.GetHashCode();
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
		BattleSceneList_.WriteTo(_1, _repeated_BattleSceneList_codec);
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
		num += BattleSceneList_.CalculateSize(_repeated_BattleSceneList_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataMoziBattleGroupInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (BattleSceneList_ == CommonFields.DefaultInts)
		{
			BattleSceneList_ = CommonFields.TempInts;
			BattleSceneList_.Add(_1.BattleSceneList_);
			if (BattleSceneList_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				BattleSceneList_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			BattleSceneList_.Add(_1.BattleSceneList_);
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
				if (BattleSceneList_ == CommonFields.DefaultInts)
				{
					BattleSceneList_ = CommonFields.TempInts;
					BattleSceneList_.AddEntriesFrom(_1, _repeated_BattleSceneList_codec);
					if (BattleSceneList_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						BattleSceneList_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					BattleSceneList_.AddEntriesFrom(_1, _repeated_BattleSceneList_codec);
				}
				break;
			}
		}
	}
}
