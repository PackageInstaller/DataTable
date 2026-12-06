using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class MGFPGIGMGGP : global::LINLNMOMNGG<MLIPFJDMEEJ>, IMessage<MGFPGIGMGGP>, IMessage, IEquatable<MGFPGIGMGGP>, IDeepCloneable<MGFPGIGMGGP>
{
	private static readonly MessageParser<MGFPGIGMGGP> MMNJJHHIGGP = new MessageParser<MGFPGIGMGGP>(() => new MGFPGIGMGGP());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<MLIPFJDMEEJ> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, MLIPFJDMEEJ.IDHIIDONIOL);

	private readonly RepeatedField<MLIPFJDMEEJ> LOMMLHFDEBO = new RepeatedField<MLIPFJDMEEJ>();

	[DebuggerNonUserCode]
	public static MessageParser<MGFPGIGMGGP> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GameplayRegularReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<MLIPFJDMEEJ> MDOEPDEILIN => LOMMLHFDEBO;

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
	public MGFPGIGMGGP(MGFPGIGMGGP FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public MGFPGIGMGGP Clone()
	{
		return new MGFPGIGMGGP(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(MGFPGIGMGGP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public MGFPGIGMGGP()
	{
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public bool Equals(MGFPGIGMGGP FAGMGGJEEDO)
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

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MGFPGIGMGGP);
	}

	public override RepeatedField<MLIPFJDMEEJ> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}
}
