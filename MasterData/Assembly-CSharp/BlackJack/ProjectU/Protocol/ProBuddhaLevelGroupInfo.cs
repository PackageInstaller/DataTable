using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProBuddhaLevelGroupInfo : IMessage<ProBuddhaLevelGroupInfo>, IMessage, IEquatable<ProBuddhaLevelGroupInfo>, IDeepCloneable<ProBuddhaLevelGroupInfo>
{
	private static readonly MessageParser<ProBuddhaLevelGroupInfo> _parser = new MessageParser<ProBuddhaLevelGroupInfo>(() => new ProBuddhaLevelGroupInfo());

	private UnknownFieldSet _unknownFields;

	public const int IdFieldNumber = 1;

	private int Id_;

	public const int LevelInfosFieldNumber = 2;

	private static readonly FieldCodec<ProBuddhaLevelInfo> _repeated_LevelInfos_codec = FieldCodec.ForMessage(18u, ProBuddhaLevelInfo.Parser);

	private readonly RepeatedField<ProBuddhaLevelInfo> LevelInfos_ = new RepeatedField<ProBuddhaLevelInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<ProBuddhaLevelGroupInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BuddhaReflection.Descriptor.MessageTypes.get_Item(9);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Id
	{
		get
		{
			return Id_;
		}
		set
		{
			Id_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProBuddhaLevelInfo> LevelInfos => LevelInfos_;

	[DebuggerNonUserCode]
	public ProBuddhaLevelGroupInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProBuddhaLevelGroupInfo(ProBuddhaLevelGroupInfo p1)
		: this()
	{
		Id_ = p1.Id_;
		LevelInfos_ = p1.LevelInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProBuddhaLevelGroupInfo Clone()
	{
		return new ProBuddhaLevelGroupInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProBuddhaLevelGroupInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProBuddhaLevelGroupInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Id != p1.Id)
		{
			return false;
		}
		if (!LevelInfos_.Equals(p1.LevelInfos_))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Id != 0)
		{
			num ^= Id.GetHashCode();
		}
		num ^= LevelInfos_.GetHashCode();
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
		if (Id != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Id);
		}
		LevelInfos_.WriteTo(p1, _repeated_LevelInfos_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (Id != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Id);
		}
		num += LevelInfos_.CalculateSize(_repeated_LevelInfos_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProBuddhaLevelGroupInfo p1)
	{
		if (p1 != null)
		{
			if (p1.Id != 0)
			{
				Id = p1.Id;
			}
			LevelInfos_.Add(p1.LevelInfos_);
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
				Id = p1.ReadInt32();
				break;
			case 18u:
				LevelInfos_.AddEntriesFrom(p1, _repeated_LevelInfos_codec);
				break;
			}
		}
	}
}
