using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class GKGGNKNGFMF : global::LINLNMOMNGG<PFKPKOFAJKD>, IMessage<GKGGNKNGFMF>, IMessage, IEquatable<GKGGNKNGFMF>, IDeepCloneable<GKGGNKNGFMF>
{
	private static readonly MessageParser<GKGGNKNGFMF> MMNJJHHIGGP = new MessageParser<GKGGNKNGFMF>(() => new GKGGNKNGFMF());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<PFKPKOFAJKD> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, PFKPKOFAJKD.IDHIIDONIOL);

	private readonly RepeatedField<PFKPKOFAJKD> LOMMLHFDEBO = new RepeatedField<PFKPKOFAJKD>();

	[DebuggerNonUserCode]
	public static MessageParser<GKGGNKNGFMF> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ChessProjectileReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<PFKPKOFAJKD> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public GKGGNKNGFMF Clone()
	{
		return new GKGGNKNGFMF(this);
	}

	[DebuggerNonUserCode]
	public GKGGNKNGFMF(GKGGNKNGFMF FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GKGGNKNGFMF);
	}

	public override RepeatedField<PFKPKOFAJKD> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public bool Equals(GKGGNKNGFMF FAGMGGJEEDO)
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
	public GKGGNKNGFMF()
	{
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
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GKGGNKNGFMF FAGMGGJEEDO)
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
}
