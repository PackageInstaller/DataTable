using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProFaBaoInstanceInfo : IMessage<ProFaBaoInstanceInfo>, IMessage, IEquatable<ProFaBaoInstanceInfo>, IDeepCloneable<ProFaBaoInstanceInfo>
{
	private static readonly MessageParser<ProFaBaoInstanceInfo> _parser = new MessageParser<ProFaBaoInstanceInfo>(() => new ProFaBaoInstanceInfo());

	private UnknownFieldSet _unknownFields;

	public const int FaBaoIdFieldNumber = 1;

	private int FaBaoId_;

	public const int CurLevelFieldNumber = 2;

	private ProFaBaoLevelInfo CurLevel_;

	public const int SoulSlotInfosFieldNumber = 3;

	private static readonly FieldCodec<ProFaBaoSoulSlotInfo> _repeated_SoulSlotInfos_codec = FieldCodec.ForMessage(26u, ProFaBaoSoulSlotInfo.Parser);

	private readonly RepeatedField<ProFaBaoSoulSlotInfo> SoulSlotInfos_ = new RepeatedField<ProFaBaoSoulSlotInfo>();

	public const int PointsFieldNumber = 4;

	private int Points_;

	public const int EnchantSlotInfosFieldNumber = 5;

	private static readonly FieldCodec<ProFaBaoEnchantSlotInfo> _repeated_EnchantSlotInfos_codec = FieldCodec.ForMessage(42u, ProFaBaoEnchantSlotInfo.Parser);

	private readonly RepeatedField<ProFaBaoEnchantSlotInfo> EnchantSlotInfos_ = new RepeatedField<ProFaBaoEnchantSlotInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<ProFaBaoInstanceInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(330);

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
	public ProFaBaoInstanceInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProFaBaoInstanceInfo(ProFaBaoInstanceInfo _1)
		: this()
	{
		FaBaoId_ = _1.FaBaoId_;
		CurLevel_ = ((_1.CurLevel_ != null) ? _1.CurLevel_.Clone() : null);
		SoulSlotInfos_ = _1.SoulSlotInfos_.Clone();
		Points_ = _1.Points_;
		EnchantSlotInfos_ = _1.EnchantSlotInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProFaBaoInstanceInfo Clone()
	{
		return new ProFaBaoInstanceInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProFaBaoInstanceInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProFaBaoInstanceInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (FaBaoId != _1.FaBaoId)
		{
			return false;
		}
		if (!object.Equals(CurLevel, _1.CurLevel))
		{
			return false;
		}
		if (!SoulSlotInfos_.Equals(_1.SoulSlotInfos_))
		{
			return false;
		}
		if (Points != _1.Points)
		{
			return false;
		}
		if (!EnchantSlotInfos_.Equals(_1.EnchantSlotInfos_))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (FaBaoId != 0)
		{
			num ^= FaBaoId.GetHashCode();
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (FaBaoId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(FaBaoId);
		}
		if (CurLevel_ != null)
		{
			_1.WriteRawTag(18);
			_1.WriteMessage(CurLevel);
		}
		SoulSlotInfos_.WriteTo(_1, _repeated_SoulSlotInfos_codec);
		if (Points != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(Points);
		}
		EnchantSlotInfos_.WriteTo(_1, _repeated_EnchantSlotInfos_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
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
	public void MergeFrom(ProFaBaoInstanceInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.FaBaoId != 0)
		{
			FaBaoId = _1.FaBaoId;
		}
		if (_1.CurLevel_ != null)
		{
			if (CurLevel_ == null)
			{
				CurLevel_ = new ProFaBaoLevelInfo();
			}
			CurLevel.MergeFrom(_1.CurLevel);
		}
		SoulSlotInfos_.Add(_1.SoulSlotInfos_);
		if (_1.Points != 0)
		{
			Points = _1.Points;
		}
		EnchantSlotInfos_.Add(_1.EnchantSlotInfos_);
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
			case 8u:
				FaBaoId = _1.ReadInt32();
				break;
			case 18u:
				if (CurLevel_ == null)
				{
					CurLevel_ = new ProFaBaoLevelInfo();
				}
				_1.ReadMessage(CurLevel_);
				break;
			case 26u:
				SoulSlotInfos_.AddEntriesFrom(_1, _repeated_SoulSlotInfos_codec);
				break;
			case 32u:
				Points = _1.ReadInt32();
				break;
			case 42u:
				EnchantSlotInfos_.AddEntriesFrom(_1, _repeated_EnchantSlotInfos_codec);
				break;
			}
		}
	}
}
