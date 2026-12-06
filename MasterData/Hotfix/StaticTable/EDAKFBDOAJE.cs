using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class EDAKFBDOAJE : global::LINLNMOMNGG<ANFHAPNECAO>, IMessage<EDAKFBDOAJE>, IMessage, IEquatable<EDAKFBDOAJE>, IDeepCloneable<EDAKFBDOAJE>
{
	private static readonly MessageParser<EDAKFBDOAJE> MMNJJHHIGGP = new MessageParser<EDAKFBDOAJE>(() => new EDAKFBDOAJE());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<ANFHAPNECAO> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, ANFHAPNECAO.IDHIIDONIOL);

	private readonly RepeatedField<ANFHAPNECAO> LOMMLHFDEBO = new RepeatedField<ANFHAPNECAO>();

	[DebuggerNonUserCode]
	public static MessageParser<EDAKFBDOAJE> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ChapterDifftypeReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<ANFHAPNECAO> MDOEPDEILIN => LOMMLHFDEBO;

	public override RepeatedField<ANFHAPNECAO> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public EDAKFBDOAJE()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(EDAKFBDOAJE FAGMGGJEEDO)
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
	public EDAKFBDOAJE(EDAKFBDOAJE FAGMGGJEEDO)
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
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(EDAKFBDOAJE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as EDAKFBDOAJE);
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
	public EDAKFBDOAJE Clone()
	{
		return new EDAKFBDOAJE(this);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}
}
