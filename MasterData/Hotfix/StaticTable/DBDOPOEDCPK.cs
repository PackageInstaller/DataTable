using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class DBDOPOEDCPK : global::LINLNMOMNGG<IKJOHDPLPCA>, IMessage<DBDOPOEDCPK>, IMessage, IEquatable<DBDOPOEDCPK>, IDeepCloneable<DBDOPOEDCPK>
{
	private static readonly MessageParser<DBDOPOEDCPK> MMNJJHHIGGP = new MessageParser<DBDOPOEDCPK>(() => new DBDOPOEDCPK());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<IKJOHDPLPCA> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, IKJOHDPLPCA.IDHIIDONIOL);

	private readonly RepeatedField<IKJOHDPLPCA> LOMMLHFDEBO = new RepeatedField<IKJOHDPLPCA>();

	[DebuggerNonUserCode]
	public static MessageParser<DBDOPOEDCPK> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LangPackageTableVtviReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<IKJOHDPLPCA> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public DBDOPOEDCPK(DBDOPOEDCPK FAGMGGJEEDO)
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
	public bool Equals(DBDOPOEDCPK FAGMGGJEEDO)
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
	public DBDOPOEDCPK()
	{
	}

	[DebuggerNonUserCode]
	public DBDOPOEDCPK Clone()
	{
		return new DBDOPOEDCPK(this);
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

	public override RepeatedField<IKJOHDPLPCA> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(DBDOPOEDCPK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DBDOPOEDCPK);
	}
}
