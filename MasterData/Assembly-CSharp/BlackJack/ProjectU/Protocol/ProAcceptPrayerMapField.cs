using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProAcceptPrayerMapField : IMessage<ProAcceptPrayerMapField>, IMessage, IEquatable<ProAcceptPrayerMapField>, IDeepCloneable<ProAcceptPrayerMapField>
{
	private static readonly MessageParser<ProAcceptPrayerMapField> _parser = new MessageParser<ProAcceptPrayerMapField>(() => new ProAcceptPrayerMapField());

	private UnknownFieldSet _unknownFields;

	public const int DaysFieldNumber = 1;

	private int Days_;

	public const int MissionIdFieldNumber = 2;

	private int MissionId_;

	[DebuggerNonUserCode]
	public static MessageParser<ProAcceptPrayerMapField> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(157);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Days
	{
		get
		{
			return Days_;
		}
		set
		{
			Days_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int MissionId
	{
		get
		{
			return MissionId_;
		}
		set
		{
			MissionId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProAcceptPrayerMapField()
	{
	}

	[DebuggerNonUserCode]
	public ProAcceptPrayerMapField(ProAcceptPrayerMapField _1)
		: this()
	{
		Days_ = _1.Days_;
		MissionId_ = _1.MissionId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProAcceptPrayerMapField Clone()
	{
		return new ProAcceptPrayerMapField(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProAcceptPrayerMapField);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProAcceptPrayerMapField _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Days != _1.Days)
		{
			return false;
		}
		if (MissionId != _1.MissionId)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Days != 0)
		{
			num ^= Days.GetHashCode();
		}
		if (MissionId != 0)
		{
			num ^= MissionId.GetHashCode();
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (Days != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Days);
		}
		if (MissionId != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(MissionId);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (Days != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Days);
		}
		if (MissionId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MissionId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProAcceptPrayerMapField _1)
	{
		if (_1 != null)
		{
			if (_1.Days != 0)
			{
				Days = _1.Days;
			}
			if (_1.MissionId != 0)
			{
				MissionId = _1.MissionId;
			}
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
			case 8u:
				Days = _1.ReadInt32();
				break;
			case 16u:
				MissionId = _1.ReadInt32();
				break;
			}
		}
	}
}
