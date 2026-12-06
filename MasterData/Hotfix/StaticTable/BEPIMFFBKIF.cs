using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class BEPIMFFBKIF : global::LINLNMOMNGG<OFAFCMKKFBM>, IMessage<BEPIMFFBKIF>, IMessage, IEquatable<BEPIMFFBKIF>, IDeepCloneable<BEPIMFFBKIF>
{
	private static readonly MessageParser<BEPIMFFBKIF> MMNJJHHIGGP = new MessageParser<BEPIMFFBKIF>(() => new BEPIMFFBKIF());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<OFAFCMKKFBM> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, OFAFCMKKFBM.IDHIIDONIOL);

	private readonly RepeatedField<OFAFCMKKFBM> LOMMLHFDEBO = new RepeatedField<OFAFCMKKFBM>();

	[DebuggerNonUserCode]
	public static MessageParser<BEPIMFFBKIF> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyEffectReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<OFAFCMKKFBM> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public void MergeFrom(BEPIMFFBKIF FAGMGGJEEDO)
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
	public BEPIMFFBKIF(BEPIMFFBKIF FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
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
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	public override RepeatedField<OFAFCMKKFBM> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public BEPIMFFBKIF Clone()
	{
		return new BEPIMFFBKIF(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(BEPIMFFBKIF FAGMGGJEEDO)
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
	public BEPIMFFBKIF()
	{
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BEPIMFFBKIF);
	}
}
