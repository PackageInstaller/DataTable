using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class IAAJIOMOFOC : global::LINLNMOMNGG<PPGOHCILCML>, IMessage<IAAJIOMOFOC>, IMessage, IEquatable<IAAJIOMOFOC>, IDeepCloneable<IAAJIOMOFOC>
{
	private static readonly MessageParser<IAAJIOMOFOC> MMNJJHHIGGP = new MessageParser<IAAJIOMOFOC>(() => new IAAJIOMOFOC());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<PPGOHCILCML> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, PPGOHCILCML.IDHIIDONIOL);

	private readonly RepeatedField<PPGOHCILCML> LOMMLHFDEBO = new RepeatedField<PPGOHCILCML>();

	[DebuggerNonUserCode]
	public static MessageParser<IAAJIOMOFOC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsWeaponStarReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<PPGOHCILCML> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public IAAJIOMOFOC(IAAJIOMOFOC FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public bool Equals(IAAJIOMOFOC FAGMGGJEEDO)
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

	public override RepeatedField<PPGOHCILCML> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as IAAJIOMOFOC);
	}

	[DebuggerNonUserCode]
	public IAAJIOMOFOC Clone()
	{
		return new IAAJIOMOFOC(this);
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
	public IAAJIOMOFOC()
	{
	}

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
	public void MergeFrom(IAAJIOMOFOC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}
}
