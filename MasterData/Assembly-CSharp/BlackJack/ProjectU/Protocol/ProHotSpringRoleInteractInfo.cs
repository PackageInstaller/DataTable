using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProHotSpringRoleInteractInfo : IMessage<ProHotSpringRoleInteractInfo>, IMessage, IEquatable<ProHotSpringRoleInteractInfo>, IDeepCloneable<ProHotSpringRoleInteractInfo>
{
	private static readonly MessageParser<ProHotSpringRoleInteractInfo> _parser = new MessageParser<ProHotSpringRoleInteractInfo>(() => new ProHotSpringRoleInteractInfo());

	private UnknownFieldSet _unknownFields;

	public const int RoleIdFieldNumber = 1;

	private int RoleId_;

	public const int HeartCountFieldNumber = 2;

	private int HeartCount_;

	public const int FinishWishCountFieldNumber = 3;

	private int FinishWishCount_;

	public const int FinishTimeLimitWishCountFieldNumber = 4;

	private int FinishTimeLimitWishCount_;

	public const int FeelingFieldNumber = 5;

	private int Feeling_;

	[DebuggerNonUserCode]
	public static MessageParser<ProHotSpringRoleInteractInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => HotSpringReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int RoleId
	{
		get
		{
			return RoleId_;
		}
		set
		{
			RoleId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int HeartCount
	{
		get
		{
			return HeartCount_;
		}
		set
		{
			HeartCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int FinishWishCount
	{
		get
		{
			return FinishWishCount_;
		}
		set
		{
			FinishWishCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int FinishTimeLimitWishCount
	{
		get
		{
			return FinishTimeLimitWishCount_;
		}
		set
		{
			FinishTimeLimitWishCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Feeling
	{
		get
		{
			return Feeling_;
		}
		set
		{
			Feeling_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProHotSpringRoleInteractInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProHotSpringRoleInteractInfo(ProHotSpringRoleInteractInfo _1)
		: this()
	{
		RoleId_ = _1.RoleId_;
		HeartCount_ = _1.HeartCount_;
		FinishWishCount_ = _1.FinishWishCount_;
		FinishTimeLimitWishCount_ = _1.FinishTimeLimitWishCount_;
		Feeling_ = _1.Feeling_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProHotSpringRoleInteractInfo Clone()
	{
		return new ProHotSpringRoleInteractInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProHotSpringRoleInteractInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProHotSpringRoleInteractInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (RoleId != _1.RoleId)
		{
			return false;
		}
		if (HeartCount != _1.HeartCount)
		{
			return false;
		}
		if (FinishWishCount != _1.FinishWishCount)
		{
			return false;
		}
		if (FinishTimeLimitWishCount != _1.FinishTimeLimitWishCount)
		{
			return false;
		}
		if (Feeling != _1.Feeling)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (RoleId != 0)
		{
			num ^= RoleId.GetHashCode();
		}
		if (HeartCount != 0)
		{
			num ^= HeartCount.GetHashCode();
		}
		if (FinishWishCount != 0)
		{
			num ^= FinishWishCount.GetHashCode();
		}
		if (FinishTimeLimitWishCount != 0)
		{
			num ^= FinishTimeLimitWishCount.GetHashCode();
		}
		if (Feeling != 0)
		{
			num ^= Feeling.GetHashCode();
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
		if (RoleId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(RoleId);
		}
		if (HeartCount != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(HeartCount);
		}
		if (FinishWishCount != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(FinishWishCount);
		}
		if (FinishTimeLimitWishCount != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(FinishTimeLimitWishCount);
		}
		if (Feeling != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(Feeling);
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
		if (RoleId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RoleId);
		}
		if (HeartCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(HeartCount);
		}
		if (FinishWishCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FinishWishCount);
		}
		if (FinishTimeLimitWishCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FinishTimeLimitWishCount);
		}
		if (Feeling != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Feeling);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProHotSpringRoleInteractInfo _1)
	{
		if (_1 != null)
		{
			if (_1.RoleId != 0)
			{
				RoleId = _1.RoleId;
			}
			if (_1.HeartCount != 0)
			{
				HeartCount = _1.HeartCount;
			}
			if (_1.FinishWishCount != 0)
			{
				FinishWishCount = _1.FinishWishCount;
			}
			if (_1.FinishTimeLimitWishCount != 0)
			{
				FinishTimeLimitWishCount = _1.FinishTimeLimitWishCount;
			}
			if (_1.Feeling != 0)
			{
				Feeling = _1.Feeling;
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
				RoleId = _1.ReadInt32();
				break;
			case 16u:
				HeartCount = _1.ReadInt32();
				break;
			case 24u:
				FinishWishCount = _1.ReadInt32();
				break;
			case 32u:
				FinishTimeLimitWishCount = _1.ReadInt32();
				break;
			case 40u:
				Feeling = _1.ReadInt32();
				break;
			}
		}
	}
}
