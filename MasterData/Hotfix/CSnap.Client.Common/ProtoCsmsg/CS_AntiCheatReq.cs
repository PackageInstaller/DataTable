using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public sealed class CS_AntiCheatReq : IMessage<CS_AntiCheatReq>, IMessage, IEquatable<CS_AntiCheatReq>, IDeepCloneable<CS_AntiCheatReq>
{
	private static readonly MessageParser<CS_AntiCheatReq> _parser = new MessageParser<CS_AntiCheatReq>(() => new CS_AntiCheatReq());

	private UnknownFieldSet _unknownFields;

	public const int TokenFieldNumber = 1;

	private string token_ = "";

	public const int IpFieldNumber = 2;

	private string ip_ = "";

	public const int RetFieldNumber = 3;

	private int ret_;

	public const int OsIdFieldNumber = 4;

	private int osId_;

	public const int SceneDataFieldNumber = 5;

	private AntiCheatSceneData sceneData_;

	public const int BattleIdFieldNumber = 6;

	private int battleId_;

	[DebuggerNonUserCode]
	public static MessageParser<CS_AntiCheatReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SecurityReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public string Token
	{
		get
		{
			return token_;
		}
		set
		{
			token_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string Ip
	{
		get
		{
			return ip_;
		}
		set
		{
			ip_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int Ret
	{
		get
		{
			return ret_;
		}
		set
		{
			ret_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int OsId
	{
		get
		{
			return osId_;
		}
		set
		{
			osId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public AntiCheatSceneData SceneData
	{
		get
		{
			return sceneData_;
		}
		set
		{
			sceneData_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int BattleId
	{
		get
		{
			return battleId_;
		}
		set
		{
			battleId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public CS_AntiCheatReq()
	{
	}

	[DebuggerNonUserCode]
	public CS_AntiCheatReq(CS_AntiCheatReq other)
		: this()
	{
		token_ = other.token_;
		ip_ = other.ip_;
		ret_ = other.ret_;
		osId_ = other.osId_;
		sceneData_ = ((other.sceneData_ != null) ? other.sceneData_.Clone() : null);
		battleId_ = other.battleId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public CS_AntiCheatReq Clone()
	{
		return new CS_AntiCheatReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as CS_AntiCheatReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(CS_AntiCheatReq other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Token != other.Token)
		{
			return false;
		}
		if (Ip != other.Ip)
		{
			return false;
		}
		if (Ret != other.Ret)
		{
			return false;
		}
		if (OsId != other.OsId)
		{
			return false;
		}
		if (!object.Equals(SceneData, other.SceneData))
		{
			return false;
		}
		if (BattleId != other.BattleId)
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Token.Length != 0)
		{
			num ^= Token.GetHashCode();
		}
		if (Ip.Length != 0)
		{
			num ^= Ip.GetHashCode();
		}
		if (Ret != 0)
		{
			num ^= Ret.GetHashCode();
		}
		if (OsId != 0)
		{
			num ^= OsId.GetHashCode();
		}
		if (sceneData_ != null)
		{
			num ^= SceneData.GetHashCode();
		}
		if (BattleId != 0)
		{
			num ^= BattleId.GetHashCode();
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
	public void WriteTo(CodedOutputStream output)
	{
		if (Token.Length != 0)
		{
			output.WriteRawTag(10);
			output.WriteString(Token);
		}
		if (Ip.Length != 0)
		{
			output.WriteRawTag(18);
			output.WriteString(Ip);
		}
		if (Ret != 0)
		{
			output.WriteRawTag(24);
			output.WriteInt32(Ret);
		}
		if (OsId != 0)
		{
			output.WriteRawTag(32);
			output.WriteInt32(OsId);
		}
		if (sceneData_ != null)
		{
			output.WriteRawTag(42);
			output.WriteMessage(SceneData);
		}
		if (BattleId != 0)
		{
			output.WriteRawTag(48);
			output.WriteInt32(BattleId);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(output);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (Token.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Token);
		}
		if (Ip.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Ip);
		}
		if (Ret != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Ret);
		}
		if (OsId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(OsId);
		}
		if (sceneData_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(SceneData);
		}
		if (BattleId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BattleId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CS_AntiCheatReq other)
	{
		if (other == null)
		{
			return;
		}
		if (other.Token.Length != 0)
		{
			Token = other.Token;
		}
		if (other.Ip.Length != 0)
		{
			Ip = other.Ip;
		}
		if (other.Ret != 0)
		{
			Ret = other.Ret;
		}
		if (other.OsId != 0)
		{
			OsId = other.OsId;
		}
		if (other.sceneData_ != null)
		{
			if (sceneData_ == null)
			{
				SceneData = new AntiCheatSceneData();
			}
			SceneData.MergeFrom(other.SceneData);
		}
		if (other.BattleId != 0)
		{
			BattleId = other.BattleId;
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream input)
	{
		uint num;
		while ((num = input.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, input);
				break;
			case 10u:
				Token = input.ReadString();
				break;
			case 18u:
				Ip = input.ReadString();
				break;
			case 24u:
				Ret = input.ReadInt32();
				break;
			case 32u:
				OsId = input.ReadInt32();
				break;
			case 42u:
				if (sceneData_ == null)
				{
					SceneData = new AntiCheatSceneData();
				}
				input.ReadMessage(SceneData);
				break;
			case 48u:
				BattleId = input.ReadInt32();
				break;
			}
		}
	}
}
