using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class EJDABKOJJIL : global::LINLNMOMNGG<MBLBNOEKLJI>, IMessage<EJDABKOJJIL>, IMessage, IEquatable<EJDABKOJJIL>, IDeepCloneable<EJDABKOJJIL>
{
	private static readonly MessageParser<EJDABKOJJIL> MMNJJHHIGGP = new MessageParser<EJDABKOJJIL>(() => new EJDABKOJJIL());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<MBLBNOEKLJI> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, MBLBNOEKLJI.IDHIIDONIOL);

	private readonly RepeatedField<MBLBNOEKLJI> LOMMLHFDEBO = new RepeatedField<MBLBNOEKLJI>();

	[DebuggerNonUserCode]
	public static MessageParser<EJDABKOJJIL> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkzoneSentinelInfluenceReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<MBLBNOEKLJI> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as EJDABKOJJIL);
	}

	[DebuggerNonUserCode]
	public EJDABKOJJIL(EJDABKOJJIL FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	public override RepeatedField<MBLBNOEKLJI> GHMPEKMPECH()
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
	public EJDABKOJJIL()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(EJDABKOJJIL FAGMGGJEEDO)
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
	public void MergeFrom(EJDABKOJJIL FAGMGGJEEDO)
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
	public EJDABKOJJIL Clone()
	{
		return new EJDABKOJJIL(this);
	}
}
