using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProGuildBattlePveUserInfo : IMessage<ProGuildBattlePveUserInfo>, IMessage, IEquatable<ProGuildBattlePveUserInfo>, IDeepCloneable<ProGuildBattlePveUserInfo>
{
	private static readonly MessageParser<ProGuildBattlePveUserInfo> _parser = new MessageParser<ProGuildBattlePveUserInfo>(() => new ProGuildBattlePveUserInfo());

	private UnknownFieldSet _unknownFields;

	public const int UserLevelGroupInfoFieldNumber = 1;

	private static readonly FieldCodec<int> _repeated_UserLevelGroupInfo_codec = FieldCodec.ForInt32(10u);

	private readonly RepeatedField<int> UserLevelGroupInfo_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	public static MessageParser<ProGuildBattlePveUserInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(266);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<int> UserLevelGroupInfo => UserLevelGroupInfo_;

	[DebuggerNonUserCode]
	public ProGuildBattlePveUserInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProGuildBattlePveUserInfo(ProGuildBattlePveUserInfo p1)
		: this()
	{
		UserLevelGroupInfo_ = p1.UserLevelGroupInfo_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProGuildBattlePveUserInfo Clone()
	{
		return new ProGuildBattlePveUserInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProGuildBattlePveUserInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProGuildBattlePveUserInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (!UserLevelGroupInfo_.Equals(p1.UserLevelGroupInfo_))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= UserLevelGroupInfo_.GetHashCode();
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
		UserLevelGroupInfo_.WriteTo(p1, _repeated_UserLevelGroupInfo_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += UserLevelGroupInfo_.CalculateSize(_repeated_UserLevelGroupInfo_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProGuildBattlePveUserInfo p1)
	{
		if (p1 != null)
		{
			UserLevelGroupInfo_.Add(p1.UserLevelGroupInfo_);
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream p1)
	{
		uint num;
		while ((num = p1.ReadTag()) != 0)
		{
			if (num != 8 && num != 10)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, p1);
			}
			else
			{
				UserLevelGroupInfo_.AddEntriesFrom(p1, _repeated_UserLevelGroupInfo_codec);
			}
		}
	}
}
