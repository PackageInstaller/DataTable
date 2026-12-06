using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class KODEPJCAKBL : global::LINLNMOMNGG<KFBBEBCBADB>, IMessage<KODEPJCAKBL>, IMessage, IEquatable<KODEPJCAKBL>, IDeepCloneable<KODEPJCAKBL>
{
	private static readonly MessageParser<KODEPJCAKBL> MMNJJHHIGGP = new MessageParser<KODEPJCAKBL>(() => new KODEPJCAKBL());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<KFBBEBCBADB> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, KFBBEBCBADB.IDHIIDONIOL);

	private readonly RepeatedField<KFBBEBCBADB> LOMMLHFDEBO = new RepeatedField<KFBBEBCBADB>();

	[DebuggerNonUserCode]
	public static MessageParser<KODEPJCAKBL> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsDropItemReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<KFBBEBCBADB> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(KODEPJCAKBL FAGMGGJEEDO)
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

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public KODEPJCAKBL Clone()
	{
		return new KODEPJCAKBL(this);
	}

	[DebuggerNonUserCode]
	public KODEPJCAKBL()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(KODEPJCAKBL FAGMGGJEEDO)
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KODEPJCAKBL);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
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
	public KODEPJCAKBL(KODEPJCAKBL FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	public override RepeatedField<KFBBEBCBADB> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}
}
