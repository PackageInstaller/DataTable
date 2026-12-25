using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProHomeSceneCustsomizeObjectInfo : IMessage<ProHomeSceneCustsomizeObjectInfo>, IMessage, IEquatable<ProHomeSceneCustsomizeObjectInfo>, IDeepCloneable<ProHomeSceneCustsomizeObjectInfo>
{
	private static readonly MessageParser<ProHomeSceneCustsomizeObjectInfo> _parser = new MessageParser<ProHomeSceneCustsomizeObjectInfo>(() => new ProHomeSceneCustsomizeObjectInfo());

	private UnknownFieldSet _unknownFields;

	public const int CustomizeObjectTypeFieldNumber = 1;

	private int CustomizeObjectType_;

	public const int CustomizeObjectIdFieldNumber = 2;

	private long CustomizeObjectId_;

	public const int HasGiftFieldNumber = 3;

	private bool HasGift_;

	[DebuggerNonUserCode]
	public static MessageParser<ProHomeSceneCustsomizeObjectInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(282);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int CustomizeObjectType
	{
		get
		{
			return CustomizeObjectType_;
		}
		set
		{
			CustomizeObjectType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long CustomizeObjectId
	{
		get
		{
			return CustomizeObjectId_;
		}
		set
		{
			CustomizeObjectId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool HasGift
	{
		get
		{
			return HasGift_;
		}
		set
		{
			HasGift_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProHomeSceneCustsomizeObjectInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProHomeSceneCustsomizeObjectInfo(ProHomeSceneCustsomizeObjectInfo p1)
		: this()
	{
		CustomizeObjectType_ = p1.CustomizeObjectType_;
		CustomizeObjectId_ = p1.CustomizeObjectId_;
		HasGift_ = p1.HasGift_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProHomeSceneCustsomizeObjectInfo Clone()
	{
		return new ProHomeSceneCustsomizeObjectInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProHomeSceneCustsomizeObjectInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProHomeSceneCustsomizeObjectInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (CustomizeObjectType != p1.CustomizeObjectType)
		{
			return false;
		}
		if (CustomizeObjectId != p1.CustomizeObjectId)
		{
			return false;
		}
		if (HasGift != p1.HasGift)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (CustomizeObjectType != 0)
		{
			num ^= CustomizeObjectType.GetHashCode();
		}
		if (CustomizeObjectId != 0L)
		{
			num ^= CustomizeObjectId.GetHashCode();
		}
		if (HasGift)
		{
			num ^= HasGift.GetHashCode();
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
		if (CustomizeObjectType != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(CustomizeObjectType);
		}
		if (CustomizeObjectId != 0L)
		{
			p1.WriteRawTag(16);
			p1.WriteInt64(CustomizeObjectId);
		}
		if (HasGift)
		{
			p1.WriteRawTag(24);
			p1.WriteBool(HasGift);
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
		if (CustomizeObjectType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CustomizeObjectType);
		}
		if (CustomizeObjectId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(CustomizeObjectId);
		}
		if (HasGift)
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
	public void MergeFrom(ProHomeSceneCustsomizeObjectInfo p1)
	{
		if (p1 != null)
		{
			if (p1.CustomizeObjectType != 0)
			{
				CustomizeObjectType = p1.CustomizeObjectType;
			}
			if (p1.CustomizeObjectId != 0L)
			{
				CustomizeObjectId = p1.CustomizeObjectId;
			}
			if (p1.HasGift)
			{
				HasGift = p1.HasGift;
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
				CustomizeObjectType = p1.ReadInt32();
				break;
			case 16u:
				CustomizeObjectId = p1.ReadInt64();
				break;
			case 24u:
				HasGift = p1.ReadBool();
				break;
			}
		}
	}
}
