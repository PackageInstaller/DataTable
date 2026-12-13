using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class GDChallengeLevelInfo : IMessage<GDChallengeLevelInfo>, IMessage, IEquatable<GDChallengeLevelInfo>, IDeepCloneable<GDChallengeLevelInfo>
{
	private static readonly MessageParser<GDChallengeLevelInfo> _parser = new MessageParser<GDChallengeLevelInfo>(() => new GDChallengeLevelInfo());

	private UnknownFieldSet _unknownFields;

	public const int DiffFieldNumber = 1;

	private int Diff_;

	public const int BattleSceneIdFieldNumber = 2;

	private int BattleSceneId_;

	[DebuggerNonUserCode]
	public static MessageParser<GDChallengeLevelInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SubDataDefineReflection.Descriptor.MessageTypes.get_Item(103);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Diff
	{
		get
		{
			return Diff_;
		}
		set
		{
			Diff_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int BattleSceneId
	{
		get
		{
			return BattleSceneId_;
		}
		set
		{
			BattleSceneId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public GDChallengeLevelInfo()
	{
	}

	[DebuggerNonUserCode]
	public GDChallengeLevelInfo(GDChallengeLevelInfo _1)
		: this()
	{
		Diff_ = _1.Diff_;
		BattleSceneId_ = _1.BattleSceneId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public GDChallengeLevelInfo Clone()
	{
		return new GDChallengeLevelInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as GDChallengeLevelInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(GDChallengeLevelInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Diff != _1.Diff)
		{
			return false;
		}
		if (BattleSceneId != _1.BattleSceneId)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Diff != 0)
		{
			num ^= Diff.GetHashCode();
		}
		if (BattleSceneId != 0)
		{
			num ^= BattleSceneId.GetHashCode();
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
		if (Diff != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Diff);
		}
		if (BattleSceneId != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(BattleSceneId);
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
		if (Diff != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Diff);
		}
		if (BattleSceneId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BattleSceneId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GDChallengeLevelInfo _1)
	{
		if (_1 != null)
		{
			if (_1.Diff != 0)
			{
				Diff = _1.Diff;
			}
			if (_1.BattleSceneId != 0)
			{
				BattleSceneId = _1.BattleSceneId;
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
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, _1);
				break;
			case 8u:
				Diff = _1.ReadInt32();
				break;
			case 16u:
				BattleSceneId = _1.ReadInt32();
				break;
			}
		}
	}
}
