using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class MissionAcceptedNtf : IMessage<MissionAcceptedNtf>, IMessage, IEquatable<MissionAcceptedNtf>, IDeepCloneable<MissionAcceptedNtf>
{
	private static readonly MessageParser<MissionAcceptedNtf> _parser = new MessageParser<MissionAcceptedNtf>(() => new MissionAcceptedNtf());

	private UnknownFieldSet _unknownFields;

	public const int missionFieldNumber = 1;

	private ProProcessingMissionInfo mission_;

	[DebuggerNonUserCode]
	public static MessageParser<MissionAcceptedNtf> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => MissionReflection.Descriptor.MessageTypes.get_Item(8);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public ProProcessingMissionInfo mission
	{
		get
		{
			return mission_;
		}
		set
		{
			mission_ = value;
		}
	}

	[DebuggerNonUserCode]
	public MissionAcceptedNtf()
	{
	}

	[DebuggerNonUserCode]
	public MissionAcceptedNtf(MissionAcceptedNtf p1)
		: this()
	{
		mission_ = ((p1.mission_ != null) ? p1.mission_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public MissionAcceptedNtf Clone()
	{
		return new MissionAcceptedNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as MissionAcceptedNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(MissionAcceptedNtf p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (!object.Equals(mission, p1.mission))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (mission_ != null)
		{
			num ^= mission.GetHashCode();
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (mission_ != null)
		{
			p1.WriteRawTag(10);
			p1.WriteMessage(mission);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (mission_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(mission);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(MissionAcceptedNtf p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.mission_ != null)
		{
			if (mission_ == null)
			{
				mission_ = new ProProcessingMissionInfo();
			}
			mission.MergeFrom(p1.mission);
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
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
				continue;
			}
			if (mission_ == null)
			{
				mission_ = new ProProcessingMissionInfo();
			}
			p1.ReadMessage(mission_);
		}
	}
}
