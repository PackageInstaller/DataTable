using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class JOGDOJPGLJO : global::LINLNMOMNGG<LOAFHNPIJMJ>, IMessage<JOGDOJPGLJO>, IMessage, IEquatable<JOGDOJPGLJO>, IDeepCloneable<JOGDOJPGLJO>
{
	private static readonly MessageParser<JOGDOJPGLJO> MMNJJHHIGGP = new MessageParser<JOGDOJPGLJO>(() => new JOGDOJPGLJO());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<LOAFHNPIJMJ> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, LOAFHNPIJMJ.IDHIIDONIOL);

	private readonly RepeatedField<LOAFHNPIJMJ> LOMMLHFDEBO = new RepeatedField<LOAFHNPIJMJ>();

	[DebuggerNonUserCode]
	public static MessageParser<JOGDOJPGLJO> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => Avg3DPlotReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<LOAFHNPIJMJ> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	public override RepeatedField<LOAFHNPIJMJ> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public JOGDOJPGLJO(JOGDOJPGLJO FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public JOGDOJPGLJO()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(JOGDOJPGLJO FAGMGGJEEDO)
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
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JOGDOJPGLJO);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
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
	public JOGDOJPGLJO Clone()
	{
		return new JOGDOJPGLJO(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(JOGDOJPGLJO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}
}
