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
	public ProFaBaoLevelInfo(ProFaBaoLevelInfo p1)
		: this()
	{
		Level_ = p1.Level_;
		ForgeSlotInfos_ = p1.ForgeSlotInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProFaBaoLevelInfo Clone()
	{
		return new ProFaBaoLevelInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProFaBaoLevelInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProFaBaoLevelInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Level != p1.Level)
		{
			return false;
		}
		if (!ForgeSlotInfos_.Equals(p1.ForgeSlotInfos_))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (Level != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Level);
		}
		ForgeSlotInfos_.WriteTo(p1, _repeated_ForgeSlotInfos_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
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
	public void MergeFrom(ProFaBaoLevelInfo p1)
	{
		if (p1 != null)
		{
			if (p1.Level != 0)
			{
				Level = p1.Level;
			}
			ForgeSlotInfos_.Add(p1.ForgeSlotInfos_);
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
				Level = p1.ReadInt32();
				break;
			case 18u:
				ForgeSlotInfos_.AddEntriesFrom(p1, _repeated_ForgeSlotInfos_codec);
				break;
			}
		}
	}
}
