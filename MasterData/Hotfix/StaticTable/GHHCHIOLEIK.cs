using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class GHHCHIOLEIK : global::LINLNMOMNGG<GIMEHLNLOIK>, IMessage<GHHCHIOLEIK>, IMessage, IEquatable<GHHCHIOLEIK>, IDeepCloneable<GHHCHIOLEIK>
{
	private static readonly MessageParser<GHHCHIOLEIK> MMNJJHHIGGP = new MessageParser<GHHCHIOLEIK>(() => new GHHCHIOLEIK());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<GIMEHLNLOIK> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, GIMEHLNLOIK.IDHIIDONIOL);

	private readonly RepeatedField<GIMEHLNLOIK> LOMMLHFDEBO = new RepeatedField<GIMEHLNLOIK>();

	[DebuggerNonUserCode]
	public static MessageParser<GHHCHIOLEIK> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => InformationDetailCsReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<GIMEHLNLOIK> MDOEPDEILIN => LOMMLHFDEBO;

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
		return Equals(FAGMGGJEEDO as GHHCHIOLEIK);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public GHHCHIOLEIK()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GHHCHIOLEIK FAGMGGJEEDO)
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
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	public override RepeatedField<GIMEHLNLOIK> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public GHHCHIOLEIK(GHHCHIOLEIK FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public bool Equals(GHHCHIOLEIK FAGMGGJEEDO)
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
	public GHHCHIOLEIK Clone()
	{
		return new GHHCHIOLEIK(this);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}
}
