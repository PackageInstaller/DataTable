using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class GHLFLOEGIJF : global::LINLNMOMNGG<HPIMDIDCABE>, IMessage<GHLFLOEGIJF>, IMessage, IEquatable<GHLFLOEGIJF>, IDeepCloneable<GHLFLOEGIJF>
{
	private static readonly MessageParser<GHLFLOEGIJF> MMNJJHHIGGP = new MessageParser<GHLFLOEGIJF>(() => new GHLFLOEGIJF());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<HPIMDIDCABE> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, HPIMDIDCABE.IDHIIDONIOL);

	private readonly RepeatedField<HPIMDIDCABE> LOMMLHFDEBO = new RepeatedField<HPIMDIDCABE>();

	[DebuggerNonUserCode]
	public static MessageParser<GHLFLOEGIJF> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkzoneRewardPoolChestReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<HPIMDIDCABE> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public void MergeFrom(GHLFLOEGIJF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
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

	public override RepeatedField<HPIMDIDCABE> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GHLFLOEGIJF);
	}

	[DebuggerNonUserCode]
	public GHLFLOEGIJF Clone()
	{
		return new GHLFLOEGIJF(this);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public GHLFLOEGIJF()
	{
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

	[DebuggerNonUserCode]
	public GHLFLOEGIJF(GHLFLOEGIJF FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public bool Equals(GHLFLOEGIJF FAGMGGJEEDO)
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
}
