using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class SouShenSaveExploreClientDataReq : IMessage<SouShenSaveExploreClientDataReq>, IMessage, IEquatable<SouShenSaveExploreClientDataReq>, IDeepCloneable<SouShenSaveExploreClientDataReq>
{
	private static readonly MessageParser<SouShenSaveExploreClientDataReq> _parser = new MessageParser<SouShenSaveExploreClientDataReq>(() => new SouShenSaveExploreClientDataReq());

	private UnknownFieldSet _unknownFields;

	public const int AreaIdFieldNumber = 1;

	private int AreaId_;

	public const int PlaceIdFieldNumber = 2;

	private int PlaceId_;

	public const int XFieldNumber = 3;

	private float X_;

	public const int YFieldNumber = 4;

	private float Y_;

	public const int ZFieldNumber = 5;

	private float Z_;

	public const int TimeFieldNumber = 6;

	private long Time_;

	[DebuggerNonUserCode]
	public static MessageParser<SouShenSaveExploreClientDataReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SouShenReflection.Descriptor.MessageTypes.get_Item(51);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int AreaId
	{
		get
		{
			return AreaId_;
		}
		set
		{
			AreaId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int PlaceId
	{
		get
		{
			return PlaceId_;
		}
		set
		{
			PlaceId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public float X
	{
		get
		{
			return X_;
		}
		set
		{
			X_ = value;
		}
	}

	[DebuggerNonUserCode]
	public float Y
	{
		get
		{
			return Y_;
		}
		set
		{
			Y_ = value;
		}
	}

	[DebuggerNonUserCode]
	public float Z
	{
		get
		{
			return Z_;
		}
		set
		{
			Z_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long Time
	{
		get
		{
			return Time_;
		}
		set
		{
			Time_ = value;
		}
	}

	[DebuggerNonUserCode]
	public SouShenSaveExploreClientDataReq()
	{
	}

	[DebuggerNonUserCode]
	public SouShenSaveExploreClientDataReq(SouShenSaveExploreClientDataReq p1)
		: this()
	{
		AreaId_ = p1.AreaId_;
		PlaceId_ = p1.PlaceId_;
		X_ = p1.X_;
		Y_ = p1.Y_;
		Z_ = p1.Z_;
		Time_ = p1.Time_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SouShenSaveExploreClientDataReq Clone()
	{
		return new SouShenSaveExploreClientDataReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as SouShenSaveExploreClientDataReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(SouShenSaveExploreClientDataReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (AreaId != p1.AreaId)
		{
			return false;
		}
		if (PlaceId != p1.PlaceId)
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(X, p1.X))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(Y, p1.Y))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(Z, p1.Z))
		{
			return false;
		}
		if (Time != p1.Time)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (AreaId != 0)
		{
			num ^= AreaId.GetHashCode();
		}
		if (PlaceId != 0)
		{
			num ^= PlaceId.GetHashCode();
		}
		if (X != 0f)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(X);
		}
		if (Y != 0f)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(Y);
		}
		if (Z != 0f)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(Z);
		}
		if (Time != 0L)
		{
			num ^= Time.GetHashCode();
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
		if (AreaId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(AreaId);
		}
		if (PlaceId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(PlaceId);
		}
		if (X != 0f)
		{
			p1.WriteRawTag(29);
			p1.WriteFloat(X);
		}
		if (Y != 0f)
		{
			p1.WriteRawTag(37);
			p1.WriteFloat(Y);
		}
		if (Z != 0f)
		{
			p1.WriteRawTag(45);
			p1.WriteFloat(Z);
		}
		if (Time != 0L)
		{
			p1.WriteRawTag(48);
			p1.WriteInt64(Time);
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
		if (AreaId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(AreaId);
		}
		if (PlaceId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PlaceId);
		}
		if (X != 0f)
		{
			num += 5;
		}
		if (Y != 0f)
		{
			num += 5;
		}
		if (Z != 0f)
		{
			num += 5;
		}
		if (Time != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(Time);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SouShenSaveExploreClientDataReq p1)
	{
		if (p1 != null)
		{
			if (p1.AreaId != 0)
			{
				AreaId = p1.AreaId;
			}
			if (p1.PlaceId != 0)
			{
				PlaceId = p1.PlaceId;
			}
			if (p1.X != 0f)
			{
				X = p1.X;
			}
			if (p1.Y != 0f)
			{
				Y = p1.Y;
			}
			if (p1.Z != 0f)
			{
				Z = p1.Z;
			}
			if (p1.Time != 0L)
			{
				Time = p1.Time;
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
				AreaId = p1.ReadInt32();
				break;
			case 16u:
				PlaceId = p1.ReadInt32();
				break;
			case 29u:
				X = p1.ReadFloat();
				break;
			case 37u:
				Y = p1.ReadFloat();
				break;
			case 45u:
				Z = p1.ReadFloat();
				break;
			case 48u:
				Time = p1.ReadInt64();
				break;
			}
		}
	}
}
