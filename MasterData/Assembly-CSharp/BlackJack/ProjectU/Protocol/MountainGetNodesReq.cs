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
	public MountainGetNodesReq(MountainGetNodesReq _1)
		: this()
	{
		SelectDifficulty_ = _1.SelectDifficulty_;
		MountainId_ = _1.MountainId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public MountainGetNodesReq Clone()
	{
		return new MountainGetNodesReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as MountainGetNodesReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(MountainGetNodesReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (SelectDifficulty != _1.SelectDifficulty)
		{
			return false;
		}
		if (MountainId != _1.MountainId)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (SelectDifficulty)
		{
			_1.WriteRawTag(8);
			_1.WriteBool(SelectDifficulty);
		}
		if (MountainId != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(MountainId);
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
	public void MergeFrom(MountainGetNodesReq _1)
	{
		if (_1 != null)
		{
			if (_1.SelectDifficulty)
			{
				SelectDifficulty = _1.SelectDifficulty;
			}
			if (_1.MountainId != 0)
			{
				MountainId = _1.MountainId;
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
				SelectDifficulty = _1.ReadBool();
				break;
			case 16u:
				MountainId = _1.ReadInt32();
				break;
			}
		}
	}
}
