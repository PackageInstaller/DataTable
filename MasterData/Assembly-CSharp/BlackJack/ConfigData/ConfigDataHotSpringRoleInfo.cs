using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataHotSpringRoleInfo : IMessage<ConfigDataHotSpringRoleInfo>, IMessage, IEquatable<ConfigDataHotSpringRoleInfo>, IDeepCloneable<ConfigDataHotSpringRoleInfo>
{
	private static readonly MessageParser<ConfigDataHotSpringRoleInfo> _parser = new MessageParser<ConfigDataHotSpringRoleInfo>(() => new ConfigDataHotSpringRoleInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int ConflictIdFieldNumber = 3;

	private int ConflictId_;

	public const int FeelingRewardsFieldNumber = 4;

	private static readonly FieldCodec<IntPair> _repeated_FeelingRewards_codec = FieldCodec.ForMessage(34u, IntPair.Parser);

	private RepeatedField<IntPair> FeelingRewards_ = CommonFields.DefaultIntPairs;

	public const int RoleShowInfoIDFieldNumber = 5;

	private int RoleShowInfoID_;

	public const int WordStrKeyFieldNumber = 6;

	private string WordStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataHotSpringRoleInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataHotSpringRoleInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int ConflictId
	{
		get
		{
			return ConflictId_;
		}
		set
		{
			ConflictId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<IntPair> FeelingRewards => FeelingRewards_;

	[DebuggerNonUserCode]
	public int RoleShowInfoID
	{
		get
		{
			return RoleShowInfoID_;
		}
		set
		{
			RoleShowInfoID_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string WordStrKey
	{
		get
		{
			return WordStrKey_;
		}
		set
		{
			WordStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string Word => ConfigDataUtils._0024MGb(WordStrKey);

	[DebuggerNonUserCode]
	public ConfigDataHotSpringRoleInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataHotSpringRoleInfo(ConfigDataHotSpringRoleInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		ConflictId_ = _1.ConflictId_;
		FeelingRewards_ = _1.FeelingRewards_.Clone();
		RoleShowInfoID_ = _1.RoleShowInfoID_;
		WordStrKey_ = _1.WordStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataHotSpringRoleInfo Clone()
	{
		return new ConfigDataHotSpringRoleInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataHotSpringRoleInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataHotSpringRoleInfo _1)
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
		if (ConflictId != _1.ConflictId)
		{
			return false;
		}
		if (!FeelingRewards_.Equals(_1.FeelingRewards_))
		{
			return false;
		}
		if (RoleShowInfoID != _1.RoleShowInfoID)
		{
			return false;
		}
		if (WordStrKey != _1.WordStrKey)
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
		if (ConflictId != 0)
		{
			num ^= ConflictId.GetHashCode();
		}
		num ^= FeelingRewards_.GetHashCode();
		if (RoleShowInfoID != 0)
		{
			num ^= RoleShowInfoID.GetHashCode();
		}
		if (WordStrKey.Length != 0)
		{
			num ^= WordStrKey.GetHashCode();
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
		if (ConflictId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(ConflictId);
		}
		FeelingRewards_.WriteTo(_1, _repeated_FeelingRewards_codec);
		if (RoleShowInfoID != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(RoleShowInfoID);
		}
		if (WordStrKey.Length != 0)
		{
			_1.WriteRawTag(50);
			_1.WriteString(WordStrKey);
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
		if (ConflictId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ConflictId);
		}
		num += FeelingRewards_.CalculateSize(_repeated_FeelingRewards_codec);
		if (RoleShowInfoID != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RoleShowInfoID);
		}
		if (WordStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(WordStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataHotSpringRoleInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.ConflictId != 0)
		{
			ConflictId = _1.ConflictId;
		}
		if (FeelingRewards_ == CommonFields.DefaultIntPairs)
		{
			FeelingRewards_ = CommonFields.TempIntPairs;
			FeelingRewards_.Add(_1.FeelingRewards_);
			if (FeelingRewards_.Count != 0)
			{
				CommonFields.TempIntPairs = new RepeatedField<IntPair>();
			}
			else
			{
				FeelingRewards_ = CommonFields.DefaultIntPairs;
			}
		}
		else
		{
			FeelingRewards_.Add(_1.FeelingRewards_);
		}
		if (_1.RoleShowInfoID != 0)
		{
			RoleShowInfoID = _1.RoleShowInfoID;
		}
		if (_1.WordStrKey.Length != 0)
		{
			WordStrKey = _1.WordStrKey;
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
				ConflictId = _1.ReadInt32();
				break;
			case 34u:
				if (FeelingRewards_ == CommonFields.DefaultIntPairs)
				{
					FeelingRewards_ = CommonFields.TempIntPairs;
					FeelingRewards_.AddEntriesFrom(_1, _repeated_FeelingRewards_codec);
					if (FeelingRewards_.Count != 0)
					{
						CommonFields.TempIntPairs = new RepeatedField<IntPair>();
					}
					else
					{
						FeelingRewards_ = CommonFields.DefaultIntPairs;
					}
				}
				else
				{
					FeelingRewards_.AddEntriesFrom(_1, _repeated_FeelingRewards_codec);
				}
				break;
			case 40u:
				RoleShowInfoID = _1.ReadInt32();
				break;
			case 50u:
				WordStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
