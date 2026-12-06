using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class CGFPLMEMJMG : global::LINLNMOMNGG<BNLIPFPJANI>, IMessage<CGFPLMEMJMG>, IMessage, IEquatable<CGFPLMEMJMG>, IDeepCloneable<CGFPLMEMJMG>
{
	private static readonly MessageParser<CGFPLMEMJMG> MMNJJHHIGGP = new MessageParser<CGFPLMEMJMG>(() => new CGFPLMEMJMG());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<BNLIPFPJANI> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, BNLIPFPJANI.IDHIIDONIOL);

	private readonly RepeatedField<BNLIPFPJANI> LOMMLHFDEBO = new RepeatedField<BNLIPFPJANI>();

	[DebuggerNonUserCode]
	public static MessageParser<CGFPLMEMJMG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DzEthnicModeReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<BNLIPFPJANI> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public CGFPLMEMJMG(CGFPLMEMJMG FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public CGFPLMEMJMG()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(CGFPLMEMJMG FAGMGGJEEDO)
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

	public override RepeatedField<BNLIPFPJANI> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as CGFPLMEMJMG);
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
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CGFPLMEMJMG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public CGFPLMEMJMG Clone()
	{
		return new CGFPLMEMJMG(this);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}
}
