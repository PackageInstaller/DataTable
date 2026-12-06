using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using UnityEngine;

public static class DFNLHMLANPI
{
	public struct BEKIHCGNHKJ(Vector3Int NECKPKCEBJM, ushort IHCHOJFOAAJ)
	{
		public Vector3Int EEJNLLGBBKL = NECKPKCEBJM;

		public ushort BJHIGAPDGBP = IHCHOJFOAAJ;
	}

	public enum MJFKPGPBKOM : byte
	{
		ConstantPattern,
		Palette4,
		Palette8,
		DensePattern
	}

	public sealed class MDIGICMJLCP : IDisposable
	{
		public struct INNAIPOHIIK
		{
			public int GLHMOCMMKHD;

			public int GMOGEMEMEIL;

			public ushort IHCHOJFOAAJ;
		}

		private struct FIFJOHHOBNC
		{
			public MJFKPGPBKOM NLCEOGLCJCH;

			public byte PIIJPHIAIMF;

			public ushort MLKAKKNKDHA;

			public uint JEKPKGPMPIA;

			public uint EGNAJBKLJPP;

			public void KKOFLOEDLCF(BinaryWriter PNCDBAIHEDM)
			{
				PNCDBAIHEDM.Write((byte)NLCEOGLCJCH);
				PNCDBAIHEDM.Write(PIIJPHIAIMF);
				PNCDBAIHEDM.Write(MLKAKKNKDHA);
				PNCDBAIHEDM.Write(JEKPKGPMPIA);
				PNCDBAIHEDM.Write(EGNAJBKLJPP);
				PNCDBAIHEDM.Write(0u);
			}

			public static FIFJOHHOBNC DIIELFEDCEA(BinaryReader DGLFBLJMNOE)
			{
				FIFJOHHOBNC result = default;
				result.NLCEOGLCJCH = (MJFKPGPBKOM)DGLFBLJMNOE.ReadByte();
				result.PIIJPHIAIMF = DGLFBLJMNOE.ReadByte();
				result.MLKAKKNKDHA = DGLFBLJMNOE.ReadUInt16();
				result.JEKPKGPMPIA = DGLFBLJMNOE.ReadUInt32();
				result.EGNAJBKLJPP = DGLFBLJMNOE.ReadUInt32();
				DGLFBLJMNOE.ReadUInt32();
				return result;
			}
		}

		[CompilerGenerated]
		private Vector3 OOBMIGAAAFP__BackingField;

		[CompilerGenerated]
		private float FPPDFOCBEPF__BackingField;

		[CompilerGenerated]
		private int DEGDAMNIANO__BackingField;

		[CompilerGenerated]
		private int NBJAAJABHDI__BackingField;

		private ulong[] OLJPBGDCMGN;

		private FIFJOHHOBNC[] FIDFBDBPMDC;

		private byte[] HAAALKGGBLP;

		private float EBLPKOGDAJH;

		public Vector3 AHPKACMFPIE
		{
			[CompilerGenerated]
			get
			{
				return OOBMIGAAAFP__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				OOBMIGAAAFP__BackingField = value;
			}
		}

		public float IBLGOKEDGAF
		{
			[CompilerGenerated]
			get
			{
				return FPPDFOCBEPF__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				FPPDFOCBEPF__BackingField = value;
			}
		}

		public int GLKMHGICKOE
		{
			[CompilerGenerated]
			get
			{
				return DEGDAMNIANO__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				DEGDAMNIANO__BackingField = value;
			}
		}

		public int JKBHCGOHHGI
		{
			[CompilerGenerated]
			get
			{
				return NBJAAJABHDI__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				NBJAAJABHDI__BackingField = value;
			}
		}

		private static void OFBACGPBAPJ(byte[] JBPCIKBDLMP, int BPHHALPPCME, List<INNAIPOHIIK> IIELMBGCEBF)
		{
			int num = JBPCIKBDLMP[BPHHALPPCME];
			if (num <= 0)
			{
				return;
			}
			if (num > 3)
			{
				num = 3;
			}
			int num2 = BPHHALPPCME + 1;
			for (int i = 0; i < num; i++)
			{
				int gLHMOCMMKHD = MDCKHIHNABI(JBPCIKBDLMP, num2 + i * 6);
				int gMOGEMEMEIL = MDCKHIHNABI(JBPCIKBDLMP, num2 + i * 6 + 2);
				int num3 = MDCKHIHNABI(JBPCIKBDLMP, num2 + i * 6 + 4);
				if (num3 != 0)
				{
					IIELMBGCEBF.Add(new INNAIPOHIIK
					{
						GLHMOCMMKHD = gLHMOCMMKHD,
						GMOGEMEMEIL = gMOGEMEMEIL,
						IHCHOJFOAAJ = (ushort)num3
					});
				}
			}
		}

		public void KHIBFIDMFAD(int DLMOMJEANPO, int KJAADPMEAHO, List<INNAIPOHIIK> IIELMBGCEBF)
		{
			IIELMBGCEBF.Clear();
			if (NJKJNMIBNIE(DLMOMJEANPO, KJAADPMEAHO, out var JNCPKGECJPN))
			{
				OFBACGPBAPJ(HAAALKGGBLP, JNCPKGECJPN, IIELMBGCEBF);
			}
		}

