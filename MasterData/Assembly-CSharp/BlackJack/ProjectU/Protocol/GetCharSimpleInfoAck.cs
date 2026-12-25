using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class GetCharSimpleInfoAck : IMessage<GetCharSimpleInfoAck>, IMessage, IEquatable<GetCharSimpleInfoAck>, IDeepCloneable<GetCharSimpleInfoAck>
{
	private static readonly MessageParser<GetCharSimpleInfoAck> _parser = new MessageParser<GetCharSimpleInfoAck>(() => new GetCharSimpleInfoAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int UserIdFieldNumber = 2;

	private string UserId_ = "";

	public const int CharIdFieldNumber = 3;

	private int CharId_;

	public const int CharSimpleInfoFieldNumber = 4;

	private ProCharSimpleInfo CharSimpleInfo_;

	public const int CharacterShowSwitchStatesFieldNumber = 5;

	private static readonly FieldCodec<ProInt2BoolPair> _repeated_CharacterShowSwitchStates_codec = FieldCodec.ForMessage(42u, ProInt2BoolPair.Parser);

	private readonly RepeatedField<ProInt2BoolPair> CharacterShowSwitchStates_ = new RepeatedField<ProInt2BoolPair>();

	[DebuggerNonUserCode]
	public static MessageParser<GetCharSimpleInfoAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CharSimpleInfoReflection.Descriptor.MessageTypes.get_Item(1);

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
	public ProCharSimpleInfo CharSimpleInfo
	{
		get
		{
			return CharSimpleInfo_;
		}
		set
		{
			CharSimpleInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProInt2BoolPair> CharacterShowSwitchStates => CharacterShowSwitchStates_;

	[DebuggerNonUserCode]
	public GetCharSimpleInfoAck()
	{
	}

	[DebuggerNonUserCode]
	public GetCharSimpleInfoAck(GetCharSimpleInfoAck p1)
		: this()
	{
		Result_ = p1.Result_;
		UserId_ = p1.UserId_;
		CharId_ = p1.CharId_;
		CharSimpleInfo_ = ((p1.CharSimpleInfo_ != null) ? p1.CharSimpleInfo_.Clone() : null);
		CharacterShowSwitchStates_ = p1.CharacterShowSwitchStates_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public GetCharSimpleInfoAck Clone()
	{
		return new GetCharSimpleInfoAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as GetCharSimpleInfoAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(GetCharSimpleInfoAck p1)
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
		if (UserId != p1.UserId)
		{
			return false;
		}
		if (CharId != p1.CharId)
		{
			return false;
		}
		if (!object.Equals(CharSimpleInfo, p1.CharSimpleInfo))
		{
			return false;
		}
		if (!CharacterShowSwitchStates_.Equals(p1.CharacterShowSwitchStates_))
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
		if (UserId.Length != 0)
		{
			num ^= UserId.GetHashCode();
		}
		if (CharId != 0)
		{
			num ^= CharId.GetHashCode();
		}
		if (CharSimpleInfo_ != null)
		{
			num ^= CharSimpleInfo.GetHashCode();
		}
		num ^= CharacterShowSwitchStates_.GetHashCode();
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
		if (UserId.Length != 0)
		{
			p1.WriteRawTag(18);
			p1.WriteString(UserId);
		}
		if (CharId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(CharId);
		}
		if (CharSimpleInfo_ != null)
		{
			p1.WriteRawTag(34);
			p1.WriteMessage(CharSimpleInfo);
		}
		CharacterShowSwitchStates_.WriteTo(p1, _repeated_CharacterShowSwitchStates_codec);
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
		if (UserId.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(UserId);
		}
		if (CharId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CharId);
		}
		if (CharSimpleInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(CharSimpleInfo);
		}
		num += CharacterShowSwitchStates_.CalculateSize(_repeated_CharacterShowSwitchStates_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GetCharSimpleInfoAck p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.Result != 0)
		{
			Result = p1.Result;
		}
		if (p1.UserId.Length != 0)
		{
			UserId = p1.UserId;
		}
		if (p1.CharId != 0)
		{
			CharId = p1.CharId;
		}
		if (p1.CharSimpleInfo_ != null)
		{
			if (CharSimpleInfo_ == null)
			{
				CharSimpleInfo_ = new ProCharSimpleInfo();
			}
			CharSimpleInfo.MergeFrom(p1.CharSimpleInfo);
		}
		CharacterShowSwitchStates_.Add(p1.CharacterShowSwitchStates_);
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
			case 8u:
				Result = p1.ReadInt32();
				break;
			case 18u:
				UserId = p1.ReadString();
				break;
			case 24u:
				CharId = p1.ReadInt32();
				break;
			case 34u:
				if (CharSimpleInfo_ == null)
				{
					CharSimpleInfo_ = new ProCharSimpleInfo();
				}
				p1.ReadMessage(CharSimpleInfo_);
				break;
			case 42u:
				CharacterShowSwitchStates_.AddEntriesFrom(p1, _repeated_CharacterShowSwitchStates_codec);
				break;
			}
		}
	}
}
