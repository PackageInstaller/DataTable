using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class FGNBJHJHHIC : global::LINLNMOMNGG<IBMPOAHPLKA>, IMessage<FGNBJHJHHIC>, IMessage, IEquatable<FGNBJHJHHIC>, IDeepCloneable<FGNBJHJHHIC>
{
	private static readonly MessageParser<FGNBJHJHHIC> MMNJJHHIGGP = new MessageParser<FGNBJHJHHIC>(() => new FGNBJHJHHIC());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<IBMPOAHPLKA> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, IBMPOAHPLKA.IDHIIDONIOL);

	private readonly RepeatedField<IBMPOAHPLKA> LOMMLHFDEBO = new RepeatedField<IBMPOAHPLKA>();

	[DebuggerNonUserCode]
	public static MessageParser<FGNBJHJHHIC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EffectPptTabTypeReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<IBMPOAHPLKA> MDOEPDEILIN => LOMMLHFDEBO;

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

	[DebuggerNonUserCode]
	public FGNBJHJHHIC Clone()
	{
		return new FGNBJHJHHIC(this);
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FGNBJHJHHIC);
	}

	[DebuggerNonUserCode]
	public FGNBJHJHHIC(FGNBJHJHHIC FAGMGGJEEDO)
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
	public void MergeFrom(FGNBJHJHHIC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public FGNBJHJHHIC()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(FGNBJHJHHIC FAGMGGJEEDO)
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

	public override RepeatedField<IBMPOAHPLKA> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}
}
