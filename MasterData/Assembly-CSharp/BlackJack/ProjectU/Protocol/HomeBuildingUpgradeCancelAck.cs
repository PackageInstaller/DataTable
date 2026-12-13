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
	public HomeBuildingUpgradeCancelAck(HomeBuildingUpgradeCancelAck _1)
		: this()
	{
		Result_ = _1.Result_;
		BuildingId_ = _1.BuildingId_;
		BackMaterials_ = _1.BackMaterials_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public HomeBuildingUpgradeCancelAck Clone()
	{
		return new HomeBuildingUpgradeCancelAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as HomeBuildingUpgradeCancelAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(HomeBuildingUpgradeCancelAck _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Result != _1.Result)
		{
			return false;
		}
		if (BuildingId != _1.BuildingId)
		{
			return false;
		}
		if (!BackMaterials_.Equals(_1.BackMaterials_))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (Result != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Result);
		}
		if (BuildingId != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(BuildingId);
		}
		BackMaterials_.WriteTo(_1, _repeated_BackMaterials_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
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
	public void MergeFrom(HomeBuildingUpgradeCancelAck _1)
	{
		if (_1 != null)
		{
			if (_1.Result != 0)
			{
				Result = _1.Result;
			}
			if (_1.BuildingId != 0)
			{
				BuildingId = _1.BuildingId;
			}
			BackMaterials_.Add(_1.BackMaterials_);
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
				Result = _1.ReadInt32();
				break;
			case 16u:
				BuildingId = _1.ReadInt32();
				break;
			case 26u:
				BackMaterials_.AddEntriesFrom(_1, _repeated_BackMaterials_codec);
				break;
			}
		}
	}
}
