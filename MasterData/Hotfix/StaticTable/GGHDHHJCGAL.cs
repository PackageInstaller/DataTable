using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class GGHDHHJCGAL : global::LINLNMOMNGG<FOPONLHJAOC>, IMessage<GGHDHHJCGAL>, IMessage, IEquatable<GGHDHHJCGAL>, IDeepCloneable<GGHDHHJCGAL>
{
	private static readonly MessageParser<GGHDHHJCGAL> MMNJJHHIGGP = new MessageParser<GGHDHHJCGAL>(() => new GGHDHHJCGAL());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<FOPONLHJAOC> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, FOPONLHJAOC.IDHIIDONIOL);

	private readonly RepeatedField<FOPONLHJAOC> LOMMLHFDEBO = new RepeatedField<FOPONLHJAOC>();

	[DebuggerNonUserCode]
	public static MessageParser<GGHDHHJCGAL> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => StageDisplacementReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<FOPONLHJAOC> MDOEPDEILIN => LOMMLHFDEBO;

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

	public override RepeatedField<FOPONLHJAOC> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public GGHDHHJCGAL(GGHDHHJCGAL FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GGHDHHJCGAL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public GGHDHHJCGAL Clone()
	{
		return new GGHDHHJCGAL(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(GGHDHHJCGAL FAGMGGJEEDO)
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
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public GGHDHHJCGAL()
	{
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
		return Equals(FAGMGGJEEDO as GGHDHHJCGAL);
	}
}