		private static ushort AKIBPLHBHIN(byte[] JBPCIKBDLMP, int BPHHALPPCME, int FKOAPBBDHHM)
		{
			int num = JBPCIKBDLMP[BPHHALPPCME];
			if (num <= 0)
			{
				return 0;
			}
			if (num > 3)
			{
				num = 3;
			}
			ushort result = 0;
			int num2 = int.MinValue;
			int num3 = BPHHALPPCME + 1;
			for (int i = 0; i < num; i++)
			{
				ushort num4 = MDCKHIHNABI(JBPCIKBDLMP, num3 + i * 6);
				ushort num5 = MDCKHIHNABI(JBPCIKBDLMP, num3 + i * 6 + 2);
				ushort num6 = MDCKHIHNABI(JBPCIKBDLMP, num3 + i * 6 + 4);
				if (num6 != 0 && FKOAPBBDHHM >= num4 && FKOAPBBDHHM < num5 && num4 > num2)
				{
					num2 = num4;
					result = num6;
				}
			}
			return result;
		}

		public ushort BLPHMPLFDJN(int DLMOMJEANPO, int FKOAPBBDHHM, int KJAADPMEAHO)
		{
			if (!NJKJNMIBNIE(DLMOMJEANPO, KJAADPMEAHO, out var JNCPKGECJPN))
			{
				return 0;
			}
			return AKIBPLHBHIN(HAAALKGGBLP, JNCPKGECJPN, FKOAPBBDHHM);
		}

		public ushort BLPHMPLFDJN(Vector3 MJKKFAGFKPA)
		{
			Vector3 vector = MJKKFAGFKPA - AHPKACMFPIE;
			int dLMOMJEANPO = Mathf.FloorToInt(vector.x * EBLPKOGDAJH);
			int fKOAPBBDHHM = Mathf.FloorToInt(vector.y * EBLPKOGDAJH);
			int kJAADPMEAHO = Mathf.FloorToInt(vector.z * EBLPKOGDAJH);
			return BLPHMPLFDJN(dLMOMJEANPO, fKOAPBBDHHM, kJAADPMEAHO);
		}

		private bool NJKJNMIBNIE(FIFJOHHOBNC PBDFGMDJEEL, int HPFIIAAENEO, out int JNCPKGECJPN)
		{
			switch (PBDFGMDJEEL.NLCEOGLCJCH)
			{
			case MJFKPGPBKOM.ConstantPattern:
				JNCPKGECJPN = (int)PBDFGMDJEEL.JEKPKGPMPIA;
				return true;
			case MJFKPGPBKOM.DensePattern:
				JNCPKGECJPN = (int)PBDFGMDJEEL.JEKPKGPMPIA + HPFIIAAENEO * 19;
				return true;
			case MJFKPGPBKOM.Palette8:
			{
				int jEKPKGPMPIA2 = (int)PBDFGMDJEEL.JEKPKGPMPIA;
				int num5 = HAAALKGGBLP[jEKPKGPMPIA2];
				int num6 = jEKPKGPMPIA2 + 1;
				int num7 = num6 + num5 * 19;
				byte b2 = HAAALKGGBLP[num7 + HPFIIAAENEO];
				JNCPKGECJPN = num6 + b2 * 19;
				return true;
			}
			case MJFKPGPBKOM.Palette4:
			{
				int jEKPKGPMPIA = (int)PBDFGMDJEEL.JEKPKGPMPIA;
				int num = HAAALKGGBLP[jEKPKGPMPIA];
				int num2 = jEKPKGPMPIA + 1;
				int num3 = num2 + num * 19 + (HPFIIAAENEO >> 1);
				byte b = HAAALKGGBLP[num3];
				int num4 = (((HPFIIAAENEO & 1) == 0) ? (b & 0xF) : (b >> 4));
				JNCPKGECJPN = num2 + num4 * 19;
				return true;
			}
			default:
				JNCPKGECJPN = 0;
				return false;
			}
		}

		public static MDIGICMJLCP GKILCGJJCEM(string LJOKKHADJFE)
		{
			using FileStream iLNNHDBMNMF = File.OpenRead(LJOKKHADJFE);
			return GCBMCHOEPFE(iLNNHDBMNMF);
		}

		public static MDIGICMJLCP GCBMCHOEPFE(Stream ILNNHDBMNMF)
		{
			using BinaryReader binaryReader = new BinaryReader(ILNNHDBMNMF);
			if (binaryReader.ReadUInt32() != 826753619)
			{
				throw new InvalidDataException("Not a SBG1 file.");
			}
			ushort num = binaryReader.ReadUInt16();
			if (num != 2)
			{
				throw new InvalidDataException($"Unsupported version: {num}");
			}
			byte b = binaryReader.ReadByte();
			binaryReader.ReadByte();
			float num2 = binaryReader.ReadSingle();
			Vector3 iMBDBDFDNLH = new Vector3(binaryReader.ReadSingle(), binaryReader.ReadSingle(), binaryReader.ReadSingle());
			uint num3 = binaryReader.ReadUInt32();
			uint num4 = binaryReader.ReadUInt32();
			ulong[] array = new ulong[num3];
			for (int i = 0; i < num3; i++)
			{
				array[i] = binaryReader.ReadUInt64();
			}
			FIFJOHHOBNC[] array2 = new FIFJOHHOBNC[num3];
			for (int j = 0; j < num3; j++)
			{
				array2[j] = FIFJOHHOBNC.DIIELFEDCEA(binaryReader);
			}
			byte[] array3 = binaryReader.ReadBytes((int)num4);
			if (array3.Length != (int)num4)
			{
				throw new EndOfStreamException("Blob truncated.");
			}
			return new MDIGICMJLCP
			{
				AHPKACMFPIE = iMBDBDFDNLH,
				IBLGOKEDGAF = num2,
				JKBHCGOHHGI = b,
				GLKMHGICKOE = 1 << (int)b,
				EBLPKOGDAJH = 1f / num2,
				OLJPBGDCMGN = array,
				FIDFBDBPMDC = array2,
				HAAALKGGBLP = array3
			};
		}

