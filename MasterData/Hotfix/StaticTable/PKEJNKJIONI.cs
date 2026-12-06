using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class PKEJNKJIONI : global::LINLNMOMNGG<ECPDFEMJJJH>, IMessage<PKEJNKJIONI>, IMessage, IEquatable<PKEJNKJIONI>, IDeepCloneable<PKEJNKJIONI>
{
	private static readonly MessageParser<PKEJNKJIONI> MMNJJHHIGGP = new MessageParser<PKEJNKJIONI>(() => new PKEJNKJIONI());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<ECPDFEMJJJH> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, ECPDFEMJJJH.IDHIIDONIOL);

	private readonly RepeatedField<ECPDFEMJJJH> LOMMLHFDEBO = new RepeatedField<ECPDFEMJJJH>();

	[DebuggerNonUserCode]
	public static MessageParser<PKEJNKJIONI> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => MotorcycleGunReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<ECPDFEMJJJH> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public PKEJNKJIONI()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(PKEJNKJIONI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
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

	public override RepeatedField<ECPDFEMJJJH> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public PKEJNKJIONI(PKEJNKJIONI FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PKEJNKJIONI);
	}

	[DebuggerNonUserCode]
	public PKEJNKJIONI Clone()
	{
		return new PKEJNKJIONI(this);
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
	public bool Equals(PKEJNKJIONI FAGMGGJEEDO)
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
}
