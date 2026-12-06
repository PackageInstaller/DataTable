using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class BEJEBPKPHNF : global::LINLNMOMNGG<IEDPEDKKNKN>, IMessage<BEJEBPKPHNF>, IMessage, IEquatable<BEJEBPKPHNF>, IDeepCloneable<BEJEBPKPHNF>
{
	private static readonly MessageParser<BEJEBPKPHNF> MMNJJHHIGGP = new MessageParser<BEJEBPKPHNF>(() => new BEJEBPKPHNF());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<IEDPEDKKNKN> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, IEDPEDKKNKN.IDHIIDONIOL);

	private readonly RepeatedField<IEDPEDKKNKN> LOMMLHFDEBO = new RepeatedField<IEDPEDKKNKN>();

	[DebuggerNonUserCode]
	public static MessageParser<BEJEBPKPHNF> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsWeaponSkinReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<IEDPEDKKNKN> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public BEJEBPKPHNF(BEJEBPKPHNF FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public BEJEBPKPHNF Clone()
	{
		return new BEJEBPKPHNF(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(BEJEBPKPHNF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(BEJEBPKPHNF FAGMGGJEEDO)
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
		return Equals(FAGMGGJEEDO as BEJEBPKPHNF);
	}

	[DebuggerNonUserCode]
	public BEJEBPKPHNF()
	{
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

	public override RepeatedField<IEDPEDKKNKN> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}
}
