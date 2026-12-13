using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProWorldInfo : IMessage<ProWorldInfo>, IMessage, IEquatable<ProWorldInfo>, IDeepCloneable<ProWorldInfo>
{
	private static readonly MessageParser<ProWorldInfo> _parser = new MessageParser<ProWorldInfo>(() => new ProWorldInfo());

	private UnknownFieldSet _unknownFields;

	public const int IdFieldNumber = 1;

	private int Id_;

	public const int PlayerStayWayPointIdFieldNumber = 2;

	private int PlayerStayWayPointId_;

	[DebuggerNonUserCode]
	public static MessageParser<ProWorldInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(138);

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
	public int PlayerStayWayPointId
	{
		get
		{
			return PlayerStayWayPointId_;
		}
		set
		{
			PlayerStayWayPointId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProWorldInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProWorldInfo(ProWorldInfo _1)
		: this()
	{
		Id_ = _1.Id_;
		PlayerStayWayPointId_ = _1.PlayerStayWayPointId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProWorldInfo Clone()
	{
		return new ProWorldInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProWorldInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProWorldInfo _1)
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
		if (PlayerStayWayPointId != _1.PlayerStayWayPointId)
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
		if (PlayerStayWayPointId != 0)
		{
			num ^= PlayerStayWayPointId.GetHashCode();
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
		if (PlayerStayWayPointId != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(PlayerStayWayPointId);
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
		if (PlayerStayWayPointId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PlayerStayWayPointId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProWorldInfo _1)
	{
		if (_1 != null)
		{
			if (_1.Id != 0)
			{
				Id = _1.Id;
			}
			if (_1.PlayerStayWayPointId != 0)
			{
				PlayerStayWayPointId = _1.PlayerStayWayPointId;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
		}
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
			case 16u:
				PlayerStayWayPointId = _1.ReadInt32();
				break;
			}
		}
	}
}
