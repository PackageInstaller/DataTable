using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class DMAFPAEEOJJ : global::LINLNMOMNGG<EMHIAIKGHCC>, IMessage<DMAFPAEEOJJ>, IMessage, IEquatable<DMAFPAEEOJJ>, IDeepCloneable<DMAFPAEEOJJ>
{
	private static readonly MessageParser<DMAFPAEEOJJ> MMNJJHHIGGP = new MessageParser<DMAFPAEEOJJ>(() => new DMAFPAEEOJJ());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<EMHIAIKGHCC> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, EMHIAIKGHCC.IDHIIDONIOL);

	private readonly RepeatedField<EMHIAIKGHCC> LOMMLHFDEBO = new RepeatedField<EMHIAIKGHCC>();

	[DebuggerNonUserCode]
	public static MessageParser<DMAFPAEEOJJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GunSuitTipsSuitReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<EMHIAIKGHCC> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DMAFPAEEOJJ);
	}

	[DebuggerNonUserCode]
	public bool Equals(DMAFPAEEOJJ FAGMGGJEEDO)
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
	public DMAFPAEEOJJ Clone()
	{
		return new DMAFPAEEOJJ(this);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	public override RepeatedField<EMHIAIKGHCC> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public DMAFPAEEOJJ(DMAFPAEEOJJ FAGMGGJEEDO)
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
	public DMAFPAEEOJJ()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(DMAFPAEEOJJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}
}
