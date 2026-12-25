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
	public ProSBSectDefenceCharInfo(ProSBSectDefenceCharInfo p1)
		: this()
	{
		InstanceInfo_ = ((p1.InstanceInfo_ != null) ? p1.InstanceInfo_.Clone() : null);
		Position_ = ((p1.Position_ != null) ? p1.Position_.Clone() : null);
		ActionValue_ = p1.ActionValue_;
		AiTacticId_ = p1.AiTacticId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProSBSectDefenceCharInfo Clone()
	{
		return new ProSBSectDefenceCharInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProSBSectDefenceCharInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProSBSectDefenceCharInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (!object.Equals(InstanceInfo, p1.InstanceInfo))
		{
			return false;
		}
		if (!object.Equals(Position, p1.Position))
		{
			return false;
		}
		if (ActionValue != p1.ActionValue)
		{
			return false;
		}
		if (AiTacticId != p1.AiTacticId)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (InstanceInfo_ != null)
		{
			p1.WriteRawTag(10);
			p1.WriteMessage(InstanceInfo);
		}
		if (Position_ != null)
		{
			p1.WriteRawTag(18);
			p1.WriteMessage(Position);
		}
		if (ActionValue != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(ActionValue);
		}
		if (AiTacticId != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(AiTacticId);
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
	public void MergeFrom(ProSBSectDefenceCharInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.InstanceInfo_ != null)
		{
			if (InstanceInfo_ == null)
			{
				InstanceInfo_ = new ProCharInstanceInfo();
			}
			InstanceInfo.MergeFrom(p1.InstanceInfo);
		}
		if (p1.Position_ != null)
		{
			if (Position_ == null)
			{
				Position_ = new ProGrid2D();
			}
			Position.MergeFrom(p1.Position);
		}
		if (p1.ActionValue != 0)
		{
			ActionValue = p1.ActionValue;
		}
		if (p1.AiTacticId != 0)
		{
			AiTacticId = p1.AiTacticId;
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
				if (InstanceInfo_ == null)
				{
					InstanceInfo_ = new ProCharInstanceInfo();
				}
				p1.ReadMessage(InstanceInfo_);
				break;
			case 18u:
				if (Position_ == null)
				{
					Position_ = new ProGrid2D();
				}
				p1.ReadMessage(Position_);
				break;
			case 24u:
				ActionValue = p1.ReadInt32();
				break;
			case 32u:
				AiTacticId = p1.ReadInt32();
				break;
			}
		}
	}
}
