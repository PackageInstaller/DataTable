using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class ECAGKPMHGIK : global::LINLNMOMNGG<MOLPFKKMDLB>, IMessage<ECAGKPMHGIK>, IMessage, IEquatable<ECAGKPMHGIK>, IDeepCloneable<ECAGKPMHGIK>
{
	private static readonly MessageParser<ECAGKPMHGIK> MMNJJHHIGGP = new MessageParser<ECAGKPMHGIK>(() => new ECAGKPMHGIK());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<MOLPFKKMDLB> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, MOLPFKKMDLB.IDHIIDONIOL);

	private readonly RepeatedField<MOLPFKKMDLB> LOMMLHFDEBO = new RepeatedField<MOLPFKKMDLB>();

	[DebuggerNonUserCode]
	public static MessageParser<ECAGKPMHGIK> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => OutfitCollectionNumRankReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<MOLPFKKMDLB> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public bool Equals(ECAGKPMHGIK FAGMGGJEEDO)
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
	public ECAGKPMHGIK Clone()
	{
		return new ECAGKPMHGIK(this);
	}

	[DebuggerNonUserCode]
	public ECAGKPMHGIK()
	{
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as ECAGKPMHGIK);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ECAGKPMHGIK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	public override RepeatedField<MOLPFKKMDLB> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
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

	[DebuggerNonUserCode]
	public ECAGKPMHGIK(ECAGKPMHGIK FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}
}
