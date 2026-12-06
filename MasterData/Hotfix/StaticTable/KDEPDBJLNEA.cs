using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class KDEPDBJLNEA : global::LINLNMOMNGG<EKABPNKABPJ>, IMessage<KDEPDBJLNEA>, IMessage, IEquatable<KDEPDBJLNEA>, IDeepCloneable<KDEPDBJLNEA>
{
	private static readonly MessageParser<KDEPDBJLNEA> MMNJJHHIGGP = new MessageParser<KDEPDBJLNEA>(() => new KDEPDBJLNEA());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<EKABPNKABPJ> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, EKABPNKABPJ.IDHIIDONIOL);

	private readonly RepeatedField<EKABPNKABPJ> LOMMLHFDEBO = new RepeatedField<EKABPNKABPJ>();

	[DebuggerNonUserCode]
	public static MessageParser<KDEPDBJLNEA> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GuildwarInformationReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<EKABPNKABPJ> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public KDEPDBJLNEA()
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
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KDEPDBJLNEA);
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
	public KDEPDBJLNEA(KDEPDBJLNEA FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public bool Equals(KDEPDBJLNEA FAGMGGJEEDO)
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

	public override RepeatedField<EKABPNKABPJ> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public KDEPDBJLNEA Clone()
	{
		return new KDEPDBJLNEA(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(KDEPDBJLNEA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}
}
