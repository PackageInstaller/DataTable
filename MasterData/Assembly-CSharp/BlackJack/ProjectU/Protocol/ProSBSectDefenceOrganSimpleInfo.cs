using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProSBSectDefenceOrganSimpleInfo : IMessage<ProSBSectDefenceOrganSimpleInfo>, IMessage, IEquatable<ProSBSectDefenceOrganSimpleInfo>, IDeepCloneable<ProSBSectDefenceOrganSimpleInfo>
{
	private static readonly MessageParser<ProSBSectDefenceOrganSimpleInfo> _parser = new MessageParser<ProSBSectDefenceOrganSimpleInfo>(() => new ProSBSectDefenceOrganSimpleInfo());

	private UnknownFieldSet _unknownFields;

	public const int IdFieldNumber = 1;

	private int Id_;

	public const int PositionFieldNumber = 2;

	private ProGrid2D Position_;

	[DebuggerNonUserCode]
	public static MessageParser<ProSBSectDefenceOrganSimpleInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SelfBuildSectReflection.Descriptor.MessageTypes.get_Item(56);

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
	public ProSBSectDefenceOrganSimpleInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProSBSectDefenceOrganSimpleInfo(ProSBSectDefenceOrganSimpleInfo _1)
		: this()
	{
		Id_ = _1.Id_;
		Position_ = ((_1.Position_ != null) ? _1.Position_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProSBSectDefenceOrganSimpleInfo Clone()
	{
		return new ProSBSectDefenceOrganSimpleInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProSBSectDefenceOrganSimpleInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProSBSectDefenceOrganSimpleInfo _1)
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
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProSBSectDefenceOrganSimpleInfo _1)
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
			}
		}
	}
}
