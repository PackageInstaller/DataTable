using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class CEFKKKKFPLO : global::LINLNMOMNGG<DDHFNMNJJGP>, IMessage<CEFKKKKFPLO>, IMessage, IEquatable<CEFKKKKFPLO>, IDeepCloneable<CEFKKKKFPLO>
{
	private static readonly MessageParser<CEFKKKKFPLO> MMNJJHHIGGP = new MessageParser<CEFKKKKFPLO>(() => new CEFKKKKFPLO());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<DDHFNMNJJGP> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, DDHFNMNJJGP.IDHIIDONIOL);

	private readonly RepeatedField<DDHFNMNJJGP> LOMMLHFDEBO = new RepeatedField<DDHFNMNJJGP>();

	[DebuggerNonUserCode]
	public static MessageParser<CEFKKKKFPLO> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => StageChallengeReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<DDHFNMNJJGP> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public CEFKKKKFPLO()
	{
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	public override RepeatedField<DDHFNMNJJGP> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public bool Equals(CEFKKKKFPLO FAGMGGJEEDO)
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
	public CEFKKKKFPLO Clone()
	{
		return new CEFKKKKFPLO(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CEFKKKKFPLO FAGMGGJEEDO)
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
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public CEFKKKKFPLO(CEFKKKKFPLO FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as CEFKKKKFPLO);
	}
}
