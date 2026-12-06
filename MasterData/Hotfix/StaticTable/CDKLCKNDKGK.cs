using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class CDKLCKNDKGK : global::LINLNMOMNGG<ECCMIEJCEBK>, IMessage<CDKLCKNDKGK>, IMessage, IEquatable<CDKLCKNDKGK>, IDeepCloneable<CDKLCKNDKGK>
{
	private static readonly MessageParser<CDKLCKNDKGK> MMNJJHHIGGP = new MessageParser<CDKLCKNDKGK>(() => new CDKLCKNDKGK());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<ECCMIEJCEBK> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, ECCMIEJCEBK.IDHIIDONIOL);

	private readonly RepeatedField<ECCMIEJCEBK> LOMMLHFDEBO = new RepeatedField<ECCMIEJCEBK>();

	[DebuggerNonUserCode]
	public static MessageParser<CDKLCKNDKGK> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyCommanderClothesReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<ECCMIEJCEBK> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public CDKLCKNDKGK Clone()
	{
		return new CDKLCKNDKGK(this);
	}

	[DebuggerNonUserCode]
	public CDKLCKNDKGK(CDKLCKNDKGK FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	public override RepeatedField<ECCMIEJCEBK> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public bool Equals(CDKLCKNDKGK FAGMGGJEEDO)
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as CDKLCKNDKGK);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public CDKLCKNDKGK()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CDKLCKNDKGK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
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
}
