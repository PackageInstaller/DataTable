using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class CGHKMGHKMBL : global::LINLNMOMNGG<EICFCDDKPEM>, IMessage<CGHKMGHKMBL>, IMessage, IEquatable<CGHKMGHKMBL>, IDeepCloneable<CGHKMGHKMBL>
{
	private static readonly MessageParser<CGHKMGHKMBL> MMNJJHHIGGP = new MessageParser<CGHKMGHKMBL>(() => new CGHKMGHKMBL());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<EICFCDDKPEM> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, EICFCDDKPEM.IDHIIDONIOL);

	private readonly RepeatedField<EICFCDDKPEM> LOMMLHFDEBO = new RepeatedField<EICFCDDKPEM>();

	[DebuggerNonUserCode]
	public static MessageParser<CGHKMGHKMBL> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => RougeMapNameReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<EICFCDDKPEM> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public bool Equals(CGHKMGHKMBL FAGMGGJEEDO)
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

	[DebuggerNonUserCode]
	public CGHKMGHKMBL()
	{
	}

	[DebuggerNonUserCode]
	public CGHKMGHKMBL Clone()
	{
		return new CGHKMGHKMBL(this);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	public override RepeatedField<EICFCDDKPEM> GHMPEKMPECH()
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
	public CGHKMGHKMBL(CGHKMGHKMBL FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as CGHKMGHKMBL);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CGHKMGHKMBL FAGMGGJEEDO)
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
}
