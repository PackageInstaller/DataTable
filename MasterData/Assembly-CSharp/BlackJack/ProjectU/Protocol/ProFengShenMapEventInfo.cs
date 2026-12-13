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
	public ProFengShenMapEventInfo(ProFengShenMapEventInfo _1)
		: this()
	{
		Id_ = _1.Id_;
		Location_ = _1.Location_;
		IsFinished_ = _1.IsFinished_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProFengShenMapEventInfo Clone()
	{
		return new ProFengShenMapEventInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProFengShenMapEventInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProFengShenMapEventInfo _1)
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
		if (Location != _1.Location)
		{
			return false;
		}
		if (IsFinished != _1.IsFinished)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (Id != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Id);
		}
		if (Location != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(Location);
		}
		if (IsFinished)
		{
			_1.WriteRawTag(24);
			_1.WriteBool(IsFinished);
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
	public void MergeFrom(ProFengShenMapEventInfo _1)
	{
		if (_1 != null)
		{
			if (_1.Id != 0)
			{
				Id = _1.Id;
			}
			if (_1.Location != 0)
			{
				Location = _1.Location;
			}
			if (_1.IsFinished)
			{
				IsFinished = _1.IsFinished;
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
				Location = _1.ReadInt32();
				break;
			case 24u:
				IsFinished = _1.ReadBool();
				break;
			}
		}
	}
}
