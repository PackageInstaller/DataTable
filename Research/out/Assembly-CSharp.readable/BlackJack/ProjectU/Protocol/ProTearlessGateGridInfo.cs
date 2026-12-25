using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProTearlessGateGridInfo : IMessage<ProTearlessGateGridInfo>, IMessage, IEquatable<ProTearlessGateGridInfo>, IDeepCloneable<ProTearlessGateGridInfo>
{
	private static readonly MessageParser<ProTearlessGateGridInfo> _parser = new MessageParser<ProTearlessGateGridInfo>(() => new ProTearlessGateGridInfo());

	private UnknownFieldSet _unknownFields;

	public const int PosFieldNumber = 1;

	private ProGrid2D Pos_;

	public const int EventIdFieldNumber = 2;

	private int EventId_;

	public const int GridStateFieldNumber = 3;

	private int GridState_;

	public const int StateParamFieldNumber = 4;

	private int StateParam_;

	public const int GridTypeFieldNumber = 5;

	private int GridType_;

	public const int GridFlagFieldNumber = 6;

	private int GridFlag_;

	public const int BattleGridInfoFieldNumber = 10;

	private ProTearlessGateBattleGridInfo BattleGridInfo_;

	public const int ShopGridInfoFieldNumber = 11;

	private ProTearlessGateRandomShopGridInfo ShopGridInfo_;

	public const int ChooseGridInfoFieldNumber = 12;

	private ProTearlessGateChooseGridInfo ChooseGridInfo_;

	[DebuggerNonUserCode]
	public static MessageParser<ProTearlessGateGridInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => TearlessGateReflection.Descriptor.MessageTypes.get_Item(8);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public ProGrid2D Pos
	{
		get
		{
			return Pos_;
		}
		set
		{
			Pos_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int EventId
	{
		get
		{
			return EventId_;
		}
		set
		{
			EventId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int GridState
	{
		get
		{
			return GridState_;
		}
		set
		{
			GridState_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int StateParam
	{
		get
		{
			return StateParam_;
		}
		set
		{
			StateParam_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int GridType
	{
		get
		{
			return GridType_;
		}
		set
		{
			GridType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int GridFlag
	{
		get
		{
			return GridFlag_;
		}
		set
		{
			GridFlag_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProTearlessGateBattleGridInfo BattleGridInfo
	{
		get
		{
			return BattleGridInfo_;
		}
		set
		{
			BattleGridInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProTearlessGateRandomShopGridInfo ShopGridInfo
	{
		get
		{
			return ShopGridInfo_;
		}
		set
		{
			ShopGridInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProTearlessGateChooseGridInfo ChooseGridInfo
	{
		get
		{
			return ChooseGridInfo_;
		}
		set
		{
			ChooseGridInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProTearlessGateGridInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProTearlessGateGridInfo(ProTearlessGateGridInfo p1)
		: this()
	{
		Pos_ = ((p1.Pos_ != null) ? p1.Pos_.Clone() : null);
		EventId_ = p1.EventId_;
		GridState_ = p1.GridState_;
		StateParam_ = p1.StateParam_;
		GridType_ = p1.GridType_;
		GridFlag_ = p1.GridFlag_;
		BattleGridInfo_ = ((p1.BattleGridInfo_ != null) ? p1.BattleGridInfo_.Clone() : null);
		ShopGridInfo_ = ((p1.ShopGridInfo_ != null) ? p1.ShopGridInfo_.Clone() : null);
		ChooseGridInfo_ = ((p1.ChooseGridInfo_ != null) ? p1.ChooseGridInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProTearlessGateGridInfo Clone()
	{
		return new ProTearlessGateGridInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProTearlessGateGridInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProTearlessGateGridInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (!object.Equals(Pos, p1.Pos))
		{
			return false;
		}
		if (EventId != p1.EventId)
		{
			return false;
		}
		if (GridState != p1.GridState)
		{
			return false;
		}
		if (StateParam != p1.StateParam)
		{
			return false;
		}
		if (GridType != p1.GridType)
		{
			return false;
		}
		if (GridFlag != p1.GridFlag)
		{
			return false;
		}
		if (!object.Equals(BattleGridInfo, p1.BattleGridInfo))
		{
			return false;
		}
		if (!object.Equals(ShopGridInfo, p1.ShopGridInfo))
		{
			return false;
		}
		if (!object.Equals(ChooseGridInfo, p1.ChooseGridInfo))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Pos_ != null)
		{
			num ^= Pos.GetHashCode();
		}
		if (EventId != 0)
		{
			num ^= EventId.GetHashCode();
		}
		if (GridState != 0)
		{
			num ^= GridState.GetHashCode();
		}
		if (StateParam != 0)
		{
			num ^= StateParam.GetHashCode();
		}
		if (GridType != 0)
		{
			num ^= GridType.GetHashCode();
		}
		if (GridFlag != 0)
		{
			num ^= GridFlag.GetHashCode();
		}
		if (BattleGridInfo_ != null)
		{
			num ^= BattleGridInfo.GetHashCode();
		}
		if (ShopGridInfo_ != null)
		{
			num ^= ShopGridInfo.GetHashCode();
		}
		if (ChooseGridInfo_ != null)
		{
			num ^= ChooseGridInfo.GetHashCode();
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
		if (Pos_ != null)
		{
			p1.WriteRawTag(10);
			p1.WriteMessage(Pos);
		}
		if (EventId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(EventId);
		}
		if (GridState != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(GridState);
		}
		if (StateParam != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(StateParam);
		}
		if (GridType != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(GridType);
		}
		if (GridFlag != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(GridFlag);
		}
		if (BattleGridInfo_ != null)
		{
			p1.WriteRawTag(82);
			p1.WriteMessage(BattleGridInfo);
		}
		if (ShopGridInfo_ != null)
		{
			p1.WriteRawTag(90);
			p1.WriteMessage(ShopGridInfo);
		}
		if (ChooseGridInfo_ != null)
		{
			p1.WriteRawTag(98);
			p1.WriteMessage(ChooseGridInfo);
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
		if (Pos_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(Pos);
		}
		if (EventId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EventId);
		}
		if (GridState != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GridState);
		}
		if (StateParam != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(StateParam);
		}
		if (GridType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GridType);
		}
		if (GridFlag != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GridFlag);
		}
		if (BattleGridInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(BattleGridInfo);
		}
		if (ShopGridInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(ShopGridInfo);
		}
		if (ChooseGridInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(ChooseGridInfo);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProTearlessGateGridInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.Pos_ != null)
		{
			if (Pos_ == null)
			{
				Pos_ = new ProGrid2D();
			}
			Pos.MergeFrom(p1.Pos);
		}
		if (p1.EventId != 0)
		{
			EventId = p1.EventId;
		}
		if (p1.GridState != 0)
		{
			GridState = p1.GridState;
		}
		if (p1.StateParam != 0)
		{
			StateParam = p1.StateParam;
		}
		if (p1.GridType != 0)
		{
			GridType = p1.GridType;
		}
		if (p1.GridFlag != 0)
		{
			GridFlag = p1.GridFlag;
		}
		if (p1.BattleGridInfo_ != null)
		{
			if (BattleGridInfo_ == null)
			{
				BattleGridInfo_ = new ProTearlessGateBattleGridInfo();
			}
			BattleGridInfo.MergeFrom(p1.BattleGridInfo);
		}
		if (p1.ShopGridInfo_ != null)
		{
			if (ShopGridInfo_ == null)
			{
				ShopGridInfo_ = new ProTearlessGateRandomShopGridInfo();
			}
			ShopGridInfo.MergeFrom(p1.ShopGridInfo);
		}
		if (p1.ChooseGridInfo_ != null)
		{
			if (ChooseGridInfo_ == null)
			{
				ChooseGridInfo_ = new ProTearlessGateChooseGridInfo();
			}
			ChooseGridInfo.MergeFrom(p1.ChooseGridInfo);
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
			case 10u:
				if (Pos_ == null)
				{
					Pos_ = new ProGrid2D();
				}
				p1.ReadMessage(Pos_);
				break;
			case 16u:
				EventId = p1.ReadInt32();
				break;
			case 24u:
				GridState = p1.ReadInt32();
				break;
			case 32u:
				StateParam = p1.ReadInt32();
				break;
			case 40u:
				GridType = p1.ReadInt32();
				break;
			case 48u:
				GridFlag = p1.ReadInt32();
				break;
			case 82u:
				if (BattleGridInfo_ == null)
				{
					BattleGridInfo_ = new ProTearlessGateBattleGridInfo();
				}
				p1.ReadMessage(BattleGridInfo_);
				break;
			case 90u:
				if (ShopGridInfo_ == null)
				{
					ShopGridInfo_ = new ProTearlessGateRandomShopGridInfo();
				}
				p1.ReadMessage(ShopGridInfo_);
				break;
			case 98u:
				if (ChooseGridInfo_ == null)
				{
					ChooseGridInfo_ = new ProTearlessGateChooseGridInfo();
				}
				p1.ReadMessage(ChooseGridInfo_);
				break;
			}
		}
	}
}
