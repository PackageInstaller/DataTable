using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class MajorBattleFieldDataSectionNtf : IMessage<MajorBattleFieldDataSectionNtf>, IMessage, IEquatable<MajorBattleFieldDataSectionNtf>, IDeepCloneable<MajorBattleFieldDataSectionNtf>
{
	private static readonly MessageParser<MajorBattleFieldDataSectionNtf> _parser = new MessageParser<MajorBattleFieldDataSectionNtf>(() => new MajorBattleFieldDataSectionNtf());

	private UnknownFieldSet _unknownFields;

	public const int VersionFieldNumber = 1;

	private uint Version_;

	public const int StateFieldNumber = 2;

	private ProMajorBattleFieldPlayerInfo State_;

	[DebuggerNonUserCode]
	public static MessageParser<MajorBattleFieldDataSectionNtf> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GameServerDataSectionProtocolReflection.Descriptor.MessageTypes.get_Item(110);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public uint Version
	{
		get
		{
			return Version_;
		}
		set
		{
			Version_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProMajorBattleFieldPlayerInfo State
	{
		get
		{
			return State_;
		}
		set
		{
			State_ = value;
		}
	}

	[DebuggerNonUserCode]
	public MajorBattleFieldDataSectionNtf()
	{
	}

	[DebuggerNonUserCode]
	public MajorBattleFieldDataSectionNtf(MajorBattleFieldDataSectionNtf p1)
		: this()
	{
		Version_ = p1.Version_;
		State_ = ((p1.State_ != null) ? p1.State_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public MajorBattleFieldDataSectionNtf Clone()
	{
		return new MajorBattleFieldDataSectionNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as MajorBattleFieldDataSectionNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(MajorBattleFieldDataSectionNtf p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Version != p1.Version)
		{
			return false;
		}
		if (!object.Equals(State, p1.State))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Version != 0)
		{
			num ^= Version.GetHashCode();
		}
		if (State_ != null)
		{
			num ^= State.GetHashCode();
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
		if (Version != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteUInt32(Version);
		}
		if (State_ != null)
		{
			p1.WriteRawTag(18);
			p1.WriteMessage(State);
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
		if (Version != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(Version);
		}
		if (State_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(State);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(MajorBattleFieldDataSectionNtf p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.Version != 0)
		{
			Version = p1.Version;
		}
		if (p1.State_ != null)
		{
			if (State_ == null)
			{
				State_ = new ProMajorBattleFieldPlayerInfo();
			}
			State.MergeFrom(p1.State);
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
			case 8u:
				Version = p1.ReadUInt32();
				break;
			case 18u:
				if (State_ == null)
				{
					State_ = new ProMajorBattleFieldPlayerInfo();
				}
				p1.ReadMessage(State_);
				break;
			}
		}
	}
}
