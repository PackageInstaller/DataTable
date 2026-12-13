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

	private static readonly FieldCodec<GuildBattleFetterAttrType> _repeated_FetterAttrList_codec = FieldCodec.ForEnum(26u, (GuildBattleFetterAttrType result) => (int)result, (int result) => (GuildBattleFetterAttrType)result);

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
	public ConfigDataGuildBattleActorFetterInfo(ConfigDataGuildBattleActorFetterInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		FetterAttrList_ = _1.FetterAttrList_.Clone();
		IsShow_ = _1.IsShow_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataGuildBattleActorFetterInfo Clone()
	{
		return new ConfigDataGuildBattleActorFetterInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataGuildBattleActorFetterInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataGuildBattleActorFetterInfo _1)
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
		if (!FetterAttrList_.Equals(_1.FetterAttrList_))
		{
			return false;
		}
		if (IsShow != _1.IsShow)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		FetterAttrList_.WriteTo(_1, _repeated_FetterAttrList_codec);
		if (IsShow)
		{
			_1.WriteRawTag(32);
			_1.WriteBool(IsShow);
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
	public void MergeFrom(ConfigDataGuildBattleActorFetterInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (FetterAttrList_ == CommonFields.DefaultGuildBattleFetterAttrTypes)
		{
			FetterAttrList_ = CommonFields.TempGuildBattleFetterAttrTypes;
			FetterAttrList_.Add(_1.FetterAttrList_);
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
			FetterAttrList_.Add(_1.FetterAttrList_);
		}
		if (_1.IsShow)
		{
			IsShow = _1.IsShow;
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
				if (FetterAttrList_ == CommonFields.DefaultGuildBattleFetterAttrTypes)
				{
					FetterAttrList_ = CommonFields.TempGuildBattleFetterAttrTypes;
					FetterAttrList_.AddEntriesFrom(_1, _repeated_FetterAttrList_codec);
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
					FetterAttrList_.AddEntriesFrom(_1, _repeated_FetterAttrList_codec);
				}
				break;
			case 32u:
				IsShow = _1.ReadBool();
				break;
			}
		}
	}
}
