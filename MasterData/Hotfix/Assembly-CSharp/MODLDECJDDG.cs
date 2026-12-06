using System;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class MODLDECJDDG : IMessage<MODLDECJDDG>, IMessage, IEquatable<MODLDECJDDG>, IDeepCloneable<MODLDECJDDG>
{
	[DebuggerNonUserCode]
	public static class KIKNLHLOCCK
	{
		public sealed class LPEIECAFMGD : IMessage<LPEIECAFMGD>, IMessage, IEquatable<LPEIECAFMGD>, IDeepCloneable<LPEIECAFMGD>
		{
			private List<string> HNGKBLBNIBI;

			private static readonly MessageParser<LPEIECAFMGD> MMNJJHHIGGP = new MessageParser<LPEIECAFMGD>(() => new LPEIECAFMGD());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int IHCDHDPIJIF = 1;

			private int KFBGIJAOMME;

			public const int PFBMOHDPABA = 2;

			private int FHHFHMFKONC;

			public const int DNGFLOKMLED = 4;

			private MODLDECJDDG MFAMIPFAODA;

			public const int NIMGIJPFCKD = 3;

			private static readonly FieldCodec<int> CGECPGEOMFE = FieldCodec.ForSFixed32(26u);

			private readonly RepeatedField<int> GOLJPPEJMLN = new RepeatedField<int>();

			public string MDNOLOFKLBL => GOCDFGIIOJO.JHMKNGKNAJM[HCEJAGLNFPB];

			public string BELCOBHJFPH => GOCDFGIIOJO.JHMKNGKNAJM[NEMGGCNPIMP];

			public List<string> EFFDGLOMCCH
			{
				get
				{
					if (HNGKBLBNIBI == null)
					{
						HNGKBLBNIBI = new List<string>(ODBAHIDNMHG.Count);
						foreach (int item in ODBAHIDNMHG)
						{
							HNGKBLBNIBI.Add(GOCDFGIIOJO.JHMKNGKNAJM[item]);
						}
					}
					return HNGKBLBNIBI;
				}
			}

			[DebuggerNonUserCode]
			public static MessageParser<LPEIECAFMGD> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			public static MessageDescriptor AJBGJDMNCDO => MODLDECJDDG.AJBGJDMNCDO.NestedTypes.get_Item(2);

			[DebuggerNonUserCode]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[DebuggerNonUserCode]
			public int NEMGGCNPIMP
			{
				get
				{
					return KFBGIJAOMME;
				}
				set
				{
					KFBGIJAOMME = value;
				}
			}

			[DebuggerNonUserCode]
			public int HCEJAGLNFPB
			{
				get
				{
					return FHHFHMFKONC;
				}
				set
				{
					FHHFHMFKONC = value;
				}
			}

			[DebuggerNonUserCode]
			public MODLDECJDDG GOCDFGIIOJO
			{
				get
				{
					return MFAMIPFAODA;
				}
				set
				{
					MFAMIPFAODA = value;
				}
			}

			[DebuggerNonUserCode]
			public RepeatedField<int> ODBAHIDNMHG => GOLJPPEJMLN;

			[DebuggerNonUserCode]
			public LPEIECAFMGD Clone()
			{
				return new LPEIECAFMGD(this);
			}

			[DebuggerNonUserCode]
			public override string ToString()
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0005: Stack underflow*/ < /*Error near IL_0002: ldloc 3 (out-of-bounds)*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error: End of method reached without returning.*/;
			}

			[DebuggerNonUserCode]
			public void MergeFrom(LPEIECAFMGD FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return;
				}
				if (FAGMGGJEEDO.NEMGGCNPIMP != 0)
				{
					NEMGGCNPIMP = FAGMGGJEEDO.NEMGGCNPIMP;
				}
				if (FAGMGGJEEDO.HCEJAGLNFPB != 0)
				{
					HCEJAGLNFPB = FAGMGGJEEDO.HCEJAGLNFPB;
				}
				if (FAGMGGJEEDO.MFAMIPFAODA != null)
				{
					if (MFAMIPFAODA == null)
					{
						GOCDFGIIOJO = new MODLDECJDDG();
					}
					GOCDFGIIOJO.MergeFrom(FAGMGGJEEDO.GOCDFGIIOJO);
				}
				GOLJPPEJMLN.Add(FAGMGGJEEDO.GOLJPPEJMLN);
				KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			public LPEIECAFMGD()
			{
			}

			[DebuggerNonUserCode]
			public bool Equals(LPEIECAFMGD FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (NEMGGCNPIMP != FAGMGGJEEDO.NEMGGCNPIMP)
				{
					return false;
				}
				if (HCEJAGLNFPB != FAGMGGJEEDO.HCEJAGLNFPB)
				{
					return false;
				}
				if (!object.Equals(GOCDFGIIOJO, FAGMGGJEEDO.GOCDFGIIOJO))
				{
					return false;
				}
				if (!GOLJPPEJMLN.Equals(FAGMGGJEEDO.GOLJPPEJMLN))
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			public int CalculateSize()
			{
				int num = 0;
				if (NEMGGCNPIMP != 0)
				{
					num += 5;
				}
				if (HCEJAGLNFPB != 0)
				{
					num += 5;
				}
				if (MFAMIPFAODA != null)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(GOCDFGIIOJO);
				}
				num += GOLJPPEJMLN.CalculateSize(CGECPGEOMFE);
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}

			[DebuggerNonUserCode]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as LPEIECAFMGD);
			}

			[DebuggerNonUserCode]
			public override int GetHashCode()
			{
				int num = 1;
				if (NEMGGCNPIMP != 0)
				{
					num ^= NEMGGCNPIMP.GetHashCode();
				}
				if (HCEJAGLNFPB != 0)
				{
					num ^= HCEJAGLNFPB.GetHashCode();
				}
				if (MFAMIPFAODA != null)
				{
					num ^= GOCDFGIIOJO.GetHashCode();
				}
				num ^= GOLJPPEJMLN.GetHashCode();
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
			}

			[DebuggerNonUserCode]
			public void MergeFrom(CodedInputStream NJLELAOLJLP)
			{
				uint num;
				while ((num = NJLELAOLJLP.ReadTag()) != 0)
				{
					switch (num)
					{
					default:
						KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, NJLELAOLJLP);
						break;
					case 13u:
						NEMGGCNPIMP = NJLELAOLJLP.ReadSFixed32();
						break;
					case 21u:
						HCEJAGLNFPB = NJLELAOLJLP.ReadSFixed32();
						break;
					case 26u:
					case 29u:
						GOLJPPEJMLN.AddEntriesFrom(NJLELAOLJLP, CGECPGEOMFE);
						break;
					case 34u:
						if (MFAMIPFAODA == null)
						{
							GOCDFGIIOJO = new MODLDECJDDG();
						}
						NJLELAOLJLP.ReadMessage(GOCDFGIIOJO);
						break;
					}
				}
			}

			[DebuggerNonUserCode]
			public void WriteTo(CodedOutputStream PIDKCNDGKEF)
			{
				if (NEMGGCNPIMP != 0)
				{
					PIDKCNDGKEF.WriteRawTag(13);
					PIDKCNDGKEF.WriteSFixed32(NEMGGCNPIMP);
				}
				if (HCEJAGLNFPB != 0)
				{
					PIDKCNDGKEF.WriteRawTag(21);
					PIDKCNDGKEF.WriteSFixed32(HCEJAGLNFPB);
				}
				GOLJPPEJMLN.WriteTo(PIDKCNDGKEF, CGECPGEOMFE);
				if (MFAMIPFAODA != null)
				{
					PIDKCNDGKEF.WriteRawTag(34);
					PIDKCNDGKEF.WriteMessage(GOCDFGIIOJO);
				}
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(PIDKCNDGKEF);
				}
			}

			[DebuggerNonUserCode]
			public LPEIECAFMGD(LPEIECAFMGD FAGMGGJEEDO)
				: this()
			{
				KFBGIJAOMME = FAGMGGJEEDO.KFBGIJAOMME;
				FHHFHMFKONC = FAGMGGJEEDO.FHHFHMFKONC;
				MFAMIPFAODA = ((FAGMGGJEEDO.MFAMIPFAODA != null) ? FAGMGGJEEDO.MFAMIPFAODA.Clone() : null);
				GOLJPPEJMLN = FAGMGGJEEDO.GOLJPPEJMLN.Clone();
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}
		}

		public sealed class MAKCPGCIMBD : IMessage<MAKCPGCIMBD>, IMessage, IEquatable<MAKCPGCIMBD>, IDeepCloneable<MAKCPGCIMBD>
		{
			private static readonly MessageParser<MAKCPGCIMBD> MMNJJHHIGGP = new MessageParser<MAKCPGCIMBD>(() => new MAKCPGCIMBD());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int PFBMOHDPABA = 1;

			private int FHHFHMFKONC;

			public const int DNGFLOKMLED = 3;

			private MODLDECJDDG MFAMIPFAODA;

			public const int EKELJPGPGOM = 2;

			private bool HNAAMCFHMNF;

			public string MDNOLOFKLBL => GOCDFGIIOJO.JHMKNGKNAJM[HCEJAGLNFPB];

			[DebuggerNonUserCode]
			public static MessageParser<MAKCPGCIMBD> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			public static MessageDescriptor AJBGJDMNCDO => MODLDECJDDG.AJBGJDMNCDO.NestedTypes.get_Item(3);

			[DebuggerNonUserCode]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[DebuggerNonUserCode]
			public int HCEJAGLNFPB
			{
				get
				{
					return FHHFHMFKONC;
				}
				set
				{
					FHHFHMFKONC = value;
				}
			}

			[DebuggerNonUserCode]
			public MODLDECJDDG GOCDFGIIOJO
			{
				get
				{
					return MFAMIPFAODA;
				}
				set
				{
					MFAMIPFAODA = value;
				}
			}

			[DebuggerNonUserCode]
			public bool NGNGFHKHGJA
			{
				get
				{
					return HNAAMCFHMNF;
				}
				set
				{
					HNAAMCFHMNF = value;
				}
			}

			[DebuggerNonUserCode]
			public override int GetHashCode()
			{
				int num = 1;
				if (HCEJAGLNFPB != 0)
				{
					num ^= HCEJAGLNFPB.GetHashCode();
				}
				if (MFAMIPFAODA != null)
				{
					num ^= GOCDFGIIOJO.GetHashCode();
				}
				if (NGNGFHKHGJA)
				{
					num ^= NGNGFHKHGJA.GetHashCode();
				}
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
			}

			[DebuggerNonUserCode]
			public override string ToString()
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0005: Stack underflow*/ < /*Error near IL_0002: ldloc 3 (out-of-bounds)*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error: End of method reached without returning.*/;
			}

			[DebuggerNonUserCode]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as MAKCPGCIMBD);
			}

			[DebuggerNonUserCode]
			public MAKCPGCIMBD Clone()
			{
				return new MAKCPGCIMBD(this);
			}

			[DebuggerNonUserCode]
			public void WriteTo(CodedOutputStream PIDKCNDGKEF)
			{
				if (HCEJAGLNFPB != 0)
				{
					PIDKCNDGKEF.WriteRawTag(13);
					PIDKCNDGKEF.WriteSFixed32(HCEJAGLNFPB);
				}
				if (NGNGFHKHGJA)
				{
					PIDKCNDGKEF.WriteRawTag(16);
					PIDKCNDGKEF.WriteBool(NGNGFHKHGJA);
				}
				if (MFAMIPFAODA != null)
				{
					PIDKCNDGKEF.WriteRawTag(26);
					PIDKCNDGKEF.WriteMessage(GOCDFGIIOJO);
				}
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(PIDKCNDGKEF);
				}
			}

			[DebuggerNonUserCode]
			public void MergeFrom(MAKCPGCIMBD FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return;
				}
				if (FAGMGGJEEDO.HCEJAGLNFPB != 0)
				{
					HCEJAGLNFPB = FAGMGGJEEDO.HCEJAGLNFPB;
				}
				if (FAGMGGJEEDO.MFAMIPFAODA != null)
				{
					if (MFAMIPFAODA == null)
					{
						GOCDFGIIOJO = new MODLDECJDDG();
					}
					GOCDFGIIOJO.MergeFrom(FAGMGGJEEDO.GOCDFGIIOJO);
				}
				if (FAGMGGJEEDO.NGNGFHKHGJA)
				{
					NGNGFHKHGJA = FAGMGGJEEDO.NGNGFHKHGJA;
				}
				KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			public int CalculateSize()
			{
				int num = 0;
				if (HCEJAGLNFPB != 0)
				{
					num += 5;
				}
				if (MFAMIPFAODA != null)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(GOCDFGIIOJO);
				}
				if (NGNGFHKHGJA)
				{
					num += 2;
				}
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}

			[DebuggerNonUserCode]
			public MAKCPGCIMBD()
			{
				//IL_0003: Invalid comparison between Unknown and I
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error: End of method reached without returning.*/;
			}

			[DebuggerNonUserCode]
			public MAKCPGCIMBD(MAKCPGCIMBD FAGMGGJEEDO)
				: this()
			{
				FHHFHMFKONC = FAGMGGJEEDO.FHHFHMFKONC;
				MFAMIPFAODA = ((FAGMGGJEEDO.MFAMIPFAODA != null) ? FAGMGGJEEDO.MFAMIPFAODA.Clone() : null);
				HNAAMCFHMNF = FAGMGGJEEDO.HNAAMCFHMNF;
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			public bool Equals(MAKCPGCIMBD FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (HCEJAGLNFPB != FAGMGGJEEDO.HCEJAGLNFPB)
				{
					return false;
				}
				if (!object.Equals(GOCDFGIIOJO, FAGMGGJEEDO.GOCDFGIIOJO))
				{
					return false;
				}
				if (NGNGFHKHGJA != FAGMGGJEEDO.NGNGFHKHGJA)
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			public void MergeFrom(CodedInputStream NJLELAOLJLP)
			{
				uint num;
				while ((num = NJLELAOLJLP.ReadTag()) != 0)
				{
					switch (num)
					{
					default:
						KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, NJLELAOLJLP);
						break;
					case 13u:
						HCEJAGLNFPB = NJLELAOLJLP.ReadSFixed32();
						break;
					case 16u:
						NGNGFHKHGJA = NJLELAOLJLP.ReadBool();
						break;
					case 26u:
						if (MFAMIPFAODA == null)
						{
							GOCDFGIIOJO = new MODLDECJDDG();
						}
						NJLELAOLJLP.ReadMessage(GOCDFGIIOJO);
						break;
					}
				}
			}
		}

		public sealed class IGPNAPJHAPK : IMessage<IGPNAPJHAPK>, IMessage, IEquatable<IGPNAPJHAPK>, IDeepCloneable<IGPNAPJHAPK>
		{
			private static readonly MessageParser<IGPNAPJHAPK> MMNJJHHIGGP = new MessageParser<IGPNAPJHAPK>(() => new IGPNAPJHAPK());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int EIADEKAJPGI = 1;

			private string IOBPCJJGEOG = "";

			public const int BHCJOLHFLCL = 2;

			private string KKJEEJLMILC = "";

			public const int NCICADIBKDD = 3;

			private static readonly FieldCodec<string> JLGDBJMIAEJ = FieldCodec.ForString(26u);

			private readonly RepeatedField<string> HNAIOOLPGDJ = new RepeatedField<string>();

			[DebuggerNonUserCode]
			public static MessageParser<IGPNAPJHAPK> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			public static MessageDescriptor AJBGJDMNCDO => MODLDECJDDG.AJBGJDMNCDO.NestedTypes.get_Item(0);

			[DebuggerNonUserCode]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[DebuggerNonUserCode]
			public string BELCOBHJFPH
			{
				get
				{
					return IOBPCJJGEOG;
				}
				set
				{
					IOBPCJJGEOG = ProtoPreconditions.CheckNotNull(value, "value");
				}
			}

			[DebuggerNonUserCode]
			public string MDNOLOFKLBL
			{
				get
				{
					return KKJEEJLMILC;
				}
				set
				{
					KKJEEJLMILC = ProtoPreconditions.CheckNotNull(value, "value");
				}
			}

			[DebuggerNonUserCode]
			public RepeatedField<string> EFFDGLOMCCH => HNAIOOLPGDJ;

			[DebuggerNonUserCode]
			public void WriteTo(CodedOutputStream PIDKCNDGKEF)
			{
				if (BELCOBHJFPH.Length != 0)
				{
					PIDKCNDGKEF.WriteRawTag(10);
					PIDKCNDGKEF.WriteString(BELCOBHJFPH);
				}
				if (MDNOLOFKLBL.Length != 0)
				{
					PIDKCNDGKEF.WriteRawTag(18);
					PIDKCNDGKEF.WriteString(MDNOLOFKLBL);
				}
				HNAIOOLPGDJ.WriteTo(PIDKCNDGKEF, JLGDBJMIAEJ);
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(PIDKCNDGKEF);
				}
			}

			[DebuggerNonUserCode]
			public bool Equals(IGPNAPJHAPK FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (BELCOBHJFPH != FAGMGGJEEDO.BELCOBHJFPH)
				{
					return false;
				}
				if (MDNOLOFKLBL != FAGMGGJEEDO.MDNOLOFKLBL)
				{
					return false;
				}
				if (!HNAIOOLPGDJ.Equals(FAGMGGJEEDO.HNAIOOLPGDJ))
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as IGPNAPJHAPK);
			}

			[DebuggerNonUserCode]
			public IGPNAPJHAPK()
			{
			}

			[DebuggerNonUserCode]
			public int CalculateSize()
			{
				int num = 0;
				if (BELCOBHJFPH.Length != 0)
				{
					num += 1 + CodedOutputStream.ComputeStringSize(BELCOBHJFPH);
				}
				if (MDNOLOFKLBL.Length != 0)
				{
					num += 1 + CodedOutputStream.ComputeStringSize(MDNOLOFKLBL);
				}
				num += HNAIOOLPGDJ.CalculateSize(JLGDBJMIAEJ);
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}

			[DebuggerNonUserCode]
			public override string ToString()
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0005: Stack underflow*/ < /*Error near IL_0002: ldloc 3 (out-of-bounds)*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error: End of method reached without returning.*/;
			}

			[DebuggerNonUserCode]
			public IGPNAPJHAPK(IGPNAPJHAPK FAGMGGJEEDO)
				: this()
			{
				IOBPCJJGEOG = FAGMGGJEEDO.IOBPCJJGEOG;
				KKJEEJLMILC = FAGMGGJEEDO.KKJEEJLMILC;
				HNAIOOLPGDJ = FAGMGGJEEDO.HNAIOOLPGDJ.Clone();
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			public void MergeFrom(CodedInputStream NJLELAOLJLP)
			{
				uint num;
				while ((num = NJLELAOLJLP.ReadTag()) != 0)
				{
					switch (num)
					{
					default:
						KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, NJLELAOLJLP);
						break;
					case 10u:
						BELCOBHJFPH = NJLELAOLJLP.ReadString();
						break;
					case 18u:
						MDNOLOFKLBL = NJLELAOLJLP.ReadString();
						break;
					case 26u:
						HNAIOOLPGDJ.AddEntriesFrom(NJLELAOLJLP, JLGDBJMIAEJ);
						break;
					}
				}
			}

			[DebuggerNonUserCode]
			public override int GetHashCode()
			{
				int num = 1;
				if (BELCOBHJFPH.Length != 0)
				{
					num ^= BELCOBHJFPH.GetHashCode();
				}
				if (MDNOLOFKLBL.Length != 0)
				{
					num ^= MDNOLOFKLBL.GetHashCode();
				}
				num ^= HNAIOOLPGDJ.GetHashCode();
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
			}

			[DebuggerNonUserCode]
			public void MergeFrom(IGPNAPJHAPK FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.BELCOBHJFPH.Length != 0)
					{
						BELCOBHJFPH = FAGMGGJEEDO.BELCOBHJFPH;
					}
					if (FAGMGGJEEDO.MDNOLOFKLBL.Length != 0)
					{
						MDNOLOFKLBL = FAGMGGJEEDO.MDNOLOFKLBL;
					}
					HNAIOOLPGDJ.Add(FAGMGGJEEDO.HNAIOOLPGDJ);
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[DebuggerNonUserCode]
			public IGPNAPJHAPK Clone()
			{
				return new IGPNAPJHAPK(this);
			}
		}

		public sealed class LFBGIBIBOIO : IMessage<LFBGIBIBOIO>, IMessage, IEquatable<LFBGIBIBOIO>, IDeepCloneable<LFBGIBIBOIO>
		{
			private static readonly MessageParser<LFBGIBIBOIO> MMNJJHHIGGP = new MessageParser<LFBGIBIBOIO>(() => new LFBGIBIBOIO());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int BHCJOLHFLCL = 1;

			private string KKJEEJLMILC = "";

			public const int EKELJPGPGOM = 2;

			private bool HNAAMCFHMNF;

			[DebuggerNonUserCode]
			public static MessageParser<LFBGIBIBOIO> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			public static MessageDescriptor AJBGJDMNCDO => MODLDECJDDG.AJBGJDMNCDO.NestedTypes.get_Item(1);

			[DebuggerNonUserCode]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[DebuggerNonUserCode]
			public string MDNOLOFKLBL
			{
				get
				{
					return KKJEEJLMILC;
				}
				set
				{
					KKJEEJLMILC = ProtoPreconditions.CheckNotNull(value, "value");
				}
			}

			[DebuggerNonUserCode]
			public bool NGNGFHKHGJA
			{
				get
				{
					return HNAAMCFHMNF;
				}
				set
				{
					HNAAMCFHMNF = value;
				}
			}

			[DebuggerNonUserCode]
			public void WriteTo(CodedOutputStream PIDKCNDGKEF)
			{
				if (MDNOLOFKLBL.Length != 0)
				{
					PIDKCNDGKEF.WriteRawTag(10);
					PIDKCNDGKEF.WriteString(MDNOLOFKLBL);
				}
				if (NGNGFHKHGJA)
				{
					PIDKCNDGKEF.WriteRawTag(16);
					PIDKCNDGKEF.WriteBool(NGNGFHKHGJA);
				}
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(PIDKCNDGKEF);
				}
			}

			[DebuggerNonUserCode]
			public LFBGIBIBOIO(LFBGIBIBOIO FAGMGGJEEDO)
				: this()
			{
				KKJEEJLMILC = FAGMGGJEEDO.KKJEEJLMILC;
				HNAAMCFHMNF = FAGMGGJEEDO.HNAAMCFHMNF;
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as LFBGIBIBOIO);
			}

			[DebuggerNonUserCode]
			public bool Equals(LFBGIBIBOIO FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (MDNOLOFKLBL != FAGMGGJEEDO.MDNOLOFKLBL)
				{
					return false;
				}
				if (NGNGFHKHGJA != FAGMGGJEEDO.NGNGFHKHGJA)
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			public void MergeFrom(CodedInputStream NJLELAOLJLP)
			{
				uint num;
				while ((num = NJLELAOLJLP.ReadTag()) != 0)
				{
					switch (num)
					{
					default:
						KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, NJLELAOLJLP);
						break;
					case 10u:
						MDNOLOFKLBL = NJLELAOLJLP.ReadString();
						break;
					case 16u:
						NGNGFHKHGJA = NJLELAOLJLP.ReadBool();
						break;
					}
				}
			}

			[DebuggerNonUserCode]
			public void MergeFrom(LFBGIBIBOIO FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.MDNOLOFKLBL.Length != 0)
					{
						MDNOLOFKLBL = FAGMGGJEEDO.MDNOLOFKLBL;
					}
					if (FAGMGGJEEDO.NGNGFHKHGJA)
					{
						NGNGFHKHGJA = FAGMGGJEEDO.NGNGFHKHGJA;
					}
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[DebuggerNonUserCode]
			public override int GetHashCode()
			{
				int num = 1;
				if (MDNOLOFKLBL.Length != 0)
				{
					num ^= MDNOLOFKLBL.GetHashCode();
				}
				if (NGNGFHKHGJA)
				{
					num ^= NGNGFHKHGJA.GetHashCode();
				}
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
			}

			[DebuggerNonUserCode]
			public int CalculateSize()
			{
				int num = 0;
				if (MDNOLOFKLBL.Length != 0)
				{
					num += 1 + CodedOutputStream.ComputeStringSize(MDNOLOFKLBL);
				}
				if (NGNGFHKHGJA)
				{
					num += 2;
				}
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}

			[DebuggerNonUserCode]
			public override string ToString()
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0005: Stack underflow*/ < /*Error near IL_0002: ldloc 3 (out-of-bounds)*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error: End of method reached without returning.*/;
			}

			[DebuggerNonUserCode]
			public LFBGIBIBOIO()
			{
			}

			[DebuggerNonUserCode]
			public LFBGIBIBOIO Clone()
			{
				return new LFBGIBIBOIO(this);
			}
		}
	}

	private static readonly MessageParser<MODLDECJDDG> MMNJJHHIGGP = new MessageParser<MODLDECJDDG>(() => new MODLDECJDDG());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int DPHHDNAOEGM = 1;

	private static readonly FieldCodec<KIKNLHLOCCK.IGPNAPJHAPK> PPCLIHPDKGC = FieldCodec.ForMessage(10u, KIKNLHLOCCK.IGPNAPJHAPK.IDHIIDONIOL);

	private readonly RepeatedField<KIKNLHLOCCK.IGPNAPJHAPK> DFHEPLLMIMA = new RepeatedField<KIKNLHLOCCK.IGPNAPJHAPK>();

	public const int JIOMNFNLLMH = 2;

	private static readonly FieldCodec<KIKNLHLOCCK.LFBGIBIBOIO> EJAGDOCIMOO = FieldCodec.ForMessage(18u, KIKNLHLOCCK.LFBGIBIBOIO.IDHIIDONIOL);

	private readonly RepeatedField<KIKNLHLOCCK.LFBGIBIBOIO> KPOGGHDGFHK = new RepeatedField<KIKNLHLOCCK.LFBGIBIBOIO>();

	public const int NNOJCLBIMDD = 3;

	private static readonly FieldCodec<string> MIOBODGKHJH = FieldCodec.ForString(26u);

	private readonly RepeatedField<string> PMJKDJAIPGG = new RepeatedField<string>();

	public const int PANKHLLCOHA = 4;

	private static readonly FieldCodec<KIKNLHLOCCK.LPEIECAFMGD> EMELOOINBJK = FieldCodec.ForMessage(34u, KIKNLHLOCCK.LPEIECAFMGD.IDHIIDONIOL);

	private readonly RepeatedField<KIKNLHLOCCK.LPEIECAFMGD> ICFPEMIJOBN = new RepeatedField<KIKNLHLOCCK.LPEIECAFMGD>();

	public const int JDKKFIGFNGC = 5;

	private static readonly FieldCodec<KIKNLHLOCCK.MAKCPGCIMBD> CFCHLMKKNBG = FieldCodec.ForMessage(42u, KIKNLHLOCCK.MAKCPGCIMBD.IDHIIDONIOL);

	private readonly RepeatedField<KIKNLHLOCCK.MAKCPGCIMBD> HGCLHOCFJBF = new RepeatedField<KIKNLHLOCCK.MAKCPGCIMBD>();

	[DebuggerNonUserCode]
	public static MessageParser<MODLDECJDDG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => IGACKLAOCOP.AJBGJDMNCDO.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<KIKNLHLOCCK.IGPNAPJHAPK> MEOOEDEFAAD => DFHEPLLMIMA;

	[DebuggerNonUserCode]
	public RepeatedField<KIKNLHLOCCK.LFBGIBIBOIO> JJOLNFBHFCN => KPOGGHDGFHK;

	[DebuggerNonUserCode]
	public RepeatedField<string> JHMKNGKNAJM => PMJKDJAIPGG;

	[DebuggerNonUserCode]
	public RepeatedField<KIKNLHLOCCK.LPEIECAFMGD> DONFGEENICK => ICFPEMIJOBN;

	[DebuggerNonUserCode]
	public RepeatedField<KIKNLHLOCCK.MAKCPGCIMBD> OAICHBGCAGF => HGCLHOCFJBF;

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += DFHEPLLMIMA.CalculateSize(PPCLIHPDKGC);
		num += KPOGGHDGFHK.CalculateSize(EJAGDOCIMOO);
		num += PMJKDJAIPGG.CalculateSize(MIOBODGKHJH);
		num += ICFPEMIJOBN.CalculateSize(EMELOOINBJK);
		num += HGCLHOCFJBF.CalculateSize(CFCHLMKKNBG);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public MODLDECJDDG()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		uint num;
		while ((num = NJLELAOLJLP.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, NJLELAOLJLP);
				break;
			case 10u:
				DFHEPLLMIMA.AddEntriesFrom(NJLELAOLJLP, PPCLIHPDKGC);
				break;
			case 18u:
				KPOGGHDGFHK.AddEntriesFrom(NJLELAOLJLP, EJAGDOCIMOO);
				break;
			case 26u:
				PMJKDJAIPGG.AddEntriesFrom(NJLELAOLJLP, MIOBODGKHJH);
				break;
			case 34u:
				ICFPEMIJOBN.AddEntriesFrom(NJLELAOLJLP, EMELOOINBJK);
				break;
			case 42u:
				HGCLHOCFJBF.AddEntriesFrom(NJLELAOLJLP, CFCHLMKKNBG);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(MODLDECJDDG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!DFHEPLLMIMA.Equals(FAGMGGJEEDO.DFHEPLLMIMA))
		{
			return false;
		}
		if (!KPOGGHDGFHK.Equals(FAGMGGJEEDO.KPOGGHDGFHK))
		{
			return false;
		}
		if (!PMJKDJAIPGG.Equals(FAGMGGJEEDO.PMJKDJAIPGG))
		{
			return false;
		}
		if (!ICFPEMIJOBN.Equals(FAGMGGJEEDO.ICFPEMIJOBN))
		{
			return false;
		}
		if (!HGCLHOCFJBF.Equals(FAGMGGJEEDO.HGCLHOCFJBF))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	public MODLDECJDDG Clone()
	{
		return new MODLDECJDDG(this);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= DFHEPLLMIMA.GetHashCode();
		num ^= KPOGGHDGFHK.GetHashCode();
		num ^= PMJKDJAIPGG.GetHashCode();
		num ^= ICFPEMIJOBN.GetHashCode();
		num ^= HGCLHOCFJBF.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(MODLDECJDDG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			DFHEPLLMIMA.Add(FAGMGGJEEDO.DFHEPLLMIMA);
			KPOGGHDGFHK.Add(FAGMGGJEEDO.KPOGGHDGFHK);
			PMJKDJAIPGG.Add(FAGMGGJEEDO.PMJKDJAIPGG);
			ICFPEMIJOBN.Add(FAGMGGJEEDO.ICFPEMIJOBN);
			HGCLHOCFJBF.Add(FAGMGGJEEDO.HGCLHOCFJBF);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		DFHEPLLMIMA.WriteTo(PIDKCNDGKEF, PPCLIHPDKGC);
		KPOGGHDGFHK.WriteTo(PIDKCNDGKEF, EJAGDOCIMOO);
		PMJKDJAIPGG.WriteTo(PIDKCNDGKEF, MIOBODGKHJH);
		ICFPEMIJOBN.WriteTo(PIDKCNDGKEF, EMELOOINBJK);
		HGCLHOCFJBF.WriteTo(PIDKCNDGKEF, CFCHLMKKNBG);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(PIDKCNDGKEF);
		}
	}

	public void MCADDECJIAJ()
	{
		foreach (KIKNLHLOCCK.LPEIECAFMGD item in DONFGEENICK)
		{
			item.GOCDFGIIOJO = this;
		}
		foreach (KIKNLHLOCCK.MAKCPGCIMBD item2 in OAICHBGCAGF)
		{
			item2.GOCDFGIIOJO = this;
		}
	}

	[DebuggerNonUserCode]
	public MODLDECJDDG(MODLDECJDDG FAGMGGJEEDO)
		: this()
	{
		DFHEPLLMIMA = FAGMGGJEEDO.DFHEPLLMIMA.Clone();
		KPOGGHDGFHK = FAGMGGJEEDO.KPOGGHDGFHK.Clone();
		PMJKDJAIPGG = FAGMGGJEEDO.PMJKDJAIPGG.Clone();
		ICFPEMIJOBN = FAGMGGJEEDO.ICFPEMIJOBN.Clone();
		HGCLHOCFJBF = FAGMGGJEEDO.HGCLHOCFJBF.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MODLDECJDDG);
	}
}
