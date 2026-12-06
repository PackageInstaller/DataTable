using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class MGCGGJFIMKN : global::LINLNMOMNGG<LOBGPOGEBAL>, IMessage<MGCGGJFIMKN>, IMessage, IEquatable<MGCGGJFIMKN>, IDeepCloneable<MGCGGJFIMKN>
{
	private static readonly MessageParser<MGCGGJFIMKN> MMNJJHHIGGP = new MessageParser<MGCGGJFIMKN>(() => new MGCGGJFIMKN());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<LOBGPOGEBAL> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, LOBGPOGEBAL.IDHIIDONIOL);

	private readonly RepeatedField<LOBGPOGEBAL> LOMMLHFDEBO = new RepeatedField<LOBGPOGEBAL>();

	[DebuggerNonUserCode]
	public static MessageParser<MGCGGJFIMKN> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => PotentialSetReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<LOBGPOGEBAL> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public MGCGGJFIMKN(MGCGGJFIMKN FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public MGCGGJFIMKN()
	{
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
	public MGCGGJFIMKN Clone()
	{
		return new MGCGGJFIMKN(this);
	}

	public override RepeatedField<LOBGPOGEBAL> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(MGCGGJFIMKN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MGCGGJFIMKN);
	}

	[DebuggerNonUserCode]
	public bool Equals(MGCGGJFIMKN FAGMGGJEEDO)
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
}
