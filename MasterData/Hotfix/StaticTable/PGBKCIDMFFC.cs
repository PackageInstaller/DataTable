using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class PGBKCIDMFFC : global::LINLNMOMNGG<MEJFKEKPICB>, IMessage<PGBKCIDMFFC>, IMessage, IEquatable<PGBKCIDMFFC>, IDeepCloneable<PGBKCIDMFFC>
{
	private static readonly MessageParser<PGBKCIDMFFC> MMNJJHHIGGP = new MessageParser<PGBKCIDMFFC>(() => new PGBKCIDMFFC());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<MEJFKEKPICB> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, MEJFKEKPICB.IDHIIDONIOL);

	private readonly RepeatedField<MEJFKEKPICB> LOMMLHFDEBO = new RepeatedField<MEJFKEKPICB>();

	[DebuggerNonUserCode]
	public static MessageParser<PGBKCIDMFFC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => WeakMapReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<MEJFKEKPICB> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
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
	public PGBKCIDMFFC()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(PGBKCIDMFFC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PGBKCIDMFFC);
	}

	[DebuggerNonUserCode]
	public bool Equals(PGBKCIDMFFC FAGMGGJEEDO)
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
	public PGBKCIDMFFC(PGBKCIDMFFC FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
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
	public PGBKCIDMFFC Clone()
	{
		return new PGBKCIDMFFC(this);
	}

	public override RepeatedField<MEJFKEKPICB> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}
}
