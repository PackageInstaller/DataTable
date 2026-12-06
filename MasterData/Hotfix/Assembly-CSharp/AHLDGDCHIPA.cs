using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using CommonFrameWork;
using Framework.Runtime;
using GF2.Battle;
using LogEngine;
using Sirenix.Utilities;
using Unity.Profiling;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.AddressableAssets.ResourceLocators;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.ResourceManagement.ResourceLocations;
using UnityEngine.ResourceManagement.ResourceProviders;
using UnityEngine.SceneManagement;

[LCKEAHJOPBF(ONHPIAFNBKA.No)]
public class AHLDGDCHIPA : global::MMAJNENNFBA<AHLDGDCHIPA>, global::DBLDMAKHLAP<string>
{
	private abstract class BCPLLPCFNAE
	{
		private class MEKMDMOKJLJ : GBLKJKDGILJ
		{
			private BCPLLPCFNAE IPPFFNFFHBH;

			private static Dictionary<string, Dictionary<string, bool>> DNEOAANOIKA;

			static MEKMDMOKJLJ()
			{
				DNEOAANOIKA = new Dictionary<string, Dictionary<string, bool>>();
				string key = "assets-artsresource-scene-slg";
				DNEOAANOIKA.Add(key, new Dictionary<string, bool>());
				DNEOAANOIKA.get_Item(key).Add("assets-artsresource-scene-slg_", value: true);
				DNEOAANOIKA.get_Item(key).Add("assets-shaderlab.ab", value: true);
				DNEOAANOIKA.get_Item(key).Add("assets-artsresource-scene-slg", value: true);
				key = "assets-artsresource-scene-slg_";
				DNEOAANOIKA.Add(key, new Dictionary<string, bool>());
				DNEOAANOIKA.get_Item(key).Add("assets-artsresource-scene-slg_", value: true);
				DNEOAANOIKA.get_Item(key).Add("assets-shaderlab.ab", value: true);
				DNEOAANOIKA.get_Item(key).Add("assets-artsresource-scene-slg", value: true);
			}

			public MEKMDMOKJLJ(BCPLLPCFNAE IPIEDFJMGHB)
			{
				IPPFFNFFHBH = IPIEDFJMGHB;
			}

			public bool DMHPCDPNLDH(string BLGBDLJPMIG, string AIAFJJENNMK)
			{
				if (BLGBDLJPMIG == "code-load")
				{
					return true;
				}
				if (!IPPFFNFFHBH.KHCJPIDLJMI.TryGetValue(BLGBDLJPMIG, out var value) || !IPPFFNFFHBH.KHCJPIDLJMI.TryGetValue(AIAFJJENNMK, out var value2))
				{
					return true;
				}
				bool flag = false;
				foreach (KeyValuePair<string, Dictionary<string, bool>> item in DNEOAANOIKA)
				{
					if (!value.MDNOLOFKLBL.Contains(item.Key))
					{
						continue;
					}
					flag = true;
					foreach (KeyValuePair<string, bool> item2 in item.Value)
					{
						if (value2.MDNOLOFKLBL.Contains(item2.Key))
						{
							return true;
						}
					}
				}
				return !flag;
			}
		}

		private class NBJFLOMLIEJ : GBLKJKDGILJ
		{
			private Dictionary<string, bool> MOCJAKDHMPI = new Dictionary<string, bool>();

			private BCPLLPCFNAE IPPFFNFFHBH;

			public bool DMHPCDPNLDH(string BLGBDLJPMIG, string AIAFJJENNMK)
			{
				bool value = DPKCAICCJPL(BLGBDLJPMIG, AIAFJJENNMK);
				if (value && !MOCJAKDHMPI.TryGetValue(AIAFJJENNMK, out value))
				{
					value = CBKDHGJFKLH(AIAFJJENNMK);
					MOCJAKDHMPI.Add(AIAFJJENNMK, value);
				}
				if (value)
				{
					value = IGDOGKPGALD(AIAFJJENNMK);
				}
				return true;
			}

			private bool CBKDHGJFKLH(string AIAFJJENNMK)
			{
				if (!IPPFFNFFHBH.KHCJPIDLJMI.TryGetValue(AIAFJJENNMK, out var value))
				{
					return true;
				}
				long num = KPLPHLOODND.BOBGHFFKMCI(value.MDNOLOFKLBL);
				if ((num & KPLPHLOODND.OBBEAFEFFJJ) != 0L)
				{
					return false;
				}
				if (value.EFFDGLOMCCH.Count == 0)
				{
					IPPFFNFFHBH.NHGKFKKGIMH(AIAFJJENNMK, value.EFFDGLOMCCH);
				}
				num |= KPLPHLOODND.KCOKAOCELHO | KPLPHLOODND.BILELEMKBFO;
				bool result = true;
				foreach (string item in value.EFFDGLOMCCH)
				{
					if (IPPFFNFFHBH.KHCJPIDLJMI.ContainsKey(item))
					{
						long num2 = KPLPHLOODND.BOBGHFFKMCI(IPPFFNFFHBH.KHCJPIDLJMI.get_Item(item).MDNOLOFKLBL);
						if ((num2 & KPLPHLOODND.OBBEAFEFFJJ) != 0L || (num2 & num) == 0L)
						{
							result = false;
						}
					}
				}
				return result;
			}

			private bool DPKCAICCJPL(string BLNFLOBAAFF, string AIAFJJENNMK)
			{
				if (!IPPFFNFFHBH.KHCJPIDLJMI.TryGetValue(AIAFJJENNMK, out var value))
				{
					return true;
				}
				long num = KPLPHLOODND.BOBGHFFKMCI(value.MDNOLOFKLBL);
				if (BLNFLOBAAFF == "code-load" && (num & (KPLPHLOODND.BILELEMKBFO | KPLPHLOODND.OBBEAFEFFJJ)) != 0L)
				{
					return false;
				}
				return true;
			}

			private bool IGDOGKPGALD(string AIAFJJENNMK)
			{
				if (!IPPFFNFFHBH.KHCJPIDLJMI.TryGetValue(AIAFJJENNMK, out var value))
				{
					return true;
				}
				long num = KPLPHLOODND.BOBGHFFKMCI(value.MDNOLOFKLBL);
				if (!KPLPHLOODND.JKACDGFDBCG(out var _, out var EPKAPFGDHLC))
				{
					return true;
				}
				EPKAPFGDHLC |= KPLPHLOODND.KCOKAOCELHO;
				EPKAPFGDHLC |= KPLPHLOODND.BILELEMKBFO;
				if ((num & KPLPHLOODND.OBBEAFEFFJJ) != 0L || (EPKAPFGDHLC & KPLPHLOODND.OBBEAFEFFJJ) != 0L || (num & EPKAPFGDHLC) == 0L)
				{
					return false;
				}
				return true;
			}

			public NBJFLOMLIEJ(BCPLLPCFNAE IPIEDFJMGHB)
			{
				IPPFFNFFHBH = IPIEDFJMGHB;
			}
		}

		private LinkedList<GBLKJKDGILJ> HPEPIPJOEHL = new LinkedList<GBLKJKDGILJ>();

		private Dictionary<string, MODLDECJDDG.KIKNLHLOCCK.LPEIECAFMGD> KHCJPIDLJMI = new Dictionary<string, MODLDECJDDG.KIKNLHLOCCK.LPEIECAFMGD>(0);

		public bool DMHPCDPNLDH(string BLGBDLJPMIG, string AIAFJJENNMK)
		{
			foreach (GBLKJKDGILJ item in HPEPIPJOEHL)
			{
				if (!item.DMHPCDPNLDH(BLGBDLJPMIG, AIAFJJENNMK))
				{
					return false;
				}
			}
			return true;
		}

		protected void DDLJNGKOMHO(IEnumerable<MODLDECJDDG.KIKNLHLOCCK.LPEIECAFMGD> NAGFEDPEBIM)
		{
			foreach (MODLDECJDDG.KIKNLHLOCCK.LPEIECAFMGD item in NAGFEDPEBIM)
			{
				KHCJPIDLJMI.Add(item.BELCOBHJFPH, item);
			}
		}

		protected abstract void NHGKFKKGIMH(string AIAFJJENNMK, ICollection<string> PLDNADKNAIA);

		protected void BDPJFJICHCJ()
		{
		}
	}

	internal class CPFJAFCCFLP : JEDMIKIIJHJ
	{
		internal class ALGLJDDAEGI
		{
			private interface MKLIMNBLCFH
			{
				bool LLKAKAJIBJA { get; }

				int OCIIBHFEGMF { get; }

				long OCIPEFDNGOB();

				void FJHOBBDJDBP(long MKEMAJFGGCH, SeekOrigin FPCBBCBABEO);

				void GCOIBHGFMOC();

				int DIIELFEDCEA(byte[] EJAPKFKLGAL, int MKEMAJFGGCH, int CCFNJIAIHMB);
			}

			private class PDFIADKOEGB : MKLIMNBLCFH, MHENBDMLMAE
			{
				private struct NNIJHHOILBC
				{
					private FileStream HOAAJBMBNMO;

					public long MKNMNEJLFNK;

					public long CEAFALCOIOC;

					public long BMPKMJAHGJB;

					public void FJHOBBDJDBP(long MKEMAJFGGCH)
					{
						BMPKMJAHGJB = MKEMAJFGGCH;
					}

					public int DIIELFEDCEA([In][Out] byte[] GNCIPBELLEF, int MKEMAJFGGCH, int CCFNJIAIHMB)
					{
						try
						{
							lock (HOAAJBMBNMO)
							{
								if (HOAAJBMBNMO == null || !HOAAJBMBNMO.CanRead)
								{
									return 0;
								}
								long position = HOAAJBMBNMO.Position;
								HOAAJBMBNMO.Position = MKNMNEJLFNK + BMPKMJAHGJB;
								int num = HOAAJBMBNMO.Read(GNCIPBELLEF, MKEMAJFGGCH, CCFNJIAIHMB);
								BMPKMJAHGJB += num;
								HOAAJBMBNMO.Position = position;
								return num;
							}
						}
						catch (ObjectDisposedException)
						{
							return 0;
						}
						catch (NullReferenceException)
						{
							return 0;
						}
					}

					public NNIJHHOILBC(FileStream BDHLHBNMLII, long MKEMAJFGGCH, long MICLJJNHJEA)
					{
						HOAAJBMBNMO = BDHLHBNMLII;
						CEAFALCOIOC = ((MICLJJNHJEA != 0L) ? MICLJJNHJEA : BDHLHBNMLII.Length);
						MKNMNEJLFNK = MKEMAJFGGCH;
						BMPKMJAHGJB = 0L;
					}
				}

				private static global::CBJBMMNFNCJ<PDFIADKOEGB> GBOJIOCNGOJ = new global::CBJBMMNFNCJ<PDFIADKOEGB>(512);

				private static byte[] KGAPKKCBJLH = new byte[12];

				private NNIJHHOILBC GFFALHNLAIH;

				private long HKOEOANHMCI;

				[CompilerGenerated]
				private bool ELNAGFBPBCK__BackingField;

				[CompilerGenerated]
				private int GHFICHANHAD__BackingField;

				public bool LLKAKAJIBJA
				{
					[CompilerGenerated]
					get
					{
						return ELNAGFBPBCK__BackingField;
					}
					[CompilerGenerated]
					private set
					{
						ELNAGFBPBCK__BackingField = value;
					}
				}

				public int OCIIBHFEGMF
				{
					[CompilerGenerated]
					get
					{
						return GHFICHANHAD__BackingField;
					}
					[CompilerGenerated]
					private set
					{
						GHFICHANHAD__BackingField = value;
					}
				}

				private void LPGHBBNLIFA(FileStream LJOKKHADJFE, long MKEMAJFGGCH, long MICLJJNHJEA)
				{
					GFFALHNLAIH = new NNIJHHOILBC(LJOKKHADJFE, MKEMAJFGGCH, MICLJJNHJEA);
					HKOEOANHMCI = GFFALHNLAIH.CEAFALCOIOC;
					GFFALHNLAIH.DIIELFEDCEA(KGAPKKCBJLH, 0, KGAPKKCBJLH.Length);
					LLKAKAJIBJA = KGAPKKCBJLH[0] != 85 || KGAPKKCBJLH[1] != 110 || KGAPKKCBJLH[2] != 105 || KGAPKKCBJLH[3] != 116 || KGAPKKCBJLH[4] != 121;
					if (!LLKAKAJIBJA)
					{
						OCIIBHFEGMF = BitConverter.ToInt32(KGAPKKCBJLH, 8);
						OCIIBHFEGMF = ((OCIIBHFEGMF != 117440512) ? (OCIIBHFEGMF - 117440512) : 0);
					}
				}

				public int DIIELFEDCEA(byte[] EJAPKFKLGAL, int MKEMAJFGGCH, int CCFNJIAIHMB)
				{
					return GFFALHNLAIH.DIIELFEDCEA(EJAPKFKLGAL, MKEMAJFGGCH, CCFNJIAIHMB);
				}

				public long OCIPEFDNGOB()
				{
					return HKOEOANHMCI;
				}

				public static PDFIADKOEGB CPHAJOBJLKL(FileStream LJOKKHADJFE, long MKEMAJFGGCH, long MICLJJNHJEA)
				{
					PDFIADKOEGB pDFIADKOEGB = GBOJIOCNGOJ.KIOMHMGBHLJ();
					pDFIADKOEGB.LPGHBBNLIFA(LJOKKHADJFE, MKEMAJFGGCH, MICLJJNHJEA);
					return pDFIADKOEGB;
				}

				public void Clear()
				{
					GFFALHNLAIH = default;
				}

				public void GCOIBHGFMOC()
				{
					GBOJIOCNGOJ.GCOIBHGFMOC(this);
				}

				public void FJHOBBDJDBP(long MKEMAJFGGCH, SeekOrigin FPCBBCBABEO)
				{
					long num = 0L;
					num = Math.Min(val2: Math.Max(0L, FPCBBCBABEO switch
					{
						SeekOrigin.Begin => MKEMAJFGGCH, 
						SeekOrigin.Current => GFFALHNLAIH.BMPKMJAHGJB + MKEMAJFGGCH, 
						SeekOrigin.End => OCIPEFDNGOB() + MKEMAJFGGCH, 
						_ => throw new ArgumentOutOfRangeException("origin", FPCBBCBABEO, null), 
					}), val1: OCIPEFDNGOB());
					GFFALHNLAIH.FJHOBBDJDBP(num);
				}

				public PDFIADKOEGB()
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
			}

			private class NKPOJCONFLI : MHENBDMLMAE
			{
				private FileStream GFFALHNLAIH;

				private string ECHBENHAIOB;

				private long PMPENANFIAO;

				private int GFGEBHKHLDJ;

				public string PMKMDLEEMOJ => ECHBENHAIOB;

				public int FGEAMGGKPMF => GFGEBHKHLDJ;

				public bool LPGHBBNLIFA(string FBIHLBMACFJ)
				{
					using (new ProfilerMarker("AssetBundleFileSystem.ABB.Init_1").Auto())
					{
						if (File.Exists(FBIHLBMACFJ))
						{
							ECHBENHAIOB = FBIHLBMACFJ;
						}
						return ECHBENHAIOB != null;
					}
				}

				public MKLIMNBLCFH MCOKMBGBOKP(uint MKEMAJFGGCH, uint MICLJJNHJEA)
				{
					using (new ProfilerMarker("AssetBundleFileSystem.ABB.GetView").Auto())
					{
						GFGEBHKHLDJ++;
						return PDFIADKOEGB.CPHAJOBJLKL(GFFALHNLAIH, PMPENANFIAO + MKEMAJFGGCH, MICLJJNHJEA);
					}
				}

				public void LPGHBBNLIFA(string AGFBDBCFDNC, string JAPKPIHGPFN, Hash128 KMIPOIEIBOB, bool IJNGEGFKAHO)
				{
					string oICLNGFHCKK = KMIPOIEIBOB.ToString() + ".bundle";
					LPGHBBNLIFA(AGFBDBCFDNC, JAPKPIHGPFN, oICLNGFHCKK, IJNGEGFKAHO);
				}

				public void GNNCIJMMCPK()
				{
					GFGEBHKHLDJ--;
				}

				public void Clear()
				{
				}

				public NKPOJCONFLI()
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

				public void LPGHBBNLIFA(string AGFBDBCFDNC, string JAPKPIHGPFN, string OICLNGFHCKK, bool IJNGEGFKAHO)
				{
					using (new ProfilerMarker("AssetBundleFileSystem.ABB.Init_2").Auto())
					{
						PMPENANFIAO = 0L;
						string text = Path.Combine(AGFBDBCFDNC, OICLNGFHCKK);
						if (!File.Exists(text))
						{
							text = Path.Combine(JAPKPIHGPFN, OICLNGFHCKK);
							File.Exists(text);
						}
						if (IJNGEGFKAHO)
						{
							if (PMPENANFIAO != 0L)
							{
								GFFALHNLAIH = File.OpenRead(ECHBENHAIOB);
							}
							else
							{
								if (ECHBENHAIOB != null || !File.Exists(text))
								{
									throw new FileNotFoundException(OICLNGFHCKK + " not found");
								}
								ECHBENHAIOB = text;
								GFFALHNLAIH = File.OpenRead(ECHBENHAIOB);
							}
						}
						else if (PMPENANFIAO == 0L && ECHBENHAIOB == null && File.Exists(text))
						{
							ECHBENHAIOB = text;
						}
						GFGEBHKHLDJ = 0;
					}
				}

				public void GCOIBHGFMOC()
				{
					GFFALHNLAIH?.Close();
					GFFALHNLAIH = null;
					PMPENANFIAO = 0L;
					ECHBENHAIOB = null;
				}
			}

			private class NKHPEMMCILI : Stream, MHENBDMLMAE
			{
				private MKLIMNBLCFH DOPOHKIJDNA;

				private long AHKLGLNKDPL;

				public Hash128 AIEKBIABEHN;

				private Hash128 KKNNJCCPFFF;

				private Hash128 OONIBGIFGOC;

				[CompilerGenerated]
				private readonly bool CCINPFJNHOK__BackingField;

				public override bool BPOPDACPIFJ
				{
					get
					{
						if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
						{
							/*Error: Invalid branch target*/;
						}
						/*Error near IL_0002: Unknown opcode: 0xB1*/;
					}
				}

				public override bool KAPGLHNNNDN
				{
					get
					{
						if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
						{
							/*Error: Invalid branch target*/;
						}
						/*Error near IL_0002: Unknown opcode: 0xB1*/;
					}
				}

				public override bool CLLKEBOBHKJ
				{
					[CompilerGenerated]
					get
					{
						return CCINPFJNHOK__BackingField;
					}
				}

				public override long LFBGOBBCKDE
				{
					get
					{
						if (DOPOHKIJDNA == null)
						{
							return 0L;
						}
						return DOPOHKIJDNA.OCIPEFDNGOB();
					}
				}

				public override long BMPKMJAHGJB
				{
					get
					{
						return AHKLGLNKDPL;
					}
					set
					{
						Seek(Math.Max(0L, Math.Min(value, Length)), SeekOrigin.Begin);
					}
				}

				public void Clear()
				{
					if (DOPOHKIJDNA != null)
					{
						DOPOHKIJDNA.GCOIBHGFMOC();
						DOPOHKIJDNA = null;
					}
					AIEKBIABEHN = default;
				}

