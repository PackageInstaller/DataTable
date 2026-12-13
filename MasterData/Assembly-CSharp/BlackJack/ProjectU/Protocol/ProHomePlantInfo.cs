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
	public ProHomePlantInfo(ProHomePlantInfo _1)
		: this()
	{
		BuildingId_ = _1.BuildingId_;
		Index_ = _1.Index_;
		SeedId_ = _1.SeedId_;
		StartTime_ = _1.StartTime_;
		RipenTime_ = _1.RipenTime_;
		AssistMembers_ = _1.AssistMembers_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProHomePlantInfo Clone()
	{
		return new ProHomePlantInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProHomePlantInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProHomePlantInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (BuildingId != _1.BuildingId)
		{
			return false;
		}
		if (Index != _1.Index)
		{
			return false;
		}
		if (SeedId != _1.SeedId)
		{
			return false;
		}
		if (StartTime != _1.StartTime)
		{
			return false;
		}
		if (RipenTime != _1.RipenTime)
		{
			return false;
		}
		if (!AssistMembers_.Equals(_1.AssistMembers_))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (BuildingId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(BuildingId);
		}
		if (Index != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(Index);
		}
		if (SeedId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(SeedId);
		}
		if (StartTime != 0L)
		{
			_1.WriteRawTag(32);
			_1.WriteInt64(StartTime);
		}
		if (RipenTime != 0L)
		{
			_1.WriteRawTag(40);
			_1.WriteInt64(RipenTime);
		}
		AssistMembers_.WriteTo(_1, _repeated_AssistMembers_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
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
	public void MergeFrom(ProHomePlantInfo _1)
	{
		if (_1 != null)
		{
			if (_1.BuildingId != 0)
			{
				BuildingId = _1.BuildingId;
			}
			if (_1.Index != 0)
			{
				Index = _1.Index;
			}
			if (_1.SeedId != 0)
			{
				SeedId = _1.SeedId;
			}
			if (_1.StartTime != 0L)
			{
				StartTime = _1.StartTime;
			}
			if (_1.RipenTime != 0L)
			{
				RipenTime = _1.RipenTime;
			}
			AssistMembers_.Add(_1.AssistMembers_);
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
				BuildingId = _1.ReadInt32();
				break;
			case 16u:
				Index = _1.ReadInt32();
				break;
			case 24u:
				SeedId = _1.ReadInt32();
				break;
			case 32u:
				StartTime = _1.ReadInt64();
				break;
			case 40u:
				RipenTime = _1.ReadInt64();
				break;
			case 50u:
				AssistMembers_.AddEntriesFrom(_1, _repeated_AssistMembers_codec);
				break;
			}
		}
	}
}
