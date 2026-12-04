using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

namespace ProtoDb;

public sealed class UserPopUpPackage : IMessage<UserPopUpPackage>, IMessage, IEquatable<UserPopUpPackage>, IDeepCloneable<UserPopUpPackage>
{
	private static readonly MessageParser<UserPopUpPackage> _parser = new MessageParser<UserPopUpPackage>(() => new UserPopUpPackage());

	private UnknownFieldSet _unknownFields;

	public const int PopUpPackageMapFieldNumber = 1;

	private static readonly MapField<int, PopUpPackage>.Codec _map_popUpPackageMap_codec = new MapField<int, PopUpPackage>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForMessage(18u, PopUpPackage.Parser), 10u);

	private readonly MapField<int, PopUpPackage> popUpPackageMap_ = new MapField<int, PopUpPackage>();

	public const int GroupTriggerTimeMapFieldNumber = 2;

	private static readonly MapField<int, long>.Codec _map_groupTriggerTimeMap_codec = new MapField<int, long>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForInt64(16u), 18u);

	private readonly MapField<int, long> groupTriggerTimeMap_ = new MapField<int, long>();

	public const int PackageAddTriggerMapFieldNumber = 3;

	private static readonly MapField<int, bool>.Codec _map_packageAddTriggerMap_codec = new MapField<int, bool>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForBool(16u), 26u);

	private readonly MapField<int, bool> packageAddTriggerMap_ = new MapField<int, bool>();

	[DebuggerNonUserCode]
	public static MessageParser<UserPopUpPackage> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => PopUpPackageReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public MapField<int, PopUpPackage> PopUpPackageMap => popUpPackageMap_;

	[DebuggerNonUserCode]
	public MapField<int, long> GroupTriggerTimeMap => groupTriggerTimeMap_;

	[DebuggerNonUserCode]
	public MapField<int, bool> PackageAddTriggerMap => packageAddTriggerMap_;

	[DebuggerNonUserCode]
	public UserPopUpPackage()
	{
	}

	[DebuggerNonUserCode]
	public UserPopUpPackage(UserPopUpPackage other)
		: this()
	{
		popUpPackageMap_ = other.popUpPackageMap_.Clone();
		groupTriggerTimeMap_ = other.groupTriggerTimeMap_.Clone();
		packageAddTriggerMap_ = other.packageAddTriggerMap_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public UserPopUpPackage Clone()
	{
		return new UserPopUpPackage(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as UserPopUpPackage);
	}

	[DebuggerNonUserCode]
	public bool Equals(UserPopUpPackage other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!PopUpPackageMap.Equals(other.PopUpPackageMap))
		{
			return false;
		}
		if (!GroupTriggerTimeMap.Equals(other.GroupTriggerTimeMap))
		{
			return false;
		}
		if (!PackageAddTriggerMap.Equals(other.PackageAddTriggerMap))
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= PopUpPackageMap.GetHashCode();
		num ^= GroupTriggerTimeMap.GetHashCode();
		num ^= PackageAddTriggerMap.GetHashCode();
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
		popUpPackageMap_.WriteTo(output, _map_popUpPackageMap_codec);
		groupTriggerTimeMap_.WriteTo(output, _map_groupTriggerTimeMap_codec);
		packageAddTriggerMap_.WriteTo(output, _map_packageAddTriggerMap_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(output);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += popUpPackageMap_.CalculateSize(_map_popUpPackageMap_codec);
		num += groupTriggerTimeMap_.CalculateSize(_map_groupTriggerTimeMap_codec);
		num += packageAddTriggerMap_.CalculateSize(_map_packageAddTriggerMap_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(UserPopUpPackage other)
	{
		if (other != null)
		{
			popUpPackageMap_.Add(other.popUpPackageMap_);
			groupTriggerTimeMap_.Add(other.groupTriggerTimeMap_);
			packageAddTriggerMap_.Add(other.packageAddTriggerMap_);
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
				popUpPackageMap_.AddEntriesFrom(input, _map_popUpPackageMap_codec);
				break;
			case 18u:
				groupTriggerTimeMap_.AddEntriesFrom(input, _map_groupTriggerTimeMap_codec);
				break;
			case 26u:
				packageAddTriggerMap_.AddEntriesFrom(input, _map_packageAddTriggerMap_codec);
				break;
			}
		}
	}
}
