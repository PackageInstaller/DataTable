using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProPeakArenaTeamCharInfo : IMessage<ProPeakArenaTeamCharInfo>, IMessage, IEquatable<ProPeakArenaTeamCharInfo>, IDeepCloneable<ProPeakArenaTeamCharInfo>
{
	private static readonly MessageParser<ProPeakArenaTeamCharInfo> _parser = new MessageParser<ProPeakArenaTeamCharInfo>(() => new ProPeakArenaTeamCharInfo());

	private UnknownFieldSet _unknownFields;

	public const int CharIdFieldNumber = 1;

	private int CharId_;

	public const int SkinIdFieldNumber = 2;

	private int SkinId_;

	public const int KillNumFieldNumber = 3;

	private int KillNum_;

	public const int SpecialTagFieldNumber = 4;

	private int SpecialTag_;

	[DebuggerNonUserCode]
	public static MessageParser<ProPeakArenaTeamCharInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => PeakArenaProtocolReflection.Descriptor.MessageTypes.get_Item(79);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int CharId
	{
		get
		{
			return CharId_;
		}
		set
		{
			CharId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SkinId
	{
		get
		{
			return SkinId_;
		}
		set
		{
			SkinId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int KillNum
	{
		get
		{
			return KillNum_;
		}
		set
		{
			KillNum_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SpecialTag
	{
		get
		{
			return SpecialTag_;
		}
		set
		{
			SpecialTag_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProPeakArenaTeamCharInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProPeakArenaTeamCharInfo(ProPeakArenaTeamCharInfo _1)
		: this()
	{
		CharId_ = _1.CharId_;
		SkinId_ = _1.SkinId_;
		KillNum_ = _1.KillNum_;
		SpecialTag_ = _1.SpecialTag_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProPeakArenaTeamCharInfo Clone()
	{
		return new ProPeakArenaTeamCharInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProPeakArenaTeamCharInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProPeakArenaTeamCharInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (CharId != _1.CharId)
		{
			return false;
		}
		if (SkinId != _1.SkinId)
		{
			return false;
		}
		if (KillNum != _1.KillNum)
		{
			return false;
		}
		if (SpecialTag != _1.SpecialTag)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (CharId != 0)
		{
			num ^= CharId.GetHashCode();
		}
		if (SkinId != 0)
		{
			num ^= SkinId.GetHashCode();
		}
		if (KillNum != 0)
		{
			num ^= KillNum.GetHashCode();
		}
		if (SpecialTag != 0)
		{
			num ^= SpecialTag.GetHashCode();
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
		if (CharId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(CharId);
		}
		if (SkinId != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(SkinId);
		}
		if (KillNum != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(KillNum);
		}
		if (SpecialTag != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(SpecialTag);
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
		if (CharId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CharId);
		}
		if (SkinId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SkinId);
		}
		if (KillNum != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(KillNum);
		}
		if (SpecialTag != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SpecialTag);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProPeakArenaTeamCharInfo _1)
	{
		if (_1 != null)
		{
			if (_1.CharId != 0)
			{
				CharId = _1.CharId;
			}
			if (_1.SkinId != 0)
			{
				SkinId = _1.SkinId;
			}
			if (_1.KillNum != 0)
			{
				KillNum = _1.KillNum;
			}
			if (_1.SpecialTag != 0)
			{
				SpecialTag = _1.SpecialTag;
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
				CharId = _1.ReadInt32();
				break;
			case 16u:
				SkinId = _1.ReadInt32();
				break;
			case 24u:
				KillNum = _1.ReadInt32();
				break;
			case 32u:
				SpecialTag = _1.ReadInt32();
				break;
			}
		}
	}
}
