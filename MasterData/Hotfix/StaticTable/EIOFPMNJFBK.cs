using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class EIOFPMNJFBK : global::LINLNMOMNGG<BCBHMGMGKOI>, IMessage<EIOFPMNJFBK>, IMessage, IEquatable<EIOFPMNJFBK>, IDeepCloneable<EIOFPMNJFBK>
{
	private static readonly MessageParser<EIOFPMNJFBK> MMNJJHHIGGP = new MessageParser<EIOFPMNJFBK>(() => new EIOFPMNJFBK());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<BCBHMGMGKOI> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, BCBHMGMGKOI.IDHIIDONIOL);

	private readonly RepeatedField<BCBHMGMGKOI> LOMMLHFDEBO = new RepeatedField<BCBHMGMGKOI>();

	[DebuggerNonUserCode]
	public static MessageParser<EIOFPMNJFBK> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => CharacterVoiceReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<BCBHMGMGKOI> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public EIOFPMNJFBK()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		uint num;
		while ((num = NJLELAOLJLP.ReadTag()) != 0)
		{
			if (num != 10)
			{
				NJLELAOLJLP.SkipLastField();
			}
			else
			{
				LOMMLHFDEBO.AddEntriesFrom(NJLELAOLJLP, IKCNIGOHBDJ);
			}
		}
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public EIOFPMNJFBK Clone()
	{
		return new EIOFPMNJFBK(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(EIOFPMNJFBK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as EIOFPMNJFBK);
	}

	[DebuggerNonUserCode]
	public EIOFPMNJFBK(EIOFPMNJFBK FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public bool Equals(EIOFPMNJFBK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!LOMMLHFDEBO.Equals(FAGMGGJEEDO.LOMMLHFDEBO))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	public override RepeatedField<BCBHMGMGKOI> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}
}