				public override void Write(byte[] EJAPKFKLGAL, int MKEMAJFGGCH, int CCFNJIAIHMB)
				{
					if (/*Error near IL_0005: Stack underflow*/ > /*Error near IL_0005: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					if (/*Error near IL_0006: Stack underflow*/ <= /*Error near IL_0006: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					/*Error: End of method reached without returning.*/;
				}

				public unsafe override int Read(byte[] EJAPKFKLGAL, int MKEMAJFGGCH, int CCFNJIAIHMB)
				{
					using (new ProfilerMarker("AssetBundleFileSystem.VAB.Read").Auto())
					{
						if (DOPOHKIJDNA == null)
						{
							return 0;
						}
						try
						{
							int num = Math.Min(CCFNJIAIHMB, (int)(Length - AHKLGLNKDPL));
							DOPOHKIJDNA.DIIELFEDCEA(EJAPKFKLGAL, MKEMAJFGGCH, CCFNJIAIHMB);
							int num2 = 0;
							fixed (byte* ptr = EJAPKFKLGAL)
							{
								int num3 = 20;
								using (new ProfilerMarker("AssetBundleFileSystem.VAB.ReadHeader").Auto())
								{
									bool num4 = DOPOHKIJDNA.LLKAKAJIBJA && AHKLGLNKDPL < 32768;
									bool flag = DOPOHKIJDNA.OCIIBHFEGMF != 0 && AHKLGLNKDPL < DOPOHKIJDNA.OCIIBHFEGMF + num3;
									bool num5 = num4 | flag;
									Hash128 hash = default;
									Hash128 oONIBGIFGOC = OONIBGIFGOC;
									if (num5)
									{
										ulong num6 = (ulong)(KKNNJCCPFFF.GetHashCode() * OONIBGIFGOC.GetHashCode());
										byte* ptr2 = (byte*)(&hash);
										*(ulong*)ptr2 = num6;
										((long*)ptr2)[1] = (long)(num6 ^ 2);
									}
									if (num4)
									{
										int num7 = Math.Min(num, 32768 - (int)AHKLGLNKDPL);
										int num8 = 0;
										for (long num9 = AHKLGLNKDPL; num9 < num7 + AHKLGLNKDPL; num9 += num8)
										{
											if (num9 % 8 == 0L)
											{
												*(long*)(ptr + MKEMAJFGGCH + num9 - AHKLGLNKDPL) ^= *(long*)((byte*)(&hash) + num9 % 16);
												num8 = 8;
												continue;
											}
											num8 = (int)(8 - num9 % 8);
											for (long num10 = num9; num10 < num9 + num8; num10++)
											{
												byte* num11 = ptr + MKEMAJFGGCH + num10 - AHKLGLNKDPL;
												*num11 ^= ((byte*)(&hash))[num10 % 16];
											}
										}
										MKEMAJFGGCH += num7;
										AHKLGLNKDPL += num7;
										num2 += num7;
										num = Math.Max(num - num7, 0);
									}
									else if (flag)
									{
										if (AHKLGLNKDPL < 12)
										{
											long num12 = ((AHKLGLNKDPL <= 8) ? 8 : AHKLGLNKDPL);
											long num13 = ((AHKLGLNKDPL + num >= 12) ? 12 : (AHKLGLNKDPL + num));
											for (long num14 = num12; num14 < num13; num14++)
											{
												if (num14 == 11)
												{
													ptr[num14] = 7;
												}
												else
												{
													ptr[num14] = 0;
												}
											}
										}
										long num15 = AHKLGLNKDPL + num - DOPOHKIJDNA.OCIIBHFEGMF;
										num15 = ((num15 > 0) ? num15 : 0);
										long num16 = Math.Min(num15, num3);
										for (long num17 = DOPOHKIJDNA.OCIIBHFEGMF; num17 < DOPOHKIJDNA.OCIIBHFEGMF + num16; num17++)
										{
											long num18 = (num17 - DOPOHKIJDNA.OCIIBHFEGMF) % 16;
											byte* num19 = ptr + MKEMAJFGGCH + num17 - AHKLGLNKDPL;
											*num19 ^= ((byte*)(&hash))[num18 % 16];
											byte* num20 = ptr + MKEMAJFGGCH + num17 - AHKLGLNKDPL;
											*num20 -= ((byte*)(&oONIBGIFGOC))[num18 % 16];
										}
										AHKLGLNKDPL += num;
										num2 += num;
										num = 0;
									}
								}
								using (new ProfilerMarker("AssetBundleFileSystem.VAB.ReadBlock").Auto())
								{
									AHKLGLNKDPL += num;
									num2 += num;
								}
							}
							return num2;
						}
						catch (ObjectDisposedException)
						{
							return 0;
						}
						catch (NullReferenceException)
						{
							return 0;
						}
					}
				}

				public void LPGHBBNLIFA(Hash128 KNGBKLEGIFD, MKLIMNBLCFH OABPMLCJBME, Hash128 CALJLCJCLLJ, Hash128 KGLEDBMNDKK)
				{
					using (new ProfilerMarker("AssetBundleFileSystem.VAB.Init").Auto())
					{
						DOPOHKIJDNA = OABPMLCJBME;
						AIEKBIABEHN = KNGBKLEGIFD;
						KKNNJCCPFFF = CALJLCJCLLJ;
						OONIBGIFGOC = KGLEDBMNDKK;
					}
				}

				public override void SetLength(long IMBDBDFDNLH)
				{
					if (/*Error near IL_0005: Stack underflow*/ > /*Error near IL_0005: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					if (/*Error near IL_0006: Stack underflow*/ <= /*Error near IL_0006: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					/*Error: End of method reached without returning.*/;
				}

				public override long Seek(long MKEMAJFGGCH, SeekOrigin FPCBBCBABEO)
				{
					if (DOPOHKIJDNA == null)
					{
						return 0L;
					}
					try
					{
						switch (FPCBBCBABEO)
						{
						case SeekOrigin.Begin:
							AHKLGLNKDPL = MKEMAJFGGCH;
							break;
						case SeekOrigin.Current:
							AHKLGLNKDPL += MKEMAJFGGCH;
							break;
						case SeekOrigin.End:
							AHKLGLNKDPL = Length + MKEMAJFGGCH;
							break;
						default:
							throw new ArgumentOutOfRangeException("origin", FPCBBCBABEO, null);
						}
						DOPOHKIJDNA.FJHOBBDJDBP(MKEMAJFGGCH, FPCBBCBABEO);
						return AHKLGLNKDPL;
					}
					catch (ObjectDisposedException)
					{
						return 0L;
					}
					catch (NullReferenceException)
					{
						return 0L;
					}
				}

				public override void Flush()
				{
					if (/*Error near IL_0005: Stack underflow*/ > /*Error near IL_0005: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					if (/*Error near IL_0006: Stack underflow*/ <= /*Error near IL_0006: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					/*Error: End of method reached without returning.*/;
				}
			}

			private JBMGDGGGIDD MDLJPOCKOIL;

			private global::CBJBMMNFNCJ<NKHPEMMCILI> GOGOKMJDGDK = new global::CBJBMMNFNCJ<NKHPEMMCILI>(512);

			private global::CBJBMMNFNCJ<NKPOJCONFLI> AEDLPAJIGHA = new global::CBJBMMNFNCJ<NKPOJCONFLI>(32);

			private string PJKOOGNLGJH;

			private string HDDJIBKMNEO;

			private Dictionary<Hash128, NKPOJCONFLI> EMIMBBMBHAM = new Dictionary<Hash128, NKPOJCONFLI>(32);

			private byte[] NGIOHKHBCKN = new byte[40];

			public void DHANMJGGAFN()
			{
				if (MDLJPOCKOIL != null)
				{
					((NFPNALGNEKF)MDLJPOCKOIL).KDJGOAOGOLM();
					MDLJPOCKOIL = null;
				}
				EMIMBBMBHAM.Clear();
			}

			public void MPNDMOMFPHF(AssetBundleLoadInfo BLJOCJOCGJK)
			{
				if (!(BLJOCJOCGJK.Stream is NKHPEMMCILI { AIEKBIABEHN: var aIEKBIABEHN } nKHPEMMCILI))
				{
					return;
				}
				GOGOKMJDGDK.GCOIBHGFMOC(nKHPEMMCILI);
				if (EMIMBBMBHAM.TryGetValue(aIEKBIABEHN, out var value))
				{
					value.GNNCIJMMCPK();
					if (value.FGEAMGGKPMF == 0)
					{
						value.GCOIBHGFMOC();
						EMIMBBMBHAM.Remove(aIEKBIABEHN);
						AEDLPAJIGHA.GCOIBHGFMOC(value);
					}
				}
			}

			[CompilerGenerated]
			internal static void AHFDIEIJELA(ref JBMGDGGGIDD KLNHMEDOAFO, string DAHFGBJIGNM)
			{
				try
				{
					KLNHMEDOAFO = NFPNALGNEKF.HCNACLAIJAB(DAHFGBJIGNM);
				}
				catch (Exception message)
				{
					UnityEngine.Debug.LogError(message);
				}
			}

			private unsafe bool DPHKMOEEKDE(string IHCHOJFOAAJ, out AssetBundleLoadInfo BLJOCJOCGJK)
			{
				MDLJPOCKOIL.FIJEGAJMHOE(IHCHOJFOAAJ, NGIOHKHBCKN);
				fixed (byte* nGIOHKHBCKN = NGIOHKHBCKN)
				{
					Hash128 hash = Unsafe.AsRef<Hash128>(nGIOHKHBCKN + 24);
					bool flag = hash == default(Hash128);
					Hash128 hash2 = Unsafe.AsRef<Hash128>(nGIOHKHBCKN);
					if (!EMIMBBMBHAM.TryGetValue(hash2, out var value))
					{
						value = AEDLPAJIGHA.KIOMHMGBHLJ();
						value.LPGHBBNLIFA(PJKOOGNLGJH, HDDJIBKMNEO, hash2, !flag);
						EMIMBBMBHAM.Add(hash2, value);
					}
					if (flag)
					{
						BLJOCJOCGJK = new AssetBundleLoadInfo(value.PMKMDLEEMOJ, Unsafe.AsRef<uint>(nGIOHKHBCKN + 16));
					}
					else
					{
						NKHPEMMCILI nKHPEMMCILI = GOGOKMJDGDK.KIOMHMGBHLJ();
						nKHPEMMCILI.LPGHBBNLIFA(hash2, value.MCOKMBGBOKP(Unsafe.AsRef<uint>(nGIOHKHBCKN + 16), Unsafe.AsRef<uint>(nGIOHKHBCKN + 20)), Hash128.Parse(Path.GetFileNameWithoutExtension(IHCHOJFOAAJ)), hash);
						BLJOCJOCGJK = new AssetBundleLoadInfo(nKHPEMMCILI);
					}
					return true;
				}
			}

			public static void AFLJODDLOMB(string AGFBDBCFDNC)
			{
				string text = null;
				using (MD5CryptoServiceProvider mD5CryptoServiceProvider = new MD5CryptoServiceProvider())
				{
					text = BitConverter.ToString(mD5CryptoServiceProvider.ComputeHash(Encoding.UTF8.GetBytes("AssetBundleFileSystem"))).Replace("-", "").ToLower() + ".bundle";
				}
				string destFileName = Path.Combine(AGFBDBCFDNC, text);
				string path = $"builtin_{ClientConfig.ClientVersion.Client}_{ResUtils.CEILOCIKAFC}_{text}";
				string text2 = Path.Combine(AGFBDBCFDNC, path);
				string path2 = Path.Combine(FFHMEDHDOCG.MKPLGHLIBOA, text);
				if (!BetterStreamingAssets.FileExists(path2) || File.Exists(text2))
				{
					return;
				}
				using (FileStream destination = File.Create(text2))
				{
					using Stream stream = BetterStreamingAssets.OpenRead(path2);
					stream.CopyTo(destination);
				}
				File.Copy(text2, destFileName, overwrite: true);
				File.WriteAllBytes(text2, new byte[4]);
			}

			public void LPGHBBNLIFA(string AGFBDBCFDNC, string ILJFBPOFONI)
			{
				PJKOOGNLGJH = AGFBDBCFDNC;
				HDDJIBKMNEO = ILJFBPOFONI;
				string text = null;
				using (MD5CryptoServiceProvider mD5CryptoServiceProvider = new MD5CryptoServiceProvider())
				{
					text = BitConverter.ToString(mD5CryptoServiceProvider.ComputeHash(Encoding.UTF8.GetBytes("AssetBundleFileSystem"))).Replace("-", "").ToLower() + ".bundle";
				}
				string text2 = Path.Combine(PJKOOGNLGJH, text);
				string path = $"builtin_{ClientConfig.ClientVersion.Client}_{text}";
				Path.Combine(PJKOOGNLGJH, path);
				EBCIGDFPNIH.HFDJAMHIMAA<FileSystemComponent>();
				if (File.Exists(text2))
				{
					AHFDIEIJELA(ref MDLJPOCKOIL, text2);
				}
			}

			private bool AFEPHIJBAKP(string LJOKKHADJFE, out NKHPEMMCILI AGDCMMIKNEG)
			{
				AGDCMMIKNEG = null;
				return true;
			}

			public AssetBundleLoadInfo CFCEJEAMNAF(IResourceLocation NCPICMNCHFK, string LJOKKHADJFE, uint EJNKMKEHFOC)
			{
				string text = Path.GetFileName(NCPICMNCHFK.InternalId);
				if (text.StartsWith("0\\") || text.StartsWith("0/"))
				{
					text = text.Substring(2);
				}
				string text2 = text;
				if (MDLJPOCKOIL != null && MDLJPOCKOIL.CJDLCFCCHMN(text2) && DPHKMOEEKDE(text2, out var BLJOCJOCGJK))
				{
					return BLJOCJOCGJK;
				}
				return default;
			}
		}

		internal struct KLLCFPODDCC<TKey, TValue> where TKey : IEquatable<TKey>
		{
			public struct MCPDELFHPHH : IEquatable<MCPDELFHPHH>
			{
				public LinkedListNode<TKey> ILFFKAOMCNN;

				public TValue DNKINNAGKKE;

				public bool Equals(MCPDELFHPHH FAGMGGJEEDO)
				{
					return DNKINNAGKKE.Equals(FAGMGGJEEDO);
				}

				public override int GetHashCode()
				{
					return DNKINNAGKKE.GetHashCode();
				}
			}

			private int KMEBGAJKAPM;

			private Dictionary<TKey, MCPDELFHPHH> MFEGNJHOFCM;

			private LinkedList<TKey> GALJMIHBLGN;

			private Queue<LinkedListNode<TKey>> PAGFOBOKBIN;

			private void HJDKIPLCIEJ(LinkedListNode<TKey> NMHIDLMLBHE)
			{
				NMHIDLMLBHE.Value = default;
				PAGFOBOKBIN.Enqueue(NMHIDLMLBHE);
			}

			public KLLCFPODDCC(int ADMFKLMEHJJ)
			{
				KMEBGAJKAPM = ADMFKLMEHJJ;
				MFEGNJHOFCM = new Dictionary<TKey, MCPDELFHPHH>();
				GALJMIHBLGN = new LinkedList<TKey>();
				PAGFOBOKBIN = new Queue<LinkedListNode<TKey>>();
			}

			public bool EJFKOLNJNDA(TKey MKEMAJFGGCH, out TValue AANCOLACKNB)
			{
				if (MFEGNJHOFCM.TryGetValue(MKEMAJFGGCH, out var value))
				{
					AANCOLACKNB = value.DNKINNAGKKE;
					if (value.ILFFKAOMCNN.Previous != null)
					{
						GALJMIHBLGN.Remove(value.ILFFKAOMCNN);
						GALJMIHBLGN.AddFirst(value.ILFFKAOMCNN);
					}
					return true;
				}
				AANCOLACKNB = default;
				return false;
			}

			public bool IOBENOIMPFL(TKey IHCHOJFOAAJ, TValue BPNAMLNEDMJ)
			{
				if (BPNAMLNEDMJ == null || KMEBGAJKAPM <= 0)
				{
					return false;
				}
				LinkedListNode<TKey> linkedListNode = EBMFOMCPCPH(IHCHOJFOAAJ);
				GALJMIHBLGN.AddFirst(linkedListNode);
				MFEGNJHOFCM.Add(IHCHOJFOAAJ, new MCPDELFHPHH
				{
					DNKINNAGKKE = BPNAMLNEDMJ,
					ILFFKAOMCNN = linkedListNode
				});
				while (GALJMIHBLGN.Count > KMEBGAJKAPM)
				{
					LinkedListNode<TKey> last = GALJMIHBLGN.Last;
					MFEGNJHOFCM.Remove(last.Value);
					GALJMIHBLGN.RemoveLast();
					HJDKIPLCIEJ(last);
				}
				return true;
			}

			private LinkedListNode<TKey> EBMFOMCPCPH(TKey IHCHOJFOAAJ)
			{
				if (PAGFOBOKBIN.Count > 0)
				{
					LinkedListNode<TKey> linkedListNode = PAGFOBOKBIN.Dequeue();
					linkedListNode.Value = IHCHOJFOAAJ;
					return linkedListNode;
				}
				return new LinkedListNode<TKey>(IHCHOJFOAAJ);
			}
		}

		private class PHJCGNBBFBJ : NMEBCHNIBHO, MHENBDMLMAE
		{
			public AsyncOperationHandle<SceneInstance> CINCEPAENNM;

			private object CJCNPNHPIMH;

			private Action<float> LNIOHAMABEF;

			private Action<object> KBEGHMKLOHG;

			private bool ALDFADNBLNI;

			private DateTime CIGKMOLNOGN;

			private int IKIJNIFDNEF;

			public void Update()
			{
				if (AFFJPPPMDLD())
				{
					IKIJNIFDNEF++;
					if (CINCEPAENNM.IsDone)
					{
						ALDFADNBLNI = false;
						_ = CIGKMOLNOGN;
						_ = DateTime.Now;
						KBEGHMKLOHG?.Invoke(CJCNPNHPIMH);
					}
					else
					{
						LNIOHAMABEF?.Invoke(CINCEPAENNM.PercentComplete);
					}
				}
			}

			public void LPGHBBNLIFA(AsyncOperationHandle<SceneInstance> CBFDFEGPHDG, object LCHDHKPOFMB, Action<float> HCOOIDAADAF, Action<object> MPKADOCJKHE)
			{
				CINCEPAENNM = CBFDFEGPHDG;
				CJCNPNHPIMH = LCHDHKPOFMB;
				LNIOHAMABEF = HCOOIDAADAF;
				KBEGHMKLOHG = MPKADOCJKHE;
				ALDFADNBLNI = true;
				CIGKMOLNOGN = DateTime.Now;
				IKIJNIFDNEF = 0;
			}

			public bool AFFJPPPMDLD()
			{
				return ALDFADNBLNI;
			}

			public PHJCGNBBFBJ()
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

			public void Clear()
			{
				CINCEPAENNM = default;
				CJCNPNHPIMH = null;
				LNIOHAMABEF = null;
				KBEGHMKLOHG = null;
				ALDFADNBLNI = false;
				IKIJNIFDNEF = 0;
				CIGKMOLNOGN = default;
			}
		}

		private class CLIDNMFJGJM : NMEBCHNIBHO, MHENBDMLMAE
		{
			private AsyncOperationHandle BIEDDLFEFKD;

			private string DKLBJDDIGPE;

			private object CJCNPNHPIMH;

			private Action<string, UnityEngine.Object, object> JLFNPHFFEBK;

			private bool ALDFADNBLNI;

			public void Clear()
			{
				BIEDDLFEFKD = default;
				DKLBJDDIGPE = null;
				CJCNPNHPIMH = null;
				JLFNPHFFEBK = null;
				ALDFADNBLNI = false;
			}

			public CLIDNMFJGJM()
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

			public void Update()
			{
				if (AFFJPPPMDLD() && BIEDDLFEFKD.IsDone)
				{
					ALDFADNBLNI = false;
					UnityEngine.Object arg = null;
					if (BIEDDLFEFKD.Status == AsyncOperationStatus.Succeeded)
					{
						arg = BIEDDLFEFKD.Result as UnityEngine.Object;
					}
					else
					{
						LoggerHelper.Error("LoadAssetAsync Failed: " + DKLBJDDIGPE + " " + BIEDDLFEFKD.OperationException);
						Addressables.Release(BIEDDLFEFKD);
					}
					JLFNPHFFEBK?.Invoke(DKLBJDDIGPE, arg, CJCNPNHPIMH);
				}
			}

			public void LPGHBBNLIFA(AsyncOperationHandle PLJBJGPKCDF, string LJOKKHADJFE, object LCHDHKPOFMB, Action<string, UnityEngine.Object, object> JJKNCOLEFOO)
			{
				BIEDDLFEFKD = PLJBJGPKCDF;
				DKLBJDDIGPE = LJOKKHADJFE;
				CJCNPNHPIMH = LCHDHKPOFMB;
				JLFNPHFFEBK = JJKNCOLEFOO;
				ALDFADNBLNI = true;
			}

			public bool AFFJPPPMDLD()
			{
				if (ALDFADNBLNI)
				{
					return BIEDDLFEFKD.IsValid();
				}
				return false;
			}
		}

		[CompilerGenerated]
		private sealed class ANGGFGFLBPL : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public CPFJAFCCFLP _003C_003E4__this;

			object IEnumerator<object>.Current
			{
				[DebuggerHidden]
				get
				{
					if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					/*Error near IL_0002: Unknown opcode: 0xA9*/;
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					/*Error near IL_0002: Unknown opcode: 0xA9*/;
				}
			}

			[DebuggerHidden]
			public ANGGFGFLBPL(int _003C_003E1__state)
			{
				this._003C_003E1__state = _003C_003E1__state;
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				int num = _003C_003E1__state;
				CPFJAFCCFLP cPFJAFCCFLP = _003C_003E4__this;
				switch (num)
				{
				default:
					return false;
				case 0:
				{
					_003C_003E1__state = -1;
					Addressables.InternalIdTransformFunc = cPFJAFCCFLP.DCEPMIDLHCC;
					Addressables.AssetBundleReleaseStreamFunc = cPFJAFCCFLP.ICIDCNCKHCO.MPNDMOMFPHF;
					Addressables.CreateAssetBundleStreamFunc = cPFJAFCCFLP.ICIDCNCKHCO.CFCEJEAMNAF;
					cPFJAFCCFLP.LANGJOPLPPE = FFHMEDHDOCG.AFCJHBHEIOE();
					cPFJAFCCFLP.FECPOGMBBIK = Path.Combine(cPFJAFCCFLP.LANGJOPLPPE, FFHMEDHDOCG.MKPLGHLIBOA);
					cPFJAFCCFLP.BCFIJMHBBCG = Path.Combine(Application.streamingAssetsPath, FFHMEDHDOCG.MKPLGHLIBOA);
					cPFJAFCCFLP.ICIDCNCKHCO.LPGHBBNLIFA(cPFJAFCCFLP.FECPOGMBBIK, cPFJAFCCFLP.BCFIJMHBBCG);
					MethodInfo method = typeof(AssetBundle).GetMethod("SetAssetBundleDecryptKey", BindingFlags.Static | BindingFlags.Public);
					if (method != null)
					{
						bool flag = false;
						string path = Path.Combine(cPFJAFCCFLP.FECPOGMBBIK, $"catalog_main_{ClientConfig.ResVersion.Res}.cfg");
						string path2 = Path.Combine(FFHMEDHDOCG.MKPLGHLIBOA, $"catalog_main_{ClientConfig.ResVersion.Res}.cfg");
						IEnumerable<string> enumerable = null;
						if (File.Exists(path))
						{
							enumerable = File.ReadLines(path);
						}
						else if (BetterStreamingAssets.FileExists(path2))
						{
							enumerable = BetterStreamingAssets.ReadAllLines(path2);
						}
						if (enumerable != null)
						{
							using IEnumerator<string> enumerator = enumerable.GetEnumerator();
							if (enumerator.MoveNext())
							{
								flag = enumerator.Current == "1";
							}
						}
						method.Invoke(null, (!flag) ? new object[1] : new object[1] { "dTRdLUK*L21fdHRT" });
					}
					cPFJAFCCFLP.JKGPIJHFFHK = Addressables.LoadContentCatalogAsync($"0\\catalog_main_{ClientConfig.ResVersion.Res}.bin");
					_003C_003E2__current = cPFJAFCCFLP.JKGPIJHFFHK;
					_003C_003E1__state = 1;
					return true;
				}
				case 1:
				{
					_003C_003E1__state = -1;
					FieldInfo field = cPFJAFCCFLP.JKGPIJHFFHK.Result.GetType().GetField("reader", BindingFlags.Instance | BindingFlags.NonPublic);
					if (field == null)
					{
						LoggerHelper.Error($"Find reader Error: {cPFJAFCCFLP.JKGPIJHFFHK.Result.GetType()}");
						return false;
					}
					object value = field.GetValue(cPFJAFCCFLP.JKGPIJHFFHK.Result);
					FieldInfo field2 = value.GetType().GetField("m_Cache", BindingFlags.Instance | BindingFlags.NonPublic);
					if (field2 == null)
					{
						LoggerHelper.Error($"Find reader Error: {value.GetType()}");
						return false;
					}
					object value2 = Activator.CreateInstance(field2.GetReturnType(), BindingFlags.Instance | BindingFlags.Public, null, new object[1] { 4096 }, null);
					field2.SetValue(value, value2);
					return false;
				}
				}
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
				throw new NotSupportedException();
			}
		}

		[CompilerGenerated]
		private sealed class CBJLGOBNKKM
		{
			public FieldInfo fieldInfo;

			internal void IIMOJANBPNK(bool b)
			{
				fieldInfo.SetValue(null, b);
			}

			public CBJLGOBNKKM()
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
		}

		[CompilerGenerated]
		private sealed class JJMEIFHDIDC
		{
			public AsyncOperationHandle<SceneInstance> asyncOperationHandle;

			public JJMEIFHDIDC()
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

			internal bool JLFFLMAEAAP(PHJCGNBBFBJ s)
			{
				return s.CINCEPAENNM.Equals(asyncOperationHandle);
			}
		}

		private List<NMEBCHNIBHO> AJPMCIAPJIL = new List<NMEBCHNIBHO>();

		private Dictionary<string, AsyncOperationHandle<SceneInstance>> JPMDDGFHMCG = new Dictionary<string, AsyncOperationHandle<SceneInstance>>();

		private global::CBJBMMNFNCJ<PHJCGNBBFBJ> NOPDEEHMAKM = new global::CBJBMMNFNCJ<PHJCGNBBFBJ>(4);

		private List<PHJCGNBBFBJ> KDJENKHABOG = new List<PHJCGNBBFBJ>();

		private Dictionary<string, HashSet<KeyValuePair<Type, AsyncOperationHandle>>> BJOHMCLNHMI = new Dictionary<string, HashSet<KeyValuePair<Type, AsyncOperationHandle>>>();

		private global::CBJBMMNFNCJ<CLIDNMFJGJM> JJMLCGEODDN = new global::CBJBMMNFNCJ<CLIDNMFJGJM>(4);

		private List<CLIDNMFJGJM> IHDEFLMMIJD = new List<CLIDNMFJGJM>();

		private global::CBJBMMNFNCJ<HashSet<KeyValuePair<Type, AsyncOperationHandle>>> HHJHLEBGAKD = new global::CBJBMMNFNCJ<HashSet<KeyValuePair<Type, AsyncOperationHandle>>>(64);

		private string FECPOGMBBIK;

		private string LANGJOPLPPE;

		private string BCFIJMHBBCG;

		private Dictionary<string, HashSet<KeyValuePair<Type, AsyncOperationHandle>>> PLDPJBKKDAD = new Dictionary<string, HashSet<KeyValuePair<Type, AsyncOperationHandle>>>();

		private ALGLJDDAEGI ICIDCNCKHCO = new ALGLJDDAEGI();

		private AsyncOperationHandle<IResourceLocator> JKGPIJHFFHK;

		private HashSet<string> MOENPFLIPDO = new HashSet<string>();

		private Queue<(string, Type, string)> DIHJPHDDPKF = new Queue<(string, Type, string)>();

		private Queue<(string, Type, Action<string, UnityEngine.Object, object>, object, string)> KMLCOCIKIME = new Queue<(string, Type, Action<string, UnityEngine.Object, object>, object, string)>();

		private Dictionary<Type, MethodInfo> FOJNMNNKECC = new Dictionary<Type, MethodInfo>();

		private object[] JLIHLCCIJJE = new object[4];

		private static KLLCFPODDCC<string, string> ENDFBIDIBLM = new KLLCFPODDCC<string, string>(1000);

		private static Action<bool> NNKBJOIMBML;

		private static readonly Dictionary<string, AsyncOperationHandle> GJBFOOKHGJE = new Dictionary<string, AsyncOperationHandle>();

		private HashSet<KeyValuePair<Type, AsyncOperationHandle>> GGHLAIJGFEA = new HashSet<KeyValuePair<Type, AsyncOperationHandle>>();

		private Dictionary<string, string> GBELNCBNJMO = new Dictionary<string, string>();

		private MD5CryptoServiceProvider OOHPKOHCKJJ = new MD5CryptoServiceProvider();

		private byte[] IBFGGMEKFAA = new byte[512];

		private static Action<bool> HGDLKIBDGDF
		{
			get
			{
				if (NNKBJOIMBML == null)
				{
					CBJLGOBNKKM cBJLGOBNKKM = new CBJLGOBNKKM();
					cBJLGOBNKKM.fieldInfo = typeof(AsyncOperationHandle).GetField("m_IsWaitingForCompletion", BindingFlags.Static | BindingFlags.NonPublic);
					NNKBJOIMBML = (bool b) =>
					{
						cBJLGOBNKKM.fieldInfo.SetValue(null, b);
					};
				}
				return NNKBJOIMBML;
			}
		}

