using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class NLIPABGLIIK : global::LINLNMOMNGG<PIIHGFFAELJ>, IMessage<NLIPABGLIIK>, IMessage, IEquatable<NLIPABGLIIK>, IDeepCloneable<NLIPABGLIIK>
{
	private static readonly MessageParser<NLIPABGLIIK> MMNJJHHIGGP = new MessageParser<NLIPABGLIIK>(() => new NLIPABGLIIK());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<PIIHGFFAELJ> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, PIIHGFFAELJ.IDHIIDONIOL);

	private readonly RepeatedField<PIIHGFFAELJ> LOMMLHFDEBO = new RepeatedField<PIIHGFFAELJ>();

	[DebuggerNonUserCode]
	public static MessageParser<NLIPABGLIIK> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => WeaponSkinCollectionReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<PIIHGFFAELJ> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public NLIPABGLIIK()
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

	public override RepeatedField<PIIHGFFAELJ> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(NLIPABGLIIK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public NLIPABGLIIK Clone()
	{
		return new NLIPABGLIIK(this);
	}

	[DebuggerNonUserCode]
	public NLIPABGLIIK(NLIPABGLIIK FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public bool Equals(NLIPABGLIIK FAGMGGJEEDO)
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NLIPABGLIIK);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}
}
