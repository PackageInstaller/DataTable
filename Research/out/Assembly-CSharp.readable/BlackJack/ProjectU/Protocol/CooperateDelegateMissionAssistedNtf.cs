using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class CooperateDelegateMissionAssistedNtf : IMessage<CooperateDelegateMissionAssistedNtf>, IMessage, IEquatable<CooperateDelegateMissionAssistedNtf>, IDeepCloneable<CooperateDelegateMissionAssistedNtf>
{
	private static readonly MessageParser<CooperateDelegateMissionAssistedNtf> _parser = new MessageParser<CooperateDelegateMissionAssistedNtf>(() => new CooperateDelegateMissionAssistedNtf());

	private UnknownFieldSet _unknownFields;

	public const int InfoFieldNumber = 1;

	private ProProcessingDelegateMissionInfo Info_;

	public const int AssistUserFieldNumber = 2;

	private string AssistUser_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<CooperateDelegateMissionAssistedNtf> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => DelegateMissionReflection.Descriptor.MessageTypes.get_Item(10);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public ProProcessingDelegateMissionInfo Info
	{
		get
		{
			return Info_;
		}
		set
		{
			Info_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string AssistUser
	{
		get
		{
			return AssistUser_;
		}
		set
		{
			AssistUser_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public CooperateDelegateMissionAssistedNtf()
	{
	}

	[DebuggerNonUserCode]
	public CooperateDelegateMissionAssistedNtf(CooperateDelegateMissionAssistedNtf p1)
		: this()
	{
		Info_ = ((p1.Info_ != null) ? p1.Info_.Clone() : null);
		AssistUser_ = p1.AssistUser_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public CooperateDelegateMissionAssistedNtf Clone()
	{
		return new CooperateDelegateMissionAssistedNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as CooperateDelegateMissionAssistedNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(CooperateDelegateMissionAssistedNtf p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (!object.Equals(Info, p1.Info))
		{
			return false;
		}
		if (AssistUser != p1.AssistUser)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Info_ != null)
		{
			num ^= Info.GetHashCode();
		}
		if (AssistUser.Length != 0)
		{
			num ^= AssistUser.GetHashCode();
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
		if (Info_ != null)
		{
			p1.WriteRawTag(10);
			p1.WriteMessage(Info);
		}
		if (AssistUser.Length != 0)
		{
			p1.WriteRawTag(18);
			p1.WriteString(AssistUser);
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
		if (Info_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(Info);
		}
		if (AssistUser.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(AssistUser);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CooperateDelegateMissionAssistedNtf p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.Info_ != null)
		{
			if (Info_ == null)
			{
				Info_ = new ProProcessingDelegateMissionInfo();
			}
			Info.MergeFrom(p1.Info);
		}
		if (p1.AssistUser.Length != 0)
		{
			AssistUser = p1.AssistUser;
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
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
			case 10u:
				if (Info_ == null)
				{
					Info_ = new ProProcessingDelegateMissionInfo();
				}
				p1.ReadMessage(Info_);
				break;
			case 18u:
				AssistUser = p1.ReadString();
				break;
			}
		}
	}
}
