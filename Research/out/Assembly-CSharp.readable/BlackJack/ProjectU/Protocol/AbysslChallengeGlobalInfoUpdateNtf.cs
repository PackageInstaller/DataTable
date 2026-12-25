using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class AbysslChallengeGlobalInfoUpdateNtf : IMessage<AbysslChallengeGlobalInfoUpdateNtf>, IMessage, IEquatable<AbysslChallengeGlobalInfoUpdateNtf>, IDeepCloneable<AbysslChallengeGlobalInfoUpdateNtf>
{
	private static readonly MessageParser<AbysslChallengeGlobalInfoUpdateNtf> _parser = new MessageParser<AbysslChallengeGlobalInfoUpdateNtf>(() => new AbysslChallengeGlobalInfoUpdateNtf());

	private UnknownFieldSet _unknownFields;

	public const int CurOpenLevelInfoFieldNumber = 1;

	private ProAbysslChallengeOpenLevelInfo CurOpenLevelInfo_;

	[DebuggerNonUserCode]
	public static MessageParser<AbysslChallengeGlobalInfoUpdateNtf> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => AbysslChallengeReflection.Descriptor.MessageTypes.get_Item(6);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public ProAbysslChallengeOpenLevelInfo CurOpenLevelInfo
	{
		get
		{
			return CurOpenLevelInfo_;
		}
		set
		{
			CurOpenLevelInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public AbysslChallengeGlobalInfoUpdateNtf()
	{
	}

	[DebuggerNonUserCode]
	public AbysslChallengeGlobalInfoUpdateNtf(AbysslChallengeGlobalInfoUpdateNtf p1)
		: this()
	{
		CurOpenLevelInfo_ = ((p1.CurOpenLevelInfo_ != null) ? p1.CurOpenLevelInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public AbysslChallengeGlobalInfoUpdateNtf Clone()
	{
		return new AbysslChallengeGlobalInfoUpdateNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as AbysslChallengeGlobalInfoUpdateNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(AbysslChallengeGlobalInfoUpdateNtf p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (!object.Equals(CurOpenLevelInfo, p1.CurOpenLevelInfo))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (CurOpenLevelInfo_ != null)
		{
			num ^= CurOpenLevelInfo.GetHashCode();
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
		if (CurOpenLevelInfo_ != null)
		{
			p1.WriteRawTag(10);
			p1.WriteMessage(CurOpenLevelInfo);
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
		if (CurOpenLevelInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(CurOpenLevelInfo);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(AbysslChallengeGlobalInfoUpdateNtf p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.CurOpenLevelInfo_ != null)
		{
			if (CurOpenLevelInfo_ == null)
			{
				CurOpenLevelInfo_ = new ProAbysslChallengeOpenLevelInfo();
			}
			CurOpenLevelInfo.MergeFrom(p1.CurOpenLevelInfo);
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream p1)
	{
		uint num;
		while ((num = p1.ReadTag()) != 0)
		{
			if (num != 10)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, p1);
				continue;
			}
			if (CurOpenLevelInfo_ == null)
			{
				CurOpenLevelInfo_ = new ProAbysslChallengeOpenLevelInfo();
			}
			p1.ReadMessage(CurOpenLevelInfo_);
		}
	}
}
