using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataGuildBattleActorFetterInfo : IMessage<ConfigDataGuildBattleActorFetterInfo>, IMessage, IEquatable<ConfigDataGuildBattleActorFetterInfo>, IDeepCloneable<ConfigDataGuildBattleActorFetterInfo>
{
	private static readonly MessageParser<ConfigDataGuildBattleActorFetterInfo> _parser = new MessageParser<ConfigDataGuildBattleActorFetterInfo>(() => new ConfigDataGuildBattleActorFetterInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int FetterAttrListFieldNumber = 3;

	private static readonly FieldCodec<GuildBattleFetterAttrType> _repeated_FetterAttrList_codec = FieldCodec.ForEnum(26u, (GuildBattleFetterAttrType p1) => (int)p1, (int p1) => (GuildBattleFetterAttrType)p1);

	private RepeatedField<GuildBattleFetterAttrType> FetterAttrList_ = CommonFields.DefaultGuildBattleFetterAttrTypes;

	public const int IsShowFieldNumber = 4;

	private bool IsShow_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataGuildBattleActorFetterInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataGuildBattleActorFetterInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<GuildBattleFetterAttrType> FetterAttrList => FetterAttrList_;

	[DebuggerNonUserCode]
	public bool IsShow
	{
		get
		{
			return IsShow_;
		}
		set
		{
			IsShow_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataGuildBattleActorFetterInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataGuildBattleActorFetterInfo(ConfigDataGuildBattleActorFetterInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		FetterAttrList_ = p1.FetterAttrList_.Clone();
		IsShow_ = p1.IsShow_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataGuildBattleActorFetterInfo Clone()
	{
		return new ConfigDataGuildBattleActorFetterInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataGuildBattleActorFetterInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataGuildBattleActorFetterInfo p1)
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
		if (!FetterAttrList_.Equals(p1.FetterAttrList_))
		{
			return false;
		}
		if (IsShow != p1.IsShow)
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
		num ^= FetterAttrList_.GetHashCode();
		if (IsShow)
		{
			num ^= IsShow.GetHashCode();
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
		FetterAttrList_.WriteTo(p1, _repeated_FetterAttrList_codec);
		if (IsShow)
		{
			p1.WriteRawTag(32);
			p1.WriteBool(IsShow);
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
		num += FetterAttrList_.CalculateSize(_repeated_FetterAttrList_codec);
		if (IsShow)
		{
			num += 2;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataGuildBattleActorFetterInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (FetterAttrList_ == CommonFields.DefaultGuildBattleFetterAttrTypes)
		{
			FetterAttrList_ = CommonFields.TempGuildBattleFetterAttrTypes;
			FetterAttrList_.Add(p1.FetterAttrList_);
			if (FetterAttrList_.Count != 0)
			{
				CommonFields.TempGuildBattleFetterAttrTypes = new RepeatedField<GuildBattleFetterAttrType>();
			}
			else
			{
				FetterAttrList_ = CommonFields.DefaultGuildBattleFetterAttrTypes;
			}
		}
		else
		{
			FetterAttrList_.Add(p1.FetterAttrList_);
		}
		if (p1.IsShow)
		{
			IsShow = p1.IsShow;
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
				if (FetterAttrList_ == CommonFields.DefaultGuildBattleFetterAttrTypes)
				{
					FetterAttrList_ = CommonFields.TempGuildBattleFetterAttrTypes;
					FetterAttrList_.AddEntriesFrom(p1, _repeated_FetterAttrList_codec);
					if (FetterAttrList_.Count != 0)
					{
						CommonFields.TempGuildBattleFetterAttrTypes = new RepeatedField<GuildBattleFetterAttrType>();
					}
					else
					{
						FetterAttrList_ = CommonFields.DefaultGuildBattleFetterAttrTypes;
					}
				}
				else
				{
					FetterAttrList_.AddEntriesFrom(p1, _repeated_FetterAttrList_codec);
				}
				break;
			case 32u:
				IsShow = p1.ReadBool();
				break;
			}
		}
	}
}
