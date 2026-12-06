using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class GMKAGKBBPII : global::LINLNMOMNGG<KBAHJBOMBKH>, IMessage<GMKAGKBBPII>, IMessage, IEquatable<GMKAGKBBPII>, IDeepCloneable<GMKAGKBBPII>
{
	private static readonly MessageParser<GMKAGKBBPII> MMNJJHHIGGP = new MessageParser<GMKAGKBBPII>(() => new GMKAGKBBPII());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<KBAHJBOMBKH> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, KBAHJBOMBKH.IDHIIDONIOL);

	private readonly RepeatedField<KBAHJBOMBKH> LOMMLHFDEBO = new RepeatedField<KBAHJBOMBKH>();

	[DebuggerNonUserCode]
	public static MessageParser<GMKAGKBBPII> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => AdjutantConversationReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<KBAHJBOMBKH> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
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
	public GMKAGKBBPII(GMKAGKBBPII FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GMKAGKBBPII FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	public override RepeatedField<KBAHJBOMBKH> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public GMKAGKBBPII Clone()
	{
		return new GMKAGKBBPII(this);
	}

	[DebuggerNonUserCode]
	public GMKAGKBBPII()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(GMKAGKBBPII FAGMGGJEEDO)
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
		return Equals(FAGMGGJEEDO as GMKAGKBBPII);
	}
}
