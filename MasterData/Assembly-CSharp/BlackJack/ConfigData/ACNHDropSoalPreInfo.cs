using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ACNHDropSoalPreInfo : IMessage<ACNHDropSoalPreInfo>, IMessage, IEquatable<ACNHDropSoalPreInfo>, IDeepCloneable<ACNHDropSoalPreInfo>
{
	private static readonly MessageParser<ACNHDropSoalPreInfo> _parser = new MessageParser<ACNHDropSoalPreInfo>(() => new ACNHDropSoalPreInfo());

	private UnknownFieldSet _unknownFields;

	public const int StartWeekFieldNumber = 1;

	private int StartWeek_;

	public const int SoalItemIdFieldNumber = 2;

	private int SoalItemId_;

	[DebuggerNonUserCode]
	public static MessageParser<ACNHDropSoalPreInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SubDataDefineReflection.Descriptor.MessageTypes.get_Item(5);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int StartWeek
	{
		get
		{
			return StartWeek_;
		}
		set
		{
			StartWeek_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SoalItemId
	{
		get
		{
			return SoalItemId_;
		}
		set
		{
			SoalItemId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ACNHDropSoalPreInfo()
	{
	}

	[DebuggerNonUserCode]
	public ACNHDropSoalPreInfo(ACNHDropSoalPreInfo _1)
		: this()
	{
		StartWeek_ = _1.StartWeek_;
		SoalItemId_ = _1.SoalItemId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ACNHDropSoalPreInfo Clone()
	{
		return new ACNHDropSoalPreInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ACNHDropSoalPreInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ACNHDropSoalPreInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (StartWeek != _1.StartWeek)
		{
			return false;
		}
		if (SoalItemId != _1.SoalItemId)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (StartWeek != 0)
		{
			num ^= StartWeek.GetHashCode();
		}
		if (SoalItemId != 0)
		{
			num ^= SoalItemId.GetHashCode();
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
		if (StartWeek != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(StartWeek);
		}
		if (SoalItemId != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(SoalItemId);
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
		if (StartWeek != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(StartWeek);
		}
		if (SoalItemId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SoalItemId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ACNHDropSoalPreInfo _1)
	{
		if (_1 != null)
		{
			if (_1.StartWeek != 0)
			{
				StartWeek = _1.StartWeek;
			}
			if (_1.SoalItemId != 0)
			{
				SoalItemId = _1.SoalItemId;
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
				StartWeek = _1.ReadInt32();
				break;
			case 16u:
				SoalItemId = _1.ReadInt32();
				break;
			}
		}
	}
}
