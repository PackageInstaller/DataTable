using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class HKNJIHHPAHG : global::LINLNMOMNGG<LLCNGNOEMOF>, IMessage<HKNJIHHPAHG>, IMessage, IEquatable<HKNJIHHPAHG>, IDeepCloneable<HKNJIHHPAHG>
{
	private static readonly MessageParser<HKNJIHHPAHG> MMNJJHHIGGP = new MessageParser<HKNJIHHPAHG>(() => new HKNJIHHPAHG());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<LLCNGNOEMOF> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, LLCNGNOEMOF.IDHIIDONIOL);

	private readonly RepeatedField<LLCNGNOEMOF> LOMMLHFDEBO = new RepeatedField<LLCNGNOEMOF>();

	[DebuggerNonUserCode]
	public static MessageParser<HKNJIHHPAHG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => Slg2DzBuffConvertReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<LLCNGNOEMOF> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public bool Equals(HKNJIHHPAHG FAGMGGJEEDO)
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
	public void MergeFrom(HKNJIHHPAHG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	public override RepeatedField<LLCNGNOEMOF> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public HKNJIHHPAHG Clone()
	{
		return new HKNJIHHPAHG(this);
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
		return Equals(FAGMGGJEEDO as HKNJIHHPAHG);
	}

	[DebuggerNonUserCode]
	public HKNJIHHPAHG()
	{
	}

	[DebuggerNonUserCode]
	public HKNJIHHPAHG(HKNJIHHPAHG FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}
}
