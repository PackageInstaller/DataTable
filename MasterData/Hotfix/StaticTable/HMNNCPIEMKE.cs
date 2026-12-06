using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class HMNNCPIEMKE : global::LINLNMOMNGG<HEKPIABDNDH>, IMessage<HMNNCPIEMKE>, IMessage, IEquatable<HMNNCPIEMKE>, IDeepCloneable<HMNNCPIEMKE>
{
	private static readonly MessageParser<HMNNCPIEMKE> MMNJJHHIGGP = new MessageParser<HMNNCPIEMKE>(() => new HMNNCPIEMKE());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<HEKPIABDNDH> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, HEKPIABDNDH.IDHIIDONIOL);

	private readonly RepeatedField<HEKPIABDNDH> LOMMLHFDEBO = new RepeatedField<HEKPIABDNDH>();

	[DebuggerNonUserCode]
	public static MessageParser<HMNNCPIEMKE> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GeopoliticalCardTaskReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<HEKPIABDNDH> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public HMNNCPIEMKE Clone()
	{
		return new HMNNCPIEMKE(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(HMNNCPIEMKE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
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

	public override RepeatedField<HEKPIABDNDH> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public HMNNCPIEMKE(HMNNCPIEMKE FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public HMNNCPIEMKE()
	{
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HMNNCPIEMKE);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public bool Equals(HMNNCPIEMKE FAGMGGJEEDO)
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
}