		private static ushort MDCKHIHNABI(byte[] JBPCIKBDLMP, int BPHHALPPCME)
		{
			return (ushort)(JBPCIKBDLMP[BPHHALPPCME] | (JBPCIKBDLMP[BPHHALPPCME + 1] << 8));
		}

		public MDIGICMJLCP()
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

		private bool NJKJNMIBNIE(int DLMOMJEANPO, int KJAADPMEAHO, out int JNCPKGECJPN)
		{
			int nECKPKCEBJM = DLMOMJEANPO >> JKBHCGOHHGI;
			ulong value = AAONNMLKGDE(DMDHHKAKIGL: CCNMCPNKNCC(KJAADPMEAHO >> JKBHCGOHHGI), MDLJCPCEJCM: CCNMCPNKNCC(nECKPKCEBJM));
			int num = Array.BinarySearch(OLJPBGDCMGN, value);
			if (num < 0)
			{
				JNCPKGECJPN = 0;
				return false;
			}
			int num2 = DLMOMJEANPO & (GLKMHGICKOE - 1);
			int hPFIIAAENEO = (KJAADPMEAHO & (GLKMHGICKOE - 1)) * GLKMHGICKOE + num2;
			return NJKJNMIBNIE(FIDFBDBPMDC[num], hPFIIAAENEO, out JNCPKGECJPN);
		}

		public int IGPDKNCEPKI(Action<AMCMIILEIBG> AAPHJLMKHDC)
		{
			if (AAPHJLMKHDC == null || OLJPBGDCMGN == null || FIDFBDBPMDC == null || HAAALKGGBLP == null)
			{
				return 0;
			}
			int num = 0;
			List<INNAIPOHIIK> list = new List<INNAIPOHIIK>(3);
			for (int i = 0; i < OLJPBGDCMGN.Length; i++)
			{
				BMEHIENIECJ(OLJPBGDCMGN[i], out var MDLJCPCEJCM, out var DMDHHKAKIGL);
				int num2 = JFOAABGJPKJ(MDLJCPCEJCM) << JKBHCGOHHGI;
				int num3 = JFOAABGJPKJ(DMDHHKAKIGL) << JKBHCGOHHGI;
				FIFJOHHOBNC pBDFGMDJEEL = FIDFBDBPMDC[i];
				for (int j = 0; j < GLKMHGICKOE; j++)
				{
					for (int k = 0; k < GLKMHGICKOE; k++)
					{
						int hPFIIAAENEO = j * GLKMHGICKOE + k;
						if (!NJKJNMIBNIE(pBDFGMDJEEL, hPFIIAAENEO, out var JNCPKGECJPN))
						{
							continue;
						}
						list.Clear();
						OFBACGPBAPJ(HAAALKGGBLP, JNCPKGECJPN, list);
						for (int l = 0; l < list.Count; l++)
						{
							INNAIPOHIIK iNNAIPOHIIK = list.get_Item(l);
							if (iNNAIPOHIIK.IHCHOJFOAAJ != 0)
							{
								int num4 = num2 + k;
								int num5 = num3 + j;
								AAPHJLMKHDC(new AMCMIILEIBG
								{
									OEKBDIEELED = new Vector3(AHPKACMFPIE.x + ((float)num4 + 0.5f) * IBLGOKEDGAF, AHPKACMFPIE.y + (float)(iNNAIPOHIIK.GLHMOCMMKHD + iNNAIPOHIIK.GMOGEMEMEIL) * 0.5f * IBLGOKEDGAF, AHPKACMFPIE.z + ((float)num5 + 0.5f) * IBLGOKEDGAF),
									MICLJJNHJEA = new Vector3(IBLGOKEDGAF, (float)(iNNAIPOHIIK.GMOGEMEMEIL - iNNAIPOHIIK.GLHMOCMMKHD) * IBLGOKEDGAF, IBLGOKEDGAF),
									GHAONLKPBGJ = iNNAIPOHIIK.IHCHOJFOAAJ
								});
								num++;
							}
						}
					}
				}
			}
			return num;
		}

		public void Dispose()
		{
			OLJPBGDCMGN = null;
			FIDFBDBPMDC = null;
			HAAALKGGBLP = null;
		}
	}

	private struct NDLEEMHLPNJ : IEquatable<NDLEEMHLPNJ>
	{
		public byte PLOJGEPEHHL;

		public ushort PKOADKJKGLN;

		public ushort GEMFDICKGIG;

		public ushort IFOLFMMCCKO;

		public ushort MFBIDAKBHHG;

		public ushort IMHCAHPDJOP;

		public ushort FPOMNEOBOPN;

		public ushort AMABHCHOECP;

		public ushort IHFGGCACAJI;

		public ushort FHAPFFIBNLJ;

		public bool ACICCCDGLIF => PLOJGEPEHHL == 0;

