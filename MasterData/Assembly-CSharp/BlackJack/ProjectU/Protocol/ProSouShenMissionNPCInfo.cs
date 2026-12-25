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
	public ProSouShenMissionNPCInfo(ProSouShenMissionNPCInfo p1)
		: this()
	{
		Id_ = p1.Id_;
		Unlocked_ = p1.Unlocked_;
		Completed_ = p1.Completed_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProSouShenMissionNPCInfo Clone()
	{
		return new ProSouShenMissionNPCInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProSouShenMissionNPCInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProSouShenMissionNPCInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Id != p1.Id)
		{
			return false;
		}
		if (Unlocked != p1.Unlocked)
		{
			return false;
		}
		if (Completed != p1.Completed)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (Id != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Id);
		}
		if (Unlocked)
		{
			p1.WriteRawTag(16);
			p1.WriteBool(Unlocked);
		}
		if (Completed)
		{
			p1.WriteRawTag(24);
			p1.WriteBool(Completed);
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
	public void MergeFrom(ProSouShenMissionNPCInfo p1)
	{
		if (p1 != null)
		{
			if (p1.Id != 0)
			{
				Id = p1.Id;
			}
			if (p1.Unlocked)
			{
				Unlocked = p1.Unlocked;
			}
			if (p1.Completed)
			{
				Completed = p1.Completed;
			}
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
			case 8u:
				Id = p1.ReadInt32();
				break;
			case 16u:
				Unlocked = p1.ReadBool();
				break;
			case 24u:
				Completed = p1.ReadBool();
				break;
			}
		}
	}
}
