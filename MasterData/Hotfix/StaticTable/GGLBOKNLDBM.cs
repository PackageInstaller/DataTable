using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class GGLBOKNLDBM : global::LINLNMOMNGG<INKNCPAOFIM>, IMessage<GGLBOKNLDBM>, IMessage, IEquatable<GGLBOKNLDBM>, IDeepCloneable<GGLBOKNLDBM>
{
	private static readonly MessageParser<GGLBOKNLDBM> MMNJJHHIGGP = new MessageParser<GGLBOKNLDBM>(() => new GGLBOKNLDBM());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<INKNCPAOFIM> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, INKNCPAOFIM.IDHIIDONIOL);

	private readonly RepeatedField<INKNCPAOFIM> LOMMLHFDEBO = new RepeatedField<INKNCPAOFIM>();

	[DebuggerNonUserCode]
	public static MessageParser<GGLBOKNLDBM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ExThemeReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<INKNCPAOFIM> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public GGLBOKNLDBM()
	{
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	public override RepeatedField<INKNCPAOFIM> GHMPEKMPECH()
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
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GGLBOKNLDBM);
	}

	[DebuggerNonUserCode]
	public bool Equals(GGLBOKNLDBM FAGMGGJEEDO)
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
	public GGLBOKNLDBM(GGLBOKNLDBM FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public GGLBOKNLDBM Clone()
	{
		return new GGLBOKNLDBM(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GGLBOKNLDBM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}
}
