using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class PGBMFNDONHJ : global::LINLNMOMNGG<NGNELAMHJKP>, IMessage<PGBMFNDONHJ>, IMessage, IEquatable<PGBMFNDONHJ>, IDeepCloneable<PGBMFNDONHJ>
{
	private static readonly MessageParser<PGBMFNDONHJ> MMNJJHHIGGP = new MessageParser<PGBMFNDONHJ>(() => new PGBMFNDONHJ());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<NGNELAMHJKP> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, NGNELAMHJKP.IDHIIDONIOL);

	private readonly RepeatedField<NGNELAMHJKP> LOMMLHFDEBO = new RepeatedField<NGNELAMHJKP>();

	[DebuggerNonUserCode]
	public static MessageParser<PGBMFNDONHJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EventCharacterRerunMainReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<NGNELAMHJKP> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public PGBMFNDONHJ()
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PGBMFNDONHJ);
	}

	[DebuggerNonUserCode]
	public PGBMFNDONHJ Clone()
	{
		return new PGBMFNDONHJ(this);
	}

	[DebuggerNonUserCode]
	public PGBMFNDONHJ(PGBMFNDONHJ FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public bool Equals(PGBMFNDONHJ FAGMGGJEEDO)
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
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	public override RepeatedField<NGNELAMHJKP> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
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
	public void MergeFrom(PGBMFNDONHJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}
}
