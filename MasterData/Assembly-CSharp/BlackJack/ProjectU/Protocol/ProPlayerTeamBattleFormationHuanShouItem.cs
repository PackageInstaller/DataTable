using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProPlayerTeamBattleFormationHuanShouItem : IMessage<ProPlayerTeamBattleFormationHuanShouItem>, IMessage, IEquatable<ProPlayerTeamBattleFormationHuanShouItem>, IDeepCloneable<ProPlayerTeamBattleFormationHuanShouItem>
{
	private static readonly MessageParser<ProPlayerTeamBattleFormationHuanShouItem> _parser = new MessageParser<ProPlayerTeamBattleFormationHuanShouItem>(() => new ProPlayerTeamBattleFormationHuanShouItem());

	private UnknownFieldSet _unknownFields;

	public const int PrefabIndexFieldNumber = 1;

	private int PrefabIndex_;

	public const int HuanShouInstanceInfoFieldNumber = 2;

	private ProSBSectHuanShouBattleInstanceInfo HuanShouInstanceInfo_;

	[DebuggerNonUserCode]
	public static MessageParser<ProPlayerTeamBattleFormationHuanShouItem> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(346);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int PrefabIndex
	{
		get
		{
			return PrefabIndex_;
		}
		set
		{
			PrefabIndex_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProSBSectHuanShouBattleInstanceInfo HuanShouInstanceInfo
	{
		get
		{
			return HuanShouInstanceInfo_;
		}
		set
		{
			HuanShouInstanceInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProPlayerTeamBattleFormationHuanShouItem()
	{
	}

	[DebuggerNonUserCode]
	public ProPlayerTeamBattleFormationHuanShouItem(ProPlayerTeamBattleFormationHuanShouItem _1)
		: this()
	{
		PrefabIndex_ = _1.PrefabIndex_;
		HuanShouInstanceInfo_ = ((_1.HuanShouInstanceInfo_ != null) ? _1.HuanShouInstanceInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProPlayerTeamBattleFormationHuanShouItem Clone()
	{
		return new ProPlayerTeamBattleFormationHuanShouItem(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProPlayerTeamBattleFormationHuanShouItem);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProPlayerTeamBattleFormationHuanShouItem _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (PrefabIndex != _1.PrefabIndex)
		{
			return false;
		}
		if (!object.Equals(HuanShouInstanceInfo, _1.HuanShouInstanceInfo))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (PrefabIndex != 0)
		{
			num ^= PrefabIndex.GetHashCode();
		}
		if (HuanShouInstanceInfo_ != null)
		{
			num ^= HuanShouInstanceInfo.GetHashCode();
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
		if (PrefabIndex != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(PrefabIndex);
		}
		if (HuanShouInstanceInfo_ != null)
		{
			_1.WriteRawTag(18);
			_1.WriteMessage(HuanShouInstanceInfo);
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
		if (PrefabIndex != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PrefabIndex);
		}
		if (HuanShouInstanceInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(HuanShouInstanceInfo);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProPlayerTeamBattleFormationHuanShouItem _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.PrefabIndex != 0)
		{
			PrefabIndex = _1.PrefabIndex;
		}
		if (_1.HuanShouInstanceInfo_ != null)
		{
			if (HuanShouInstanceInfo_ == null)
			{
				HuanShouInstanceInfo_ = new ProSBSectHuanShouBattleInstanceInfo();
			}
			HuanShouInstanceInfo.MergeFrom(_1.HuanShouInstanceInfo);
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
			case 8u:
				PrefabIndex = _1.ReadInt32();
				break;
			case 18u:
				if (HuanShouInstanceInfo_ == null)
				{
					HuanShouInstanceInfo_ = new ProSBSectHuanShouBattleInstanceInfo();
				}
				_1.ReadMessage(HuanShouInstanceInfo_);
				break;
			}
		}
	}
}
