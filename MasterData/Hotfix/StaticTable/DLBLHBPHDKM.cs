using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class DLBLHBPHDKM : global::LINLNMOMNGG<OFFBNCHFBGC>, IMessage<DLBLHBPHDKM>, IMessage, IEquatable<DLBLHBPHDKM>, IDeepCloneable<DLBLHBPHDKM>
{
	private static readonly MessageParser<DLBLHBPHDKM> MMNJJHHIGGP = new MessageParser<DLBLHBPHDKM>(() => new DLBLHBPHDKM());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<OFFBNCHFBGC> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, OFFBNCHFBGC.IDHIIDONIOL);

	private readonly RepeatedField<OFFBNCHFBGC> LOMMLHFDEBO = new RepeatedField<OFFBNCHFBGC>();

	[DebuggerNonUserCode]
	public static MessageParser<DLBLHBPHDKM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyMessageboardReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<OFFBNCHFBGC> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public DLBLHBPHDKM(DLBLHBPHDKM FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public DLBLHBPHDKM Clone()
	{
		return new DLBLHBPHDKM(this);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	public override RepeatedField<OFFBNCHFBGC> GHMPEKMPECH()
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

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public bool Equals(DLBLHBPHDKM FAGMGGJEEDO)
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public DLBLHBPHDKM()
	{
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DLBLHBPHDKM);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(DLBLHBPHDKM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}
}
