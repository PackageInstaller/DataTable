using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ComboProgressEffect : IMessage<ComboProgressEffect>, IMessage, IEquatable<ComboProgressEffect>, IDeepCloneable<ComboProgressEffect>
{
	private static readonly MessageParser<ComboProgressEffect> _parser = new MessageParser<ComboProgressEffect>(() => new ComboProgressEffect());

	private UnknownFieldSet _unknownFields;

	public const int ProgressFieldNumber = 1;

	private int Progress_;

	public const int ScoreBonusFieldNumber = 2;

	private int ScoreBonus_;

	public const int WishSpeedBonusFieldNumber = 3;

	private int WishSpeedBonus_;

	[DebuggerNonUserCode]
	public static MessageParser<ComboProgressEffect> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SubDataDefineReflection.Descriptor.MessageTypes.get_Item(53);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Progress
	{
		get
		{
			return Progress_;
		}
		set
		{
			Progress_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ScoreBonus
	{
		get
		{
			return ScoreBonus_;
		}
		set
		{
			ScoreBonus_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int WishSpeedBonus
	{
		get
		{
			return WishSpeedBonus_;
		}
		set
		{
			WishSpeedBonus_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ComboProgressEffect()
	{
	}

	[DebuggerNonUserCode]
	public ComboProgressEffect(ComboProgressEffect _1)
		: this()
	{
		Progress_ = _1.Progress_;
		ScoreBonus_ = _1.ScoreBonus_;
		WishSpeedBonus_ = _1.WishSpeedBonus_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ComboProgressEffect Clone()
	{
		return new ComboProgressEffect(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ComboProgressEffect);
	}

	[DebuggerNonUserCode]
	public bool Equals(ComboProgressEffect _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Progress != _1.Progress)
		{
			return false;
		}
		if (ScoreBonus != _1.ScoreBonus)
		{
			return false;
		}
		if (WishSpeedBonus != _1.WishSpeedBonus)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Progress != 0)
		{
			num ^= Progress.GetHashCode();
		}
		if (ScoreBonus != 0)
		{
			num ^= ScoreBonus.GetHashCode();
		}
		if (WishSpeedBonus != 0)
		{
			num ^= WishSpeedBonus.GetHashCode();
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
		if (Progress != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Progress);
		}
		if (ScoreBonus != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ScoreBonus);
		}
		if (WishSpeedBonus != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(WishSpeedBonus);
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
		if (Progress != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Progress);
		}
		if (ScoreBonus != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ScoreBonus);
		}
		if (WishSpeedBonus != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(WishSpeedBonus);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ComboProgressEffect _1)
	{
		if (_1 != null)
		{
			if (_1.Progress != 0)
			{
				Progress = _1.Progress;
			}
			if (_1.ScoreBonus != 0)
			{
				ScoreBonus = _1.ScoreBonus;
			}
			if (_1.WishSpeedBonus != 0)
			{
				WishSpeedBonus = _1.WishSpeedBonus;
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
				Progress = _1.ReadInt32();
				break;
			case 16u:
				ScoreBonus = _1.ReadInt32();
				break;
			case 24u:
				WishSpeedBonus = _1.ReadInt32();
				break;
			}
		}
	}
}
