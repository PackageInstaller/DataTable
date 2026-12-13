using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataBattleSceneRefreshInfo : IMessage<ConfigDataBattleSceneRefreshInfo>, IMessage, IEquatable<ConfigDataBattleSceneRefreshInfo>, IDeepCloneable<ConfigDataBattleSceneRefreshInfo>
{
	private static readonly MessageParser<ConfigDataBattleSceneRefreshInfo> _parser = new MessageParser<ConfigDataBattleSceneRefreshInfo>(() => new ConfigDataBattleSceneRefreshInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int FaciliteActorSetupsFieldNumber = 3;

	private static readonly FieldCodec<BattleSceneFaciliteActorSetupInfo> _repeated_FaciliteActorSetups_codec = FieldCodec.ForMessage(26u, BattleSceneFaciliteActorSetupInfo.Parser);

	private RepeatedField<BattleSceneFaciliteActorSetupInfo> FaciliteActorSetups_ = CommonFields.DefaultBattleSceneFaciliteActorSetupInfos;

	public const int GridBuffSetupsFieldNumber = 4;

	private static readonly FieldCodec<BattleSceneGridBuffSetupInfo> _repeated_GridBuffSetups_codec = FieldCodec.ForMessage(34u, BattleSceneGridBuffSetupInfo.Parser);

	private RepeatedField<BattleSceneGridBuffSetupInfo> GridBuffSetups_ = CommonFields.DefaultBattleSceneGridBuffSetupInfos;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataBattleSceneRefreshInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataBattleSceneRefreshInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<BattleSceneFaciliteActorSetupInfo> FaciliteActorSetups => FaciliteActorSetups_;

	[DebuggerNonUserCode]
	public RepeatedField<BattleSceneGridBuffSetupInfo> GridBuffSetups => GridBuffSetups_;

	[DebuggerNonUserCode]
	public ConfigDataBattleSceneRefreshInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataBattleSceneRefreshInfo(ConfigDataBattleSceneRefreshInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		FaciliteActorSetups_ = _1.FaciliteActorSetups_.Clone();
		GridBuffSetups_ = _1.GridBuffSetups_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataBattleSceneRefreshInfo Clone()
	{
		return new ConfigDataBattleSceneRefreshInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataBattleSceneRefreshInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataBattleSceneRefreshInfo _1)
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
		if (!FaciliteActorSetups_.Equals(_1.FaciliteActorSetups_))
		{
			return false;
		}
		if (!GridBuffSetups_.Equals(_1.GridBuffSetups_))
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
		num ^= FaciliteActorSetups_.GetHashCode();
		num ^= GridBuffSetups_.GetHashCode();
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
		FaciliteActorSetups_.WriteTo(_1, _repeated_FaciliteActorSetups_codec);
		GridBuffSetups_.WriteTo(_1, _repeated_GridBuffSetups_codec);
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
		num += FaciliteActorSetups_.CalculateSize(_repeated_FaciliteActorSetups_codec);
		num += GridBuffSetups_.CalculateSize(_repeated_GridBuffSetups_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataBattleSceneRefreshInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (FaciliteActorSetups_ == CommonFields.DefaultBattleSceneFaciliteActorSetupInfos)
		{
			FaciliteActorSetups_ = CommonFields.TempBattleSceneFaciliteActorSetupInfos;
			FaciliteActorSetups_.Add(_1.FaciliteActorSetups_);
			if (FaciliteActorSetups_.Count != 0)
			{
				CommonFields.TempBattleSceneFaciliteActorSetupInfos = new RepeatedField<BattleSceneFaciliteActorSetupInfo>();
			}
			else
			{
				FaciliteActorSetups_ = CommonFields.DefaultBattleSceneFaciliteActorSetupInfos;
			}
		}
		else
		{
			FaciliteActorSetups_.Add(_1.FaciliteActorSetups_);
		}
		if (GridBuffSetups_ == CommonFields.DefaultBattleSceneGridBuffSetupInfos)
		{
			GridBuffSetups_ = CommonFields.TempBattleSceneGridBuffSetupInfos;
			GridBuffSetups_.Add(_1.GridBuffSetups_);
			if (GridBuffSetups_.Count != 0)
			{
				CommonFields.TempBattleSceneGridBuffSetupInfos = new RepeatedField<BattleSceneGridBuffSetupInfo>();
			}
			else
			{
				GridBuffSetups_ = CommonFields.DefaultBattleSceneGridBuffSetupInfos;
			}
		}
		else
		{
			GridBuffSetups_.Add(_1.GridBuffSetups_);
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
				if (FaciliteActorSetups_ == CommonFields.DefaultBattleSceneFaciliteActorSetupInfos)
				{
					FaciliteActorSetups_ = CommonFields.TempBattleSceneFaciliteActorSetupInfos;
					FaciliteActorSetups_.AddEntriesFrom(_1, _repeated_FaciliteActorSetups_codec);
					if (FaciliteActorSetups_.Count != 0)
					{
						CommonFields.TempBattleSceneFaciliteActorSetupInfos = new RepeatedField<BattleSceneFaciliteActorSetupInfo>();
					}
					else
					{
						FaciliteActorSetups_ = CommonFields.DefaultBattleSceneFaciliteActorSetupInfos;
					}
				}
				else
				{
					FaciliteActorSetups_.AddEntriesFrom(_1, _repeated_FaciliteActorSetups_codec);
				}
				break;
			case 34u:
				if (GridBuffSetups_ == CommonFields.DefaultBattleSceneGridBuffSetupInfos)
				{
					GridBuffSetups_ = CommonFields.TempBattleSceneGridBuffSetupInfos;
					GridBuffSetups_.AddEntriesFrom(_1, _repeated_GridBuffSetups_codec);
					if (GridBuffSetups_.Count != 0)
					{
						CommonFields.TempBattleSceneGridBuffSetupInfos = new RepeatedField<BattleSceneGridBuffSetupInfo>();
					}
					else
					{
						GridBuffSetups_ = CommonFields.DefaultBattleSceneGridBuffSetupInfos;
					}
				}
				else
				{
					GridBuffSetups_.AddEntriesFrom(_1, _repeated_GridBuffSetups_codec);
				}
				break;
			}
		}
	}
}
