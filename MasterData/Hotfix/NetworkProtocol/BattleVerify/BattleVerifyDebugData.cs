using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using GF2.BattleRecorder;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoCsmsg;
using ProtoObject;

namespace BattleVerify;

public sealed class BattleVerifyDebugData : IMessage<BattleVerifyDebugData>, IMessage, IEquatable<BattleVerifyDebugData>, IDeepCloneable<BattleVerifyDebugData>, IBufferMessage
{
	private static readonly MessageParser<BattleVerifyDebugData> _parser = new MessageParser<BattleVerifyDebugData>(() => new BattleVerifyDebugData());

	private UnknownFieldSet _unknownFields;

	public const int UidFieldNumber = 1;

	private ulong uid_;

	public const int DataFieldNumber = 2;

	private ByteString data_ = ByteString.Empty;

	public const int VersionFieldNumber = 3;

	private string version_ = "";

	public const int StageBattleFieldNumber = 4;

	private StageBattle stageBattle_;

	public const int StageProgressFieldNumber = 5;

	private StageProgress stageProgress_;

	public const int OtherFieldNumber = 6;

	private StageOther other_;

	public const int InfoFieldNumber = 7;

	private SLGInfo info_;

	public const int ValidFieldNumber = 8;

	private Valid valid_;

	public const int ClientVersionFieldNumber = 9;