		private static void IJNCKKMFNFL(BinaryWriter PNCDBAIHEDM, ushort GLHMOCMMKHD, ushort GMOGEMEMEIL, ushort IHCHOJFOAAJ)
		{
			PNCDBAIHEDM.Write(GLHMOCMMKHD);
			PNCDBAIHEDM.Write(GMOGEMEMEIL);
			PNCDBAIHEDM.Write(IHCHOJFOAAJ);
		}

		public bool Equals(NDLEEMHLPNJ FAGMGGJEEDO)
		{
			if (PLOJGEPEHHL == FAGMGGJEEDO.PLOJGEPEHHL && PKOADKJKGLN == FAGMGGJEEDO.PKOADKJKGLN && GEMFDICKGIG == FAGMGGJEEDO.GEMFDICKGIG && IFOLFMMCCKO == FAGMGGJEEDO.IFOLFMMCCKO && MFBIDAKBHHG == FAGMGGJEEDO.MFBIDAKBHHG && IMHCAHPDJOP == FAGMGGJEEDO.IMHCAHPDJOP && FPOMNEOBOPN == FAGMGGJEEDO.FPOMNEOBOPN && AMABHCHOECP == FAGMGGJEEDO.AMABHCHOECP && IHFGGCACAJI == FAGMGGJEEDO.IHFGGCACAJI)
			{
				return FHAPFFIBNLJ == FAGMGGJEEDO.FHAPFFIBNLJ;
			}
			return false;
		}

		public void EBMGNINDDLD(BinaryWriter PNCDBAIHEDM)
		{
			PNCDBAIHEDM.Write(PLOJGEPEHHL);
			IJNCKKMFNFL(PNCDBAIHEDM, PKOADKJKGLN, GEMFDICKGIG, IFOLFMMCCKO);
			IJNCKKMFNFL(PNCDBAIHEDM, MFBIDAKBHHG, IMHCAHPDJOP, FPOMNEOBOPN);
			IJNCKKMFNFL(PNCDBAIHEDM, AMABHCHOECP, IHFGGCACAJI, FHAPFFIBNLJ);
		}

		public override int GetHashCode()
		{
			return ((((((((PLOJGEPEHHL * 31 + PKOADKJKGLN) * 31 + GEMFDICKGIG) * 31 + IFOLFMMCCKO) * 31 + MFBIDAKBHHG) * 31 + IMHCAHPDJOP) * 31 + FPOMNEOBOPN) * 31 + AMABHCHOECP) * 31 + IHFGGCACAJI) * 31 + FHAPFFIBNLJ;
		}

		public override bool Equals(object BPNAMLNEDMJ)
		{
			if (BPNAMLNEDMJ is NDLEEMHLPNJ fAGMGGJEEDO)
			{
				return Equals(fAGMGGJEEDO);
			}
			return false;
		}
	}

	private sealed class BMALLEEHHPM
	{
		private readonly Dictionary<int, NDLEEMHLPNJ> HDBJHBOHDDL;

		public void FEFCMDCNIAL(int HPFIIAAENEO, NDLEEMHLPNJ PDHMIFOADMN)
		{
			HDBJHBOHDDL.set_Item(HPFIIAAENEO, PDHMIFOADMN);
		}

		public void MOOIIAMCINF(NDLEEMHLPNJ[] BPBHOKJBOCG)
		{
			foreach (KeyValuePair<int, NDLEEMHLPNJ> item in HDBJHBOHDDL)
			{
				BPBHOKJBOCG[item.Key] = item.Value;
			}
		}

		public BMALLEEHHPM(int FBJPOBCMIHH)
		{
			HDBJHBOHDDL = new Dictionary<int, NDLEEMHLPNJ>(64);
		}
	}

	private struct PHDHEKONCCG
	{
		public MJFKPGPBKOM NLCEOGLCJCH;

		public byte PIIJPHIAIMF;

		public uint JEKPKGPMPIA;

		public uint EGNAJBKLJPP;

		public void KKOFLOEDLCF(BinaryWriter PNCDBAIHEDM)
		{
			PNCDBAIHEDM.Write((byte)NLCEOGLCJCH);
			PNCDBAIHEDM.Write(PIIJPHIAIMF);
			PNCDBAIHEDM.Write((ushort)0);
			PNCDBAIHEDM.Write(JEKPKGPMPIA);
			PNCDBAIHEDM.Write(EGNAJBKLJPP);
			PNCDBAIHEDM.Write(0u);
		}
	}

	private const int DJJEKPOFOGB = 3;

	private const int HCFLPLHPDLA = 6;

	private const int FMDLHIAIJEI = 19;

