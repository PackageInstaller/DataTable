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
	public GlobalMissionRefreshNtf(GlobalMissionRefreshNtf _1)
		: this()
	{
		Infos_ = _1.Infos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public GlobalMissionRefreshNtf Clone()
	{
		return new GlobalMissionRefreshNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as GlobalMissionRefreshNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(GlobalMissionRefreshNtf _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (!Infos_.Equals(_1.Infos_))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		Infos_.WriteTo(_1, _repeated_Infos_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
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
	public void MergeFrom(GlobalMissionRefreshNtf _1)
	{
		if (_1 != null)
		{
			Infos_.Add(_1.Infos_);
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream _1)
	{
		uint num;
		while ((num = _1.ReadTag()) != 0)
		{
			if (num != 10)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, _1);
			}
			else
			{
				Infos_.AddEntriesFrom(_1, _repeated_Infos_codec);
			}
		}
	}
}
