using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class PNGHNJHJOME : global::LINLNMOMNGG<EOFIHLDILNB>, IMessage<PNGHNJHJOME>, IMessage, IEquatable<PNGHNJHJOME>, IDeepCloneable<PNGHNJHJOME>
{
	private static readonly MessageParser<PNGHNJHJOME> MMNJJHHIGGP = new MessageParser<PNGHNJHJOME>(() => new PNGHNJHJOME());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<EOFIHLDILNB> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, EOFIHLDILNB.IDHIIDONIOL);

	private readonly RepeatedField<EOFIHLDILNB> LOMMLHFDEBO = new RepeatedField<EOFIHLDILNB>();

	[DebuggerNonUserCode]
	public static MessageParser<PNGHNJHJOME> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkovWeaponAttributeGroupReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<EOFIHLDILNB> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public PNGHNJHJOME()
	{
	}

	[DebuggerNonUserCode]
	public PNGHNJHJOME(PNGHNJHJOME FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	public override RepeatedField<EOFIHLDILNB> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public bool Equals(PNGHNJHJOME FAGMGGJEEDO)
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PNGHNJHJOME);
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
	public PNGHNJHJOME Clone()
	{
		return new PNGHNJHJOME(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(PNGHNJHJOME FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}
}
