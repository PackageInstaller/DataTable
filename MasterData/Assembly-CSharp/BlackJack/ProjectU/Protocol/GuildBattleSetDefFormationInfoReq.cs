using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class GuildBattleSetDefFormationInfoReq : IMessage<GuildBattleSetDefFormationInfoReq>, IMessage, IEquatable<GuildBattleSetDefFormationInfoReq>, IDeepCloneable<GuildBattleSetDefFormationInfoReq>
{
	private static readonly MessageParser<GuildBattleSetDefFormationInfoReq> _parser = new MessageParser<GuildBattleSetDefFormationInfoReq>(() => new GuildBattleSetDefFormationInfoReq());

	private UnknownFieldSet _unknownFields;

	public const int IndexFieldNumber = 1;

	private int Index_;

	public const int SetDefFormationInfoFieldNumber = 2;

	private ProGuildBattleSetDefFormationInfo SetDefFormationInfo_;

	[DebuggerNonUserCode]
	public static MessageParser<GuildBattleSetDefFormationInfoReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GuildBattleReflection.Descriptor.MessageTypes.get_Item(6);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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
	public GuildBattleSetDefFormationInfoReq()
	{
	}

	[DebuggerNonUserCode]
	public GuildBattleSetDefFormationInfoReq(GuildBattleSetDefFormationInfoReq p1)
		: this()
	{
		Index_ = p1.Index_;
		SetDefFormationInfo_ = ((p1.SetDefFormationInfo_ != null) ? p1.SetDefFormationInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public GuildBattleSetDefFormationInfoReq Clone()
	{
		return new GuildBattleSetDefFormationInfoReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as GuildBattleSetDefFormationInfoReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(GuildBattleSetDefFormationInfoReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Index != p1.Index)
		{
			return false;
		}
		if (!object.Equals(SetDefFormationInfo, p1.SetDefFormationInfo))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Index != 0)
		{
			num ^= Index.GetHashCode();
		}
		if (SetDefFormationInfo_ != null)
		{
			num ^= SetDefFormationInfo.GetHashCode();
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
		if (Index != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Index);
		}
		if (SetDefFormationInfo_ != null)
		{
			p1.WriteRawTag(18);
			p1.WriteMessage(SetDefFormationInfo);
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
		if (Index != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Index);
		}
		if (SetDefFormationInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(SetDefFormationInfo);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GuildBattleSetDefFormationInfoReq p1)
	{
		if (p1 == null)
		{
			return;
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
				Index = p1.ReadInt32();
				break;
			case 18u:
				if (SetDefFormationInfo_ == null)
				{
					SetDefFormationInfo_ = new ProGuildBattleSetDefFormationInfo();
				}
				p1.ReadMessage(SetDefFormationInfo_);
				break;
			}
		}
	}
}
