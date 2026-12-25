using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProChasmSubmitInfo : IMessage<ProChasmSubmitInfo>, IMessage, IEquatable<ProChasmSubmitInfo>, IDeepCloneable<ProChasmSubmitInfo>
{
	private static readonly MessageParser<ProChasmSubmitInfo> _parser = new MessageParser<ProChasmSubmitInfo>(() => new ProChasmSubmitInfo());

	private UnknownFieldSet _unknownFields;

	public const int UserIdFieldNumber = 1;

	private string UserId_ = "";

	public const int NameFieldNumber = 3;

	private string Name_ = "";

	public const int SubmitItemCountFieldNumber = 2;

	private int SubmitItemCount_;

	[DebuggerNonUserCode]
	public static MessageParser<ProChasmSubmitInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GlobalEventReflection.Descriptor.MessageTypes.get_Item(10);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public string UserId
	{
		get
		{
			return UserId_;
		}
		set
		{
			UserId_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string Name
	{
		get
		{
			return Name_;
		}
		set
		{
			Name_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int SubmitItemCount
	{
		get
		{
			return SubmitItemCount_;
		}
		set
		{
			SubmitItemCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProChasmSubmitInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProChasmSubmitInfo(ProChasmSubmitInfo p1)
		: this()
	{
		UserId_ = p1.UserId_;
		Name_ = p1.Name_;
		SubmitItemCount_ = p1.SubmitItemCount_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProChasmSubmitInfo Clone()
	{
		return new ProChasmSubmitInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProChasmSubmitInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProChasmSubmitInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (UserId != p1.UserId)
		{
			return false;
		}
		if (Name != p1.Name)
		{
			return false;
		}
		if (SubmitItemCount != p1.SubmitItemCount)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (UserId.Length != 0)
		{
			num ^= UserId.GetHashCode();
		}
		if (Name.Length != 0)
		{
			num ^= Name.GetHashCode();
		}
		if (SubmitItemCount != 0)
		{
			num ^= SubmitItemCount.GetHashCode();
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
		if (UserId.Length != 0)
		{
			p1.WriteRawTag(10);
			p1.WriteString(UserId);
		}
		if (SubmitItemCount != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(SubmitItemCount);
		}
		if (Name.Length != 0)
		{
			p1.WriteRawTag(26);
			p1.WriteString(Name);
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
		if (UserId.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(UserId);
		}
		if (Name.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Name);
		}
		if (SubmitItemCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SubmitItemCount);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProChasmSubmitInfo p1)
	{
		if (p1 != null)
		{
			if (p1.UserId.Length != 0)
			{
				UserId = p1.UserId;
			}
			if (p1.Name.Length != 0)
			{
				Name = p1.Name;
			}
			if (p1.SubmitItemCount != 0)
			{
				SubmitItemCount = p1.SubmitItemCount;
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
			case 10u:
				UserId = p1.ReadString();
				break;
			case 16u:
				SubmitItemCount = p1.ReadInt32();
				break;
			case 26u:
				Name = p1.ReadString();
				break;
			}
		}
	}
}
