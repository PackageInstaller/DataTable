using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class JHENBOAPOFJ : global::LINLNMOMNGG<JKMKOLJIIGG>, IMessage<JHENBOAPOFJ>, IMessage, IEquatable<JHENBOAPOFJ>, IDeepCloneable<JHENBOAPOFJ>
{
	private static readonly MessageParser<JHENBOAPOFJ> MMNJJHHIGGP = new MessageParser<JHENBOAPOFJ>(() => new JHENBOAPOFJ());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<JKMKOLJIIGG> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, JKMKOLJIIGG.IDHIIDONIOL);

	private readonly RepeatedField<JKMKOLJIIGG> LOMMLHFDEBO = new RepeatedField<JKMKOLJIIGG>();

	[DebuggerNonUserCode]
	public static MessageParser<JHENBOAPOFJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsAvgPlotReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<JKMKOLJIIGG> MDOEPDEILIN => LOMMLHFDEBO;

	public override RepeatedField<JKMKOLJIIGG> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JHENBOAPOFJ);
	}

	[DebuggerNonUserCode]
	public JHENBOAPOFJ()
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
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(JHENBOAPOFJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public JHENBOAPOFJ(JHENBOAPOFJ FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public bool Equals(JHENBOAPOFJ FAGMGGJEEDO)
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
	public JHENBOAPOFJ Clone()
	{
		return new JHENBOAPOFJ(this);
	}
}
