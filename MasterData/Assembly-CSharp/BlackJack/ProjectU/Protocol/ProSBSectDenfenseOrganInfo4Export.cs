using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProSBSectDenfenseOrganInfo4Export : IMessage<ProSBSectDenfenseOrganInfo4Export>, IMessage, IEquatable<ProSBSectDenfenseOrganInfo4Export>, IDeepCloneable<ProSBSectDenfenseOrganInfo4Export>
{
	private static readonly MessageParser<ProSBSectDenfenseOrganInfo4Export> _parser = new MessageParser<ProSBSectDenfenseOrganInfo4Export>(() => new ProSBSectDenfenseOrganInfo4Export());

	private UnknownFieldSet _unknownFields;

	public const int IdFieldNumber = 1;

	private int Id_;

	public const int PositionFieldNumber = 2;

	private ProGrid2D Position_;

	public const int LevelFieldNumber = 3;

	private int Level_;

	[DebuggerNonUserCode]
	public static MessageParser<ProSBSectDenfenseOrganInfo4Export> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SelfBuildSectReflection.Descriptor.MessageTypes.get_Item(69);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Id
	{
		get
		{
			return Id_;
		}
		set
		{
			Id_ = value;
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
	public ProSBSectDenfenseOrganInfo4Export()
	{
	}

	[DebuggerNonUserCode]
	public ProSBSectDenfenseOrganInfo4Export(ProSBSectDenfenseOrganInfo4Export _1)
		: this()
	{
		Id_ = _1.Id_;
		Position_ = ((_1.Position_ != null) ? _1.Position_.Clone() : null);
		Level_ = _1.Level_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProSBSectDenfenseOrganInfo4Export Clone()
	{
		return new ProSBSectDenfenseOrganInfo4Export(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProSBSectDenfenseOrganInfo4Export);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProSBSectDenfenseOrganInfo4Export _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Id != _1.Id)
		{
			return false;
		}
		if (!object.Equals(Position, _1.Position))
		{
			return false;
		}
		if (Level != _1.Level)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Id != 0)
		{
			num ^= Id.GetHashCode();
		}
		if (Position_ != null)
		{
			num ^= Position.GetHashCode();
		}
		if (Level != 0)
		{
			num ^= Level.GetHashCode();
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
		if (Id != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Id);
		}
		if (Position_ != null)
		{
			_1.WriteRawTag(18);
			_1.WriteMessage(Position);
		}
		if (Level != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(Level);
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
		if (Id != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Id);
		}
		if (Position_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(Position);
		}
		if (Level != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Level);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProSBSectDenfenseOrganInfo4Export _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.Id != 0)
		{
			Id = _1.Id;
		}
		if (_1.Position_ != null)
		{
			if (Position_ == null)
			{
				Position_ = new ProGrid2D();
			}
			Position.MergeFrom(_1.Position);
		}
		if (_1.Level != 0)
		{
			Level = _1.Level;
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
				Id = _1.ReadInt32();
				break;
			case 18u:
				if (Position_ == null)
				{
					Position_ = new ProGrid2D();
				}
				_1.ReadMessage(Position_);
				break;
			case 24u:
				Level = _1.ReadInt32();
				break;
			}
		}
	}
}
