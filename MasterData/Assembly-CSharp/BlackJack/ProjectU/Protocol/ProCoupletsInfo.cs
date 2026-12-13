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
	public ProCoupletsInfo(ProCoupletsInfo _1)
		: this()
	{
		CoupletsId_ = _1.CoupletsId_;
		ScrollType2FillWordIndexsMap_ = _1.ScrollType2FillWordIndexsMap_.Clone();
		IsReceiveReward_ = _1.IsReceiveReward_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProCoupletsInfo Clone()
	{
		return new ProCoupletsInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProCoupletsInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProCoupletsInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (CoupletsId != _1.CoupletsId)
		{
			return false;
		}
		if (!ScrollType2FillWordIndexsMap.Equals(_1.ScrollType2FillWordIndexsMap))
		{
			return false;
		}
		if (IsReceiveReward != _1.IsReceiveReward)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (CoupletsId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(CoupletsId);
		}
		ScrollType2FillWordIndexsMap_.WriteTo(_1, _map_ScrollType2FillWordIndexsMap_codec);
		if (IsReceiveReward)
		{
			_1.WriteRawTag(24);
			_1.WriteBool(IsReceiveReward);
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
	public void MergeFrom(ProCoupletsInfo _1)
	{
		if (_1 != null)
		{
			if (_1.CoupletsId != 0)
			{
				CoupletsId = _1.CoupletsId;
			}
			ScrollType2FillWordIndexsMap_.Add(_1.ScrollType2FillWordIndexsMap_);
			if (_1.IsReceiveReward)
			{
				IsReceiveReward = _1.IsReceiveReward;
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
				CoupletsId = _1.ReadInt32();
				break;
			case 18u:
				ScrollType2FillWordIndexsMap_.AddEntriesFrom(_1, _map_ScrollType2FillWordIndexsMap_codec);
				break;
			case 24u:
				IsReceiveReward = _1.ReadBool();
				break;
			}
		}
	}
}