		public override void MLLBGACNEFM(string LJOKKHADJFE)
		{
			MOENPFLIPDO.Add(LJOKKHADJFE);
		}

		private string IGNFJIKEBAI(string LJOKKHADJFE)
		{
			if (!GBELNCBNJMO.TryGetValue(LJOKKHADJFE, out var value))
			{
				int bytes = Encoding.Unicode.GetBytes(LJOKKHADJFE, 0, LJOKKHADJFE.Length, IBFGGMEKFAA, 0);
				value = BitConverter.ToString(OOHPKOHCKJJ.ComputeHash(IBFGGMEKFAA, 0, bytes));
				if (LJOKKHADJFE.EndsWith(".unity"))
				{
					value = value + "\\" + Path.GetFileName(LJOKKHADJFE);
				}
				GBELNCBNJMO.Add(LJOKKHADJFE, value);
			}
			return value;
		}

		private NMEBCHNIBHO LoadAssetAsync_Internal<T>(string path, Action<string, UnityEngine.Object, object> callback, object userData, string whoLoadAsset = "code-load")
		{
			AsyncOperationHandle<T> asyncOperationHandle = Addressables.LoadAssetAsync<T>(IGNFJIKEBAI(path));
			CLIDNMFJGJM cLIDNMFJGJM = JJMLCGEODDN.KIOMHMGBHLJ();
			cLIDNMFJGJM.LPGHBBNLIFA(asyncOperationHandle, path, userData, callback);
			IHDEFLMMIJD.Add(cLIDNMFJGJM);
			if (!BJOHMCLNHMI.TryGetValue(path, out var value))
			{
				value = HHJHLEBGAKD.KIOMHMGBHLJ();
				BJOHMCLNHMI.Add(path, value);
				if (PLDPJBKKDAD.ContainsKey(path))
				{
					UnityEngine.Debug.LogError("未显式释放Assets" + path);
				}
			}
			KeyValuePair<Type, AsyncOperationHandle> item = new KeyValuePair<Type, AsyncOperationHandle>(typeof(T), asyncOperationHandle);
			value.Add(item);
			return null;
		}

		public override void Update()
		{
			AJPMCIAPJIL.Clear();
			AJPMCIAPJIL.AddRange(KDJENKHABOG);
			foreach (NMEBCHNIBHO item2 in AJPMCIAPJIL)
			{
				if (item2.AFFJPPPMDLD())
				{
					item2.Update();
					continue;
				}
				KDJENKHABOG.Remove(item2 as PHJCGNBBFBJ);
				NOPDEEHMAKM.GCOIBHGFMOC(item2 as PHJCGNBBFBJ);
			}
			AJPMCIAPJIL.Clear();
			AJPMCIAPJIL.AddRange(IHDEFLMMIJD);
			foreach (NMEBCHNIBHO item3 in AJPMCIAPJIL)
			{
				if (item3.AFFJPPPMDLD())
				{
					item3.Update();
					continue;
				}
				IHDEFLMMIJD.Remove(item3 as CLIDNMFJGJM);
				JJMLCGEODDN.GCOIBHGFMOC(item3 as CLIDNMFJGJM);
			}
			float num = 0f;
			while (KMLCOCIKIME.Count > 0 && num <= 5f)
			{
				DateTime now = DateTime.Now;
				(string, Type, Action<string, UnityEngine.Object, object>, object, string) tuple = KMLCOCIKIME.Dequeue();
				Array.Clear(JLIHLCCIJJE, 0, JLIHLCCIJJE.Length);
				JLIHLCCIJJE[0] = tuple.Item1;
				Type item = tuple.Item2;
				JLIHLCCIJJE[1] = tuple.Item3;
				JLIHLCCIJJE[2] = tuple.Item4;
				JLIHLCCIJJE[3] = tuple.Item5;
				if (!FOJNMNNKECC.TryGetValue(item, out var value))
				{
					value = typeof(CPFJAFCCFLP).GetMethod("LoadAssetAsync_Internal", BindingFlags.Instance | BindingFlags.NonPublic);
					value = value.MakeGenericMethod(item);
					FOJNMNNKECC.Add(item, value);
				}
				value.Invoke(this, JLIHLCCIJJE);
				num += (float)(DateTime.Now - now).TotalMilliseconds;
			}
			num = 0f;
			while (DIHJPHDDPKF.Count > 0 && num <= 5f)
			{
				DateTime now2 = DateTime.Now;
				(string, Type, string) tuple2 = DIHJPHDDPKF.Dequeue();
				OICJMIIHMCL(tuple2.Item1, tuple2.Item2, tuple2.Item3);
				num += (float)(DateTime.Now - now2).TotalMilliseconds;
			}
		}

		private void OICJMIIHMCL(string AIAFJJENNMK, Type PAPJDGEPNMB, string KAGLNKBCLFA = "code-load")
		{
			bool flag = false;
			KeyValuePair<Type, AsyncOperationHandle> item = default;
			if (BJOHMCLNHMI.TryGetValue(AIAFJJENNMK, out var value))
			{
				HashSet<KeyValuePair<Type, AsyncOperationHandle>> gGHLAIJGFEA = GGHLAIJGFEA;
				gGHLAIJGFEA.Clear();
				bool flag2 = false;
				foreach (KeyValuePair<Type, AsyncOperationHandle> item2 in value)
				{
					AsyncOperationHandle value2 = item2.Value;
					if (!value2.IsValid())
					{
						gGHLAIJGFEA.Add(item2);
					}
					else if (value2.IsDone && item2.Key.IsAssignableFrom(PAPJDGEPNMB))
					{
						flag = true;
						item = item2;
						Addressables.Release(value2);
						flag2 = true;
						break;
					}
				}
				if (!flag2 && gGHLAIJGFEA.Count > 0)
				{
					value.ExceptWith(gGHLAIJGFEA);
				}
				else if (flag2 && gGHLAIJGFEA.Count > 0)
				{
					foreach (KeyValuePair<Type, AsyncOperationHandle> item3 in gGHLAIJGFEA)
					{
						value.Remove(item3);
					}
				}
			}
			if (!flag && PLDPJBKKDAD.TryGetValue(AIAFJJENNMK, out value))
			{
				HashSet<KeyValuePair<Type, AsyncOperationHandle>> gGHLAIJGFEA2 = GGHLAIJGFEA;
				gGHLAIJGFEA2.Clear();
				foreach (KeyValuePair<Type, AsyncOperationHandle> item4 in value)
				{
					AsyncOperationHandle value3 = item4.Value;
					if (!value3.IsValid())
					{
						gGHLAIJGFEA2.Add(item4);
					}
					else if (value3.IsDone && item4.Key.IsAssignableFrom(PAPJDGEPNMB))
					{
						flag = true;
						item = item4;
						Addressables.Release(value3);
						break;
					}
				}
				if (gGHLAIJGFEA2.Count > 0)
				{
					foreach (KeyValuePair<Type, AsyncOperationHandle> item5 in gGHLAIJGFEA2)
					{
						value.Remove(item5);
					}
				}
				if (!flag && value.Count == 0)
				{
					PLDPJBKKDAD.Remove(AIAFJJENNMK);
				}
			}
			GGHLAIJGFEA.Clear();
			if (!flag || item.Value.IsValid())
			{
				return;
			}
			if (BJOHMCLNHMI.TryGetValue(AIAFJJENNMK, out var value4))
			{
				value4.Remove(item);
				if (value4.Count == 0)
				{
					BJOHMCLNHMI.Remove(AIAFJJENNMK);
					HHJHLEBGAKD.GCOIBHGFMOC(value4);
				}
			}
			if (PLDPJBKKDAD.TryGetValue(AIAFJJENNMK, out value4))
			{
				value4.Remove(item);
				if (value4.Count == 0)
				{
					PLDPJBKKDAD.Remove(AIAFJJENNMK);
					HHJHLEBGAKD.GCOIBHGFMOC(value4);
				}
			}
		}

		public override T EOOJPPCBNLE<T>(string LJOKKHADJFE, string BLGBDLJPMIG = "code-load")
		{
			AsyncOperationHandle<T> asyncOperationHandle = default;
			string key = IGNFJIKEBAI(LJOKKHADJFE);
			try
			{
				HGDLKIBDGDF(obj: true);
				if (GJBFOOKHGJE.ContainsKey(key))
				{
					throw new Exception("检测到循环加载" + LJOKKHADJFE);
				}
				asyncOperationHandle = Addressables.LoadAssetAsync<T>(key);
				GJBFOOKHGJE.Add(key, asyncOperationHandle);
				asyncOperationHandle.WaitForCompletion();
			}
			finally
			{
				GJBFOOKHGJE.Remove(key);
				HGDLKIBDGDF(obj: false);
			}
			if (asyncOperationHandle.Status == AsyncOperationStatus.Succeeded)
			{
				if (!BJOHMCLNHMI.TryGetValue(LJOKKHADJFE, out var value))
				{
					value = HHJHLEBGAKD.KIOMHMGBHLJ();
					BJOHMCLNHMI.Add(LJOKKHADJFE, value);
					if (PLDPJBKKDAD.ContainsKey(LJOKKHADJFE) && !MOENPFLIPDO.Contains(LJOKKHADJFE))
					{
						LoggerHelper.Error("未显式释放Assets" + LJOKKHADJFE);
					}
				}
				KeyValuePair<Type, AsyncOperationHandle> item = new KeyValuePair<Type, AsyncOperationHandle>(typeof(T), asyncOperationHandle);
				value.Add(item);
				return asyncOperationHandle.Result;
			}
			LoggerHelper.Error("LoadAsset Failed: " + LJOKKHADJFE + " " + asyncOperationHandle.OperationException);
			Addressables.Release(asyncOperationHandle);
			return null;
		}

		public override void EMINPLGLKOL(ref Dictionary<string, Dictionary<string, int>> PLDNADKNAIA)
		{
		}

		public override bool GOLMNENDKEE(string LJOKKHADJFE)
		{
			AsyncOperationHandle<IList<IResourceLocation>> handle = Addressables.LoadResourceLocationsAsync(IGNFJIKEBAI(LJOKKHADJFE));
			handle.WaitForCompletion();
			bool result = handle.Result.Count != 0;
			Addressables.Release(handle);
			return result;
		}

		[IteratorStateMachine(typeof(ANGGFGFLBPL))]
		public override IEnumerator ANFBOMEDNPK()
		{
			//yield-return decompiler failed: Could not find currentField
			return new ANGGFGFLBPL(0)
			{
				_003C_003E4__this = this
			};
		}

		public override int MAMEKDOENNE()
		{
			return IHDEFLMMIJD.Count;
		}

		public override int EKMKPPIDLOB()
		{
			return KDJENKHABOG.Count;
		}

		public override void CEFACMAMGJM(string LJOKKHADJFE)
		{
			JJMEIFHDIDC CS_0024_003C_003E8__locals3 = new JJMEIFHDIDC();
			if (LJOKKHADJFE != null && JPMDDGFHMCG.TryGetValue(LJOKKHADJFE, out CS_0024_003C_003E8__locals3.asyncOperationHandle))
			{
				PHJCGNBBFBJ pHJCGNBBFBJ = KDJENKHABOG.Find((PHJCGNBBFBJ s) => s.CINCEPAENNM.Equals(CS_0024_003C_003E8__locals3.asyncOperationHandle));
				if (pHJCGNBBFBJ != null)
				{
					KDJENKHABOG.Remove(pHJCGNBBFBJ);
					NOPDEEHMAKM.GCOIBHGFMOC(pHJCGNBBFBJ);
				}
				JPMDDGFHMCG.Remove(LJOKKHADJFE);
				Addressables.UnloadSceneAsync(CS_0024_003C_003E8__locals3.asyncOperationHandle);
			}
		}

		public override void PEACBBMMGAL(string LJOKKHADJFE)
		{
			MOENPFLIPDO.Remove(LJOKKHADJFE);
		}

		public override void DEAGFOOGAHP(string AIAFJJENNMK, Type PAPJDGEPNMB, string KAGLNKBCLFA = "code-load")
		{
			DIHJPHDDPKF.Enqueue(ValueTuple.Create(AIAFJJENNMK, PAPJDGEPNMB, KAGLNKBCLFA));
		}

		private bool BELCKHOLEFH(string ILNNHDBMNMF)
		{
			if (ILNNHDBMNMF.Length != 47)
			{
				return false;
			}
			for (int i = 0; i < ILNNHDBMNMF.Length; i++)
			{
				if ((i + 1) % 3 == 0)
				{
					if (ILNNHDBMNMF.get_Chars(i) != '-')
					{
						return false;
					}
					continue;
				}
				char c = ILNNHDBMNMF.get_Chars(i);
				if ((c < '0' || c > '9') && (c < 'A' || c > 'F') && (c < 'a' || c > 'f'))
				{
					return false;
				}
			}
			return true;
		}

		public override void CGIHIPMLBFG()
		{
		}

		public override void GGMBBFPLMHH()
		{
			foreach (var item in KMLCOCIKIME)
			{
				UnityEngine.Debug.LogError("Reset: " + item.Item1);
			}
			KMLCOCIKIME.Clear();
			while (DIHJPHDDPKF.Count > 0)
			{
				(string, Type, string) tuple = DIHJPHDDPKF.Dequeue();
				OICJMIIHMCL(tuple.Item1, tuple.Item2, tuple.Item3);
			}
			FieldInfo field = typeof(Addressables).GetField("m_AddressablesInstance", BindingFlags.Static | BindingFlags.NonPublic);
			if (field != null)
			{
				object value = field.GetValue(null);
				if (value != null)
				{
					FieldInfo field2 = value.GetType().GetField("m_resultToHandle", BindingFlags.Instance | BindingFlags.NonPublic);
					if (field2 != null && field2.GetValue(value) is Dictionary<object, AsyncOperationHandle> dictionary)
					{
						foreach (KeyValuePair<object, AsyncOperationHandle> item2 in dictionary)
						{
							UnityEngine.Debug.LogError($"{item2.Key} =============== {item2.Value}");
						}
					}
				}
			}
			GBELNCBNJMO.Clear();
			Addressables.InternalIdTransformFunc = null;
			Addressables.AssetBundleReleaseStreamFunc = null;
			Addressables.CreateAssetBundleStreamFunc = null;
			if (JKGPIJHFFHK.IsValid())
			{
				IResourceLocator result = JKGPIJHFFHK.Result;
				Addressables.RemoveResourceLocator(JKGPIJHFFHK.Result);
				result.Release();
				Addressables.Release(JKGPIJHFFHK);
			}
			ICIDCNCKHCO.DHANMJGGAFN();
			MOENPFLIPDO.Clear();
		}

		public override void IGPEACJJBBH(string LJOKKHADJFE, LoadSceneMode AFEGDGALILF, object LCHDHKPOFMB, Action<float> HCOOIDAADAF, Action<object> MPKADOCJKHE)
		{
			AsyncOperationHandle<SceneInstance> asyncOperationHandle = Addressables.LoadSceneAsync(IGNFJIKEBAI(LJOKKHADJFE), AFEGDGALILF);
			PHJCGNBBFBJ pHJCGNBBFBJ = NOPDEEHMAKM.KIOMHMGBHLJ();
			pHJCGNBBFBJ.LPGHBBNLIFA(asyncOperationHandle, LCHDHKPOFMB, HCOOIDAADAF, MPKADOCJKHE);
			KDJENKHABOG.Add(pHJCGNBBFBJ);
			if (AFEGDGALILF == LoadSceneMode.Single)
			{
				foreach (KeyValuePair<string, HashSet<KeyValuePair<Type, AsyncOperationHandle>>> item in BJOHMCLNHMI)
				{
					if (PLDPJBKKDAD.TryGetValue(item.Key, out var value))
					{
						value.AddRange(item.Value);
						HHJHLEBGAKD.GCOIBHGFMOC(item.Value);
					}
					else
					{
						PLDPJBKKDAD.Add(item.Key, item.Value);
					}
				}
				BJOHMCLNHMI.Clear();
			}
			else if (!JPMDDGFHMCG.ContainsKey(LJOKKHADJFE))
			{
				JPMDDGFHMCG.Add(LJOKKHADJFE, asyncOperationHandle);
			}
			else
			{
				LoggerHelper.Error("AddressableResourceLoader error repeat load:" + LJOKKHADJFE);
			}
		}

		public override NMEBCHNIBHO GAJCAICABIB<T>(string LJOKKHADJFE, Action<string, UnityEngine.Object, object> JJKNCOLEFOO, object LCHDHKPOFMB, string BLGBDLJPMIG = "code-load")
		{
			KMLCOCIKIME.Enqueue(ValueTuple.Create(LJOKKHADJFE, typeof(T), JJKNCOLEFOO, LCHDHKPOFMB, BLGBDLJPMIG));
			return null;
		}

