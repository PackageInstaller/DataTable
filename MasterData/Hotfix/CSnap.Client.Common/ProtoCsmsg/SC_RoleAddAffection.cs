using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public sealed class SC_RoleAddAffection : IMessage<SC_RoleAddAffection>, IMessage, IEquatable<SC_RoleAddAffection>, IDeepCloneable<SC_RoleAddAffection>
{
	private static readonly MessageParser<SC_RoleAddAffection> _parser = new MessageParser<SC_RoleAddAffection>(() => new SC_RoleAddAffection());

	private UnknownFieldSet _unknownFields;

	public const int ErrorCodeFieldNumber = 1;

	private int errorCode_;

	public const int RoleIdFieldNumber = 2;

	private int roleId_;

	public const int AffectionMapFieldNumber = 3;

	private static readonly MapField<int, long>.Codec _map_affectionMap_codec = new MapField<int, long>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForInt64(16u), 26u);

	private readonly MapField<int, long> affectionMap_ = new MapField<int, long>();

	public const int GradeFieldNumber = 4;

	private int grade_;

	public const int GradeExpFieldNumber = 5;

	private long gradeExp_;

	public const int BackItemMapFieldNumber = 6;

	private static readonly MapField<int, long>.Codec _map_backItemMap_codec = new MapField<int, long>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForInt64(16u), 50u);

	private readonly MapField<int, long> backItemMap_ = new MapField<int, long>();

	[DebuggerNonUserCode]
	public static MessageParser<SC_RoleAddAffection> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => UserRoleReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int ErrorCode
	{
		get
		{
			return errorCode_;
		}
		set
		{
			errorCode_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int RoleId
	{
		get
		{
			return roleId_;
		}
		set
		{
			roleId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<int, long> AffectionMap => affectionMap_;

	[DebuggerNonUserCode]
	public int Grade
	{
		get
		{
			return grade_;
		}
		set
		{
			grade_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long GradeExp
	{
		get
		{
			return gradeExp_;
		}
		set
		{
			gradeExp_ = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<int, long> BackItemMap => backItemMap_;

	[DebuggerNonUserCode]
	public SC_RoleAddAffection()
	{
	}

	[DebuggerNonUserCode]
	public SC_RoleAddAffection(SC_RoleAddAffection other)
		: this()
	{
		errorCode_ = other.errorCode_;
		roleId_ = other.roleId_;
		affectionMap_ = other.affectionMap_.Clone();
		grade_ = other.grade_;
		gradeExp_ = other.gradeExp_;
		backItemMap_ = other.backItemMap_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public SC_RoleAddAffection Clone()
	{
		return new SC_RoleAddAffection(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as SC_RoleAddAffection);
	}

	[DebuggerNonUserCode]
	public bool Equals(SC_RoleAddAffection other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ErrorCode != other.ErrorCode)
		{
			return false;
		}
		if (RoleId != other.RoleId)
		{
			return false;
		}
		if (!AffectionMap.Equals(other.AffectionMap))
		{
			return false;
		}
		if (Grade != other.Grade)
		{
			return false;
		}
		if (GradeExp != other.GradeExp)
		{
			return false;
		}
		if (!BackItemMap.Equals(other.BackItemMap))
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ErrorCode != 0)
		{
			num ^= ErrorCode.GetHashCode();
		}
		if (RoleId != 0)
		{
			num ^= RoleId.GetHashCode();
		}
		num ^= AffectionMap.GetHashCode();
		if (Grade != 0)
		{
			num ^= Grade.GetHashCode();
		}
		if (GradeExp != 0L)
		{
			num ^= GradeExp.GetHashCode();
		}
		num ^= BackItemMap.GetHashCode();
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
	public void WriteTo(CodedOutputStream output)
	{
		if (ErrorCode != 0)
		{
			output.WriteRawTag(8);
			output.WriteInt32(ErrorCode);
		}
		if (RoleId != 0)
		{
			output.WriteRawTag(16);
			output.WriteInt32(RoleId);
		}
		affectionMap_.WriteTo(output, _map_affectionMap_codec);
		if (Grade != 0)
		{
			output.WriteRawTag(32);
			output.WriteInt32(Grade);
		}
		if (GradeExp != 0L)
		{
			output.WriteRawTag(40);
			output.WriteInt64(GradeExp);
		}
		backItemMap_.WriteTo(output, _map_backItemMap_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(output);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (ErrorCode != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ErrorCode);
		}
		if (RoleId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RoleId);
		}
		num += affectionMap_.CalculateSize(_map_affectionMap_codec);
		if (Grade != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Grade);
		}
		if (GradeExp != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(GradeExp);
		}
		num += backItemMap_.CalculateSize(_map_backItemMap_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SC_RoleAddAffection other)
	{
		if (other != null)
		{
			if (other.ErrorCode != 0)
			{
				ErrorCode = other.ErrorCode;
			}
			if (other.RoleId != 0)
			{
				RoleId = other.RoleId;
			}
			affectionMap_.Add(other.affectionMap_);
			if (other.Grade != 0)
			{
				Grade = other.Grade;
			}
			if (other.GradeExp != 0L)
			{
				GradeExp = other.GradeExp;
			}
			backItemMap_.Add(other.backItemMap_);
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream input)
	{
		uint num;
		while ((num = input.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, input);
				break;
			case 8u:
				ErrorCode = input.ReadInt32();
				break;
			case 16u:
				RoleId = input.ReadInt32();
				break;
			case 26u:
				affectionMap_.AddEntriesFrom(input, _map_affectionMap_codec);
				break;
			case 32u:
				Grade = input.ReadInt32();
				break;
			case 40u:
				GradeExp = input.ReadInt64();
				break;
			case 50u:
				backItemMap_.AddEntriesFrom(input, _map_backItemMap_codec);
				break;
			}
		}
	}
}
