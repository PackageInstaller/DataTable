using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public sealed class SC_GetGradeReward : IMessage<SC_GetGradeReward>, IMessage, IEquatable<SC_GetGradeReward>, IDeepCloneable<SC_GetGradeReward>
{
	private static readonly MessageParser<SC_GetGradeReward> _parser = new MessageParser<SC_GetGradeReward>(() => new SC_GetGradeReward());

	private UnknownFieldSet _unknownFields;

	public const int ErrorCodeFieldNumber = 1;

	private int errorCode_;

	public const int RoleIdFieldNumber = 2;

	private int roleId_;

	public const int GradeIdListFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_gradeIdList_codec = FieldCodec.ForInt32(26u);

	private readonly RepeatedField<int> gradeIdList_ = new RepeatedField<int>();

	public const int ItemMapFieldNumber = 4;

	private static readonly MapField<int, long>.Codec _map_itemMap_codec = new MapField<int, long>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForInt64(16u), 34u);

	private readonly MapField<int, long> itemMap_ = new MapField<int, long>();

	[DebuggerNonUserCode]
	public static MessageParser<SC_GetGradeReward> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => UserRoleReflection.Descriptor.MessageTypes.get_Item(12);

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
	public RepeatedField<int> GradeIdList => gradeIdList_;

	[DebuggerNonUserCode]
	public MapField<int, long> ItemMap => itemMap_;

	[DebuggerNonUserCode]
	public SC_GetGradeReward()
	{
	}

	[DebuggerNonUserCode]
	public SC_GetGradeReward(SC_GetGradeReward other)
		: this()
	{
		errorCode_ = other.errorCode_;
		roleId_ = other.roleId_;
		gradeIdList_ = other.gradeIdList_.Clone();
		itemMap_ = other.itemMap_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public SC_GetGradeReward Clone()
	{
		return new SC_GetGradeReward(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as SC_GetGradeReward);
	}

	[DebuggerNonUserCode]
	public bool Equals(SC_GetGradeReward other)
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
		if (!gradeIdList_.Equals(other.gradeIdList_))
		{
			return false;
		}
		if (!ItemMap.Equals(other.ItemMap))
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
		num ^= gradeIdList_.GetHashCode();
		num ^= ItemMap.GetHashCode();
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
		gradeIdList_.WriteTo(output, _repeated_gradeIdList_codec);
		itemMap_.WriteTo(output, _map_itemMap_codec);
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
		num += gradeIdList_.CalculateSize(_repeated_gradeIdList_codec);
		num += itemMap_.CalculateSize(_map_itemMap_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SC_GetGradeReward other)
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
			gradeIdList_.Add(other.gradeIdList_);
			itemMap_.Add(other.itemMap_);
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
			case 24u:
			case 26u:
				gradeIdList_.AddEntriesFrom(input, _repeated_gradeIdList_codec);
				break;
			case 34u:
				itemMap_.AddEntriesFrom(input, _map_itemMap_codec);
				break;
			}
		}
	}
}
