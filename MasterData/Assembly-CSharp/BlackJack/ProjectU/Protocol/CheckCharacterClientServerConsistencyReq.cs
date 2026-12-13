using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class CheckCharacterClientServerConsistencyReq : IMessage<CheckCharacterClientServerConsistencyReq>, IMessage, IEquatable<CheckCharacterClientServerConsistencyReq>, IDeepCloneable<CheckCharacterClientServerConsistencyReq>
{
	private static readonly MessageParser<CheckCharacterClientServerConsistencyReq> _parser = new MessageParser<CheckCharacterClientServerConsistencyReq>(() => new CheckCharacterClientServerConsistencyReq());

	private UnknownFieldSet _unknownFields;

	public const int MembersFieldNumber = 1;

	private static readonly FieldCodec<ProPlayerTeamBattleFormationMember> _repeated_Members_codec = FieldCodec.ForMessage(10u, ProPlayerTeamBattleFormationMember.Parser);

	private readonly RepeatedField<ProPlayerTeamBattleFormationMember> Members_ = new RepeatedField<ProPlayerTeamBattleFormationMember>();

	public const int BattleSceneIdFieldNumber = 2;

	private int BattleSceneId_;

	public const int FabaoItemsFieldNumber = 3;

	private static readonly FieldCodec<ProPlayerTeamBattleFormationFaBaoItem> _repeated_FabaoItems_codec = FieldCodec.ForMessage(26u, ProPlayerTeamBattleFormationFaBaoItem.Parser);

	private readonly RepeatedField<ProPlayerTeamBattleFormationFaBaoItem> FabaoItems_ = new RepeatedField<ProPlayerTeamBattleFormationFaBaoItem>();

	public const int HuanShouItemFieldNumber = 4;

	private ProPlayerTeamBattleFormationHuanShouItem HuanShouItem_;

	public const int ReInforceItemsFieldNumber = 5;

	private static readonly FieldCodec<ProPlayerTeamBattleFormationReInforceItem> _repeated_ReInforceItems_codec = FieldCodec.ForMessage(42u, ProPlayerTeamBattleFormationReInforceItem.Parser);

	private readonly RepeatedField<ProPlayerTeamBattleFormationReInforceItem> ReInforceItems_ = new RepeatedField<ProPlayerTeamBattleFormationReInforceItem>();

	[DebuggerNonUserCode]
	public static MessageParser<CheckCharacterClientServerConsistencyReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BattleLevelReflection.Descriptor.MessageTypes.get_Item(8);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<ProPlayerTeamBattleFormationMember> Members => Members_;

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
	public RepeatedField<ProPlayerTeamBattleFormationFaBaoItem> FabaoItems => FabaoItems_;

	[DebuggerNonUserCode]
	public ProPlayerTeamBattleFormationHuanShouItem HuanShouItem
	{
		get
		{
			return HuanShouItem_;
		}
		set
		{
			HuanShouItem_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProPlayerTeamBattleFormationReInforceItem> ReInforceItems => ReInforceItems_;

	[DebuggerNonUserCode]
	public CheckCharacterClientServerConsistencyReq()
	{
	}

	[DebuggerNonUserCode]
	public CheckCharacterClientServerConsistencyReq(CheckCharacterClientServerConsistencyReq _1)
		: this()
	{
		Members_ = _1.Members_.Clone();
		BattleSceneId_ = _1.BattleSceneId_;
		FabaoItems_ = _1.FabaoItems_.Clone();
		HuanShouItem_ = ((_1.HuanShouItem_ != null) ? _1.HuanShouItem_.Clone() : null);
		ReInforceItems_ = _1.ReInforceItems_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public CheckCharacterClientServerConsistencyReq Clone()
	{
		return new CheckCharacterClientServerConsistencyReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as CheckCharacterClientServerConsistencyReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(CheckCharacterClientServerConsistencyReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (!Members_.Equals(_1.Members_))
		{
			return false;
		}
		if (BattleSceneId != _1.BattleSceneId)
		{
			return false;
		}
		if (!FabaoItems_.Equals(_1.FabaoItems_))
		{
			return false;
		}
		if (!object.Equals(HuanShouItem, _1.HuanShouItem))
		{
			return false;
		}
		if (!ReInforceItems_.Equals(_1.ReInforceItems_))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= Members_.GetHashCode();
		if (BattleSceneId != 0)
		{
			num ^= BattleSceneId.GetHashCode();
		}
		num ^= FabaoItems_.GetHashCode();
		if (HuanShouItem_ != null)
		{
			num ^= HuanShouItem.GetHashCode();
		}
		num ^= ReInforceItems_.GetHashCode();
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
		Members_.WriteTo(_1, _repeated_Members_codec);
		if (BattleSceneId != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(BattleSceneId);
		}
		FabaoItems_.WriteTo(_1, _repeated_FabaoItems_codec);
		if (HuanShouItem_ != null)
		{
			_1.WriteRawTag(34);
			_1.WriteMessage(HuanShouItem);
		}
		ReInforceItems_.WriteTo(_1, _repeated_ReInforceItems_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += Members_.CalculateSize(_repeated_Members_codec);
		if (BattleSceneId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BattleSceneId);
		}
		num += FabaoItems_.CalculateSize(_repeated_FabaoItems_codec);
		if (HuanShouItem_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(HuanShouItem);
		}
		num += ReInforceItems_.CalculateSize(_repeated_ReInforceItems_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CheckCharacterClientServerConsistencyReq _1)
	{
		if (_1 == null)
		{
			return;
		}
		Members_.Add(_1.Members_);
		if (_1.BattleSceneId != 0)
		{
			BattleSceneId = _1.BattleSceneId;
		}
		FabaoItems_.Add(_1.FabaoItems_);
		if (_1.HuanShouItem_ != null)
		{
			if (HuanShouItem_ == null)
			{
				HuanShouItem_ = new ProPlayerTeamBattleFormationHuanShouItem();
			}
			HuanShouItem.MergeFrom(_1.HuanShouItem);
		}
		ReInforceItems_.Add(_1.ReInforceItems_);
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
			case 10u:
				Members_.AddEntriesFrom(_1, _repeated_Members_codec);
				break;
			case 16u:
				BattleSceneId = _1.ReadInt32();
				break;
			case 26u:
				FabaoItems_.AddEntriesFrom(_1, _repeated_FabaoItems_codec);
				break;
			case 34u:
				if (HuanShouItem_ == null)
				{
					HuanShouItem_ = new ProPlayerTeamBattleFormationHuanShouItem();
				}
				_1.ReadMessage(HuanShouItem_);
				break;
			case 42u:
				ReInforceItems_.AddEntriesFrom(_1, _repeated_ReInforceItems_codec);
				break;
			}
		}
	}
}
