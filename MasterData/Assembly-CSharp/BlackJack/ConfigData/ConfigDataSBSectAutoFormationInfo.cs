using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataSBSectAutoFormationInfo : IMessage<ConfigDataSBSectAutoFormationInfo>, IMessage, IEquatable<ConfigDataSBSectAutoFormationInfo>, IDeepCloneable<ConfigDataSBSectAutoFormationInfo>
{
	private static readonly MessageParser<ConfigDataSBSectAutoFormationInfo> _parser = new MessageParser<ConfigDataSBSectAutoFormationInfo>(() => new ConfigDataSBSectAutoFormationInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int BattleSceneIdFieldNumber = 3;

	private int BattleSceneId_;

	public const int AutoFormationListFieldNumber = 4;

	private static readonly FieldCodec<AutoFormationInfo> _repeated_AutoFormationList_codec = FieldCodec.ForMessage(34u, AutoFormationInfo.Parser);

	private RepeatedField<AutoFormationInfo> AutoFormationList_ = CommonFields.DefaultAutoFormationInfos;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataSBSectAutoFormationInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataSBSectAutoFormationInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<AutoFormationInfo> AutoFormationList => AutoFormationList_;

	[DebuggerNonUserCode]
	public ConfigDataSBSectAutoFormationInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataSBSectAutoFormationInfo(ConfigDataSBSectAutoFormationInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		BattleSceneId_ = _1.BattleSceneId_;
		AutoFormationList_ = _1.AutoFormationList_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataSBSectAutoFormationInfo Clone()
	{
		return new ConfigDataSBSectAutoFormationInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataSBSectAutoFormationInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataSBSectAutoFormationInfo _1)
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
		if (BattleSceneId != _1.BattleSceneId)
		{
			return false;
		}
		if (!AutoFormationList_.Equals(_1.AutoFormationList_))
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
		if (BattleSceneId != 0)
		{
			num ^= BattleSceneId.GetHashCode();
		}
		num ^= AutoFormationList_.GetHashCode();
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
		if (BattleSceneId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(BattleSceneId);
		}
		AutoFormationList_.WriteTo(_1, _repeated_AutoFormationList_codec);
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
		if (BattleSceneId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BattleSceneId);
		}
		num += AutoFormationList_.CalculateSize(_repeated_AutoFormationList_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataSBSectAutoFormationInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.BattleSceneId != 0)
		{
			BattleSceneId = _1.BattleSceneId;
		}
		if (AutoFormationList_ == CommonFields.DefaultAutoFormationInfos)
		{
			AutoFormationList_ = CommonFields.TempAutoFormationInfos;
			AutoFormationList_.Add(_1.AutoFormationList_);
			if (AutoFormationList_.Count != 0)
			{
				CommonFields.TempAutoFormationInfos = new RepeatedField<AutoFormationInfo>();
			}
			else
			{
				AutoFormationList_ = CommonFields.DefaultAutoFormationInfos;
			}
		}
		else
		{
			AutoFormationList_.Add(_1.AutoFormationList_);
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
				BattleSceneId = _1.ReadInt32();
				break;
			case 34u:
				if (AutoFormationList_ == CommonFields.DefaultAutoFormationInfos)
				{
					AutoFormationList_ = CommonFields.TempAutoFormationInfos;
					AutoFormationList_.AddEntriesFrom(_1, _repeated_AutoFormationList_codec);
					if (AutoFormationList_.Count != 0)
					{
						CommonFields.TempAutoFormationInfos = new RepeatedField<AutoFormationInfo>();
					}
					else
					{
						AutoFormationList_ = CommonFields.DefaultAutoFormationInfos;
					}
				}
				else
				{
					AutoFormationList_.AddEntriesFrom(_1, _repeated_AutoFormationList_codec);
				}
				break;
			}
		}
	}
}
