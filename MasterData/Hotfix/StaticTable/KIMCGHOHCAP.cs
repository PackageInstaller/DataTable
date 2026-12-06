using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class KIMCGHOHCAP : global::LINLNMOMNGG<NHGFFOCIDGF>, IMessage<KIMCGHOHCAP>, IMessage, IEquatable<KIMCGHOHCAP>, IDeepCloneable<KIMCGHOHCAP>
{
	private static readonly MessageParser<KIMCGHOHCAP> MMNJJHHIGGP = new MessageParser<KIMCGHOHCAP>(() => new KIMCGHOHCAP());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<NHGFFOCIDGF> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, NHGFFOCIDGF.IDHIIDONIOL);

	private readonly RepeatedField<NHGFFOCIDGF> LOMMLHFDEBO = new RepeatedField<NHGFFOCIDGF>();

	[DebuggerNonUserCode]
	public static MessageParser<KIMCGHOHCAP> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => Supply1Reflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<NHGFFOCIDGF> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public KIMCGHOHCAP(KIMCGHOHCAP FAGMGGJEEDO)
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
	public KIMCGHOHCAP Clone()
	{
		return new KIMCGHOHCAP(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(KIMCGHOHCAP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public KIMCGHOHCAP()
	{
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KIMCGHOHCAP);
	}

	[DebuggerNonUserCode]
	public bool Equals(KIMCGHOHCAP FAGMGGJEEDO)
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
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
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
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	public override RepeatedField<NHGFFOCIDGF> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}
}
