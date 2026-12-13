using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class HomeBuildingUpgradeCompleteReq : IMessage<HomeBuildingUpgradeCompleteReq>, IMessage, IEquatable<HomeBuildingUpgradeCompleteReq>, IDeepCloneable<HomeBuildingUpgradeCompleteReq>
{
	private static readonly MessageParser<HomeBuildingUpgradeCompleteReq> _parser = new MessageParser<HomeBuildingUpgradeCompleteReq>(() => new HomeBuildingUpgradeCompleteReq());

	private UnknownFieldSet _unknownFields;

	public const int BuildingIdFieldNumber = 1;

	private int BuildingId_;

	[DebuggerNonUserCode]
	public static MessageParser<HomeBuildingUpgradeCompleteReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => HomeReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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
	public HomeBuildingUpgradeCompleteReq()
	{
	}

	[DebuggerNonUserCode]
	public HomeBuildingUpgradeCompleteReq(HomeBuildingUpgradeCompleteReq _1)
		: this()
	{
		BuildingId_ = _1.BuildingId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public HomeBuildingUpgradeCompleteReq Clone()
	{
		return new HomeBuildingUpgradeCompleteReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as HomeBuildingUpgradeCompleteReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(HomeBuildingUpgradeCompleteReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (BuildingId != _1.BuildingId)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BuildingId != 0)
		{
			num ^= BuildingId.GetHashCode();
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
		if (BuildingId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(BuildingId);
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
		if (BuildingId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BuildingId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(HomeBuildingUpgradeCompleteReq _1)
	{
		if (_1 != null)
		{
			if (_1.BuildingId != 0)
			{
				BuildingId = _1.BuildingId;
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
			if (num != 8)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, _1);
			}
			else
			{
				BuildingId = _1.ReadInt32();
			}
		}
	}
}
