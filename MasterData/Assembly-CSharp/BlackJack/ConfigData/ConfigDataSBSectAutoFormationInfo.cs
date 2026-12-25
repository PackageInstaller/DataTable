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
	public ConfigDataSBSectAutoFormationInfo(ConfigDataSBSectAutoFormationInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		BattleSceneId_ = p1.BattleSceneId_;
		AutoFormationList_ = p1.AutoFormationList_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataSBSectAutoFormationInfo Clone()
	{
		return new ConfigDataSBSectAutoFormationInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataSBSectAutoFormationInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataSBSectAutoFormationInfo p1)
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
		if (BattleSceneId != p1.BattleSceneId)
		{
			return false;
		}
		if (!AutoFormationList_.Equals(p1.AutoFormationList_))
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		if (BattleSceneId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(BattleSceneId);
		}
		AutoFormationList_.WriteTo(p1, _repeated_AutoFormationList_codec);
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
	public void MergeFrom(ConfigDataSBSectAutoFormationInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.BattleSceneId != 0)
		{
			BattleSceneId = p1.BattleSceneId;
		}
		if (AutoFormationList_ == CommonFields.DefaultAutoFormationInfos)
		{
			AutoFormationList_ = CommonFields.TempAutoFormationInfos;
			AutoFormationList_.Add(p1.AutoFormationList_);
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
			AutoFormationList_.Add(p1.AutoFormationList_);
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
				BattleSceneId = p1.ReadInt32();
				break;
			case 34u:
				if (AutoFormationList_ == CommonFields.DefaultAutoFormationInfos)
				{
					AutoFormationList_ = CommonFields.TempAutoFormationInfos;
					AutoFormationList_.AddEntriesFrom(p1, _repeated_AutoFormationList_codec);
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
					AutoFormationList_.AddEntriesFrom(p1, _repeated_AutoFormationList_codec);
				}
				break;
			}
		}
	}
}
