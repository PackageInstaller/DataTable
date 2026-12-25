using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class GlobalMissionRefreshNtf : IMessage<GlobalMissionRefreshNtf>, IMessage, IEquatable<GlobalMissionRefreshNtf>, IDeepCloneable<GlobalMissionRefreshNtf>
{
	private static readonly MessageParser<GlobalMissionRefreshNtf> _parser = new MessageParser<GlobalMissionRefreshNtf>(() => new GlobalMissionRefreshNtf());

	private UnknownFieldSet _unknownFields;

	public const int InfosFieldNumber = 1;

	private static readonly FieldCodec<ProGlobalMissionInfo> _repeated_Infos_codec = FieldCodec.ForMessage(10u, ProGlobalMissionInfo.Parser);

	private readonly RepeatedField<ProGlobalMissionInfo> Infos_ = new RepeatedField<ProGlobalMissionInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<GlobalMissionRefreshNtf> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => MissionReflection.Descriptor.MessageTypes.get_Item(14);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<ProGlobalMissionInfo> Infos => Infos_;

	[DebuggerNonUserCode]
	public GlobalMissionRefreshNtf()
	{
	}

	[DebuggerNonUserCode]
	public GlobalMissionRefreshNtf(GlobalMissionRefreshNtf p1)
		: this()
	{
		Infos_ = p1.Infos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public GlobalMissionRefreshNtf Clone()
	{
		return new GlobalMissionRefreshNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as GlobalMissionRefreshNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(GlobalMissionRefreshNtf p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (!Infos_.Equals(p1.Infos_))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= Infos_.GetHashCode();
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
		Infos_.WriteTo(p1, _repeated_Infos_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += Infos_.CalculateSize(_repeated_Infos_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GlobalMissionRefreshNtf p1)
	{
		if (p1 != null)
		{
			Infos_.Add(p1.Infos_);
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream p1)
	{
		uint num;
		while ((num = p1.ReadTag()) != 0)
		{
			if (num != 10)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, p1);
			}
			else
			{
				Infos_.AddEntriesFrom(p1, _repeated_Infos_codec);
			}
		}
	}
}
