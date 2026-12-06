using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class EIEHDOEFCEM : global::LINLNMOMNGG<GKCBAPJODHF>, IMessage<EIEHDOEFCEM>, IMessage, IEquatable<EIEHDOEFCEM>, IDeepCloneable<EIEHDOEFCEM>
{
	private static readonly MessageParser<EIEHDOEFCEM> MMNJJHHIGGP = new MessageParser<EIEHDOEFCEM>(() => new EIEHDOEFCEM());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<GKCBAPJODHF> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, GKCBAPJODHF.IDHIIDONIOL);

	private readonly RepeatedField<GKCBAPJODHF> LOMMLHFDEBO = new RepeatedField<GKCBAPJODHF>();

	[DebuggerNonUserCode]
	public static MessageParser<EIEHDOEFCEM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyNormalNodeReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<GKCBAPJODHF> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public EIEHDOEFCEM(EIEHDOEFCEM FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public EIEHDOEFCEM()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(EIEHDOEFCEM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public EIEHDOEFCEM Clone()
	{
		return new EIEHDOEFCEM(this);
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as EIEHDOEFCEM);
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
	public bool Equals(EIEHDOEFCEM FAGMGGJEEDO)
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

	public override RepeatedField<GKCBAPJODHF> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}
}
