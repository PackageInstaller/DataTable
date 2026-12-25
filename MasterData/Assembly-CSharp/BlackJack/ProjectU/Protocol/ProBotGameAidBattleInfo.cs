using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProBotGameAidBattleInfo : IMessage<ProBotGameAidBattleInfo>, IMessage, IEquatable<ProBotGameAidBattleInfo>, IDeepCloneable<ProBotGameAidBattleInfo>
{
	private static readonly MessageParser<ProBotGameAidBattleInfo> _parser = new MessageParser<ProBotGameAidBattleInfo>(() => new ProBotGameAidBattleInfo());

	private UnknownFieldSet _unknownFields;

	public const int UserIdFieldNumber = 1;

	private string UserId_ = "";

	public const int CharInfoFieldNumber = 2;

	private ProCharInstanceInfo CharInfo_;

	public const int IsConfirmFieldNumber = 3;

	private bool IsConfirm_;

	[DebuggerNonUserCode]
	public static MessageParser<ProBotGameAidBattleInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(77);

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
	public ProCharInstanceInfo CharInfo
	{
		get
		{
			return CharInfo_;
		}
		set
		{
			CharInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IsConfirm
	{
		get
		{
			return IsConfirm_;
		}
		set
		{
			IsConfirm_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProBotGameAidBattleInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProBotGameAidBattleInfo(ProBotGameAidBattleInfo p1)
		: this()
	{
		UserId_ = p1.UserId_;
		CharInfo_ = ((p1.CharInfo_ != null) ? p1.CharInfo_.Clone() : null);
		IsConfirm_ = p1.IsConfirm_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProBotGameAidBattleInfo Clone()
	{
		return new ProBotGameAidBattleInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProBotGameAidBattleInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProBotGameAidBattleInfo p1)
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
		if (!object.Equals(CharInfo, p1.CharInfo))
		{
			return false;
		}
		if (IsConfirm != p1.IsConfirm)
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
		if (CharInfo_ != null)
		{
			num ^= CharInfo.GetHashCode();
		}
		if (IsConfirm)
		{
			num ^= IsConfirm.GetHashCode();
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
		if (CharInfo_ != null)
		{
			p1.WriteRawTag(18);
			p1.WriteMessage(CharInfo);
		}
		if (IsConfirm)
		{
			p1.WriteRawTag(24);
			p1.WriteBool(IsConfirm);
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
		if (CharInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(CharInfo);
		}
		if (IsConfirm)
		{
			num += 2;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProBotGameAidBattleInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.UserId.Length != 0)
		{
			UserId = p1.UserId;
		}
		if (p1.CharInfo_ != null)
		{
			if (CharInfo_ == null)
			{
				CharInfo_ = new ProCharInstanceInfo();
			}
			CharInfo.MergeFrom(p1.CharInfo);
		}
		if (p1.IsConfirm)
		{
			IsConfirm = p1.IsConfirm;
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
				UserId = p1.ReadString();
				break;
			case 18u:
				if (CharInfo_ == null)
				{
					CharInfo_ = new ProCharInstanceInfo();
				}
				p1.ReadMessage(CharInfo_);
				break;
			case 24u:
				IsConfirm = p1.ReadBool();
				break;
			}
		}
	}
}
