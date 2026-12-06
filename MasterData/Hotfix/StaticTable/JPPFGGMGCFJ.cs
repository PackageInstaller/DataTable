using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class JPPFGGMGCFJ : global::LINLNMOMNGG<PABNADBNCOC>, IMessage<JPPFGGMGCFJ>, IMessage, IEquatable<JPPFGGMGCFJ>, IDeepCloneable<JPPFGGMGCFJ>
{
	private static readonly MessageParser<JPPFGGMGCFJ> MMNJJHHIGGP = new MessageParser<JPPFGGMGCFJ>(() => new JPPFGGMGCFJ());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<PABNADBNCOC> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, PABNADBNCOC.IDHIIDONIOL);

	private readonly RepeatedField<PABNADBNCOC> LOMMLHFDEBO = new RepeatedField<PABNADBNCOC>();

	[DebuggerNonUserCode]
	public static MessageParser<JPPFGGMGCFJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyCookLoveReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<PABNADBNCOC> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public JPPFGGMGCFJ()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(JPPFGGMGCFJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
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
	public JPPFGGMGCFJ(JPPFGGMGCFJ FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public bool Equals(JPPFGGMGCFJ FAGMGGJEEDO)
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

	public override RepeatedField<PABNADBNCOC> GHMPEKMPECH()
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
	public JPPFGGMGCFJ Clone()
	{
		return new JPPFGGMGCFJ(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JPPFGGMGCFJ);
	}
}
