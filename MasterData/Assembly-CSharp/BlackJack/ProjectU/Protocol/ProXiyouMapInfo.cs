using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProXiyouMapInfo : IMessage<ProXiyouMapInfo>, IMessage, IEquatable<ProXiyouMapInfo>, IDeepCloneable<ProXiyouMapInfo>
{
	private static readonly MessageParser<ProXiyouMapInfo> _parser = new MessageParser<ProXiyouMapInfo>(() => new ProXiyouMapInfo());

	private UnknownFieldSet _unknownFields;

	public const int LinkInfoListFieldNumber = 1;

	private static readonly FieldCodec<ProInt32List> _repeated_LinkInfoList_codec = FieldCodec.ForMessage(10u, ProInt32List.Parser);

	private readonly RepeatedField<ProInt32List> LinkInfoList_ = new RepeatedField<ProInt32List>();

	public const int WayPointGroupConfIdListFieldNumber = 2;

	private static readonly FieldCodec<ProInt32List> _repeated_WayPointGroupConfIdList_codec = FieldCodec.ForMessage(18u, ProInt32List.Parser);

	private readonly RepeatedField<ProInt32List> WayPointGroupConfIdList_ = new RepeatedField<ProInt32List>();

	[DebuggerNonUserCode]
	public static MessageParser<ProXiyouMapInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(358);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<ProInt32List> LinkInfoList => LinkInfoList_;

	[DebuggerNonUserCode]
	public RepeatedField<ProInt32List> WayPointGroupConfIdList => WayPointGroupConfIdList_;

	[DebuggerNonUserCode]
	public ProXiyouMapInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProXiyouMapInfo(ProXiyouMapInfo _1)
		: this()
	{
		LinkInfoList_ = _1.LinkInfoList_.Clone();
		WayPointGroupConfIdList_ = _1.WayPointGroupConfIdList_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProXiyouMapInfo Clone()
	{
		return new ProXiyouMapInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProXiyouMapInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProXiyouMapInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (!LinkInfoList_.Equals(_1.LinkInfoList_))
		{
			return false;
		}
		if (!WayPointGroupConfIdList_.Equals(_1.WayPointGroupConfIdList_))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= LinkInfoList_.GetHashCode();
		num ^= WayPointGroupConfIdList_.GetHashCode();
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
		LinkInfoList_.WriteTo(_1, _repeated_LinkInfoList_codec);
		WayPointGroupConfIdList_.WriteTo(_1, _repeated_WayPointGroupConfIdList_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += LinkInfoList_.CalculateSize(_repeated_LinkInfoList_codec);
		num += WayPointGroupConfIdList_.CalculateSize(_repeated_WayPointGroupConfIdList_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProXiyouMapInfo _1)
	{
		if (_1 != null)
		{
			LinkInfoList_.Add(_1.LinkInfoList_);
			WayPointGroupConfIdList_.Add(_1.WayPointGroupConfIdList_);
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
			case 10u:
				LinkInfoList_.AddEntriesFrom(_1, _repeated_LinkInfoList_codec);
				break;
			case 18u:
				WayPointGroupConfIdList_.AddEntriesFrom(_1, _repeated_WayPointGroupConfIdList_codec);
				break;
			}
		}
	}
}
