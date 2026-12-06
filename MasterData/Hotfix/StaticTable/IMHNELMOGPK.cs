using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class IMHNELMOGPK : global::LINLNMOMNGG<NCGHANHNNMI>, IMessage<IMHNELMOGPK>, IMessage, IEquatable<IMHNELMOGPK>, IDeepCloneable<IMHNELMOGPK>
{
	private static readonly MessageParser<IMHNELMOGPK> MMNJJHHIGGP = new MessageParser<IMHNELMOGPK>(() => new IMHNELMOGPK());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<NCGHANHNNMI> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, NCGHANHNNMI.IDHIIDONIOL);

	private readonly RepeatedField<NCGHANHNNMI> LOMMLHFDEBO = new RepeatedField<NCGHANHNNMI>();

	[DebuggerNonUserCode]
	public static MessageParser<IMHNELMOGPK> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkovSummonConfigReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<NCGHANHNNMI> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public IMHNELMOGPK Clone()
	{
		return new IMHNELMOGPK(this);
	}

	[DebuggerNonUserCode]
	public IMHNELMOGPK()
	{
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	public override RepeatedField<NCGHANHNNMI> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(IMHNELMOGPK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as IMHNELMOGPK);
	}

	[DebuggerNonUserCode]
	public IMHNELMOGPK(IMHNELMOGPK FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public bool Equals(IMHNELMOGPK FAGMGGJEEDO)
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
}
