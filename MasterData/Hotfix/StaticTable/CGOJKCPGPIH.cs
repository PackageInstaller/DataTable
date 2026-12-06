using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class CGOJKCPGPIH : global::LINLNMOMNGG<OHNJNCCALDF>, IMessage<CGOJKCPGPIH>, IMessage, IEquatable<CGOJKCPGPIH>, IDeepCloneable<CGOJKCPGPIH>
{
	private static readonly MessageParser<CGOJKCPGPIH> MMNJJHHIGGP = new MessageParser<CGOJKCPGPIH>(() => new CGOJKCPGPIH());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<OHNJNCCALDF> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, OHNJNCCALDF.IDHIIDONIOL);

	private readonly RepeatedField<OHNJNCCALDF> LOMMLHFDEBO = new RepeatedField<OHNJNCCALDF>();

	[DebuggerNonUserCode]
	public static MessageParser<CGOJKCPGPIH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => PuzzleMonologueReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<OHNJNCCALDF> MDOEPDEILIN => LOMMLHFDEBO;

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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CGOJKCPGPIH FAGMGGJEEDO)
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

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as CGOJKCPGPIH);
	}

	public override RepeatedField<OHNJNCCALDF> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public bool Equals(CGOJKCPGPIH FAGMGGJEEDO)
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
	public CGOJKCPGPIH()
	{
	}

	[DebuggerNonUserCode]
	public CGOJKCPGPIH Clone()
	{
		return new CGOJKCPGPIH(this);
	}

	[DebuggerNonUserCode]
	public CGOJKCPGPIH(CGOJKCPGPIH FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}
}
