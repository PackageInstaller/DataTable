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
	public ProGuildBattlePveUserInfo(ProGuildBattlePveUserInfo _1)
		: this()
	{
		UserLevelGroupInfo_ = _1.UserLevelGroupInfo_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProGuildBattlePveUserInfo Clone()
	{
		return new ProGuildBattlePveUserInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProGuildBattlePveUserInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProGuildBattlePveUserInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (!UserLevelGroupInfo_.Equals(_1.UserLevelGroupInfo_))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		UserLevelGroupInfo_.WriteTo(_1, _repeated_UserLevelGroupInfo_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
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
	public void MergeFrom(ProGuildBattlePveUserInfo _1)
	{
		if (_1 != null)
		{
			UserLevelGroupInfo_.Add(_1.UserLevelGroupInfo_);
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream _1)
	{
		uint num;
		while ((num = _1.ReadTag()) != 0)
		{
			if (num != 8 && num != 10)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, _1);
			}
			else
			{
				UserLevelGroupInfo_.AddEntriesFrom(_1, _repeated_UserLevelGroupInfo_codec);
			}
		}
	}
}
