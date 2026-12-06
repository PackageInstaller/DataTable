using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class NFLAOPDGOIK : global::LINLNMOMNGG<JCJHBMKBKMJ>, IMessage<NFLAOPDGOIK>, IMessage, IEquatable<NFLAOPDGOIK>, IDeepCloneable<NFLAOPDGOIK>
{
	private static readonly MessageParser<NFLAOPDGOIK> MMNJJHHIGGP = new MessageParser<NFLAOPDGOIK>(() => new NFLAOPDGOIK());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<JCJHBMKBKMJ> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, JCJHBMKBKMJ.IDHIIDONIOL);

	private readonly RepeatedField<JCJHBMKBKMJ> LOMMLHFDEBO = new RepeatedField<JCJHBMKBKMJ>();

	[DebuggerNonUserCode]
	public static MessageParser<NFLAOPDGOIK> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => Rouge2PreciousTagReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<JCJHBMKBKMJ> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NFLAOPDGOIK);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public NFLAOPDGOIK(NFLAOPDGOIK FAGMGGJEEDO)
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
	public NFLAOPDGOIK()
	{
	}

	[DebuggerNonUserCode]
	public NFLAOPDGOIK Clone()
	{
		return new NFLAOPDGOIK(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(NFLAOPDGOIK FAGMGGJEEDO)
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
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(NFLAOPDGOIK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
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

	public override RepeatedField<JCJHBMKBKMJ> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}
}
