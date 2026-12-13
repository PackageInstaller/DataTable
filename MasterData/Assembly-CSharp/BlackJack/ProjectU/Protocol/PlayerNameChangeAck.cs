using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class PlayerNameChangeAck : IMessage<PlayerNameChangeAck>, IMessage, IEquatable<PlayerNameChangeAck>, IDeepCloneable<PlayerNameChangeAck>
{
	private static readonly MessageParser<PlayerNameChangeAck> _parser = new MessageParser<PlayerNameChangeAck>(() => new PlayerNameChangeAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int NewPlayerNameFieldNumber = 2;

	private string NewPlayerName_ = "";

	public const int IsGuideChangeNameFieldNumber = 3;

	private bool IsGuideChangeName_;

	[DebuggerNonUserCode]
	public static MessageParser<PlayerNameChangeAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GameServerBasicProtocolReflection.Descriptor.MessageTypes.get_Item(6);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Result
	{
		get
		{
			return Result_;
		}
		set
		{
			Result_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string NewPlayerName
	{
		get
		{
			return NewPlayerName_;
		}
		set
		{
			NewPlayerName_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public bool IsGuideChangeName
	{
		get
		{
			return IsGuideChangeName_;
		}
		set
		{
			IsGuideChangeName_ = value;
		}
	}

	[DebuggerNonUserCode]
	public PlayerNameChangeAck()
	{
	}

	[DebuggerNonUserCode]
	public PlayerNameChangeAck(PlayerNameChangeAck _1)
		: this()
	{
		Result_ = _1.Result_;
		NewPlayerName_ = _1.NewPlayerName_;
		IsGuideChangeName_ = _1.IsGuideChangeName_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public PlayerNameChangeAck Clone()
	{
		return new PlayerNameChangeAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as PlayerNameChangeAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(PlayerNameChangeAck _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Result != _1.Result)
		{
			return false;
		}
		if (NewPlayerName != _1.NewPlayerName)
		{
			return false;
		}
		if (IsGuideChangeName != _1.IsGuideChangeName)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Result != 0)
		{
			num ^= Result.GetHashCode();
		}
		if (NewPlayerName.Length != 0)
		{
			num ^= NewPlayerName.GetHashCode();
		}
		if (IsGuideChangeName)
		{
			num ^= IsGuideChangeName.GetHashCode();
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
		if (Result != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Result);
		}
		if (NewPlayerName.Length != 0)
		{
			_1.WriteRawTag(18);
			_1.WriteString(NewPlayerName);
		}
		if (IsGuideChangeName)
		{
			_1.WriteRawTag(24);
			_1.WriteBool(IsGuideChangeName);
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
		if (Result != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Result);
		}
		if (NewPlayerName.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NewPlayerName);
		}
		if (IsGuideChangeName)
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
	public void MergeFrom(PlayerNameChangeAck _1)
	{
		if (_1 != null)
		{
			if (_1.Result != 0)
			{
				Result = _1.Result;
			}
			if (_1.NewPlayerName.Length != 0)
			{
				NewPlayerName = _1.NewPlayerName;
			}
			if (_1.IsGuideChangeName)
			{
				IsGuideChangeName = _1.IsGuideChangeName;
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
				Result = _1.ReadInt32();
				break;
			case 18u:
				NewPlayerName = _1.ReadString();
				break;
			case 24u:
				IsGuideChangeName = _1.ReadBool();
				break;
			}
		}
	}
}
