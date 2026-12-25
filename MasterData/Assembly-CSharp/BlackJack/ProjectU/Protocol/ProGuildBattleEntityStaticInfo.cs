using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProGuildBattleEntityStaticInfo : IMessage<ProGuildBattleEntityStaticInfo>, IMessage, IEquatable<ProGuildBattleEntityStaticInfo>, IDeepCloneable<ProGuildBattleEntityStaticInfo>
{
	private static readonly MessageParser<ProGuildBattleEntityStaticInfo> _parser = new MessageParser<ProGuildBattleEntityStaticInfo>(() => new ProGuildBattleEntityStaticInfo());

	private UnknownFieldSet _unknownFields;

	public const int BasicInfoFieldNumber = 1;

	private ProGuildBattleEntityBasicInfo BasicInfo_;

	public const int ApplyInfoFieldNumber = 2;

	private ProGuildBattleEntityApplyInfo ApplyInfo_;

	public const int BalanceInfoFieldNumber = 3;

	private ProGuildBattleEntityBalanceInfo BalanceInfo_;

	[DebuggerNonUserCode]
	public static MessageParser<ProGuildBattleEntityStaticInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(257);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public ProGuildBattleEntityBasicInfo BasicInfo
	{
		get
		{
			return BasicInfo_;
		}
		set
		{
			BasicInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProGuildBattleEntityApplyInfo ApplyInfo
	{
		get
		{
			return ApplyInfo_;
		}
		set
		{
			ApplyInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProGuildBattleEntityBalanceInfo BalanceInfo
	{
		get
		{
			return BalanceInfo_;
		}
		set
		{
			BalanceInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProGuildBattleEntityStaticInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProGuildBattleEntityStaticInfo(ProGuildBattleEntityStaticInfo p1)
		: this()
	{
		BasicInfo_ = ((p1.BasicInfo_ != null) ? p1.BasicInfo_.Clone() : null);
		ApplyInfo_ = ((p1.ApplyInfo_ != null) ? p1.ApplyInfo_.Clone() : null);
		BalanceInfo_ = ((p1.BalanceInfo_ != null) ? p1.BalanceInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProGuildBattleEntityStaticInfo Clone()
	{
		return new ProGuildBattleEntityStaticInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProGuildBattleEntityStaticInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProGuildBattleEntityStaticInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (!object.Equals(BasicInfo, p1.BasicInfo))
		{
			return false;
		}
		if (!object.Equals(ApplyInfo, p1.ApplyInfo))
		{
			return false;
		}
		if (!object.Equals(BalanceInfo, p1.BalanceInfo))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BasicInfo_ != null)
		{
			num ^= BasicInfo.GetHashCode();
		}
		if (ApplyInfo_ != null)
		{
			num ^= ApplyInfo.GetHashCode();
		}
		if (BalanceInfo_ != null)
		{
			num ^= BalanceInfo.GetHashCode();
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
		if (BasicInfo_ != null)
		{
			p1.WriteRawTag(10);
			p1.WriteMessage(BasicInfo);
		}
		if (ApplyInfo_ != null)
		{
			p1.WriteRawTag(18);
			p1.WriteMessage(ApplyInfo);
		}
		if (BalanceInfo_ != null)
		{
			p1.WriteRawTag(26);
			p1.WriteMessage(BalanceInfo);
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
		if (BasicInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(BasicInfo);
		}
		if (ApplyInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(ApplyInfo);
		}
		if (BalanceInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(BalanceInfo);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProGuildBattleEntityStaticInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.BasicInfo_ != null)
		{
			if (BasicInfo_ == null)
			{
				BasicInfo_ = new ProGuildBattleEntityBasicInfo();
			}
			BasicInfo.MergeFrom(p1.BasicInfo);
		}
		if (p1.ApplyInfo_ != null)
		{
			if (ApplyInfo_ == null)
			{
				ApplyInfo_ = new ProGuildBattleEntityApplyInfo();
			}
			ApplyInfo.MergeFrom(p1.ApplyInfo);
		}
		if (p1.BalanceInfo_ != null)
		{
			if (BalanceInfo_ == null)
			{
				BalanceInfo_ = new ProGuildBattleEntityBalanceInfo();
			}
			BalanceInfo.MergeFrom(p1.BalanceInfo);
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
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
				if (BasicInfo_ == null)
				{
					BasicInfo_ = new ProGuildBattleEntityBasicInfo();
				}
				p1.ReadMessage(BasicInfo_);
				break;
			case 18u:
				if (ApplyInfo_ == null)
				{
					ApplyInfo_ = new ProGuildBattleEntityApplyInfo();
				}
				p1.ReadMessage(ApplyInfo_);
				break;
			case 26u:
				if (BalanceInfo_ == null)
				{
					BalanceInfo_ = new ProGuildBattleEntityBalanceInfo();
				}
				p1.ReadMessage(BalanceInfo_);
				break;
			}
		}
	}
}
