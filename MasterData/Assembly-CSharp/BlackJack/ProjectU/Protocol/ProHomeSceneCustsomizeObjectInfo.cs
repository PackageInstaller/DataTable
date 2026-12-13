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
	public ProHomeSceneCustsomizeObjectInfo(ProHomeSceneCustsomizeObjectInfo _1)
		: this()
	{
		CustomizeObjectType_ = _1.CustomizeObjectType_;
		CustomizeObjectId_ = _1.CustomizeObjectId_;
		HasGift_ = _1.HasGift_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProHomeSceneCustsomizeObjectInfo Clone()
	{
		return new ProHomeSceneCustsomizeObjectInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProHomeSceneCustsomizeObjectInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProHomeSceneCustsomizeObjectInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (CustomizeObjectType != _1.CustomizeObjectType)
		{
			return false;
		}
		if (CustomizeObjectId != _1.CustomizeObjectId)
		{
			return false;
		}
		if (HasGift != _1.HasGift)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (CustomizeObjectType != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(CustomizeObjectType);
		}
		if (CustomizeObjectId != 0L)
		{
			_1.WriteRawTag(16);
			_1.WriteInt64(CustomizeObjectId);
		}
		if (HasGift)
		{
			_1.WriteRawTag(24);
			_1.WriteBool(HasGift);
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
	public void MergeFrom(ProHomeSceneCustsomizeObjectInfo _1)
	{
		if (_1 != null)
		{
			if (_1.CustomizeObjectType != 0)
			{
				CustomizeObjectType = _1.CustomizeObjectType;
			}
			if (_1.CustomizeObjectId != 0L)
			{
				CustomizeObjectId = _1.CustomizeObjectId;
			}
			if (_1.HasGift)
			{
				HasGift = _1.HasGift;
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
				CustomizeObjectType = _1.ReadInt32();
				break;
			case 16u:
				CustomizeObjectId = _1.ReadInt64();
				break;
			case 24u:
				HasGift = _1.ReadBool();
				break;
			}
		}
	}
}
