using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class UserLotteryTableInfo : IMessage<UserLotteryTableInfo>, IMessage, IEquatable<UserLotteryTableInfo>, IDeepCloneable<UserLotteryTableInfo>
{
	private static readonly MessageParser<UserLotteryTableInfo> _parser = new MessageParser<UserLotteryTableInfo>(() => new UserLotteryTableInfo());

	private UnknownFieldSet _unknownFields;

	public const int UserLotteryTableMapFieldNumber = 1;

	private static readonly MapField<int, UserLotteryTable>.Codec _map_userLotteryTableMap_codec = new MapField<int, UserLotteryTable>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForMessage(18u, UserLotteryTable.Parser), 10u);

	private readonly MapField<int, UserLotteryTable> userLotteryTableMap_ = new MapField<int, UserLotteryTable>();

	public const int CollectRewardListFieldNumber = 2;

	private static readonly FieldCodec<int> _repeated_collectRewardList_codec = FieldCodec.ForInt32(18u);

	private readonly RepeatedField<int> collectRewardList_ = new RepeatedField<int>();

	public const int UserLotteryTableGroupMapFieldNumber = 3;

	private static readonly MapField<int, UserLotteryTableGroup>.Codec _map_userLotteryTableGroupMap_codec = new MapField<int, UserLotteryTableGroup>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForMessage(18u, UserLotteryTableGroup.Parser), 26u);

	private readonly MapField<int, UserLotteryTableGroup> userLotteryTableGroupMap_ = new MapField<int, UserLotteryTableGroup>();

	[DebuggerNonUserCode]
	public static MessageParser<UserLotteryTableInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => LotteryTableReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public MapField<int, UserLotteryTable> UserLotteryTableMap => userLotteryTableMap_;

	[DebuggerNonUserCode]
	public RepeatedField<int> CollectRewardList => collectRewardList_;

	[DebuggerNonUserCode]
	public MapField<int, UserLotteryTableGroup> UserLotteryTableGroupMap => userLotteryTableGroupMap_;

	[DebuggerNonUserCode]
	public UserLotteryTableInfo()
	{
	}

	[DebuggerNonUserCode]
	public UserLotteryTableInfo(UserLotteryTableInfo other)
		: this()
	{
		userLotteryTableMap_ = other.userLotteryTableMap_.Clone();
		collectRewardList_ = other.collectRewardList_.Clone();
		userLotteryTableGroupMap_ = other.userLotteryTableGroupMap_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public UserLotteryTableInfo Clone()
	{
		return new UserLotteryTableInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as UserLotteryTableInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(UserLotteryTableInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!UserLotteryTableMap.Equals(other.UserLotteryTableMap))
		{
			return false;
		}
		if (!collectRewardList_.Equals(other.collectRewardList_))
		{
			return false;
		}
		if (!UserLotteryTableGroupMap.Equals(other.UserLotteryTableGroupMap))
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= UserLotteryTableMap.GetHashCode();
		num ^= collectRewardList_.GetHashCode();
		num ^= UserLotteryTableGroupMap.GetHashCode();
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
		userLotteryTableMap_.WriteTo(output, _map_userLotteryTableMap_codec);
		collectRewardList_.WriteTo(output, _repeated_collectRewardList_codec);
		userLotteryTableGroupMap_.WriteTo(output, _map_userLotteryTableGroupMap_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(output);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += userLotteryTableMap_.CalculateSize(_map_userLotteryTableMap_codec);
		num += collectRewardList_.CalculateSize(_repeated_collectRewardList_codec);
		num += userLotteryTableGroupMap_.CalculateSize(_map_userLotteryTableGroupMap_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(UserLotteryTableInfo other)
	{
		if (other != null)
		{
			userLotteryTableMap_.Add(other.userLotteryTableMap_);
			collectRewardList_.Add(other.collectRewardList_);
			userLotteryTableGroupMap_.Add(other.userLotteryTableGroupMap_);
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
			case 10u:
				userLotteryTableMap_.AddEntriesFrom(input, _map_userLotteryTableMap_codec);
				break;
			case 16u:
			case 18u:
				collectRewardList_.AddEntriesFrom(input, _repeated_collectRewardList_codec);
				break;
			case 26u:
				userLotteryTableGroupMap_.AddEntriesFrom(input, _map_userLotteryTableGroupMap_codec);
				break;
			}
		}
	}
}
