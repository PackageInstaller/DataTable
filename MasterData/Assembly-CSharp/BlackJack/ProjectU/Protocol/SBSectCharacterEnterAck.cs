using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class SBSectCharacterEnterAck : IMessage<SBSectCharacterEnterAck>, IMessage, IEquatable<SBSectCharacterEnterAck>, IDeepCloneable<SBSectCharacterEnterAck>
{
	private static readonly MessageParser<SBSectCharacterEnterAck> _parser = new MessageParser<SBSectCharacterEnterAck>(() => new SBSectCharacterEnterAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int FirstEnterFieldNumber = 2;

	private bool FirstEnter_;

	public const int SectCharListsFieldNumber = 3;

	private static readonly FieldCodec<ProSBSectCharacterInfo> _repeated_SectCharLists_codec = FieldCodec.ForMessage(26u, ProSBSectCharacterInfo.Parser);

	private readonly RepeatedField<ProSBSectCharacterInfo> SectCharLists_ = new RepeatedField<ProSBSectCharacterInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<SBSectCharacterEnterAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SelfBuildSectReflection.Descriptor.MessageTypes.get_Item(9);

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
	public bool FirstEnter
	{
		get
		{
			return FirstEnter_;
		}
		set
		{
			FirstEnter_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProSBSectCharacterInfo> SectCharLists => SectCharLists_;

	[DebuggerNonUserCode]
	public SBSectCharacterEnterAck()
	{
	}

	[DebuggerNonUserCode]
	public SBSectCharacterEnterAck(SBSectCharacterEnterAck _1)
		: this()
	{
		Result_ = _1.Result_;
		FirstEnter_ = _1.FirstEnter_;
		SectCharLists_ = _1.SectCharLists_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SBSectCharacterEnterAck Clone()
	{
		return new SBSectCharacterEnterAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as SBSectCharacterEnterAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(SBSectCharacterEnterAck _1)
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
		if (FirstEnter != _1.FirstEnter)
		{
			return false;
		}
		if (!SectCharLists_.Equals(_1.SectCharLists_))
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
		if (FirstEnter)
		{
			num ^= FirstEnter.GetHashCode();
		}
		num ^= SectCharLists_.GetHashCode();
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
		if (FirstEnter)
		{
			_1.WriteRawTag(16);
			_1.WriteBool(FirstEnter);
		}
		SectCharLists_.WriteTo(_1, _repeated_SectCharLists_codec);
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
		if (FirstEnter)
		{
			num += 2;
		}
		num += SectCharLists_.CalculateSize(_repeated_SectCharLists_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SBSectCharacterEnterAck _1)
	{
		if (_1 != null)
		{
			if (_1.Result != 0)
			{
				Result = _1.Result;
			}
			if (_1.FirstEnter)
			{
				FirstEnter = _1.FirstEnter;
			}
			SectCharLists_.Add(_1.SectCharLists_);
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
				Result = _1.ReadInt32();
				break;
			case 16u:
				FirstEnter = _1.ReadBool();
				break;
			case 26u:
				SectCharLists_.AddEntriesFrom(_1, _repeated_SectCharLists_codec);
				break;
			}
		}
	}
}
