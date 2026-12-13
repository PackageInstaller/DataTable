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
	public AbysslChallengeGlobalInfoUpdateNtf(AbysslChallengeGlobalInfoUpdateNtf _1)
		: this()
	{
		CurOpenLevelInfo_ = ((_1.CurOpenLevelInfo_ != null) ? _1.CurOpenLevelInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public AbysslChallengeGlobalInfoUpdateNtf Clone()
	{
		return new AbysslChallengeGlobalInfoUpdateNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as AbysslChallengeGlobalInfoUpdateNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(AbysslChallengeGlobalInfoUpdateNtf _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (!object.Equals(CurOpenLevelInfo, _1.CurOpenLevelInfo))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (CurOpenLevelInfo_ != null)
		{
			_1.WriteRawTag(10);
			_1.WriteMessage(CurOpenLevelInfo);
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
	public void MergeFrom(AbysslChallengeGlobalInfoUpdateNtf _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.CurOpenLevelInfo_ != null)
		{
			if (CurOpenLevelInfo_ == null)
			{
				CurOpenLevelInfo_ = new ProAbysslChallengeOpenLevelInfo();
			}
			CurOpenLevelInfo.MergeFrom(_1.CurOpenLevelInfo);
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream _1)
	{
		uint num;
		while ((num = _1.ReadTag()) != 0)
		{
			if (num != 10)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, _1);
				continue;
			}
			if (CurOpenLevelInfo_ == null)
			{
				CurOpenLevelInfo_ = new ProAbysslChallengeOpenLevelInfo();
			}
			_1.ReadMessage(CurOpenLevelInfo_);
		}
	}
}
