using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class ENLBBBPBOGF : global::LINLNMOMNGG<LJNMMFJDPKA>, IMessage<ENLBBBPBOGF>, IMessage, IEquatable<ENLBBBPBOGF>, IDeepCloneable<ENLBBBPBOGF>
{
	private static readonly MessageParser<ENLBBBPBOGF> MMNJJHHIGGP = new MessageParser<ENLBBBPBOGF>(() => new ENLBBBPBOGF());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<LJNMMFJDPKA> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, LJNMMFJDPKA.IDHIIDONIOL);

	private readonly RepeatedField<LJNMMFJDPKA> LOMMLHFDEBO = new RepeatedField<LJNMMFJDPKA>();

	[DebuggerNonUserCode]
	public static MessageParser<ENLBBBPBOGF> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => PlayerThemeCollectionReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<LJNMMFJDPKA> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public void MergeFrom(ENLBBBPBOGF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as ENLBBBPBOGF);
	}

	[DebuggerNonUserCode]
	public ENLBBBPBOGF Clone()
	{
		return new ENLBBBPBOGF(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(ENLBBBPBOGF FAGMGGJEEDO)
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

	public override RepeatedField<LJNMMFJDPKA> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public ENLBBBPBOGF()
	{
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
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public ENLBBBPBOGF(ENLBBBPBOGF FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}
}