	public static void OMGMPIJKGGC(IReadOnlyList<BEKIHCGNHKJ> DOLAENHIDMG, string ELLJJMPMOEK, Vector3 MAKJGHNHHAL, float HDBCABHPAEI, int BECPOMNNJOI = 16, int MEPCJANFDBI = 1, int AMGOOCGDNFI = 2, int MAAFLGFBGFF = 3)
	{
		if (BECPOMNNJOI <= 0 || (BECPOMNNJOI & (BECPOMNNJOI - 1)) != 0)
		{
			throw new ArgumentException("leafSizePow2 must be power of two (8/16/32...).");
		}
		if (MAAFLGFBGFF <= 0)
		{
			MAAFLGFBGFF = 1;
		}
		if (MAAFLGFBGFF > 3)
		{
			MAAFLGFBGFF = 3;
		}
		if (AMGOOCGDNFI <= 0)
		{
			AMGOOCGDNFI = 1;
		}
		if (MEPCJANFDBI < 0)
		{
			MEPCJANFDBI = 0;
		}
		int num = CFPPHNAKPIL(BECPOMNNJOI);
		int num2 = BECPOMNNJOI * BECPOMNNJOI;
		Dictionary<ulong, Dictionary<int, ushort>> dictionary = new Dictionary<ulong, Dictionary<int, ushort>>(Math.Max(16, DOLAENHIDMG.Count / 16));
		for (int i = 0; i < DOLAENHIDMG.Count; i++)
		{
			BEKIHCGNHKJ bEKIHCGNHKJ = DOLAENHIDMG.get_Item(i);
			if (bEKIHCGNHKJ.BJHIGAPDGBP != 0)
			{
				int x = bEKIHCGNHKJ.EEJNLLGBBKL.x;
				int y = bEKIHCGNHKJ.EEJNLLGBBKL.y;
				int z = bEKIHCGNHKJ.EEJNLLGBBKL.z;
				ulong key = KNKMCHFNGGN(x, z);
				if (!dictionary.TryGetValue(key, out var value))
				{
					value = new Dictionary<int, ushort>(8);
					dictionary.Add(key, value);
				}
				value.set_Item(y, bEKIHCGNHKJ.BJHIGAPDGBP);
			}
		}
		Dictionary<ulong, BMALLEEHHPM> dictionary2 = new Dictionary<ulong, BMALLEEHHPM>(Math.Max(16, dictionary.Count / 64));
		foreach (KeyValuePair<ulong, Dictionary<int, ushort>> item in dictionary)
		{
			KMPKEMMACEH(item.Key, out var MDLJCPCEJCM, out var DMDHHKAKIGL);
			NDLEEMHLPNJ pDHMIFOADMN = BHDMFGJLOFE(item.Value, MEPCJANFDBI, AMGOOCGDNFI, MAAFLGFBGFF);
			if (pDHMIFOADMN.PLOJGEPEHHL != 0)
			{
				int nECKPKCEBJM = MDLJCPCEJCM >> num;
				ulong key2 = AAONNMLKGDE(DMDHHKAKIGL: CCNMCPNKNCC(DMDHHKAKIGL >> num), MDLJCPCEJCM: CCNMCPNKNCC(nECKPKCEBJM));
				if (!dictionary2.TryGetValue(key2, out var value2))
				{
					value2 = new BMALLEEHHPM(BECPOMNNJOI);
					dictionary2.Add(key2, value2);
				}
				int num3 = MDLJCPCEJCM & (BECPOMNNJOI - 1);
				int hPFIIAAENEO = (DMDHHKAKIGL & (BECPOMNNJOI - 1)) * BECPOMNNJOI + num3;
				value2.FEFCMDCNIAL(hPFIIAAENEO, pDHMIFOADMN);
			}
		}
		if (dictionary2.Count == 0)
		{
			throw new InvalidOperationException("No non-empty leaves were produced.");
		}
		ulong[] array = new ulong[dictionary2.Count];
		dictionary2.Keys.CopyTo(array, 0);
		Array.Sort(array);
		List<PHDHEKONCCG> list = new List<PHDHEKONCCG>(array.Length);
		using MemoryStream memoryStream = new MemoryStream(array.Length * 64);
		using BinaryWriter bCIMBKNOGOL = new BinaryWriter(memoryStream);
		NDLEEMHLPNJ[] array2 = new NDLEEMHLPNJ[num2];
		foreach (ulong key3 in array)
		{
			BMALLEEHHPM bMALLEEHHPM = dictionary2.get_Item(key3);
			for (int k = 0; k < num2; k++)
			{
				array2[k] = default;
			}
			bMALLEEHHPM.MOOIIAMCINF(array2);
			JAMKCCCJCDL(array2, num2, bCIMBKNOGOL, out var PAPJDGEPNMB, out var BCOOEJIGOLE, out var EMHMBNNJJIH, out var FEDPHEGPKGJ);
			list.Add(new PHDHEKONCCG
			{
				NLCEOGLCJCH = PAPJDGEPNMB,
				PIIJPHIAIMF = BCOOEJIGOLE,
				JEKPKGPMPIA = EMHMBNNJJIH,
				EGNAJBKLJPP = FEDPHEGPKGJ
			});
		}
		byte[] array3 = memoryStream.ToArray();
		using FileStream output = File.Create(ELLJJMPMOEK);
		using BinaryWriter binaryWriter = new BinaryWriter(output);
		binaryWriter.Write(826753619u);
		binaryWriter.Write((ushort)2);
		binaryWriter.Write((byte)num);
		binaryWriter.Write((byte)0);
		binaryWriter.Write(HDBCABHPAEI);
		binaryWriter.Write(MAKJGHNHHAL.x);
		binaryWriter.Write(MAKJGHNHHAL.y);
		binaryWriter.Write(MAKJGHNHHAL.z);
		binaryWriter.Write((uint)array.Length);
		binaryWriter.Write((uint)array3.Length);
		for (int l = 0; l < array.Length; l++)
		{
			binaryWriter.Write(array[l]);
		}
		for (int m = 0; m < list.Count; m++)
		{
			list.get_Item(m).KKOFLOEDLCF(binaryWriter);
		}
		binaryWriter.Write(array3);
	}

