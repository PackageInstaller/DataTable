using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class OGKCMJGPKII : global::LINLNMOMNGG<FGLNIIDDPLB>, IMessage<OGKCMJGPKII>, IMessage, IEquatable<OGKCMJGPKII>, IDeepCloneable<OGKCMJGPKII>
{
	private static readonly MessageParser<OGKCMJGPKII> MMNJJHHIGGP = new MessageParser<OGKCMJGPKII>(() => new OGKCMJGPKII());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<FGLNIIDDPLB> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, FGLNIIDDPLB.IDHIIDONIOL);

	private readonly RepeatedField<FGLNIIDDPLB> LOMMLHFDEBO = new RepeatedField<FGLNIIDDPLB>();

	[DebuggerNonUserCode]
	public static MessageParser<OGKCMJGPKII> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => MultiWaveReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<FGLNIIDDPLB> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public OGKCMJGPKII()
	{
	}

	[DebuggerNonUserCode]
	public OGKCMJGPKII Clone()
	{
		return new OGKCMJGPKII(this);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(OGKCMJGPKII FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(OGKCMJGPKII FAGMGGJEEDO)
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public OGKCMJGPKII(OGKCMJGPKII FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as OGKCMJGPKII);
	}

	public override RepeatedField<FGLNIIDDPLB> GHMPEKMPECH()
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
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}
}
