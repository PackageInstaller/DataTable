using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProFaBaoLevelInfo : IMessage<ProFaBaoLevelInfo>, IMessage, IEquatable<ProFaBaoLevelInfo>, IDeepCloneable<ProFaBaoLevelInfo>
{
	private static readonly MessageParser<ProFaBaoLevelInfo> _parser = new MessageParser<ProFaBaoLevelInfo>(() => new ProFaBaoLevelInfo());

	private UnknownFieldSet _unknownFields;

	public const int LevelFieldNumber = 1;

	private int Level_;

	public const int ForgeSlotInfosFieldNumber = 2;

	private static readonly FieldCodec<ProFaBaoForgeSlotInfo> _repeated_ForgeSlotInfos_codec = FieldCodec.ForMessage(18u, ProFaBaoForgeSlotInfo.Parser);

	private readonly RepeatedField<ProFaBaoForgeSlotInfo> ForgeSlotInfos_ = new RepeatedField<ProFaBaoForgeSlotInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<ProFaBaoLevelInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(332);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Level
	{
		get
		{
			return Level_;
		}
		set
		{
			Level_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProFaBaoForgeSlotInfo> ForgeSlotInfos => ForgeSlotInfos_;

	[DebuggerNonUserCode]
	public ProFaBaoLevelInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProFaBaoLevelInfo(ProFaBaoLevelInfo _1)
		: this()
	{
		Level_ = _1.Level_;
		ForgeSlotInfos_ = _1.ForgeSlotInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProFaBaoLevelInfo Clone()
	{
		return new ProFaBaoLevelInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProFaBaoLevelInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProFaBaoLevelInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Level != _1.Level)
		{
			return false;
		}
		if (!ForgeSlotInfos_.Equals(_1.ForgeSlotInfos_))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Level != 0)
		{
			num ^= Level.GetHashCode();
		}
		num ^= ForgeSlotInfos_.GetHashCode();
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
		if (Level != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Level);
		}
		ForgeSlotInfos_.WriteTo(_1, _repeated_ForgeSlotInfos_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (Level != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Level);
		}
		num += ForgeSlotInfos_.CalculateSize(_repeated_ForgeSlotInfos_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProFaBaoLevelInfo _1)
	{
		if (_1 != null)
		{
			if (_1.Level != 0)
			{
				Level = _1.Level;
			}
			ForgeSlotInfos_.Add(_1.ForgeSlotInfos_);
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
				Level = _1.ReadInt32();
				break;
			case 18u:
				ForgeSlotInfos_.AddEntriesFrom(_1, _repeated_ForgeSlotInfos_codec);
				break;
			}
		}
	}
}
