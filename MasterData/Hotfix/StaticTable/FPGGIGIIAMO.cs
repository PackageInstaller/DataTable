using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class FPGGIGIIAMO : global::LINLNMOMNGG<PGAGJIHHGCM>, IMessage<FPGGIGIIAMO>, IMessage, IEquatable<FPGGIGIIAMO>, IDeepCloneable<FPGGIGIIAMO>
{
	private static readonly MessageParser<FPGGIGIIAMO> MMNJJHHIGGP = new MessageParser<FPGGIGIIAMO>(() => new FPGGIGIIAMO());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<PGAGJIHHGCM> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, PGAGJIHHGCM.IDHIIDONIOL);

	private readonly RepeatedField<PGAGJIHHGCM> LOMMLHFDEBO = new RepeatedField<PGAGJIHHGCM>();

	[DebuggerNonUserCode]
	public static MessageParser<FPGGIGIIAMO> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ChapterHeroModeReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<PGAGJIHHGCM> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public FPGGIGIIAMO()
	{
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
	public FPGGIGIIAMO Clone()
	{
		return new FPGGIGIIAMO(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FPGGIGIIAMO);
	}

	[DebuggerNonUserCode]
	public bool Equals(FPGGIGIIAMO FAGMGGJEEDO)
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

	public override RepeatedField<PGAGJIHHGCM> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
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
	public void MergeFrom(FPGGIGIIAMO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public FPGGIGIIAMO(FPGGIGIIAMO FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}
}
