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
	public ProBotGameAidBattleInfo(ProBotGameAidBattleInfo _1)
		: this()
	{
		UserId_ = _1.UserId_;
		CharInfo_ = ((_1.CharInfo_ != null) ? _1.CharInfo_.Clone() : null);
		IsConfirm_ = _1.IsConfirm_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProBotGameAidBattleInfo Clone()
	{
		return new ProBotGameAidBattleInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProBotGameAidBattleInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProBotGameAidBattleInfo _1)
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
		if (!object.Equals(CharInfo, _1.CharInfo))
		{
			return false;
		}
		if (IsConfirm != _1.IsConfirm)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (UserId.Length != 0)
		{
			_1.WriteRawTag(10);
			_1.WriteString(UserId);
		}
		if (CharInfo_ != null)
		{
			_1.WriteRawTag(18);
			_1.WriteMessage(CharInfo);
		}
		if (IsConfirm)
		{
			_1.WriteRawTag(24);
			_1.WriteBool(IsConfirm);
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
	public void MergeFrom(ProBotGameAidBattleInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.UserId.Length != 0)
		{
			UserId = _1.UserId;
		}
		if (_1.CharInfo_ != null)
		{
			if (CharInfo_ == null)
			{
				CharInfo_ = new ProCharInstanceInfo();
			}
			CharInfo.MergeFrom(_1.CharInfo);
		}
		if (_1.IsConfirm)
		{
			IsConfirm = _1.IsConfirm;
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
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
			case 18u:
				if (CharInfo_ == null)
				{
					CharInfo_ = new ProCharInstanceInfo();
				}
				_1.ReadMessage(CharInfo_);
				break;
			case 24u:
				IsConfirm = _1.ReadBool();
				break;
			}
		}
	}
}
