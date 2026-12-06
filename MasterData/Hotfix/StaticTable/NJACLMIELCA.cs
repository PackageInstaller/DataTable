using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class NJACLMIELCA : global::LINLNMOMNGG<KODKOLEOMML>, IMessage<NJACLMIELCA>, IMessage, IEquatable<NJACLMIELCA>, IDeepCloneable<NJACLMIELCA>
{
	private static readonly MessageParser<NJACLMIELCA> MMNJJHHIGGP = new MessageParser<NJACLMIELCA>(() => new NJACLMIELCA());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<KODKOLEOMML> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, KODKOLEOMML.IDHIIDONIOL);

	private readonly RepeatedField<KODKOLEOMML> LOMMLHFDEBO = new RepeatedField<KODKOLEOMML>();

	[DebuggerNonUserCode]
	public static MessageParser<NJACLMIELCA> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DzEventGroupsReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<KODKOLEOMML> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public NJACLMIELCA(NJACLMIELCA FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public bool Equals(NJACLMIELCA FAGMGGJEEDO)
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

	public override RepeatedField<KODKOLEOMML> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public NJACLMIELCA Clone()
	{
		return new NJACLMIELCA(this);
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
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public NJACLMIELCA()
	{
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
		return Equals(FAGMGGJEEDO as NJACLMIELCA);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(NJACLMIELCA FAGMGGJEEDO)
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
}
