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
	public ProPeakArenaTeamCharInfo(ProPeakArenaTeamCharInfo p1)
		: this()
	{
		CharId_ = p1.CharId_;
		SkinId_ = p1.SkinId_;
		KillNum_ = p1.KillNum_;
		SpecialTag_ = p1.SpecialTag_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProPeakArenaTeamCharInfo Clone()
	{
		return new ProPeakArenaTeamCharInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProPeakArenaTeamCharInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProPeakArenaTeamCharInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (CharId != p1.CharId)
		{
			return false;
		}
		if (SkinId != p1.SkinId)
		{
			return false;
		}
		if (KillNum != p1.KillNum)
		{
			return false;
		}
		if (SpecialTag != p1.SpecialTag)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (CharId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(CharId);
		}
		if (SkinId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(SkinId);
		}
		if (KillNum != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(KillNum);
		}
		if (SpecialTag != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(SpecialTag);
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
	public void MergeFrom(ProPeakArenaTeamCharInfo p1)
	{
		if (p1 != null)
		{
			if (p1.CharId != 0)
			{
				CharId = p1.CharId;
			}
			if (p1.SkinId != 0)
			{
				SkinId = p1.SkinId;
			}
			if (p1.KillNum != 0)
			{
				KillNum = p1.KillNum;
			}
			if (p1.SpecialTag != 0)
			{
				SpecialTag = p1.SpecialTag;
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
				CharId = p1.ReadInt32();
				break;
			case 16u:
				SkinId = p1.ReadInt32();
				break;
			case 24u:
				KillNum = p1.ReadInt32();
				break;
			case 32u:
				SpecialTag = p1.ReadInt32();
				break;
			}
		}
	}
}
