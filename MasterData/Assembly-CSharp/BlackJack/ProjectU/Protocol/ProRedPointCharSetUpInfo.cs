using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProRedPointCharSetUpInfo : IMessage<ProRedPointCharSetUpInfo>, IMessage, IEquatable<ProRedPointCharSetUpInfo>, IDeepCloneable<ProRedPointCharSetUpInfo>
{
	private static readonly MessageParser<ProRedPointCharSetUpInfo> _parser = new MessageParser<ProRedPointCharSetUpInfo>(() => new ProRedPointCharSetUpInfo());

	private UnknownFieldSet _unknownFields;

	public const int CloseAllCharsRedPointFieldNumber = 2;

	private bool CloseAllCharsRedPoint_;

	public const int SpecialCharsRedPointFieldNumber = 3;

	private static readonly MapField<int, bool>.Codec _map_SpecialCharsRedPoint_codec = new MapField<int, bool>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForBool(16u), 26u);

	private readonly MapField<int, bool> SpecialCharsRedPoint_ = new MapField<int, bool>();

	public const int CharSetupInfoFieldNumber = 4;

	private static readonly MapField<int, ProInt2BoolInternalMap>.Codec _map_CharSetupInfo_codec = new MapField<int, ProInt2BoolInternalMap>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForMessage(18u, ProInt2BoolInternalMap.Parser), 34u);

	private readonly MapField<int, ProInt2BoolInternalMap> CharSetupInfo_ = new MapField<int, ProInt2BoolInternalMap>();

	[DebuggerNonUserCode]
	public static MessageParser<ProRedPointCharSetUpInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => RedPointReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public bool CloseAllCharsRedPoint
	{
		get
		{
			return CloseAllCharsRedPoint_;
		}
		set
		{
			CloseAllCharsRedPoint_ = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<int, bool> SpecialCharsRedPoint => SpecialCharsRedPoint_;

	[DebuggerNonUserCode]
	public MapField<int, ProInt2BoolInternalMap> CharSetupInfo => CharSetupInfo_;

	[DebuggerNonUserCode]
	public ProRedPointCharSetUpInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProRedPointCharSetUpInfo(ProRedPointCharSetUpInfo _1)
		: this()
	{
		CloseAllCharsRedPoint_ = _1.CloseAllCharsRedPoint_;
		SpecialCharsRedPoint_ = _1.SpecialCharsRedPoint_.Clone();
		CharSetupInfo_ = _1.CharSetupInfo_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProRedPointCharSetUpInfo Clone()
	{
		return new ProRedPointCharSetUpInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProRedPointCharSetUpInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProRedPointCharSetUpInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (CloseAllCharsRedPoint != _1.CloseAllCharsRedPoint)
		{
			return false;
		}
		if (!SpecialCharsRedPoint.Equals(_1.SpecialCharsRedPoint))
		{
			return false;
		}
		if (!CharSetupInfo.Equals(_1.CharSetupInfo))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (CloseAllCharsRedPoint)
		{
			num ^= CloseAllCharsRedPoint.GetHashCode();
		}
		num ^= SpecialCharsRedPoint.GetHashCode();
		num ^= CharSetupInfo.GetHashCode();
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
		if (CloseAllCharsRedPoint)
		{
			_1.WriteRawTag(16);
			_1.WriteBool(CloseAllCharsRedPoint);
		}
		SpecialCharsRedPoint_.WriteTo(_1, _map_SpecialCharsRedPoint_codec);
		CharSetupInfo_.WriteTo(_1, _map_CharSetupInfo_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (CloseAllCharsRedPoint)
		{
			num += 2;
		}
		num += SpecialCharsRedPoint_.CalculateSize(_map_SpecialCharsRedPoint_codec);
		num += CharSetupInfo_.CalculateSize(_map_CharSetupInfo_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProRedPointCharSetUpInfo _1)
	{
		if (_1 != null)
		{
			if (_1.CloseAllCharsRedPoint)
			{
				CloseAllCharsRedPoint = _1.CloseAllCharsRedPoint;
			}
			SpecialCharsRedPoint_.Add(_1.SpecialCharsRedPoint_);
			CharSetupInfo_.Add(_1.CharSetupInfo_);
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
			case 16u:
				CloseAllCharsRedPoint = _1.ReadBool();
				break;
			case 26u:
				SpecialCharsRedPoint_.AddEntriesFrom(_1, _map_SpecialCharsRedPoint_codec);
				break;
			case 34u:
				CharSetupInfo_.AddEntriesFrom(_1, _map_CharSetupInfo_codec);
				break;
			}
		}
	}
}
