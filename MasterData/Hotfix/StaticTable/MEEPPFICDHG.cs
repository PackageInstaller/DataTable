using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class MEEPPFICDHG : global::LINLNMOMNGG<MAALHDENBAG>, IMessage<MEEPPFICDHG>, IMessage, IEquatable<MEEPPFICDHG>, IDeepCloneable<MEEPPFICDHG>
{
	private static readonly MessageParser<MEEPPFICDHG> MMNJJHHIGGP = new MessageParser<MEEPPFICDHG>(() => new MEEPPFICDHG());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<MAALHDENBAG> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, MAALHDENBAG.IDHIIDONIOL);

	private readonly RepeatedField<MAALHDENBAG> LOMMLHFDEBO = new RepeatedField<MAALHDENBAG>();

	[DebuggerNonUserCode]
	public static MessageParser<MEEPPFICDHG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => AmoActivityMainclass3DReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<MAALHDENBAG> MDOEPDEILIN => LOMMLHFDEBO;

	public override RepeatedField<MAALHDENBAG> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public MEEPPFICDHG(MEEPPFICDHG FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(MEEPPFICDHG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public MEEPPFICDHG Clone()
	{
		return new MEEPPFICDHG(this);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MEEPPFICDHG);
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
	public MEEPPFICDHG()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(MEEPPFICDHG FAGMGGJEEDO)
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
}
