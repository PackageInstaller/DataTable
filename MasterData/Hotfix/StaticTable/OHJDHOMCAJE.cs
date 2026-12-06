using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class OHJDHOMCAJE : global::LINLNMOMNGG<DLGFIMBMOHD>, IMessage<OHJDHOMCAJE>, IMessage, IEquatable<OHJDHOMCAJE>, IDeepCloneable<OHJDHOMCAJE>
{
	private static readonly MessageParser<OHJDHOMCAJE> MMNJJHHIGGP = new MessageParser<OHJDHOMCAJE>(() => new OHJDHOMCAJE());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<DLGFIMBMOHD> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, DLGFIMBMOHD.IDHIIDONIOL);

	private readonly RepeatedField<DLGFIMBMOHD> LOMMLHFDEBO = new RepeatedField<DLGFIMBMOHD>();

	[DebuggerNonUserCode]
	public static MessageParser<OHJDHOMCAJE> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => PlayerCardThemeColorReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<DLGFIMBMOHD> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public OHJDHOMCAJE()
	{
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
	public OHJDHOMCAJE Clone()
	{
		return new OHJDHOMCAJE(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(OHJDHOMCAJE FAGMGGJEEDO)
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

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	public override RepeatedField<DLGFIMBMOHD> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public bool Equals(OHJDHOMCAJE FAGMGGJEEDO)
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
		return Equals(FAGMGGJEEDO as OHJDHOMCAJE);
	}

	[DebuggerNonUserCode]
	public OHJDHOMCAJE(OHJDHOMCAJE FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}
}
