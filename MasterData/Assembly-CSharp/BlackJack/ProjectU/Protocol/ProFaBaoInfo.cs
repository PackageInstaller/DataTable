using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProFaBaoInfo : IMessage<ProFaBaoInfo>, IMessage, IEquatable<ProFaBaoInfo>, IDeepCloneable<ProFaBaoInfo>
{
	private static readonly MessageParser<ProFaBaoInfo> _parser = new MessageParser<ProFaBaoInfo>(() => new ProFaBaoInfo());

	private UnknownFieldSet _unknownFields;

	public const int FaBaoIdFieldNumber = 1;

	private int FaBaoId_;

	public const int UnLockFieldNumber = 2;

	private bool UnLock_;

	public const int CurLevelFieldNumber = 3;

	private ProFaBaoLevelInfo CurLevel_;

	public const int SoulSlotInfosFieldNumber = 4;

	private static readonly FieldCodec<ProFaBaoSoulSlotInfo> _repeated_SoulSlotInfos_codec = FieldCodec.ForMessage(34u, ProFaBaoSoulSlotInfo.Parser);

	private readonly RepeatedField<ProFaBaoSoulSlotInfo> SoulSlotInfos_ = new RepeatedField<ProFaBaoSoulSlotInfo>();

	public const int PointsFieldNumber = 5;

	private int Points_;

	public const int EnchantSlotInfosFieldNumber = 6;

	private static readonly FieldCodec<ProFaBaoEnchantSlotInfo> _repeated_EnchantSlotInfos_codec = FieldCodec.ForMessage(50u, ProFaBaoEnchantSlotInfo.Parser);

	private readonly RepeatedField<ProFaBaoEnchantSlotInfo> EnchantSlotInfos_ = new RepeatedField<ProFaBaoEnchantSlotInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<ProFaBaoInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => FaBaoReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int FaBaoId
	{
		get
		{
			return FaBaoId_;
		}
		set
		{
			FaBaoId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool UnLock
	{
		get
		{
			return UnLock_;
		}
		set
		{
			UnLock_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProFaBaoLevelInfo CurLevel
	{
		get
		{
			return CurLevel_;
		}
		set
		{
			CurLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProFaBaoSoulSlotInfo> SoulSlotInfos => SoulSlotInfos_;

	[DebuggerNonUserCode]
	public int Points
	{
		get
		{
			return Points_;
		}
		set
		{
			Points_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProFaBaoEnchantSlotInfo> EnchantSlotInfos => EnchantSlotInfos_;

	[DebuggerNonUserCode]
	public ProFaBaoInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProFaBaoInfo(ProFaBaoInfo p1)
		: this()
	{
		FaBaoId_ = p1.FaBaoId_;
		UnLock_ = p1.UnLock_;
		CurLevel_ = ((p1.CurLevel_ != null) ? p1.CurLevel_.Clone() : null);
		SoulSlotInfos_ = p1.SoulSlotInfos_.Clone();
		Points_ = p1.Points_;
		EnchantSlotInfos_ = p1.EnchantSlotInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProFaBaoInfo Clone()
	{
		return new ProFaBaoInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProFaBaoInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProFaBaoInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (FaBaoId != p1.FaBaoId)
		{
			return false;
		}
		if (UnLock != p1.UnLock)
		{
			return false;
		}
		if (!object.Equals(CurLevel, p1.CurLevel))
		{
			return false;
		}
		if (!SoulSlotInfos_.Equals(p1.SoulSlotInfos_))
		{
			return false;
		}
		if (Points != p1.Points)
		{
			return false;
		}
		if (!EnchantSlotInfos_.Equals(p1.EnchantSlotInfos_))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (FaBaoId != 0)
		{
			num ^= FaBaoId.GetHashCode();
		}
		if (UnLock)
		{
			num ^= UnLock.GetHashCode();
		}
		if (CurLevel_ != null)
		{
			num ^= CurLevel.GetHashCode();
		}
		num ^= SoulSlotInfos_.GetHashCode();
		if (Points != 0)
		{
			num ^= Points.GetHashCode();
		}
		num ^= EnchantSlotInfos_.GetHashCode();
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
		if (FaBaoId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(FaBaoId);
		}
		if (UnLock)
		{
			p1.WriteRawTag(16);
			p1.WriteBool(UnLock);
		}
		if (CurLevel_ != null)
		{
			p1.WriteRawTag(26);
			p1.WriteMessage(CurLevel);
		}
		SoulSlotInfos_.WriteTo(p1, _repeated_SoulSlotInfos_codec);
		if (Points != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(Points);
		}
		EnchantSlotInfos_.WriteTo(p1, _repeated_EnchantSlotInfos_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (FaBaoId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FaBaoId);
		}
		if (UnLock)
		{
			num += 2;
		}
		if (CurLevel_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(CurLevel);
		}
		num += SoulSlotInfos_.CalculateSize(_repeated_SoulSlotInfos_codec);
		if (Points != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Points);
		}
		num += EnchantSlotInfos_.CalculateSize(_repeated_EnchantSlotInfos_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProFaBaoInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.FaBaoId != 0)
		{
			FaBaoId = p1.FaBaoId;
		}
		if (p1.UnLock)
		{
			UnLock = p1.UnLock;
		}
		if (p1.CurLevel_ != null)
		{
			if (CurLevel_ == null)
			{
				CurLevel_ = new ProFaBaoLevelInfo();
			}
			CurLevel.MergeFrom(p1.CurLevel);
		}
		SoulSlotInfos_.Add(p1.SoulSlotInfos_);
		if (p1.Points != 0)
		{
			Points = p1.Points;
		}
		EnchantSlotInfos_.Add(p1.EnchantSlotInfos_);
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
				FaBaoId = p1.ReadInt32();
				break;
			case 16u:
				UnLock = p1.ReadBool();
				break;
			case 26u:
				if (CurLevel_ == null)
				{
					CurLevel_ = new ProFaBaoLevelInfo();
				}
				p1.ReadMessage(CurLevel_);
				break;
			case 34u:
				SoulSlotInfos_.AddEntriesFrom(p1, _repeated_SoulSlotInfos_codec);
				break;
			case 40u:
				Points = p1.ReadInt32();
				break;
			case 50u:
				EnchantSlotInfos_.AddEntriesFrom(p1, _repeated_EnchantSlotInfos_codec);
				break;
			}
		}
	}
}
