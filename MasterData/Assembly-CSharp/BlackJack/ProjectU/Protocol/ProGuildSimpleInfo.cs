using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProGuildSimpleInfo : IMessage<ProGuildSimpleInfo>, IMessage, IEquatable<ProGuildSimpleInfo>, IDeepCloneable<ProGuildSimpleInfo>
{
	private static readonly MessageParser<ProGuildSimpleInfo> _parser = new MessageParser<ProGuildSimpleInfo>(() => new ProGuildSimpleInfo());

	private UnknownFieldSet _unknownFields;

	public const int GuildIdFieldNumber = 1;

	private ulong GuildId_;

	public const int GuildNameFieldNumber = 2;

	private string GuildName_ = "";

	public const int FightFieldNumber = 3;

	private int Fight_;

	public const int ChairmanFieldNumber = 4;

	private ProUserSummary Chairman_;

	[DebuggerNonUserCode]
	public static MessageParser<ProGuildSimpleInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(136);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public ulong GuildId
	{
		get
		{
			return GuildId_;
		}
		set
		{
			GuildId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string GuildName
	{
		get
		{
			return GuildName_;
		}
		set
		{
			GuildName_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int Fight
	{
		get
		{
			return Fight_;
		}
		set
		{
			Fight_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProUserSummary Chairman
	{
		get
		{
			return Chairman_;
		}
		set
		{
			Chairman_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProGuildSimpleInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProGuildSimpleInfo(ProGuildSimpleInfo _1)
		: this()
	{
		GuildId_ = _1.GuildId_;
		GuildName_ = _1.GuildName_;
		Fight_ = _1.Fight_;
		Chairman_ = ((_1.Chairman_ != null) ? _1.Chairman_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProGuildSimpleInfo Clone()
	{
		return new ProGuildSimpleInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProGuildSimpleInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProGuildSimpleInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (GuildId != _1.GuildId)
		{
			return false;
		}
		if (GuildName != _1.GuildName)
		{
			return false;
		}
		if (Fight != _1.Fight)
		{
			return false;
		}
		if (!object.Equals(Chairman, _1.Chairman))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (GuildId != 0L)
		{
			num ^= GuildId.GetHashCode();
		}
		if (GuildName.Length != 0)
		{
			num ^= GuildName.GetHashCode();
		}
		if (Fight != 0)
		{
			num ^= Fight.GetHashCode();
		}
		if (Chairman_ != null)
		{
			num ^= Chairman.GetHashCode();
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
		if (GuildId != 0L)
		{
			_1.WriteRawTag(8);
			_1.WriteUInt64(GuildId);
		}
		if (GuildName.Length != 0)
		{
			_1.WriteRawTag(18);
			_1.WriteString(GuildName);
		}
		if (Fight != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(Fight);
		}
		if (Chairman_ != null)
		{
			_1.WriteRawTag(34);
			_1.WriteMessage(Chairman);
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
		if (GuildId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(GuildId);
		}
		if (GuildName.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(GuildName);
		}
		if (Fight != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Fight);
		}
		if (Chairman_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(Chairman);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProGuildSimpleInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.GuildId != 0L)
		{
			GuildId = _1.GuildId;
		}
		if (_1.GuildName.Length != 0)
		{
			GuildName = _1.GuildName;
		}
		if (_1.Fight != 0)
		{
			Fight = _1.Fight;
		}
		if (_1.Chairman_ != null)
		{
			if (Chairman_ == null)
			{
				Chairman_ = new ProUserSummary();
			}
			Chairman.MergeFrom(_1.Chairman);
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
				GuildId = _1.ReadUInt64();
				break;
			case 18u:
				GuildName = _1.ReadString();
				break;
			case 24u:
				Fight = _1.ReadInt32();
				break;
			case 34u:
				if (Chairman_ == null)
				{
					Chairman_ = new ProUserSummary();
				}
				_1.ReadMessage(Chairman_);
				break;
			}
		}
	}
}
