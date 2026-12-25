using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProHomePlantInfo : IMessage<ProHomePlantInfo>, IMessage, IEquatable<ProHomePlantInfo>, IDeepCloneable<ProHomePlantInfo>
{
	private static readonly MessageParser<ProHomePlantInfo> _parser = new MessageParser<ProHomePlantInfo>(() => new ProHomePlantInfo());

	private UnknownFieldSet _unknownFields;

	public const int BuildingIdFieldNumber = 1;

	private int BuildingId_;

	public const int IndexFieldNumber = 2;

	private int Index_;

	public const int SeedIdFieldNumber = 3;

	private int SeedId_;

	public const int StartTimeFieldNumber = 4;

	private long StartTime_;

	public const int RipenTimeFieldNumber = 5;

	private long RipenTime_;

	public const int AssistMembersFieldNumber = 6;

	private static readonly FieldCodec<string> _repeated_AssistMembers_codec = FieldCodec.ForString(50u);

	private readonly RepeatedField<string> AssistMembers_ = new RepeatedField<string>();

	[DebuggerNonUserCode]
	public static MessageParser<ProHomePlantInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(280);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int BuildingId
	{
		get
		{
			return BuildingId_;
		}
		set
		{
			BuildingId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Index
	{
		get
		{
			return Index_;
		}
		set
		{
			Index_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SeedId
	{
		get
		{
			return SeedId_;
		}
		set
		{
			SeedId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long StartTime
	{
		get
		{
			return StartTime_;
		}
		set
		{
			StartTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long RipenTime
	{
		get
		{
			return RipenTime_;
		}
		set
		{
			RipenTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<string> AssistMembers => AssistMembers_;

	[DebuggerNonUserCode]
	public ProHomePlantInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProHomePlantInfo(ProHomePlantInfo p1)
		: this()
	{
		BuildingId_ = p1.BuildingId_;
		Index_ = p1.Index_;
		SeedId_ = p1.SeedId_;
		StartTime_ = p1.StartTime_;
		RipenTime_ = p1.RipenTime_;
		AssistMembers_ = p1.AssistMembers_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProHomePlantInfo Clone()
	{
		return new ProHomePlantInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProHomePlantInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProHomePlantInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (BuildingId != p1.BuildingId)
		{
			return false;
		}
		if (Index != p1.Index)
		{
			return false;
		}
		if (SeedId != p1.SeedId)
		{
			return false;
		}
		if (StartTime != p1.StartTime)
		{
			return false;
		}
		if (RipenTime != p1.RipenTime)
		{
			return false;
		}
		if (!AssistMembers_.Equals(p1.AssistMembers_))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BuildingId != 0)
		{
			num ^= BuildingId.GetHashCode();
		}
		if (Index != 0)
		{
			num ^= Index.GetHashCode();
		}
		if (SeedId != 0)
		{
			num ^= SeedId.GetHashCode();
		}
		if (StartTime != 0L)
		{
			num ^= StartTime.GetHashCode();
		}
		if (RipenTime != 0L)
		{
			num ^= RipenTime.GetHashCode();
		}
		num ^= AssistMembers_.GetHashCode();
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
		if (BuildingId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(BuildingId);
		}
		if (Index != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(Index);
		}
		if (SeedId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(SeedId);
		}
		if (StartTime != 0L)
		{
			p1.WriteRawTag(32);
			p1.WriteInt64(StartTime);
		}
		if (RipenTime != 0L)
		{
			p1.WriteRawTag(40);
			p1.WriteInt64(RipenTime);
		}
		AssistMembers_.WriteTo(p1, _repeated_AssistMembers_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BuildingId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BuildingId);
		}
		if (Index != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Index);
		}
		if (SeedId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SeedId);
		}
		if (StartTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(StartTime);
		}
		if (RipenTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(RipenTime);
		}
		num += AssistMembers_.CalculateSize(_repeated_AssistMembers_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProHomePlantInfo p1)
	{
		if (p1 != null)
		{
			if (p1.BuildingId != 0)
			{
				BuildingId = p1.BuildingId;
			}
			if (p1.Index != 0)
			{
				Index = p1.Index;
			}
			if (p1.SeedId != 0)
			{
				SeedId = p1.SeedId;
			}
			if (p1.StartTime != 0L)
			{
				StartTime = p1.StartTime;
			}
			if (p1.RipenTime != 0L)
			{
				RipenTime = p1.RipenTime;
			}
			AssistMembers_.Add(p1.AssistMembers_);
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
				BuildingId = p1.ReadInt32();
				break;
			case 16u:
				Index = p1.ReadInt32();
				break;
			case 24u:
				SeedId = p1.ReadInt32();
				break;
			case 32u:
				StartTime = p1.ReadInt64();
				break;
			case 40u:
				RipenTime = p1.ReadInt64();
				break;
			case 50u:
				AssistMembers_.AddEntriesFrom(p1, _repeated_AssistMembers_codec);
				break;
			}
		}
	}
}
