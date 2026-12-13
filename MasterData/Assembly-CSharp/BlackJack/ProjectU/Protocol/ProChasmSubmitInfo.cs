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
	public ProChasmSubmitInfo(ProChasmSubmitInfo _1)
		: this()
	{
		UserId_ = _1.UserId_;
		Name_ = _1.Name_;
		SubmitItemCount_ = _1.SubmitItemCount_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProChasmSubmitInfo Clone()
	{
		return new ProChasmSubmitInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProChasmSubmitInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProChasmSubmitInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (UserId != _1.UserId)
		{
			return false;
		}
		if (Name != _1.Name)
		{
			return false;
		}
		if (SubmitItemCount != _1.SubmitItemCount)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (UserId.Length != 0)
		{
			_1.WriteRawTag(10);
			_1.WriteString(UserId);
		}
		if (SubmitItemCount != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(SubmitItemCount);
		}
		if (Name.Length != 0)
		{
			_1.WriteRawTag(26);
			_1.WriteString(Name);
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
	public void MergeFrom(ProChasmSubmitInfo _1)
	{
		if (_1 != null)
		{
			if (_1.UserId.Length != 0)
			{
				UserId = _1.UserId;
			}
			if (_1.Name.Length != 0)
			{
				Name = _1.Name;
			}
			if (_1.SubmitItemCount != 0)
			{
				SubmitItemCount = _1.SubmitItemCount;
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
			case 10u:
				UserId = _1.ReadString();
				break;
			case 16u:
				SubmitItemCount = _1.ReadInt32();
				break;
			case 26u:
				Name = _1.ReadString();
				break;
			}
		}
	}
}
