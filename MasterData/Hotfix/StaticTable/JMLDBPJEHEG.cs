using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class JMLDBPJEHEG : global::LINLNMOMNGG<JEBNLEKBNIM>, IMessage<JMLDBPJEHEG>, IMessage, IEquatable<JMLDBPJEHEG>, IDeepCloneable<JMLDBPJEHEG>
{
	private static readonly MessageParser<JMLDBPJEHEG> MMNJJHHIGGP = new MessageParser<JMLDBPJEHEG>(() => new JMLDBPJEHEG());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<JEBNLEKBNIM> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, JEBNLEKBNIM.IDHIIDONIOL);

	private readonly RepeatedField<JEBNLEKBNIM> LOMMLHFDEBO = new RepeatedField<JEBNLEKBNIM>();

	[DebuggerNonUserCode]
	public static MessageParser<JMLDBPJEHEG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => BackBpGoReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<JEBNLEKBNIM> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public JMLDBPJEHEG()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(JMLDBPJEHEG FAGMGGJEEDO)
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

	public override RepeatedField<JEBNLEKBNIM> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JMLDBPJEHEG);
	}

	[DebuggerNonUserCode]
	public JMLDBPJEHEG(JMLDBPJEHEG FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public bool Equals(JMLDBPJEHEG FAGMGGJEEDO)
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
	public JMLDBPJEHEG Clone()
	{
		return new JMLDBPJEHEG(this);
	}
}