	private static ulong AAONNMLKGDE(uint MDLJCPCEJCM, uint DMDHHKAKIGL)
	{
		MDLJCPCEJCM &= 0x7FFFFFFF;
		DMDHHKAKIGL &= 0x7FFFFFFF;
		return FIPJMCGLMFO(MDLJCPCEJCM) | (FIPJMCGLMFO(DMDHHKAKIGL) << 1);
	}

	private static ulong KNKMCHFNGGN(int MDLJCPCEJCM, int DMDHHKAKIGL)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Invalid branch target*/;
	}

	private static void BMEHIENIECJ(ulong IMBDBDFDNLH, out uint MDLJCPCEJCM, out uint DMDHHKAKIGL)
	{
		MDLJCPCEJCM = OGHHAJGKHEC(IMBDBDFDNLH);
		DMDHHKAKIGL = OGHHAJGKHEC(IMBDBDFDNLH >> 1);
	}

	private static uint CCNMCPNKNCC(int NECKPKCEBJM)
	{
		return (uint)((NECKPKCEBJM << 1) ^ (NECKPKCEBJM >> 31));
	}

	private static void HLDJGOLMILO(NDLEEMHLPNJ[] BPBHOKJBOCG, int IJGKMDJPCPM, Dictionary<NDLEEMHLPNJ, int> FJNACKDBHIM, BinaryWriter PNCDBAIHEDM, out MJFKPGPBKOM PAPJDGEPNMB, out byte BCOOEJIGOLE, out uint EMHMBNNJJIH, out uint FEDPHEGPKGJ)
	{
		PAPJDGEPNMB = MJFKPGPBKOM.Palette4;
		int count = FJNACKDBHIM.Count;
		NDLEEMHLPNJ[] array = new NDLEEMHLPNJ[count];
		foreach (KeyValuePair<NDLEEMHLPNJ, int> item in FJNACKDBHIM)
		{
			array[item.Value] = item.Key;
		}
		EMHMBNNJJIH = (uint)PNCDBAIHEDM.BaseStream.Position;
		PNCDBAIHEDM.Write((byte)count);
		for (int i = 0; i < count; i++)
		{
			array[i].EBMGNINDDLD(PNCDBAIHEDM);
		}
		for (int j = 0; j < IJGKMDJPCPM; j += 2)
		{
			int num = FJNACKDBHIM.get_Item(BPBHOKJBOCG[j]) & 0xF;
			int num2 = ((j + 1 < IJGKMDJPCPM) ? (FJNACKDBHIM.get_Item(BPBHOKJBOCG[j + 1]) & 0xF) : 0);
			PNCDBAIHEDM.Write((byte)(num | (num2 << 4)));
		}
		FEDPHEGPKGJ = (uint)(int)PNCDBAIHEDM.BaseStream.Position - EMHMBNNJJIH;
		BCOOEJIGOLE = (byte)count;
	}

	private static void JAMKCCCJCDL(NDLEEMHLPNJ[] BPBHOKJBOCG, int IJGKMDJPCPM, BinaryWriter BCIMBKNOGOL, out MJFKPGPBKOM PAPJDGEPNMB, out byte BCOOEJIGOLE, out uint EMHMBNNJJIH, out uint FEDPHEGPKGJ)
	{
		bool flag = false;
		for (int i = 0; i < IJGKMDJPCPM; i++)
		{
			if (!BPBHOKJBOCG[i].ACICCCDGLIF)
			{
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			PAPJDGEPNMB = MJFKPGPBKOM.ConstantPattern;
			BCOOEJIGOLE = 0;
			EMHMBNNJJIH = (uint)BCIMBKNOGOL.BaseStream.Position;
			default(NDLEEMHLPNJ).EBMGNINDDLD(BCIMBKNOGOL);
			FEDPHEGPKGJ = 19u;
			return;
		}
		NDLEEMHLPNJ fAGMGGJEEDO = BPBHOKJBOCG[0];
		bool flag2 = true;
		for (int j = 1; j < IJGKMDJPCPM; j++)
		{
			if (!BPBHOKJBOCG[j].Equals(fAGMGGJEEDO))
			{
				flag2 = false;
				break;
			}
		}
		if (flag2)
		{
			PAPJDGEPNMB = MJFKPGPBKOM.ConstantPattern;
			BCOOEJIGOLE = 0;
			EMHMBNNJJIH = (uint)BCIMBKNOGOL.BaseStream.Position;
			fAGMGGJEEDO.EBMGNINDDLD(BCIMBKNOGOL);
			FEDPHEGPKGJ = 19u;
			return;
		}
		Dictionary<NDLEEMHLPNJ, int> dictionary = new Dictionary<NDLEEMHLPNJ, int>(16);
		for (int k = 0; k < IJGKMDJPCPM; k++)
		{
			NDLEEMHLPNJ key = BPBHOKJBOCG[k];
			if (!dictionary.ContainsKey(key))
			{
				if (dictionary.Count >= 256)
				{
					break;
				}
				dictionary.set_Item(key, dictionary.Count);
			}
		}
		int count = dictionary.Count;
		int num = IJGKMDJPCPM * 19;
		int num2 = ((count <= 256) ? (1 + count * 19 + IJGKMDJPCPM) : int.MaxValue);
		int num3 = ((count <= 16) ? (1 + count * 19 + (IJGKMDJPCPM + 1 >> 1)) : int.MaxValue);
		bool flag3 = count <= 16 && num3 < num;
		bool flag4 = count <= 256 && num2 < num;
		if (flag3 | flag4)
		{
			if (flag3 && num3 <= num2)
			{
				HLDJGOLMILO(BPBHOKJBOCG, IJGKMDJPCPM, dictionary, BCIMBKNOGOL, out PAPJDGEPNMB, out BCOOEJIGOLE, out EMHMBNNJJIH, out FEDPHEGPKGJ);
			}
			else
			{
				FMLJLJIMKPK(BPBHOKJBOCG, IJGKMDJPCPM, dictionary, BCIMBKNOGOL, out PAPJDGEPNMB, out BCOOEJIGOLE, out EMHMBNNJJIH, out FEDPHEGPKGJ);
			}
			return;
		}
		PAPJDGEPNMB = MJFKPGPBKOM.DensePattern;
		BCOOEJIGOLE = 0;
		EMHMBNNJJIH = (uint)BCIMBKNOGOL.BaseStream.Position;
		for (int l = 0; l < IJGKMDJPCPM; l++)
		{
			BPBHOKJBOCG[l].EBMGNINDDLD(BCIMBKNOGOL);
		}
		FEDPHEGPKGJ = (uint)(int)BCIMBKNOGOL.BaseStream.Position - EMHMBNNJJIH;
	}

	private static int CFPPHNAKPIL(int NECKPKCEBJM)
	{
		int i;
		for (i = 0; 1 << i != NECKPKCEBJM; i++)
		{
		}
		return i;
	}

	private static ulong FIPJMCGLMFO(uint NECKPKCEBJM)
	{
		ulong num = NECKPKCEBJM;
		ulong num2 = (num | (num << 16)) & 0xFFFF0000FFFFL;
		ulong num3 = (num2 | (num2 << 8)) & 0xFF00FF00FF00FFL;
		ulong num4 = (num3 | (num3 << 4)) & 0xF0F0F0F0F0F0F0FL;
		ulong num5 = (num4 | (num4 << 2)) & 0x3333333333333333L;
		return (num5 | (num5 << 1)) & 0x5555555555555555L;
	}

	private static void FMLJLJIMKPK(NDLEEMHLPNJ[] BPBHOKJBOCG, int IJGKMDJPCPM, Dictionary<NDLEEMHLPNJ, int> FJNACKDBHIM, BinaryWriter PNCDBAIHEDM, out MJFKPGPBKOM PAPJDGEPNMB, out byte BCOOEJIGOLE, out uint EMHMBNNJJIH, out uint FEDPHEGPKGJ)
	{
		PAPJDGEPNMB = MJFKPGPBKOM.Palette8;
		int count = FJNACKDBHIM.Count;
		NDLEEMHLPNJ[] array = new NDLEEMHLPNJ[count];
		foreach (KeyValuePair<NDLEEMHLPNJ, int> item in FJNACKDBHIM)
		{
			array[item.Value] = item.Key;
		}
		EMHMBNNJJIH = (uint)PNCDBAIHEDM.BaseStream.Position;
		PNCDBAIHEDM.Write((byte)count);
		for (int i = 0; i < count; i++)
		{
			array[i].EBMGNINDDLD(PNCDBAIHEDM);
		}
		for (int j = 0; j < IJGKMDJPCPM; j++)
		{
			int num = FJNACKDBHIM.get_Item(BPBHOKJBOCG[j]);
			PNCDBAIHEDM.Write((byte)num);
		}
		FEDPHEGPKGJ = (uint)(int)PNCDBAIHEDM.BaseStream.Position - EMHMBNNJJIH;
		BCOOEJIGOLE = (byte)count;
	}

	private static int JFOAABGJPKJ(uint IMBDBDFDNLH)
	{
		return (int)((IMBDBDFDNLH >> 1) ^ (0 - (IMBDBDFDNLH & 1)));
	}

	private static NDLEEMHLPNJ BHDMFGJLOFE(Dictionary<int, ushort> KHNMNBDAPGO, int MEPCJANFDBI, int AMGOOCGDNFI, int MAAFLGFBGFF)
	{
		if (KHNMNBDAPGO == null || KHNMNBDAPGO.Count == 0)
		{
			return default;
		}
		int count = KHNMNBDAPGO.Count;
		int[] array = new int[count];
		int num = 0;
		foreach (KeyValuePair<int, ushort> item8 in KHNMNBDAPGO)
		{
			array[num++] = item8.Key;
		}
		Array.Sort(array);
		List<(int, int, ushort)> list = new List<(int, int, ushort)>(Math.Min(8, count));
		int num2 = array[0];
		int num3 = num2 + 1;
		ushort num4 = KHNMNBDAPGO.get_Item(array[0]);
		for (int i = 1; i < array.Length; i++)
		{
			int num5 = array[i];
			ushort num6 = KHNMNBDAPGO.get_Item(num5);
			if (num6 == num4 && num5 == num3)
			{
				num3++;
				continue;
			}
			if (num4 != 0)
			{
				list.Add((num2, num3, num4));
			}
			num2 = num5;
			num3 = num5 + 1;
			num4 = num6;
		}
		if (num4 != 0)
		{
			list.Add((num2, num3, num4));
		}
		if (list.Count == 0)
		{
			return default;
		}
		for (int j = 0; j < list.Count; j++)
		{
			(int, int, ushort) tuple = list.get_Item(j);
			int item = Math.Max(0, tuple.Item1 - MEPCJANFDBI);
			int item2 = tuple.Item2 + MEPCJANFDBI;
			list.set_Item(j, (item, item2, tuple.Item3));
		}
		list.Sort(((int yMin, int yMax, ushort id) a, (int yMin, int yMax, ushort id) b) => a.yMin.CompareTo(b.yMin));
		List<(int, int, ushort)> list2 = new List<(int, int, ushort)>(list.Count);
		for (int num7 = 0; num7 < list.Count; num7++)
		{
			(int, int, ushort) item3 = list.get_Item(num7);
			if (list2.Count == 0)
			{
				list2.Add(item3);
				continue;
			}
			(int, int, ushort) tuple2 = list2.get_Item(list2.Count - 1);
			if (tuple2.Item3 == item3.Item3 && item3.Item1 <= tuple2.Item2)
			{
				int item4 = Math.Max(tuple2.Item2, item3.Item2);
				list2.set_Item(list2.Count - 1, (tuple2.Item1, item4, tuple2.Item3));
			}
			else
			{
				list2.Add(item3);
			}
		}
		for (int num8 = 0; num8 < list2.Count; num8++)
		{
			(int, int, ushort) tuple3 = list2.get_Item(num8);
			int val = tuple3.Item1 / AMGOOCGDNFI * AMGOOCGDNFI;
			int val2 = (tuple3.Item2 + AMGOOCGDNFI - 1) / AMGOOCGDNFI * AMGOOCGDNFI;
			list2.set_Item(num8, (Math.Max(0, val), Math.Max(0, val2), tuple3.Item3));
		}
		list2.Sort(((int yMin, int yMax, ushort id) a, (int yMin, int yMax, ushort id) b) => a.yMin.CompareTo(b.yMin));
		List<(int, int, ushort)> list3 = new List<(int, int, ushort)>(list2.Count);
		for (int num9 = 0; num9 < list2.Count; num9++)
		{
			(int, int, ushort) item5 = list2.get_Item(num9);
			if (list3.Count == 0)
			{
				list3.Add(item5);
				continue;
			}
			(int, int, ushort) tuple4 = list3.get_Item(list3.Count - 1);
			if (tuple4.Item3 == item5.Item3 && item5.Item1 <= tuple4.Item2)
			{
				int item6 = Math.Max(tuple4.Item2, item5.Item2);
				list3.set_Item(list3.Count - 1, (tuple4.Item1, item6, tuple4.Item3));
			}
			else
			{
				list3.Add(item5);
			}
		}
		if (list3.Count > MAAFLGFBGFF)
		{
			list3.Sort(((int yMin, int yMax, ushort id) a, (int yMin, int yMax, ushort id) b) => (b.yMax - b.yMin).CompareTo(a.yMax - a.yMin));
			list3.RemoveRange(MAAFLGFBGFF, list3.Count - MAAFLGFBGFF);
			list3.Sort(((int yMin, int yMax, ushort id) a, (int yMin, int yMax, ushort id) b) => a.yMin.CompareTo(b.yMin));
		}
		NDLEEMHLPNJ result = new NDLEEMHLPNJ
		{
			PLOJGEPEHHL = (byte)Math.Min(3, list3.Count)
		};
		for (int num10 = 0; num10 < result.PLOJGEPEHHL; num10++)
		{
			(int, int, ushort) tuple5 = list3.get_Item(num10);
			ushort num11 = (ushort)Mathf.Clamp(tuple5.Item1, 0, 65535);
			ushort num12 = (ushort)Mathf.Clamp(tuple5.Item2, 0, 65535);
			ushort item7 = tuple5.Item3;
			switch (num10)
			{
			case 0:
				result.PKOADKJKGLN = num11;
				result.GEMFDICKGIG = num12;
				result.IFOLFMMCCKO = item7;
				break;
			case 1:
				result.MFBIDAKBHHG = num11;
				result.IMHCAHPDJOP = num12;
				result.FPOMNEOBOPN = item7;
				break;
			default:
				result.AMABHCHOECP = num11;
				result.IHFGGCACAJI = num12;
				result.FHAPFFIBNLJ = item7;
				break;
			}
		}
		return result;
	}

	private static uint OGHHAJGKHEC(ulong IMBDBDFDNLH)
	{
		IMBDBDFDNLH &= 0x5555555555555555L;
		IMBDBDFDNLH = (IMBDBDFDNLH ^ (IMBDBDFDNLH >> 1)) & 0x3333333333333333L;
		IMBDBDFDNLH = (IMBDBDFDNLH ^ (IMBDBDFDNLH >> 2)) & 0xF0F0F0F0F0F0F0FL;
		IMBDBDFDNLH = (IMBDBDFDNLH ^ (IMBDBDFDNLH >> 4)) & 0xFF00FF00FF00FFL;
		IMBDBDFDNLH = (IMBDBDFDNLH ^ (IMBDBDFDNLH >> 8)) & 0xFFFF0000FFFFL;
		IMBDBDFDNLH = (IMBDBDFDNLH ^ (IMBDBDFDNLH >> 16)) & 0xFFFFFFFFu;
		return (uint)((int)IMBDBDFDNLH & 0x7FFFFFFF);
	}

	private static void KMPKEMMACEH(ulong BEHMKEPMCJI, out int MDLJCPCEJCM, out int DMDHHKAKIGL)
	{
		MDLJCPCEJCM = (int)(BEHMKEPMCJI >> 32);
		DMDHHKAKIGL = (int)BEHMKEPMCJI;
	}
}
