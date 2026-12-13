using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProSouShenPVPAlterEffectInfo : IMessage<ProSouShenPVPAlterEffectInfo>, IMessage, IEquatable<ProSouShenPVPAlterEffectInfo>, IDeepCloneable<ProSouShenPVPAlterEffectInfo>
{
	private static readonly MessageParser<ProSouShenPVPAlterEffectInfo> _parser = new MessageParser<ProSouShenPVPAlterEffectInfo>(() => new ProSouShenPVPAlterEffectInfo());

	private UnknownFieldSet _unknownFields;

	public const int IdFieldNumber = 1;

	private int Id_;

	public const int EndTimeFieldNumber = 2;

	private long EndTime_;

	[DebuggerNonUserCode]
	public static MessageParser<ProSouShenPVPAlterEffectInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SouShenReflection.Descriptor.MessageTypes.get_Item(5);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Id
	{
		get
		{
			return Id_;
		}
		set
		{
			Id_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long EndTime
	{
		get
		{
			return EndTime_;
		}
		set
		{
			EndTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProSouShenPVPAlterEffectInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProSouShenPVPAlterEffectInfo(ProSouShenPVPAlterEffectInfo _1)
		: this()
	{
		Id_ = _1.Id_;
		EndTime_ = _1.EndTime_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProSouShenPVPAlterEffectInfo Clone()
	{
		return new ProSouShenPVPAlterEffectInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProSouShenPVPAlterEffectInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProSouShenPVPAlterEffectInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Id != _1.Id)
		{
			return false;
		}
		if (EndTime != _1.EndTime)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Id != 0)
		{
			num ^= Id.GetHashCode();
		}
		if (EndTime != 0L)
		{
			num ^= EndTime.GetHashCode();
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
		if (Id != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Id);
		}
		if (EndTime != 0L)
		{
			_1.WriteRawTag(16);
			_1.WriteInt64(EndTime);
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
		if (Id != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Id);
		}
		if (EndTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(EndTime);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProSouShenPVPAlterEffectInfo _1)
	{
		if (_1 != null)
		{
			if (_1.Id != 0)
			{
				Id = _1.Id;
			}
			if (_1.EndTime != 0L)
			{
				EndTime = _1.EndTime;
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
				Id = _1.ReadInt32();
				break;
			case 16u:
				EndTime = _1.ReadInt64();
				break;
			}
		}
	}
}
