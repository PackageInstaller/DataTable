using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProSouShenMissionNPCInfo : IMessage<ProSouShenMissionNPCInfo>, IMessage, IEquatable<ProSouShenMissionNPCInfo>, IDeepCloneable<ProSouShenMissionNPCInfo>
{
	private static readonly MessageParser<ProSouShenMissionNPCInfo> _parser = new MessageParser<ProSouShenMissionNPCInfo>(() => new ProSouShenMissionNPCInfo());

	private UnknownFieldSet _unknownFields;

	public const int IdFieldNumber = 1;

	private int Id_;

	public const int UnlockedFieldNumber = 2;

	private bool Unlocked_;

	public const int CompletedFieldNumber = 3;

	private bool Completed_;

	[DebuggerNonUserCode]
	public static MessageParser<ProSouShenMissionNPCInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SouShenReflection.Descriptor.MessageTypes.get_Item(2);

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
	public bool Unlocked
	{
		get
		{
			return Unlocked_;
		}
		set
		{
			Unlocked_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool Completed
	{
		get
		{
			return Completed_;
		}
		set
		{
			Completed_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProSouShenMissionNPCInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProSouShenMissionNPCInfo(ProSouShenMissionNPCInfo _1)
		: this()
	{
		Id_ = _1.Id_;
		Unlocked_ = _1.Unlocked_;
		Completed_ = _1.Completed_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProSouShenMissionNPCInfo Clone()
	{
		return new ProSouShenMissionNPCInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProSouShenMissionNPCInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProSouShenMissionNPCInfo _1)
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
		if (Unlocked != _1.Unlocked)
		{
			return false;
		}
		if (Completed != _1.Completed)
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
		if (Unlocked)
		{
			num ^= Unlocked.GetHashCode();
		}
		if (Completed)
		{
			num ^= Completed.GetHashCode();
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
		if (Unlocked)
		{
			_1.WriteRawTag(16);
			_1.WriteBool(Unlocked);
		}
		if (Completed)
		{
			_1.WriteRawTag(24);
			_1.WriteBool(Completed);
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
		if (Unlocked)
		{
			num += 2;
		}
		if (Completed)
		{
			num += 2;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProSouShenMissionNPCInfo _1)
	{
		if (_1 != null)
		{
			if (_1.Id != 0)
			{
				Id = _1.Id;
			}
			if (_1.Unlocked)
			{
				Unlocked = _1.Unlocked;
			}
			if (_1.Completed)
			{
				Completed = _1.Completed;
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
				Unlocked = _1.ReadBool();
				break;
			case 24u:
				Completed = _1.ReadBool();
				break;
			}
		}
	}
}
