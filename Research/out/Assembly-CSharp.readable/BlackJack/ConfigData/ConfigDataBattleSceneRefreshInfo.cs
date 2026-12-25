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
	public ConfigDataBattleSceneRefreshInfo(ConfigDataBattleSceneRefreshInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		FaciliteActorSetups_ = p1.FaciliteActorSetups_.Clone();
		GridBuffSetups_ = p1.GridBuffSetups_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataBattleSceneRefreshInfo Clone()
	{
		return new ConfigDataBattleSceneRefreshInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataBattleSceneRefreshInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataBattleSceneRefreshInfo p1)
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
		if (!FaciliteActorSetups_.Equals(p1.FaciliteActorSetups_))
		{
			return false;
		}
		if (!GridBuffSetups_.Equals(p1.GridBuffSetups_))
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		FaciliteActorSetups_.WriteTo(p1, _repeated_FaciliteActorSetups_codec);
		GridBuffSetups_.WriteTo(p1, _repeated_GridBuffSetups_codec);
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
		num += FaciliteActorSetups_.CalculateSize(_repeated_FaciliteActorSetups_codec);
		num += GridBuffSetups_.CalculateSize(_repeated_GridBuffSetups_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataBattleSceneRefreshInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (FaciliteActorSetups_ == CommonFields.DefaultBattleSceneFaciliteActorSetupInfos)
		{
			FaciliteActorSetups_ = CommonFields.TempBattleSceneFaciliteActorSetupInfos;
			FaciliteActorSetups_.Add(p1.FaciliteActorSetups_);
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
			FaciliteActorSetups_.Add(p1.FaciliteActorSetups_);
		}
		if (GridBuffSetups_ == CommonFields.DefaultBattleSceneGridBuffSetupInfos)
		{
			GridBuffSetups_ = CommonFields.TempBattleSceneGridBuffSetupInfos;
			GridBuffSetups_.Add(p1.GridBuffSetups_);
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
			GridBuffSetups_.Add(p1.GridBuffSetups_);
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
			case 26u:
				if (FaciliteActorSetups_ == CommonFields.DefaultBattleSceneFaciliteActorSetupInfos)
				{
					FaciliteActorSetups_ = CommonFields.TempBattleSceneFaciliteActorSetupInfos;
					FaciliteActorSetups_.AddEntriesFrom(p1, _repeated_FaciliteActorSetups_codec);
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
					FaciliteActorSetups_.AddEntriesFrom(p1, _repeated_FaciliteActorSetups_codec);
				}
				break;
			case 34u:
				if (GridBuffSetups_ == CommonFields.DefaultBattleSceneGridBuffSetupInfos)
				{
					GridBuffSetups_ = CommonFields.TempBattleSceneGridBuffSetupInfos;
					GridBuffSetups_.AddEntriesFrom(p1, _repeated_GridBuffSetups_codec);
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
					GridBuffSetups_.AddEntriesFrom(p1, _repeated_GridBuffSetups_codec);
				}
				break;
			}
		}
	}
}
