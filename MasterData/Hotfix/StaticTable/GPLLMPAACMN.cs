using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class GPLLMPAACMN : global::LINLNMOMNGG<KOOGKOPADKA>, IMessage<GPLLMPAACMN>, IMessage, IEquatable<GPLLMPAACMN>, IDeepCloneable<GPLLMPAACMN>
{
	private static readonly MessageParser<GPLLMPAACMN> MMNJJHHIGGP = new MessageParser<GPLLMPAACMN>(() => new GPLLMPAACMN());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<KOOGKOPADKA> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, KOOGKOPADKA.IDHIIDONIOL);

	private readonly RepeatedField<KOOGKOPADKA> LOMMLHFDEBO = new RepeatedField<KOOGKOPADKA>();

	[DebuggerNonUserCode]
	public static MessageParser<GPLLMPAACMN> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => RichmanMapGridReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<KOOGKOPADKA> MDOEPDEILIN => LOMMLHFDEBO;

	public override RepeatedField<KOOGKOPADKA> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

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
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GPLLMPAACMN);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public GPLLMPAACMN()
	{
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public GPLLMPAACMN Clone()
	{
		return new GPLLMPAACMN(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GPLLMPAACMN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public GPLLMPAACMN(GPLLMPAACMN FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public bool Equals(GPLLMPAACMN FAGMGGJEEDO)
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
}
