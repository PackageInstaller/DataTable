using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class HomeBuildingUpgradeCancelAck : IMessage<HomeBuildingUpgradeCancelAck>, IMessage, IEquatable<HomeBuildingUpgradeCancelAck>, IDeepCloneable<HomeBuildingUpgradeCancelAck>
{
	private static readonly MessageParser<HomeBuildingUpgradeCancelAck> _parser = new MessageParser<HomeBuildingUpgradeCancelAck>(() => new HomeBuildingUpgradeCancelAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int BuildingIdFieldNumber = 2;

	private int BuildingId_;

	public const int BackMaterialsFieldNumber = 3;

	private static readonly FieldCodec<ProBagItemInfo> _repeated_BackMaterials_codec = FieldCodec.ForMessage(26u, ProBagItemInfo.Parser);

	private readonly RepeatedField<ProBagItemInfo> BackMaterials_ = new RepeatedField<ProBagItemInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<HomeBuildingUpgradeCancelAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => HomeReflection.Descriptor.MessageTypes.get_Item(5);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Result
	{
		get
		{
			return Result_;
		}
		set
		{
			Result_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int BuildingId
	{
		get
		{
			return BuildingId_;
		}
		set
		{
			BuildingId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProBagItemInfo> BackMaterials => BackMaterials_;

	[DebuggerNonUserCode]
	public HomeBuildingUpgradeCancelAck()
	{
	}

	[DebuggerNonUserCode]
	public HomeBuildingUpgradeCancelAck(HomeBuildingUpgradeCancelAck p1)
		: this()
	{
		Result_ = p1.Result_;
		BuildingId_ = p1.BuildingId_;
		BackMaterials_ = p1.BackMaterials_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public HomeBuildingUpgradeCancelAck Clone()
	{
		return new HomeBuildingUpgradeCancelAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as HomeBuildingUpgradeCancelAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(HomeBuildingUpgradeCancelAck p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Result != p1.Result)
		{
			return false;
		}
		if (BuildingId != p1.BuildingId)
		{
			return false;
		}
		if (!BackMaterials_.Equals(p1.BackMaterials_))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Result != 0)
		{
			num ^= Result.GetHashCode();
		}
		if (BuildingId != 0)
		{
			num ^= BuildingId.GetHashCode();
		}
		num ^= BackMaterials_.GetHashCode();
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
		if (Result != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Result);
		}
		if (BuildingId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(BuildingId);
		}
		BackMaterials_.WriteTo(p1, _repeated_BackMaterials_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (Result != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Result);
		}
		if (BuildingId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BuildingId);
		}
		num += BackMaterials_.CalculateSize(_repeated_BackMaterials_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(HomeBuildingUpgradeCancelAck p1)
	{
		if (p1 != null)
		{
			if (p1.Result != 0)
			{
				Result = p1.Result;
			}
			if (p1.BuildingId != 0)
			{
				BuildingId = p1.BuildingId;
			}
			BackMaterials_.Add(p1.BackMaterials_);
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
				Result = p1.ReadInt32();
				break;
			case 16u:
				BuildingId = p1.ReadInt32();
				break;
			case 26u:
				BackMaterials_.AddEntriesFrom(p1, _repeated_BackMaterials_codec);
				break;
			}
		}
	}
}
