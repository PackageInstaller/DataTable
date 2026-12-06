using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class MJPDMFGPAKC : global::LINLNMOMNGG<HDFKDGAHIDN>, IMessage<MJPDMFGPAKC>, IMessage, IEquatable<MJPDMFGPAKC>, IDeepCloneable<MJPDMFGPAKC>
{
	private static readonly MessageParser<MJPDMFGPAKC> MMNJJHHIGGP = new MessageParser<MJPDMFGPAKC>(() => new MJPDMFGPAKC());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<HDFKDGAHIDN> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, HDFKDGAHIDN.IDHIIDONIOL);

	private readonly RepeatedField<HDFKDGAHIDN> LOMMLHFDEBO = new RepeatedField<HDFKDGAHIDN>();

	[DebuggerNonUserCode]
	public static MessageParser<MJPDMFGPAKC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsEndgameUnlockReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<HDFKDGAHIDN> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MJPDMFGPAKC);
	}

	[DebuggerNonUserCode]
	public bool Equals(MJPDMFGPAKC FAGMGGJEEDO)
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
	public MJPDMFGPAKC(MJPDMFGPAKC FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(MJPDMFGPAKC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public MJPDMFGPAKC()
	{
	}

	[DebuggerNonUserCode]
	public MJPDMFGPAKC Clone()
	{
		return new MJPDMFGPAKC(this);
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	public override RepeatedField<HDFKDGAHIDN> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}
}
