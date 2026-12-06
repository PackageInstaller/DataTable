using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class OIBIOKJBPOJ : global::LINLNMOMNGG<EEAPHKMHOBP>, IMessage<OIBIOKJBPOJ>, IMessage, IEquatable<OIBIOKJBPOJ>, IDeepCloneable<OIBIOKJBPOJ>
{
	private static readonly MessageParser<OIBIOKJBPOJ> MMNJJHHIGGP = new MessageParser<OIBIOKJBPOJ>(() => new OIBIOKJBPOJ());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<EEAPHKMHOBP> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, EEAPHKMHOBP.IDHIIDONIOL);

	private readonly RepeatedField<EEAPHKMHOBP> LOMMLHFDEBO = new RepeatedField<EEAPHKMHOBP>();

	[DebuggerNonUserCode]
	public static MessageParser<OIBIOKJBPOJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LangPackageTableThthBuiltinReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<EEAPHKMHOBP> MDOEPDEILIN => LOMMLHFDEBO;

	public override RepeatedField<EEAPHKMHOBP> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public OIBIOKJBPOJ(OIBIOKJBPOJ FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public OIBIOKJBPOJ()
	{
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as OIBIOKJBPOJ);
	}

	[DebuggerNonUserCode]
	public bool Equals(OIBIOKJBPOJ FAGMGGJEEDO)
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
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public OIBIOKJBPOJ Clone()
	{
		return new OIBIOKJBPOJ(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(OIBIOKJBPOJ FAGMGGJEEDO)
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
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}
}
