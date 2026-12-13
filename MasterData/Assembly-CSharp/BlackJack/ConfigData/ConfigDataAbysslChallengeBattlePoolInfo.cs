using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataAbysslChallengeBattlePoolInfo : IMessage<ConfigDataAbysslChallengeBattlePoolInfo>, IMessage, IEquatable<ConfigDataAbysslChallengeBattlePoolInfo>, IDeepCloneable<ConfigDataAbysslChallengeBattlePoolInfo>
{
	private static readonly MessageParser<ConfigDataAbysslChallengeBattlePoolInfo> _parser = new MessageParser<ConfigDataAbysslChallengeBattlePoolInfo>(() => new ConfigDataAbysslChallengeBattlePoolInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int GroupIdFieldNumber = 3;

	private int GroupId_;

	public const int BattleSceneIdFieldNumber = 4;

	private int BattleSceneId_;

	public const int BattleAchIdsFieldNumber = 5;

	private static readonly FieldCodec<int> _repeated_BattleAchIds_codec = FieldCodec.ForInt32(42u);

	private RepeatedField<int> BattleAchIds_ = CommonFields.DefaultInts;

	public const int NewHardAchIdsFieldNumber = 6;

	private static readonly FieldCodec<int> _repeated_NewHardAchIds_codec = FieldCodec.ForInt32(50u);

	private RepeatedField<int> NewHardAchIds_ = CommonFields.DefaultInts;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataAbysslChallengeBattlePoolInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataAbysslChallengeBattlePoolInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int GroupId
	{
		get
		{
			return GroupId_;
		}
		set
		{
			GroupId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int BattleSceneId
	{
		get
		{
			return BattleSceneId_;
		}
		set
		{
			BattleSceneId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> BattleAchIds => BattleAchIds_;

	[DebuggerNonUserCode]
	public RepeatedField<int> NewHardAchIds => NewHardAchIds_;

	[DebuggerNonUserCode]
	public ConfigDataAbysslChallengeBattlePoolInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataAbysslChallengeBattlePoolInfo(ConfigDataAbysslChallengeBattlePoolInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		GroupId_ = _1.GroupId_;
		BattleSceneId_ = _1.BattleSceneId_;
		BattleAchIds_ = _1.BattleAchIds_.Clone();
		NewHardAchIds_ = _1.NewHardAchIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataAbysslChallengeBattlePoolInfo Clone()
	{
		return new ConfigDataAbysslChallengeBattlePoolInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataAbysslChallengeBattlePoolInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataAbysslChallengeBattlePoolInfo _1)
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
		if (GroupId != _1.GroupId)
		{
			return false;
		}
		if (BattleSceneId != _1.BattleSceneId)
		{
			return false;
		}
		if (!BattleAchIds_.Equals(_1.BattleAchIds_))
		{
			return false;
		}
		if (!NewHardAchIds_.Equals(_1.NewHardAchIds_))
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
		if (GroupId != 0)
		{
			num ^= GroupId.GetHashCode();
		}
		if (BattleSceneId != 0)
		{
			num ^= BattleSceneId.GetHashCode();
		}
		num ^= BattleAchIds_.GetHashCode();
		num ^= NewHardAchIds_.GetHashCode();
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
		if (GroupId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(GroupId);
		}
		if (BattleSceneId != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(BattleSceneId);
		}
		BattleAchIds_.WriteTo(_1, _repeated_BattleAchIds_codec);
		NewHardAchIds_.WriteTo(_1, _repeated_NewHardAchIds_codec);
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
		if (GroupId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GroupId);
		}
		if (BattleSceneId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BattleSceneId);
		}
		num += BattleAchIds_.CalculateSize(_repeated_BattleAchIds_codec);
		num += NewHardAchIds_.CalculateSize(_repeated_NewHardAchIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataAbysslChallengeBattlePoolInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.GroupId != 0)
		{
			GroupId = _1.GroupId;
		}
		if (_1.BattleSceneId != 0)
		{
			BattleSceneId = _1.BattleSceneId;
		}
		if (BattleAchIds_ == CommonFields.DefaultInts)
		{
			BattleAchIds_ = CommonFields.TempInts;
			BattleAchIds_.Add(_1.BattleAchIds_);
			if (BattleAchIds_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				BattleAchIds_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			BattleAchIds_.Add(_1.BattleAchIds_);
		}
		if (NewHardAchIds_ == CommonFields.DefaultInts)
		{
			NewHardAchIds_ = CommonFields.TempInts;
			NewHardAchIds_.Add(_1.NewHardAchIds_);
			if (NewHardAchIds_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				NewHardAchIds_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			NewHardAchIds_.Add(_1.NewHardAchIds_);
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
				GroupId = _1.ReadInt32();
				break;
			case 32u:
				BattleSceneId = _1.ReadInt32();
				break;
			case 40u:
			case 42u:
				if (BattleAchIds_ == CommonFields.DefaultInts)
				{
					BattleAchIds_ = CommonFields.TempInts;
					BattleAchIds_.AddEntriesFrom(_1, _repeated_BattleAchIds_codec);
					if (BattleAchIds_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						BattleAchIds_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					BattleAchIds_.AddEntriesFrom(_1, _repeated_BattleAchIds_codec);
				}
				break;
			case 48u:
			case 50u:
				if (NewHardAchIds_ == CommonFields.DefaultInts)
				{
					NewHardAchIds_ = CommonFields.TempInts;
					NewHardAchIds_.AddEntriesFrom(_1, _repeated_NewHardAchIds_codec);
					if (NewHardAchIds_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						NewHardAchIds_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					NewHardAchIds_.AddEntriesFrom(_1, _repeated_NewHardAchIds_codec);
				}
				break;
			}
		}
	}
}
