using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class SoulFilterPlanGetExportedInfoAck : IMessage<SoulFilterPlanGetExportedInfoAck>, IMessage, IEquatable<SoulFilterPlanGetExportedInfoAck>, IDeepCloneable<SoulFilterPlanGetExportedInfoAck>
{
	private static readonly MessageParser<SoulFilterPlanGetExportedInfoAck> _parser = new MessageParser<SoulFilterPlanGetExportedInfoAck>(() => new SoulFilterPlanGetExportedInfoAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int SharerFieldNumber = 2;

	private ProPlayerSimplestInfo Sharer_;

	public const int FilterPlanInfosFieldNumber = 3;

	private static readonly FieldCodec<ProSoulFilterPlanInfo> _repeated_FilterPlanInfos_codec = FieldCodec.ForMessage(26u, ProSoulFilterPlanInfo.Parser);

	private readonly RepeatedField<ProSoulFilterPlanInfo> FilterPlanInfos_ = new RepeatedField<ProSoulFilterPlanInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<SoulFilterPlanGetExportedInfoAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SoulPlanReflection.Descriptor.MessageTypes.get_Item(19);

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
	public ProPlayerSimplestInfo Sharer
	{
		get
		{
			return Sharer_;
		}
		set
		{
			Sharer_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProSoulFilterPlanInfo> FilterPlanInfos => FilterPlanInfos_;

	[DebuggerNonUserCode]
	public SoulFilterPlanGetExportedInfoAck()
	{
	}

	[DebuggerNonUserCode]
	public SoulFilterPlanGetExportedInfoAck(SoulFilterPlanGetExportedInfoAck p1)
		: this()
	{
		Result_ = p1.Result_;
		Sharer_ = ((p1.Sharer_ != null) ? p1.Sharer_.Clone() : null);
		FilterPlanInfos_ = p1.FilterPlanInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SoulFilterPlanGetExportedInfoAck Clone()
	{
		return new SoulFilterPlanGetExportedInfoAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as SoulFilterPlanGetExportedInfoAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(SoulFilterPlanGetExportedInfoAck p1)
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
		if (!object.Equals(Sharer, p1.Sharer))
		{
			return false;
		}
		if (!FilterPlanInfos_.Equals(p1.FilterPlanInfos_))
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
		if (Sharer_ != null)
		{
			num ^= Sharer.GetHashCode();
		}
		num ^= FilterPlanInfos_.GetHashCode();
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
		if (Sharer_ != null)
		{
			p1.WriteRawTag(18);
			p1.WriteMessage(Sharer);
		}
		FilterPlanInfos_.WriteTo(p1, _repeated_FilterPlanInfos_codec);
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
		if (Sharer_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(Sharer);
		}
		num += FilterPlanInfos_.CalculateSize(_repeated_FilterPlanInfos_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SoulFilterPlanGetExportedInfoAck p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.Result != 0)
		{
			Result = p1.Result;
		}
		if (p1.Sharer_ != null)
		{
			if (Sharer_ == null)
			{
				Sharer_ = new ProPlayerSimplestInfo();
			}
			Sharer.MergeFrom(p1.Sharer);
		}
		FilterPlanInfos_.Add(p1.FilterPlanInfos_);
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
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
			case 18u:
				if (Sharer_ == null)
				{
					Sharer_ = new ProPlayerSimplestInfo();
				}
				p1.ReadMessage(Sharer_);
				break;
			case 26u:
				FilterPlanInfos_.AddEntriesFrom(p1, _repeated_FilterPlanInfos_codec);
				break;
			}
		}
	}
}
