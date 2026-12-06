using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class CHKIJBPOMAH : global::LINLNMOMNGG<EHLDLLAJEFM>, IMessage<CHKIJBPOMAH>, IMessage, IEquatable<CHKIJBPOMAH>, IDeepCloneable<CHKIJBPOMAH>
{
	private static readonly MessageParser<CHKIJBPOMAH> MMNJJHHIGGP = new MessageParser<CHKIJBPOMAH>(() => new CHKIJBPOMAH());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<EHLDLLAJEFM> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, EHLDLLAJEFM.IDHIIDONIOL);

	private readonly RepeatedField<EHLDLLAJEFM> LOMMLHFDEBO = new RepeatedField<EHLDLLAJEFM>();

	[DebuggerNonUserCode]
	public static MessageParser<CHKIJBPOMAH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyGunStoryReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<EHLDLLAJEFM> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public CHKIJBPOMAH()
	{
	}

	[DebuggerNonUserCode]
	public CHKIJBPOMAH(CHKIJBPOMAH FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as CHKIJBPOMAH);
	}

	[DebuggerNonUserCode]
	public bool Equals(CHKIJBPOMAH FAGMGGJEEDO)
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CHKIJBPOMAH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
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
	public CHKIJBPOMAH Clone()
	{
		return new CHKIJBPOMAH(this);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	public override RepeatedField<EHLDLLAJEFM> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}
}
