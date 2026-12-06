using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class NCJHNBEGFDI : global::LINLNMOMNGG<DFBAMJNIJOK>, IMessage<NCJHNBEGFDI>, IMessage, IEquatable<NCJHNBEGFDI>, IDeepCloneable<NCJHNBEGFDI>
{
	private static readonly MessageParser<NCJHNBEGFDI> MMNJJHHIGGP = new MessageParser<NCJHNBEGFDI>(() => new NCJHNBEGFDI());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<DFBAMJNIJOK> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, DFBAMJNIJOK.IDHIIDONIOL);

	private readonly RepeatedField<DFBAMJNIJOK> LOMMLHFDEBO = new RepeatedField<DFBAMJNIJOK>();

	[DebuggerNonUserCode]
	public static MessageParser<NCJHNBEGFDI> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LoadingTipsReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<DFBAMJNIJOK> MDOEPDEILIN => LOMMLHFDEBO;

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
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NCJHNBEGFDI);
	}

	[DebuggerNonUserCode]
	public NCJHNBEGFDI()
	{
	}

	[DebuggerNonUserCode]
	public NCJHNBEGFDI Clone()
	{
		return new NCJHNBEGFDI(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(NCJHNBEGFDI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public NCJHNBEGFDI(NCJHNBEGFDI FAGMGGJEEDO)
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
	public bool Equals(NCJHNBEGFDI FAGMGGJEEDO)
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

	public override RepeatedField<DFBAMJNIJOK> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}
}
