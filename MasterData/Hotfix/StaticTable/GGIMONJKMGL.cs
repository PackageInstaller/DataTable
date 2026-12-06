using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class GGIMONJKMGL : global::LINLNMOMNGG<IFLKMHAFDKA>, IMessage<GGIMONJKMGL>, IMessage, IEquatable<GGIMONJKMGL>, IDeepCloneable<GGIMONJKMGL>
{
	private static readonly MessageParser<GGIMONJKMGL> MMNJJHHIGGP = new MessageParser<GGIMONJKMGL>(() => new GGIMONJKMGL());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<IFLKMHAFDKA> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, IFLKMHAFDKA.IDHIIDONIOL);

	private readonly RepeatedField<IFLKMHAFDKA> LOMMLHFDEBO = new RepeatedField<IFLKMHAFDKA>();

	[DebuggerNonUserCode]
	public static MessageParser<GGIMONJKMGL> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => TerrainConfigReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<IFLKMHAFDKA> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public void MergeFrom(GGIMONJKMGL FAGMGGJEEDO)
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

	public override RepeatedField<IFLKMHAFDKA> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public GGIMONJKMGL()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(GGIMONJKMGL FAGMGGJEEDO)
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
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public GGIMONJKMGL(GGIMONJKMGL FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GGIMONJKMGL);
	}

	[DebuggerNonUserCode]
	public GGIMONJKMGL Clone()
	{
		return new GGIMONJKMGL(this);
	}
}
