using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class MountainBattleStartReq : IMessage<MountainBattleStartReq>, IMessage, IEquatable<MountainBattleStartReq>, IDeepCloneable<MountainBattleStartReq>
{
	private static readonly MessageParser<MountainBattleStartReq> _parser = new MessageParser<MountainBattleStartReq>(() => new MountainBattleStartReq());

	private UnknownFieldSet _unknownFields;

	public const int UseArtifactIdFieldNumber = 1;

	private int UseArtifactId_;

	[DebuggerNonUserCode]
	public static MessageParser<MountainBattleStartReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => MountainReflection.Descriptor.MessageTypes.get_Item(12);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int UseArtifactId
	{
		get
		{
			return UseArtifactId_;
		}
		set
		{
			UseArtifactId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public MountainBattleStartReq()
	{
	}

	[DebuggerNonUserCode]
	public MountainBattleStartReq(MountainBattleStartReq _1)
		: this()
	{
		UseArtifactId_ = _1.UseArtifactId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public MountainBattleStartReq Clone()
	{
		return new MountainBattleStartReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as MountainBattleStartReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(MountainBattleStartReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (UseArtifactId != _1.UseArtifactId)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (UseArtifactId != 0)
		{
			num ^= UseArtifactId.GetHashCode();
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
		if (UseArtifactId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(UseArtifactId);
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
		if (UseArtifactId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(UseArtifactId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(MountainBattleStartReq _1)
	{
		if (_1 != null)
		{
			if (_1.UseArtifactId != 0)
			{
				UseArtifactId = _1.UseArtifactId;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream _1)
	{
		uint num;
		while ((num = _1.ReadTag()) != 0)
		{
			if (num != 8)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, _1);
			}
			else
			{
				UseArtifactId = _1.ReadInt32();
			}
		}
	}
}
