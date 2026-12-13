using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProSBSectDefenceCharInfo : IMessage<ProSBSectDefenceCharInfo>, IMessage, IEquatable<ProSBSectDefenceCharInfo>, IDeepCloneable<ProSBSectDefenceCharInfo>
{
	private static readonly MessageParser<ProSBSectDefenceCharInfo> _parser = new MessageParser<ProSBSectDefenceCharInfo>(() => new ProSBSectDefenceCharInfo());

	private UnknownFieldSet _unknownFields;

	public const int InstanceInfoFieldNumber = 1;

	private ProCharInstanceInfo InstanceInfo_;

	public const int PositionFieldNumber = 2;

	private ProGrid2D Position_;

	public const int ActionValueFieldNumber = 3;

	private int ActionValue_;

	public const int AiTacticIdFieldNumber = 4;

	private int AiTacticId_;

	[DebuggerNonUserCode]
	public static MessageParser<ProSBSectDefenceCharInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(339);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public ProCharInstanceInfo InstanceInfo
	{
		get
		{
			return InstanceInfo_;
		}
		set
		{
			InstanceInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProGrid2D Position
	{
		get
		{
			return Position_;
		}
		set
		{
			Position_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ActionValue
	{
		get
		{
			return ActionValue_;
		}
		set
		{
			ActionValue_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int AiTacticId
	{
		get
		{
			return AiTacticId_;
		}
		set
		{
			AiTacticId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProSBSectDefenceCharInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProSBSectDefenceCharInfo(ProSBSectDefenceCharInfo _1)
		: this()
	{
		InstanceInfo_ = ((_1.InstanceInfo_ != null) ? _1.InstanceInfo_.Clone() : null);
		Position_ = ((_1.Position_ != null) ? _1.Position_.Clone() : null);
		ActionValue_ = _1.ActionValue_;
		AiTacticId_ = _1.AiTacticId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProSBSectDefenceCharInfo Clone()
	{
		return new ProSBSectDefenceCharInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProSBSectDefenceCharInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProSBSectDefenceCharInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (!object.Equals(InstanceInfo, _1.InstanceInfo))
		{
			return false;
		}
		if (!object.Equals(Position, _1.Position))
		{
			return false;
		}
		if (ActionValue != _1.ActionValue)
		{
			return false;
		}
		if (AiTacticId != _1.AiTacticId)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (InstanceInfo_ != null)
		{
			num ^= InstanceInfo.GetHashCode();
		}
		if (Position_ != null)
		{
			num ^= Position.GetHashCode();
		}
		if (ActionValue != 0)
		{
			num ^= ActionValue.GetHashCode();
		}
		if (AiTacticId != 0)
		{
			num ^= AiTacticId.GetHashCode();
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
		if (InstanceInfo_ != null)
		{
			_1.WriteRawTag(10);
			_1.WriteMessage(InstanceInfo);
		}
		if (Position_ != null)
		{
			_1.WriteRawTag(18);
			_1.WriteMessage(Position);
		}
		if (ActionValue != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(ActionValue);
		}
		if (AiTacticId != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(AiTacticId);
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
		if (InstanceInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(InstanceInfo);
		}
		if (Position_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(Position);
		}
		if (ActionValue != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ActionValue);
		}
		if (AiTacticId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(AiTacticId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProSBSectDefenceCharInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.InstanceInfo_ != null)
		{
			if (InstanceInfo_ == null)
			{
				InstanceInfo_ = new ProCharInstanceInfo();
			}
			InstanceInfo.MergeFrom(_1.InstanceInfo);
		}
		if (_1.Position_ != null)
		{
			if (Position_ == null)
			{
				Position_ = new ProGrid2D();
			}
			Position.MergeFrom(_1.Position);
		}
		if (_1.ActionValue != 0)
		{
			ActionValue = _1.ActionValue;
		}
		if (_1.AiTacticId != 0)
		{
			AiTacticId = _1.AiTacticId;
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
				if (InstanceInfo_ == null)
				{
					InstanceInfo_ = new ProCharInstanceInfo();
				}
				_1.ReadMessage(InstanceInfo_);
				break;
			case 18u:
				if (Position_ == null)
				{
					Position_ = new ProGrid2D();
				}
				_1.ReadMessage(Position_);
				break;
			case 24u:
				ActionValue = _1.ReadInt32();
				break;
			case 32u:
				AiTacticId = _1.ReadInt32();
				break;
			}
		}
	}
}
