using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class GBDJMGAHHBH : global::LINLNMOMNGG<FNIPNHDOGGD>, IMessage<GBDJMGAHHBH>, IMessage, IEquatable<GBDJMGAHHBH>, IDeepCloneable<GBDJMGAHHBH>
{
	private static readonly MessageParser<GBDJMGAHHBH> MMNJJHHIGGP = new MessageParser<GBDJMGAHHBH>(() => new GBDJMGAHHBH());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<FNIPNHDOGGD> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, FNIPNHDOGGD.IDHIIDONIOL);

	private readonly RepeatedField<FNIPNHDOGGD> LOMMLHFDEBO = new RepeatedField<FNIPNHDOGGD>();

	[DebuggerNonUserCode]
	public static MessageParser<GBDJMGAHHBH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsWeaponUpgradeReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<FNIPNHDOGGD> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public GBDJMGAHHBH(GBDJMGAHHBH FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public bool Equals(GBDJMGAHHBH FAGMGGJEEDO)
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
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GBDJMGAHHBH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GBDJMGAHHBH);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	public override RepeatedField<FNIPNHDOGGD> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public GBDJMGAHHBH Clone()
	{
		return new GBDJMGAHHBH(this);
	}

	[DebuggerNonUserCode]
	public GBDJMGAHHBH()
	{
	}
}
