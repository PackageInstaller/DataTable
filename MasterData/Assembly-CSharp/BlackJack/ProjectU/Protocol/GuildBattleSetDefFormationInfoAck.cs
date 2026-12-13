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
	public GuildBattleSetDefFormationInfoAck(GuildBattleSetDefFormationInfoAck _1)
		: this()
	{
		Result_ = _1.Result_;
		Index_ = _1.Index_;
		SetDefFormationInfo_ = ((_1.SetDefFormationInfo_ != null) ? _1.SetDefFormationInfo_.Clone() : null);
		SimpleInfo_ = ((_1.SimpleInfo_ != null) ? _1.SimpleInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public GuildBattleSetDefFormationInfoAck Clone()
	{
		return new GuildBattleSetDefFormationInfoAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as GuildBattleSetDefFormationInfoAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(GuildBattleSetDefFormationInfoAck _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Result != _1.Result)
		{
			return false;
		}
		if (Index != _1.Index)
		{
			return false;
		}
		if (!object.Equals(SetDefFormationInfo, _1.SetDefFormationInfo))
		{
			return false;
		}
		if (!object.Equals(SimpleInfo, _1.SimpleInfo))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (Result != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Result);
		}
		if (Index != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(Index);
		}
		if (SetDefFormationInfo_ != null)
		{
			_1.WriteRawTag(26);
			_1.WriteMessage(SetDefFormationInfo);
		}
		if (SimpleInfo_ != null)
		{
			_1.WriteRawTag(34);
			_1.WriteMessage(SimpleInfo);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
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
	public void MergeFrom(GuildBattleSetDefFormationInfoAck _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.Result != 0)
		{
			Result = _1.Result;
		}
		if (_1.Index != 0)
		{
			Index = _1.Index;
		}
		if (_1.SetDefFormationInfo_ != null)
		{
			if (SetDefFormationInfo_ == null)
			{
				SetDefFormationInfo_ = new ProGuildBattleSetDefFormationInfo();
			}
			SetDefFormationInfo.MergeFrom(_1.SetDefFormationInfo);
		}
		if (_1.SimpleInfo_ != null)
		{
			if (SimpleInfo_ == null)
			{
				SimpleInfo_ = new ProGuildBattleDefFormationSimpleInfo();
			}
			SimpleInfo.MergeFrom(_1.SimpleInfo);
		}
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
				Result = _1.ReadInt32();
				break;
			case 16u:
				Index = _1.ReadInt32();
				break;
			case 26u:
				if (SetDefFormationInfo_ == null)
				{
					SetDefFormationInfo_ = new ProGuildBattleSetDefFormationInfo();
				}
				_1.ReadMessage(SetDefFormationInfo_);
				break;
			case 34u:
				if (SimpleInfo_ == null)
				{
					SimpleInfo_ = new ProGuildBattleDefFormationSimpleInfo();
				}
				_1.ReadMessage(SimpleInfo_);
				break;
			}
		}
	}
}
