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
	public ProWorldInfo(ProWorldInfo p1)
		: this()
	{
		Id_ = p1.Id_;
		PlayerStayWayPointId_ = p1.PlayerStayWayPointId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProWorldInfo Clone()
	{
		return new ProWorldInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProWorldInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProWorldInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Id != p1.Id)
		{
			return false;
		}
		if (PlayerStayWayPointId != p1.PlayerStayWayPointId)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (Id != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Id);
		}
		if (PlayerStayWayPointId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(PlayerStayWayPointId);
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
	public void MergeFrom(ProWorldInfo p1)
	{
		if (p1 != null)
		{
			if (p1.Id != 0)
			{
				Id = p1.Id;
			}
			if (p1.PlayerStayWayPointId != 0)
			{
				PlayerStayWayPointId = p1.PlayerStayWayPointId;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
		}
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
				Id = p1.ReadInt32();
				break;
			case 16u:
				PlayerStayWayPointId = p1.ReadInt32();
				break;
			}
		}
	}
}
