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
	public ProTearlessGateGridInfo(ProTearlessGateGridInfo _1)
		: this()
	{
		Pos_ = ((_1.Pos_ != null) ? _1.Pos_.Clone() : null);
		EventId_ = _1.EventId_;
		GridState_ = _1.GridState_;
		StateParam_ = _1.StateParam_;
		GridType_ = _1.GridType_;
		GridFlag_ = _1.GridFlag_;
		BattleGridInfo_ = ((_1.BattleGridInfo_ != null) ? _1.BattleGridInfo_.Clone() : null);
		ShopGridInfo_ = ((_1.ShopGridInfo_ != null) ? _1.ShopGridInfo_.Clone() : null);
		ChooseGridInfo_ = ((_1.ChooseGridInfo_ != null) ? _1.ChooseGridInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProTearlessGateGridInfo Clone()
	{
		return new ProTearlessGateGridInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProTearlessGateGridInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProTearlessGateGridInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (!object.Equals(Pos, _1.Pos))
		{
			return false;
		}
		if (EventId != _1.EventId)
		{
			return false;
		}
		if (GridState != _1.GridState)
		{
			return false;
		}
		if (StateParam != _1.StateParam)
		{
			return false;
		}
		if (GridType != _1.GridType)
		{
			return false;
		}
		if (GridFlag != _1.GridFlag)
		{
			return false;
		}
		if (!object.Equals(BattleGridInfo, _1.BattleGridInfo))
		{
			return false;
		}
		if (!object.Equals(ShopGridInfo, _1.ShopGridInfo))
		{
			return false;
		}
		if (!object.Equals(ChooseGridInfo, _1.ChooseGridInfo))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (Pos_ != null)
		{
			_1.WriteRawTag(10);
			_1.WriteMessage(Pos);
		}
		if (EventId != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(EventId);
		}
		if (GridState != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(GridState);
		}
		if (StateParam != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(StateParam);
		}
		if (GridType != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(GridType);
		}
		if (GridFlag != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(GridFlag);
		}
		if (BattleGridInfo_ != null)
		{
			_1.WriteRawTag(82);
			_1.WriteMessage(BattleGridInfo);
		}
		if (ShopGridInfo_ != null)
		{
			_1.WriteRawTag(90);
			_1.WriteMessage(ShopGridInfo);
		}
		if (ChooseGridInfo_ != null)
		{
			_1.WriteRawTag(98);
			_1.WriteMessage(ChooseGridInfo);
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
	public void MergeFrom(ProTearlessGateGridInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.Pos_ != null)
		{
			if (Pos_ == null)
			{
				Pos_ = new ProGrid2D();
			}
			Pos.MergeFrom(_1.Pos);
		}
		if (_1.EventId != 0)
		{
			EventId = _1.EventId;
		}
		if (_1.GridState != 0)
		{
			GridState = _1.GridState;
		}
		if (_1.StateParam != 0)
		{
			StateParam = _1.StateParam;
		}
		if (_1.GridType != 0)
		{
			GridType = _1.GridType;
		}
		if (_1.GridFlag != 0)
		{
			GridFlag = _1.GridFlag;
		}
		if (_1.BattleGridInfo_ != null)
		{
			if (BattleGridInfo_ == null)
			{
				BattleGridInfo_ = new ProTearlessGateBattleGridInfo();
			}
			BattleGridInfo.MergeFrom(_1.BattleGridInfo);
		}
		if (_1.ShopGridInfo_ != null)
		{
			if (ShopGridInfo_ == null)
			{
				ShopGridInfo_ = new ProTearlessGateRandomShopGridInfo();
			}
			ShopGridInfo.MergeFrom(_1.ShopGridInfo);
		}
		if (_1.ChooseGridInfo_ != null)
		{
			if (ChooseGridInfo_ == null)
			{
				ChooseGridInfo_ = new ProTearlessGateChooseGridInfo();
			}
			ChooseGridInfo.MergeFrom(_1.ChooseGridInfo);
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
			case 10u:
				if (Pos_ == null)
				{
					Pos_ = new ProGrid2D();
				}
				_1.ReadMessage(Pos_);
				break;
			case 16u:
				EventId = _1.ReadInt32();
				break;
			case 24u:
				GridState = _1.ReadInt32();
				break;
			case 32u:
				StateParam = _1.ReadInt32();
				break;
			case 40u:
				GridType = _1.ReadInt32();
				break;
			case 48u:
				GridFlag = _1.ReadInt32();
				break;
			case 82u:
				if (BattleGridInfo_ == null)
				{
					BattleGridInfo_ = new ProTearlessGateBattleGridInfo();
				}
				_1.ReadMessage(BattleGridInfo_);
				break;
			case 90u:
				if (ShopGridInfo_ == null)
				{
					ShopGridInfo_ = new ProTearlessGateRandomShopGridInfo();
				}
				_1.ReadMessage(ShopGridInfo_);
				break;
			case 98u:
				if (ChooseGridInfo_ == null)
				{
					ChooseGridInfo_ = new ProTearlessGateChooseGridInfo();
				}
				_1.ReadMessage(ChooseGridInfo_);
				break;
			}
		}
	}
}
