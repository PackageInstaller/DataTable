using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProLockedGameFuction : IMessage<ProLockedGameFuction>, IMessage, IEquatable<ProLockedGameFuction>, IDeepCloneable<ProLockedGameFuction>
{
	private static readonly MessageParser<ProLockedGameFuction> _parser = new MessageParser<ProLockedGameFuction>(() => new ProLockedGameFuction());

	private UnknownFieldSet _unknownFields;

	public const int GameFunctionFieldNumber = 1;

	private int GameFunction_;

	public const int ParamListFieldNumber = 2;

	private static readonly FieldCodec<ProLockGameFuncParam> _repeated_ParamList_codec = FieldCodec.ForMessage(18u, ProLockGameFuncParam.Parser);

	private readonly RepeatedField<ProLockGameFuncParam> ParamList_ = new RepeatedField<ProLockGameFuncParam>();

	[DebuggerNonUserCode]
	public static MessageParser<ProLockedGameFuction> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GameFunctionLockReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int GameFunction
	{
		get
		{
			return GameFunction_;
		}
		set
		{
			GameFunction_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProLockGameFuncParam> ParamList => ParamList_;

	[DebuggerNonUserCode]
	public ProLockedGameFuction()
	{
	}

	[DebuggerNonUserCode]
	public ProLockedGameFuction(ProLockedGameFuction p1)
		: this()
	{
		GameFunction_ = p1.GameFunction_;
		ParamList_ = p1.ParamList_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProLockedGameFuction Clone()
	{
		return new ProLockedGameFuction(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProLockedGameFuction);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProLockedGameFuction p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (GameFunction != p1.GameFunction)
		{
			return false;
		}
		if (!ParamList_.Equals(p1.ParamList_))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (GameFunction != 0)
		{
			num ^= GameFunction.GetHashCode();
		}
		num ^= ParamList_.GetHashCode();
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
		if (GameFunction != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(GameFunction);
		}
		ParamList_.WriteTo(p1, _repeated_ParamList_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (GameFunction != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GameFunction);
		}
		num += ParamList_.CalculateSize(_repeated_ParamList_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProLockedGameFuction p1)
	{
		if (p1 != null)
		{
			if (p1.GameFunction != 0)
			{
				GameFunction = p1.GameFunction;
			}
			ParamList_.Add(p1.ParamList_);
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
				GameFunction = p1.ReadInt32();
				break;
			case 18u:
				ParamList_.AddEntriesFrom(p1, _repeated_ParamList_codec);
				break;
			}
		}
	}
}
