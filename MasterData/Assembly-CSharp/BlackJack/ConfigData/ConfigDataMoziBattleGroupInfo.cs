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
	public ConfigDataMoziBattleGroupInfo(ConfigDataMoziBattleGroupInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		BattleSceneList_ = p1.BattleSceneList_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataMoziBattleGroupInfo Clone()
	{
		return new ConfigDataMoziBattleGroupInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataMoziBattleGroupInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataMoziBattleGroupInfo p1)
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
		if (!BattleSceneList_.Equals(p1.BattleSceneList_))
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		BattleSceneList_.WriteTo(p1, _repeated_BattleSceneList_codec);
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
		num += BattleSceneList_.CalculateSize(_repeated_BattleSceneList_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataMoziBattleGroupInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (BattleSceneList_ == CommonFields.DefaultInts)
		{
			BattleSceneList_ = CommonFields.TempInts;
			BattleSceneList_.Add(p1.BattleSceneList_);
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
			BattleSceneList_.Add(p1.BattleSceneList_);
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
			case 26u:
				if (BattleSceneList_ == CommonFields.DefaultInts)
				{
					BattleSceneList_ = CommonFields.TempInts;
					BattleSceneList_.AddEntriesFrom(p1, _repeated_BattleSceneList_codec);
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
					BattleSceneList_.AddEntriesFrom(p1, _repeated_BattleSceneList_codec);
				}
				break;
			}
		}
	}
}
