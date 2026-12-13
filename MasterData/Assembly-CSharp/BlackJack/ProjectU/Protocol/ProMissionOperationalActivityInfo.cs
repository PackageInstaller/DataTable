using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProMissionOperationalActivityInfo : IMessage<ProMissionOperationalActivityInfo>, IMessage, IEquatable<ProMissionOperationalActivityInfo>, IDeepCloneable<ProMissionOperationalActivityInfo>
{
	private static readonly MessageParser<ProMissionOperationalActivityInfo> _parser = new MessageParser<ProMissionOperationalActivityInfo>(() => new ProMissionOperationalActivityInfo());

	private UnknownFieldSet _unknownFields;

	public const int MissionsFieldNumber = 1;

	private static readonly FieldCodec<ProOperationalActivityEmbedMission> _repeated_Missions_codec = FieldCodec.ForMessage(10u, ProOperationalActivityEmbedMission.Parser);

	private readonly RepeatedField<ProOperationalActivityEmbedMission> Missions_ = new RepeatedField<ProOperationalActivityEmbedMission>();

	[DebuggerNonUserCode]
	public static MessageParser<ProMissionOperationalActivityInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(147);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<ProOperationalActivityEmbedMission> Missions => Missions_;

	[DebuggerNonUserCode]
	public ProMissionOperationalActivityInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProMissionOperationalActivityInfo(ProMissionOperationalActivityInfo _1)
		: this()
	{
		Missions_ = _1.Missions_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProMissionOperationalActivityInfo Clone()
	{
		return new ProMissionOperationalActivityInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProMissionOperationalActivityInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProMissionOperationalActivityInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (!Missions_.Equals(_1.Missions_))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= Missions_.GetHashCode();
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
		Missions_.WriteTo(_1, _repeated_Missions_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += Missions_.CalculateSize(_repeated_Missions_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProMissionOperationalActivityInfo _1)
	{
		if (_1 != null)
		{
			Missions_.Add(_1.Missions_);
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
				Missions_.AddEntriesFrom(_1, _repeated_Missions_codec);
			}
		}
	}
}
