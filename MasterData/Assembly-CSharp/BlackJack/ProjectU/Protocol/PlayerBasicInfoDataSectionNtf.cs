using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class PlayerBasicInfoDataSectionNtf : IMessage<PlayerBasicInfoDataSectionNtf>, IMessage, IEquatable<PlayerBasicInfoDataSectionNtf>, IDeepCloneable<PlayerBasicInfoDataSectionNtf>
{
	private static readonly MessageParser<PlayerBasicInfoDataSectionNtf> _parser = new MessageParser<PlayerBasicInfoDataSectionNtf>(() => new PlayerBasicInfoDataSectionNtf());

	private UnknownFieldSet _unknownFields;

	public const int VersionFieldNumber = 1;

	private uint Version_;

	public const int PlayerBasicInfoFieldNumber = 2;

	private ProPlayerBasicInfo PlayerBasicInfo_;

	public const int FuncProgressPointFieldNumber = 3;

	private long FuncProgressPoint_;

	public const int SkinShowProgressPointFieldNumber = 4;

	private long SkinShowProgressPoint_;

	public const int RedPointInfoFieldNumber = 5;

	private ProPlayerRedPointInfo RedPointInfo_;

	[DebuggerNonUserCode]
	public static MessageParser<PlayerBasicInfoDataSectionNtf> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GameServerDataSectionProtocolReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public uint Version
	{
		get
		{
			return Version_;
		}
		set
		{
			Version_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProPlayerBasicInfo PlayerBasicInfo
	{
		get
		{
			return PlayerBasicInfo_;
		}
		set
		{
			PlayerBasicInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long FuncProgressPoint
	{
		get
		{
			return FuncProgressPoint_;
		}
		set
		{
			FuncProgressPoint_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long SkinShowProgressPoint
	{
		get
		{
			return SkinShowProgressPoint_;
		}
		set
		{
			SkinShowProgressPoint_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProPlayerRedPointInfo RedPointInfo
	{
		get
		{
			return RedPointInfo_;
		}
		set
		{
			RedPointInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public PlayerBasicInfoDataSectionNtf()
	{
	}

	[DebuggerNonUserCode]
	public PlayerBasicInfoDataSectionNtf(PlayerBasicInfoDataSectionNtf p1)
		: this()
	{
		Version_ = p1.Version_;
		PlayerBasicInfo_ = ((p1.PlayerBasicInfo_ != null) ? p1.PlayerBasicInfo_.Clone() : null);
		FuncProgressPoint_ = p1.FuncProgressPoint_;
		SkinShowProgressPoint_ = p1.SkinShowProgressPoint_;
		RedPointInfo_ = ((p1.RedPointInfo_ != null) ? p1.RedPointInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public PlayerBasicInfoDataSectionNtf Clone()
	{
		return new PlayerBasicInfoDataSectionNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as PlayerBasicInfoDataSectionNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(PlayerBasicInfoDataSectionNtf p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Version != p1.Version)
		{
			return false;
		}
		if (!object.Equals(PlayerBasicInfo, p1.PlayerBasicInfo))
		{
			return false;
		}
		if (FuncProgressPoint != p1.FuncProgressPoint)
		{
			return false;
		}
		if (SkinShowProgressPoint != p1.SkinShowProgressPoint)
		{
			return false;
		}
		if (!object.Equals(RedPointInfo, p1.RedPointInfo))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Version != 0)
		{
			num ^= Version.GetHashCode();
		}
		if (PlayerBasicInfo_ != null)
		{
			num ^= PlayerBasicInfo.GetHashCode();
		}
		if (FuncProgressPoint != 0L)
		{
			num ^= FuncProgressPoint.GetHashCode();
		}
		if (SkinShowProgressPoint != 0L)
		{
			num ^= SkinShowProgressPoint.GetHashCode();
		}
		if (RedPointInfo_ != null)
		{
			num ^= RedPointInfo.GetHashCode();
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
		if (Version != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteUInt32(Version);
		}
		if (PlayerBasicInfo_ != null)
		{
			p1.WriteRawTag(18);
			p1.WriteMessage(PlayerBasicInfo);
		}
		if (FuncProgressPoint != 0L)
		{
			p1.WriteRawTag(24);
			p1.WriteInt64(FuncProgressPoint);
		}
		if (SkinShowProgressPoint != 0L)
		{
			p1.WriteRawTag(32);
			p1.WriteInt64(SkinShowProgressPoint);
		}
		if (RedPointInfo_ != null)
		{
			p1.WriteRawTag(42);
			p1.WriteMessage(RedPointInfo);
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
		if (Version != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(Version);
		}
		if (PlayerBasicInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(PlayerBasicInfo);
		}
		if (FuncProgressPoint != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(FuncProgressPoint);
		}
		if (SkinShowProgressPoint != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(SkinShowProgressPoint);
		}
		if (RedPointInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(RedPointInfo);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(PlayerBasicInfoDataSectionNtf p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.Version != 0)
		{
			Version = p1.Version;
		}
		if (p1.PlayerBasicInfo_ != null)
		{
			if (PlayerBasicInfo_ == null)
			{
				PlayerBasicInfo_ = new ProPlayerBasicInfo();
			}
			PlayerBasicInfo.MergeFrom(p1.PlayerBasicInfo);
		}
		if (p1.FuncProgressPoint != 0L)
		{
			FuncProgressPoint = p1.FuncProgressPoint;
		}
		if (p1.SkinShowProgressPoint != 0L)
		{
			SkinShowProgressPoint = p1.SkinShowProgressPoint;
		}
		if (p1.RedPointInfo_ != null)
		{
			if (RedPointInfo_ == null)
			{
				RedPointInfo_ = new ProPlayerRedPointInfo();
			}
			RedPointInfo.MergeFrom(p1.RedPointInfo);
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
			case 8u:
				Version = p1.ReadUInt32();
				break;
			case 18u:
				if (PlayerBasicInfo_ == null)
				{
					PlayerBasicInfo_ = new ProPlayerBasicInfo();
				}
				p1.ReadMessage(PlayerBasicInfo_);
				break;
			case 24u:
				FuncProgressPoint = p1.ReadInt64();
				break;
			case 32u:
				SkinShowProgressPoint = p1.ReadInt64();
				break;
			case 42u:
				if (RedPointInfo_ == null)
				{
					RedPointInfo_ = new ProPlayerRedPointInfo();
				}
				p1.ReadMessage(RedPointInfo_);
				break;
			}
		}
	}
}
