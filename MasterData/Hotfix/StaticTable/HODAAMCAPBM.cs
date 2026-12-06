using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class HODAAMCAPBM : global::LINLNMOMNGG<GNJFKGCMHJF>, IMessage<HODAAMCAPBM>, IMessage, IEquatable<HODAAMCAPBM>, IDeepCloneable<HODAAMCAPBM>
{
	private static readonly MessageParser<HODAAMCAPBM> MMNJJHHIGGP = new MessageParser<HODAAMCAPBM>(() => new HODAAMCAPBM());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<GNJFKGCMHJF> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, GNJFKGCMHJF.IDHIIDONIOL);

	private readonly RepeatedField<GNJFKGCMHJF> LOMMLHFDEBO = new RepeatedField<GNJFKGCMHJF>();

	[DebuggerNonUserCode]
	public static MessageParser<HODAAMCAPBM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbySelfieFaceReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<GNJFKGCMHJF> MDOEPDEILIN => LOMMLHFDEBO;

	public override RepeatedField<GNJFKGCMHJF> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public bool Equals(HODAAMCAPBM FAGMGGJEEDO)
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
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public HODAAMCAPBM Clone()
	{
		return new HODAAMCAPBM(this);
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
	public HODAAMCAPBM(HODAAMCAPBM FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public HODAAMCAPBM()
	{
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HODAAMCAPBM);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(HODAAMCAPBM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}
}
