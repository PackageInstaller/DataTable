using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class IFCENMKNAAN : global::LINLNMOMNGG<CEEBEMCOODL>, IMessage<IFCENMKNAAN>, IMessage, IEquatable<IFCENMKNAAN>, IDeepCloneable<IFCENMKNAAN>
{
	private static readonly MessageParser<IFCENMKNAAN> MMNJJHHIGGP = new MessageParser<IFCENMKNAAN>(() => new IFCENMKNAAN());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<CEEBEMCOODL> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, CEEBEMCOODL.IDHIIDONIOL);

	private readonly RepeatedField<CEEBEMCOODL> LOMMLHFDEBO = new RepeatedField<CEEBEMCOODL>();

	[DebuggerNonUserCode]
	public static MessageParser<IFCENMKNAAN> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ClothesReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<CEEBEMCOODL> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public IFCENMKNAAN Clone()
	{
		return new IFCENMKNAAN(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as IFCENMKNAAN);
	}

	[DebuggerNonUserCode]
	public bool Equals(IFCENMKNAAN FAGMGGJEEDO)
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
	public void MergeFrom(IFCENMKNAAN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	public override RepeatedField<CEEBEMCOODL> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public IFCENMKNAAN(IFCENMKNAAN FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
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
	public IFCENMKNAAN()
	{
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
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
