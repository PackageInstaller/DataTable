using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProCoupletsInfo : IMessage<ProCoupletsInfo>, IMessage, IEquatable<ProCoupletsInfo>, IDeepCloneable<ProCoupletsInfo>
{
	private static readonly MessageParser<ProCoupletsInfo> _parser = new MessageParser<ProCoupletsInfo>(() => new ProCoupletsInfo());

	private UnknownFieldSet _unknownFields;

	public const int CoupletsIdFieldNumber = 1;

	private int CoupletsId_;

	public const int ScrollType2FillWordIndexsMapFieldNumber = 2;

	private static readonly MapField<int, ProInt32List>.Codec _map_ScrollType2FillWordIndexsMap_codec = new MapField<int, ProInt32List>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForMessage(18u, ProInt32List.Parser), 18u);

	private readonly MapField<int, ProInt32List> ScrollType2FillWordIndexsMap_ = new MapField<int, ProInt32List>();

	public const int IsReceiveRewardFieldNumber = 3;

	private bool IsReceiveReward_;

	[DebuggerNonUserCode]
	public static MessageParser<ProCoupletsInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(225);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int CoupletsId
	{
		get
		{
			return CoupletsId_;
		}
		set
		{
			CoupletsId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<int, ProInt32List> ScrollType2FillWordIndexsMap => ScrollType2FillWordIndexsMap_;

	[DebuggerNonUserCode]
	public bool IsReceiveReward
	{
		get
		{
			return IsReceiveReward_;
		}
		set
		{
			IsReceiveReward_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProCoupletsInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProCoupletsInfo(ProCoupletsInfo p1)
		: this()
	{
		CoupletsId_ = p1.CoupletsId_;
		ScrollType2FillWordIndexsMap_ = p1.ScrollType2FillWordIndexsMap_.Clone();
		IsReceiveReward_ = p1.IsReceiveReward_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProCoupletsInfo Clone()
	{
		return new ProCoupletsInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProCoupletsInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProCoupletsInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (CoupletsId != p1.CoupletsId)
		{
			return false;
		}
		if (!ScrollType2FillWordIndexsMap.Equals(p1.ScrollType2FillWordIndexsMap))
		{
			return false;
		}
		if (IsReceiveReward != p1.IsReceiveReward)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (CoupletsId != 0)
		{
			num ^= CoupletsId.GetHashCode();
		}
		num ^= ScrollType2FillWordIndexsMap.GetHashCode();
		if (IsReceiveReward)
		{
			num ^= IsReceiveReward.GetHashCode();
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
		if (CoupletsId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(CoupletsId);
		}
		ScrollType2FillWordIndexsMap_.WriteTo(p1, _map_ScrollType2FillWordIndexsMap_codec);
		if (IsReceiveReward)
		{
			p1.WriteRawTag(24);
			p1.WriteBool(IsReceiveReward);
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
		if (CoupletsId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CoupletsId);
		}
		num += ScrollType2FillWordIndexsMap_.CalculateSize(_map_ScrollType2FillWordIndexsMap_codec);
		if (IsReceiveReward)
		{
			num += 2;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProCoupletsInfo p1)
	{
		if (p1 != null)
		{
			if (p1.CoupletsId != 0)
			{
				CoupletsId = p1.CoupletsId;
			}
			ScrollType2FillWordIndexsMap_.Add(p1.ScrollType2FillWordIndexsMap_);
			if (p1.IsReceiveReward)
			{
				IsReceiveReward = p1.IsReceiveReward;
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
				CoupletsId = p1.ReadInt32();
				break;
			case 18u:
				ScrollType2FillWordIndexsMap_.AddEntriesFrom(p1, _map_ScrollType2FillWordIndexsMap_codec);
				break;
			case 24u:
				IsReceiveReward = p1.ReadBool();
				break;
			}
		}
	}
}