	private string clientVersion_ = "";

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<BattleVerifyDebugData> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => BattleVerifyReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ulong Uid
	{
		get
		{
			return uid_;
		}
		set
		{
			uid_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ByteString Data
	{
		get
		{
			return data_;
		}
		set
		{
			data_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public string Version
	{
		get
		{
			return version_;
		}
		set
		{
			version_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public StageBattle StageBattle
	{
		get
		{
			return stageBattle_;
		}
		set
		{
			stageBattle_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public StageProgress StageProgress
	{
		get
		{
			return stageProgress_;
		}
		set
		{
			stageProgress_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public StageOther Other
	{
		get
		{
			return other_;
		}
		set
		{
			other_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SLGInfo Info
	{
		get
		{
			return info_;
		}
		set
		{
			info_ = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public Valid Valid
	{
		get
		{
			return valid_;
		}
		set
		{
			valid_ = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public string ClientVersion
	{
		get
		{
			return clientVersion_;
		}
		set
		{
			clientVersion_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public BattleVerifyDebugData()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public BattleVerifyDebugData(BattleVerifyDebugData other)
		: this()
	{
		uid_ = other.uid_;
		data_ = other.data_;
		version_ = other.version_;
		stageBattle_ = ((other.stageBattle_ != null) ? other.stageBattle_.Clone() : null);
		stageProgress_ = ((other.stageProgress_ != null) ? other.stageProgress_.Clone() : null);
		other_ = ((other.other_ != null) ? other.other_.Clone() : null);
		info_ = ((other.info_ != null) ? other.info_.Clone() : null);
		valid_ = ((other.valid_ != null) ? other.valid_.Clone() : null);
		clientVersion_ = other.clientVersion_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BattleVerifyDebugData Clone()
	{
		return new BattleVerifyDebugData(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as BattleVerifyDebugData);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(BattleVerifyDebugData other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Uid != other.Uid)
		{
			return false;
		}
		if (Data != other.Data)
		{
			return false;
		}
		if (Version != other.Version)
		{
			return false;
		}
		if (!object.Equals(StageBattle, other.StageBattle))
		{
			return false;
		}
		if (!object.Equals(StageProgress, other.StageProgress))
		{
			return false;
		}
		if (!object.Equals(Other, other.Other))
		{
			return false;
		}
		if (!object.Equals(Info, other.Info))
		{
			return false;
		}
		if (!object.Equals(Valid, other.Valid))
		{
			return false;
		}
		if (ClientVersion != other.ClientVersion)
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (Uid != 0L)
		{
			num ^= Uid.GetHashCode();
		}
		if (Data.Length != 0)
		{
			num ^= Data.GetHashCode();
		}
		if (Version.Length != 0)
		{
			num ^= Version.GetHashCode();
		}
		if (stageBattle_ != null)
		{
			num ^= StageBattle.GetHashCode();
		}
		if (stageProgress_ != null)
		{
			num ^= StageProgress.GetHashCode();
		}
		if (other_ != null)
		{
			num ^= Other.GetHashCode();
		}
		if (info_ != null)
		{
			num ^= Info.GetHashCode();
		}
		if (valid_ != null)
		{
			num ^= Valid.GetHashCode();
		}
		if (ClientVersion.Length != 0)
		{
			num ^= ClientVersion.GetHashCode();
		}
		if (_unknownFields != null)
		{
			num ^= _unknownFields.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream output)
	{
		output.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext output)
	{
		if (Uid != 0L)
		{
			output.WriteRawTag(8);
			output.WriteUInt64(Uid);
		}
		if (Data.Length != 0)
		{
			output.WriteRawTag(18);
			output.WriteBytes(Data);
		}
		if (Version.Length != 0)
		{
			output.WriteRawTag(26);
			output.WriteString(Version);
		}
		if (stageBattle_ != null)
		{
			output.WriteRawTag(34);
			output.WriteMessage(StageBattle);
		}
		if (stageProgress_ != null)
		{
			output.WriteRawTag(42);
			output.WriteMessage(StageProgress);
		}
		if (other_ != null)
		{
			output.WriteRawTag(50);
			output.WriteMessage(Other);
		}
		if (info_ != null)
		{
			output.WriteRawTag(58);
			output.WriteMessage(Info);
		}
		if (valid_ != null)
		{
			output.WriteRawTag(66);
			output.WriteMessage(Valid);
		}
		if (ClientVersion.Length != 0)
		{
			output.WriteRawTag(74);
			output.WriteString(ClientVersion);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(ref output);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (Uid != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(Uid);
		}
		if (Data.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeBytesSize(Data);
		}
		if (Version.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Version);
		}
		if (stageBattle_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(StageBattle);
		}
		if (stageProgress_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(StageProgress);
		}
		if (other_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(Other);
		}
		if (info_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(Info);
		}
		if (valid_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(Valid);
		}
		if (ClientVersion.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ClientVersion);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(BattleVerifyDebugData other)
	{
		if (other == null)
		{
			return;
		}
		if (other.Uid != 0L)
		{
			Uid = other.Uid;
		}
		if (other.Data.Length != 0)
		{
			Data = other.Data;
		}
		if (other.Version.Length != 0)
		{
			Version = other.Version;
		}
		if (other.stageBattle_ != null)
		{
			if (stageBattle_ == null)
			{
				StageBattle = new StageBattle();
			}
			StageBattle.MergeFrom(other.StageBattle);
		}
		if (other.stageProgress_ != null)
		{
			if (stageProgress_ == null)
			{
				StageProgress = new StageProgress();
			}
			StageProgress.MergeFrom(other.StageProgress);
		}
		if (other.other_ != null)
		{
			if (other_ == null)
			{
				Other = new StageOther();
			}
			Other.MergeFrom(other.Other);
		}
		if (other.info_ != null)
		{
			if (info_ == null)
			{
				Info = new SLGInfo();
			}
			Info.MergeFrom(other.Info);
		}
		if (other.valid_ != null)
		{
			if (valid_ == null)
			{
				Valid = new Valid();
			}
			Valid.MergeFrom(other.Valid);
		}
		if (other.ClientVersion.Length != 0)
		{
			ClientVersion = other.ClientVersion;
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream input)
	{
		input.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalMergeFrom(ref ParseContext input)
	{
		uint num;
		while ((num = input.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
				break;
			case 8u:
				Uid = input.ReadUInt64();
				break;
			case 18u:
				Data = input.ReadBytes();
				break;
			case 26u:
				Version = input.ReadString();
				break;
			case 34u:
				if (stageBattle_ == null)
				{
					StageBattle = new StageBattle();
				}
				input.ReadMessage(StageBattle);
				break;
			case 42u:
				if (stageProgress_ == null)
				{
					StageProgress = new StageProgress();
				}
				input.ReadMessage(StageProgress);
				break;
			case 50u:
				if (other_ == null)
				{
					Other = new StageOther();
				}
				input.ReadMessage(Other);
				break;
			case 58u:
				if (info_ == null)
				{
					Info = new SLGInfo();
				}
				input.ReadMessage(Info);
				break;
			case 66u:
				if (valid_ == null)
				{
					Valid = new Valid();
				}
				input.ReadMessage(Valid);
				break;
			case 74u:
				ClientVersion = input.ReadString();
				break;
			}
		}
	}
}
