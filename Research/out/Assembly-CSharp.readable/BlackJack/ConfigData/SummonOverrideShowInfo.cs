using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class SummonOverrideShowInfo : IMessage<SummonOverrideShowInfo>, IMessage, IEquatable<SummonOverrideShowInfo>, IDeepCloneable<SummonOverrideShowInfo>
{
	private static readonly MessageParser<SummonOverrideShowInfo> _parser = new MessageParser<SummonOverrideShowInfo>(() => new SummonOverrideShowInfo());

	private UnknownFieldSet _unknownFields;

	public const int SummonerShowIdFieldNumber = 1;

	private int SummonerShowId_;

	public const int CreatureShowIdFieldNumber = 2;

	private int CreatureShowId_;

	[DebuggerNonUserCode]
	public static MessageParser<SummonOverrideShowInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SubDataDefineReflection.Descriptor.MessageTypes.get_Item(210);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int SummonerShowId
	{
		get
		{
			return SummonerShowId_;
		}
		set
		{
			SummonerShowId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int CreatureShowId
	{
		get
		{
			return CreatureShowId_;
		}
		set
		{
			CreatureShowId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public SummonOverrideShowInfo()
	{
	}

	[DebuggerNonUserCode]
	public SummonOverrideShowInfo(SummonOverrideShowInfo p1)
		: this()
	{
		SummonerShowId_ = p1.SummonerShowId_;
		CreatureShowId_ = p1.CreatureShowId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SummonOverrideShowInfo Clone()
	{
		return new SummonOverrideShowInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as SummonOverrideShowInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(SummonOverrideShowInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (SummonerShowId != p1.SummonerShowId)
		{
			return false;
		}
		if (CreatureShowId != p1.CreatureShowId)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (SummonerShowId != 0)
		{
			num ^= SummonerShowId.GetHashCode();
		}
		if (CreatureShowId != 0)
		{
			num ^= CreatureShowId.GetHashCode();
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
		if (SummonerShowId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(SummonerShowId);
		}
		if (CreatureShowId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(CreatureShowId);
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
		if (SummonerShowId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SummonerShowId);
		}
		if (CreatureShowId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CreatureShowId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SummonOverrideShowInfo p1)
	{
		if (p1 != null)
		{
			if (p1.SummonerShowId != 0)
			{
				SummonerShowId = p1.SummonerShowId;
			}
			if (p1.CreatureShowId != 0)
			{
				CreatureShowId = p1.CreatureShowId;
			}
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
				SummonerShowId = p1.ReadInt32();
				break;
			case 16u:
				CreatureShowId = p1.ReadInt32();
				break;
			}
		}
	}
}
