using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProTearlessGateStatInfo : IMessage<ProTearlessGateStatInfo>, IMessage, IEquatable<ProTearlessGateStatInfo>, IDeepCloneable<ProTearlessGateStatInfo>
{
	private static readonly MessageParser<ProTearlessGateStatInfo> _parser = new MessageParser<ProTearlessGateStatInfo>(() => new ProTearlessGateStatInfo());

	private UnknownFieldSet _unknownFields;

	public const int SingleDataFieldNumber = 1;

	private static readonly MapField<int, int>.Codec _map_SingleData_codec = new MapField<int, int>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForInt32(16u), 10u);

	private readonly MapField<int, int> SingleData_ = new MapField<int, int>();

	public const int KeyValueDataFieldNumber = 2;

	private static readonly MapField<int, ProTearlessGateStatDictionary>.Codec _map_KeyValueData_codec = new MapField<int, ProTearlessGateStatDictionary>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForMessage(18u, ProTearlessGateStatDictionary.Parser), 18u);

	private readonly MapField<int, ProTearlessGateStatDictionary> KeyValueData_ = new MapField<int, ProTearlessGateStatDictionary>();

	[DebuggerNonUserCode]
	public static MessageParser<ProTearlessGateStatInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => TearlessGateReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public MapField<int, int> SingleData => SingleData_;

	[DebuggerNonUserCode]
	public MapField<int, ProTearlessGateStatDictionary> KeyValueData => KeyValueData_;

	[DebuggerNonUserCode]
	public ProTearlessGateStatInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProTearlessGateStatInfo(ProTearlessGateStatInfo p1)
		: this()
	{
		SingleData_ = p1.SingleData_.Clone();
		KeyValueData_ = p1.KeyValueData_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProTearlessGateStatInfo Clone()
	{
		return new ProTearlessGateStatInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProTearlessGateStatInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProTearlessGateStatInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (!SingleData.Equals(p1.SingleData))
		{
			return false;
		}
		if (!KeyValueData.Equals(p1.KeyValueData))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= SingleData.GetHashCode();
		num ^= KeyValueData.GetHashCode();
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
		SingleData_.WriteTo(p1, _map_SingleData_codec);
		KeyValueData_.WriteTo(p1, _map_KeyValueData_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += SingleData_.CalculateSize(_map_SingleData_codec);
		num += KeyValueData_.CalculateSize(_map_KeyValueData_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProTearlessGateStatInfo p1)
	{
		if (p1 != null)
		{
			SingleData_.Add(p1.SingleData_);
			KeyValueData_.Add(p1.KeyValueData_);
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
			case 10u:
				SingleData_.AddEntriesFrom(p1, _map_SingleData_codec);
				break;
			case 18u:
				KeyValueData_.AddEntriesFrom(p1, _map_KeyValueData_codec);
				break;
			}
		}
	}
}
