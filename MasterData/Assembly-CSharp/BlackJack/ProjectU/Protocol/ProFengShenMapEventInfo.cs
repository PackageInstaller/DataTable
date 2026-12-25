using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProFengShenMapEventInfo : IMessage<ProFengShenMapEventInfo>, IMessage, IEquatable<ProFengShenMapEventInfo>, IDeepCloneable<ProFengShenMapEventInfo>
{
	private static readonly MessageParser<ProFengShenMapEventInfo> _parser = new MessageParser<ProFengShenMapEventInfo>(() => new ProFengShenMapEventInfo());

	private UnknownFieldSet _unknownFields;

	public const int IdFieldNumber = 1;

	private int Id_;

	public const int LocationFieldNumber = 2;

	private int Location_;

	public const int IsFinishedFieldNumber = 3;

	private bool IsFinished_;

	[DebuggerNonUserCode]
	public static MessageParser<ProFengShenMapEventInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => FengShenReflection.Descriptor.MessageTypes.get_Item(8);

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
	public int Location
	{
		get
		{
			return Location_;
		}
		set
		{
			Location_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IsFinished
	{
		get
		{
			return IsFinished_;
		}
		set
		{
			IsFinished_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProFengShenMapEventInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProFengShenMapEventInfo(ProFengShenMapEventInfo p1)
		: this()
	{
		Id_ = p1.Id_;
		Location_ = p1.Location_;
		IsFinished_ = p1.IsFinished_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProFengShenMapEventInfo Clone()
	{
		return new ProFengShenMapEventInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProFengShenMapEventInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProFengShenMapEventInfo p1)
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
		if (Location != p1.Location)
		{
			return false;
		}
		if (IsFinished != p1.IsFinished)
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
		if (Location != 0)
		{
			num ^= Location.GetHashCode();
		}
		if (IsFinished)
		{
			num ^= IsFinished.GetHashCode();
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
		if (Location != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(Location);
		}
		if (IsFinished)
		{
			p1.WriteRawTag(24);
			p1.WriteBool(IsFinished);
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
		if (Location != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Location);
		}
		if (IsFinished)
		{
			num += 2;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProFengShenMapEventInfo p1)
	{
		if (p1 != null)
		{
			if (p1.Id != 0)
			{
				Id = p1.Id;
			}
			if (p1.Location != 0)
			{
				Location = p1.Location;
			}
			if (p1.IsFinished)
			{
				IsFinished = p1.IsFinished;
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
				Location = p1.ReadInt32();
				break;
			case 24u:
				IsFinished = p1.ReadBool();
				break;
			}
		}
	}
}
