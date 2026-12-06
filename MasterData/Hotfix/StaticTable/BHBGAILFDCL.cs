using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class BHBGAILFDCL : global::LINLNMOMNGG<NLNJCCLBEMC>, IMessage<BHBGAILFDCL>, IMessage, IEquatable<BHBGAILFDCL>, IDeepCloneable<BHBGAILFDCL>
{
	private static readonly MessageParser<BHBGAILFDCL> MMNJJHHIGGP = new MessageParser<BHBGAILFDCL>(() => new BHBGAILFDCL());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<NLNJCCLBEMC> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, NLNJCCLBEMC.IDHIIDONIOL);

	private readonly RepeatedField<NLNJCCLBEMC> LOMMLHFDEBO = new RepeatedField<NLNJCCLBEMC>();

	[DebuggerNonUserCode]
	public static MessageParser<BHBGAILFDCL> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => CharacterFileReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<NLNJCCLBEMC> MDOEPDEILIN => LOMMLHFDEBO;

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

	public override RepeatedField<NLNJCCLBEMC> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(BHBGAILFDCL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BHBGAILFDCL);
	}

	[DebuggerNonUserCode]
	public bool Equals(BHBGAILFDCL FAGMGGJEEDO)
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
	public BHBGAILFDCL Clone()
	{
		return new BHBGAILFDCL(this);
	}

	[DebuggerNonUserCode]
	public BHBGAILFDCL()
	{
	}

	[DebuggerNonUserCode]
	public BHBGAILFDCL(BHBGAILFDCL FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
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
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}
}
