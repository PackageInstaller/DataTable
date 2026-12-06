using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class AFMCJEODOKG : global::LINLNMOMNGG<EIGBJPFBEHD>, IMessage<AFMCJEODOKG>, IMessage, IEquatable<AFMCJEODOKG>, IDeepCloneable<AFMCJEODOKG>
{
	private static readonly MessageParser<AFMCJEODOKG> MMNJJHHIGGP = new MessageParser<AFMCJEODOKG>(() => new AFMCJEODOKG());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<EIGBJPFBEHD> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, EIGBJPFBEHD.IDHIIDONIOL);

	private readonly RepeatedField<EIGBJPFBEHD> LOMMLHFDEBO = new RepeatedField<EIGBJPFBEHD>();

	[DebuggerNonUserCode]
	public static MessageParser<AFMCJEODOKG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => Rouge2NodeRandomReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<EIGBJPFBEHD> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public void MergeFrom(AFMCJEODOKG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as AFMCJEODOKG);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public AFMCJEODOKG()
	{
	}

	[DebuggerNonUserCode]
	public AFMCJEODOKG(AFMCJEODOKG FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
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
	public AFMCJEODOKG Clone()
	{
		return new AFMCJEODOKG(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(AFMCJEODOKG FAGMGGJEEDO)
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

	public override RepeatedField<EIGBJPFBEHD> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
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
}
