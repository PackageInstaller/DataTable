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

	public string Word => ConfigDataUtils._0024Shb(WordStrKey);

	[DebuggerNonUserCode]
	public ConfigDataHotSpringRoleInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataHotSpringRoleInfo(ConfigDataHotSpringRoleInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		ConflictId_ = p1.ConflictId_;
		FeelingRewards_ = p1.FeelingRewards_.Clone();
		RoleShowInfoID_ = p1.RoleShowInfoID_;
		WordStrKey_ = p1.WordStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataHotSpringRoleInfo Clone()
	{
		return new ConfigDataHotSpringRoleInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataHotSpringRoleInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataHotSpringRoleInfo p1)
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
		if (ConflictId != p1.ConflictId)
		{
			return false;
		}
		if (!FeelingRewards_.Equals(p1.FeelingRewards_))
		{
			return false;
		}
		if (RoleShowInfoID != p1.RoleShowInfoID)
		{
			return false;
		}
		if (WordStrKey != p1.WordStrKey)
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		if (ConflictId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(ConflictId);
		}
		FeelingRewards_.WriteTo(p1, _repeated_FeelingRewards_codec);
		if (RoleShowInfoID != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(RoleShowInfoID);
		}
		if (WordStrKey.Length != 0)
		{
			p1.WriteRawTag(50);
			p1.WriteString(WordStrKey);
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
	public void MergeFrom(ConfigDataHotSpringRoleInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.ConflictId != 0)
		{
			ConflictId = p1.ConflictId;
		}
		if (FeelingRewards_ == CommonFields.DefaultIntPairs)
		{
			FeelingRewards_ = CommonFields.TempIntPairs;
			FeelingRewards_.Add(p1.FeelingRewards_);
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
			FeelingRewards_.Add(p1.FeelingRewards_);
		}
		if (p1.RoleShowInfoID != 0)
		{
			RoleShowInfoID = p1.RoleShowInfoID;
		}
		if (p1.WordStrKey.Length != 0)
		{
			WordStrKey = p1.WordStrKey;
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
				ConflictId = p1.ReadInt32();
				break;
			case 34u:
				if (FeelingRewards_ == CommonFields.DefaultIntPairs)
				{
					FeelingRewards_ = CommonFields.TempIntPairs;
					FeelingRewards_.AddEntriesFrom(p1, _repeated_FeelingRewards_codec);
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
					FeelingRewards_.AddEntriesFrom(p1, _repeated_FeelingRewards_codec);
				}
				break;
			case 40u:
				RoleShowInfoID = p1.ReadInt32();
				break;
			case 50u:
				WordStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
