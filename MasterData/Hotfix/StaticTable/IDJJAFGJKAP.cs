using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class IDJJAFGJKAP : global::LINLNMOMNGG<MCLNAMIJBBI>, IMessage<IDJJAFGJKAP>, IMessage, IEquatable<IDJJAFGJKAP>, IDeepCloneable<IDJJAFGJKAP>
{
	private static readonly MessageParser<IDJJAFGJKAP> MMNJJHHIGGP = new MessageParser<IDJJAFGJKAP>(() => new IDJJAFGJKAP());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<MCLNAMIJBBI> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, MCLNAMIJBBI.IDHIIDONIOL);

	private readonly RepeatedField<MCLNAMIJBBI> LOMMLHFDEBO = new RepeatedField<MCLNAMIJBBI>();

	[DebuggerNonUserCode]
	public static MessageParser<IDJJAFGJKAP> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => StoreAffectionReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<MCLNAMIJBBI> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public IDJJAFGJKAP(IDJJAFGJKAP FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public bool Equals(IDJJAFGJKAP FAGMGGJEEDO)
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as IDJJAFGJKAP);
	}

	[DebuggerNonUserCode]
	public IDJJAFGJKAP Clone()
	{
		return new IDJJAFGJKAP(this);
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
	public IDJJAFGJKAP()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(IDJJAFGJKAP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	public override RepeatedField<MCLNAMIJBBI> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}
}
