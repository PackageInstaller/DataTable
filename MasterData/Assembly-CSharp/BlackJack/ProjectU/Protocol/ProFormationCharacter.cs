using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProFormationCharacter : IMessage<ProFormationCharacter>, IMessage, IEquatable<ProFormationCharacter>, IDeepCloneable<ProFormationCharacter>
{
	private static readonly MessageParser<ProFormationCharacter> _parser = new MessageParser<ProFormationCharacter>(() => new ProFormationCharacter());

	private UnknownFieldSet _unknownFields;

	public const int CharIdFieldNumber = 1;

	private int CharId_;

	public const int SetupXFieldNumber = 2;

	private int SetupX_;

	public const int SetupYFieldNumber = 3;

	private int SetupY_;

	[DebuggerNonUserCode]
	public static MessageParser<ProFormationCharacter> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(43);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int CharId
	{
		get
		{
			return CharId_;
		}
		set
		{
			CharId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SetupX
	{
		get
		{
			return SetupX_;
		}
		set
		{
			SetupX_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SetupY
	{
		get
		{
			return SetupY_;
		}
		set
		{
			SetupY_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProFormationCharacter()
	{
	}

	[DebuggerNonUserCode]
	public ProFormationCharacter(ProFormationCharacter _1)
		: this()
	{
		CharId_ = _1.CharId_;
		SetupX_ = _1.SetupX_;
		SetupY_ = _1.SetupY_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProFormationCharacter Clone()
	{
		return new ProFormationCharacter(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProFormationCharacter);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProFormationCharacter _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (CharId != _1.CharId)
		{
			return false;
		}
		if (SetupX != _1.SetupX)
		{
			return false;
		}
		if (SetupY != _1.SetupY)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (CharId != 0)
		{
			num ^= CharId.GetHashCode();
		}
		if (SetupX != 0)
		{
			num ^= SetupX.GetHashCode();
		}
		if (SetupY != 0)
		{
			num ^= SetupY.GetHashCode();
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
		if (CharId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(CharId);
		}
		if (SetupX != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(SetupX);
		}
		if (SetupY != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(SetupY);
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
		if (CharId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CharId);
		}
		if (SetupX != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SetupX);
		}
		if (SetupY != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SetupY);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProFormationCharacter _1)
	{
		if (_1 != null)
		{
			if (_1.CharId != 0)
			{
				CharId = _1.CharId;
			}
			if (_1.SetupX != 0)
			{
				SetupX = _1.SetupX;
			}
			if (_1.SetupY != 0)
			{
				SetupY = _1.SetupY;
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
				CharId = _1.ReadInt32();
				break;
			case 16u:
				SetupX = _1.ReadInt32();
				break;
			case 24u:
				SetupY = _1.ReadInt32();
				break;
			}
		}
	}
}
