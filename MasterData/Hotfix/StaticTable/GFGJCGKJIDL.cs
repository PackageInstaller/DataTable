using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class GFGJCGKJIDL : global::LINLNMOMNGG<GGKCKLIDHPP>, IMessage<GFGJCGKJIDL>, IMessage, IEquatable<GFGJCGKJIDL>, IDeepCloneable<GFGJCGKJIDL>
{
	private static readonly MessageParser<GFGJCGKJIDL> MMNJJHHIGGP = new MessageParser<GFGJCGKJIDL>(() => new GFGJCGKJIDL());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<GGKCKLIDHPP> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, GGKCKLIDHPP.IDHIIDONIOL);

	private readonly RepeatedField<GGKCKLIDHPP> LOMMLHFDEBO = new RepeatedField<GGKCKLIDHPP>();

	[DebuggerNonUserCode]
	public static MessageParser<GFGJCGKJIDL> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => SeasonTalentNodeReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<GGKCKLIDHPP> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public GFGJCGKJIDL()
	{
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public bool Equals(GFGJCGKJIDL FAGMGGJEEDO)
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

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GFGJCGKJIDL);
	}

	[DebuggerNonUserCode]
	public GFGJCGKJIDL(GFGJCGKJIDL FAGMGGJEEDO)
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
	public GFGJCGKJIDL Clone()
	{
		return new GFGJCGKJIDL(this);
	}

	public override RepeatedField<GGKCKLIDHPP> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GFGJCGKJIDL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}
}
