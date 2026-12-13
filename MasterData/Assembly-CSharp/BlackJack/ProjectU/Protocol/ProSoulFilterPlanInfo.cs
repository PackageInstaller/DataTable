using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProSoulFilterPlanInfo : IMessage<ProSoulFilterPlanInfo>, IMessage, IEquatable<ProSoulFilterPlanInfo>, IDeepCloneable<ProSoulFilterPlanInfo>
{
	private static readonly MessageParser<ProSoulFilterPlanInfo> _parser = new MessageParser<ProSoulFilterPlanInfo>(() => new ProSoulFilterPlanInfo());

	private UnknownFieldSet _unknownFields;

	public const int NameFieldNumber = 1;

	private string Name_ = "";

	public const int NameIdsFieldNumber = 2;

	private static readonly FieldCodec<int> _repeated_NameIds_codec = FieldCodec.ForInt32(18u);

	private readonly RepeatedField<int> NameIds_ = new RepeatedField<int>();

	public const int FilterInfosFieldNumber = 3;

	private static readonly MapField<uint, int>.Codec _map_FilterInfos_codec = new MapField<uint, int>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForInt32(16u), 26u);

	private readonly MapField<uint, int> FilterInfos_ = new MapField<uint, int>();

	[DebuggerNonUserCode]
	public static MessageParser<ProSoulFilterPlanInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(204);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public string Name
	{
		get
		{
			return Name_;
		}
		set
		{
			Name_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> NameIds => NameIds_;

	[DebuggerNonUserCode]
	public MapField<uint, int> FilterInfos => FilterInfos_;

	[DebuggerNonUserCode]
	public ProSoulFilterPlanInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProSoulFilterPlanInfo(ProSoulFilterPlanInfo _1)
		: this()
	{
		Name_ = _1.Name_;
		NameIds_ = _1.NameIds_.Clone();
		FilterInfos_ = _1.FilterInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProSoulFilterPlanInfo Clone()
	{
		return new ProSoulFilterPlanInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProSoulFilterPlanInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProSoulFilterPlanInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Name != _1.Name)
		{
			return false;
		}
		if (!NameIds_.Equals(_1.NameIds_))
		{
			return false;
		}
		if (!FilterInfos.Equals(_1.FilterInfos))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Name.Length != 0)
		{
			num ^= Name.GetHashCode();
		}
		num ^= NameIds_.GetHashCode();
		num ^= FilterInfos.GetHashCode();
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
		if (Name.Length != 0)
		{
			_1.WriteRawTag(10);
			_1.WriteString(Name);
		}
		NameIds_.WriteTo(_1, _repeated_NameIds_codec);
		FilterInfos_.WriteTo(_1, _map_FilterInfos_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (Name.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Name);
		}
		num += NameIds_.CalculateSize(_repeated_NameIds_codec);
		num += FilterInfos_.CalculateSize(_map_FilterInfos_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProSoulFilterPlanInfo _1)
	{
		if (_1 != null)
		{
			if (_1.Name.Length != 0)
			{
				Name = _1.Name;
			}
			NameIds_.Add(_1.NameIds_);
			FilterInfos_.Add(_1.FilterInfos_);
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
				Name = _1.ReadString();
				break;
			case 16u:
			case 18u:
				NameIds_.AddEntriesFrom(_1, _repeated_NameIds_codec);
				break;
			case 26u:
				FilterInfos_.AddEntriesFrom(_1, _map_FilterInfos_codec);
				break;
			}
		}
	}
}
