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
	public ConfigDataMountainModelInfo(ConfigDataMountainModelInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		TouchType_ = p1.TouchType_;
		DistroyAfterTouch_ = p1.DistroyAfterTouch_;
		Height_ = p1.Height_;
		Depth_ = p1.Depth_;
		Offset_ = p1.Offset_;
		RotX_ = p1.RotX_;
		RotY_ = p1.RotY_;
		RotZ_ = p1.RotZ_;
		ResPath_ = p1.ResPath_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataMountainModelInfo Clone()
	{
		return new ConfigDataMountainModelInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataMountainModelInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataMountainModelInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (ID != p1.ID)
		{
			return false;
		}
		if (TouchType != p1.TouchType)
		{
			return false;
		}
		if (DistroyAfterTouch != p1.DistroyAfterTouch)
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(Height, p1.Height))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(Depth, p1.Depth))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(Offset, p1.Offset))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(RotX, p1.RotX))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(RotY, p1.RotY))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(RotZ, p1.RotZ))
		{
			return false;
		}
		if (ResPath != p1.ResPath)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		if (TouchType != MountainTouchMotionType.MountainTouchMotionType_None)
		{
			p1.WriteRawTag(24);
			p1.WriteEnum((int)TouchType);
		}
		if (DistroyAfterTouch)
		{
			p1.WriteRawTag(32);
			p1.WriteBool(DistroyAfterTouch);
		}
		if (Height != 0f)
		{
			p1.WriteRawTag(45);
			p1.WriteFloat(Height);
		}
		if (Depth != 0f)
		{
			p1.WriteRawTag(53);
			p1.WriteFloat(Depth);
		}
		if (Offset != 0f)
		{
			p1.WriteRawTag(61);
			p1.WriteFloat(Offset);
		}
		if (RotX != 0f)
		{
			p1.WriteRawTag(69);
			p1.WriteFloat(RotX);
		}
		if (RotY != 0f)
		{
			p1.WriteRawTag(77);
			p1.WriteFloat(RotY);
		}
		if (RotZ != 0f)
		{
			p1.WriteRawTag(85);
			p1.WriteFloat(RotZ);
		}
		if (ResPath.Length != 0)
		{
			p1.WriteRawTag(90);
			p1.WriteString(ResPath);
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
	public void MergeFrom(ConfigDataMountainModelInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.TouchType != MountainTouchMotionType.MountainTouchMotionType_None)
			{
				TouchType = p1.TouchType;
			}
			if (p1.DistroyAfterTouch)
			{
				DistroyAfterTouch = p1.DistroyAfterTouch;
			}
			if (p1.Height != 0f)
			{
				Height = p1.Height;
			}
			if (p1.Depth != 0f)
			{
				Depth = p1.Depth;
			}
			if (p1.Offset != 0f)
			{
				Offset = p1.Offset;
			}
			if (p1.RotX != 0f)
			{
				RotX = p1.RotX;
			}
			if (p1.RotY != 0f)
			{
				RotY = p1.RotY;
			}
			if (p1.RotZ != 0f)
			{
				RotZ = p1.RotZ;
			}
			if (p1.ResPath.Length != 0)
			{
				ResPath = p1.ResPath;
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
			case 16u:
				ID = p1.ReadInt32();
				break;
			case 24u:
				TouchType_ = (MountainTouchMotionType)p1.ReadEnum();
				break;
			case 32u:
				DistroyAfterTouch = p1.ReadBool();
				break;
			case 45u:
				Height = p1.ReadFloat();
				break;
			case 53u:
				Depth = p1.ReadFloat();
				break;
			case 61u:
				Offset = p1.ReadFloat();
				break;
			case 69u:
				RotX = p1.ReadFloat();
				break;
			case 77u:
				RotY = p1.ReadFloat();
				break;
			case 85u:
				RotZ = p1.ReadFloat();
				break;
			case 90u:
				ResPath = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
