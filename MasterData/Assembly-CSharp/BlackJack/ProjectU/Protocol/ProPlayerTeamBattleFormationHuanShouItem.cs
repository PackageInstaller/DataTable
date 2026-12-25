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
	public ProPlayerTeamBattleFormationHuanShouItem(ProPlayerTeamBattleFormationHuanShouItem p1)
		: this()
	{
		PrefabIndex_ = p1.PrefabIndex_;
		HuanShouInstanceInfo_ = ((p1.HuanShouInstanceInfo_ != null) ? p1.HuanShouInstanceInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProPlayerTeamBattleFormationHuanShouItem Clone()
	{
		return new ProPlayerTeamBattleFormationHuanShouItem(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProPlayerTeamBattleFormationHuanShouItem);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProPlayerTeamBattleFormationHuanShouItem p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (PrefabIndex != p1.PrefabIndex)
		{
			return false;
		}
		if (!object.Equals(HuanShouInstanceInfo, p1.HuanShouInstanceInfo))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (PrefabIndex != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(PrefabIndex);
		}
		if (HuanShouInstanceInfo_ != null)
		{
			p1.WriteRawTag(18);
			p1.WriteMessage(HuanShouInstanceInfo);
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
	public void MergeFrom(ProPlayerTeamBattleFormationHuanShouItem p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.PrefabIndex != 0)
		{
			PrefabIndex = p1.PrefabIndex;
		}
		if (p1.HuanShouInstanceInfo_ != null)
		{
			if (HuanShouInstanceInfo_ == null)
			{
				HuanShouInstanceInfo_ = new ProSBSectHuanShouBattleInstanceInfo();
			}
			HuanShouInstanceInfo.MergeFrom(p1.HuanShouInstanceInfo);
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
			case 8u:
				PrefabIndex = p1.ReadInt32();
				break;
			case 18u:
				if (HuanShouInstanceInfo_ == null)
				{
					HuanShouInstanceInfo_ = new ProSBSectHuanShouBattleInstanceInfo();
				}
				p1.ReadMessage(HuanShouInstanceInfo_);
				break;
			}
		}
	}
}
