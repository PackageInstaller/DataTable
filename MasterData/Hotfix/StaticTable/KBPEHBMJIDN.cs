using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class KBPEHBMJIDN : global::LINLNMOMNGG<NBPIKMGAOKK>, IMessage<KBPEHBMJIDN>, IMessage, IEquatable<KBPEHBMJIDN>, IDeepCloneable<KBPEHBMJIDN>
{
	private static readonly MessageParser<KBPEHBMJIDN> MMNJJHHIGGP = new MessageParser<KBPEHBMJIDN>(() => new KBPEHBMJIDN());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<NBPIKMGAOKK> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, NBPIKMGAOKK.IDHIIDONIOL);

	private readonly RepeatedField<NBPIKMGAOKK> LOMMLHFDEBO = new RepeatedField<NBPIKMGAOKK>();

	[DebuggerNonUserCode]
	public static MessageParser<KBPEHBMJIDN> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsTutorialPptReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<NBPIKMGAOKK> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public KBPEHBMJIDN(KBPEHBMJIDN FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	public override RepeatedField<NBPIKMGAOKK> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public KBPEHBMJIDN()
	{
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KBPEHBMJIDN);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(KBPEHBMJIDN FAGMGGJEEDO)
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

	[DebuggerNonUserCode]
	public KBPEHBMJIDN Clone()
	{
		return new KBPEHBMJIDN(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(KBPEHBMJIDN FAGMGGJEEDO)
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
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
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
}
