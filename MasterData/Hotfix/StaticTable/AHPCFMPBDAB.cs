using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class AHPCFMPBDAB : global::LINLNMOMNGG<AEOHJKHDFFI>, IMessage<AHPCFMPBDAB>, IMessage, IEquatable<AHPCFMPBDAB>, IDeepCloneable<AHPCFMPBDAB>
{
	private static readonly MessageParser<AHPCFMPBDAB> MMNJJHHIGGP = new MessageParser<AHPCFMPBDAB>(() => new AHPCFMPBDAB());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<AEOHJKHDFFI> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, AEOHJKHDFFI.IDHIIDONIOL);

	private readonly RepeatedField<AEOHJKHDFFI> LOMMLHFDEBO = new RepeatedField<AEOHJKHDFFI>();

	[DebuggerNonUserCode]
	public static MessageParser<AHPCFMPBDAB> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ModFixReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<AEOHJKHDFFI> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as AHPCFMPBDAB);
	}

	public override RepeatedField<AEOHJKHDFFI> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public AHPCFMPBDAB Clone()
	{
		return new AHPCFMPBDAB(this);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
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
	public bool Equals(AHPCFMPBDAB FAGMGGJEEDO)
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
	public AHPCFMPBDAB()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(AHPCFMPBDAB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public AHPCFMPBDAB(AHPCFMPBDAB FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}
}
