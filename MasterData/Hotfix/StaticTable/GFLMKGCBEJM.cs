using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class GFLMKGCBEJM : global::LINLNMOMNGG<HFCJNCDDKKN>, IMessage<GFLMKGCBEJM>, IMessage, IEquatable<GFLMKGCBEJM>, IDeepCloneable<GFLMKGCBEJM>
{
	private static readonly MessageParser<GFLMKGCBEJM> MMNJJHHIGGP = new MessageParser<GFLMKGCBEJM>(() => new GFLMKGCBEJM());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<HFCJNCDDKKN> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, HFCJNCDDKKN.IDHIIDONIOL);

	private readonly RepeatedField<HFCJNCDDKKN> LOMMLHFDEBO = new RepeatedField<HFCJNCDDKKN>();

	[DebuggerNonUserCode]
	public static MessageParser<GFLMKGCBEJM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LangPackageTableCnReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<HFCJNCDDKKN> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	public override RepeatedField<HFCJNCDDKKN> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public GFLMKGCBEJM Clone()
	{
		return new GFLMKGCBEJM(this);
	}

	[DebuggerNonUserCode]
	public GFLMKGCBEJM()
	{
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GFLMKGCBEJM FAGMGGJEEDO)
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
	public GFLMKGCBEJM(GFLMKGCBEJM FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public bool Equals(GFLMKGCBEJM FAGMGGJEEDO)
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GFLMKGCBEJM);
	}
}
