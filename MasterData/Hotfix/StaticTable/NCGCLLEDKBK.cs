using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class NCGCLLEDKBK : global::LINLNMOMNGG<FPCBPEPCOAD>, IMessage<NCGCLLEDKBK>, IMessage, IEquatable<NCGCLLEDKBK>, IDeepCloneable<NCGCLLEDKBK>
{
	private static readonly MessageParser<NCGCLLEDKBK> MMNJJHHIGGP = new MessageParser<NCGCLLEDKBK>(() => new NCGCLLEDKBK());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<FPCBPEPCOAD> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, FPCBPEPCOAD.IDHIIDONIOL);

	private readonly RepeatedField<FPCBPEPCOAD> LOMMLHFDEBO = new RepeatedField<FPCBPEPCOAD>();

	[DebuggerNonUserCode]
	public static MessageParser<NCGCLLEDKBK> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ActivityHintReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<FPCBPEPCOAD> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public bool Equals(NCGCLLEDKBK FAGMGGJEEDO)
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
	public NCGCLLEDKBK()
	{
	}

	[DebuggerNonUserCode]
	public NCGCLLEDKBK Clone()
	{
		return new NCGCLLEDKBK(this);
	}

	[DebuggerNonUserCode]
	public NCGCLLEDKBK(NCGCLLEDKBK FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NCGCLLEDKBK);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(NCGCLLEDKBK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	public override RepeatedField<FPCBPEPCOAD> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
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
}
