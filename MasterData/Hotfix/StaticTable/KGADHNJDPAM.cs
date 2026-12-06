using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class KGADHNJDPAM : global::LINLNMOMNGG<INANBOKMMBD>, IMessage<KGADHNJDPAM>, IMessage, IEquatable<KGADHNJDPAM>, IDeepCloneable<KGADHNJDPAM>
{
	private static readonly MessageParser<KGADHNJDPAM> MMNJJHHIGGP = new MessageParser<KGADHNJDPAM>(() => new KGADHNJDPAM());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<INANBOKMMBD> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, INANBOKMMBD.IDHIIDONIOL);

	private readonly RepeatedField<INANBOKMMBD> LOMMLHFDEBO = new RepeatedField<INANBOKMMBD>();

	[DebuggerNonUserCode]
	public static MessageParser<KGADHNJDPAM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GunGradeReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<INANBOKMMBD> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(KGADHNJDPAM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KGADHNJDPAM);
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
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public KGADHNJDPAM()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(KGADHNJDPAM FAGMGGJEEDO)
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

	public override RepeatedField<INANBOKMMBD> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public KGADHNJDPAM Clone()
	{
		return new KGADHNJDPAM(this);
	}

	[DebuggerNonUserCode]
	public KGADHNJDPAM(KGADHNJDPAM FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}
}
