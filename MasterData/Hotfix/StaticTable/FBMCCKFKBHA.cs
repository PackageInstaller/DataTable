using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class FBMCCKFKBHA : global::LINLNMOMNGG<ICINGNDDFEK>, IMessage<FBMCCKFKBHA>, IMessage, IEquatable<FBMCCKFKBHA>, IDeepCloneable<FBMCCKFKBHA>
{
	private static readonly MessageParser<FBMCCKFKBHA> MMNJJHHIGGP = new MessageParser<FBMCCKFKBHA>(() => new FBMCCKFKBHA());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<ICINGNDDFEK> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, ICINGNDDFEK.IDHIIDONIOL);

	private readonly RepeatedField<ICINGNDDFEK> LOMMLHFDEBO = new RepeatedField<ICINGNDDFEK>();

	[DebuggerNonUserCode]
	public static MessageParser<FBMCCKFKBHA> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyPointReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<ICINGNDDFEK> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	public override RepeatedField<ICINGNDDFEK> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public FBMCCKFKBHA()
	{
	}

	[DebuggerNonUserCode]
	public FBMCCKFKBHA Clone()
	{
		return new FBMCCKFKBHA(this);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public bool Equals(FBMCCKFKBHA FAGMGGJEEDO)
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FBMCCKFKBHA);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(FBMCCKFKBHA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public FBMCCKFKBHA(FBMCCKFKBHA FAGMGGJEEDO)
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}
}
