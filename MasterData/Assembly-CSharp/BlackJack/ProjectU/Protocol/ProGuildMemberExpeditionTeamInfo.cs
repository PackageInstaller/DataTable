using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProGuildMemberExpeditionTeamInfo : IMessage<ProGuildMemberExpeditionTeamInfo>, IMessage, IEquatable<ProGuildMemberExpeditionTeamInfo>, IDeepCloneable<ProGuildMemberExpeditionTeamInfo>
{
	private static readonly MessageParser<ProGuildMemberExpeditionTeamInfo> _parser = new MessageParser<ProGuildMemberExpeditionTeamInfo>(() => new ProGuildMemberExpeditionTeamInfo());

	private UnknownFieldSet _unknownFields;

	public const int ColdStateFieldNumber = 1;

	private bool ColdState_;

	public const int CharIdsFieldNumber = 2;

	private static readonly FieldCodec<int> _repeated_CharIds_codec = FieldCodec.ForInt32(18u);

	private readonly RepeatedField<int> CharIds_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	public static MessageParser<ProGuildMemberExpeditionTeamInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GuildReflection.Descriptor.MessageTypes.get_Item(24);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public bool ColdState
	{
		get
		{
			return ColdState_;
		}
		set
		{
			ColdState_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> CharIds => CharIds_;

	[DebuggerNonUserCode]
	public ProGuildMemberExpeditionTeamInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProGuildMemberExpeditionTeamInfo(ProGuildMemberExpeditionTeamInfo p1)
		: this()
	{
		ColdState_ = p1.ColdState_;
		CharIds_ = p1.CharIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProGuildMemberExpeditionTeamInfo Clone()
	{
		return new ProGuildMemberExpeditionTeamInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProGuildMemberExpeditionTeamInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProGuildMemberExpeditionTeamInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (ColdState != p1.ColdState)
		{
			return false;
		}
		if (!CharIds_.Equals(p1.CharIds_))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ColdState)
		{
			num ^= ColdState.GetHashCode();
		}
		num ^= CharIds_.GetHashCode();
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
		if (ColdState)
		{
			p1.WriteRawTag(8);
			p1.WriteBool(ColdState);
		}
		CharIds_.WriteTo(p1, _repeated_CharIds_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (ColdState)
		{
			num += 2;
		}
		num += CharIds_.CalculateSize(_repeated_CharIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProGuildMemberExpeditionTeamInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ColdState)
			{
				ColdState = p1.ColdState;
			}
			CharIds_.Add(p1.CharIds_);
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
				ColdState = p1.ReadBool();
				break;
			case 16u:
			case 18u:
				CharIds_.AddEntriesFrom(p1, _repeated_CharIds_codec);
				break;
			}
		}
	}
}
