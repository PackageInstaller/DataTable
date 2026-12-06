using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class HGJONHDBNBB : global::LINLNMOMNGG<IMMPBCOKKJP>, IMessage<HGJONHDBNBB>, IMessage, IEquatable<HGJONHDBNBB>, IDeepCloneable<HGJONHDBNBB>
{
	private static readonly MessageParser<HGJONHDBNBB> MMNJJHHIGGP = new MessageParser<HGJONHDBNBB>(() => new HGJONHDBNBB());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<IMMPBCOKKJP> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, IMMPBCOKKJP.IDHIIDONIOL);

	private readonly RepeatedField<IMMPBCOKKJP> LOMMLHFDEBO = new RepeatedField<IMMPBCOKKJP>();

	[DebuggerNonUserCode]
	public static MessageParser<HGJONHDBNBB> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => Rouge2GunReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<IMMPBCOKKJP> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public HGJONHDBNBB(HGJONHDBNBB FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public bool Equals(HGJONHDBNBB FAGMGGJEEDO)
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

	public override RepeatedField<IMMPBCOKKJP> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HGJONHDBNBB);
	}

	[DebuggerNonUserCode]
	public HGJONHDBNBB Clone()
	{
		return new HGJONHDBNBB(this);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(HGJONHDBNBB FAGMGGJEEDO)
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
	public HGJONHDBNBB()
	{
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
}
