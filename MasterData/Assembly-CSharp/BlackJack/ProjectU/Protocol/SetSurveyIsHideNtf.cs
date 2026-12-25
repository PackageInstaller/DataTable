using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class SetSurveyIsHideNtf : IMessage<SetSurveyIsHideNtf>, IMessage, IEquatable<SetSurveyIsHideNtf>, IDeepCloneable<SetSurveyIsHideNtf>
{
	private static readonly MessageParser<SetSurveyIsHideNtf> _parser = new MessageParser<SetSurveyIsHideNtf>(() => new SetSurveyIsHideNtf());

	private UnknownFieldSet _unknownFields;

	public const int IdFieldNumber = 1;

	private int Id_;

	public const int IsHideFieldNumber = 2;

	private bool IsHide_;

	[DebuggerNonUserCode]
	public static MessageParser<SetSurveyIsHideNtf> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SurveyReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Id
	{
		get
		{
			return Id_;
		}
		set
		{
			Id_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IsHide
	{
		get
		{
			return IsHide_;
		}
		set
		{
			IsHide_ = value;
		}
	}

	[DebuggerNonUserCode]
	public SetSurveyIsHideNtf()
	{
	}

	[DebuggerNonUserCode]
	public SetSurveyIsHideNtf(SetSurveyIsHideNtf p1)
		: this()
	{
		Id_ = p1.Id_;
		IsHide_ = p1.IsHide_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SetSurveyIsHideNtf Clone()
	{
		return new SetSurveyIsHideNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as SetSurveyIsHideNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(SetSurveyIsHideNtf p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Id != p1.Id)
		{
			return false;
		}
		if (IsHide != p1.IsHide)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Id != 0)
		{
			num ^= Id.GetHashCode();
		}
		if (IsHide)
		{
			num ^= IsHide.GetHashCode();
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (Id != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Id);
		}
		if (IsHide)
		{
			p1.WriteRawTag(16);
			p1.WriteBool(IsHide);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (Id != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Id);
		}
		if (IsHide)
		{
			num += 2;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SetSurveyIsHideNtf p1)
	{
		if (p1 != null)
		{
			if (p1.Id != 0)
			{
				Id = p1.Id;
			}
			if (p1.IsHide)
			{
				IsHide = p1.IsHide;
			}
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
				Id = p1.ReadInt32();
				break;
			case 16u:
				IsHide = p1.ReadBool();
				break;
			}
		}
	}
}
