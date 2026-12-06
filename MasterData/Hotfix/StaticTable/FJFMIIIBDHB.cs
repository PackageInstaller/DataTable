using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class FJFMIIIBDHB : global::LINLNMOMNGG<IPLKCKKPEBM>, IMessage<FJFMIIIBDHB>, IMessage, IEquatable<FJFMIIIBDHB>, IDeepCloneable<FJFMIIIBDHB>
{
	private static readonly MessageParser<FJFMIIIBDHB> MMNJJHHIGGP = new MessageParser<FJFMIIIBDHB>(() => new FJFMIIIBDHB());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<IPLKCKKPEBM> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, IPLKCKKPEBM.IDHIIDONIOL);

	private readonly RepeatedField<IPLKCKKPEBM> LOMMLHFDEBO = new RepeatedField<IPLKCKKPEBM>();

	[DebuggerNonUserCode]
	public static MessageParser<FJFMIIIBDHB> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => WeaponModSkinReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<IPLKCKKPEBM> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public FJFMIIIBDHB()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(FJFMIIIBDHB FAGMGGJEEDO)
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
	public void MergeFrom(FJFMIIIBDHB FAGMGGJEEDO)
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

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FJFMIIIBDHB);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	public override RepeatedField<IPLKCKKPEBM> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public FJFMIIIBDHB(FJFMIIIBDHB FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public FJFMIIIBDHB Clone()
	{
		return new FJFMIIIBDHB(this);
	}
}
