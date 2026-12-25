using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class MountainGetNodesReq : IMessage<MountainGetNodesReq>, IMessage, IEquatable<MountainGetNodesReq>, IDeepCloneable<MountainGetNodesReq>
{
	private static readonly MessageParser<MountainGetNodesReq> _parser = new MessageParser<MountainGetNodesReq>(() => new MountainGetNodesReq());

	private UnknownFieldSet _unknownFields;

	public const int SelectDifficultyFieldNumber = 1;

	private bool SelectDifficulty_;

	public const int MountainIdFieldNumber = 2;

	private int MountainId_;

	[DebuggerNonUserCode]
	public static MessageParser<MountainGetNodesReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => MountainReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public bool SelectDifficulty
	{
		get
		{
			return SelectDifficulty_;
		}
		set
		{
			SelectDifficulty_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int MountainId
	{
		get
		{
			return MountainId_;
		}
		set
		{
			MountainId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public MountainGetNodesReq()
	{
	}

	[DebuggerNonUserCode]
	public MountainGetNodesReq(MountainGetNodesReq p1)
		: this()
	{
		SelectDifficulty_ = p1.SelectDifficulty_;
		MountainId_ = p1.MountainId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public MountainGetNodesReq Clone()
	{
		return new MountainGetNodesReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as MountainGetNodesReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(MountainGetNodesReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (SelectDifficulty != p1.SelectDifficulty)
		{
			return false;
		}
		if (MountainId != p1.MountainId)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (SelectDifficulty)
		{
			num ^= SelectDifficulty.GetHashCode();
		}
		if (MountainId != 0)
		{
			num ^= MountainId.GetHashCode();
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
		if (SelectDifficulty)
		{
			p1.WriteRawTag(8);
			p1.WriteBool(SelectDifficulty);
		}
		if (MountainId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(MountainId);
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
		if (SelectDifficulty)
		{
			num += 2;
		}
		if (MountainId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MountainId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(MountainGetNodesReq p1)
	{
		if (p1 != null)
		{
			if (p1.SelectDifficulty)
			{
				SelectDifficulty = p1.SelectDifficulty;
			}
			if (p1.MountainId != 0)
			{
				MountainId = p1.MountainId;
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
				SelectDifficulty = p1.ReadBool();
				break;
			case 16u:
				MountainId = p1.ReadInt32();
				break;
			}
		}
	}
}
