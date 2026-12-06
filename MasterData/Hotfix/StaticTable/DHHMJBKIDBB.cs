using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class DHHMJBKIDBB : global::LINLNMOMNGG<HDBDOJNLIMC>, IMessage<DHHMJBKIDBB>, IMessage, IEquatable<DHHMJBKIDBB>, IDeepCloneable<DHHMJBKIDBB>
{
	private static readonly MessageParser<DHHMJBKIDBB> MMNJJHHIGGP = new MessageParser<DHHMJBKIDBB>(() => new DHHMJBKIDBB());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<HDBDOJNLIMC> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, HDBDOJNLIMC.IDHIIDONIOL);

	private readonly RepeatedField<HDBDOJNLIMC> LOMMLHFDEBO = new RepeatedField<HDBDOJNLIMC>();

	[DebuggerNonUserCode]
	public static MessageParser<DHHMJBKIDBB> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyPointReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<HDBDOJNLIMC> MDOEPDEILIN => LOMMLHFDEBO;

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
	public DHHMJBKIDBB(DHHMJBKIDBB FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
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

	[DebuggerNonUserCode]
	public DHHMJBKIDBB()
	{
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DHHMJBKIDBB);
	}

	[DebuggerNonUserCode]
	public DHHMJBKIDBB Clone()
	{
		return new DHHMJBKIDBB(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(DHHMJBKIDBB FAGMGGJEEDO)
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
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	public override RepeatedField<HDBDOJNLIMC> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(DHHMJBKIDBB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}
}
