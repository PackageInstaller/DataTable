using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class KDAHAOJBFCL : global::LINLNMOMNGG<HGMMDLKIBHD>, IMessage<KDAHAOJBFCL>, IMessage, IEquatable<KDAHAOJBFCL>, IDeepCloneable<KDAHAOJBFCL>
{
	private static readonly MessageParser<KDAHAOJBFCL> MMNJJHHIGGP = new MessageParser<KDAHAOJBFCL>(() => new KDAHAOJBFCL());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<HGMMDLKIBHD> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, HGMMDLKIBHD.IDHIIDONIOL);

	private readonly RepeatedField<HGMMDLKIBHD> LOMMLHFDEBO = new RepeatedField<HGMMDLKIBHD>();

	[DebuggerNonUserCode]
	public static MessageParser<KDAHAOJBFCL> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => StoresidetagReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<HGMMDLKIBHD> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public KDAHAOJBFCL()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(KDAHAOJBFCL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KDAHAOJBFCL);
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
	public KDAHAOJBFCL Clone()
	{
		return new KDAHAOJBFCL(this);
	}

	public override RepeatedField<HGMMDLKIBHD> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public KDAHAOJBFCL(KDAHAOJBFCL FAGMGGJEEDO)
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
	public bool Equals(KDAHAOJBFCL FAGMGGJEEDO)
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
}
