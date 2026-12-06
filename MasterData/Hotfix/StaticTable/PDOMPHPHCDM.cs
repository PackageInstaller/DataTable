using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class PDOMPHPHCDM : global::LINLNMOMNGG<CMPEJBMILLI>, IMessage<PDOMPHPHCDM>, IMessage, IEquatable<PDOMPHPHCDM>, IDeepCloneable<PDOMPHPHCDM>
{
	private static readonly MessageParser<PDOMPHPHCDM> MMNJJHHIGGP = new MessageParser<PDOMPHPHCDM>(() => new PDOMPHPHCDM());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<CMPEJBMILLI> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, CMPEJBMILLI.IDHIIDONIOL);

	private readonly RepeatedField<CMPEJBMILLI> LOMMLHFDEBO = new RepeatedField<CMPEJBMILLI>();

	[DebuggerNonUserCode]
	public static MessageParser<PDOMPHPHCDM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsInterMainReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<CMPEJBMILLI> MDOEPDEILIN => LOMMLHFDEBO;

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
	public PDOMPHPHCDM()
	{
	}

	[DebuggerNonUserCode]
	public PDOMPHPHCDM(PDOMPHPHCDM FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	public override RepeatedField<CMPEJBMILLI> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PDOMPHPHCDM);
	}

	[DebuggerNonUserCode]
	public bool Equals(PDOMPHPHCDM FAGMGGJEEDO)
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
	public void MergeFrom(PDOMPHPHCDM FAGMGGJEEDO)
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
	public PDOMPHPHCDM Clone()
	{
		return new PDOMPHPHCDM(this);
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
}
