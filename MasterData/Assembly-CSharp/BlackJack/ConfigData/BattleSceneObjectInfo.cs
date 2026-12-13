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
	public BattleSceneObjectInfo(BattleSceneObjectInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		SceneObjectID_ = _1.SceneObjectID_;
		PosX_ = _1.PosX_;
		PosY_ = _1.PosY_;
		PosZ_ = _1.PosZ_;
		DirX_ = _1.DirX_;
		DirY_ = _1.DirY_;
		DirZ_ = _1.DirZ_;
		Scale_ = _1.Scale_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public BattleSceneObjectInfo Clone()
	{
		return new BattleSceneObjectInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as BattleSceneObjectInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(BattleSceneObjectInfo _1)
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
		if (SceneObjectID != _1.SceneObjectID)
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(PosX, _1.PosX))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(PosY, _1.PosY))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(PosZ, _1.PosZ))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(DirX, _1.DirX))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(DirY, _1.DirY))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(DirZ, _1.DirZ))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(Scale, _1.Scale))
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(ID);
		}
		if (SceneObjectID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(SceneObjectID);
		}
		if (PosX != 0f)
		{
			_1.WriteRawTag(29);
			_1.WriteFloat(PosX);
		}
		if (PosY != 0f)
		{
			_1.WriteRawTag(37);
			_1.WriteFloat(PosY);
		}
		if (PosZ != 0f)
		{
			_1.WriteRawTag(45);
			_1.WriteFloat(PosZ);
		}
		if (DirX != 0f)
		{
			_1.WriteRawTag(53);
			_1.WriteFloat(DirX);
		}
		if (DirY != 0f)
		{
			_1.WriteRawTag(61);
			_1.WriteFloat(DirY);
		}
		if (DirZ != 0f)
		{
			_1.WriteRawTag(69);
			_1.WriteFloat(DirZ);
		}
		if (Scale != 0f)
		{
			_1.WriteRawTag(77);
			_1.WriteFloat(Scale);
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
	public void MergeFrom(BattleSceneObjectInfo _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.SceneObjectID != 0)
			{
				SceneObjectID = _1.SceneObjectID;
			}
			if (_1.PosX != 0f)
			{
				PosX = _1.PosX;
			}
			if (_1.PosY != 0f)
			{
				PosY = _1.PosY;
			}
			if (_1.PosZ != 0f)
			{
				PosZ = _1.PosZ;
			}
			if (_1.DirX != 0f)
			{
				DirX = _1.DirX;
			}
			if (_1.DirY != 0f)
			{
				DirY = _1.DirY;
			}
			if (_1.DirZ != 0f)
			{
				DirZ = _1.DirZ;
			}
			if (_1.Scale != 0f)
			{
				Scale = _1.Scale;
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
				ID = _1.ReadInt32();
				break;
			case 16u:
				SceneObjectID = _1.ReadInt32();
				break;
			case 29u:
				PosX = _1.ReadFloat();
				break;
			case 37u:
				PosY = _1.ReadFloat();
				break;
			case 45u:
				PosZ = _1.ReadFloat();
				break;
			case 53u:
				DirX = _1.ReadFloat();
				break;
			case 61u:
				DirY = _1.ReadFloat();
				break;
			case 69u:
				DirZ = _1.ReadFloat();
				break;
			case 77u:
				Scale = _1.ReadFloat();
				break;
			}
		}
	}
}
