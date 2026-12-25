using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class PlayerNameChangeReq : IMessage<PlayerNameChangeReq>, IMessage, IEquatable<PlayerNameChangeReq>, IDeepCloneable<PlayerNameChangeReq>
{
	private static readonly MessageParser<PlayerNameChangeReq> _parser = new MessageParser<PlayerNameChangeReq>(() => new PlayerNameChangeReq());

	private UnknownFieldSet _unknownFields;

	public const int NewPlayerNameFieldNumber = 1;

	private string NewPlayerName_ = "";

	public const int IsGuideChangeNameFieldNumber = 2;

	private bool IsGuideChangeName_;

	[DebuggerNonUserCode]
	public static MessageParser<PlayerNameChangeReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GameServerBasicProtocolReflection.Descriptor.MessageTypes.get_Item(5);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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
	public PlayerNameChangeReq()
	{
	}

	[DebuggerNonUserCode]
	public PlayerNameChangeReq(PlayerNameChangeReq p1)
		: this()
	{
		NewPlayerName_ = p1.NewPlayerName_;
		IsGuideChangeName_ = p1.IsGuideChangeName_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public PlayerNameChangeReq Clone()
	{
		return new PlayerNameChangeReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as PlayerNameChangeReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(PlayerNameChangeReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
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
		if (NewPlayerName.Length != 0)
		{
			p1.WriteRawTag(10);
			p1.WriteString(NewPlayerName);
		}
		if (IsGuideChangeName)
		{
			p1.WriteRawTag(16);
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
	public void MergeFrom(PlayerNameChangeReq p1)
	{
		if (p1 != null)
		{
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
			case 10u:
				NewPlayerName = p1.ReadString();
				break;
			case 16u:
				IsGuideChangeName = p1.ReadBool();
				break;
			}
		}
	}
}
