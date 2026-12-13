using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataMountainModelInfo : IMessage<ConfigDataMountainModelInfo>, IMessage, IEquatable<ConfigDataMountainModelInfo>, IDeepCloneable<ConfigDataMountainModelInfo>
{
	private static readonly MessageParser<ConfigDataMountainModelInfo> _parser = new MessageParser<ConfigDataMountainModelInfo>(() => new ConfigDataMountainModelInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int TouchTypeFieldNumber = 3;

	private MountainTouchMotionType TouchType_;

	public const int DistroyAfterTouchFieldNumber = 4;

	private bool DistroyAfterTouch_;

	public const int HeightFieldNumber = 5;

	private float Height_;

	public const int DepthFieldNumber = 6;

	private float Depth_;

	public const int OffsetFieldNumber = 7;

	private float Offset_;

	public const int RotXFieldNumber = 8;

	private float RotX_;

	public const int RotYFieldNumber = 9;

	private float RotY_;

	public const int RotZFieldNumber = 10;

	private float RotZ_;

	public const int ResPathFieldNumber = 11;

	private string ResPath_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataMountainModelInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataMountainModelInfoReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int ID
	{
		get
		{
			return ID_;
		}
		set
		{
			ID_ = value;
		}
	}

	[DebuggerNonUserCode]
	public MountainTouchMotionType TouchType
	{
		get
		{
			return TouchType_;
		}
		set
		{
			TouchType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool DistroyAfterTouch
	{
		get
		{
			return DistroyAfterTouch_;
		}
		set
		{
			DistroyAfterTouch_ = value;
		}
	}

	[DebuggerNonUserCode]
	public float Height
	{
		get
		{
			return Height_;
		}
		set
		{
			Height_ = value;
		}
	}

	[DebuggerNonUserCode]
	public float Depth
	{
		get
		{
			return Depth_;
		}
		set
		{
			Depth_ = value;
		}
	}

	[DebuggerNonUserCode]
	public float Offset
	{
		get
		{
			return Offset_;
		}
		set
		{
			Offset_ = value;
		}
	}

	[DebuggerNonUserCode]
	public float RotX
	{
		get
		{
			return RotX_;
		}
		set
		{
			RotX_ = value;
		}
	}

	[DebuggerNonUserCode]
	public float RotY
	{
		get
		{
			return RotY_;
		}
		set
		{
			RotY_ = value;
		}
	}

	[DebuggerNonUserCode]
	public float RotZ
	{
		get
		{
			return RotZ_;
		}
		set
		{
			RotZ_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string ResPath
	{
		get
		{
			return ResPath_;
		}
		set
		{
			ResPath_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataMountainModelInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataMountainModelInfo(ConfigDataMountainModelInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		TouchType_ = _1.TouchType_;
		DistroyAfterTouch_ = _1.DistroyAfterTouch_;
		Height_ = _1.Height_;
		Depth_ = _1.Depth_;
		Offset_ = _1.Offset_;
		RotX_ = _1.RotX_;
		RotY_ = _1.RotY_;
		RotZ_ = _1.RotZ_;
		ResPath_ = _1.ResPath_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataMountainModelInfo Clone()
	{
		return new ConfigDataMountainModelInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataMountainModelInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataMountainModelInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (ID != _1.ID)
		{
			return false;
		}
		if (TouchType != _1.TouchType)
		{
			return false;
		}
		if (DistroyAfterTouch != _1.DistroyAfterTouch)
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(Height, _1.Height))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(Depth, _1.Depth))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(Offset, _1.Offset))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(RotX, _1.RotX))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(RotY, _1.RotY))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(RotZ, _1.RotZ))
		{
			return false;
		}
		if (ResPath != _1.ResPath)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ID != 0)
		{
			num ^= ID.GetHashCode();
		}
		if (TouchType != MountainTouchMotionType.MountainTouchMotionType_None)
		{
			num ^= TouchType.GetHashCode();
		}
		if (DistroyAfterTouch)
		{
			num ^= DistroyAfterTouch.GetHashCode();
		}
		if (Height != 0f)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(Height);
		}
		if (Depth != 0f)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(Depth);
		}
		if (Offset != 0f)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(Offset);
		}
		if (RotX != 0f)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(RotX);
		}
		if (RotY != 0f)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(RotY);
		}
		if (RotZ != 0f)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(RotZ);
		}
		if (ResPath.Length != 0)
		{
			num ^= ResPath.GetHashCode();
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
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (TouchType != MountainTouchMotionType.MountainTouchMotionType_None)
		{
			_1.WriteRawTag(24);
			_1.WriteEnum((int)TouchType);
		}
		if (DistroyAfterTouch)
		{
			_1.WriteRawTag(32);
			_1.WriteBool(DistroyAfterTouch);
		}
		if (Height != 0f)
		{
			_1.WriteRawTag(45);
			_1.WriteFloat(Height);
		}
		if (Depth != 0f)
		{
			_1.WriteRawTag(53);
			_1.WriteFloat(Depth);
		}
		if (Offset != 0f)
		{
			_1.WriteRawTag(61);
			_1.WriteFloat(Offset);
		}
		if (RotX != 0f)
		{
			_1.WriteRawTag(69);
			_1.WriteFloat(RotX);
		}
		if (RotY != 0f)
		{
			_1.WriteRawTag(77);
			_1.WriteFloat(RotY);
		}
		if (RotZ != 0f)
		{
			_1.WriteRawTag(85);
			_1.WriteFloat(RotZ);
		}
		if (ResPath.Length != 0)
		{
			_1.WriteRawTag(90);
			_1.WriteString(ResPath);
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
		if (ID != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ID);
		}
		if (TouchType != MountainTouchMotionType.MountainTouchMotionType_None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)TouchType);
		}
		if (DistroyAfterTouch)
		{
			num += 2;
		}
		if (Height != 0f)
		{
			num += 5;
		}
		if (Depth != 0f)
		{
			num += 5;
		}
		if (Offset != 0f)
		{
			num += 5;
		}
		if (RotX != 0f)
		{
			num += 5;
		}
		if (RotY != 0f)
		{
			num += 5;
		}
		if (RotZ != 0f)
		{
			num += 5;
		}
		if (ResPath.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ResPath);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataMountainModelInfo _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.TouchType != MountainTouchMotionType.MountainTouchMotionType_None)
			{
				TouchType = _1.TouchType;
			}
			if (_1.DistroyAfterTouch)
			{
				DistroyAfterTouch = _1.DistroyAfterTouch;
			}
			if (_1.Height != 0f)
			{
				Height = _1.Height;
			}
			if (_1.Depth != 0f)
			{
				Depth = _1.Depth;
			}
			if (_1.Offset != 0f)
			{
				Offset = _1.Offset;
			}
			if (_1.RotX != 0f)
			{
				RotX = _1.RotX;
			}
			if (_1.RotY != 0f)
			{
				RotY = _1.RotY;
			}
			if (_1.RotZ != 0f)
			{
				RotZ = _1.RotZ;
			}
			if (_1.ResPath.Length != 0)
			{
				ResPath = _1.ResPath;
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
			case 16u:
				ID = _1.ReadInt32();
				break;
			case 24u:
				TouchType_ = (MountainTouchMotionType)_1.ReadEnum();
				break;
			case 32u:
				DistroyAfterTouch = _1.ReadBool();
				break;
			case 45u:
				Height = _1.ReadFloat();
				break;
			case 53u:
				Depth = _1.ReadFloat();
				break;
			case 61u:
				Offset = _1.ReadFloat();
				break;
			case 69u:
				RotX = _1.ReadFloat();
				break;
			case 77u:
				RotY = _1.ReadFloat();
				break;
			case 85u:
				RotZ = _1.ReadFloat();
				break;
			case 90u:
				ResPath = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
