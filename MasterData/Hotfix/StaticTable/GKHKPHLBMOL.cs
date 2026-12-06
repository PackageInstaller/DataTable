using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class GKHKPHLBMOL : global::LINLNMOMNGG<MNEMBDNIJFI>, IMessage<GKHKPHLBMOL>, IMessage, IEquatable<GKHKPHLBMOL>, IDeepCloneable<GKHKPHLBMOL>
{
	private static readonly MessageParser<GKHKPHLBMOL> MMNJJHHIGGP = new MessageParser<GKHKPHLBMOL>(() => new GKHKPHLBMOL());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<MNEMBDNIJFI> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, MNEMBDNIJFI.IDHIIDONIOL);

	private readonly RepeatedField<MNEMBDNIJFI> LOMMLHFDEBO = new RepeatedField<MNEMBDNIJFI>();

	[DebuggerNonUserCode]
	public static MessageParser<GKHKPHLBMOL> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => PlanReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<MNEMBDNIJFI> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public GKHKPHLBMOL()
	{
	}

	public override RepeatedField<MNEMBDNIJFI> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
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
	public bool Equals(GKHKPHLBMOL FAGMGGJEEDO)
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
	public GKHKPHLBMOL(GKHKPHLBMOL FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GKHKPHLBMOL);
	}

	[DebuggerNonUserCode]
	public GKHKPHLBMOL Clone()
	{
		return new GKHKPHLBMOL(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GKHKPHLBMOL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}
}
