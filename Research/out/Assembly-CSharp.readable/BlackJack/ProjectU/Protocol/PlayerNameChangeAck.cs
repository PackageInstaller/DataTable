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
	public PlayerNameChangeAck(PlayerNameChangeAck p1)
		: this()
	{
		Result_ = p1.Result_;
		NewPlayerName_ = p1.NewPlayerName_;
		IsGuideChangeName_ = p1.IsGuideChangeName_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public PlayerNameChangeAck Clone()
	{
		return new PlayerNameChangeAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as PlayerNameChangeAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(PlayerNameChangeAck p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Result != p1.Result)
		{
			return false;
		}
		if (NewPlayerName != p1.NewPlayerName)
		{
			return false;
		}
		if (IsGuideChangeName != p1.IsGuideChangeName)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (Result != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Result);
		}
		if (NewPlayerName.Length != 0)
		{
			p1.WriteRawTag(18);
			p1.WriteString(NewPlayerName);
		}
		if (IsGuideChangeName)
		{
			p1.WriteRawTag(24);
			p1.WriteBool(IsGuideChangeName);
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
	public void MergeFrom(PlayerNameChangeAck p1)
	{
		if (p1 != null)
		{
			if (p1.Result != 0)
			{
				Result = p1.Result;
			}
			if (p1.NewPlayerName.Length != 0)
			{
				NewPlayerName = p1.NewPlayerName;
			}
			if (p1.IsGuideChangeName)
			{
				IsGuideChangeName = p1.IsGuideChangeName;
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
				Result = p1.ReadInt32();
				break;
			case 18u:
				NewPlayerName = p1.ReadString();
				break;
			case 24u:
				IsGuideChangeName = p1.ReadBool();
				break;
			}
		}
	}
}
