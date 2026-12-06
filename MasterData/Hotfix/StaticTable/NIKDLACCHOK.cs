using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class NIKDLACCHOK : global::LINLNMOMNGG<NDODIDCKCDK>, IMessage<NIKDLACCHOK>, IMessage, IEquatable<NIKDLACCHOK>, IDeepCloneable<NIKDLACCHOK>
{
	private static readonly MessageParser<NIKDLACCHOK> MMNJJHHIGGP = new MessageParser<NIKDLACCHOK>(() => new NIKDLACCHOK());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<NDODIDCKCDK> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, NDODIDCKCDK.IDHIIDONIOL);

	private readonly RepeatedField<NDODIDCKCDK> LOMMLHFDEBO = new RepeatedField<NDODIDCKCDK>();

	[DebuggerNonUserCode]
	public static MessageParser<NIKDLACCHOK> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => TalentKeyReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<NDODIDCKCDK> MDOEPDEILIN => LOMMLHFDEBO;

	public override RepeatedField<NDODIDCKCDK> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NIKDLACCHOK);
	}

	[DebuggerNonUserCode]
	public NIKDLACCHOK Clone()
	{
		return new NIKDLACCHOK(this);
	}

	[DebuggerNonUserCode]
	public NIKDLACCHOK()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(NIKDLACCHOK FAGMGGJEEDO)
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
	public NIKDLACCHOK(NIKDLACCHOK FAGMGGJEEDO)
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
	public void MergeFrom(NIKDLACCHOK FAGMGGJEEDO)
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}
}
