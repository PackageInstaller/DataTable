using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class EANNJNEEPEO : global::LINLNMOMNGG<IONOCPJDOIL>, IMessage<EANNJNEEPEO>, IMessage, IEquatable<EANNJNEEPEO>, IDeepCloneable<EANNJNEEPEO>
{
	private static readonly MessageParser<EANNJNEEPEO> MMNJJHHIGGP = new MessageParser<EANNJNEEPEO>(() => new EANNJNEEPEO());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<IONOCPJDOIL> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, IONOCPJDOIL.IDHIIDONIOL);

	private readonly RepeatedField<IONOCPJDOIL> LOMMLHFDEBO = new RepeatedField<IONOCPJDOIL>();

	[DebuggerNonUserCode]
	public static MessageParser<EANNJNEEPEO> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyPlantGunReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<IONOCPJDOIL> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public bool Equals(EANNJNEEPEO FAGMGGJEEDO)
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
	public void MergeFrom(EANNJNEEPEO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as EANNJNEEPEO);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public EANNJNEEPEO Clone()
	{
		return new EANNJNEEPEO(this);
	}

	[DebuggerNonUserCode]
	public EANNJNEEPEO()
	{
	}

	[DebuggerNonUserCode]
	public EANNJNEEPEO(EANNJNEEPEO FAGMGGJEEDO)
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

	public override RepeatedField<IONOCPJDOIL> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}
}
