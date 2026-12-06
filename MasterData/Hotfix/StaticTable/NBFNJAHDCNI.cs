using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class NBFNJAHDCNI : global::LINLNMOMNGG<HEEJDPCDCBM>, IMessage<NBFNJAHDCNI>, IMessage, IEquatable<NBFNJAHDCNI>, IDeepCloneable<NBFNJAHDCNI>
{
	private static readonly MessageParser<NBFNJAHDCNI> MMNJJHHIGGP = new MessageParser<NBFNJAHDCNI>(() => new NBFNJAHDCNI());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<HEEJDPCDCBM> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, HEEJDPCDCBM.IDHIIDONIOL);

	private readonly RepeatedField<HEEJDPCDCBM> LOMMLHFDEBO = new RepeatedField<HEEJDPCDCBM>();

	[DebuggerNonUserCode]
	public static MessageParser<NBFNJAHDCNI> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => SimWeeklyRankingReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<HEEJDPCDCBM> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	public override RepeatedField<HEEJDPCDCBM> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NBFNJAHDCNI);
	}

	[DebuggerNonUserCode]
	public NBFNJAHDCNI()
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
	public bool Equals(NBFNJAHDCNI FAGMGGJEEDO)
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
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public NBFNJAHDCNI Clone()
	{
		return new NBFNJAHDCNI(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(NBFNJAHDCNI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public NBFNJAHDCNI(NBFNJAHDCNI FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}
}
