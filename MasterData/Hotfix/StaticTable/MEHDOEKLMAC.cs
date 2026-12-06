using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class MEHDOEKLMAC : global::LINLNMOMNGG<FFMAIBBAIHH>, IMessage<MEHDOEKLMAC>, IMessage, IEquatable<MEHDOEKLMAC>, IDeepCloneable<MEHDOEKLMAC>
{
	private static readonly MessageParser<MEHDOEKLMAC> MMNJJHHIGGP = new MessageParser<MEHDOEKLMAC>(() => new MEHDOEKLMAC());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<FFMAIBBAIHH> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, FFMAIBBAIHH.IDHIIDONIOL);

	private readonly RepeatedField<FFMAIBBAIHH> LOMMLHFDEBO = new RepeatedField<FFMAIBBAIHH>();

	[DebuggerNonUserCode]
	public static MessageParser<MEHDOEKLMAC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EventWorldbossGunBuffReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<FFMAIBBAIHH> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MEHDOEKLMAC);
	}

	[DebuggerNonUserCode]
	public MEHDOEKLMAC Clone()
	{
		return new MEHDOEKLMAC(this);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	public override RepeatedField<FFMAIBBAIHH> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public MEHDOEKLMAC(MEHDOEKLMAC FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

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
	public MEHDOEKLMAC()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(MEHDOEKLMAC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(MEHDOEKLMAC FAGMGGJEEDO)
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
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}
}
