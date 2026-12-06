using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class FOCGKJGIHJG : global::LINLNMOMNGG<HOAIHBIJPAF>, IMessage<FOCGKJGIHJG>, IMessage, IEquatable<FOCGKJGIHJG>, IDeepCloneable<FOCGKJGIHJG>
{
	private static readonly MessageParser<FOCGKJGIHJG> MMNJJHHIGGP = new MessageParser<FOCGKJGIHJG>(() => new FOCGKJGIHJG());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<HOAIHBIJPAF> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, HOAIHBIJPAF.IDHIIDONIOL);

	private readonly RepeatedField<HOAIHBIJPAF> LOMMLHFDEBO = new RepeatedField<HOAIHBIJPAF>();

	[DebuggerNonUserCode]
	public static MessageParser<FOCGKJGIHJG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LangPackageTablePtptReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<HOAIHBIJPAF> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public bool Equals(FOCGKJGIHJG FAGMGGJEEDO)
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
		return Equals(FAGMGGJEEDO as FOCGKJGIHJG);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public FOCGKJGIHJG()
	{
	}

	public override RepeatedField<HOAIHBIJPAF> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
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
	public FOCGKJGIHJG Clone()
	{
		return new FOCGKJGIHJG(this);
	}

	[DebuggerNonUserCode]
	public FOCGKJGIHJG(FOCGKJGIHJG FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(FOCGKJGIHJG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}
}
