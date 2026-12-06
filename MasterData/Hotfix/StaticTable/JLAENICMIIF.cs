using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class JLAENICMIIF : global::LINLNMOMNGG<OACNAHBODIC>, IMessage<JLAENICMIIF>, IMessage, IEquatable<JLAENICMIIF>, IDeepCloneable<JLAENICMIIF>
{
	private static readonly MessageParser<JLAENICMIIF> MMNJJHHIGGP = new MessageParser<JLAENICMIIF>(() => new JLAENICMIIF());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<OACNAHBODIC> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, OACNAHBODIC.IDHIIDONIOL);

	private readonly RepeatedField<OACNAHBODIC> LOMMLHFDEBO = new RepeatedField<OACNAHBODIC>();

	[DebuggerNonUserCode]
	public static MessageParser<JLAENICMIIF> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LangPackageTableFrfrBuiltinReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<OACNAHBODIC> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public JLAENICMIIF Clone()
	{
		return new JLAENICMIIF(this);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JLAENICMIIF);
	}

	[DebuggerNonUserCode]
	public bool Equals(JLAENICMIIF FAGMGGJEEDO)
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
	public void MergeFrom(JLAENICMIIF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public JLAENICMIIF()
	{
	}

	[DebuggerNonUserCode]
	public JLAENICMIIF(JLAENICMIIF FAGMGGJEEDO)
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
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	public override RepeatedField<OACNAHBODIC> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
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
