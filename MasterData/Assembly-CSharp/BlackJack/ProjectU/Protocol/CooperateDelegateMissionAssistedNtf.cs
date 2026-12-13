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
	public CooperateDelegateMissionAssistedNtf(CooperateDelegateMissionAssistedNtf _1)
		: this()
	{
		Info_ = ((_1.Info_ != null) ? _1.Info_.Clone() : null);
		AssistUser_ = _1.AssistUser_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public CooperateDelegateMissionAssistedNtf Clone()
	{
		return new CooperateDelegateMissionAssistedNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as CooperateDelegateMissionAssistedNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(CooperateDelegateMissionAssistedNtf _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (!object.Equals(Info, _1.Info))
		{
			return false;
		}
		if (AssistUser != _1.AssistUser)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (Info_ != null)
		{
			_1.WriteRawTag(10);
			_1.WriteMessage(Info);
		}
		if (AssistUser.Length != 0)
		{
			_1.WriteRawTag(18);
			_1.WriteString(AssistUser);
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
	public void MergeFrom(CooperateDelegateMissionAssistedNtf _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.Info_ != null)
		{
			if (Info_ == null)
			{
				Info_ = new ProProcessingDelegateMissionInfo();
			}
			Info.MergeFrom(_1.Info);
		}
		if (_1.AssistUser.Length != 0)
		{
			AssistUser = _1.AssistUser;
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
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
			case 10u:
				if (Info_ == null)
				{
					Info_ = new ProProcessingDelegateMissionInfo();
				}
				_1.ReadMessage(Info_);
				break;
			case 18u:
				AssistUser = _1.ReadString();
				break;
			}
		}
	}
}
