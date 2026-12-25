using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class GuildBattleSetDefFormationInfoAck : IMessage<GuildBattleSetDefFormationInfoAck>, IMessage, IEquatable<GuildBattleSetDefFormationInfoAck>, IDeepCloneable<GuildBattleSetDefFormationInfoAck>
{
	private static readonly MessageParser<GuildBattleSetDefFormationInfoAck> _parser = new MessageParser<GuildBattleSetDefFormationInfoAck>(() => new GuildBattleSetDefFormationInfoAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int IndexFieldNumber = 2;

	private int Index_;

	public const int SetDefFormationInfoFieldNumber = 3;

	private ProGuildBattleSetDefFormationInfo SetDefFormationInfo_;

	public const int SimpleInfoFieldNumber = 4;

	private ProGuildBattleDefFormationSimpleInfo SimpleInfo_;

	[DebuggerNonUserCode]
	public static MessageParser<GuildBattleSetDefFormationInfoAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GuildBattleReflection.Descriptor.MessageTypes.get_Item(7);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Result
	{
		get
		{
			return Result_;
		}
		set
		{
			Result_ = value;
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
	public ProGuildBattleSetDefFormationInfo SetDefFormationInfo
	{
		get
		{
			return SetDefFormationInfo_;
		}
		set
		{
			SetDefFormationInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProGuildBattleDefFormationSimpleInfo SimpleInfo
	{
		get
		{
			return SimpleInfo_;
		}
		set
		{
			SimpleInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public GuildBattleSetDefFormationInfoAck()
	{
	}

	[DebuggerNonUserCode]
	public GuildBattleSetDefFormationInfoAck(GuildBattleSetDefFormationInfoAck p1)
		: this()
	{
		Result_ = p1.Result_;
		Index_ = p1.Index_;
		SetDefFormationInfo_ = ((p1.SetDefFormationInfo_ != null) ? p1.SetDefFormationInfo_.Clone() : null);
		SimpleInfo_ = ((p1.SimpleInfo_ != null) ? p1.SimpleInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public GuildBattleSetDefFormationInfoAck Clone()
	{
		return new GuildBattleSetDefFormationInfoAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as GuildBattleSetDefFormationInfoAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(GuildBattleSetDefFormationInfoAck p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Result != p1.Result)
		{
			return false;
		}
		if (Index != p1.Index)
		{
			return false;
		}
		if (!object.Equals(SetDefFormationInfo, p1.SetDefFormationInfo))
		{
			return false;
		}
		if (!object.Equals(SimpleInfo, p1.SimpleInfo))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Result != 0)
		{
			num ^= Result.GetHashCode();
		}
		if (Index != 0)
		{
			num ^= Index.GetHashCode();
		}
		if (SetDefFormationInfo_ != null)
		{
			num ^= SetDefFormationInfo.GetHashCode();
		}
		if (SimpleInfo_ != null)
		{
			num ^= SimpleInfo.GetHashCode();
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
		if (Result != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Result);
		}
		if (Index != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(Index);
		}
		if (SetDefFormationInfo_ != null)
		{
			p1.WriteRawTag(26);
			p1.WriteMessage(SetDefFormationInfo);
		}
		if (SimpleInfo_ != null)
		{
			p1.WriteRawTag(34);
			p1.WriteMessage(SimpleInfo);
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
		if (Result != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Result);
		}
		if (Index != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Index);
		}
		if (SetDefFormationInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(SetDefFormationInfo);
		}
		if (SimpleInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(SimpleInfo);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GuildBattleSetDefFormationInfoAck p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.Result != 0)
		{
			Result = p1.Result;
		}
		if (p1.Index != 0)
		{
			Index = p1.Index;
		}
		if (p1.SetDefFormationInfo_ != null)
		{
			if (SetDefFormationInfo_ == null)
			{
				SetDefFormationInfo_ = new ProGuildBattleSetDefFormationInfo();
			}
			SetDefFormationInfo.MergeFrom(p1.SetDefFormationInfo);
		}
		if (p1.SimpleInfo_ != null)
		{
			if (SimpleInfo_ == null)
			{
				SimpleInfo_ = new ProGuildBattleDefFormationSimpleInfo();
			}
			SimpleInfo.MergeFrom(p1.SimpleInfo);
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
				Result = p1.ReadInt32();
				break;
			case 16u:
				Index = p1.ReadInt32();
				break;
			case 26u:
				if (SetDefFormationInfo_ == null)
				{
					SetDefFormationInfo_ = new ProGuildBattleSetDefFormationInfo();
				}
				p1.ReadMessage(SetDefFormationInfo_);
				break;
			case 34u:
				if (SimpleInfo_ == null)
				{
					SimpleInfo_ = new ProGuildBattleDefFormationSimpleInfo();
				}
				p1.ReadMessage(SimpleInfo_);
				break;
			}
		}
	}
}
