using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class CCDKAPFKKBO : global::LINLNMOMNGG<HBIFCDCECIO>, IMessage<CCDKAPFKKBO>, IMessage, IEquatable<CCDKAPFKKBO>, IDeepCloneable<CCDKAPFKKBO>
{
	private static readonly MessageParser<CCDKAPFKKBO> MMNJJHHIGGP = new MessageParser<CCDKAPFKKBO>(() => new CCDKAPFKKBO());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<HBIFCDCECIO> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, HBIFCDCECIO.IDHIIDONIOL);

	private readonly RepeatedField<HBIFCDCECIO> LOMMLHFDEBO = new RepeatedField<HBIFCDCECIO>();

	[DebuggerNonUserCode]
	public static MessageParser<CCDKAPFKKBO> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DormFavorReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<HBIFCDCECIO> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public CCDKAPFKKBO Clone()
	{
		return new CCDKAPFKKBO(this);
	}

	[DebuggerNonUserCode]
	public CCDKAPFKKBO()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CCDKAPFKKBO FAGMGGJEEDO)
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as CCDKAPFKKBO);
	}

	public override RepeatedField<HBIFCDCECIO> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public bool Equals(CCDKAPFKKBO FAGMGGJEEDO)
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
	public CCDKAPFKKBO(CCDKAPFKKBO FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}
}
