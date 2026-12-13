using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProPeakArenaPublicBoxCharacterInfo : IMessage<ProPeakArenaPublicBoxCharacterInfo>, IMessage, IEquatable<ProPeakArenaPublicBoxCharacterInfo>, IDeepCloneable<ProPeakArenaPublicBoxCharacterInfo>
{
	private static readonly MessageParser<ProPeakArenaPublicBoxCharacterInfo> _parser = new MessageParser<ProPeakArenaPublicBoxCharacterInfo>(() => new ProPeakArenaPublicBoxCharacterInfo());

	private UnknownFieldSet _unknownFields;

	public const int UserIdFieldNumber = 1;

	private string UserId_ = "";

	public const int UserNameFieldNumber = 2;

	private string UserName_ = "";

	public const int CharInstanceFieldNumber = 3;

	private ProCharInstanceInfo CharInstance_;

	[DebuggerNonUserCode]
	public static MessageParser<ProPeakArenaPublicBoxCharacterInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => PeakArenaProtocolReflection.Descriptor.MessageTypes.get_Item(34);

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
	public string UserName
	{
		get
		{
			return UserName_;
		}
		set
		{
			UserName_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public ProCharInstanceInfo CharInstance
	{
		get
		{
			return CharInstance_;
		}
		set
		{
			CharInstance_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProPeakArenaPublicBoxCharacterInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProPeakArenaPublicBoxCharacterInfo(ProPeakArenaPublicBoxCharacterInfo _1)
		: this()
	{
		UserId_ = _1.UserId_;
		UserName_ = _1.UserName_;
		CharInstance_ = ((_1.CharInstance_ != null) ? _1.CharInstance_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProPeakArenaPublicBoxCharacterInfo Clone()
	{
		return new ProPeakArenaPublicBoxCharacterInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProPeakArenaPublicBoxCharacterInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProPeakArenaPublicBoxCharacterInfo _1)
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
		if (UserName != _1.UserName)
		{
			return false;
		}
		if (!object.Equals(CharInstance, _1.CharInstance))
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
		if (UserName.Length != 0)
		{
			num ^= UserName.GetHashCode();
		}
		if (CharInstance_ != null)
		{
			num ^= CharInstance.GetHashCode();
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
		if (UserName.Length != 0)
		{
			_1.WriteRawTag(18);
			_1.WriteString(UserName);
		}
		if (CharInstance_ != null)
		{
			_1.WriteRawTag(26);
			_1.WriteMessage(CharInstance);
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
		if (UserName.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(UserName);
		}
		if (CharInstance_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(CharInstance);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProPeakArenaPublicBoxCharacterInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.UserId.Length != 0)
		{
			UserId = _1.UserId;
		}
		if (_1.UserName.Length != 0)
		{
			UserName = _1.UserName;
		}
		if (_1.CharInstance_ != null)
		{
			if (CharInstance_ == null)
			{
				CharInstance_ = new ProCharInstanceInfo();
			}
			CharInstance.MergeFrom(_1.CharInstance);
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
				UserName = _1.ReadString();
				break;
			case 26u:
				if (CharInstance_ == null)
				{
					CharInstance_ = new ProCharInstanceInfo();
				}
				_1.ReadMessage(CharInstance_);
				break;
			}
		}
	}
}