		internal override JJNCFDMAGDE IIPKJCDBLJD(string IEIFLFMLMGD)
		{
			if (/*Error near IL_0005: Stack underflow*/ > /*Error near IL_0005: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0006: Stack underflow*/ <= /*Error near IL_0006: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}

		public override void BEOAPPDEEOK()
		{
		}

		public override Dictionary<string, List<string>> DPKEHBDKJCC()
		{
			Dictionary<string, List<string>> dictionary = new Dictionary<string, List<string>>();
			Dictionary<string, AsyncOperationHandle<SceneInstance>> jPMDDGFHMCG = JPMDDGFHMCG;
			if (jPMDDGFHMCG != null && jPMDDGFHMCG.Count > 0)
			{
				foreach (KeyValuePair<string, AsyncOperationHandle<SceneInstance>> item in JPMDDGFHMCG)
				{
					dictionary.Add(item.Key ?? "", new List<string> { item.Value.Result.Scene.name ?? "" });
				}
			}
			Dictionary<string, HashSet<KeyValuePair<Type, AsyncOperationHandle>>> bJOHMCLNHMI = BJOHMCLNHMI;
			if (bJOHMCLNHMI != null && bJOHMCLNHMI.Count > 0)
			{
				foreach (KeyValuePair<string, HashSet<KeyValuePair<Type, AsyncOperationHandle>>> item2 in BJOHMCLNHMI)
				{
					List<string> list = new List<string>();
					foreach (KeyValuePair<Type, AsyncOperationHandle> item3 in item2.Value)
					{
						if (item3.Value.IsValid())
						{
							list.Add($"{item3.Key}-{item3.Value.Result}");
						}
						else
						{
							list.Add($"{item3.Key}-{item3.Value.DebugName}");
						}
					}
					dictionary.Add(item2.Key ?? "", list);
				}
			}
			return dictionary;
		}

		internal override JJNCFDMAGDE AJPPHAJLNOA(string AIAFJJENNMK)
		{
			if (/*Error near IL_0005: Stack underflow*/ > /*Error near IL_0005: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0006: Stack underflow*/ <= /*Error near IL_0006: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}

		private string DCEPMIDLHCC(IResourceLocation CIFGCLAPDHI)
		{
			if (ENDFBIDIBLM.EJFKOLNJNDA(CIFGCLAPDHI.InternalId, out var AANCOLACKNB))
			{
				return AANCOLACKNB;
			}
			AANCOLACKNB = CIFGCLAPDHI.InternalId;
			if (CIFGCLAPDHI.InternalId.StartsWith("0\\") || CIFGCLAPDHI.InternalId.StartsWith("0/"))
			{
				string text = Path.Combine(FECPOGMBBIK, CIFGCLAPDHI.InternalId.Substring(2));
				AANCOLACKNB = ((!File.Exists(text)) ? Path.Combine(BCFIJMHBBCG, CIFGCLAPDHI.InternalId.Substring(2)) : text);
			}
			ENDFBIDIBLM.IOBENOIMPFL(CIFGCLAPDHI.InternalId, AANCOLACKNB);
			return AANCOLACKNB;
		}
	}

	internal struct PMPMEAMHHNA : IEquatable<PMPMEAMHHNA>
	{
		private delegate UnityEngine.Object MMPIEMNENCO(int MGLGPBPNLAI);

		private static MMPIEMNENCO KNHNLBIEOKM = (MMPIEMNENCO)typeof(UnityEngine.Object).GetMethod("FindObjectFromInstanceID", BindingFlags.Static | BindingFlags.NonPublic).CreateDelegate(typeof(MMPIEMNENCO));

		private readonly int MGCMLKDBPNN;

		private int BOMDGGHEFOH;

		public Type GPKFJNBHPEA;

		[CompilerGenerated]
		private UnityEngine.Object HJECIPAHCOM__BackingField;

		public UnityEngine.Object KKGEHCPMFDC
		{
			[CompilerGenerated]
			get
			{
				return HJECIPAHCOM__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				HJECIPAHCOM__BackingField = value;
			}
		}

		public override int GetHashCode()
		{
			return (((((MGCMLKDBPNN * 397) ^ BOMDGGHEFOH) * 397) ^ ((GPKFJNBHPEA != null) ? GPKFJNBHPEA.GetHashCode() : 0)) * 397) ^ ((KKGEHCPMFDC != null) ? KKGEHCPMFDC.GetHashCode() : 0);
		}

		[SpecialName]
		public static bool DPCKPIFHMEG(PMPMEAMHHNA MDANKFBCFDK, PMPMEAMHHNA KOKKONFAHHP)
		{
			return MDANKFBCFDK.Equals(KOKKONFAHHP);
		}

		public bool Equals(PMPMEAMHHNA FAGMGGJEEDO)
		{
			if (MGCMLKDBPNN == FAGMGGJEEDO.MGCMLKDBPNN && BOMDGGHEFOH == FAGMGGJEEDO.BOMDGGHEFOH && object.Equals(GPKFJNBHPEA, FAGMGGJEEDO.GPKFJNBHPEA))
			{
				return object.Equals(KKGEHCPMFDC, FAGMGGJEEDO.KKGEHCPMFDC);
			}
			return false;
		}

		public override bool Equals(object BPNAMLNEDMJ)
		{
			if (BPNAMLNEDMJ is PMPMEAMHHNA fAGMGGJEEDO)
			{
				return Equals(fAGMGGJEEDO);
			}
			return false;
		}

		[SpecialName]
		public static bool IBNIKKECHNI(PMPMEAMHHNA MDANKFBCFDK, PMPMEAMHHNA KOKKONFAHHP)
		{
			return !MDANKFBCFDK.Equals(KOKKONFAHHP);
		}

		public PMPMEAMHHNA(UnityEngine.Object BPNAMLNEDMJ)
		{
			GPKFJNBHPEA = BPNAMLNEDMJ.GetType();
			KKGEHCPMFDC = BPNAMLNEDMJ;
			BOMDGGHEFOH = BPNAMLNEDMJ.GetInstanceID();
			MGCMLKDBPNN = BPNAMLNEDMJ.GetHashCode();
		}
	}

	internal class BNMFONICBFC : MHENBDMLMAE
	{
		private Dictionary<string, PMPMEAMHHNA> FBCJEMACHKE = new Dictionary<string, PMPMEAMHHNA>();

		private Dictionary<PMPMEAMHHNA, int> HKAJBLKPFFD = new Dictionary<PMPMEAMHHNA, int>();

		internal Dictionary<PMPMEAMHHNA, Dictionary<string, int>> LIGOMNBPGLL = new Dictionary<PMPMEAMHHNA, Dictionary<string, int>>();

		private Type NLJOCIFGEKK;

		private static string JAFHPFEHMLH = typeof(UnityEngine.Object).FullName;

		internal string BELCOBHJFPH;

		public bool AJNDINDCNLL(Type PAPJDGEPNMB)
		{
			Type type = BOBGHFFKMCI(PAPJDGEPNMB);
			if (type != null && FBCJEMACHKE.TryGetValue(type.FullName, out var value))
			{
				return value.KKGEHCPMFDC != null;
			}
			return false;
		}

		public UnityEngine.Object HNGMIPAOACC(Type PHNANKMNDCO, string BLGBDLJPMIG, bool MHDIFMNDPBD)
		{
			Type type = BOBGHFFKMCI(PHNANKMNDCO);
			PMPMEAMHHNA GPOBGIEPJFC = FBCJEMACHKE.get_Item(type.FullName);
			if (MHDIFMNDPBD)
			{
				HKAJBLKPFFD.get_Item(GPOBGIEPJFC)++;
				AHGELINLLNC(ref GPOBGIEPJFC, BLGBDLJPMIG);
			}
			return GPOBGIEPJFC.KKGEHCPMFDC;
		}

		private void IGLOJJDBJKB(Type LMBHOHNMDID, UnityEngine.Object BPHHALPPCME)
		{
			PMPMEAMHHNA key = new PMPMEAMHHNA(BPHHALPPCME);
			FBCJEMACHKE.Add(LMBHOHNMDID.FullName, new PMPMEAMHHNA(BPHHALPPCME));
			if (!HKAJBLKPFFD.ContainsKey(key))
			{
				HKAJBLKPFFD.Add(key, 1);
			}
		}

		public void NDLECPGJIOG(Type PAPJDGEPNMB, string KAGLNKBCLFA)
		{
			Type type = BOBGHFFKMCI(PAPJDGEPNMB);
			if (!(type == null))
			{
				PMPMEAMHHNA GPOBGIEPJFC = FBCJEMACHKE.get_Item(type.FullName);
				NEAJJCIPFON(ref GPOBGIEPJFC, KAGLNKBCLFA);
				HKAJBLKPFFD.get_Item(GPOBGIEPJFC)--;
			}
		}

		private void NEAJJCIPFON(ref PMPMEAMHHNA GPOBGIEPJFC, string KAGLNKBCLFA)
		{
			if (Singleton<AHLDGDCHIPA>.Instance.JFFGIODBODO && LIGOMNBPGLL.TryGetValue(GPOBGIEPJFC, out var value) && value.TryGetValue(KAGLNKBCLFA, out var value2) && value2 > 0)
			{
				value2--;
				value.set_Item(KAGLNKBCLFA, value2);
			}
		}

		public void FKOBMPGDPFP(string AIAFJJENNMK)
		{
			BELCOBHJFPH = AIAFJJENNMK;
		}

		private void AHGELINLLNC(ref PMPMEAMHHNA GPOBGIEPJFC, string BLGBDLJPMIG)
		{
			if (Singleton<AHLDGDCHIPA>.Instance.JFFGIODBODO)
			{
				if (!LIGOMNBPGLL.TryGetValue(GPOBGIEPJFC, out var value))
				{
					value = global::CBJBMMNFNCJ<Dictionary<string, int>>.BPNNBLKPKGL();
					LIGOMNBPGLL.Add(GPOBGIEPJFC, value);
				}
				if (!value.ContainsKey(BLGBDLJPMIG))
				{
					value.Add(BLGBDLJPMIG, 0);
				}
				value.get_Item(BLGBDLJPMIG)++;
			}
		}

		public void PMOAKGBKGMM<T>(UnityEngine.Object BPHHALPPCME) where T : UnityEngine.Object
		{
			PMOAKGBKGMM(typeof(T), BPHHALPPCME);
		}

		public void PMOAKGBKGMM(Type PHNANKMNDCO, UnityEngine.Object BPHHALPPCME)
		{
			if (NLJOCIFGEKK == null)
			{
				NLJOCIFGEKK = BPHHALPPCME.GetType();
			}
			Type type = BPHHALPPCME.GetType();
			if (!AJNDINDCNLL(type))
			{
				IGLOJJDBJKB(type, BPHHALPPCME);
			}
			Type type2 = BOBGHFFKMCI(PHNANKMNDCO);
			if (type2 != null && type2.IsAssignableFrom(type) && !AJNDINDCNLL(PHNANKMNDCO))
			{
				IGLOJJDBJKB(PHNANKMNDCO, BPHHALPPCME);
			}
		}

		private Type BOBGHFFKMCI(Type PAPJDGEPNMB)
		{
			Type type = PAPJDGEPNMB;
			if (type.FullName == JAFHPFEHMLH)
			{
				type = NLJOCIFGEKK;
			}
			return type;
		}

		public void Clear()
		{
			FBCJEMACHKE.Clear();
			HKAJBLKPFFD.Clear();
			NLJOCIFGEKK = null;
			BELCOBHJFPH = null;
			foreach (KeyValuePair<PMPMEAMHHNA, Dictionary<string, int>> item in LIGOMNBPGLL)
			{
				item.Value.Clear();
				global::CBJBMMNFNCJ<Dictionary<string, int>>.ReleaseGlobal(item.Value);
			}
			LIGOMNBPGLL.Clear();
		}

		public bool JEOMMFOBBAE()
		{
			bool result = true;
			foreach (KeyValuePair<PMPMEAMHHNA, int> item in HKAJBLKPFFD)
			{
				if (item.Value > 1 && item.Key.KKGEHCPMFDC != null)
				{
					result = false;
					break;
				}
			}
			return result;
		}

		public Dictionary<PMPMEAMHHNA, int> AIPOELBNNIB()
		{
			return HKAJBLKPFFD;
		}
	}

	internal class HGOPIJEFBCH : JEDMIKIIJHJ
	{
		[CompilerGenerated]
		private sealed class IKCHKCGAMHH : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			object IEnumerator<object>.Current
			{
				[DebuggerHidden]
				get
				{
					if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					((float[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = (float)((double[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/];
					if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0006: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					_ = 4;
					/*Error: End of method reached without returning.*/;
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					((float[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = (float)((double[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/];
					if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0006: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					_ = 4;
					/*Error: End of method reached without returning.*/;
				}
			}

			[DebuggerHidden]
			public IKCHKCGAMHH(int _003C_003E1__state)
			{
				this._003C_003E1__state = _003C_003E1__state;
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				if (_003C_003E1__state != 0)
				{
					return false;
				}
				_003C_003E1__state = -1;
				return false;
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
				throw new NotSupportedException();
			}
		}

		public override void GGMBBFPLMHH()
		{
		}

		public override void CGIHIPMLBFG()
		{
		}

		internal override JJNCFDMAGDE AJPPHAJLNOA(string AIAFJJENNMK)
		{
			/*Error: Read out of bounds.*/;
		}

		public override void DEAGFOOGAHP(string AIAFJJENNMK, Type PAPJDGEPNMB, string KAGLNKBCLFA = "code-load")
		{
		}

		public override void CEFACMAMGJM(string LJOKKHADJFE)
		{
		}

		public override NMEBCHNIBHO GAJCAICABIB<T>(string LJOKKHADJFE, Action<string, UnityEngine.Object, object> JJKNCOLEFOO, object LCHDHKPOFMB, string BLGBDLJPMIG = "code-load")
		{
			if (/*Error near IL_0005: Stack underflow*/ > /*Error near IL_0005: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0006: Stack underflow*/ <= /*Error near IL_0006: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}

		public override bool GOLMNENDKEE(string LJOKKHADJFE)
		{
			/*Error: Stack underflow*/;
			_ = 8;
			/*Error: End of method reached without returning.*/;
		}

		[IteratorStateMachine(typeof(IKCHKCGAMHH))]
		public override IEnumerator ANFBOMEDNPK()
		{
			//yield-return decompiler failed: Could not find currentField
			return new IKCHKCGAMHH(0);
		}

		public override void Update()
		{
		}

		public override void BEOAPPDEEOK()
		{
		}

		public override void IGPEACJJBBH(string LJOKKHADJFE, LoadSceneMode AFEGDGALILF, object LCHDHKPOFMB, Action<float> HCOOIDAADAF, Action<object> MPKADOCJKHE)
		{
		}

		public override T EOOJPPCBNLE<T>(string LJOKKHADJFE, string BLGBDLJPMIG = "code-load")
		{
			return null;
		}

		internal override JJNCFDMAGDE IIPKJCDBLJD(string IEIFLFMLMGD)
		{
			/*Error: Read out of bounds.*/;
		}

		public override void EMINPLGLKOL(ref Dictionary<string, Dictionary<string, int>> PLDNADKNAIA)
		{
		}
	}

	internal class LCAGGLPDMAN : JEDMIKIIJHJ
	{
		private class EEPBNLJIEHO : BCPLLPCFNAE
		{
			protected override void NHGKFKKGIMH(string AIAFJJENNMK, ICollection<string> PLDNADKNAIA)
			{
				if (/*Error near IL_0005: Stack underflow*/ > /*Error near IL_0005: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0006: Stack underflow*/ <= /*Error near IL_0006: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error: End of method reached without returning.*/;
			}

			public unsafe EEPBNLJIEHO(LCAGGLPDMAN PKIDNMFEDKI)
			{
				//IL_0004: Invalid comparison between Unknown and I4
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				*(_003F*)(nint)/*Error near IL_0003: Stack underflow*/ = /*Error near IL_0003: Stack underflow*/;
				if ((int)/*Error near IL_0006: Stack underflow*/ > (int)checked((sbyte)/*Error near IL_0004: Stack underflow*/))
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		private class OKPEOFHCHFO : NMEBCHNIBHO, MHENBDMLMAE
		{
			private struct CCFGGLHIKOM(Action<string, UnityEngine.Object, object> JJKNCOLEFOO, object LCHDHKPOFMB, bool MHDIFMNDPBD, string BLGBDLJPMIG)
			{
				public Action<string, UnityEngine.Object, object> EKNGGLBKLLF = JJKNCOLEFOO;

				public object CEGOMBCLFEM = LCHDHKPOFMB;

				public bool IFMEEGNCODI = MHDIFMNDPBD;

				public string KAFEBICEFDL = BLGBDLJPMIG;
			}

			private enum OHKBEHKIDBB
			{
				None,
				FakeLoadingAssetBundle,
				FakeLoadingAsset,
				FakeWaitDependAsset,
				End
			}

			private string JAICMILLMCH;

			[CompilerGenerated]
			private Type EMHJLNBEEPG__BackingField;

			private readonly List<CCFGGLHIKOM> KJPABGLINBD = new List<CCFGGLHIKOM>();

			private readonly List<string> HEABAOKOHBC = new List<string>();

			private bool AAFMDLHMOGA = true;

			private OHKBEHKIDBB PJOOGKPLNMM;

			private LCAGGLPDMAN LJMAHMHPFKL;

			private float IAEPFGBJFCI;

			public Type CLMNOIMJJMM
			{
				[CompilerGenerated]
				get
				{
					return EMHJLNBEEPG__BackingField;
				}
				[CompilerGenerated]
				private set
				{
					EMHJLNBEEPG__BackingField = value;
				}
			}

			public void Clear()
			{
				AAFMDLHMOGA = false;
				KJPABGLINBD.Clear();
				HEABAOKOHBC.Clear();
				JAICMILLMCH = null;
				CLMNOIMJJMM = null;
				PJOOGKPLNMM = OHKBEHKIDBB.None;
			}

			private void GHCPMAFPGOI()
			{
				AAFMDLHMOGA = false;
				foreach (CCFGGLHIKOM item in KJPABGLINBD)
				{
					UnityEngine.Object arg = LJMAHMHPFKL.NHOAAKJGODJ(JAICMILLMCH, CLMNOIMJJMM, item.KAFEBICEFDL);
					item.EKNGGLBKLLF?.Invoke(JAICMILLMCH, arg, item.CEGOMBCLFEM);
				}
				PJOOGKPLNMM = OHKBEHKIDBB.End;
			}

			public void Update()
			{
				if (!AFFJPPPMDLD())
				{
					return;
				}
				switch (PJOOGKPLNMM)
				{
				case OHKBEHKIDBB.None:
					IAEPFGBJFCI = 0f;
					PJOOGKPLNMM = OHKBEHKIDBB.FakeLoadingAssetBundle;
					break;
				case OHKBEHKIDBB.FakeLoadingAssetBundle:
					IAEPFGBJFCI += UnityEngine.Random.Range(0f, 0.1f);
					PJOOGKPLNMM = OHKBEHKIDBB.FakeWaitDependAsset;
					break;
				case OHKBEHKIDBB.FakeWaitDependAsset:
					IAEPFGBJFCI += UnityEngine.Random.Range(0f, 0.1f);
					PJOOGKPLNMM = OHKBEHKIDBB.FakeLoadingAsset;
					break;
				case OHKBEHKIDBB.FakeLoadingAsset:
					if (IAEPFGBJFCI < 0f)
					{
						GHCPMAFPGOI();
					}
					else
					{
						IAEPFGBJFCI -= Time.deltaTime;
					}
					break;
				case OHKBEHKIDBB.End:
					break;
				}
			}

			public void OKHKBENHBFN(Action<string, UnityEngine.Object, object> JJKNCOLEFOO, object LCHDHKPOFMB, bool MHDIFMNDPBD, string BLGBDLJPMIG)
			{
				KJPABGLINBD.Add(new CCFGGLHIKOM(JJKNCOLEFOO, LCHDHKPOFMB, MHDIFMNDPBD, BLGBDLJPMIG));
			}

			public bool AFFJPPPMDLD()
			{
				return AAFMDLHMOGA;
			}

			public void PEEKCGBNGIF(LCAGGLPDMAN PKIDNMFEDKI, string BLGBDLJPMIG, string AIAFJJENNMK, Type BGIAJHPDEDA, IEnumerable<string> DFIABMCAECG, Action<string, UnityEngine.Object, object> JJKNCOLEFOO, object LCHDHKPOFMB, bool MHDIFMNDPBD)
			{
				LJMAHMHPFKL = PKIDNMFEDKI;
				JAICMILLMCH = AIAFJJENNMK;
				CLMNOIMJJMM = BGIAJHPDEDA;
				HEABAOKOHBC.AddRange(DFIABMCAECG);
				KJPABGLINBD.Add(new CCFGGLHIKOM(JJKNCOLEFOO, LCHDHKPOFMB, MHDIFMNDPBD, BLGBDLJPMIG));
				AAFMDLHMOGA = true;
				PJOOGKPLNMM = OHKBEHKIDBB.None;
				IAEPFGBJFCI = 0f;
			}
		}

		private class CKLLOMCGJJK
		{
			private string JAICMILLMCH;

			private readonly Action<string, UnityEngine.Object, object> LJOGCGDCEKB;

			private LoadSceneMode CEOLGJGNHPN;

			private AsyncOperation NCAAIJBNBJD;

			private Action<float> NFAGCGHAEMG;

			private Action<object> JECLNICKNBA;

			private bool AAFMDLHMOGA;

			private object CJCNPNHPIMH;

			public CKLLOMCGJJK(string AIAFJJENNMK, LoadSceneMode AFEGDGALILF, object LCHDHKPOFMB, Action<float> HCOOIDAADAF, Action<object> MPKADOCJKHE)
			{
				JAICMILLMCH = AIAFJJENNMK;
				CEOLGJGNHPN = AFEGDGALILF;
				NFAGCGHAEMG = HCOOIDAADAF;
				JECLNICKNBA = MPKADOCJKHE;
				CJCNPNHPIMH = LCHDHKPOFMB;
				AAFMDLHMOGA = true;
			}

			public void Update()
			{
				if (AFFJPPPMDLD())
				{
					_ = NCAAIJBNBJD;
					if (NCAAIJBNBJD.isDone)
					{
						AAFMDLHMOGA = false;
						JECLNICKNBA?.Invoke(CJCNPNHPIMH);
					}
					else
					{
						NFAGCGHAEMG?.Invoke(NCAAIJBNBJD.progress);
					}
				}
			}

			public bool AFFJPPPMDLD()
			{
				return AAFMDLHMOGA;
			}
		}

		[CompilerGenerated]
		private sealed class AIALGMEGHGN : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			object IEnumerator<object>.Current
			{
				[DebuggerHidden]
				get
				{
					if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					/*Error near IL_0002: Unknown opcode: 0xE2*/;
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					/*Error near IL_0002: Unknown opcode: 0xE2*/;
				}
			}

			[DebuggerHidden]
			public AIALGMEGHGN(int _003C_003E1__state)
			{
				this._003C_003E1__state = _003C_003E1__state;
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				if (_003C_003E1__state != 0)
				{
					return false;
				}
				_003C_003E1__state = -1;
				return false;
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
				throw new NotSupportedException();
			}
		}

		private Dictionary<string, BNMFONICBFC> FBCJEMACHKE = new Dictionary<string, BNMFONICBFC>(256);

		private List<string> OBNAOPMGPMJ = new List<string>();

		private global::CBJBMMNFNCJ<BNMFONICBFC> LKOPEHCNOJC = new global::CBJBMMNFNCJ<BNMFONICBFC>(256);

		private List<CKLLOMCGJJK> MLEBIDJFMGE = new List<CKLLOMCGJJK>();

		private BCPLLPCFNAE IPPFFNFFHBH;

		private List<AssetBundleBuildInfo> ADNJBIJDINP = new List<AssetBundleBuildInfo>();

		private DateTime PDONBHEPDCL;

		private const long OHBIAGMDLPL = 30000L;

		private AsyncOperation HDFFAHPIGCL;

		private static global::CBJBMMNFNCJ<OKPEOFHCHFO> IMIFKMMIEKN = new global::CBJBMMNFNCJ<OKPEOFHCHFO>(512);

		private Dictionary<string, List<OKPEOFHCHFO>> DGHKMBCEHHH = new Dictionary<string, List<OKPEOFHCHFO>>();

		private global::CBJBMMNFNCJ<List<OKPEOFHCHFO>> DNBMBAMGINC = new global::CBJBMMNFNCJ<List<OKPEOFHCHFO>>(4);

		private StringBuilder HNPMFHFIMGD = new StringBuilder();

		[IteratorStateMachine(typeof(AIALGMEGHGN))]
		public override IEnumerator ANFBOMEDNPK()
		{
			//yield-return decompiler failed: Could not find currentField
			return new AIALGMEGHGN(0);
		}

		public override void CEFACMAMGJM(string LJOKKHADJFE)
		{
		}

		public override void BEOAPPDEEOK()
		{
		}

		public override void CGIHIPMLBFG()
		{
			OBNAOPMGPMJ.Clear();
			foreach (KeyValuePair<string, BNMFONICBFC> item in FBCJEMACHKE)
			{
				if (item.Value.JEOMMFOBBAE())
				{
					OBNAOPMGPMJ.Add(item.Key);
				}
			}
			foreach (string item2 in OBNAOPMGPMJ)
			{
				BNMFONICBFC bPNAMLNEDMJ = FBCJEMACHKE.get_Item(item2);
				FBCJEMACHKE.Remove(item2);
				LKOPEHCNOJC.GCOIBHGFMOC(bPNAMLNEDMJ);
			}
			OBNAOPMGPMJ.Clear();
		}

		public override NMEBCHNIBHO GAJCAICABIB<T>(string AIAFJJENNMK, Action<string, UnityEngine.Object, object> JJKNCOLEFOO, object LCHDHKPOFMB, string BLGBDLJPMIG = "code-load")
		{
			if (Application.isPlaying)
			{
				bool mHDIFMNDPBD = false;
				ONILKAEACIP<T>(AIAFJJENNMK, out var NIHDKNHPECH);
				if (NIHDKNHPECH != null)
				{
					NIHDKNHPECH.OKHKBENHBFN(JJKNCOLEFOO, LCHDHKPOFMB, mHDIFMNDPBD, BLGBDLJPMIG);
				}
				else
				{
					NIHDKNHPECH = IMIFKMMIEKN.KIOMHMGBHLJ();
					NIHDKNHPECH.PEEKCGBNGIF(this, BLGBDLJPMIG, AIAFJJENNMK, typeof(T), Array.Empty<string>(), JJKNCOLEFOO, LCHDHKPOFMB, mHDIFMNDPBD);
					if (!DGHKMBCEHHH.ContainsKey(AIAFJJENNMK))
					{
						List<OKPEOFHCHFO> list = DNBMBAMGINC.KIOMHMGBHLJ();
						list.Clear();
						DGHKMBCEHHH.Add(AIAFJJENNMK, list);
					}
					DGHKMBCEHHH.get_Item(AIAFJJENNMK).Add(NIHDKNHPECH);
				}
				return NIHDKNHPECH;
			}
			T arg = EOOJPPCBNLE<T>(AIAFJJENNMK);
			JJKNCOLEFOO(AIAFJJENNMK, arg, LCHDHKPOFMB);
			return null;
		}

		public override T EOOJPPCBNLE<T>(string LJOKKHADJFE, string BLGBDLJPMIG = "code-load")
		{
			return NHOAAKJGODJ(LJOKKHADJFE, typeof(T), BLGBDLJPMIG) as T;
		}

		public override void Update()
		{
			if (MLEBIDJFMGE.Count != 0)
			{
				for (int num = MLEBIDJFMGE.Count - 1; num >= 0; num--)
				{
					if (MLEBIDJFMGE.get_Item(num).AFFJPPPMDLD())
					{
						MLEBIDJFMGE.get_Item(num).Update();
					}
					else
					{
						MLEBIDJFMGE.Remove(MLEBIDJFMGE.get_Item(num));
					}
				}
				return;
			}
			if (DGHKMBCEHHH.Count != 0)
			{
				Dictionary<string, List<OKPEOFHCHFO>> dictionary = global::CBJBMMNFNCJ<Dictionary<string, List<OKPEOFHCHFO>>>.BPNNBLKPKGL();
				dictionary.Clear();
				foreach (KeyValuePair<string, List<OKPEOFHCHFO>> item in DGHKMBCEHHH)
				{
					dictionary.Add(item.Key, item.Value);
				}
				{
					foreach (KeyValuePair<string, List<OKPEOFHCHFO>> item2 in dictionary)
					{
						for (int num2 = item2.Value.Count - 1; num2 >= 0; num2--)
						{
							if (item2.Value.get_Item(num2).AFFJPPPMDLD())
							{
								item2.Value.get_Item(num2).Update();
							}
							else
							{
								IMIFKMMIEKN.GCOIBHGFMOC(item2.Value.get_Item(num2));
								item2.Value.Remove(item2.Value.get_Item(num2));
							}
						}
						if (item2.Value.Count == 0)
						{
							DNBMBAMGINC.GCOIBHGFMOC(item2.Value);
							DGHKMBCEHHH.Remove(item2.Key);
						}
					}
					return;
				}
			}
			if (!((DateTime.Now - PDONBHEPDCL).TotalMilliseconds < 30000.0))
			{
				PDONBHEPDCL = DateTime.Now;
				CGIHIPMLBFG();
				if (HDFFAHPIGCL != null)
				{
					_ = HDFFAHPIGCL.isDone;
				}
			}
		}

		private void JNLACKGCCHJ(string LJOKKHADJFE)
		{
		}

		private bool BPHKFJDEIFJ(string LJOKKHADJFE)
		{
			/*Error: Stack underflow*/;
			_ = 8;
			/*Error: End of method reached without returning.*/;
		}

		public override void GGMBBFPLMHH()
		{
			foreach (KeyValuePair<string, BNMFONICBFC> item in FBCJEMACHKE)
			{
				LKOPEHCNOJC.GCOIBHGFMOC(item.Value);
			}
			FBCJEMACHKE.Clear();
			MLEBIDJFMGE.Clear();
		}

		internal override JJNCFDMAGDE IIPKJCDBLJD(string IEIFLFMLMGD)
		{
			/*Error: Read out of bounds.*/;
		}

		public override int EKMKPPIDLOB()
		{
			return MLEBIDJFMGE.Count;
		}

		internal override JJNCFDMAGDE AJPPHAJLNOA(string AIAFJJENNMK)
		{
			/*Error: Read out of bounds.*/;
		}

		public UnityEngine.Object NHOAAKJGODJ(string LJOKKHADJFE, Type NIBPJNFAFLJ, string BLGBDLJPMIG = "code-load")
		{
			if (BPHKFJDEIFJ(LJOKKHADJFE))
			{
				UnityEngine.Debug.LogError("资源禁止通过路径直接加载，该资源会按IM规则构建且不会写入Addressable address:" + LJOKKHADJFE);
				return null;
			}
			if (!GOLMNENDKEE(LJOKKHADJFE))
			{
				UnityEngine.Debug.LogError("不存在资源:" + LJOKKHADJFE);
				JNLACKGCCHJ(LJOKKHADJFE);
				return null;
			}
			LJOKKHADJFE = GCCGMFIFPAB(LJOKKHADJFE);
			if (!IPPFFNFFHBH.DMHPCDPNLDH(BLGBDLJPMIG, LJOKKHADJFE))
			{
				return null;
			}
			if (FBCJEMACHKE.ContainsKey(LJOKKHADJFE))
			{
				FBCJEMACHKE.get_Item(LJOKKHADJFE).AJNDINDCNLL(NIBPJNFAFLJ);
			}
			return FBCJEMACHKE.get_Item(LJOKKHADJFE).HNGMIPAOACC(NIBPJNFAFLJ, BLGBDLJPMIG, MHDIFMNDPBD: true);
		}

		public override void IGPEACJJBBH(string LJOKKHADJFE, LoadSceneMode AFEGDGALILF, object LCHDHKPOFMB, Action<float> HCOOIDAADAF, Action<object> MPKADOCJKHE)
		{
			string lJOKKHADJFE = LJOKKHADJFE;
			LJOKKHADJFE = GCCGMFIFPAB(lJOKKHADJFE);
			MLEBIDJFMGE.Add(new CKLLOMCGJJK(LJOKKHADJFE, AFEGDGALILF, LCHDHKPOFMB, HCOOIDAADAF, MPKADOCJKHE));
		}

		public override void EMINPLGLKOL(ref Dictionary<string, Dictionary<string, int>> PLDNADKNAIA)
		{
			foreach (KeyValuePair<string, Dictionary<string, int>> PLDNADKNAIum in PLDNADKNAIA)
			{
				PLDNADKNAIum.Value.Clear();
			}
			if (!PLDNADKNAIA.ContainsKey("EditorResource"))
			{
				PLDNADKNAIA.Add("EditorResource", new Dictionary<string, int>());
			}
			foreach (KeyValuePair<string, BNMFONICBFC> item in FBCJEMACHKE)
			{
				foreach (KeyValuePair<PMPMEAMHHNA, int> item2 in item.Value.AIPOELBNNIB())
				{
					if (item2.Value != 0)
					{
						PLDNADKNAIA.get_Item("EditorResource").Add($"{item.Key}({item2.Key.GPKFJNBHPEA})", item2.Value);
					}
				}
			}
		}

		public override void DEAGFOOGAHP(string AIAFJJENNMK, Type PAPJDGEPNMB, string KAGLNKBCLFA = "code-load")
		{
			AIAFJJENNMK = GCCGMFIFPAB(AIAFJJENNMK);
			if (FBCJEMACHKE.ContainsKey(AIAFJJENNMK) && FBCJEMACHKE.get_Item(AIAFJJENNMK).AJNDINDCNLL(PAPJDGEPNMB))
			{
				FBCJEMACHKE.get_Item(AIAFJJENNMK).NDLECPGJIOG(PAPJDGEPNMB, KAGLNKBCLFA);
			}
		}

		public override bool GOLMNENDKEE(string LJOKKHADJFE)
		{
			/*Error: Stack underflow*/;
			_ = 8;
			/*Error: End of method reached without returning.*/;
		}

		public LCAGGLPDMAN(List<AssetBundleBuildInfo> JCKGIKALJGH)
		{
			ADNJBIJDINP.AddRange(JCKGIKALJGH);
			IPPFFNFFHBH = new EEPBNLJIEHO(this);
		}

		private void ONILKAEACIP<T>(string LJOKKHADJFE, out OKPEOFHCHFO NIHDKNHPECH)
		{
			NIHDKNHPECH = null;
			if (!DGHKMBCEHHH.ContainsKey(LJOKKHADJFE))
			{
				return;
			}
			foreach (OKPEOFHCHFO item in DGHKMBCEHHH.get_Item(LJOKKHADJFE))
			{
				if (item.CLMNOIMJJMM == typeof(T) && item.AFFJPPPMDLD())
				{
					NIHDKNHPECH = item;
					break;
				}
			}
		}
	}

	private struct OGKJELDENAA(string LJOKKHADJFE, StackTrace OKCDJEBPNLL)
	{
		private readonly string BELCOBHJFPH = LJOKKHADJFE;

		private readonly StackTrace OCECKAFCOOI = OKCDJEBPNLL;

		private string FKNGINCOLCB = null;

		public override string ToString()
		{
			if (string.IsNullOrEmpty(FKNGINCOLCB))
			{
				if (OCECKAFCOOI == null)
				{
					FKNGINCOLCB = "DebugInfo信息丢失";
				}
				else
				{
					FKNGINCOLCB = "AssetPath:" + BELCOBHJFPH + " \n";
					for (int i = 0; i < OCECKAFCOOI.FrameCount; i++)
					{
						StackFrame frame = OCECKAFCOOI.GetFrame(i);
						FKNGINCOLCB += $"\n Method: {frame.GetMethod()}  File: {frame.GetFileName()} Line Number: {frame.GetFileLineNumber()}";
					}
				}
			}
			return FKNGINCOLCB;
		}
	}

	public delegate void NILNOELNMGJ(object IIACELADLNF);

	public class AOKJEPBNDIH
	{
		public NILNOELNMGJ JJKNCOLEFOO;

		public Transform OFMMBJAKPIN;

		public object IIACELADLNF;

		public AOKJEPBNDIH(NILNOELNMGJ EPCMFJADIGC, Transform GIANBBJADPH, object EPKAPFGDHLC)
		{
			JJKNCOLEFOO = EPCMFJADIGC;
			OFMMBJAKPIN = GIANBBJADPH;
			IIACELADLNF = EPKAPFGDHLC;
		}
	}

	internal class OAFNEHCMAJO : JEDMIKIIJHJ
	{
		[CompilerGenerated]
		private sealed class JGFCANDMKCP : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			object IEnumerator<object>.Current
			{
				[DebuggerHidden]
				get
				{
					if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					/*Error near IL_0002: Unknown opcode: 0xEC*/;
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					/*Error near IL_0002: Unknown opcode: 0xEC*/;
				}
			}

			[DebuggerHidden]
			public JGFCANDMKCP(int _003C_003E1__state)
			{
				this._003C_003E1__state = _003C_003E1__state;
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				if (_003C_003E1__state != 0)
				{
					return false;
				}
				_003C_003E1__state = -1;
				return false;
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
				throw new NotSupportedException();
			}
		}

		private JFIOINGNJCD MPKJKCFEGJI;

		private LCAGGLPDMAN BEOJAPJCMOB;

		public override void CGIHIPMLBFG()
		{
			BEOJAPJCMOB.CGIHIPMLBFG();
			MPKJKCFEGJI.CGIHIPMLBFG();
		}

		public override void BEOAPPDEEOK()
		{
			BEOJAPJCMOB.BEOAPPDEEOK();
			MPKJKCFEGJI.BEOAPPDEEOK();
		}

		public override void GGMBBFPLMHH()
		{
			BEOJAPJCMOB.GGMBBFPLMHH();
			MPKJKCFEGJI.GGMBBFPLMHH();
		}

		public override T EOOJPPCBNLE<T>(string LJOKKHADJFE, string BLGBDLJPMIG = "code-load")
		{
			if (BEOJAPJCMOB.GOLMNENDKEE(LJOKKHADJFE))
			{
				return BEOJAPJCMOB.EOOJPPCBNLE<T>(LJOKKHADJFE, BLGBDLJPMIG);
			}
			return MPKJKCFEGJI.EOOJPPCBNLE<T>(LJOKKHADJFE, BLGBDLJPMIG);
		}

		internal override JJNCFDMAGDE IIPKJCDBLJD(string IEIFLFMLMGD)
		{
			if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xEA*/;
		}

		public override void Update()
		{
			BEOJAPJCMOB.Update();
			MPKJKCFEGJI.Update();
		}

		public override NMEBCHNIBHO GAJCAICABIB<T>(string LJOKKHADJFE, Action<string, UnityEngine.Object, object> JJKNCOLEFOO, object LCHDHKPOFMB, string BLGBDLJPMIG = "code-load")
		{
			if (BEOJAPJCMOB.GOLMNENDKEE(LJOKKHADJFE))
			{
				return BEOJAPJCMOB.GAJCAICABIB<T>(LJOKKHADJFE, JJKNCOLEFOO, LCHDHKPOFMB, BLGBDLJPMIG);
			}
			return MPKJKCFEGJI.GAJCAICABIB<T>(LJOKKHADJFE, JJKNCOLEFOO, LCHDHKPOFMB, BLGBDLJPMIG);
		}

		public override void CEFACMAMGJM(string LJOKKHADJFE)
		{
			BEOJAPJCMOB.CEFACMAMGJM(LJOKKHADJFE);
			MPKJKCFEGJI.CEFACMAMGJM(LJOKKHADJFE);
		}

		public override bool GOLMNENDKEE(string LJOKKHADJFE)
		{
			if (!BEOJAPJCMOB.GOLMNENDKEE(LJOKKHADJFE))
			{
				return MPKJKCFEGJI.GOLMNENDKEE(LJOKKHADJFE);
			}
			return true;
		}

		public override void IGPEACJJBBH(string LJOKKHADJFE, LoadSceneMode AFEGDGALILF, object LCHDHKPOFMB, Action<float> HCOOIDAADAF, Action<object> MPKADOCJKHE)
		{
			if (BEOJAPJCMOB.GOLMNENDKEE(LJOKKHADJFE))
			{
				BEOJAPJCMOB.IGPEACJJBBH(LJOKKHADJFE, AFEGDGALILF, LCHDHKPOFMB, HCOOIDAADAF, MPKADOCJKHE);
			}
			else
			{
				MPKJKCFEGJI.IGPEACJJBBH(LJOKKHADJFE, AFEGDGALILF, LCHDHKPOFMB, HCOOIDAADAF, MPKADOCJKHE);
			}
		}

		public override void EMINPLGLKOL(ref Dictionary<string, Dictionary<string, int>> PLDNADKNAIA)
		{
			BEOJAPJCMOB.EMINPLGLKOL(ref PLDNADKNAIA);
			MPKJKCFEGJI.EMINPLGLKOL(ref PLDNADKNAIA);
		}

		internal override JJNCFDMAGDE AJPPHAJLNOA(string AIAFJJENNMK)
		{
			if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xEA*/;
		}

		public OAFNEHCMAJO(MODLDECJDDG PEIEIOMAKFM)
		{
			MPKJKCFEGJI = new JFIOINGNJCD(PEIEIOMAKFM);
			BEOJAPJCMOB = new LCAGGLPDMAN(new List<AssetBundleBuildInfo>());
		}

		[IteratorStateMachine(typeof(JGFCANDMKCP))]
		public override IEnumerator ANFBOMEDNPK()
		{
			//yield-return decompiler failed: Could not find currentField
			return new JGFCANDMKCP(0);
		}

		public override void DEAGFOOGAHP(string AIAFJJENNMK, Type PAPJDGEPNMB, string KAGLNKBCLFA = "code-load")
		{
			BEOJAPJCMOB.DEAGFOOGAHP(AIAFJJENNMK, PAPJDGEPNMB, KAGLNKBCLFA);
			MPKJKCFEGJI.DEAGFOOGAHP(AIAFJJENNMK, PAPJDGEPNMB, KAGLNKBCLFA);
		}
	}

	internal class JJNCFDMAGDE
	{
		private class HADFCAOJDJP : NMEBCHNIBHO
		{
			private JJNCFDMAGDE DAOOKJGJOBD;

			private string JAICMILLMCH;

			private readonly Action<string, UnityEngine.Object, object> LJOGCGDCEKB;

			private readonly List<string> HEABAOKOHBC = new List<string>();

			private LoadSceneMode CEOLGJGNHPN;

			private AsyncOperation NCAAIJBNBJD;

			private Action<float> NFAGCGHAEMG;

			private Action<object> JECLNICKNBA;

			private bool AAFMDLHMOGA;

			private object CJCNPNHPIMH;

			private string KPFCHPLNJFI;

			public void NIJCKENBIHJ()
			{
				AAFMDLHMOGA = false;
				NFAGCGHAEMG = null;
				JECLNICKNBA = null;
				NCAAIJBNBJD = null;
			}

			public void Update()
			{
				if (!AFFJPPPMDLD() || HEABAOKOHBC.Count != 0)
				{
					return;
				}
				if (NCAAIJBNBJD == null)
				{
					if (!DAOOKJGJOBD.PINPHIGANMF())
					{
						return;
					}
					NCAAIJBNBJD = SceneManager.LoadSceneAsync(JAICMILLMCH, CEOLGJGNHPN);
				}
				if (NCAAIJBNBJD.isDone)
				{
					AAFMDLHMOGA = false;
					DAOOKJGJOBD.PMOAKGBKGMM(KPFCHPLNJFI, typeof(UnityEngine.Object), new GameObject("Fake Scene Object"));
					GHCPMAFPGOI();
				}
				else
				{
					NFAGCGHAEMG?.Invoke(NCAAIJBNBJD.progress);
				}
			}

			public void JPOPBEGIPAH(string DLLNJJBPAIG)
			{
				HEABAOKOHBC.Add(DLLNJJBPAIG);
			}

			public void AOMICCKDGDN(string LJOKKHADJFE, UnityEngine.Object PDPDNNHGBML, object LCHDHKPOFMB)
			{
				if (PDPDNNHGBML == null)
				{
					UnityEngine.Debug.LogError(JAICMILLMCH + ":异步加载资源失败:" + LJOKKHADJFE);
				}
				HEABAOKOHBC.Remove(LJOKKHADJFE);
			}

			private void GHCPMAFPGOI()
			{
				AAFMDLHMOGA = false;
				DAOOKJGJOBD.HNGMIPAOACC(KPFCHPLNJFI, typeof(UnityEngine.Object), "code-load", MHDIFMNDPBD: true);
				JECLNICKNBA?.Invoke(CJCNPNHPIMH);
			}

			public bool AFFJPPPMDLD()
			{
				return AAFMDLHMOGA;
			}

			public HADFCAOJDJP(JJNCFDMAGDE OFNEJOHCBPG, string AIAFJJENNMK, LoadSceneMode AFEGDGALILF, object LCHDHKPOFMB, Action<float> HCOOIDAADAF, Action<object> MPKADOCJKHE)
			{
				DAOOKJGJOBD = OFNEJOHCBPG;
				JAICMILLMCH = AIAFJJENNMK;
				KPFCHPLNJFI = AIAFJJENNMK.ToLower();
				CEOLGJGNHPN = AFEGDGALILF;
				NFAGCGHAEMG = HCOOIDAADAF;
				JECLNICKNBA = MPKADOCJKHE;
				CJCNPNHPIMH = LCHDHKPOFMB;
				AAFMDLHMOGA = true;
			}
		}

		private class BNADNMLKHIH : NMEBCHNIBHO, MHENBDMLMAE
		{
			private struct HJAGONHNEPA(Action<string, UnityEngine.Object, object> JJKNCOLEFOO, object LCHDHKPOFMB, bool MHDIFMNDPBD, string BLGBDLJPMIG)
			{
				public Action<string, UnityEngine.Object, object> EKNGGLBKLLF = JJKNCOLEFOO;

				public object CEGOMBCLFEM = LCHDHKPOFMB;

				public bool IFMEEGNCODI = MHDIFMNDPBD;

				public string KAFEBICEFDL = BLGBDLJPMIG;
			}

			private enum GNLFOGEGMOC
			{
				None,
				LoadingPackage,
				LoadAsset,
				WaitDependAsset,
				End
			}

			private JJNCFDMAGDE DAOOKJGJOBD;

			private string JAICMILLMCH;

			[CompilerGenerated]
			private Type EMHJLNBEEPG__BackingField;

			private readonly List<HJAGONHNEPA> KJPABGLINBD = new List<HJAGONHNEPA>();

			private readonly List<string> HEABAOKOHBC = new List<string>();

			private bool AAFMDLHMOGA = true;

			private AssetBundleRequest EHIADFLDKBC;

			private GNLFOGEGMOC PJOOGKPLNMM;

			public Type CLMNOIMJJMM
			{
				[CompilerGenerated]
				get
				{
					return EMHJLNBEEPG__BackingField;
				}
				[CompilerGenerated]
				private set
				{
					EMHJLNBEEPG__BackingField = value;
				}
			}

			public void OKHKBENHBFN(Action<string, UnityEngine.Object, object> JJKNCOLEFOO, object LCHDHKPOFMB, bool MHDIFMNDPBD, string BLGBDLJPMIG)
			{
				KJPABGLINBD.Add(new HJAGONHNEPA(JJKNCOLEFOO, LCHDHKPOFMB, MHDIFMNDPBD, BLGBDLJPMIG));
			}

			private void GCJHKAGANOB(string AIAFJJENNMK)
			{
				HEABAOKOHBC.Remove(AIAFJJENNMK);
			}

			public bool AFFJPPPMDLD()
			{
				return AAFMDLHMOGA;
			}

			public void PEEKCGBNGIF(JJNCFDMAGDE OFNEJOHCBPG, string BLGBDLJPMIG, string AIAFJJENNMK, Type BGIAJHPDEDA, IEnumerable<string> DFIABMCAECG, Action<string, UnityEngine.Object, object> JJKNCOLEFOO, object LCHDHKPOFMB, bool MHDIFMNDPBD)
			{
				DAOOKJGJOBD = OFNEJOHCBPG;
				JAICMILLMCH = AIAFJJENNMK;
				CLMNOIMJJMM = BGIAJHPDEDA;
				HEABAOKOHBC.AddRange(DFIABMCAECG);
				KJPABGLINBD.Add(new HJAGONHNEPA(JJKNCOLEFOO, LCHDHKPOFMB, MHDIFMNDPBD, BLGBDLJPMIG));
				AAFMDLHMOGA = true;
				PJOOGKPLNMM = GNLFOGEGMOC.None;
			}

			public void Update()
			{
				if (!AFFJPPPMDLD())
				{
					return;
				}
				switch (PJOOGKPLNMM)
				{
				case GNLFOGEGMOC.None:
					if (!DAOOKJGJOBD.PINPHIGANMF())
					{
						break;
					}
					if (!DAOOKJGJOBD.EDIIELNOIAH(JAICMILLMCH, CLMNOIMJJMM))
					{
						List<string> list = global::CBJBMMNFNCJ<List<string>>.BPNNBLKPKGL();
						list.AddRange(HEABAOKOHBC);
						foreach (string item in list)
						{
							string jAICMILLMCH = JAICMILLMCH;
							bool flag = DAOOKJGJOBD.KHCJPIDLJMI.ContainsKey(item);
							NMEBCHNIBHO nMEBCHNIBHO = null;
							nMEBCHNIBHO = ((!flag) ? DAOOKJGJOBD.MPKJKCFEGJI.GAJCAICABIB<UnityEngine.Object>(item, AOMICCKDGDN, null, jAICMILLMCH) : DAOOKJGJOBD.GAJCAICABIB<UnityEngine.Object>(jAICMILLMCH, item, BLNPCEJNIIK: false, AOMICCKDGDN, null));
							if (nMEBCHNIBHO != null && DAOOKJGJOBD.MPKJKCFEGJI.PBOFMLJJKLH(item, out var JCAEMNDGIJE) && JCAEMNDGIJE.EFFDGLOMCCH.Contains(JAICMILLMCH))
							{
								if (!flag)
								{
									UnityEngine.Debug.LogError("资源循环引用！！！！需要检查" + JAICMILLMCH + "与" + item + "，引用计数会不正常");
								}
								((BNADNMLKHIH)nMEBCHNIBHO).GCJHKAGANOB(JAICMILLMCH);
							}
						}
						list.Clear();
						global::CBJBMMNFNCJ<List<string>>.ReleaseGlobal(list);
						PJOOGKPLNMM = GNLFOGEGMOC.WaitDependAsset;
					}
					else
					{
						GHCPMAFPGOI();
					}
					break;
				case GNLFOGEGMOC.WaitDependAsset:
					if (HEABAOKOHBC.Count == 0)
					{
						PJOOGKPLNMM = GNLFOGEGMOC.LoadAsset;
					}
					break;
				case GNLFOGEGMOC.LoadAsset:
					if (EHIADFLDKBC == null && !DAOOKJGJOBD.EDIIELNOIAH(JAICMILLMCH, CLMNOIMJJMM))
					{
						EHIADFLDKBC = DAOOKJGJOBD.HEEICBFOCFD.LoadAssetAsync(JAICMILLMCH, CLMNOIMJJMM);
					}
					if (DAOOKJGJOBD.EDIIELNOIAH(JAICMILLMCH, CLMNOIMJJMM))
					{
						DAOOKJGJOBD.OPPKNKOEBAP(JAICMILLMCH);
						GHCPMAFPGOI();
					}
					else if (EHIADFLDKBC != null && EHIADFLDKBC.isDone)
					{
						UnityEngine.Object asset = EHIADFLDKBC.asset;
						if (asset != null)
						{
							DAOOKJGJOBD.PMOAKGBKGMM(JAICMILLMCH, CLMNOIMJJMM, asset);
						}
						else
						{
							LoggerHelper.Error($"在Package:{DAOOKJGJOBD.HEEICBFOCFD.name}中未找到资源{CLMNOIMJJMM}:{JAICMILLMCH}");
						}
						GHCPMAFPGOI();
					}
					break;
				case GNLFOGEGMOC.LoadingPackage:
				case GNLFOGEGMOC.End:
					break;
				}
			}

			private void GHCPMAFPGOI()
			{
				AAFMDLHMOGA = false;
				foreach (HJAGONHNEPA item in KJPABGLINBD)
				{
					UnityEngine.Object arg = null;
					if (DAOOKJGJOBD.EDIIELNOIAH(JAICMILLMCH, CLMNOIMJJMM))
					{
						arg = DAOOKJGJOBD.HNGMIPAOACC(JAICMILLMCH, CLMNOIMJJMM, item.KAFEBICEFDL, item.IFMEEGNCODI);
					}
					item.EKNGGLBKLLF?.Invoke(JAICMILLMCH, arg, item.CEGOMBCLFEM);
				}
				EHIADFLDKBC = null;
				PJOOGKPLNMM = GNLFOGEGMOC.End;
			}

			private void AOMICCKDGDN(string LJOKKHADJFE, UnityEngine.Object PDPDNNHGBML, object LCHDHKPOFMB)
			{
				if (PDPDNNHGBML == null)
				{
					UnityEngine.Debug.LogError(JAICMILLMCH + ":异步加载依赖资源失败:" + LJOKKHADJFE);
				}
				HEABAOKOHBC.Remove(LJOKKHADJFE);
			}

			public void Clear()
			{
				AAFMDLHMOGA = false;
				KJPABGLINBD.Clear();
				HEABAOKOHBC.Clear();
				DAOOKJGJOBD = null;
				JAICMILLMCH = null;
				CLMNOIMJJMM = null;
				EHIADFLDKBC = null;
				PJOOGKPLNMM = GNLFOGEGMOC.None;
			}
		}

		private class BCNEDPBEIPD : NMEBCHNIBHO
		{
			private string FCNODMMCHAG;

			private bool AAFMDLHMOGA;

			private AssetBundleCreateRequest DIELNLKOIAM;

			[CompilerGenerated]
			private AssetBundle HIEFPMHDBOE__BackingField;

			public AssetBundle KEEOGNFIGJI
			{
				[CompilerGenerated]
				get
				{
					return HIEFPMHDBOE__BackingField;
				}
				[CompilerGenerated]
				private set
				{
					HIEFPMHDBOE__BackingField = value;
				}
			}

			public BCNEDPBEIPD(AssetBundleCreateRequest FAMFIJKJMEL)
			{
				DIELNLKOIAM = FAMFIJKJMEL;
				AAFMDLHMOGA = true;
			}

			public void NIJCKENBIHJ()
			{
				AAFMDLHMOGA = false;
				DIELNLKOIAM = null;
			}

			public void Update()
			{
				if (AFFJPPPMDLD() && DIELNLKOIAM.isDone)
				{
					AAFMDLHMOGA = false;
					KEEOGNFIGJI = DIELNLKOIAM.assetBundle;
				}
			}

			public AssetBundle DELAPGLPAEG()
			{
				AAFMDLHMOGA = false;
				KEEOGNFIGJI = DIELNLKOIAM.assetBundle;
				return KEEOGNFIGJI;
			}

			public bool AFFJPPPMDLD()
			{
				return AAFMDLHMOGA;
			}
		}

		private AssetBundle HEEICBFOCFD;

		private Stream CEMICNOIAGB;

		private readonly string FCNODMMCHAG;

		private Dictionary<string, MODLDECJDDG.KIKNLHLOCCK.LPEIECAFMGD> KHCJPIDLJMI = new Dictionary<string, MODLDECJDDG.KIKNLHLOCCK.LPEIECAFMGD>();

		private Dictionary<string, BNMFONICBFC> AJNKLDIJIPI = new Dictionary<string, BNMFONICBFC>();

		private JFIOINGNJCD MPKJKCFEGJI;

		private MODLDECJDDG.KIKNLHLOCCK.MAKCPGCIMBD GDOOCFMLKMI;

		private static List<string> MLFMBGAFDKA = new List<string>();

		private static global::CBJBMMNFNCJ<BNMFONICBFC> IHLNALDFIPI = new global::CBJBMMNFNCJ<BNMFONICBFC>(1024);

		private Dictionary<string, List<BNADNMLKHIH>> DGHKMBCEHHH = new Dictionary<string, List<BNADNMLKHIH>>();

		private Dictionary<string, List<BNADNMLKHIH>> AJPMCIAPJIL = new Dictionary<string, List<BNADNMLKHIH>>();

		private global::CBJBMMNFNCJ<List<BNADNMLKHIH>> DNBMBAMGINC = new global::CBJBMMNFNCJ<List<BNADNMLKHIH>>(4);

		private static global::CBJBMMNFNCJ<BNADNMLKHIH> IMIFKMMIEKN = new global::CBJBMMNFNCJ<BNADNMLKHIH>(512);

		private HADFCAOJDJP KPBKKFPOGLN;

		private BCNEDPBEIPD IJNOBEJMOMG;

		private HashSet<string> PELENLIHJIH = new HashSet<string>();

		[CompilerGenerated]
		private string OOKBHNHKFFN__BackingField;

		public bool GLKDNAOLFOG => HEEICBFOCFD != null;

		public string MOLMKCBPIAH
		{
			[CompilerGenerated]
			get
			{
				return OOKBHNHKFFN__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				OOKBHNHKFFN__BackingField = value;
			}
		}

		private bool PINPHIGANMF()
		{
			if (HEEICBFOCFD != null)
			{
				return true;
			}
			if (IJNOBEJMOMG == null)
			{
				_ = FCNODMMCHAG;
				if (!new FileInfo("\\\\?\\" + FCNODMMCHAG).Exists)
				{
					throw new ArgumentException("AB包不存在:" + FCNODMMCHAG);
				}
				AssetBundleCreateRequest fAMFIJKJMEL = ((!GDOOCFMLKMI.NGNGFHKHGJA) ? AssetBundle.LoadFromFileAsync(FCNODMMCHAG) : AssetBundle.LoadFromStreamAsync(CEMICNOIAGB));
				IJNOBEJMOMG = new BCNEDPBEIPD(fAMFIJKJMEL);
				if (!APFKJFFMDII())
				{
					MPKJKCFEGJI.GPFKMMKCALE(this);
				}
			}
			return false;
		}

		private UnityEngine.Object HNGMIPAOACC(string AIAFJJENNMK, Type PHNANKMNDCO, string BLGBDLJPMIG, bool MHDIFMNDPBD)
		{
			return AJNKLDIJIPI.get_Item(AIAFJJENNMK).HNGMIPAOACC(PHNANKMNDCO, BLGBDLJPMIG, MHDIFMNDPBD);
		}

		internal void Update()
		{
			if (IJNOBEJMOMG != null)
			{
				IJNOBEJMOMG.Update();
				if (!IJNOBEJMOMG.AFFJPPPMDLD())
				{
					HEEICBFOCFD = IJNOBEJMOMG.KEEOGNFIGJI;
					IJNOBEJMOMG = null;
				}
			}
			AJPMCIAPJIL.Clear();
			foreach (KeyValuePair<string, List<BNADNMLKHIH>> item in DGHKMBCEHHH)
			{
				List<BNADNMLKHIH> list = DNBMBAMGINC.KIOMHMGBHLJ();
				list.Clear();
				list.AddRange(item.Value);
				AJPMCIAPJIL.Add(item.Key, list);
			}
			foreach (KeyValuePair<string, List<BNADNMLKHIH>> item2 in AJPMCIAPJIL)
			{
				foreach (BNADNMLKHIH item3 in item2.Value)
				{
					item3.Update();
					if (!item3.AFFJPPPMDLD())
					{
						DGHKMBCEHHH.get_Item(item2.Key).Remove(item3);
						IMIFKMMIEKN.GCOIBHGFMOC(item3);
					}
				}
				if (item2.Value.Count == 0)
				{
					List<BNADNMLKHIH> bPNAMLNEDMJ = DGHKMBCEHHH.get_Item(item2.Key);
					DGHKMBCEHHH.Remove(item2.Key);
					DNBMBAMGINC.GCOIBHGFMOC(bPNAMLNEDMJ);
				}
			}
			foreach (KeyValuePair<string, List<BNADNMLKHIH>> item4 in AJPMCIAPJIL)
			{
				item4.Value.Clear();
				DNBMBAMGINC.GCOIBHGFMOC(item4.Value);
			}
			AJPMCIAPJIL.Clear();
			if (KPBKKFPOGLN != null)
			{
				KPBKKFPOGLN.Update();
				if (!KPBKKFPOGLN.AFFJPPPMDLD())
				{
					KPBKKFPOGLN = null;
				}
			}
			if (APFKJFFMDII())
			{
				MPKJKCFEGJI.JCPPHLJKDGH(this);
			}
		}

		private void PMOAKGBKGMM(string AIAFJJENNMK, Type PHNANKMNDCO, UnityEngine.Object BPNAMLNEDMJ)
		{
			if (!AJNKLDIJIPI.ContainsKey(AIAFJJENNMK))
			{
				BNMFONICBFC bNMFONICBFC = IHLNALDFIPI.KIOMHMGBHLJ();
				bNMFONICBFC.FKOBMPGDPFP(AIAFJJENNMK);
				AJNKLDIJIPI.Add(AIAFJJENNMK, bNMFONICBFC);
			}
			if (!AJNKLDIJIPI.get_Item(AIAFJJENNMK).AJNDINDCNLL(PHNANKMNDCO))
			{
				AJNKLDIJIPI.get_Item(AIAFJJENNMK).PMOAKGBKGMM(PHNANKMNDCO, BPNAMLNEDMJ);
			}
		}

		private bool APFKJFFMDII()
		{
			if (DGHKMBCEHHH.Count == 0 && IJNOBEJMOMG == null)
			{
				return KPBKKFPOGLN == null;
			}
			return false;
		}

		public void IGPEACJJBBH(string LJOKKHADJFE, LoadSceneMode AFEGDGALILF, object LCHDHKPOFMB, Action<float> HCOOIDAADAF, Action<object> MPKADOCJKHE)
		{
			string text = LJOKKHADJFE.ToLower();
			MODLDECJDDG.KIKNLHLOCCK.LPEIECAFMGD lPEIECAFMGD = KHCJPIDLJMI.get_Item(text);
			KPBKKFPOGLN = new HADFCAOJDJP(this, LJOKKHADJFE, AFEGDGALILF, LCHDHKPOFMB, HCOOIDAADAF, MPKADOCJKHE);
			foreach (string item in lPEIECAFMGD.EFFDGLOMCCH)
			{
				KPBKKFPOGLN.JPOPBEGIPAH(item);
				MPKJKCFEGJI.GAJCAICABIB<UnityEngine.Object>(item, KPBKKFPOGLN.AOMICCKDGDN, null, text);
			}
			if (!APFKJFFMDII())
			{
				MPKJKCFEGJI.GPFKMMKCALE(this);
			}
		}

		private bool EDIIELNOIAH(string AIAFJJENNMK, Type PHNANKMNDCO)
		{
			if (AJNKLDIJIPI.ContainsKey(AIAFJJENNMK))
			{
				return AJNKLDIJIPI.get_Item(AIAFJJENNMK).AJNDINDCNLL(PHNANKMNDCO);
			}
			return false;
		}

		public Dictionary<string, BNMFONICBFC> ELADMPDMGAN()
		{
			return AJNKLDIJIPI;
		}

		public BNMFONICBFC ELADMPDMGAN(string LJOKKHADJFE)
		{
			return AJNKLDIJIPI.get_Item(LJOKKHADJFE.ToLower());
		}

		public HashSet<string> OIGIBONPEFL()
		{
			PELENLIHJIH.Clear();
			foreach (KeyValuePair<string, BNMFONICBFC> item in AJNKLDIJIPI)
			{
				foreach (KeyValuePair<PMPMEAMHHNA, Dictionary<string, int>> item2 in item.Value.LIGOMNBPGLL)
				{
					foreach (KeyValuePair<string, int> item3 in item2.Value)
					{
						JJNCFDMAGDE jJNCFDMAGDE = MPKJKCFEGJI.AJPPHAJLNOA(item3.Key);
						if (jJNCFDMAGDE != null)
						{
							PELENLIHJIH.Add(jJNCFDMAGDE.MOLMKCBPIAH);
						}
					}
				}
			}
			return PELENLIHJIH;
		}

		private void ONILKAEACIP<T>(string LJOKKHADJFE, out BNADNMLKHIH NIHDKNHPECH)
		{
			NIHDKNHPECH = null;
			if (!DGHKMBCEHHH.ContainsKey(LJOKKHADJFE))
			{
				return;
			}
			foreach (BNADNMLKHIH item in DGHKMBCEHHH.get_Item(LJOKKHADJFE))
			{
				if (item.CLMNOIMJJMM == typeof(T) && item.AFFJPPPMDLD())
				{
					NIHDKNHPECH = item;
					break;
				}
			}
		}

		internal void CEFACMAMGJM(string LJOKKHADJFE)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0004: Invalid comparison between Unknown and I4
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_0006: Stack underflow*/ > (int)checked((short)unchecked(/*Error near IL_0003: Stack underflow*/ % /*Error near IL_0003: Stack underflow*/)))
			{
				/*Error: Invalid branch target*/;
			}
			_ = 4;
			/*Error: End of method reached without returning.*/;
		}

		internal void DEAGFOOGAHP(string LJOKKHADJFE, Type LMBHOHNMDID, string KAGLNKBCLFA)
		{
			if (AJNKLDIJIPI.ContainsKey(LJOKKHADJFE) && AJNKLDIJIPI.get_Item(LJOKKHADJFE).AJNDINDCNLL(LMBHOHNMDID))
			{
				AJNKLDIJIPI.get_Item(LJOKKHADJFE).NDLECPGJIOG(LMBHOHNMDID, KAGLNKBCLFA);
			}
		}

		private void IFFHBKCHHKD()
		{
			if (HEEICBFOCFD == null)
			{
				if (IJNOBEJMOMG == null)
				{
					_ = FCNODMMCHAG;
					if (new FileInfo("\\\\?\\" + FCNODMMCHAG).Exists)
					{
						if (GDOOCFMLKMI.NGNGFHKHGJA)
						{
							HEEICBFOCFD = AssetBundle.LoadFromStream(CEMICNOIAGB);
						}
						else
						{
							HEEICBFOCFD = AssetBundle.LoadFromFile(FCNODMMCHAG);
						}
					}
				}
				else
				{
					HEEICBFOCFD = IJNOBEJMOMG.DELAPGLPAEG();
				}
			}
			if (HEEICBFOCFD == null)
			{
				UnityEngine.Debug.LogError("AssetBundle加载失败" + FCNODMMCHAG);
			}
		}

		public void CPOKJHKOLOA()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0004: Invalid comparison between Unknown and I4
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_0006: Stack underflow*/ > (int)checked((short)unchecked(/*Error near IL_0003: Stack underflow*/ % /*Error near IL_0003: Stack underflow*/)))
			{
				/*Error: Invalid branch target*/;
			}
			_ = 4;
			/*Error: End of method reached without returning.*/;
		}

		private void OPPKNKOEBAP(string AIAFJJENNMK)
		{
			foreach (string item in KHCJPIDLJMI.get_Item(AIAFJJENNMK).EFFDGLOMCCH)
			{
				if (!KHCJPIDLJMI.ContainsKey(item))
				{
					MPKJKCFEGJI.DEAGFOOGAHP(item, typeof(UnityEngine.Object), AIAFJJENNMK);
				}
			}
		}

		internal T EOOJPPCBNLE<T>(string BLGBDLJPMIG, string AIAFJJENNMK, bool MHDIFMNDPBD) where T : UnityEngine.Object
		{
			if (AJNKLDIJIPI.ContainsKey(AIAFJJENNMK) && AJNKLDIJIPI.get_Item(AIAFJJENNMK).AJNDINDCNLL(typeof(T)))
			{
				return HNGMIPAOACC(AIAFJJENNMK, typeof(T), BLGBDLJPMIG, MHDIFMNDPBD) as T;
			}
			MODLDECJDDG.KIKNLHLOCCK.LPEIECAFMGD lPEIECAFMGD = KHCJPIDLJMI.get_Item(AIAFJJENNMK);
			foreach (string item in lPEIECAFMGD.EFFDGLOMCCH)
			{
				if (KHCJPIDLJMI.TryGetValue(item, out var value))
				{
					if (value.EFFDGLOMCCH.Contains(AIAFJJENNMK))
					{
						if (lPEIECAFMGD.MDNOLOFKLBL != value.MDNOLOFKLBL)
						{
							UnityEngine.Debug.LogError("资源循环引用！！！！需要检查" + AIAFJJENNMK + "与" + item + "，引用计数会不正常");
						}
						value.EFFDGLOMCCH.Remove(AIAFJJENNMK);
					}
					else
					{
						EOOJPPCBNLE<UnityEngine.Object>(AIAFJJENNMK, item, MHDIFMNDPBD: false);
					}
				}
				else if (MPKJKCFEGJI.EOOJPPCBNLE<UnityEngine.Object>(item, AIAFJJENNMK) == null)
				{
					LoggerHelper.Error("依赖资源:" + item + "丢失。");
				}
			}
			IFFHBKCHHKD();
			if (HEEICBFOCFD != null)
			{
				T val = HEEICBFOCFD.LoadAsset<T>(AIAFJJENNMK);
				if (val != null)
				{
					PMOAKGBKGMM(AIAFJJENNMK, typeof(T), val);
					return HNGMIPAOACC(AIAFJJENNMK, typeof(T), BLGBDLJPMIG, MHDIFMNDPBD) as T;
				}
				LoggerHelper.Error($"在Package:{HEEICBFOCFD.name}中未找到资源{typeof(T)}:{AIAFJJENNMK}");
			}
			return null;
		}

		internal bool GACHPDNINFL()
		{
			if (DGHKMBCEHHH.Count == 0 && IJNOBEJMOMG == null && KPBKKFPOGLN == null)
			{
				return !PDPGOHKAFMC();
			}
			return false;
		}

		internal void CLFPOFFIKPG(MODLDECJDDG.KIKNLHLOCCK.LPEIECAFMGD JCAEMNDGIJE)
		{
			KHCJPIDLJMI.Add(JCAEMNDGIJE.BELCOBHJFPH, JCAEMNDGIJE);
		}

		private NMEBCHNIBHO GAJCAICABIB<T>(string BLGBDLJPMIG, string AIAFJJENNMK, bool BLNPCEJNIIK, Action<string, UnityEngine.Object, object> JJKNCOLEFOO, object LCHDHKPOFMB) where T : UnityEngine.Object
		{
			MODLDECJDDG.KIKNLHLOCCK.LPEIECAFMGD lPEIECAFMGD = KHCJPIDLJMI.get_Item(AIAFJJENNMK);
			ONILKAEACIP<T>(AIAFJJENNMK, out var NIHDKNHPECH);
			if (NIHDKNHPECH != null)
			{
				NIHDKNHPECH.OKHKBENHBFN(JJKNCOLEFOO, LCHDHKPOFMB, BLNPCEJNIIK, BLGBDLJPMIG);
			}
			else
			{
				NIHDKNHPECH = IMIFKMMIEKN.KIOMHMGBHLJ();
				NIHDKNHPECH.PEEKCGBNGIF(this, BLGBDLJPMIG, AIAFJJENNMK, typeof(T), lPEIECAFMGD.EFFDGLOMCCH, JJKNCOLEFOO, LCHDHKPOFMB, BLNPCEJNIIK);
				if (!DGHKMBCEHHH.ContainsKey(AIAFJJENNMK))
				{
					List<BNADNMLKHIH> list = DNBMBAMGINC.KIOMHMGBHLJ();
					list.Clear();
					DGHKMBCEHHH.Add(AIAFJJENNMK, list);
				}
				DGHKMBCEHHH.get_Item(AIAFJJENNMK).Add(NIHDKNHPECH);
				if (!APFKJFFMDII())
				{
					MPKJKCFEGJI.GPFKMMKCALE(this);
				}
			}
			return NIHDKNHPECH;
		}

		public bool PDPGOHKAFMC()
		{
			foreach (KeyValuePair<string, BNMFONICBFC> item in AJNKLDIJIPI)
			{
				if (!item.Value.JEOMMFOBBAE())
				{
					return true;
				}
			}
			return false;
		}

		public NMEBCHNIBHO GAJCAICABIB<T>(string BLGBDLJPMIG, string AIAFJJENNMK, Action<string, UnityEngine.Object, object> JJKNCOLEFOO, object LCHDHKPOFMB) where T : UnityEngine.Object
		{
			return GAJCAICABIB<T>(BLGBDLJPMIG, AIAFJJENNMK, BLNPCEJNIIK: true, JJKNCOLEFOO, LCHDHKPOFMB);
		}

		internal void GGNBDPDFNIK()
		{
			foreach (KeyValuePair<string, BNMFONICBFC> item in AJNKLDIJIPI)
			{
				OPPKNKOEBAP(item.Key);
				IHLNALDFIPI.GCOIBHGFMOC(item.Value);
			}
			AJNKLDIJIPI.Clear();
			foreach (KeyValuePair<string, List<BNADNMLKHIH>> item2 in DGHKMBCEHHH)
			{
				foreach (BNADNMLKHIH item3 in item2.Value)
				{
					IMIFKMMIEKN.GCOIBHGFMOC(item3);
				}
				item2.Value.Clear();
				DNBMBAMGINC.GCOIBHGFMOC(item2.Value);
			}
			DGHKMBCEHHH.Clear();
			AJPMCIAPJIL.Clear();
			IJNOBEJMOMG?.NIJCKENBIHJ();
			KPBKKFPOGLN?.NIJCKENBIHJ();
			if (HEEICBFOCFD != null)
			{
				HEEICBFOCFD.Unload(unloadAllLoadedObjects: true);
				HEEICBFOCFD = null;
			}
			if (CEMICNOIAGB != null)
			{
				CEMICNOIAGB.Close();
				CEMICNOIAGB = null;
			}
		}

		internal JJNCFDMAGDE(JFIOINGNJCD LIPEHCBIGDL, MODLDECJDDG.KIKNLHLOCCK.MAKCPGCIMBD IBMEPBFEPDP)
		{
			MPKJKCFEGJI = LIPEHCBIGDL;
			GDOOCFMLKMI = IBMEPBFEPDP;
			MOLMKCBPIAH = IBMEPBFEPDP.MDNOLOFKLBL;
			FCNODMMCHAG = FFHMEDHDOCG.MDENHBBEFPE() + GDOOCFMLKMI.MDNOLOFKLBL;
		}
	}

	internal class JFIOINGNJCD : JEDMIKIIJHJ
	{
		private class CNLOGOIGHCG : BCPLLPCFNAE
		{
			public unsafe CNLOGOIGHCG(JFIOINGNJCD PKIDNMFEDKI)
			{
				//IL_0004: Invalid comparison between Unknown and I4
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				*(_003F*)(nint)/*Error near IL_0003: Stack underflow*/ = /*Error near IL_0003: Stack underflow*/;
				if ((int)/*Error near IL_0006: Stack underflow*/ > (int)checked((sbyte)/*Error near IL_0004: Stack underflow*/))
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}

			protected override void NHGKFKKGIMH(string AIAFJJENNMK, ICollection<string> PLDNADKNAIA)
			{
			}
		}

		[CompilerGenerated]
		private sealed class DPKKOFCMCBI : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			object IEnumerator<object>.Current
			{
				[DebuggerHidden]
				get
				{
					if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					if (/*Error near IL_0004: Stack underflow*/ >= /*Error near IL_0004: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0006: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					_ = 4;
					/*Error: End of method reached without returning.*/;
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					if (/*Error near IL_0004: Stack underflow*/ >= /*Error near IL_0004: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0006: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					_ = 4;
					/*Error: End of method reached without returning.*/;
				}
			}

			[DebuggerHidden]
			public DPKKOFCMCBI(int _003C_003E1__state)
			{
				this._003C_003E1__state = _003C_003E1__state;
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				if (_003C_003E1__state != 0)
				{
					return false;
				}
				_003C_003E1__state = -1;
				return false;
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
				throw new NotSupportedException();
			}
		}

		private Dictionary<string, MODLDECJDDG.KIKNLHLOCCK.LPEIECAFMGD> KHCJPIDLJMI = new Dictionary<string, MODLDECJDDG.KIKNLHLOCCK.LPEIECAFMGD>(5000);

		private Dictionary<string, JJNCFDMAGDE> DHHLJBODAIM = new Dictionary<string, JJNCFDMAGDE>(1024);

		private CNLOGOIGHCG IPPFFNFFHBH;

		private readonly HashSet<JJNCFDMAGDE> AONBEIAGDMD = new HashSet<JJNCFDMAGDE>();

		private readonly HashSet<JJNCFDMAGDE> OKMJJHJBLMI = new HashSet<JJNCFDMAGDE>();

		private global::CBJBMMNFNCJ<HashSet<string>> EDILCJCHDAH = new global::CBJBMMNFNCJ<HashSet<string>>(1024);

		private Dictionary<string, HashSet<string>> OKIPHKDFLBE = new Dictionary<string, HashSet<string>>(1024);

		private DateTime PDONBHEPDCL;

		private const long OHBIAGMDLPL = 30000L;

		private HashSet<string> GFIMFPHNEOE = new HashSet<string>();

		private HashSet<string> DOEGKLDFMLL = new HashSet<string>();

		private HashSet<string> AHFHGOLEPNN = new HashSet<string>();

		private HashSet<string> GECLFOAOADP = new HashSet<string>();

		private static Regex[] BMGLIENFIGH = new Regex[2]
		{
			new Regex("assets-artsresource-effect-effect_sum-(.*).ab"),
			new Regex("assets-artsresource-effect-effect_sum.ab")
		};

		private static List<string> GKAKPOIGFNN = new List<string>();

		public override T EOOJPPCBNLE<T>(string LJOKKHADJFE, string BLGBDLJPMIG = "code-load")
		{
			LJOKKHADJFE = GCCGMFIFPAB(LJOKKHADJFE);
			if (KHCJPIDLJMI.TryGetValue(LJOKKHADJFE, out var value))
			{
				if (!IPPFFNFFHBH.DMHPCDPNLDH(BLGBDLJPMIG, LJOKKHADJFE))
				{
					return null;
				}
				JJNCFDMAGDE jJNCFDMAGDE = DHHLJBODAIM.get_Item(value.MDNOLOFKLBL);
				if (jJNCFDMAGDE == null)
				{
					UnityEngine.Debug.LogError("AssetBundle:" + value.MDNOLOFKLBL + " 不存在");
					return null;
				}
				return jJNCFDMAGDE.EOOJPPCBNLE<T>(BLGBDLJPMIG, LJOKKHADJFE, MHDIFMNDPBD: true);
			}
			UnityEngine.Debug.LogError(LJOKKHADJFE + "未被打入AssetBundle");
			return null;
		}

		[IteratorStateMachine(typeof(DPKKOFCMCBI))]
		public override IEnumerator ANFBOMEDNPK()
		{
			//yield-return decompiler failed: Could not find currentField
			return new DPKKOFCMCBI(0);
		}

		internal JFIOINGNJCD(MODLDECJDDG PEIEIOMAKFM)
		{
			foreach (MODLDECJDDG.KIKNLHLOCCK.MAKCPGCIMBD item in PEIEIOMAKFM.OAICHBGCAGF)
			{
				DHHLJBODAIM.Add(item.MDNOLOFKLBL, new JJNCFDMAGDE(this, item));
			}
			foreach (MODLDECJDDG.KIKNLHLOCCK.LPEIECAFMGD item2 in PEIEIOMAKFM.DONFGEENICK)
			{
				if (KHCJPIDLJMI.ContainsKey(item2.BELCOBHJFPH))
				{
					KHCJPIDLJMI.set_Item(item2.BELCOBHJFPH, item2);
				}
				else
				{
					KHCJPIDLJMI.Add(item2.BELCOBHJFPH, item2);
				}
				DHHLJBODAIM.get_Item(item2.MDNOLOFKLBL).CLFPOFFIKPG(item2);
			}
			GKAKPOIGFNN.Clear();
			foreach (KeyValuePair<string, JJNCFDMAGDE> item3 in DHHLJBODAIM)
			{
				Regex[] bMGLIENFIGH = BMGLIENFIGH;
				for (int i = 0; i < bMGLIENFIGH.Length; i++)
				{
					if (bMGLIENFIGH[i].IsMatch(item3.Key))
					{
						GKAKPOIGFNN.Add(item3.Key);
						break;
					}
				}
			}
			IPPFFNFFHBH = new CNLOGOIGHCG(this);
		}

		public override void BEOAPPDEEOK()
		{
			CGIHIPMLBFG();
			foreach (string item in GKAKPOIGFNN)
			{
				IIPKJCDBLJD(item).CPOKJHKOLOA();
			}
		}

		public override void Update()
		{
			OKMJJHJBLMI.Clear();
			OKMJJHJBLMI.AddRange(AONBEIAGDMD);
			foreach (JJNCFDMAGDE item in OKMJJHJBLMI)
			{
				item.Update();
			}
			OKMJJHJBLMI.Clear();
			if (!((DateTime.Now - PDONBHEPDCL).TotalMilliseconds < 30000.0))
			{
				PDONBHEPDCL = DateTime.Now;
				CGIHIPMLBFG();
			}
		}

		protected internal void GPFKMMKCALE(JJNCFDMAGDE OFNEJOHCBPG)
		{
			AONBEIAGDMD.Add(OFNEJOHCBPG);
		}

		public override bool GOLMNENDKEE(string LJOKKHADJFE)
		{
			return KHCJPIDLJMI.ContainsKey(GCCGMFIFPAB(LJOKKHADJFE));
		}

		protected internal void JCPPHLJKDGH(JJNCFDMAGDE OFNEJOHCBPG)
		{
			AONBEIAGDMD.Remove(OFNEJOHCBPG);
		}

		internal override JJNCFDMAGDE IIPKJCDBLJD(string IEIFLFMLMGD)
		{
			DHHLJBODAIM.TryGetValue(IEIFLFMLMGD, out var value);
			return value;
		}

		internal override JJNCFDMAGDE AJPPHAJLNOA(string AIAFJJENNMK)
		{
			AIAFJJENNMK = GCCGMFIFPAB(AIAFJJENNMK);
			if (KHCJPIDLJMI.TryGetValue(AIAFJJENNMK, out var value))
			{
				return IIPKJCDBLJD(value.MDNOLOFKLBL);
			}
			return null;
		}

		public override void IGPEACJJBBH(string LJOKKHADJFE, LoadSceneMode AFEGDGALILF, object LCHDHKPOFMB, Action<float> HCOOIDAADAF, Action<object> MPKADOCJKHE)
		{
			string lJOKKHADJFE = LJOKKHADJFE;
			LJOKKHADJFE = GCCGMFIFPAB(lJOKKHADJFE);
			if (KHCJPIDLJMI.TryGetValue(LJOKKHADJFE, out var value))
			{
				DHHLJBODAIM.get_Item(value.MDNOLOFKLBL).IGPEACJJBBH(lJOKKHADJFE, AFEGDGALILF, LCHDHKPOFMB, HCOOIDAADAF, MPKADOCJKHE);
			}
			else
			{
				UnityEngine.Debug.LogError(LJOKKHADJFE + "未被打入AssetBundle");
			}
		}

		public override void DEAGFOOGAHP(string LJOKKHADJFE, Type LMBHOHNMDID, string KAGLNKBCLFA = "code-load")
		{
			LJOKKHADJFE = GCCGMFIFPAB(LJOKKHADJFE);
			if (KHCJPIDLJMI.TryGetValue(LJOKKHADJFE, out var value))
			{
				DHHLJBODAIM.get_Item(value.MDNOLOFKLBL).DEAGFOOGAHP(LJOKKHADJFE, LMBHOHNMDID, KAGLNKBCLFA);
			}
		}

		public override void EMINPLGLKOL(ref Dictionary<string, Dictionary<string, int>> PLDNADKNAIA)
		{
			foreach (KeyValuePair<string, Dictionary<string, int>> PLDNADKNAIum in PLDNADKNAIA)
			{
				PLDNADKNAIum.Value.Clear();
			}
			foreach (KeyValuePair<string, JJNCFDMAGDE> item in DHHLJBODAIM)
			{
				if (!PLDNADKNAIA.ContainsKey(item.Key))
				{
					PLDNADKNAIA.Add(item.Key, new Dictionary<string, int>());
				}
				foreach (KeyValuePair<string, BNMFONICBFC> item2 in item.Value.ELADMPDMGAN())
				{
					foreach (KeyValuePair<PMPMEAMHHNA, int> item3 in item2.Value.AIPOELBNNIB())
					{
						if (item3.Value != 0)
						{
							PLDNADKNAIA.get_Item(item.Key).Add($"{item2.Key}({item3.Key.GPKFJNBHPEA})({item.Value.MOLMKCBPIAH})", item3.Value);
						}
					}
				}
			}
		}

		public override void CGIHIPMLBFG()
		{
			using (new ProfilerMarker("TryRelease Step1").Auto())
			{
				foreach (KeyValuePair<string, JJNCFDMAGDE> item in DHHLJBODAIM)
				{
					if (!item.Value.GACHPDNINFL())
					{
						continue;
					}
					HashSet<string> hashSet = EDILCJCHDAH.KIOMHMGBHLJ();
					hashSet.Clear();
					foreach (string item2 in item.Value.OIGIBONPEFL())
					{
						hashSet.Add(item2);
					}
					OKIPHKDFLBE.Add(item.Key, hashSet);
				}
			}
			GECLFOAOADP.Clear();
			GFIMFPHNEOE.Clear();
			DOEGKLDFMLL.Clear();
			AHFHGOLEPNN.Clear();
			foreach (string key in OKIPHKDFLBE.Keys)
			{
				GECLFOAOADP.Add(key);
			}
			using (new ProfilerMarker("TryRelease Step2").Auto())
			{
				foreach (KeyValuePair<string, HashSet<string>> item3 in OKIPHKDFLBE)
				{
					if (!GECLFOAOADP.Contains(item3.Key))
					{
						continue;
					}
					GFIMFPHNEOE.Clear();
					AHFHGOLEPNN.Clear();
					foreach (string item4 in item3.Value)
					{
						GFIMFPHNEOE.Add(item4);
					}
					bool flag = false;
					bool flag2 = false;
					using (new ProfilerMarker("TryRelease Step3").Auto())
					{
						while (!flag2 && !flag)
						{
							DOEGKLDFMLL.Clear();
							foreach (string item5 in GFIMFPHNEOE)
							{
								DOEGKLDFMLL.Add(item5);
							}
							foreach (string item6 in DOEGKLDFMLL)
							{
								if (AHFHGOLEPNN.Contains(item6))
								{
									continue;
								}
								if (!GECLFOAOADP.Contains(item6))
								{
									flag = true;
									break;
								}
								foreach (string item7 in DHHLJBODAIM.get_Item(item6).OIGIBONPEFL())
								{
									GFIMFPHNEOE.Add(item7);
								}
								AHFHGOLEPNN.Add(item6);
							}
							flag2 = GFIMFPHNEOE.Count == AHFHGOLEPNN.Count;
						}
					}
					using (new ProfilerMarker("TryRelease Step4").Auto())
					{
						if (flag)
						{
							GECLFOAOADP.Remove(item3.Key);
						}
					}
				}
			}
			using (new ProfilerMarker("TryRelease Step5").Auto())
			{
				foreach (string item8 in GECLFOAOADP)
				{
					DHHLJBODAIM.get_Item(item8).CPOKJHKOLOA();
				}
			}
			foreach (KeyValuePair<string, HashSet<string>> item9 in OKIPHKDFLBE)
			{
				EDILCJCHDAH.GCOIBHGFMOC(item9.Value);
			}
			OKIPHKDFLBE.Clear();
		}

		public override void GGMBBFPLMHH()
		{
			foreach (KeyValuePair<string, JJNCFDMAGDE> item in DHHLJBODAIM)
			{
				item.Value.GGNBDPDFNIK();
			}
			KHCJPIDLJMI.Clear();
			DHHLJBODAIM.Clear();
			AONBEIAGDMD.Clear();
		}

		public bool PBOFMLJJKLH(string LJOKKHADJFE, out MODLDECJDDG.KIKNLHLOCCK.LPEIECAFMGD JCAEMNDGIJE)
		{
			return KHCJPIDLJMI.TryGetValue(LJOKKHADJFE, out JCAEMNDGIJE);
		}

		public override void CEFACMAMGJM(string LJOKKHADJFE)
		{
			LJOKKHADJFE = GCCGMFIFPAB(LJOKKHADJFE);
			if (KHCJPIDLJMI.TryGetValue(LJOKKHADJFE, out var value))
			{
				DHHLJBODAIM.get_Item(value.MDNOLOFKLBL).CEFACMAMGJM(LJOKKHADJFE);
			}
		}

		public override NMEBCHNIBHO GAJCAICABIB<T>(string LJOKKHADJFE, Action<string, UnityEngine.Object, object> JJKNCOLEFOO, object LCHDHKPOFMB, string BLGBDLJPMIG = "code-load")
		{
			LJOKKHADJFE = GCCGMFIFPAB(LJOKKHADJFE);
			NMEBCHNIBHO result = null;
			if (KHCJPIDLJMI.TryGetValue(LJOKKHADJFE, out var value))
			{
				if (!IPPFFNFFHBH.DMHPCDPNLDH(BLGBDLJPMIG, LJOKKHADJFE))
				{
					JJKNCOLEFOO?.Invoke(LJOKKHADJFE, null, LCHDHKPOFMB);
					return null;
				}
				result = DHHLJBODAIM.get_Item(value.MDNOLOFKLBL).GAJCAICABIB<T>(BLGBDLJPMIG, LJOKKHADJFE, JJKNCOLEFOO, LCHDHKPOFMB);
			}
			else
			{
				JJKNCOLEFOO?.Invoke(LJOKKHADJFE, null, LCHDHKPOFMB);
				UnityEngine.Debug.LogError(LJOKKHADJFE + "未被打入AssetBundle");
			}
			return result;
		}
	}

	public interface NMEBCHNIBHO
	{
		void Update();

		bool AFFJPPPMDLD();
	}

	private class HDCBOJCPFMH : MHENBDMLMAE
	{
		public Action<string, UnityEngine.Object, object> BKKBENIACMA;

		public object[] CEGOMBCLFEM;

		public OGKJELDENAA DPLIBCAFFJN;

		public void Clear()
		{
			BKKBENIACMA = null;
			CEGOMBCLFEM = null;
		}

		public HDCBOJCPFMH()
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

		public void LPGHBBNLIFA(string LJOKKHADJFE, Action<string, UnityEngine.Object, object> JJKNCOLEFOO, params object[] LCHDHKPOFMB)
		{
			BKKBENIACMA = JJKNCOLEFOO;
			CEGOMBCLFEM = LCHDHKPOFMB;
			StackTrace oKCDJEBPNLL = null;
			DPLIBCAFFJN = (Singleton<AHLDGDCHIPA>.Instance.KGJOLJIADCB ? new OGKJELDENAA(LJOKKHADJFE, oKCDJEBPNLL) : default(OGKJELDENAA));
		}
	}

	private class EJMLPKHBCAC : MHENBDMLMAE
	{
		public Action<UnityEngine.Object, GameObject, object> BKKBENIACMA;

		public object[] CEGOMBCLFEM;

		public void Clear()
		{
			BKKBENIACMA = null;
			CEGOMBCLFEM = null;
		}

		public void LPGHBBNLIFA(Action<UnityEngine.Object, GameObject, object> JJKNCOLEFOO, params object[] LCHDHKPOFMB)
		{
			BKKBENIACMA = JJKNCOLEFOO;
			CEGOMBCLFEM = LCHDHKPOFMB;
		}

		public EJMLPKHBCAC()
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
	}

	private class PJOFGBCFIIE
	{
		private class DBMMFAJDGDI : MHENBDMLMAE
		{
			public GameObject KKGEHCPMFDC;

			public Action<UnityEngine.Object, GameObject, object> EKNGGLBKLLF;

			public Transform MJKGBIBNEHC;

			public bool GPBBGJBBAFO;

			public object CEGOMBCLFEM;

			public void LPGHBBNLIFA(GameObject IEELGIJIDAL, Action<UnityEngine.Object, GameObject, object> JJKNCOLEFOO, object LCHDHKPOFMB, Transform NMMILDIJDLE, bool DEOFNMNBAKN)
			{
				KKGEHCPMFDC = IEELGIJIDAL;
				EKNGGLBKLLF = JJKNCOLEFOO;
				MJKGBIBNEHC = NMMILDIJDLE;
				GPBBGJBBAFO = DEOFNMNBAKN;
				CEGOMBCLFEM = LCHDHKPOFMB;
			}

			public void GHHMGPGKEBD()
			{
				GameObject arg = ((KKGEHCPMFDC == null) ? null : UnityEngine.Object.Instantiate(KKGEHCPMFDC, MJKGBIBNEHC, GPBBGJBBAFO));
				EKNGGLBKLLF?.Invoke(KKGEHCPMFDC, arg, CEGOMBCLFEM);
			}

			public DBMMFAJDGDI()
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

			public void Clear()
			{
				KKGEHCPMFDC = null;
				EKNGGLBKLLF = null;
				MJKGBIBNEHC = null;
				GPBBGJBBAFO = false;
				CEGOMBCLFEM = null;
			}
		}

		private Queue<DBMMFAJDGDI> JOGGHNMAHHG = new Queue<DBMMFAJDGDI>();

		private global::CBJBMMNFNCJ<DBMMFAJDGDI> PFMOBBIGEBD = new global::CBJBMMNFNCJ<DBMMFAJDGDI>(16);

		public void CCMNJALOJGK(GameObject IEELGIJIDAL, Action<UnityEngine.Object, GameObject, object> JJKNCOLEFOO, object LCHDHKPOFMB, Transform NMMILDIJDLE, bool DEOFNMNBAKN)
		{
			DBMMFAJDGDI dBMMFAJDGDI = PFMOBBIGEBD.KIOMHMGBHLJ();
			dBMMFAJDGDI.LPGHBBNLIFA(IEELGIJIDAL, JJKNCOLEFOO, LCHDHKPOFMB, NMMILDIJDLE, DEOFNMNBAKN);
			JOGGHNMAHHG.Enqueue(dBMMFAJDGDI);
		}

		public void GGMBBFPLMHH()
		{
			foreach (DBMMFAJDGDI item in JOGGHNMAHHG)
			{
				PFMOBBIGEBD.GCOIBHGFMOC(item);
			}
			JOGGHNMAHHG.Clear();
		}

		public void Update()
		{
			DateTime now;
			for (double num = 0.0; num < 13.0; num += (DateTime.Now - now).TotalMilliseconds)
			{
				if (JOGGHNMAHHG.Count == 0)
				{
					break;
				}
				now = DateTime.Now;
				DBMMFAJDGDI dBMMFAJDGDI = JOGGHNMAHHG.Dequeue();
				dBMMFAJDGDI.GHHMGPGKEBD();
				PFMOBBIGEBD.GCOIBHGFMOC(dBMMFAJDGDI);
			}
		}
	}

	public struct DDNLDIFHMHD
	{
		public UnityEngine.Object EHINKEJEODJ;

		public string LPKNPCOLKDJ;

		public int FGEAMGGKPMF;

		public string DBNCIHKLHJK;
	}

	[CompilerGenerated]
	private sealed class NNPFHKLMMKC : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public AHLDGDCHIPA _003C_003E4__this;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*OpCode not supported: DebugBreak*/;
				((double[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = (double)/*Error near IL_0004: Stack underflow*/;
				if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0006: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*OpCode not supported: DebugBreak*/;
				((double[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = (double)/*Error near IL_0004: Stack underflow*/;
				if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0006: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		[DebuggerHidden]
		public NNPFHKLMMKC(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			int num = _003C_003E1__state;
			AHLDGDCHIPA aHLDGDCHIPA = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				_003C_003E2__current = aHLDGDCHIPA.GGLHKGBKGKD.ANFBOMEDNPK();
				_003C_003E1__state = 1;
				return true;
			case 1:
				_003C_003E1__state = -1;
				return false;
			}
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new NotSupportedException();
		}
	}

	[CompilerGenerated]
	private sealed class IBNNIKLFDAF
	{
		public Action<object> finishCallback;

		internal void JKFOOAHDEKF(object obj)
		{
			finishCallback(obj);
		}

		public IBNNIKLFDAF()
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
	}

	[CompilerGenerated]
	private sealed class IMACFCMJDHK
	{
		public PMPMEAMHHNA kv;

		public IMACFCMJDHK()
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

		internal bool CLMPDKHKMMA(KeyValuePair<GameObject, PMPMEAMHHNA> s)
		{
			return s.Value.Equals(kv);
		}
	}

	private Dictionary<Transform, AOKJEPBNDIH> AIHDIOPCANA = new Dictionary<Transform, AOKJEPBNDIH>();

	private List<Transform> CHJJGOAIIKD = new List<Transform>();

	private JEDMIKIIJHJ GGLHKGBKGKD = new HGOPIJEFBCH();

	private Dictionary<GameObject, PMPMEAMHHNA> IGNODNHNJKG = new Dictionary<GameObject, PMPMEAMHHNA>(128);

	private Dictionary<PMPMEAMHHNA, string> IFJFKNEJFBK = new Dictionary<PMPMEAMHHNA, string>(128);

	private Dictionary<PMPMEAMHHNA, int> GMOOACCAMEF = new Dictionary<PMPMEAMHHNA, int>(128);

	private Dictionary<PMPMEAMHHNA, string> NIHEPGIAFDC = new Dictionary<PMPMEAMHHNA, string>();

	private HashSet<PMPMEAMHHNA> KFPKOJGGIMJ = new HashSet<PMPMEAMHHNA>();

	private Dictionary<long, OGKJELDENAA> ILAPBLKEMBC = new Dictionary<long, OGKJELDENAA>(128);

	private Dictionary<long, List<OGKJELDENAA>> FOKMPGELGEB = new Dictionary<long, List<OGKJELDENAA>>(128);

	private global::CBJBMMNFNCJ<HDCBOJCPFMH> FIFOIKAFDJK = new global::CBJBMMNFNCJ<HDCBOJCPFMH>(128);

	private global::CBJBMMNFNCJ<EJMLPKHBCAC> IPPBLMGAFNF = new global::CBJBMMNFNCJ<EJMLPKHBCAC>(128);

	private List<AssetBundleBuildInfo> ADGKAIKBPKD = new List<AssetBundleBuildInfo>();

	private PJOFGBCFIIE GEIKBFOIFGG = new PJOFGBCFIIE();

	public bool JFFGIODBODO = true;

	public bool KGJOLJIADCB = true;

	private List<GameObject> EKGAJLAOGLH = new List<GameObject>();

	private List<PMPMEAMHHNA> KBCMIKOPKHK = new List<PMPMEAMHHNA>();

	[Conditional("UNITY_EDITOR")]
	private void ACAJGDGFLJC(string LPDEJPJJGNE, UnityEngine.Object PJIBLJBPEAO)
	{
		if (KGJOLJIADCB)
		{
			StackTrace oKCDJEBPNLL = new StackTrace(fNeedFileInfo: true);
			ILAPBLKEMBC.Add(PJIBLJBPEAO.GetInstanceID(), new OGKJELDENAA(LPDEJPJJGNE, oKCDJEBPNLL));
		}
	}

	[Conditional("UNITY_EDITOR")]
	private void HCFEHHHKACN(string LPDEJPJJGNE, UnityEngine.Object PJIBLJBPEAO)
	{
		if (JFFGIODBODO)
		{
			StackTrace oKCDJEBPNLL = new StackTrace(fNeedFileInfo: true);
			if (!FOKMPGELGEB.TryGetValue(PJIBLJBPEAO.GetInstanceID(), out var value))
			{
				value = global::CBJBMMNFNCJ<List<OGKJELDENAA>>.BPNNBLKPKGL();
				FOKMPGELGEB.Add(PJIBLJBPEAO.GetInstanceID(), value);
			}
			value.Add(new OGKJELDENAA(LPDEJPJJGNE, oKCDJEBPNLL));
		}
	}

	[Conditional("UNITY_EDITOR")]
	private void LKFCKLIEMAK(UnityEngine.Object MPKNKOHEBDC, string OJONEPKHCFD)
	{
		string value = "screen_warning_01";
		if (!(MPKNKOHEBDC == null))
		{
			MPKNKOHEBDC.name.Contains(value);
		}
	}

	public Dictionary<string, List<string>> DPKEHBDKJCC()
	{
		return GGLHKGBKGKD?.DPKEHBDKJCC();
	}

	public void EMINPLGLKOL(ref Dictionary<string, Dictionary<string, int>> PLDNADKNAIA)
	{
		GGLHKGBKGKD.EMINPLGLKOL(ref PLDNADKNAIA);
	}

	public List<string> JDEJNPHOENG()
	{
		return new List<string> { "Assets/_UI", "Assets/ArtsResource/Scene", "Assets/ArtsResource/MNgame", "Assets/ConfigPrefab/Spine", "Assets/Cutscene/Video" };
	}

	private void MNMBEOFNKJM(string LJOKKHADJFE, UnityEngine.Object BHHKIKCCONP, object LCHDHKPOFMB)
	{
		HDCBOJCPFMH hDCBOJCPFMH = LCHDHKPOFMB as HDCBOJCPFMH;
		object[] cEGOMBCLFEM = hDCBOJCPFMH.CEGOMBCLFEM;
		Transform nMMILDIJDLE = cEGOMBCLFEM[0] as Transform;
		bool dEOFNMNBAKN = (bool)cEGOMBCLFEM[1];
		object obj = cEGOMBCLFEM[2];
		object[] lCHDHKPOFMB = new object[4] { LJOKKHADJFE, hDCBOJCPFMH.DPLIBCAFFJN, hDCBOJCPFMH.BKKBENIACMA, obj };
		IJKAHFLAHLG(BHHKIKCCONP as GameObject, NKEOPHPDPPO, lCHDHKPOFMB, nMMILDIJDLE, dEOFNMNBAKN);
		FIFOIKAFDJK.GCOIBHGFMOC(hDCBOJCPFMH);
	}

	[Conditional("UNITY_EDITOR")]
	private void FKPCPPHIHLK()
	{
		EKGAJLAOGLH.Clear();
		foreach (KeyValuePair<GameObject, PMPMEAMHHNA> item in IGNODNHNJKG)
		{
			if (item.Key == null)
			{
				EKGAJLAOGLH.Add(item.Key);
				long key = (((object)item.Key != null) ? item.Key.GetInstanceID() : 0);
				if (!IFJFKNEJFBK.TryGetValue(item.Value, out var value))
				{
					value = "资源路径信息丢失";
				}
				if (!ILAPBLKEMBC.TryGetValue(key, out var value2))
				{
					value2 = default;
				}
				LoggerHelper.Error("资源未显式释放(LoadInstantiate):" + value + " \n " + value2.ToString());
			}
		}
		foreach (GameObject item2 in EKGAJLAOGLH)
		{
			GCCMABMJBBD(item2);
		}
		EKGAJLAOGLH.Clear();
		KBCMIKOPKHK.Clear();
		foreach (KeyValuePair<PMPMEAMHHNA, string> item3 in IFJFKNEJFBK)
		{
			if (item3.Key.KKGEHCPMFDC == null)
			{
				KBCMIKOPKHK.Add(item3.Key);
				JJNCFDMAGDE jJNCFDMAGDE = AJPPHAJLNOA(item3.Value);
				if (jJNCFDMAGDE != null && jJNCFDMAGDE.GLKDNAOLFOG)
				{
					jJNCFDMAGDE.ELADMPDMGAN(item3.Value).AIPOELBNNIB().get_Item(item3.Key);
					_ = 1;
				}
			}
		}
		foreach (PMPMEAMHHNA item4 in KBCMIKOPKHK)
		{
			IFJFKNEJFBK.Remove(item4);
			GMOOACCAMEF.Remove(item4);
		}
		KBCMIKOPKHK.Clear();
	}

	internal JJNCFDMAGDE IIPKJCDBLJD(string IEIFLFMLMGD)
	{
		return GGLHKGBKGKD.IIPKJCDBLJD(IEIFLFMLMGD);
	}

	public override void CLOLOIGJNFF()
	{
		base.CLOLOIGJNFF();
		LPGHBBNLIFA();
	}

	public void CGIHIPMLBFG()
	{
		for (int i = 0; i < 5; i++)
		{
			GGLHKGBKGKD.CGIHIPMLBFG();
		}
	}

	public void GGMBBFPLMHH()
	{
		EKGAJLAOGLH.Clear();
		EKGAJLAOGLH.AddRange(IGNODNHNJKG.Keys);
		foreach (GameObject item in EKGAJLAOGLH)
		{
			GCCMABMJBBD(item);
		}
		IGNODNHNJKG.Clear();
		KBCMIKOPKHK.Clear();
		KBCMIKOPKHK.AddRange(GMOOACCAMEF.Keys);
		foreach (PMPMEAMHHNA item2 in KBCMIKOPKHK)
		{
			while (GMOOACCAMEF.ContainsKey(item2))
			{
				DEAGFOOGAHP(item2.KKGEHCPMFDC);
			}
		}
		KBCMIKOPKHK.Clear();
		IFJFKNEJFBK.Clear();
		NIHEPGIAFDC.Clear();
		GMOOACCAMEF.Clear();
		ILAPBLKEMBC.Clear();
		GEIKBFOIFGG.GGMBBFPLMHH();
		GGLHKGBKGKD?.GGMBBFPLMHH();
	}

	public void GCCMABMJBBD(GameObject BJNGHCLFJAL)
	{
		if ((object)BJNGHCLFJAL == null)
		{
			return;
		}
		if (null != BJNGHCLFJAL && BJNGHCLFJAL.GetComponent<DummyVFXMarker>() != null)
		{
			UnityEngine.Object.Destroy(BJNGHCLFJAL);
			return;
		}
		if (!Application.isPlaying)
		{
			UnityEngine.Object.DestroyImmediate(BJNGHCLFJAL);
		}
		else
		{
			UnityEngine.Object.Destroy(BJNGHCLFJAL);
		}
		if (IGNODNHNJKG.ContainsKey(BJNGHCLFJAL))
		{
			PMPMEAMHHNA pMPMEAMHHNA = IGNODNHNJKG.get_Item(BJNGHCLFJAL);
			IGNODNHNJKG.Remove(BJNGHCLFJAL);
			DEAGFOOGAHP(pMPMEAMHHNA.KKGEHCPMFDC);
		}
	}

	public byte[] KJGJDMKBCJI(string LJOKKHADJFE)
	{
		LJOKKHADJFE = LJOKKHADJFE.Replace("Assets/", FFHMEDHDOCG.FBHGACJNOJG());
		UnityEngine.Debug.Log("原生资源path" + LJOKKHADJFE);
		if (!File.Exists(LJOKKHADJFE))
		{
			UnityEngine.Debug.LogError("原生资源path找不到" + LJOKKHADJFE);
			return null;
		}
		return File.ReadAllBytes(LJOKKHADJFE);
	}

	public void AEFDHAGGANH(GameObject BJNGHCLFJAL)
	{
		if ((object)BJNGHCLFJAL == null || IGNODNHNJKG.Count == 0)
		{
			return;
		}
		PMPMEAMHHNA pMPMEAMHHNA = default;
		bool flag = false;
		List<KeyValuePair<GameObject, PMPMEAMHHNA>> list = global::CBJBMMNFNCJ<List<KeyValuePair<GameObject, PMPMEAMHHNA>>>.BPNNBLKPKGL();
		try
		{
			list.Clear();
			foreach (KeyValuePair<GameObject, PMPMEAMHHNA> item in IGNODNHNJKG)
			{
				if (!flag && (object)item.Key == BJNGHCLFJAL)
				{
					pMPMEAMHHNA = item.Value;
					flag = true;
				}
				else
				{
					list.Add(item);
				}
			}
			if (!flag)
			{
				return;
			}
			IGNODNHNJKG.Clear();
			foreach (KeyValuePair<GameObject, PMPMEAMHHNA> item2 in list)
			{
				IGNODNHNJKG.Add(item2.Key, item2.Value);
			}
			UnityEngine.Object obj = pMPMEAMHHNA.KKGEHCPMFDC;
			if (obj != null)
			{
				DEAGFOOGAHP(obj);
			}
		}
		finally
		{
			JNIOMFNJBID.EJCOJJOOHFG(list);
		}
	}

	public void ABDDDNHIAJH()
	{
		CHJJGOAIIKD.Clear();
		foreach (KeyValuePair<Transform, AOKJEPBNDIH> item in AIHDIOPCANA)
		{
			if (item.Value.OFMMBJAKPIN.SafeIsUnityNull())
			{
				CHJJGOAIIKD.Add(item.Key);
				item.Value.JJKNCOLEFOO(item.Value.IIACELADLNF);
			}
		}
		foreach (Transform item2 in CHJJGOAIIKD)
		{
			AIHDIOPCANA.Remove(item2);
		}
		CHJJGOAIIKD.Clear();
	}

	[IteratorStateMachine(typeof(NNPFHKLMMKC))]
	public IEnumerator ANFBOMEDNPK()
	{
		//yield-return decompiler failed: Could not find currentField
		return new NNPFHKLMMKC(0)
		{
			_003C_003E4__this = this
		};
	}

	public void IBEOOELGBFM(UnityEngine.Object BPNAMLNEDMJ)
	{
		if (!APCFNMEIDEM.GGJBABEHCFB(BPNAMLNEDMJ))
		{
			DEAGFOOGAHP(BPNAMLNEDMJ);
		}
	}

	public Dictionary<string, List<string>> JEHFEJBGBOC()
	{
		Dictionary<string, List<string>> dictionary = new Dictionary<string, List<string>>();
		foreach (KeyValuePair<GameObject, PMPMEAMHHNA> item2 in IGNODNHNJKG)
		{
			string key = item2.Key.GetHashCode().ToString();
			string item = item2.Value.GetHashCode().ToString();
			List<string> value = null;
			if (!dictionary.TryGetValue(key, out value))
			{
				value = new List<string>();
				dictionary.Add(key, value);
			}
			value.Add(item);
		}
		return dictionary;
	}

	public void IAOMKEPOMLD(bool PDENOFJOBDE)
	{
		PHJBNOIKFFH(CPBPDNAHMAC: false);
		if (!PDENOFJOBDE)
		{
			return;
		}
		KBCMIKOPKHK.Clear();
		KBCMIKOPKHK.AddRange(IFJFKNEJFBK.Keys);
		using (List<PMPMEAMHHNA>.Enumerator enumerator = KBCMIKOPKHK.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				IMACFCMJDHK CS_0024_003C_003E8__locals7 = new IMACFCMJDHK();
				CS_0024_003C_003E8__locals7.kv = enumerator.Current;
				if (!NIHEPGIAFDC.ContainsKey(CS_0024_003C_003E8__locals7.kv) && !KFPKOJGGIMJ.Contains(CS_0024_003C_003E8__locals7.kv) && (!(CS_0024_003C_003E8__locals7.kv.GPKFJNBHPEA == typeof(GameObject)) || !(IGNODNHNJKG.Where((KeyValuePair<GameObject, PMPMEAMHHNA> s) => s.Value.Equals(CS_0024_003C_003E8__locals7.kv)).FirstOrDefault((KeyValuePair<GameObject, PMPMEAMHHNA> s) => s.Key != null && s.Key.scene.buildIndex == -1).Key != null)))
				{
					GMOOACCAMEF.TryGetValue(CS_0024_003C_003E8__locals7.kv, out var value);
					for (int num = 0; num < value; num++)
					{
						DEAGFOOGAHP(CS_0024_003C_003E8__locals7.kv.KKGEHCPMFDC);
					}
				}
			}
		}
		KBCMIKOPKHK.Clear();
		KFPKOJGGIMJ.Clear();
	}

	[Conditional("UNITY_EDITOR")]
	private void OHGICIAKHAE(UnityEngine.Object MPKNKOHEBDC)
	{
	}

	public void BEOAPPDEEOK()
	{
		for (int i = 0; i < 5; i++)
		{
			GGLHKGBKGKD.BEOAPPDEEOK();
		}
	}

	[Conditional("UNITY_EDITOR")]
	public void EENNJJFMNMD(Dictionary<string, Dictionary<Type, int>> PLDNADKNAIA)
	{
		PLDNADKNAIA.Clear();
		foreach (KeyValuePair<PMPMEAMHHNA, string> item in IFJFKNEJFBK)
		{
			if (!PLDNADKNAIA.TryGetValue(item.Value, out var value))
			{
				value = new Dictionary<Type, int>();
				PLDNADKNAIA.Add(item.Value, value);
			}
			value.Add(item.Key.GPKFJNBHPEA, GMOOACCAMEF.get_Item(item.Key));
		}
	}

	public void LHFIFPPHKNI(UnityEngine.Object BPNAMLNEDMJ)
	{
		PMPMEAMHHNA pMPMEAMHHNA = new PMPMEAMHHNA(BPNAMLNEDMJ);
		if (IFJFKNEJFBK.TryGetValue(pMPMEAMHHNA, out var _))
		{
			KFPKOJGGIMJ.Add(pMPMEAMHHNA);
		}
	}

	public void FMLFKDFLNIO<T>(ThreadPriority OFEAMDIDEMG, string LJOKKHADJFE, Action<string, UnityEngine.Object, object> JJKNCOLEFOO, object LCHDHKPOFMB = null) where T : UnityEngine.Object
	{
		HDCBOJCPFMH hDCBOJCPFMH = FIFOIKAFDJK.KIOMHMGBHLJ();
		hDCBOJCPFMH.LPGHBBNLIFA(LJOKKHADJFE, JJKNCOLEFOO, LCHDHKPOFMB);
		if (GGLHKGBKGKD.EKMKPPIDLOB() <= 0)
		{
			Application.backgroundLoadingPriority = OFEAMDIDEMG;
		}
		GGLHKGBKGKD.GAJCAICABIB<T>(LJOKKHADJFE, KCHPEGHJONI, hDCBOJCPFMH);
	}

	[Conditional("UNITY_EDITOR")]
	private void JEOBDNHNOED(UnityEngine.Object MPKNKOHEBDC)
	{
	}

	public void DEAGFOOGAHP(UnityEngine.Object BPNAMLNEDMJ)
	{
		if (BPNAMLNEDMJ == null)
		{
			return;
		}
		PMPMEAMHHNA key = new PMPMEAMHHNA(BPNAMLNEDMJ);
		if (IFJFKNEJFBK.TryGetValue(key, out var value))
		{
			GMOOACCAMEF.get_Item(key)--;
			if (GMOOACCAMEF.get_Item(key) <= 0)
			{
				IFJFKNEJFBK.Remove(key);
				GMOOACCAMEF.Remove(key);
				NIHEPGIAFDC.Remove(key);
				GGLHKGBKGKD.PEACBBMMGAL(value);
			}
			GGLHKGBKGKD.DEAGFOOGAHP(value, BPNAMLNEDMJ.GetType());
		}
		else
		{
			LoggerHelper.Error("尝试释放的资源并非从LoadAsset中加载,或者重复释放或者（资源已经被回收编辑器严格模式才会有可能）" + BPNAMLNEDMJ.name);
		}
	}

	public void EOAHMMEFCBH<T>(T GIANBBJADPH, string LJOKKHADJFE) where T : UnityEngine.Object
	{
		PMPMEAMHHNA key = new PMPMEAMHHNA(GIANBBJADPH);
		NIHEPGIAFDC.Add(key, LJOKKHADJFE);
		GGLHKGBKGKD.MLLBGACNEFM(LJOKKHADJFE);
	}

	public GameObject KNCABBLGKEH(string LJOKKHADJFE, Transform NMMILDIJDLE = null, bool DEOFNMNBAKN = false)
	{
		GameObject gameObject = MOHJAFJIHFL<GameObject>(LJOKKHADJFE);
		GameObject gameObject2 = null;
		if (gameObject != null)
		{
			gameObject2 = UnityEngine.Object.Instantiate(gameObject, NMMILDIJDLE, DEOFNMNBAKN);
			IGNODNHNJKG.Add(gameObject2, new PMPMEAMHHNA(gameObject));
		}
		else
		{
			LoggerHelper.Error("资源加载失败:" + LJOKKHADJFE);
		}
		return gameObject2;
	}

	public void GAJCAICABIB<T>(string LJOKKHADJFE, Action<string, UnityEngine.Object, object> JJKNCOLEFOO, object LCHDHKPOFMB = null) where T : UnityEngine.Object
	{
		HDCBOJCPFMH hDCBOJCPFMH = FIFOIKAFDJK.KIOMHMGBHLJ();
		hDCBOJCPFMH.LPGHBBNLIFA(LJOKKHADJFE, JJKNCOLEFOO, LCHDHKPOFMB);
		if (GGLHKGBKGKD.EKMKPPIDLOB() <= 0)
		{
			Application.backgroundLoadingPriority = ThreadPriority.Low;
		}
		GGLHKGBKGKD.GAJCAICABIB<T>(LJOKKHADJFE, KCHPEGHJONI, hDCBOJCPFMH);
	}

	public void IJKAHFLAHLG(GameObject IEELGIJIDAL, Action<UnityEngine.Object, GameObject, object> JJKNCOLEFOO, object LCHDHKPOFMB = null, Transform NMMILDIJDLE = null, bool DEOFNMNBAKN = false)
	{
		GEIKBFOIFGG.CCMNJALOJGK(IEELGIJIDAL, JJKNCOLEFOO, LCHDHKPOFMB, NMMILDIJDLE, DEOFNMNBAKN);
	}

	private void NKEOPHPDPPO(UnityEngine.Object IEELGIJIDAL, GameObject BJNGHCLFJAL, object LCHDHKPOFMB)
	{
		object[] array = (object[])LCHDHKPOFMB;
		string arg = array[0] as string;
		_ = (OGKJELDENAA)array[1];
		Action<string, UnityEngine.Object, object> action = array[2] as Action<string, UnityEngine.Object, object>;
		object arg2 = array[3];
		if (BJNGHCLFJAL != null)
		{
			IGNODNHNJKG.Add(BJNGHCLFJAL, new PMPMEAMHHNA(IEELGIJIDAL));
		}
		action?.Invoke(arg, BJNGHCLFJAL, arg2);
	}

	public void IGPEACJJBBH(string LJOKKHADJFE, LoadSceneMode AFEGDGALILF, object LCHDHKPOFMB, Action<float> HCOOIDAADAF, Action<object> MPKADOCJKHE)
	{
		IBNNIKLFDAF CS_0024_003C_003E8__locals2 = new IBNNIKLFDAF();
		CS_0024_003C_003E8__locals2.finishCallback = MPKADOCJKHE;
		Application.backgroundLoadingPriority = ThreadPriority.High;
		GGLHKGBKGKD.IGPEACJJBBH(LJOKKHADJFE, AFEGDGALILF, LCHDHKPOFMB, HCOOIDAADAF, (object obj) =>
		{
			CS_0024_003C_003E8__locals2.finishCallback(obj);
		});
	}

	public List<string> ANIAJCKBJMH()
	{
		List<string> list = new List<string>();
		string[] directories = Directory.GetDirectories(Application.dataPath, "_UI_*", SearchOption.TopDirectoryOnly);
		string[] directories2 = Directory.GetDirectories(Application.dataPath + "/ArtsResource", "Scene_*", SearchOption.TopDirectoryOnly);
		string[] directories3 = Directory.GetDirectories(Application.dataPath + "/ArtsResource", "MNgame_*", SearchOption.TopDirectoryOnly);
		string[] directories4 = Directory.GetDirectories(Application.dataPath + "/ConfigPrefab", "Spine_*", SearchOption.TopDirectoryOnly);
		string[] directories5 = Directory.GetDirectories(Application.dataPath + "/Cutscene", "Video_*", SearchOption.TopDirectoryOnly);
		string[] array = directories;
		for (int i = 0; i < array.Length; i++)
		{
			string item = Path.GetFileName(array[i]).Substring(4);
			if (!list.Contains(item))
			{
				list.Add(item);
			}
		}
		array = directories2;
		for (int i = 0; i < array.Length; i++)
		{
			string item2 = Path.GetFileName(array[i]).Substring(6);
			if (!list.Contains(item2))
			{
				list.Add(item2);
			}
		}
		array = directories3;
		for (int i = 0; i < array.Length; i++)
		{
			string item3 = Path.GetFileName(array[i]).Substring(7);
			if (!list.Contains(item3))
			{
				list.Add(item3);
			}
		}
		array = directories4;
		for (int i = 0; i < array.Length; i++)
		{
			string item4 = Path.GetFileName(array[i]).Substring(6);
			if (!list.Contains(item4))
			{
				list.Add(item4);
			}
		}
		array = directories5;
		for (int i = 0; i < array.Length; i++)
		{
			string item5 = Path.GetFileName(array[i]).Substring(6);
			if (!list.Contains(item5))
			{
				list.Add(item5);
			}
		}
		return list;
	}

	public void IJKAHFLAHLG(string LJOKKHADJFE, Action<string, UnityEngine.Object, object> JJKNCOLEFOO, object LCHDHKPOFMB = null, Transform NMMILDIJDLE = null, bool DEOFNMNBAKN = false)
	{
		HDCBOJCPFMH hDCBOJCPFMH = FIFOIKAFDJK.KIOMHMGBHLJ();
		hDCBOJCPFMH.LPGHBBNLIFA(LJOKKHADJFE, JJKNCOLEFOO, NMMILDIJDLE, DEOFNMNBAKN, LCHDHKPOFMB);
		GAJCAICABIB<GameObject>(LJOKKHADJFE, MNMBEOFNKJM, hDCBOJCPFMH);
	}

	public void HPLDALJHKHB(object IIACELADLNF, NILNOELNMGJ JJKNCOLEFOO, Transform OFMMBJAKPIN)
	{
		AIHDIOPCANA.set_Item(OFMMBJAKPIN, new AOKJEPBNDIH(JJKNCOLEFOO, OFMMBJAKPIN, IIACELADLNF));
	}

	public T MOHJAFJIHFL<T>(string LJOKKHADJFE) where T : UnityEngine.Object
	{
		T val = EOOJPPCBNLE<T>(LJOKKHADJFE);
		if (!val)
		{
			return val;
		}
		EOAHMMEFCBH(val, LJOKKHADJFE);
		return val;
	}

	public bool AJNDINDCNLL(string LJOKKHADJFE)
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((double[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = (double)/*Error near IL_0002: ldloc 2 (out-of-bounds)*/;
		if (/*Error near IL_0006: Stack underflow*/ != /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0008: Stack underflow*/ <= /*Error near IL_0008: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0008: Metadata token must be either a methoddef, memberref or methodspec*/;
	}

	public T EOOJPPCBNLE<T>(string LJOKKHADJFE) where T : UnityEngine.Object
	{
		T val = null;
		val = GGLHKGBKGKD.EOOJPPCBNLE<T>(LJOKKHADJFE);
		if (val != null)
		{
			PMPMEAMHHNA key = new PMPMEAMHHNA(val);
			if (!IFJFKNEJFBK.ContainsKey(key))
			{
				IFJFKNEJFBK.Add(key, LJOKKHADJFE);
				GMOOACCAMEF.Add(key, 0);
			}
			GMOOACCAMEF.get_Item(key)++;
		}
		return val;
	}

	private void KCHPEGHJONI(string LJOKKHADJFE, UnityEngine.Object BPNAMLNEDMJ, object LCHDHKPOFMB)
	{
		HDCBOJCPFMH hDCBOJCPFMH = (HDCBOJCPFMH)LCHDHKPOFMB;
		if (BPNAMLNEDMJ == null && LJOKKHADJFE.StartsWith("Assets/_UI/UIRes/Atlas/Icon"))
		{
			BPNAMLNEDMJ = GGLHKGBKGKD.EOOJPPCBNLE<Sprite>("Assets/_UI/UIRes/Atlas/Icon/Item/Item_404.png");
		}
		if (BPNAMLNEDMJ != null)
		{
			PMPMEAMHHNA key = new PMPMEAMHHNA(BPNAMLNEDMJ);
			if (!IFJFKNEJFBK.ContainsKey(key))
			{
				IFJFKNEJFBK.Add(key, LJOKKHADJFE);
				GMOOACCAMEF.Add(key, 0);
			}
			GMOOACCAMEF.get_Item(key)++;
		}
		hDCBOJCPFMH.BKKBENIACMA?.Invoke(LJOKKHADJFE, BPNAMLNEDMJ, hDCBOJCPFMH.CEGOMBCLFEM[0]);
		FIFOIKAFDJK.GCOIBHGFMOC(hDCBOJCPFMH);
		Application.backgroundLoadingPriority = ThreadPriority.BelowNormal;
	}

	public override void AOLIBMFIGEL()
	{
		base.AOLIBMFIGEL();
		GGMBBFPLMHH();
	}

	public override void HIMGLOBHPPI()
	{
		base.HIMGLOBHPPI();
		ABDDDNHIAJH();
		PHJBNOIKFFH(CPBPDNAHMAC: true);
		using (new ProfilerMarker("ResourceManager.ViewForceLoader.Update").Auto())
		{
			GGLHKGBKGKD?.Update();
			GEIKBFOIFGG.Update();
		}
	}

	[Conditional("UNITY_EDITOR")]
	private void HCFEHHHKACN(OGKJELDENAA OBEHNOOLDJK, UnityEngine.Object PJIBLJBPEAO)
	{
		if (JFFGIODBODO)
		{
			if (!FOKMPGELGEB.TryGetValue(PJIBLJBPEAO.GetInstanceID(), out var value))
			{
				value = global::CBJBMMNFNCJ<List<OGKJELDENAA>>.BPNNBLKPKGL();
				FOKMPGELGEB.Add(PJIBLJBPEAO.GetInstanceID(), value);
			}
			value.Add(OBEHNOOLDJK);
		}
	}

	internal JJNCFDMAGDE AJPPHAJLNOA(string AIAFJJENNMK)
	{
		return GGLHKGBKGKD.AJPPHAJLNOA(AIAFJJENNMK);
	}

	[Conditional("UNITY_EDITOR")]
	private void ACAJGDGFLJC(OGKJELDENAA OBEHNOOLDJK, UnityEngine.Object PJIBLJBPEAO)
	{
		if (KGJOLJIADCB)
		{
			ILAPBLKEMBC.Add(PJIBLJBPEAO.GetInstanceID(), OBEHNOOLDJK);
		}
	}

	public void LPGHBBNLIFA()
	{
		KPLPHLOODND.GGMBBFPLMHH();
		if (1 == 0)
		{
			return;
		}
		if (!ResUpdateConfig.Instance.MBFBHEIKDCF)
		{
			string path = FFHMEDHDOCG.MDENHBBEFPE() + "package-and-asset-infos";
			MODLDECJDDG mODLDECJDDG = null;
			if (File.Exists(path))
			{
				FileStream fileStream = new FileStream(path, FileMode.Open, FileAccess.Read);
				try
				{
					mODLDECJDDG = MODLDECJDDG.IDHIIDONIOL.ParseFrom(fileStream);
				}
				catch (Exception)
				{
					mODLDECJDDG = new MODLDECJDDG();
					mODLDECJDDG.JHMKNGKNAJM.Add("");
				}
				fileStream.Close();
			}
			else
			{
				mODLDECJDDG = new MODLDECJDDG();
				mODLDECJDDG.JHMKNGKNAJM.Add("");
			}
			mODLDECJDDG.MCADDECJIAJ();
			GGLHKGBKGKD = new JFIOINGNJCD(mODLDECJDDG);
		}
		else
		{
			GGLHKGBKGKD = new CPFJAFCCFLP();
		}
	}

	public void CEFACMAMGJM(string KBHLJDGLNMJ)
	{
		GGLHKGBKGKD.CEFACMAMGJM(KBHLJDGLNMJ);
	}

	[Conditional("UNITY_EDITOR")]
	private void HPNGBDOMKGI(UnityEngine.Object MPKNKOHEBDC)
	{
	}

	private void PHJBNOIKFFH(bool CPBPDNAHMAC)
	{
		if (CPBPDNAHMAC)
		{
			return;
		}
		EKGAJLAOGLH.Clear();
		foreach (KeyValuePair<GameObject, PMPMEAMHHNA> item in IGNODNHNJKG)
		{
			if (item.Key == null)
			{
				EKGAJLAOGLH.Add(item.Key);
			}
		}
		foreach (GameObject item2 in EKGAJLAOGLH)
		{
			GCCMABMJBBD(item2);
		}
		EKGAJLAOGLH.Clear();
	}

	public void EAMPKFNDMHK()
	{
		if (!(GGLHKGBKGKD is LCAGGLPDMAN))
		{
			GGLHKGBKGKD = new LCAGGLPDMAN(new List<AssetBundleBuildInfo>());
		}
	}

	public GameObject OFAKLPKEPBD(string LJOKKHADJFE, Transform NMMILDIJDLE = null, bool DEOFNMNBAKN = false)
	{
		GameObject gameObject = EOOJPPCBNLE<GameObject>(LJOKKHADJFE);
		GameObject gameObject2 = null;
		if (gameObject != null)
		{
			gameObject2 = UnityEngine.Object.Instantiate(gameObject, NMMILDIJDLE, DEOFNMNBAKN);
			IGNODNHNJKG.Add(gameObject2, new PMPMEAMHHNA(gameObject));
		}
		else
		{
			LoggerHelper.Error("资源加载失败:" + LJOKKHADJFE);
		}
		return gameObject2;
	}

	public bool GOLMNENDKEE(string LJOKKHADJFE)
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((double[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = (double)/*Error near IL_0002: ldloc 2 (out-of-bounds)*/;
		if (/*Error near IL_0006: Stack underflow*/ != /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0008: Stack underflow*/ <= /*Error near IL_0008: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0008: Metadata token must be either a methoddef, memberref or methodspec*/;
	}

	public UnityEngine.Object EOOJPPCBNLE(string LJOKKHADJFE)
	{
		return EOOJPPCBNLE<UnityEngine.Object>(LJOKKHADJFE);
	}
}
