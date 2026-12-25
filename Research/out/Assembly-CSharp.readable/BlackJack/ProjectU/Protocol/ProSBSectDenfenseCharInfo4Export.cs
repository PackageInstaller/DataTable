using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProSBSectDenfenseCharInfo4Export : IMessage<ProSBSectDenfenseCharInfo4Export>, IMessage, IEquatable<ProSBSectDenfenseCharInfo4Export>, IDeepCloneable<ProSBSectDenfenseCharInfo4Export>
{
	private static readonly MessageParser<ProSBSectDenfenseCharInfo4Export> _parser = new MessageParser<ProSBSectDenfenseCharInfo4Export>(() => new ProSBSectDenfenseCharInfo4Export());

	private UnknownFieldSet _unknownFields;

	public const int CharIdFieldNumber = 1;

	private int CharId_;

	public const int LevelFieldNumber = 2;

	private int Level_;

	public const int StarFieldNumber = 3;

	private int Star_;

	public const int PositionFieldNumber = 4;

	private ProGrid2D Position_;

	public const int ActionValueFieldNumber = 5;

	private int ActionValue_;

	public const int TacticIdFieldNumber = 6;

	private int TacticId_;

	[DebuggerNonUserCode]
	public static MessageParser<ProSBSectDenfenseCharInfo4Export> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SelfBuildSectReflection.Descriptor.MessageTypes.get_Item(68);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int CharId
	{
		get
		{
			return CharId_;
		}
		set
		{
			CharId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Level
	{
		get
		{
			return Level_;
		}
		set
		{
			Level_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Star
	{
		get
		{
			return Star_;
		}
		set
		{
			Star_ = value;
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
	public int TacticId
	{
		get
		{
			return TacticId_;
		}
		set
		{
			TacticId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProSBSectDenfenseCharInfo4Export()
	{
	}

	[DebuggerNonUserCode]
	public ProSBSectDenfenseCharInfo4Export(ProSBSectDenfenseCharInfo4Export p1)
		: this()
	{
		CharId_ = p1.CharId_;
		Level_ = p1.Level_;
		Star_ = p1.Star_;
		Position_ = ((p1.Position_ != null) ? p1.Position_.Clone() : null);
		ActionValue_ = p1.ActionValue_;
		TacticId_ = p1.TacticId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProSBSectDenfenseCharInfo4Export Clone()
	{
		return new ProSBSectDenfenseCharInfo4Export(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProSBSectDenfenseCharInfo4Export);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProSBSectDenfenseCharInfo4Export p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (CharId != p1.CharId)
		{
			return false;
		}
		if (Level != p1.Level)
		{
			return false;
		}
		if (Star != p1.Star)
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
		if (TacticId != p1.TacticId)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (CharId != 0)
		{
			num ^= CharId.GetHashCode();
		}
		if (Level != 0)
		{
			num ^= Level.GetHashCode();
		}
		if (Star != 0)
		{
			num ^= Star.GetHashCode();
		}
		if (Position_ != null)
		{
			num ^= Position.GetHashCode();
		}
		if (ActionValue != 0)
		{
			num ^= ActionValue.GetHashCode();
		}
		if (TacticId != 0)
		{
			num ^= TacticId.GetHashCode();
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
		if (CharId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(CharId);
		}
		if (Level != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(Level);
		}
		if (Star != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(Star);
		}
		if (Position_ != null)
		{
			p1.WriteRawTag(34);
			p1.WriteMessage(Position);
		}
		if (ActionValue != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(ActionValue);
		}
		if (TacticId != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(TacticId);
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
		if (CharId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CharId);
		}
		if (Level != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Level);
		}
		if (Star != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Star);
		}
		if (Position_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(Position);
		}
		if (ActionValue != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ActionValue);
		}
		if (TacticId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TacticId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProSBSectDenfenseCharInfo4Export p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.CharId != 0)
		{
			CharId = p1.CharId;
		}
		if (p1.Level != 0)
		{
			Level = p1.Level;
		}
		if (p1.Star != 0)
		{
			Star = p1.Star;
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
		if (p1.TacticId != 0)
		{
			TacticId = p1.TacticId;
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
				CharId = p1.ReadInt32();
				break;
			case 16u:
				Level = p1.ReadInt32();
				break;
			case 24u:
				Star = p1.ReadInt32();
				break;
			case 34u:
				if (Position_ == null)
				{
					Position_ = new ProGrid2D();
				}
				p1.ReadMessage(Position_);
				break;
			case 40u:
				ActionValue = p1.ReadInt32();
				break;
			case 48u:
				TacticId = p1.ReadInt32();
				break;
			}
		}
	}
}
