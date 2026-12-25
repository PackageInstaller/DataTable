using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataGuildBossGroupInfo : IMessage<ConfigDataGuildBossGroupInfo>, IMessage, IEquatable<ConfigDataGuildBossGroupInfo>, IDeepCloneable<ConfigDataGuildBossGroupInfo>
{
	private static readonly MessageParser<ConfigDataGuildBossGroupInfo> _parser = new MessageParser<ConfigDataGuildBossGroupInfo>(() => new ConfigDataGuildBossGroupInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int LevelFieldNumber = 3;

	private int Level_;

	public const int BossListFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_BossList_codec = FieldCodec.ForInt32(34u);

	private RepeatedField<int> BossList_ = CommonFields.DefaultInts;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataGuildBossGroupInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataGuildBossGroupInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int Level
	{
		get
		{
			return Level_;
		}
		set
		{
			Level_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> BossList => BossList_;

	[DebuggerNonUserCode]
	public ConfigDataGuildBossGroupInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataGuildBossGroupInfo(ConfigDataGuildBossGroupInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		Level_ = p1.Level_;
		BossList_ = p1.BossList_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataGuildBossGroupInfo Clone()
	{
		return new ConfigDataGuildBossGroupInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataGuildBossGroupInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataGuildBossGroupInfo p1)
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
		if (Level != p1.Level)
		{
			return false;
		}
		if (!BossList_.Equals(p1.BossList_))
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
		if (Level != 0)
		{
			num ^= Level.GetHashCode();
		}
		num ^= BossList_.GetHashCode();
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
		if (Level != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(Level);
		}
		BossList_.WriteTo(p1, _repeated_BossList_codec);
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
		if (Level != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Level);
		}
		num += BossList_.CalculateSize(_repeated_BossList_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataGuildBossGroupInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.Level != 0)
		{
			Level = p1.Level;
		}
		if (BossList_ == CommonFields.DefaultInts)
		{
			BossList_ = CommonFields.TempInts;
			BossList_.Add(p1.BossList_);
			if (BossList_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				BossList_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			BossList_.Add(p1.BossList_);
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
				Level = p1.ReadInt32();
				break;
			case 32u:
			case 34u:
				if (BossList_ == CommonFields.DefaultInts)
				{
					BossList_ = CommonFields.TempInts;
					BossList_.AddEntriesFrom(p1, _repeated_BossList_codec);
					if (BossList_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						BossList_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					BossList_.AddEntriesFrom(p1, _repeated_BossList_codec);
				}
				break;
			}
		}
	}
}
