using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class BattleSceneObjectInfo : IMessage<BattleSceneObjectInfo>, IMessage, IEquatable<BattleSceneObjectInfo>, IDeepCloneable<BattleSceneObjectInfo>
{
	private static readonly MessageParser<BattleSceneObjectInfo> _parser = new MessageParser<BattleSceneObjectInfo>(() => new BattleSceneObjectInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 1;

	private int ID_;

	public const int SceneObjectIDFieldNumber = 2;

	private int SceneObjectID_;

	public const int PosXFieldNumber = 3;

	private float PosX_;

	public const int PosYFieldNumber = 4;

	private float PosY_;

	public const int PosZFieldNumber = 5;

	private float PosZ_;

	public const int DirXFieldNumber = 6;

	private float DirX_;

	public const int DirYFieldNumber = 7;

	private float DirY_;

	public const int DirZFieldNumber = 8;

	private float DirZ_;

	public const int ScaleFieldNumber = 9;

	private float Scale_;

	[DebuggerNonUserCode]
	public static MessageParser<BattleSceneObjectInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SubDataDefineReflection.Descriptor.MessageTypes.get_Item(27);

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
	public int SceneObjectID
	{
		get
		{
			return SceneObjectID_;
		}
		set
		{
			SceneObjectID_ = value;
		}
	}

	[DebuggerNonUserCode]
	public float PosX
	{
		get
		{
			return PosX_;
		}
		set
		{
			PosX_ = value;
		}
	}

	[DebuggerNonUserCode]
	public float PosY
	{
		get
		{
			return PosY_;
		}
		set
		{
			PosY_ = value;
		}
	}

	[DebuggerNonUserCode]
	public float PosZ
	{
		get
		{
			return PosZ_;
		}
		set
		{
			PosZ_ = value;
		}
	}

	[DebuggerNonUserCode]
	public float DirX
	{
		get
		{
			return DirX_;
		}
		set
		{
			DirX_ = value;
		}
	}

	[DebuggerNonUserCode]
	public float DirY
	{
		get
		{
			return DirY_;
		}
		set
		{
			DirY_ = value;
		}
	}

	[DebuggerNonUserCode]
	public float DirZ
	{
		get
		{
			return DirZ_;
		}
		set
		{
			DirZ_ = value;
		}
	}

	[DebuggerNonUserCode]
	public float Scale
	{
		get
		{
			return Scale_;
		}
		set
		{
			Scale_ = value;
		}
	}

	[DebuggerNonUserCode]
	public BattleSceneObjectInfo()
	{
	}

	[DebuggerNonUserCode]
	public BattleSceneObjectInfo(BattleSceneObjectInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		SceneObjectID_ = p1.SceneObjectID_;
		PosX_ = p1.PosX_;
		PosY_ = p1.PosY_;
		PosZ_ = p1.PosZ_;
		DirX_ = p1.DirX_;
		DirY_ = p1.DirY_;
		DirZ_ = p1.DirZ_;
		Scale_ = p1.Scale_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public BattleSceneObjectInfo Clone()
	{
		return new BattleSceneObjectInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as BattleSceneObjectInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(BattleSceneObjectInfo p1)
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
		if (SceneObjectID != p1.SceneObjectID)
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(PosX, p1.PosX))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(PosY, p1.PosY))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(PosZ, p1.PosZ))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(DirX, p1.DirX))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(DirY, p1.DirY))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(DirZ, p1.DirZ))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(Scale, p1.Scale))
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
		if (SceneObjectID != 0)
		{
			num ^= SceneObjectID.GetHashCode();
		}
		if (PosX != 0f)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(PosX);
		}
		if (PosY != 0f)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(PosY);
		}
		if (PosZ != 0f)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(PosZ);
		}
		if (DirX != 0f)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(DirX);
		}
		if (DirY != 0f)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(DirY);
		}
		if (DirZ != 0f)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(DirZ);
		}
		if (Scale != 0f)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(Scale);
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
			p1.WriteRawTag(8);
			p1.WriteInt32(ID);
		}
		if (SceneObjectID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(SceneObjectID);
		}
		if (PosX != 0f)
		{
			p1.WriteRawTag(29);
			p1.WriteFloat(PosX);
		}
		if (PosY != 0f)
		{
			p1.WriteRawTag(37);
			p1.WriteFloat(PosY);
		}
		if (PosZ != 0f)
		{
			p1.WriteRawTag(45);
			p1.WriteFloat(PosZ);
		}
		if (DirX != 0f)
		{
			p1.WriteRawTag(53);
			p1.WriteFloat(DirX);
		}
		if (DirY != 0f)
		{
			p1.WriteRawTag(61);
			p1.WriteFloat(DirY);
		}
		if (DirZ != 0f)
		{
			p1.WriteRawTag(69);
			p1.WriteFloat(DirZ);
		}
		if (Scale != 0f)
		{
			p1.WriteRawTag(77);
			p1.WriteFloat(Scale);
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
		if (SceneObjectID != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SceneObjectID);
		}
		if (PosX != 0f)
		{
			num += 5;
		}
		if (PosY != 0f)
		{
			num += 5;
		}
		if (PosZ != 0f)
		{
			num += 5;
		}
		if (DirX != 0f)
		{
			num += 5;
		}
		if (DirY != 0f)
		{
			num += 5;
		}
		if (DirZ != 0f)
		{
			num += 5;
		}
		if (Scale != 0f)
		{
			num += 5;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(BattleSceneObjectInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.SceneObjectID != 0)
			{
				SceneObjectID = p1.SceneObjectID;
			}
			if (p1.PosX != 0f)
			{
				PosX = p1.PosX;
			}
			if (p1.PosY != 0f)
			{
				PosY = p1.PosY;
			}
			if (p1.PosZ != 0f)
			{
				PosZ = p1.PosZ;
			}
			if (p1.DirX != 0f)
			{
				DirX = p1.DirX;
			}
			if (p1.DirY != 0f)
			{
				DirY = p1.DirY;
			}
			if (p1.DirZ != 0f)
			{
				DirZ = p1.DirZ;
			}
			if (p1.Scale != 0f)
			{
				Scale = p1.Scale;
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
				ID = p1.ReadInt32();
				break;
			case 16u:
				SceneObjectID = p1.ReadInt32();
				break;
			case 29u:
				PosX = p1.ReadFloat();
				break;
			case 37u:
				PosY = p1.ReadFloat();
				break;
			case 45u:
				PosZ = p1.ReadFloat();
				break;
			case 53u:
				DirX = p1.ReadFloat();
				break;
			case 61u:
				DirY = p1.ReadFloat();
				break;
			case 69u:
				DirZ = p1.ReadFloat();
				break;
			case 77u:
				Scale = p1.ReadFloat();
				break;
			}
		}
	}
}
