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
	public ProSoulFilterPlanInfo(ProSoulFilterPlanInfo p1)
		: this()
	{
		Name_ = p1.Name_;
		NameIds_ = p1.NameIds_.Clone();
		FilterInfos_ = p1.FilterInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProSoulFilterPlanInfo Clone()
	{
		return new ProSoulFilterPlanInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProSoulFilterPlanInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProSoulFilterPlanInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Name != p1.Name)
		{
			return false;
		}
		if (!NameIds_.Equals(p1.NameIds_))
		{
			return false;
		}
		if (!FilterInfos.Equals(p1.FilterInfos))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (Name.Length != 0)
		{
			p1.WriteRawTag(10);
			p1.WriteString(Name);
		}
		NameIds_.WriteTo(p1, _repeated_NameIds_codec);
		FilterInfos_.WriteTo(p1, _map_FilterInfos_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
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
	public void MergeFrom(ProSoulFilterPlanInfo p1)
	{
		if (p1 != null)
		{
			if (p1.Name.Length != 0)
			{
				Name = p1.Name;
			}
			NameIds_.Add(p1.NameIds_);
			FilterInfos_.Add(p1.FilterInfos_);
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
				Name = p1.ReadString();
				break;
			case 16u:
			case 18u:
				NameIds_.AddEntriesFrom(p1, _repeated_NameIds_codec);
				break;
			case 26u:
				FilterInfos_.AddEntriesFrom(p1, _map_FilterInfos_codec);
				break;
			}
		}
	}
}
