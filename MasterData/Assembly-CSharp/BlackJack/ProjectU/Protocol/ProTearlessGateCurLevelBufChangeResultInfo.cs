using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProTearlessGateCurLevelBufChangeResultInfo : IMessage<ProTearlessGateCurLevelBufChangeResultInfo>, IMessage, IEquatable<ProTearlessGateCurLevelBufChangeResultInfo>, IDeepCloneable<ProTearlessGateCurLevelBufChangeResultInfo>
{
	private static readonly MessageParser<ProTearlessGateCurLevelBufChangeResultInfo> _parser = new MessageParser<ProTearlessGateCurLevelBufChangeResultInfo>(() => new ProTearlessGateCurLevelBufChangeResultInfo());

	private UnknownFieldSet _unknownFields;

	public const int IsAddFieldNumber = 1;

	private bool IsAdd_;

	public const int BufIdFieldNumber = 2;

	private int BufId_;

	[DebuggerNonUserCode]
	public static MessageParser<ProTearlessGateCurLevelBufChangeResultInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => TearlessGateReflection.Descriptor.MessageTypes.get_Item(36);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public bool IsAdd
	{
		get
		{
			return IsAdd_;
		}
		set
		{
			IsAdd_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int BufId
	{
		get
		{
			return BufId_;
		}
		set
		{
			BufId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProTearlessGateCurLevelBufChangeResultInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProTearlessGateCurLevelBufChangeResultInfo(ProTearlessGateCurLevelBufChangeResultInfo _1)
		: this()
	{
		IsAdd_ = _1.IsAdd_;
		BufId_ = _1.BufId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProTearlessGateCurLevelBufChangeResultInfo Clone()
	{
		return new ProTearlessGateCurLevelBufChangeResultInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProTearlessGateCurLevelBufChangeResultInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProTearlessGateCurLevelBufChangeResultInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (IsAdd != _1.IsAdd)
		{
			return false;
		}
		if (BufId != _1.BufId)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (IsAdd)
		{
			num ^= IsAdd.GetHashCode();
		}
		if (BufId != 0)
		{
			num ^= BufId.GetHashCode();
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
		if (IsAdd)
		{
			_1.WriteRawTag(8);
			_1.WriteBool(IsAdd);
		}
		if (BufId != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(BufId);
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
		if (IsAdd)
		{
			num += 2;
		}
		if (BufId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BufId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProTearlessGateCurLevelBufChangeResultInfo _1)
	{
		if (_1 != null)
		{
			if (_1.IsAdd)
			{
				IsAdd = _1.IsAdd;
			}
			if (_1.BufId != 0)
			{
				BufId = _1.BufId;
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
				IsAdd = _1.ReadBool();
				break;
			case 16u:
				BufId = _1.ReadInt32();
				break;
			}
		}
	}
}
