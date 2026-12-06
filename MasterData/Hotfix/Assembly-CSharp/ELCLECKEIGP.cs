using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using AVG3DSystem;
using CommonFrameWork;
using DG.Tweening;
using GF2.Message;
using Google.Protobuf;
using Google.Protobuf.Collections;
using ICSharpCode.SharpZipLib.Zip;
using Lobby.World;
using LobbyEventManager;
using LogEngine;
using MiniGames.Bicycle;
using Sirenix.Utilities;
using Unity.Mathematics;
using UnityEngine;

public class ELCLECKEIGP : Singleton<ELCLECKEIGP>
{
	public class IOCKFEFDBIH
	{
		public BIMHIAPDNGO CFHGOMLELFD;

		public string OKDCGCHBAKE = "";

		public Action LKCIBCPIEEO;

		public bool IFAEHDNEFBF = true;
	}

	public enum POPDFBCHMBE
	{
		Furniture,
		HandMade,
		ExhibitionWallPaper,
		Exhibition,
		Photo,
		StickerTotal
	}

	public class NOJDEJBIAGE
	{
		[CompilerGenerated]
		private string OKCJANNEIFN__BackingField;

		public int DLENGHKMLKF;

		public string LOFOELMBDBM = "";

		public Dictionary<uint, uint> OJBGBCFGBAJ = new Dictionary<uint, uint>();

		public uint OHALKMECEIG;

		public uint EFKPCFMGLBF;

		public RepeatedField<uint> IMHANJHHIII = new RepeatedField<uint>();

		public RepeatedField<uint> MHLHGOEICBH = new RepeatedField<uint>();

		public Dictionary<uint, List<uint>> LOFPEPGMJJM = new Dictionary<uint, List<uint>>();

		private Action<int> BOOGBBPDMEI;

		private ANPEJKABBJA JBPBMECGJPH;

		private RepeatedField<uint> GBIJLJDDMMI = new RepeatedField<uint>();

		private RepeatedField<uint> EAOHMKDLENN = new RepeatedField<uint>();

		private uint NJBGADCJJCK;

		private uint PKFFLNEFJMA;

		private MapField<uint, FCHILGKKKHP.AHLOPALHHME.NEEAGIBONLG> KPCIFHLNEJF = new MapField<uint, FCHILGKKKHP.AHLOPALHHME.NEEAGIBONLG>();

		public string OMLJOLDNBOE
		{
			[CompilerGenerated]
			get
			{
				return OKCJANNEIFN__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				OKCJANNEIFN__BackingField = value;
			}
		}

		private void FNJHLHDCHDE(int CLPIBAHMDDP)
		{
			if (CLPIBAHMDDP != -1000001)
			{
				BOOGBBPDMEI?.Invoke(CLPIBAHMDDP);
				BOOGBBPDMEI = null;
				return;
			}
			Singleton<ELCLECKEIGP>.Instance.OFNCMHFOJHJ = BNBIEELLEML.MNCMHKPLCMO(JBPBMECGJPH);
			Singleton<ELCLECKEIGP>.Instance.GMFFMHPIGJH = BNBIEELLEML.MNCMHKPLCMO(Singleton<ELCLECKEIGP>.Instance.OFNCMHFOJHJ);
			foreach (KeyValuePair<uint, FCHILGKKKHP.AHLOPALHHME.NEEAGIBONLG> item in KPCIFHLNEJF)
			{
				HashSet<uint> range = item.Value.OPLIDCCNAGN.ToHashSet();
				if (Singleton<JOLLHDEEDJL>.Instance.FMLODFDLIAK.TryGetValue(item.Key, out var value))
				{
					value.Clear();
					value.AddRange(range);
				}
				else
				{
					Singleton<JOLLHDEEDJL>.Instance.FMLODFDLIAK.Add(item.Key, new HashSet<uint>());
					Singleton<JOLLHDEEDJL>.Instance.FMLODFDLIAK.get_Item(item.Key).AddRange(range);
				}
			}
			Singleton<JAFOLEPKFME>.Instance.OPLJIBBDCDE = NJBGADCJJCK;
			Singleton<JAFOLEPKFME>.Instance.MFBBLNDDNGC = PKFFLNEFJMA;
			Singleton<JAFOLEPKFME>.Instance.KJPKHLONHNO(GBIJLJDDMMI, EAOHMKDLENN);
			Singleton<JAFOLEPKFME>.Instance.NFIOCHNAAKK(new RepeatedField<NKONNFBHNPD>());
			Singleton<ELCLECKEIGP>.Instance.JOIKCEJELBK(MFGHGCDIPCM: false);
			Singleton<EFGLCGLPMEC>.Instance.GILEHBMCMHA();
			if (DLENGHKMLKF != 0 && Singleton<ELCLECKEIGP>.Instance.OENIPGMBOKB.ContainsKey((uint)DLENGHKMLKF))
			{
				EKLADIPPMBF.GHFDBJAHACI.NNMAKNHDBOA nNMAKNHDBOA = Singleton<ELCLECKEIGP>.Instance.OENIPGMBOKB.get_Item((uint)DLENGHKMLKF);
				Singleton<JAFOLEPKFME>.Instance.CHBFJPDILDL(nNMAKNHDBOA.GOCKJDCIHMA, nNMAKNHDBOA.LOIGJGJHIAN);
			}
			uint? num = MonoSingleton<LobbyHelper>.IMEHFOJFKKB?.LobbySceneManager?.EEIEEAHLPLH;
			if (num.HasValue && num.GetValueOrDefault() != 0)
			{
				MonoSingleton<LobbyHelper>.IMEHFOJFKKB.RoomMgr?.IFMEGGNPICA(MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.EEIEEAHLPLH);
				MonoSingleton<LobbyHelper>.IMEHFOJFKKB.RoomMgr?.CKILGIFCOAF(MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.EEIEEAHLPLH);
			}
			Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.OnSchemeBackUpApply, null, null);
			BOOGBBPDMEI?.Invoke(CLPIBAHMDDP);
			BOOGBBPDMEI = null;
		}

		public void MHCBHMHCEJC(string LOFOELMBDBM)
		{
			this.LOFOELMBDBM = LOFOELMBDBM;
			if (!string.IsNullOrEmpty(OMLJOLDNBOE))
			{
				FLCNDPNJILN();
			}
		}

		public void NLPBKPKJDOD()
		{
			ANPEJKABBJA aNPEJKABBJA = Singleton<ELCLECKEIGP>.Instance.MLHEDPBAPIM();
			NIJCKENBIHJ();
			foreach (KeyValuePair<uint, FOGKDJMNAMG> item in aNPEJKABBJA.JHBJIBCCILG)
			{
				foreach (KeyValuePair<uint, uint> item2 in item.Value.GPENOCLDAFF)
				{
					OJBGBCFGBAJ.set_Item(item2.Key, item2.Value);
				}
			}
			if (KJCNAGHJJCO(Singleton<JOLLHDEEDJL>.Instance.FMLODFDLIAK.Keys.ToList()))
			{
				foreach (KeyValuePair<uint, HashSet<uint>> item3 in Singleton<JOLLHDEEDJL>.Instance.FMLODFDLIAK)
				{
					LOFPEPGMJJM.Add(item3.Key, new List<uint>());
					LOFPEPGMJJM.get_Item(item3.Key).AddRange(item3.Value);
				}
			}
			if (Singleton<KCCEOAPFOEH>.Instance.ILKCDDJHNFD(10211u))
			{
				OHALKMECEIG = Singleton<JAFOLEPKFME>.Instance.OPLJIBBDCDE;
				EFKPCFMGLBF = Singleton<JAFOLEPKFME>.Instance.MFBBLNDDNGC;
				MHLHGOEICBH.AddRange(Singleton<JAFOLEPKFME>.Instance.HGCPNCBCDID);
			}
			JNJGMKLLICE jNJGMKLLICE = new JNJGMKLLICE();
			foreach (uint item4 in Singleton<JAFOLEPKFME>.Instance.AHECBGOILFI)
			{
				jNJGMKLLICE.KADCAENJOCG(item4);
				uint hGDCIDANMCL = jNJGMKLLICE.HGDCIDANMCL;
				if (Singleton<KCCEOAPFOEH>.Instance.ILKCDDJHNFD(hGDCIDANMCL))
				{
					uint fGGOFDJBDKM = BNFCCKMOAOF(hGDCIDANMCL);
					if (Singleton<KCCEOAPFOEH>.Instance.AOEHMNIPLBF(fGGOFDJBDKM))
					{
						IMHANJHHIII.Add(item4);
					}
				}
			}
			FLCNDPNJILN();
		}

		public void NIJCKENBIHJ()
		{
			OJBGBCFGBAJ.Clear();
			IMHANJHHIII.Clear();
			MHLHGOEICBH.Clear();
			LOFPEPGMJJM.Clear();
		}

		public void CLMEMJPJIIH(ANPEJKABBJA MEABNFPBPMN)
		{
			NIJCKENBIHJ();
			foreach (KeyValuePair<uint, FOGKDJMNAMG> item in MEABNFPBPMN.JHBJIBCCILG)
			{
				foreach (KeyValuePair<uint, uint> item2 in item.Value.GPENOCLDAFF)
				{
					OJBGBCFGBAJ.set_Item(item2.Key, item2.Value);
				}
			}
			LOFOELMBDBM = MEABNFPBPMN.MOLMKCBPIAH;
			if (Singleton<ELCLECKEIGP>.Instance.KKJBLDNKJFL.ContainsKey((uint)DLENGHKMLKF))
			{
				EKLADIPPMBF.GHFDBJAHACI.EHJLJKPNIHD eHJLJKPNIHD = Singleton<ELCLECKEIGP>.Instance.KKJBLDNKJFL.get_Item((uint)DLENGHKMLKF);
				MHLHGOEICBH.AddRange(eHJLJKPNIHD.ABMPPHLKAPF);
				IMHANJHHIII.AddRange(eHJLJKPNIHD.AHECBGOILFI);
				OHALKMECEIG = eHJLJKPNIHD.OPLJIBBDCDE;
				EFKPCFMGLBF = eHJLJKPNIHD.MFBBLNDDNGC;
			}
			else
			{
				OHALKMECEIG = Singleton<JAFOLEPKFME>.Instance.OPLJIBBDCDE;
				EFKPCFMGLBF = Singleton<JAFOLEPKFME>.Instance.MFBBLNDDNGC;
			}
			FLCNDPNJILN();
		}

		public void FLCNDPNJILN()
		{
			List<uint> list = new List<uint>();
			List<byte> list2 = Encoding.UTF8.GetBytes(LOFOELMBDBM).ToList();
			List<uint> list3 = new List<uint>();
			int count = list2.Count;
			while (list2.Count % 4 > 0)
			{
				list2.Add(0);
			}
			for (int i = 0; i < list2.Count / 4; i++)
			{
				list3.Add(BitConverter.ToUInt32(list2.ToArray(), i * 4));
			}
			list.Add(KBEBLHEANKM.LHPJEEKKJCE() ? 20001u : 10001u);
			list.Add((uint)count);
			list.AddRange(list3);
			list.Add((uint)OJBGBCFGBAJ.Count);
			foreach (KeyValuePair<uint, uint> item in OJBGBCFGBAJ)
			{
				list.Add(item.Key);
				list.Add(item.Value);
			}
			list.Add(OHALKMECEIG);
			list.Add((uint)IMHANJHHIII.Count);
			list.AddRange(IMHANJHHIII);
			list.Add((uint)MHLHGOEICBH.Count);
			list.AddRange(MHLHGOEICBH);
			list.Add((uint)LOFPEPGMJJM.Count);
			foreach (KeyValuePair<uint, List<uint>> item2 in LOFPEPGMJJM)
			{
				list.Add(item2.Key);
				list.Add((uint)item2.Value.Count);
				list.AddRange(item2.Value);
			}
			list.Add(EFKPCFMGLBF);
			LoggerHelper.Info("转换前" + string.Join(",", list));
			List<byte> list4 = new List<byte>();
			for (int j = 0; j < list.Count; j++)
			{
				list4.AddRange(BitConverter.GetBytes(list.get_Item(j)));
			}
			byte[] inArray;
			using (MemoryStream memoryStream = new MemoryStream())
			{
				using (ZipOutputStream zipOutputStream = new ZipOutputStream(memoryStream))
				{
					zipOutputStream.SetLevel(9);
					ZipEntry entry = new ZipEntry("entry")
					{
						DateTime = DateTime.Now
					};
					zipOutputStream.PutNextEntry(entry);
					zipOutputStream.Write(list4.ToArray(), 0, list4.Count);
					zipOutputStream.CloseEntry();
				}
				inArray = memoryStream.ToArray();
			}
			string text = Convert.ToBase64String(inArray);
			LoggerHelper.Info("转换后" + text);
			text = "LS:" + text;
			OMLJOLDNBOE = text;
		}

		public void MHEFCJAOLCM(Action<int> PJOEPJLIBJB = null)
		{
			BOOGBBPDMEI = PJOEPJLIBJB;
			FCHILGKKKHP fCHILGKKKHP = new FCHILGKKKHP();
			fCHILGKKKHP.PMKJECNDEND = (uint)DLENGHKMLKF;
			GBIJLJDDMMI.Clear();
			EAOHMKDLENN.Clear();
			KPCIFHLNEJF.Clear();
			JBPBMECGJPH = BNBIEELLEML.MNCMHKPLCMO(Singleton<ELCLECKEIGP>.Instance.OFNCMHFOJHJ);
			if (DLENGHKMLKF == 0)
			{
				JBPBMECGJPH = BNBIEELLEML.MNCMHKPLCMO(Singleton<ELCLECKEIGP>.Instance.OFNCMHFOJHJ);
			}
			else
			{
				if (Singleton<ELCLECKEIGP>.Instance.FHJNEHOIMHD(DLENGHKMLKF))
				{
					JBPBMECGJPH = new ANPEJKABBJA();
				}
				JBPBMECGJPH = Singleton<ELCLECKEIGP>.Instance.AOBFACAPPDM.get_Item(DLENGHKMLKF - 1);
			}
			foreach (KeyValuePair<uint, FOGKDJMNAMG> item in JBPBMECGJPH.JHBJIBCCILG)
			{
				item.Value.GPENOCLDAFF.Clear();
			}
			foreach (KeyValuePair<uint, uint> item2 in OJBGBCFGBAJ)
			{
				uint key = item2.Key;
				bool flag = false;
				uint value = item2.Value;
				if (value == 0)
				{
					continue;
				}
				CONDFODNIPL dataById = LKPKEOCIFAI.HENHKMNDKJH.GetDataById(value);
				if (dataById == null || dataById.HFECNFHCGGM != 0)
				{
					flag = Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(dataById.HFECNFHCGGM, 0L) > 0;
					LoggerHelper.Info($"家具皮肤{value}对应道具{dataById.HFECNFHCGGM}拥有状态{flag}");
				}
				else
				{
					IHDMGCPOKLN dataById2 = LKPKEOCIFAI.IGOLFCOGOJG.GetDataById(dataById?.EBGDFPKGDBA ?? 0);
					if (dataById2 == null)
					{
						continue;
					}
					flag = Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(dataById2.HFECNFHCGGM, 0L) > 0;
					LoggerHelper.Info($"家具皮肤组{dataById.EBGDFPKGDBA}对应道具{dataById2.HFECNFHCGGM}拥有状态{flag}");
				}
				if (!((value == 0) | flag) || !Singleton<KCCEOAPFOEH>.Instance.ILKCDDJHNFD(key))
				{
					continue;
				}
				uint num = BNFCCKMOAOF(key);
				if (Singleton<KCCEOAPFOEH>.Instance.AOEHMNIPLBF(num))
				{
					fCHILGKKKHP.GPENOCLDAFF.Add(key, value);
					if (!JBPBMECGJPH.JHBJIBCCILG.ContainsKey(num))
					{
						JBPBMECGJPH.JHBJIBCCILG.Add(num, new FOGKDJMNAMG());
					}
					JBPBMECGJPH.JHBJIBCCILG[num].GPENOCLDAFF.Add(key, value);
				}
			}
			if (KJCNAGHJJCO(LOFPEPGMJJM.Keys.ToList()))
			{
				foreach (KeyValuePair<uint, List<uint>> item3 in LOFPEPGMJJM)
				{
					fCHILGKKKHP.GKEJEBKHJFN.Add(item3.Key, new FCHILGKKKHP.AHLOPALHHME.NEEAGIBONLG());
					foreach (uint item4 in item3.Value)
					{
						if (Singleton<JOLLHDEEDJL>.Instance.HOGPHLBEOEC(item4))
						{
							fCHILGKKKHP.GKEJEBKHJFN[item3.Key].OPLIDCCNAGN.Add(item4);
						}
					}
				}
			}
			KPCIFHLNEJF = fCHILGKKKHP.GKEJEBKHJFN;
			Dictionary<uint, int> dictionary = new Dictionary<uint, int>();
			if (Singleton<KCCEOAPFOEH>.Instance.ILKCDDJHNFD(10211u))
			{
				GPDKGJNAOKO gPDKGJNAOKO = new GPDKGJNAOKO();
				foreach (uint item5 in MHLHGOEICBH)
				{
					gPDKGJNAOKO.KADCAENJOCG(item5);
					uint mMABGJHKGAM = gPDKGJNAOKO.MMABGJHKGAM;
					if (!dictionary.ContainsKey(mMABGJHKGAM))
					{
						dictionary.set_Item(mMABGJHKGAM, Singleton<OCOKBDONLOK>.Instance.AHFJGHKCOEB(mMABGJHKGAM)?.MPHHMBBAMOB ?? 0);
					}
					LoggerHelper.Info($"使用{mMABGJHKGAM}数量{dictionary.get_Item(mMABGJHKGAM)}判断通过{dictionary.get_Item(mMABGJHKGAM) > 0}");
					if (dictionary.get_Item(mMABGJHKGAM) > 0)
					{
						dictionary.get_Item(mMABGJHKGAM)--;
						fCHILGKKKHP.NDHDOOMPOGJ.Add(item5);
					}
				}
				bool flag2 = Singleton<BJMKLHLNMJL>.Instance.PKDFMFKJBBC(133u, OHALKMECEIG);
				fCHILGKKKHP.OPLJIBBDCDE = (flag2 ? OHALKMECEIG : Singleton<JAFOLEPKFME>.Instance.OPLJIBBDCDE);
				fCHILGKKKHP.MFBBLNDDNGC = EFKPCFMGLBF;
			}
			else
			{
				fCHILGKKKHP.OPLJIBBDCDE = Singleton<JAFOLEPKFME>.Instance.OPLJIBBDCDE;
				fCHILGKKKHP.MFBBLNDDNGC = Singleton<JAFOLEPKFME>.Instance.MFBBLNDDNGC;
			}
			if (fCHILGKKKHP.OPLJIBBDCDE == 0)
			{
				fCHILGKKKHP.OPLJIBBDCDE = LKPKEOCIFAI.PIBEGEOMEJF.KNEAHGFHHEF;
			}
			if (fCHILGKKKHP.MFBBLNDDNGC == 0)
			{
				fCHILGKKKHP.MFBBLNDDNGC = LKPKEOCIFAI.PIBEGEOMEJF.PFCBDIIMFFP;
			}
			GBIJLJDDMMI = fCHILGKKKHP.NDHDOOMPOGJ;
			NJBGADCJJCK = fCHILGKKKHP.OPLJIBBDCDE;
			PKFFLNEFJMA = fCHILGKKKHP.MFBBLNDDNGC;
			JNJGMKLLICE jNJGMKLLICE = new JNJGMKLLICE();
			LoggerHelper.Info("再计算应用的房间使用掉的摆件数量");
			foreach (uint item6 in IMHANJHHIII)
			{
				jNJGMKLLICE.KADCAENJOCG(item6);
				uint hGDCIDANMCL = jNJGMKLLICE.HGDCIDANMCL;
				uint fGGOFDJBDKM = BNFCCKMOAOF(hGDCIDANMCL);
				if (Singleton<KCCEOAPFOEH>.Instance.AOEHMNIPLBF(fGGOFDJBDKM) && Singleton<KCCEOAPFOEH>.Instance.ILKCDDJHNFD(hGDCIDANMCL))
				{
					uint hFECNFHCGGM = jNJGMKLLICE.HFECNFHCGGM;
					if (!dictionary.ContainsKey(hFECNFHCGGM))
					{
						dictionary.Add(hFECNFHCGGM, Singleton<OCOKBDONLOK>.Instance.AHFJGHKCOEB(hFECNFHCGGM)?.MPHHMBBAMOB ?? 0);
					}
					LoggerHelper.Info($"使用{hFECNFHCGGM}数量{dictionary.get_Item(hFECNFHCGGM)}判断通过{dictionary.get_Item(hFECNFHCGGM) > 0}");
					if (dictionary.get_Item(hFECNFHCGGM) > 0)
					{
						dictionary.get_Item(hFECNFHCGGM)--;
						fCHILGKKKHP.AHECBGOILFI.Add(item6);
					}
				}
			}
			EAOHMKDLENN = fCHILGKKKHP.AHECBGOILFI;
			Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(fCHILGKKKHP, FNJHLHDCHDE);
		}

		public bool LLNFGHDDKGK(string JJHIEGJDPCP)
		{
			OMLJOLDNBOE = JJHIEGJDPCP;
			NIJCKENBIHJ();
			if (string.IsNullOrEmpty(JJHIEGJDPCP))
			{
				return false;
			}
			LoggerHelper.Info("解析前" + JJHIEGJDPCP);
			if (!JJHIEGJDPCP.StartsWith("LS:"))
			{
				return false;
			}
			JJHIEGJDPCP = KGNOGECHPBE(JJHIEGJDPCP);
			byte[] array = null;
			try
			{
				using (MemoryStream baseInputStream = new MemoryStream(Convert.FromBase64String(JJHIEGJDPCP)))
				{
					using ZipInputStream zipInputStream = new ZipInputStream(baseInputStream);
					if (zipInputStream.GetNextEntry() != null)
					{
						using MemoryStream memoryStream = new MemoryStream();
						int num = 2048;
						byte[] array2 = new byte[2048];
						while (true)
						{
							num = zipInputStream.Read(array2, 0, array2.Length);
							if (num <= 0)
							{
								break;
							}
							memoryStream.Write(array2, 0, num);
						}
						array = memoryStream.ToArray();
					}
				}
				List<uint> list = new List<uint>();
				for (int i = 0; i < array.Length / 4; i++)
				{
					list.Add(BitConverter.ToUInt32(array, i * 4));
				}
				LoggerHelper.Info("解析后" + string.Join(",", list));
				int num2 = 1;
				if ((list.get_Item(0) == 2 && !KBEBLHEANKM.LHPJEEKKJCE()) || (list.get_Item(0) == 200 && KBEBLHEANKM.LHPJEEKKJCE()))
				{
					List<uint> list2 = new List<uint>();
					uint num3 = list.get_Item(num2++);
					for (int j = 0; j < (num3 + 3) / 4; j++)
					{
						list2.Add(list.get_Item(num2++));
					}
					List<byte> list3 = new List<byte>();
					List<byte> list4 = new List<byte>();
					for (int k = 0; k < list2.Count; k++)
					{
						list3.AddRange(BitConverter.GetBytes(list2.get_Item(k)));
					}
					for (int l = 0; l < num3; l++)
					{
						list4.Add(list3.get_Item(l));
					}
					if (list4.Count > 0)
					{
						LOFOELMBDBM = Encoding.UTF8.GetString(list4.ToArray());
					}
					int index = num2++;
					for (int m = 0; m < list.get_Item(index); m++)
					{
						OJBGBCFGBAJ.set_Item(list.get_Item(num2++), list.get_Item(num2++));
					}
					OHALKMECEIG = list.get_Item(num2++);
					index = num2++;
					for (int n = 0; n < list.get_Item(index); n++)
					{
						IMHANJHHIII.Add(list.get_Item(num2++));
					}
					index = num2++;
					for (int num4 = 0; num4 < list.get_Item(index); num4++)
					{
						MHLHGOEICBH.Add(list.get_Item(num2++));
					}
					index = num2++;
					LOFPEPGMJJM.Add(1u, new List<uint>());
					for (int num5 = 0; num5 < list.get_Item(index); num5++)
					{
						LOFPEPGMJJM.get_Item(1u).Add(list.get_Item(num2++));
					}
					EFKPCFMGLBF = list.get_Item(num2++);
				}
				else
				{
					if ((list.get_Item(0) != 10001 || KBEBLHEANKM.LHPJEEKKJCE()) && (list.get_Item(0) != 20001 || !KBEBLHEANKM.LHPJEEKKJCE()))
					{
						throw new Exception($"Unhandled version: {list.get_Item(0)}");
					}
					List<uint> list5 = new List<uint>();
					uint num6 = list.get_Item(num2++);
					for (int num7 = 0; num7 < (num6 + 3) / 4; num7++)
					{
						list5.Add(list.get_Item(num2++));
					}
					List<byte> list6 = new List<byte>();
					List<byte> list7 = new List<byte>();
					for (int num8 = 0; num8 < list5.Count; num8++)
					{
						list6.AddRange(BitConverter.GetBytes(list5.get_Item(num8)));
					}
					for (int num9 = 0; num9 < num6; num9++)
					{
						list7.Add(list6.get_Item(num9));
					}
					if (list7.Count > 0)
					{
						LOFOELMBDBM = Encoding.UTF8.GetString(list7.ToArray());
					}
					int index2 = num2++;
					for (int num10 = 0; num10 < list.get_Item(index2); num10++)
					{
						OJBGBCFGBAJ.set_Item(list.get_Item(num2++), list.get_Item(num2++));
					}
					OHALKMECEIG = list.get_Item(num2++);
					index2 = num2++;
					for (int num11 = 0; num11 < list.get_Item(index2); num11++)
					{
						IMHANJHHIII.Add(list.get_Item(num2++));
					}
					index2 = num2++;
					for (int num12 = 0; num12 < list.get_Item(index2); num12++)
					{
						MHLHGOEICBH.Add(list.get_Item(num2++));
					}
					index2 = num2++;
					for (int num13 = 0; num13 < list.get_Item(index2); num13++)
					{
						uint key = list.get_Item(num2++);
						int index3 = num2++;
						LOFPEPGMJJM.Add(key, new List<uint>());
						for (int num14 = 0; num14 < list.get_Item(index3); num14++)
						{
							LOFPEPGMJJM.get_Item(key).Add(list.get_Item(num2++));
						}
					}
					EFKPCFMGLBF = list.get_Item(num2++);
				}
			}
			catch (Exception ex)
			{
				LoggerHelper.Error("解析失败:" + ex.ToString());
				return false;
			}
			return true;
		}

		public bool EIBIOJAAFHI()
		{
			foreach (KeyValuePair<uint, uint> item in OJBGBCFGBAJ)
			{
				uint key = item.Key;
				if (!Singleton<KCCEOAPFOEH>.Instance.ILKCDDJHNFD(key))
				{
					return false;
				}
				bool flag = false;
				uint value = item.Value;
				if (value == 0)
				{
					flag = true;
				}
				else
				{
					CONDFODNIPL dataById = LKPKEOCIFAI.HENHKMNDKJH.GetDataById(value);
					if (dataById == null || dataById.HFECNFHCGGM != 0)
					{
						flag = Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(dataById.HFECNFHCGGM, 0L) > 0;
						LoggerHelper.Info($"家具皮肤{value}对应道具{dataById.HFECNFHCGGM}拥有状态{flag}");
					}
					else
					{
						IHDMGCPOKLN dataById2 = LKPKEOCIFAI.IGOLFCOGOJG.GetDataById(dataById?.EBGDFPKGDBA ?? 0);
						if (dataById2 == null)
						{
							continue;
						}
						flag = Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(dataById2.HFECNFHCGGM, 0L) > 0;
						LoggerHelper.Info($"家具皮肤组{dataById.EBGDFPKGDBA}对应道具{dataById2.HFECNFHCGGM}拥有状态{flag}");
					}
				}
				if (!flag)
				{
					return false;
				}
			}
			if (!KJCNAGHJJCO(LOFPEPGMJJM.Keys.ToList()))
			{
				foreach (KeyValuePair<uint, List<uint>> item2 in LOFPEPGMJJM)
				{
					if (item2.Value.Count > 0)
					{
						return false;
					}
				}
			}
			foreach (KeyValuePair<uint, List<uint>> item3 in LOFPEPGMJJM)
			{
				foreach (uint item4 in item3.Value)
				{
					if (!Singleton<JOLLHDEEDJL>.Instance.HOGPHLBEOEC(item4))
					{
						return false;
					}
				}
			}
			if (!Singleton<KCCEOAPFOEH>.Instance.ILKCDDJHNFD(10211u) && MHLHGOEICBH.Count > 0)
			{
				return false;
			}
			Dictionary<uint, int> dictionary = new Dictionary<uint, int>();
			GPDKGJNAOKO gPDKGJNAOKO = new GPDKGJNAOKO();
			foreach (uint item5 in MHLHGOEICBH)
			{
				gPDKGJNAOKO.KADCAENJOCG(item5);
				uint mMABGJHKGAM = gPDKGJNAOKO.MMABGJHKGAM;
				if (!dictionary.ContainsKey(mMABGJHKGAM))
				{
					dictionary.set_Item(mMABGJHKGAM, Singleton<OCOKBDONLOK>.Instance.AHFJGHKCOEB(mMABGJHKGAM)?.MPHHMBBAMOB ?? 0);
				}
				LoggerHelper.Info($"使用{mMABGJHKGAM}数量{dictionary.get_Item(mMABGJHKGAM)}判断通过{dictionary.get_Item(mMABGJHKGAM) > 0}");
				if (dictionary.get_Item(mMABGJHKGAM) <= 0)
				{
					return false;
				}
				dictionary.get_Item(mMABGJHKGAM)--;
			}
			if (OHALKMECEIG != 0 && !Singleton<BJMKLHLNMJL>.Instance.PKDFMFKJBBC(133u, OHALKMECEIG))
			{
				return false;
			}
			JNJGMKLLICE jNJGMKLLICE = new JNJGMKLLICE();
			foreach (uint item6 in IMHANJHHIII)
			{
				jNJGMKLLICE.KADCAENJOCG(item6);
				uint hGDCIDANMCL = jNJGMKLLICE.HGDCIDANMCL;
				if (!Singleton<KCCEOAPFOEH>.Instance.ILKCDDJHNFD(hGDCIDANMCL))
				{
					return false;
				}
				uint fGGOFDJBDKM = BNFCCKMOAOF(hGDCIDANMCL);
				if (!Singleton<KCCEOAPFOEH>.Instance.AOEHMNIPLBF(fGGOFDJBDKM))
				{
					return false;
				}
				uint hFECNFHCGGM = jNJGMKLLICE.HFECNFHCGGM;
				if (!dictionary.ContainsKey(hFECNFHCGGM))
				{
					dictionary.Add(hFECNFHCGGM, Singleton<OCOKBDONLOK>.Instance.AHFJGHKCOEB(hFECNFHCGGM)?.MPHHMBBAMOB ?? 0);
				}
				LoggerHelper.Info($"使用{hFECNFHCGGM}数量{dictionary.get_Item(hFECNFHCGGM)}判断通过{dictionary.get_Item(hFECNFHCGGM) > 0}");
				if (dictionary.get_Item(hFECNFHCGGM) <= 0)
				{
					return false;
				}
				dictionary.get_Item(hFECNFHCGGM)--;
			}
			return true;
		}
	}

	public class JNGBJHABHNP
	{
		[CompilerGenerated]
		private sealed class MPIOBFDPFON
		{
			public ANPEJKABBJA targetScheme;

			public JNGBJHABHNP _003C_003E4__this;

			public uint targetWallPaper;

			public uint targetCompartd;

			public RepeatedField<uint> targetExhibition;

			public RepeatedField<uint> targetHandMade;

			public COALOGACAEN cmdData;

			internal void JLADAGEIDKN(int r)
			{
				if (!r.PDGJBGCPCDD())
				{
					return;
				}
				Singleton<ELCLECKEIGP>.Instance.OFNCMHFOJHJ = targetScheme.Clone();
				Singleton<ELCLECKEIGP>.Instance.GMFFMHPIGJH = targetScheme.Clone();
				RepeatedField<NKONNFBHNPD> pCPOGGFAINE = Singleton<JAFOLEPKFME>.Instance.PCPOGGFAINE;
				RepeatedField<NKONNFBHNPD> repeatedField = new RepeatedField<NKONNFBHNPD>();
				FFOKLPLMDBJ fFOKLPLMDBJ = new FFOKLPLMDBJ();
				foreach (NKONNFBHNPD item in pCPOGGFAINE)
				{
					fFOKLPLMDBJ.KADCAENJOCG(item);
					if (fFOKLPLMDBJ.IDCDOBMGOKG != _003C_003E4__this.FGGOFDJBDKM)
					{
						repeatedField.Add(item);
					}
				}
				foreach (FFOKLPLMDBJ item2 in _003C_003E4__this.LBBCJLGNJKI)
				{
					repeatedField.Add(item2.FPLPCCIOLMC());
				}
				Singleton<JAFOLEPKFME>.Instance.OPLJIBBDCDE = targetWallPaper;
				Singleton<JAFOLEPKFME>.Instance.MFBBLNDDNGC = targetCompartd;
				Singleton<JAFOLEPKFME>.Instance.KJPKHLONHNO(targetExhibition, targetHandMade);
				Singleton<JAFOLEPKFME>.Instance.NFIOCHNAAKK(repeatedField);
				foreach (KeyValuePair<uint, List<uint>> item3 in _003C_003E4__this.LOFPEPGMJJM)
				{
					Singleton<JOLLHDEEDJL>.Instance.FMLODFDLIAK.set_Item(item3.Key, new HashSet<uint>());
					Singleton<JOLLHDEEDJL>.Instance.FMLODFDLIAK.get_Item(item3.Key).AddRange(item3.Value);
				}
				if (_003C_003E4__this.FGGOFDJBDKM == 104 && _003C_003E4__this.DLENGHKMLKF != 0 && Singleton<ELCLECKEIGP>.Instance.OENIPGMBOKB.ContainsKey(_003C_003E4__this.DLENGHKMLKF))
				{
					EKLADIPPMBF.GHFDBJAHACI.NNMAKNHDBOA nNMAKNHDBOA = Singleton<ELCLECKEIGP>.Instance.OENIPGMBOKB.get_Item(_003C_003E4__this.DLENGHKMLKF);
					Singleton<JAFOLEPKFME>.Instance.CHBFJPDILDL(nNMAKNHDBOA.GOCKJDCIHMA, nNMAKNHDBOA.LOIGJGJHIAN);
				}
				Singleton<EFGLCGLPMEC>.Instance.IDMEMHJDJGG(_003C_003E4__this.FGGOFDJBDKM, cmdData.KPFAMBCDHCI);
				Singleton<ELCLECKEIGP>.Instance.PPHPHMENGEJ(_003C_003E4__this.FGGOFDJBDKM, cmdData.BCFMPEICJPF);
				Singleton<ELCLECKEIGP>.Instance.JOIKCEJELBK(MFGHGCDIPCM: false);
				Singleton<EFGLCGLPMEC>.Instance.GILEHBMCMHA();
				if (cmdData.BCFMPEICJPF != null)
				{
					MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CustomEditMgr.GJHMNCBLMLO(_003C_003E4__this.FGGOFDJBDKM, PKFIGKGMJCJ: false);
				}
				MonoSingleton<LobbyHelper>.IMEHFOJFKKB.RoomMgr.FDFGGHPEJGN(_003C_003E4__this.FGGOFDJBDKM);
				uint num = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.EEIEEAHLPLH;
				if (num != 0 && num != _003C_003E4__this.FGGOFDJBDKM)
				{
					MonoSingleton<LobbyHelper>.IMEHFOJFKKB.RoomMgr.FDFGGHPEJGN(num);
				}
				Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.OnSchemeBackUpApply, null, null);
			}

			public MPIOBFDPFON()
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
		private string OEMGKLLJPFJ__BackingField;

		public uint DLENGHKMLKF;

		public uint FGGOFDJBDKM;

		public string LOFOELMBDBM = "";

		public Dictionary<uint, uint> OJBGBCFGBAJ = new Dictionary<uint, uint>();

		public uint OHALKMECEIG;

		public uint EFKPCFMGLBF;

		public RepeatedField<uint> IMHANJHHIII = new RepeatedField<uint>();

		public RepeatedField<uint> MHLHGOEICBH = new RepeatedField<uint>();

		public RepeatedField<FFOKLPLMDBJ> LBBCJLGNJKI = new RepeatedField<FFOKLPLMDBJ>();

		public Dictionary<uint, List<uint>> LOFPEPGMJJM = new Dictionary<uint, List<uint>>();

		public Dictionary<uint, BMCDGBPFMNH> KMFOCDIFOHK = new Dictionary<uint, BMCDGBPFMNH>();

		public Dictionary<uint, EFGLCGLPMEC.FFHPMIIIBDM> EBFPFMFPMDH = new Dictionary<uint, EFGLCGLPMEC.FFHPMIIIBDM>();

		public uint GABEAFDKDCP;

		public Dictionary<uint, HGOCGFLJGEH> GGGHOKDEJJO = new Dictionary<uint, HGOCGFLJGEH>();

		private const uint HOKHNJIBKHB = 3u;

		public string OMLJOLDNBOE => "LSR:" + CKEOLNKEMKO;

		public string CKEOLNKEMKO
		{
			[CompilerGenerated]
			get
			{
				return OEMGKLLJPFJ__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				OEMGKLLJPFJ__BackingField = value;
			}
		}

		public void GIKCODBAOOE(uint FGGOFDJBDKM)
		{
			NIJCKENBIHJ();
			this.FGGOFDJBDKM = FGGOFDJBDKM;
			Singleton<ELCLECKEIGP>.Instance.OFNCMHFOJHJ.JHBJIBCCILG.TryGetValue(FGGOFDJBDKM, out var value);
			if (value != null)
			{
				foreach (KeyValuePair<uint, uint> item in value.GPENOCLDAFF)
				{
					OJBGBCFGBAJ.Add(item.Key, item.Value);
				}
				foreach (KeyValuePair<uint, BMCDGBPFMNH> item2 in value.DDOHBPOFMJF)
				{
					if (HHHIEONNGKB(item2.Key))
					{
						KMFOCDIFOHK.Add(item2.Key, new BMCDGBPFMNH(item2.Value));
					}
				}
			}
			foreach (BEJOBBHMBNI item3 in LKPKEOCIFAI.BIGAMEPBFIF.GetList())
			{
				if (HHHIEONNGKB(item3.HJPHJMMIAGJ) && BNFCCKMOAOF(item3.ONFNKGIOIAH) == FGGOFDJBDKM && Singleton<EFGLCGLPMEC>.Instance.EBFPFMFPMDH.ContainsKey(item3.HJPHJMMIAGJ))
				{
					EBFPFMFPMDH.Add(item3.HJPHJMMIAGJ, new EFGLCGLPMEC.FFHPMIIIBDM(Singleton<EFGLCGLPMEC>.Instance.EBFPFMFPMDH.get_Item(item3.HJPHJMMIAGJ)));
				}
			}
			RepeatedField<uint> aHECBGOILFI = Singleton<JAFOLEPKFME>.Instance.AHECBGOILFI;
			JNJGMKLLICE jNJGMKLLICE = new JNJGMKLLICE();
			for (int num = aHECBGOILFI.Count - 1; num >= 0; num--)
			{
				jNJGMKLLICE.KADCAENJOCG(aHECBGOILFI[num]);
				if (jNJGMKLLICE.IDCDOBMGOKG == FGGOFDJBDKM)
				{
					IMHANJHHIII.Add(aHECBGOILFI[num]);
				}
			}
			foreach (NKONNFBHNPD item4 in Singleton<JAFOLEPKFME>.Instance.PCPOGGFAINE)
			{
				FFOKLPLMDBJ fFOKLPLMDBJ = new FFOKLPLMDBJ();
				fFOKLPLMDBJ.KADCAENJOCG(item4);
				if (fFOKLPLMDBJ.IDCDOBMGOKG == FGGOFDJBDKM)
				{
					LBBCJLGNJKI.Add(fFOKLPLMDBJ);
				}
			}
			if (FGGOFDJBDKM == 102 && Singleton<KCCEOAPFOEH>.Instance.ILKCDDJHNFD(10211u))
			{
				OHALKMECEIG = Singleton<JAFOLEPKFME>.Instance.OPLJIBBDCDE;
				EFKPCFMGLBF = Singleton<JAFOLEPKFME>.Instance.MFBBLNDDNGC;
				RepeatedField<uint> hGCPNCBCDID = Singleton<JAFOLEPKFME>.Instance.HGCPNCBCDID;
				MHLHGOEICBH.AddRange(hGCPNCBCDID);
			}
			foreach (KeyValuePair<uint, HashSet<uint>> item5 in Singleton<JOLLHDEEDJL>.Instance.FMLODFDLIAK)
			{
				if (BNFCCKMOAOF(LKPKEOCIFAI.GIEJBFOJPGA.GetDataById(item5.Key).ONFNKGIOIAH) == FGGOFDJBDKM)
				{
					LOFPEPGMJJM.set_Item(item5.Key, new List<uint>());
					LOFPEPGMJJM.get_Item(item5.Key).AddRange(item5.Value);
				}
			}
			GABEAFDKDCP = Singleton<ELCLECKEIGP>.Instance.LLLDLHFLGLP(FGGOFDJBDKM);
			Dictionary<uint, HGOCGFLJGEH> dictionary = Singleton<ELCLECKEIGP>.Instance.KLGAMOKFHJJ(FGGOFDJBDKM);
			if (dictionary != null)
			{
				foreach (KeyValuePair<uint, HGOCGFLJGEH> item6 in dictionary)
				{
					GGGHOKDEJJO.Add(item6.Key, item6.Value.MIAONEDPMMA());
				}
			}
			FLCNDPNJILN();
		}

		private void DCBJFEEGJPA(List<uint> DMLAAAJAFLL)
		{
			int num = 1;
			List<uint> list = new List<uint>();
			FGGOFDJBDKM = DMLAAAJAFLL.get_Item(num++);
			uint num2 = DMLAAAJAFLL.get_Item(num++);
			uint num3 = num2;
			for (int i = 0; i < (num3 + 3) / 4; i++)
			{
				list.Add(DMLAAAJAFLL.get_Item(num++));
			}
			List<byte> list2 = new List<byte>();
			List<byte> list3 = new List<byte>();
			for (int j = 0; j < list.Count; j++)
			{
				list2.AddRange(BitConverter.GetBytes(list.get_Item(j)));
			}
			for (int k = 0; k < num3; k++)
			{
				list3.Add(list2.get_Item(k));
			}
			if (list3.Count > 0)
			{
				LOFOELMBDBM = Encoding.UTF8.GetString(list3.ToArray());
			}
			num2 = DMLAAAJAFLL.get_Item(num++);
			for (int l = 0; l < num2; l++)
			{
				OJBGBCFGBAJ.set_Item(DMLAAAJAFLL.get_Item(num++), DMLAAAJAFLL.get_Item(num++));
			}
			OHALKMECEIG = DMLAAAJAFLL.get_Item(num++);
			EFKPCFMGLBF = DMLAAAJAFLL.get_Item(num++);
			num2 = DMLAAAJAFLL.get_Item(num++);
			for (int m = 0; m < num2; m++)
			{
				IMHANJHHIII.Add(DMLAAAJAFLL.get_Item(num++));
			}
			num2 = DMLAAAJAFLL.get_Item(num++);
			for (int n = 0; n < num2; n++)
			{
				MHLHGOEICBH.Add(DMLAAAJAFLL.get_Item(num++));
			}
			num2 = DMLAAAJAFLL.get_Item(num++);
			for (int num4 = 0; num4 < num2; num4++)
			{
				uint iMBDBDFDNLH = DMLAAAJAFLL.get_Item(num++);
				uint hFECNFHCGGM = DMLAAAJAFLL.get_Item(num++);
				NKONNFBHNPD mKCJOCBBDMM = new NKONNFBHNPD
				{
					BMPKMJAHGJB = iMBDBDFDNLH,
					ACIBPBNJPFD = 0u
				};
				FFOKLPLMDBJ fFOKLPLMDBJ = new FFOKLPLMDBJ();
				fFOKLPLMDBJ.KADCAENJOCG(mKCJOCBBDMM);
				fFOKLPLMDBJ.HFECNFHCGGM = hFECNFHCGGM;
				LBBCJLGNJKI.Add(fFOKLPLMDBJ);
			}
			num2 = DMLAAAJAFLL.get_Item(num++);
			for (int num5 = 0; num5 < num2; num5++)
			{
				uint key = DMLAAAJAFLL.get_Item(num++);
				uint num6 = DMLAAAJAFLL.get_Item(num++);
				LOFPEPGMJJM.Add(key, new List<uint>());
				for (int num7 = 0; num7 < num6; num7++)
				{
					LOFPEPGMJJM.get_Item(key).Add(DMLAAAJAFLL.get_Item(num++));
				}
			}
			num2 = DMLAAAJAFLL.get_Item(num++);
			for (int num8 = 0; num8 < num2; num8++)
			{
				uint key2 = DMLAAAJAFLL.get_Item(num++);
				KMFOCDIFOHK.Add(key2, new BMCDGBPFMNH());
				KMFOCDIFOHK.get_Item(key2).BKGGEFEJHCM = DMLAAAJAFLL.get_Item(num++);
				uint num9 = DMLAAAJAFLL.get_Item(num++);
				for (int num10 = 0; num10 < num9; num10++)
				{
					KMFOCDIFOHK.get_Item(key2).KCAMJGOCJMB.Add(DMLAAAJAFLL.get_Item(num++));
				}
				uint num11 = DMLAAAJAFLL.get_Item(num++);
				for (int num12 = 0; num12 < num11; num12++)
				{
					uint value = DMLAAAJAFLL.get_Item(num++);
					KMFOCDIFOHK.get_Item(key2).JHPOKIEFDAF.Add((uint)num12, value);
				}
			}
			GABEAFDKDCP = DMLAAAJAFLL.get_Item(num++);
			num2 = DMLAAAJAFLL.get_Item(num++);
			for (int num13 = 0; num13 < num2; num13++)
			{
				HGOCGFLJGEH hGOCGFLJGEH = new HGOCGFLJGEH();
				GGGHOKDEJJO.set_Item(DMLAAAJAFLL.get_Item(num++), hGOCGFLJGEH);
				hGOCGFLJGEH.FGGOFDJBDKM = DMLAAAJAFLL.get_Item(num++);
				hGOCGFLJGEH.FGCKOBMEKBH = DMLAAAJAFLL.get_Item(num++);
				hGOCGFLJGEH.FCPGFIFHLFO = DMLAAAJAFLL.get_Item(num++);
				hGOCGFLJGEH.DIFPDBHBDAA = DMLAAAJAFLL.get_Item(num++);
				hGOCGFLJGEH.ALOAMFEFOGN = DMLAAAJAFLL.get_Item(num++);
				hGOCGFLJGEH.ANMNDKFBGLL = DMLAAAJAFLL.get_Item(num++);
				hGOCGFLJGEH.CKCAOMJBIKB = new Vector2Int((int)DMLAAAJAFLL.get_Item(num++), (int)DMLAAAJAFLL.get_Item(num++));
				hGOCGFLJGEH.IIDLNHFNHMB = (float)DMLAAAJAFLL.get_Item(num++) / 100000f;
				hGOCGFLJGEH.GPMJNEKMNGG = (int)DMLAAAJAFLL.get_Item(num++);
				hGOCGFLJGEH.MDCJADGDMAD = DMLAAAJAFLL.get_Item(num++);
				uint num14 = DMLAAAJAFLL.get_Item(num++);
				for (int num15 = 0; num15 < num14; num15++)
				{
					hGOCGFLJGEH.HGBPLFLCJFI.Add(DMLAAAJAFLL.get_Item(num++));
				}
			}
		}

		public void FAPOEBLPLMM(List<Vector2Int> FACGBIINHJF = null)
		{
			MPIOBFDPFON CS_0024_003C_003E8__locals61 = new MPIOBFDPFON();
			CS_0024_003C_003E8__locals61._003C_003E4__this = this;
			CS_0024_003C_003E8__locals61.cmdData = new COALOGACAEN();
			CS_0024_003C_003E8__locals61.cmdData.PMKJECNDEND = DLENGHKMLKF;
			CS_0024_003C_003E8__locals61.cmdData.IDCDOBMGOKG = FGGOFDJBDKM;
			CS_0024_003C_003E8__locals61.cmdData.GKKOMFKDAKI.Clear();
			if (FACGBIINHJF != null)
			{
				foreach (Vector2Int item in FACGBIINHJF)
				{
					CS_0024_003C_003E8__locals61.cmdData.GKKOMFKDAKI.Add(new COALOGACAEN.MPBAPMGFIHG.LKPBOKJPDGH
					{
						IDCDOBMGOKG = (uint)item.x,
						EEKPIJAHOFK = (uint)item.y
					});
				}
			}
			CS_0024_003C_003E8__locals61.targetScheme = Singleton<ELCLECKEIGP>.Instance.OFNCMHFOJHJ.Clone();
			if (!CS_0024_003C_003E8__locals61.targetScheme.JHBJIBCCILG.ContainsKey(FGGOFDJBDKM))
			{
				CS_0024_003C_003E8__locals61.targetScheme.JHBJIBCCILG[FGGOFDJBDKM] = new FOGKDJMNAMG();
			}
			FOGKDJMNAMG fOGKDJMNAMG = CS_0024_003C_003E8__locals61.targetScheme.JHBJIBCCILG[FGGOFDJBDKM];
			fOGKDJMNAMG.GPENOCLDAFF.Clear();
			foreach (KeyValuePair<uint, uint> item2 in OJBGBCFGBAJ)
			{
				fOGKDJMNAMG.GPENOCLDAFF.Add(item2.Key, item2.Value);
			}
			foreach (KeyValuePair<uint, BMCDGBPFMNH> item3 in fOGKDJMNAMG.DDOHBPOFMJF)
			{
				if (HHHIEONNGKB(item3.Key))
				{
					item3.Value.BKGGEFEJHCM = 0u;
					item3.Value.KCAMJGOCJMB.Clear();
					item3.Value.JHPOKIEFDAF.Clear();
				}
			}
			foreach (KeyValuePair<uint, BMCDGBPFMNH> item4 in KMFOCDIFOHK)
			{
				fOGKDJMNAMG.DDOHBPOFMJF[item4.Key] = new BMCDGBPFMNH(item4.Value);
			}
			CS_0024_003C_003E8__locals61.cmdData.IMDNFLHGKBL = fOGKDJMNAMG;
			foreach (KeyValuePair<uint, EFGLCGLPMEC.FFHPMIIIBDM> item5 in EBFPFMFPMDH)
			{
				CS_0024_003C_003E8__locals61.cmdData.KPFAMBCDHCI[item5.Key] = new EFGLCGLPMEC.FFHPMIIIBDM(item5.Value).IDOCNJHNPGC();
			}
			CS_0024_003C_003E8__locals61.targetExhibition = Singleton<JAFOLEPKFME>.Instance.HGCPNCBCDID.Clone();
			CS_0024_003C_003E8__locals61.targetHandMade = Singleton<JAFOLEPKFME>.Instance.AHECBGOILFI.Clone();
			CS_0024_003C_003E8__locals61.targetCompartd = Singleton<JAFOLEPKFME>.Instance.MFBBLNDDNGC;
			CS_0024_003C_003E8__locals61.targetWallPaper = Singleton<JAFOLEPKFME>.Instance.OPLJIBBDCDE;
			if (FGGOFDJBDKM == 102)
			{
				CS_0024_003C_003E8__locals61.targetExhibition.Clear();
				CS_0024_003C_003E8__locals61.targetExhibition.AddRange(MHLHGOEICBH);
				CS_0024_003C_003E8__locals61.targetCompartd = EFKPCFMGLBF;
				CS_0024_003C_003E8__locals61.targetWallPaper = OHALKMECEIG;
			}
			Dictionary<uint, int> dictionary = new Dictionary<uint, int>();
			JNJGMKLLICE jNJGMKLLICE = new JNJGMKLLICE();
			for (int num = CS_0024_003C_003E8__locals61.targetHandMade.Count - 1; num >= 0; num--)
			{
				jNJGMKLLICE.KADCAENJOCG(CS_0024_003C_003E8__locals61.targetHandMade[num]);
				if (jNJGMKLLICE.IDCDOBMGOKG == FGGOFDJBDKM)
				{
					CS_0024_003C_003E8__locals61.targetHandMade.RemoveAt(num);
				}
				else
				{
					dictionary.set_Item(jNJGMKLLICE.HFECNFHCGGM, (dictionary.TryGetValue(jNJGMKLLICE.HFECNFHCGGM, out var value) ? value : 0) + 1);
				}
			}
			FFOKLPLMDBJ fFOKLPLMDBJ = new FFOKLPLMDBJ();
			foreach (NKONNFBHNPD item6 in Singleton<JAFOLEPKFME>.Instance.PCPOGGFAINE)
			{
				fFOKLPLMDBJ.KADCAENJOCG(item6);
				if (FGGOFDJBDKM != fFOKLPLMDBJ.IDCDOBMGOKG)
				{
					uint hFECNFHCGGM = fFOKLPLMDBJ.HFECNFHCGGM;
					if (Singleton<ELCLECKEIGP>.Instance.JANFHEFGGPD(hFECNFHCGGM))
					{
						dictionary.set_Item(hFECNFHCGGM, (dictionary.TryGetValue(hFECNFHCGGM, out var value2) ? value2 : 0) + 1);
					}
				}
			}
			foreach (KeyValuePair<uint, Dictionary<uint, HGOCGFLJGEH>> item7 in Singleton<ELCLECKEIGP>.Instance.DAFNBMLAGDC())
			{
				if (item7.Key == FGGOFDJBDKM)
				{
					continue;
				}
				foreach (HGOCGFLJGEH value7 in item7.Value.Values)
				{
					if (value7.DIFPDBHBDAA != 0)
					{
						uint dIFPDBHBDAA = value7.DIFPDBHBDAA;
						if (Singleton<ELCLECKEIGP>.Instance.JANFHEFGGPD(dIFPDBHBDAA))
						{
							dictionary.set_Item(dIFPDBHBDAA, (dictionary.TryGetValue(dIFPDBHBDAA, out var value3) ? value3 : 0) + 1);
						}
					}
				}
			}
			foreach (uint item8 in IMHANJHHIII.ToList())
			{
				jNJGMKLLICE.KADCAENJOCG(item8);
				uint hFECNFHCGGM2 = jNJGMKLLICE.HFECNFHCGGM;
				int num2 = (dictionary.TryGetValue(hFECNFHCGGM2, out var value4) ? value4 : 0);
				int num3 = Singleton<EEDEOLNDCFF>.Instance.LGGMKEAIIDB(CHHIPDJJENF(hFECNFHCGGM2), MDNIILLFDAD: false, 0L);
				if (Mathf.Max(0, num3 - num2) <= 0)
				{
					IMHANJHHIII.Remove(item8);
				}
				dictionary.set_Item(jNJGMKLLICE.HFECNFHCGGM, num2 + 1);
			}
			CS_0024_003C_003E8__locals61.targetHandMade.AddRange(IMHANJHHIII);
			CS_0024_003C_003E8__locals61.cmdData.AHECBGOILFI.AddRange(CS_0024_003C_003E8__locals61.targetHandMade);
			CS_0024_003C_003E8__locals61.cmdData.NDHDOOMPOGJ.AddRange(CS_0024_003C_003E8__locals61.targetExhibition);
			foreach (FFOKLPLMDBJ item9 in LBBCJLGNJKI)
			{
				CS_0024_003C_003E8__locals61.cmdData.OLNKDEBFBDK.Add(item9.FPLPCCIOLMC());
			}
			CS_0024_003C_003E8__locals61.cmdData.MFBBLNDDNGC = CS_0024_003C_003E8__locals61.targetCompartd;
			CS_0024_003C_003E8__locals61.cmdData.OPLJIBBDCDE = CS_0024_003C_003E8__locals61.targetWallPaper;
			foreach (KeyValuePair<uint, List<uint>> item10 in LOFPEPGMJJM)
			{
				CS_0024_003C_003E8__locals61.cmdData.GKEJEBKHJFN.Add(item10.Key, new COALOGACAEN.MPBAPMGFIHG.KIBMJONKCEI());
				CS_0024_003C_003E8__locals61.cmdData.GKEJEBKHJFN[item10.Key].OPLIDCCNAGN.AddRange(item10.Value);
			}
			NGGBAOMODNK dataById = LKPKEOCIFAI.JIBMJKOPLEJ.GetDataById(FGGOFDJBDKM);
			if ((dataById != null && dataById.DJGPIFCAILJ == 3) || GABEAFDKDCP != 0 || GGGHOKDEJJO.Count > 0)
			{
				Dictionary<uint, int> dictionary2 = new Dictionary<uint, int>();
				GPDKGJNAOKO gPDKGJNAOKO = new GPDKGJNAOKO();
				foreach (uint item11 in Singleton<JAFOLEPKFME>.Instance.HGCPNCBCDID)
				{
					if (FGGOFDJBDKM == 102)
					{
						continue;
					}
					gPDKGJNAOKO.KADCAENJOCG(item11);
					uint mMABGJHKGAM = gPDKGJNAOKO.MMABGJHKGAM;
					if (Singleton<ELCLECKEIGP>.Instance.JANFHEFGGPD(mMABGJHKGAM))
					{
						if (!dictionary2.ContainsKey(mMABGJHKGAM))
						{
							dictionary2.set_Item(mMABGJHKGAM, Singleton<EEDEOLNDCFF>.Instance.LGGMKEAIIDB(CHHIPDJJENF(mMABGJHKGAM), MDNIILLFDAD: false, 0L));
						}
						dictionary2.get_Item(mMABGJHKGAM)--;
					}
				}
				JNJGMKLLICE jNJGMKLLICE2 = new JNJGMKLLICE();
				foreach (uint item12 in Singleton<JAFOLEPKFME>.Instance.AHECBGOILFI)
				{
					jNJGMKLLICE2.KADCAENJOCG(item12);
					if (FGGOFDJBDKM == jNJGMKLLICE2.IDCDOBMGOKG)
					{
						continue;
					}
					uint hFECNFHCGGM3 = jNJGMKLLICE2.HFECNFHCGGM;
					if (Singleton<ELCLECKEIGP>.Instance.JANFHEFGGPD(hFECNFHCGGM3))
					{
						if (!dictionary2.ContainsKey(hFECNFHCGGM3))
						{
							dictionary2.set_Item(hFECNFHCGGM3, Singleton<EEDEOLNDCFF>.Instance.LGGMKEAIIDB(CHHIPDJJENF(hFECNFHCGGM3), MDNIILLFDAD: false, 0L));
						}
						dictionary2.get_Item(hFECNFHCGGM3)--;
					}
				}
				FFOKLPLMDBJ fFOKLPLMDBJ2 = new FFOKLPLMDBJ();
				foreach (NKONNFBHNPD item13 in Singleton<JAFOLEPKFME>.Instance.BCDLCHJEEEB)
				{
					fFOKLPLMDBJ2.KADCAENJOCG(item13);
					if (FGGOFDJBDKM == fFOKLPLMDBJ2.IDCDOBMGOKG)
					{
						continue;
					}
					uint hFECNFHCGGM4 = fFOKLPLMDBJ2.HFECNFHCGGM;
					if (Singleton<ELCLECKEIGP>.Instance.JANFHEFGGPD(hFECNFHCGGM4))
					{
						if (!dictionary2.ContainsKey(hFECNFHCGGM4))
						{
							dictionary2.set_Item(hFECNFHCGGM4, Singleton<EEDEOLNDCFF>.Instance.LGGMKEAIIDB(CHHIPDJJENF(hFECNFHCGGM4), MDNIILLFDAD: false, 0L));
						}
						dictionary2.get_Item(hFECNFHCGGM4)--;
					}
				}
				Singleton<ELCLECKEIGP>.Instance.GOKDOHAMPCK(dictionary2, null, FGGOFDJBDKM);
				if (GIDAIDHJBFI.IFJAPFKFFPI.Count > 0)
				{
					foreach (uint item14 in GIDAIDHJBFI.IFJAPFKFFPI)
					{
						if (!dictionary2.ContainsKey(item14))
						{
							dictionary2.set_Item(item14, Singleton<EEDEOLNDCFF>.Instance.LGGMKEAIIDB(CHHIPDJJENF(item14), MDNIILLFDAD: false, 0L));
						}
						dictionary2.get_Item(item14)++;
					}
				}
				List<uint> list = new List<uint>();
				foreach (KeyValuePair<uint, HGOCGFLJGEH> item15 in GGGHOKDEJJO)
				{
					HGOCGFLJGEH value5 = item15.Value;
					if (value5.DIFPDBHBDAA != 0)
					{
						uint dIFPDBHBDAA2 = value5.DIFPDBHBDAA;
						if (!dictionary2.ContainsKey(dIFPDBHBDAA2))
						{
							dictionary2.set_Item(dIFPDBHBDAA2, Singleton<EEDEOLNDCFF>.Instance.LGGMKEAIIDB(CHHIPDJJENF(dIFPDBHBDAA2), MDNIILLFDAD: false, 0L));
						}
						if (dictionary2.get_Item(dIFPDBHBDAA2) <= 0)
						{
							list.Add(item15.Key);
							continue;
						}
						dictionary2.get_Item(dIFPDBHBDAA2)--;
						uint fCPGFIFHLFO = value5.FCPGFIFHLFO;
						if (fCPGFIFHLFO == 0)
						{
							continue;
						}
						LEHLFIHMDPK dataById2 = LKPKEOCIFAI.AKFPNKIJMND.GetDataById(fCPGFIFHLFO);
						if (dataById2 == null)
						{
							continue;
						}
						bool num4;
						if (dataById2.ICHENGEAMGJ == 0)
						{
							num4 = Singleton<KCCEOAPFOEH>.Instance.ILKCDDJHNFD(fCPGFIFHLFO);
						}
						else
						{
							if (dataById2.CICBJAGANKJ == 0)
							{
								goto IL_0a5c;
							}
							num4 = Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(dataById2.CICBJAGANKJ, 0L) > 0;
						}
						if (num4)
						{
							continue;
						}
						goto IL_0a5c;
					}
					if (value5.FCPGFIFHLFO != 0)
					{
						LEHLFIHMDPK dataById3 = LKPKEOCIFAI.AKFPNKIJMND.GetDataById(value5.FCPGFIFHLFO);
						if (dataById3 != null && !((dataById3.ICHENGEAMGJ == 0) ? Singleton<KCCEOAPFOEH>.Instance.ILKCDDJHNFD(value5.FCPGFIFHLFO) : (dataById3.CICBJAGANKJ != 0 && Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(dataById3.CICBJAGANKJ, 0L) > 0 && Singleton<ELCLECKEIGP>.Instance.FKJLAPLIIHM(value5.ANMNDKFBGLL))))
						{
							list.Add(item15.Key);
						}
					}
					continue;
					IL_0a5c:
					list.Add(item15.Key);
				}
				foreach (uint item16 in list)
				{
					GGGHOKDEJJO.Remove(item16);
				}
				Dictionary<uint, int> dictionary3 = new Dictionary<uint, int>();
				List<uint> list2 = new List<uint>(GGGHOKDEJJO.Keys);
				list2.Sort();
				foreach (uint item17 in list2)
				{
					HGOCGFLJGEH hGOCGFLJGEH = GGGHOKDEJJO.get_Item(item17);
					if (hGOCGFLJGEH.DIFPDBHBDAA != 0)
					{
						continue;
					}
					uint fCPGFIFHLFO2 = hGOCGFLJGEH.FCPGFIFHLFO;
					if (fCPGFIFHLFO2 == 0)
					{
						continue;
					}
					LEHLFIHMDPK dataById4 = LKPKEOCIFAI.AKFPNKIJMND.GetDataById(fCPGFIFHLFO2);
					if (dataById4 != null && dataById4.ICHENGEAMGJ != 0 && dataById4.CICBJAGANKJ != 0)
					{
						if (!dictionary3.TryGetValue(fCPGFIFHLFO2, out var value6))
						{
							int num5 = Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(dataById4.CICBJAGANKJ, 0L);
							int num6 = Singleton<ELCLECKEIGP>.Instance.MFIELALHFNE(fCPGFIFHLFO2, FGGOFDJBDKM);
							value6 = Math.Max(0, num5 - num6);
							dictionary3.set_Item(fCPGFIFHLFO2, value6);
						}
						if (dictionary3.get_Item(fCPGFIFHLFO2) <= 0)
						{
							GGGHOKDEJJO.Remove(item17);
						}
						else
						{
							dictionary3.get_Item(fCPGFIFHLFO2)--;
						}
					}
				}
				bool flag;
				do
				{
					flag = false;
					List<uint> list3 = new List<uint>();
					foreach (KeyValuePair<uint, HGOCGFLJGEH> item18 in GGGHOKDEJJO)
					{
						uint mDCJADGDMAD = item18.Value.MDCJADGDMAD;
						if (mDCJADGDMAD != 0 && !GGGHOKDEJJO.ContainsKey(mDCJADGDMAD))
						{
							list3.Add(item18.Key);
							flag = true;
						}
					}
					foreach (uint item19 in list3)
					{
						GGGHOKDEJJO.Remove(item19);
					}
				}
				while (flag);
				CS_0024_003C_003E8__locals61.cmdData.BCFMPEICJPF = new DJPPPCCPCFN();
				CS_0024_003C_003E8__locals61.cmdData.BCFMPEICJPF.FHIJJKLFAHG = GABEAFDKDCP;
				CS_0024_003C_003E8__locals61.cmdData.BCFMPEICJPF.CHBIKBFNFHL.Clear();
				foreach (KeyValuePair<uint, HGOCGFLJGEH> item20 in GGGHOKDEJJO)
				{
					CS_0024_003C_003E8__locals61.cmdData.BCFMPEICJPF.CHBIKBFNFHL.Add(item20.Key, JDMKLIPEKKE.FBNEDHCJPGN(item20.Value));
				}
			}
			Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(CS_0024_003C_003E8__locals61.cmdData, (int r) =>
			{
				if (r.PDGJBGCPCDD())
				{
					Singleton<ELCLECKEIGP>.Instance.OFNCMHFOJHJ = CS_0024_003C_003E8__locals61.targetScheme.Clone();
					Singleton<ELCLECKEIGP>.Instance.GMFFMHPIGJH = CS_0024_003C_003E8__locals61.targetScheme.Clone();
					RepeatedField<NKONNFBHNPD> pCPOGGFAINE = Singleton<JAFOLEPKFME>.Instance.PCPOGGFAINE;
					RepeatedField<NKONNFBHNPD> repeatedField = new RepeatedField<NKONNFBHNPD>();
					FFOKLPLMDBJ fFOKLPLMDBJ3 = new FFOKLPLMDBJ();
					foreach (NKONNFBHNPD item21 in pCPOGGFAINE)
					{
						fFOKLPLMDBJ3.KADCAENJOCG(item21);
						if (fFOKLPLMDBJ3.IDCDOBMGOKG != CS_0024_003C_003E8__locals61._003C_003E4__this.FGGOFDJBDKM)
						{
							repeatedField.Add(item21);
						}
					}
					foreach (FFOKLPLMDBJ item22 in CS_0024_003C_003E8__locals61._003C_003E4__this.LBBCJLGNJKI)
					{
						repeatedField.Add(item22.FPLPCCIOLMC());
					}
					Singleton<JAFOLEPKFME>.Instance.OPLJIBBDCDE = CS_0024_003C_003E8__locals61.targetWallPaper;
					Singleton<JAFOLEPKFME>.Instance.MFBBLNDDNGC = CS_0024_003C_003E8__locals61.targetCompartd;
					Singleton<JAFOLEPKFME>.Instance.KJPKHLONHNO(CS_0024_003C_003E8__locals61.targetExhibition, CS_0024_003C_003E8__locals61.targetHandMade);
					Singleton<JAFOLEPKFME>.Instance.NFIOCHNAAKK(repeatedField);
					foreach (KeyValuePair<uint, List<uint>> item23 in CS_0024_003C_003E8__locals61._003C_003E4__this.LOFPEPGMJJM)
					{
						Singleton<JOLLHDEEDJL>.Instance.FMLODFDLIAK.set_Item(item23.Key, new HashSet<uint>());
						Singleton<JOLLHDEEDJL>.Instance.FMLODFDLIAK.get_Item(item23.Key).AddRange(item23.Value);
					}
					if (CS_0024_003C_003E8__locals61._003C_003E4__this.FGGOFDJBDKM == 104 && CS_0024_003C_003E8__locals61._003C_003E4__this.DLENGHKMLKF != 0 && Singleton<ELCLECKEIGP>.Instance.OENIPGMBOKB.ContainsKey(CS_0024_003C_003E8__locals61._003C_003E4__this.DLENGHKMLKF))
					{
						EKLADIPPMBF.GHFDBJAHACI.NNMAKNHDBOA nNMAKNHDBOA = Singleton<ELCLECKEIGP>.Instance.OENIPGMBOKB.get_Item(CS_0024_003C_003E8__locals61._003C_003E4__this.DLENGHKMLKF);
						Singleton<JAFOLEPKFME>.Instance.CHBFJPDILDL(nNMAKNHDBOA.GOCKJDCIHMA, nNMAKNHDBOA.LOIGJGJHIAN);
					}
					Singleton<EFGLCGLPMEC>.Instance.IDMEMHJDJGG(CS_0024_003C_003E8__locals61._003C_003E4__this.FGGOFDJBDKM, CS_0024_003C_003E8__locals61.cmdData.KPFAMBCDHCI);
					Singleton<ELCLECKEIGP>.Instance.PPHPHMENGEJ(CS_0024_003C_003E8__locals61._003C_003E4__this.FGGOFDJBDKM, CS_0024_003C_003E8__locals61.cmdData.BCFMPEICJPF);
					Singleton<ELCLECKEIGP>.Instance.JOIKCEJELBK(MFGHGCDIPCM: false);
					Singleton<EFGLCGLPMEC>.Instance.GILEHBMCMHA();
					if (CS_0024_003C_003E8__locals61.cmdData.BCFMPEICJPF != null)
					{
						MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CustomEditMgr.GJHMNCBLMLO(CS_0024_003C_003E8__locals61._003C_003E4__this.FGGOFDJBDKM, PKFIGKGMJCJ: false);
					}
					MonoSingleton<LobbyHelper>.IMEHFOJFKKB.RoomMgr.FDFGGHPEJGN(CS_0024_003C_003E8__locals61._003C_003E4__this.FGGOFDJBDKM);
					uint num7 = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.EEIEEAHLPLH;
					if (num7 != 0 && num7 != CS_0024_003C_003E8__locals61._003C_003E4__this.FGGOFDJBDKM)
					{
						MonoSingleton<LobbyHelper>.IMEHFOJFKKB.RoomMgr.FDFGGHPEJGN(num7);
					}
					Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.OnSchemeBackUpApply, null, null);
				}
			});
		}

		public bool MPPNJKCPIFG(string JJHIEGJDPCP)
		{
			return LLNFGHDDKGK("LSR:" + JJHIEGJDPCP);
		}

		public bool LLNFGHDDKGK(string JJHIEGJDPCP)
		{
			LoggerHelper.Info("解析前" + JJHIEGJDPCP);
			if (string.IsNullOrEmpty(JJHIEGJDPCP))
			{
				return false;
			}
			if (!JJHIEGJDPCP.StartsWith("LSR:"))
			{
				return false;
			}
			string text = JJHIEGJDPCP.Substring("LSR:".Length, JJHIEGJDPCP.Length - "LSR:".Length);
			if (string.IsNullOrEmpty(text))
			{
				return false;
			}
			NIJCKENBIHJ();
			CKEOLNKEMKO = text;
			if (!DAHIJOLJPNM(text, out var JPFCMHEDDEJ))
			{
				return false;
			}
			try
			{
				switch (LLCFEKFBDPD(JPFCMHEDDEJ.get_Item(0)))
				{
				case 1u:
					EPIGPKCGFIO(JPFCMHEDDEJ);
					break;
				case 2u:
					DCBJFEEGJPA(JPFCMHEDDEJ);
					break;
				case 3u:
					GHDDOMJMPEG(JPFCMHEDDEJ);
					break;
				default:
					throw new Exception($"Unhandled version: {JPFCMHEDDEJ.get_Item(0)}");
				}
			}
			catch (Exception ex)
			{
				LoggerHelper.Error("解析失败:" + ex.ToString());
				return false;
			}
			return true;
		}

		private static bool NKNOLMELOGF(uint HDJGMLMGAGK, Dictionary<uint, int> JHJCGKOGPFD)
		{
			if (HDJGMLMGAGK == 0)
			{
				return true;
			}
			IHLIMPKMAMA dataById = LKPKEOCIFAI.JHDPPJJBEMI.GetDataById(HDJGMLMGAGK);
			if (dataById == null)
			{
				return true;
			}
			if (CKGOHEAIACG.FFFFOCIJAFN(dataById.PAPJDGEPNMB))
			{
				if (dataById.PAPJDGEPNMB == 2 && dataById.IGODHGLMPKI <= 1)
				{
					return true;
				}
				JHJCGKOGPFD.set_Item(HDJGMLMGAGK, (JHJCGKOGPFD.TryGetValue(HDJGMLMGAGK, out var value) ? value : 0) + 1);
				return true;
			}
			if (dataById.IGODHGLMPKI == 0)
			{
				return true;
			}
			return CKGOHEAIACG.GJLCODJPKPJ(dataById.PAPJDGEPNMB, dataById.IGODHGLMPKI, dataById.GBPGEPLGCIK);
		}

		public void FLCNDPNJILN()
		{
			List<uint> list = new List<uint>();
			List<byte> list2 = Encoding.UTF8.GetBytes(LOFOELMBDBM).ToList();
			List<uint> list3 = new List<uint>();
			int count = list2.Count;
			while (list2.Count % 4 > 0)
			{
				list2.Add(0);
			}
			for (int i = 0; i < list2.Count / 4; i++)
			{
				list3.Add(BitConverter.ToUInt32(list2.ToArray(), i * 4));
			}
			list.Add(BDCLHGDEJPE(3u));
			list.Add(FGGOFDJBDKM);
			list.Add((uint)count);
			list.AddRange(list3);
			list.Add((uint)OJBGBCFGBAJ.Count);
			foreach (KeyValuePair<uint, uint> item in OJBGBCFGBAJ)
			{
				list.Add(item.Key);
				list.Add(item.Value);
			}
			list.Add(OHALKMECEIG);
			list.Add(EFKPCFMGLBF);
			list.Add((uint)IMHANJHHIII.Count);
			list.AddRange(IMHANJHHIII);
			list.Add((uint)MHLHGOEICBH.Count);
			list.AddRange(MHLHGOEICBH);
			list.Add((uint)LBBCJLGNJKI.Count);
			foreach (FFOKLPLMDBJ item2 in LBBCJLGNJKI)
			{
				list.Add(item2.EJNJEKKMDMC.BMPKMJAHGJB);
				list.Add(item2.HFECNFHCGGM);
			}
			list.Add((uint)LOFPEPGMJJM.Count);
			foreach (KeyValuePair<uint, List<uint>> item3 in LOFPEPGMJJM)
			{
				list.Add(item3.Key);
				list.Add((uint)item3.Value.Count);
				list.AddRange(item3.Value);
			}
			list.Add((uint)KMFOCDIFOHK.Count);
			foreach (KeyValuePair<uint, BMCDGBPFMNH> item4 in KMFOCDIFOHK)
			{
				list.Add(item4.Key);
				list.Add(item4.Value.BKGGEFEJHCM);
				list.Add((uint)item4.Value.KCAMJGOCJMB.Count);
				list.AddRange(item4.Value.KCAMJGOCJMB);
				list.Add((uint)item4.Value.JHPOKIEFDAF.Count);
				list.AddRange(item4.Value.JHPOKIEFDAF.Values);
			}
			list.Add(GABEAFDKDCP);
			list.Add((uint)GGGHOKDEJJO.Count);
			foreach (KeyValuePair<uint, HGOCGFLJGEH> item5 in GGGHOKDEJJO)
			{
				list.Add(item5.Key);
				HGOCGFLJGEH value = item5.Value;
				list.Add(value.FGGOFDJBDKM);
				list.Add(value.FGCKOBMEKBH);
				list.Add(value.FCPGFIFHLFO);
				list.Add(value.DIFPDBHBDAA);
				list.Add(value.ALOAMFEFOGN);
				list.Add(value.ANMNDKFBGLL);
				list.Add((uint)value.CKCAOMJBIKB.x);
				list.Add((uint)value.CKCAOMJBIKB.y);
				list.Add((uint)(value.IIDLNHFNHMB * 100000f));
				list.Add((uint)value.GPMJNEKMNGG);
				list.Add(value.MDCJADGDMAD);
				list.Add((uint)value.HGBPLFLCJFI.Count);
				list.AddRange(value.HGBPLFLCJFI);
				list.Add(value.NOBEINPNNLE);
				list.Add(value.DMNBBFLEDNA);
				list.Add(value.IOFIAEPHKGL);
			}
			list.Add((uint)EBFPFMFPMDH.Count);
			foreach (KeyValuePair<uint, EFGLCGLPMEC.FFHPMIIIBDM> item6 in EBFPFMFPMDH)
			{
				list.Add(item6.Key);
				list.Add(item6.Value.LDMADIIBOKI);
				list.Add((uint)item6.Value.FJCKKPPFOEF.Count);
				foreach (KeyValuePair<uint, ulong> item7 in item6.Value.FJCKKPPFOEF)
				{
					list.Add(item7.Key);
					list.Add((uint)(item7.Value >> 32));
					list.Add((uint)item7.Value);
				}
				list.Add((uint)item6.Value.DFDEDHOOLKL.Count);
				foreach (KeyValuePair<uint, ulong> item8 in item6.Value.DFDEDHOOLKL)
				{
					list.Add(item8.Key);
					list.Add((uint)(item8.Value >> 32));
					list.Add((uint)item8.Value);
				}
			}
			string iMBDBDFDNLH = JFPJMANMMCD(list);
			CKEOLNKEMKO = iMBDBDFDNLH;
		}

		private void EPIGPKCGFIO(List<uint> DMLAAAJAFLL)
		{
			int num = 1;
			List<uint> list = new List<uint>();
			FGGOFDJBDKM = DMLAAAJAFLL.get_Item(num++);
			uint num2 = DMLAAAJAFLL.get_Item(num++);
			uint num3 = num2;
			for (int i = 0; i < (num3 + 3) / 4; i++)
			{
				list.Add(DMLAAAJAFLL.get_Item(num++));
			}
			List<byte> list2 = new List<byte>();
			List<byte> list3 = new List<byte>();
			for (int j = 0; j < list.Count; j++)
			{
				list2.AddRange(BitConverter.GetBytes(list.get_Item(j)));
			}
			for (int k = 0; k < num3; k++)
			{
				list3.Add(list2.get_Item(k));
			}
			if (list3.Count > 0)
			{
				LOFOELMBDBM = Encoding.UTF8.GetString(list3.ToArray());
			}
			num2 = DMLAAAJAFLL.get_Item(num++);
			for (int l = 0; l < num2; l++)
			{
				OJBGBCFGBAJ.set_Item(DMLAAAJAFLL.get_Item(num++), DMLAAAJAFLL.get_Item(num++));
			}
			OHALKMECEIG = DMLAAAJAFLL.get_Item(num++);
			EFKPCFMGLBF = DMLAAAJAFLL.get_Item(num++);
			num2 = DMLAAAJAFLL.get_Item(num++);
			for (int m = 0; m < num2; m++)
			{
				IMHANJHHIII.Add(DMLAAAJAFLL.get_Item(num++));
			}
			num2 = DMLAAAJAFLL.get_Item(num++);
			for (int n = 0; n < num2; n++)
			{
				MHLHGOEICBH.Add(DMLAAAJAFLL.get_Item(num++));
			}
			num2 = DMLAAAJAFLL.get_Item(num++);
			for (int num4 = 0; num4 < num2; num4++)
			{
				uint key = DMLAAAJAFLL.get_Item(num++);
				uint num5 = DMLAAAJAFLL.get_Item(num++);
				LOFPEPGMJJM.Add(key, new List<uint>());
				for (int num6 = 0; num6 < num5; num6++)
				{
					LOFPEPGMJJM.get_Item(key).Add(DMLAAAJAFLL.get_Item(num++));
				}
			}
			num2 = DMLAAAJAFLL.get_Item(num++);
			for (int num7 = 0; num7 < num2; num7++)
			{
				uint key2 = DMLAAAJAFLL.get_Item(num++);
				KMFOCDIFOHK.Add(key2, new BMCDGBPFMNH());
				KMFOCDIFOHK.get_Item(key2).BKGGEFEJHCM = DMLAAAJAFLL.get_Item(num++);
				uint num8 = DMLAAAJAFLL.get_Item(num++);
				for (int num9 = 0; num9 < num8; num9++)
				{
					KMFOCDIFOHK.get_Item(key2).KCAMJGOCJMB.Add(DMLAAAJAFLL.get_Item(num++));
				}
			}
			GABEAFDKDCP = DMLAAAJAFLL.get_Item(num++);
			num2 = DMLAAAJAFLL.get_Item(num++);
			for (int num10 = 0; num10 < num2; num10++)
			{
				HGOCGFLJGEH hGOCGFLJGEH = new HGOCGFLJGEH();
				GGGHOKDEJJO.set_Item(DMLAAAJAFLL.get_Item(num++), hGOCGFLJGEH);
				hGOCGFLJGEH.FGGOFDJBDKM = DMLAAAJAFLL.get_Item(num++);
				hGOCGFLJGEH.FGCKOBMEKBH = DMLAAAJAFLL.get_Item(num++);
				hGOCGFLJGEH.FCPGFIFHLFO = DMLAAAJAFLL.get_Item(num++);
				hGOCGFLJGEH.DIFPDBHBDAA = DMLAAAJAFLL.get_Item(num++);
				hGOCGFLJGEH.ALOAMFEFOGN = DMLAAAJAFLL.get_Item(num++);
				hGOCGFLJGEH.ANMNDKFBGLL = DMLAAAJAFLL.get_Item(num++);
				hGOCGFLJGEH.CKCAOMJBIKB = new Vector2Int((int)DMLAAAJAFLL.get_Item(num++), (int)DMLAAAJAFLL.get_Item(num++));
				hGOCGFLJGEH.IIDLNHFNHMB = (float)DMLAAAJAFLL.get_Item(num++) / 100000f;
				hGOCGFLJGEH.GPMJNEKMNGG = (int)DMLAAAJAFLL.get_Item(num++);
				hGOCGFLJGEH.MDCJADGDMAD = DMLAAAJAFLL.get_Item(num++);
				uint num11 = DMLAAAJAFLL.get_Item(num++);
				for (int num12 = 0; num12 < num11; num12++)
				{
					hGOCGFLJGEH.HGBPLFLCJFI.Add(DMLAAAJAFLL.get_Item(num++));
				}
			}
		}

		public void NIJCKENBIHJ()
		{
			LOFOELMBDBM = "";
			FGGOFDJBDKM = 0u;
			DLENGHKMLKF = 0u;
			OJBGBCFGBAJ.Clear();
			IMHANJHHIII.Clear();
			MHLHGOEICBH.Clear();
			LBBCJLGNJKI.Clear();
			LOFPEPGMJJM.Clear();
			KMFOCDIFOHK.Clear();
			EBFPFMFPMDH.Clear();
			OHALKMECEIG = 0u;
			EFKPCFMGLBF = 0u;
			GABEAFDKDCP = 0u;
			GGGHOKDEJJO.Clear();
		}

		public bool FHJNEHOIMHD()
		{
			if (!MJPNOMMPJNF())
			{
				return false;
			}
			if (FGGOFDJBDKM == 104 && DLENGHKMLKF != 0 && Singleton<ELCLECKEIGP>.Instance.OENIPGMBOKB.ContainsKey(DLENGHKMLKF) && (Singleton<ELCLECKEIGP>.Instance.OENIPGMBOKB.get_Item(DLENGHKMLKF).GOCKJDCIHMA.Count > 0 || Singleton<ELCLECKEIGP>.Instance.OENIPGMBOKB.get_Item(DLENGHKMLKF).LOIGJGJHIAN.Count > 0))
			{
				return false;
			}
			return true;
		}

		private void GHDDOMJMPEG(List<uint> DMLAAAJAFLL)
		{
			int num = 1;
			List<uint> list = new List<uint>();
			FGGOFDJBDKM = DMLAAAJAFLL.get_Item(num++);
			uint num2 = DMLAAAJAFLL.get_Item(num++);
			uint num3 = num2;
			for (int i = 0; i < (num3 + 3) / 4; i++)
			{
				list.Add(DMLAAAJAFLL.get_Item(num++));
			}
			List<byte> list2 = new List<byte>();
			List<byte> list3 = new List<byte>();
			for (int j = 0; j < list.Count; j++)
			{
				list2.AddRange(BitConverter.GetBytes(list.get_Item(j)));
			}
			for (int k = 0; k < num3; k++)
			{
				list3.Add(list2.get_Item(k));
			}
			if (list3.Count > 0)
			{
				LOFOELMBDBM = Encoding.UTF8.GetString(list3.ToArray());
			}
			num2 = DMLAAAJAFLL.get_Item(num++);
			for (int l = 0; l < num2; l++)
			{
				OJBGBCFGBAJ.set_Item(DMLAAAJAFLL.get_Item(num++), DMLAAAJAFLL.get_Item(num++));
			}
			OHALKMECEIG = DMLAAAJAFLL.get_Item(num++);
			EFKPCFMGLBF = DMLAAAJAFLL.get_Item(num++);
			num2 = DMLAAAJAFLL.get_Item(num++);
			for (int m = 0; m < num2; m++)
			{
				IMHANJHHIII.Add(DMLAAAJAFLL.get_Item(num++));
			}
			num2 = DMLAAAJAFLL.get_Item(num++);
			for (int n = 0; n < num2; n++)
			{
				MHLHGOEICBH.Add(DMLAAAJAFLL.get_Item(num++));
			}
			num2 = DMLAAAJAFLL.get_Item(num++);
			for (int num4 = 0; num4 < num2; num4++)
			{
				uint iMBDBDFDNLH = DMLAAAJAFLL.get_Item(num++);
				uint hFECNFHCGGM = DMLAAAJAFLL.get_Item(num++);
				NKONNFBHNPD mKCJOCBBDMM = new NKONNFBHNPD
				{
					BMPKMJAHGJB = iMBDBDFDNLH,
					ACIBPBNJPFD = 0u
				};
				FFOKLPLMDBJ fFOKLPLMDBJ = new FFOKLPLMDBJ();
				fFOKLPLMDBJ.KADCAENJOCG(mKCJOCBBDMM);
				fFOKLPLMDBJ.HFECNFHCGGM = hFECNFHCGGM;
				LBBCJLGNJKI.Add(fFOKLPLMDBJ);
			}
			num2 = DMLAAAJAFLL.get_Item(num++);
			for (int num5 = 0; num5 < num2; num5++)
			{
				uint key = DMLAAAJAFLL.get_Item(num++);
				uint num6 = DMLAAAJAFLL.get_Item(num++);
				LOFPEPGMJJM.Add(key, new List<uint>());
				for (int num7 = 0; num7 < num6; num7++)
				{
					LOFPEPGMJJM.get_Item(key).Add(DMLAAAJAFLL.get_Item(num++));
				}
			}
			num2 = DMLAAAJAFLL.get_Item(num++);
			for (int num8 = 0; num8 < num2; num8++)
			{
				uint key2 = DMLAAAJAFLL.get_Item(num++);
				KMFOCDIFOHK.Add(key2, new BMCDGBPFMNH());
				KMFOCDIFOHK.get_Item(key2).BKGGEFEJHCM = DMLAAAJAFLL.get_Item(num++);
				uint num9 = DMLAAAJAFLL.get_Item(num++);
				for (int num10 = 0; num10 < num9; num10++)
				{
					KMFOCDIFOHK.get_Item(key2).KCAMJGOCJMB.Add(DMLAAAJAFLL.get_Item(num++));
				}
				uint num11 = DMLAAAJAFLL.get_Item(num++);
				for (int num12 = 0; num12 < num11; num12++)
				{
					uint value = DMLAAAJAFLL.get_Item(num++);
					KMFOCDIFOHK.get_Item(key2).JHPOKIEFDAF.Add((uint)num12, value);
				}
			}
			GABEAFDKDCP = DMLAAAJAFLL.get_Item(num++);
			num2 = DMLAAAJAFLL.get_Item(num++);
			for (int num13 = 0; num13 < num2; num13++)
			{
				HGOCGFLJGEH hGOCGFLJGEH = new HGOCGFLJGEH();
				GGGHOKDEJJO.set_Item(DMLAAAJAFLL.get_Item(num++), hGOCGFLJGEH);
				hGOCGFLJGEH.FGGOFDJBDKM = DMLAAAJAFLL.get_Item(num++);
				hGOCGFLJGEH.FGCKOBMEKBH = DMLAAAJAFLL.get_Item(num++);
				hGOCGFLJGEH.FCPGFIFHLFO = DMLAAAJAFLL.get_Item(num++);
				hGOCGFLJGEH.DIFPDBHBDAA = DMLAAAJAFLL.get_Item(num++);
				hGOCGFLJGEH.ALOAMFEFOGN = DMLAAAJAFLL.get_Item(num++);
				hGOCGFLJGEH.ANMNDKFBGLL = DMLAAAJAFLL.get_Item(num++);
				hGOCGFLJGEH.CKCAOMJBIKB = new Vector2Int((int)DMLAAAJAFLL.get_Item(num++), (int)DMLAAAJAFLL.get_Item(num++));
				hGOCGFLJGEH.IIDLNHFNHMB = (float)DMLAAAJAFLL.get_Item(num++) / 100000f;
				hGOCGFLJGEH.GPMJNEKMNGG = (int)DMLAAAJAFLL.get_Item(num++);
				hGOCGFLJGEH.MDCJADGDMAD = DMLAAAJAFLL.get_Item(num++);
				uint num14 = DMLAAAJAFLL.get_Item(num++);
				for (int num15 = 0; num15 < num14; num15++)
				{
					hGOCGFLJGEH.HGBPLFLCJFI.Add(DMLAAAJAFLL.get_Item(num++));
				}
				hGOCGFLJGEH.NOBEINPNNLE = DMLAAAJAFLL.get_Item(num++);
				hGOCGFLJGEH.DMNBBFLEDNA = DMLAAAJAFLL.get_Item(num++);
				hGOCGFLJGEH.IOFIAEPHKGL = DMLAAAJAFLL.get_Item(num++);
			}
			num2 = DMLAAAJAFLL.get_Item(num++);
			for (int num16 = 0; num16 < num2; num16++)
			{
				uint key3 = DMLAAAJAFLL.get_Item(num++);
				EFGLCGLPMEC.FFHPMIIIBDM fFHPMIIIBDM = new EFGLCGLPMEC.FFHPMIIIBDM();
				fFHPMIIIBDM.LDMADIIBOKI = DMLAAAJAFLL.get_Item(num++);
				uint num17 = DMLAAAJAFLL.get_Item(num++);
				for (int num18 = 0; num18 < num17; num18++)
				{
					uint key4 = DMLAAAJAFLL.get_Item(num++);
					ulong value2 = ((ulong)DMLAAAJAFLL.get_Item(num++) << 32) | DMLAAAJAFLL.get_Item(num++);
					fFHPMIIIBDM.FJCKKPPFOEF.Add(key4, value2);
				}
				num17 = DMLAAAJAFLL.get_Item(num++);
				for (int num19 = 0; num19 < num17; num19++)
				{
					uint key5 = DMLAAAJAFLL.get_Item(num++);
					ulong value3 = ((ulong)DMLAAAJAFLL.get_Item(num++) << 32) | DMLAAAJAFLL.get_Item(num++);
					fFHPMIIIBDM.DFDEDHOOLKL.Add(key5, value3);
				}
				EBFPFMFPMDH.Add(key3, fFHPMIIIBDM);
			}
		}

		public bool EIBIOJAAFHI()
		{
			foreach (KeyValuePair<uint, uint> item in OJBGBCFGBAJ)
			{
				uint key = item.Key;
				if (!Singleton<KCCEOAPFOEH>.Instance.ILKCDDJHNFD(key))
				{
					LEHLFIHMDPK dataById = LKPKEOCIFAI.AKFPNKIJMND.GetDataById(key);
					if (dataById == null || dataById.ICHENGEAMGJ == 0 || dataById.CICBJAGANKJ == 0 || Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(dataById.CICBJAGANKJ, 0L) <= 0)
					{
						return false;
					}
				}
				bool flag = false;
				uint value = item.Value;
				if (value == 0)
				{
					flag = true;
				}
				else
				{
					CONDFODNIPL dataById2 = LKPKEOCIFAI.HENHKMNDKJH.GetDataById(value);
					if (dataById2 == null || dataById2.HFECNFHCGGM != 0)
					{
						flag = Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(dataById2.HFECNFHCGGM, 0L) > 0;
						LoggerHelper.Info($"家具皮肤{value}对应道具{dataById2.HFECNFHCGGM}拥有状态{flag}");
					}
					else
					{
						IHDMGCPOKLN dataById3 = LKPKEOCIFAI.IGOLFCOGOJG.GetDataById(dataById2?.EBGDFPKGDBA ?? 0);
						if (dataById3 == null)
						{
							continue;
						}
						flag = Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(dataById3.HFECNFHCGGM, 0L) > 0;
						LoggerHelper.Info($"家具皮肤组{dataById2.EBGDFPKGDBA}对应道具{dataById3.HFECNFHCGGM}拥有状态{flag}");
					}
				}
				if (!flag)
				{
					return false;
				}
			}
			if (!KJCNAGHJJCO(LOFPEPGMJJM.Keys.ToList()))
			{
				foreach (KeyValuePair<uint, List<uint>> item2 in LOFPEPGMJJM)
				{
					if (item2.Value.Count > 0)
					{
						return false;
					}
				}
			}
			foreach (KeyValuePair<uint, List<uint>> item3 in LOFPEPGMJJM)
			{
				foreach (uint item4 in item3.Value)
				{
					if (!Singleton<JOLLHDEEDJL>.Instance.HOGPHLBEOEC(item4))
					{
						return false;
					}
				}
			}
			if (!Singleton<KCCEOAPFOEH>.Instance.ILKCDDJHNFD(10211u) && MHLHGOEICBH.Count > 0)
			{
				return false;
			}
			if (IMHANJHHIII.Count > 0 && !Singleton<KCCEOAPFOEH>.Instance.AOEHMNIPLBF(FGGOFDJBDKM))
			{
				return false;
			}
			Dictionary<uint, int> dictionary = new Dictionary<uint, int>();
			if (OHALKMECEIG != 0 && !Singleton<BJMKLHLNMJL>.Instance.PKDFMFKJBBC(133u, OHALKMECEIG))
			{
				return false;
			}
			Dictionary<uint, int> dictionary2 = new Dictionary<uint, int>();
			foreach (KeyValuePair<uint, BMCDGBPFMNH> item5 in KMFOCDIFOHK)
			{
				List<uint> list = new List<uint>();
				list.AddRange(item5.Value.KCAMJGOCJMB);
				list.AddRange(item5.Value.JHPOKIEFDAF.Values);
				foreach (uint item6 in list)
				{
					if (!NKNOLMELOGF(CKGOHEAIACG.POALKEHOKEK(item6), dictionary2))
					{
						return false;
					}
				}
			}
			foreach (KeyValuePair<uint, EFGLCGLPMEC.FFHPMIIIBDM> item7 in EBFPFMFPMDH)
			{
				if (item7.Value == null)
				{
					continue;
				}
				foreach (uint key2 in item7.Value.FJCKKPPFOEF.Keys)
				{
					EFGLCGLPMEC.IMLCHAKHGFO(key2, out var _, out var DIFPDBHBDAA);
					if (!NKNOLMELOGF(DIFPDBHBDAA, dictionary2))
					{
						return false;
					}
				}
				foreach (uint key3 in item7.Value.DFDEDHOOLKL.Keys)
				{
					if (!NKNOLMELOGF(Singleton<EFGLCGLPMEC>.Instance.ECNAEJFBLOH(key3)?.GCOIMLPPGIH ?? 0, dictionary2))
					{
						return false;
					}
				}
			}
			foreach (HGOCGFLJGEH value3 in GGGHOKDEJJO.Values)
			{
				if (value3.IOFIAEPHKGL != 0 && !NKNOLMELOGF(value3.NOBEINPNNLE, dictionary2))
				{
					return false;
				}
			}
			foreach (KeyValuePair<uint, int> item8 in dictionary2)
			{
				if (Singleton<ELCLECKEIGP>.Instance.DFCFBLLHIKL(item8.Key, FGGOFDJBDKM) < item8.Value)
				{
					return false;
				}
			}
			GPDKGJNAOKO gPDKGJNAOKO = new GPDKGJNAOKO();
			foreach (uint item9 in Singleton<JAFOLEPKFME>.Instance.HGCPNCBCDID)
			{
				if (FGGOFDJBDKM == 102)
				{
					continue;
				}
				gPDKGJNAOKO.KADCAENJOCG(item9);
				uint mMABGJHKGAM = gPDKGJNAOKO.MMABGJHKGAM;
				if (Singleton<ELCLECKEIGP>.Instance.JANFHEFGGPD(mMABGJHKGAM))
				{
					uint kOKKEMABOMA = CHHIPDJJENF(mMABGJHKGAM);
					if (!dictionary.ContainsKey(mMABGJHKGAM))
					{
						dictionary.set_Item(mMABGJHKGAM, Singleton<EEDEOLNDCFF>.Instance.LGGMKEAIIDB(kOKKEMABOMA, MDNIILLFDAD: false, 0L));
					}
					dictionary.get_Item(mMABGJHKGAM)--;
				}
			}
			JNJGMKLLICE jNJGMKLLICE = new JNJGMKLLICE();
			foreach (uint item10 in Singleton<JAFOLEPKFME>.Instance.AHECBGOILFI)
			{
				jNJGMKLLICE.KADCAENJOCG(item10);
				if (FGGOFDJBDKM == jNJGMKLLICE.IDCDOBMGOKG)
				{
					continue;
				}
				uint hFECNFHCGGM = jNJGMKLLICE.HFECNFHCGGM;
				if (Singleton<ELCLECKEIGP>.Instance.JANFHEFGGPD(hFECNFHCGGM))
				{
					uint kOKKEMABOMA2 = CHHIPDJJENF(hFECNFHCGGM);
					if (!dictionary.ContainsKey(hFECNFHCGGM))
					{
						dictionary.set_Item(hFECNFHCGGM, Singleton<EEDEOLNDCFF>.Instance.LGGMKEAIIDB(kOKKEMABOMA2, MDNIILLFDAD: false, 0L));
					}
					dictionary.get_Item(hFECNFHCGGM)--;
				}
			}
			FFOKLPLMDBJ fFOKLPLMDBJ = new FFOKLPLMDBJ();
			foreach (NKONNFBHNPD item11 in Singleton<JAFOLEPKFME>.Instance.PCPOGGFAINE)
			{
				fFOKLPLMDBJ.KADCAENJOCG(item11);
				if (FGGOFDJBDKM == fFOKLPLMDBJ.IDCDOBMGOKG)
				{
					continue;
				}
				uint hFECNFHCGGM2 = fFOKLPLMDBJ.HFECNFHCGGM;
				if (Singleton<ELCLECKEIGP>.Instance.JANFHEFGGPD(hFECNFHCGGM2))
				{
					uint kOKKEMABOMA3 = CHHIPDJJENF(hFECNFHCGGM2);
					if (!dictionary.ContainsKey(hFECNFHCGGM2))
					{
						dictionary.set_Item(hFECNFHCGGM2, Singleton<EEDEOLNDCFF>.Instance.LGGMKEAIIDB(kOKKEMABOMA3, MDNIILLFDAD: false, 0L));
					}
					dictionary.get_Item(hFECNFHCGGM2)--;
				}
			}
			Singleton<ELCLECKEIGP>.Instance.GOKDOHAMPCK(dictionary, null, FGGOFDJBDKM);
			foreach (uint item12 in MHLHGOEICBH)
			{
				gPDKGJNAOKO.KADCAENJOCG(item12);
				uint mMABGJHKGAM2 = gPDKGJNAOKO.MMABGJHKGAM;
				if (Singleton<ELCLECKEIGP>.Instance.JANFHEFGGPD(mMABGJHKGAM2))
				{
					if (!dictionary.ContainsKey(mMABGJHKGAM2))
					{
						dictionary.set_Item(mMABGJHKGAM2, Singleton<EEDEOLNDCFF>.Instance.LGGMKEAIIDB(CHHIPDJJENF(mMABGJHKGAM2), MDNIILLFDAD: false, 0L));
					}
					LoggerHelper.Info($"使用{mMABGJHKGAM2}数量{dictionary.get_Item(mMABGJHKGAM2)}判断通过{dictionary.get_Item(mMABGJHKGAM2) > 0}");
					if (dictionary.get_Item(mMABGJHKGAM2) <= 0)
					{
						return false;
					}
					dictionary.get_Item(mMABGJHKGAM2)--;
				}
			}
			foreach (uint item13 in IMHANJHHIII)
			{
				jNJGMKLLICE.KADCAENJOCG(item13);
				uint hFECNFHCGGM3 = jNJGMKLLICE.HFECNFHCGGM;
				if (Singleton<ELCLECKEIGP>.Instance.JANFHEFGGPD(hFECNFHCGGM3))
				{
					uint hGDCIDANMCL = jNJGMKLLICE.HGDCIDANMCL;
					if (!Singleton<KCCEOAPFOEH>.Instance.ILKCDDJHNFD(hGDCIDANMCL))
					{
						return false;
					}
					if (!dictionary.ContainsKey(hFECNFHCGGM3))
					{
						dictionary.set_Item(hFECNFHCGGM3, Singleton<EEDEOLNDCFF>.Instance.LGGMKEAIIDB(CHHIPDJJENF(hFECNFHCGGM3), MDNIILLFDAD: false, 0L));
					}
					LoggerHelper.Info($"使用{hFECNFHCGGM3}数量{dictionary.get_Item(hFECNFHCGGM3)}判断通过{dictionary.get_Item(hFECNFHCGGM3) > 0}");
					if (dictionary.get_Item(hFECNFHCGGM3) <= 0)
					{
						return false;
					}
					dictionary.get_Item(hFECNFHCGGM3)--;
				}
			}
			Dictionary<uint, int> dictionary3 = new Dictionary<uint, int>();
			foreach (HGOCGFLJGEH value4 in GGGHOKDEJJO.Values)
			{
				if (value4.DIFPDBHBDAA != 0)
				{
					continue;
				}
				uint fCPGFIFHLFO = value4.FCPGFIFHLFO;
				if (fCPGFIFHLFO != 0)
				{
					LEHLFIHMDPK dataById4 = LKPKEOCIFAI.AKFPNKIJMND.GetDataById(fCPGFIFHLFO);
					if (dataById4 != null && dataById4.ICHENGEAMGJ != 0 && dataById4.CICBJAGANKJ != 0)
					{
						dictionary3.set_Item(fCPGFIFHLFO, (dictionary3.TryGetValue(fCPGFIFHLFO, out var value2) ? value2 : 0) + 1);
					}
				}
			}
			foreach (KeyValuePair<uint, int> item14 in dictionary3)
			{
				LEHLFIHMDPK dataById5 = LKPKEOCIFAI.AKFPNKIJMND.GetDataById(item14.Key);
				int num = Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(dataById5.CICBJAGANKJ, 0L);
				int num2 = Singleton<ELCLECKEIGP>.Instance.MFIELALHFNE(item14.Key, FGGOFDJBDKM);
				if (num - num2 < item14.Value)
				{
					return false;
				}
			}
			foreach (HGOCGFLJGEH value5 in GGGHOKDEJJO.Values)
			{
				if (value5.DIFPDBHBDAA != 0)
				{
					uint dIFPDBHBDAA = value5.DIFPDBHBDAA;
					uint fCPGFIFHLFO2 = value5.FCPGFIFHLFO;
					if (fCPGFIFHLFO2 != 0)
					{
						LEHLFIHMDPK dataById6 = LKPKEOCIFAI.AKFPNKIJMND.GetDataById(fCPGFIFHLFO2);
						if (dataById6 != null)
						{
							if (dataById6.ICHENGEAMGJ != 0)
							{
								if (dataById6.CICBJAGANKJ != 0 && Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(dataById6.CICBJAGANKJ, 0L) <= 0)
								{
									return false;
								}
							}
							else if (!Singleton<KCCEOAPFOEH>.Instance.ILKCDDJHNFD(fCPGFIFHLFO2))
							{
								return false;
							}
						}
					}
					if (Singleton<ELCLECKEIGP>.Instance.JANFHEFGGPD(dIFPDBHBDAA))
					{
						if (!dictionary.ContainsKey(dIFPDBHBDAA))
						{
							dictionary.set_Item(dIFPDBHBDAA, Singleton<EEDEOLNDCFF>.Instance.LGGMKEAIIDB(CHHIPDJJENF(dIFPDBHBDAA), MDNIILLFDAD: false, 0L));
						}
						if (dictionary.get_Item(dIFPDBHBDAA) <= 0)
						{
							return false;
						}
						dictionary.get_Item(dIFPDBHBDAA)--;
					}
					continue;
				}
				uint fCPGFIFHLFO3 = value5.FCPGFIFHLFO;
				if (fCPGFIFHLFO3 == 0)
				{
					continue;
				}
				LEHLFIHMDPK dataById7 = LKPKEOCIFAI.AKFPNKIJMND.GetDataById(fCPGFIFHLFO3);
				if (dataById7 == null)
				{
					continue;
				}
				if (dataById7.ICHENGEAMGJ == 0 && !Singleton<KCCEOAPFOEH>.Instance.ILKCDDJHNFD(fCPGFIFHLFO3))
				{
					return false;
				}
				uint aNMNDKFBGLL = value5.ANMNDKFBGLL;
				if (aNMNDKFBGLL != 0)
				{
					CONDFODNIPL dataById8 = LKPKEOCIFAI.HENHKMNDKJH.GetDataById(aNMNDKFBGLL);
					if (dataById8 != null && dataById8.HFECNFHCGGM != 0 && Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(dataById8.HFECNFHCGGM, 0L) <= 0)
					{
						return false;
					}
				}
			}
			if (GABEAFDKDCP != 0)
			{
				CICEIHNEBKK dataById9 = LKPKEOCIFAI.KPOFKNJGCFK.GetDataById(GABEAFDKDCP);
				if (dataById9 != null && dataById9.DBBILEEFMPI != 0)
				{
					DOCDMBPHLAF dataById10 = LKPKEOCIFAI.IDMBAGBLMNC.GetDataById(dataById9.DBBILEEFMPI);
					if (dataById10 != null && dataById10.BJHIGAPDGBP.Count > 0)
					{
						Dictionary<uint, int> dictionary4 = new Dictionary<uint, int>();
						foreach (uint item15 in dataById10.BJHIGAPDGBP)
						{
							MFLBMHINIFA dataById11 = LKPKEOCIFAI.MOOIJAEABAI.GetDataById(item15);
							if (dataById11 != null)
							{
								if (!dictionary4.ContainsKey(dataById11.EMFLAKIJLKP))
								{
									dictionary4.set_Item(dataById11.EMFLAKIJLKP, 0);
								}
								dictionary4.get_Item(dataById11.EMFLAKIJLKP)++;
							}
						}
						foreach (KeyValuePair<uint, int> item16 in dictionary4)
						{
							LEHLFIHMDPK dataById12 = LKPKEOCIFAI.AKFPNKIJMND.GetDataById(item16.Key);
							if (dataById12 != null && dataById12.CICBJAGANKJ != 0 && Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(dataById12.CICBJAGANKJ, 0L) < item16.Value)
							{
								return false;
							}
						}
					}
				}
			}
			foreach (HGOCGFLJGEH value6 in GGGHOKDEJJO.Values)
			{
				uint mDCJADGDMAD = value6.MDCJADGDMAD;
				if (mDCJADGDMAD != 0 && !GGGHOKDEJJO.ContainsKey(mDCJADGDMAD))
				{
					return false;
				}
			}
			return true;
		}

		public bool MJPNOMMPJNF()
		{
			if (OJBGBCFGBAJ.Count > 0)
			{
				return false;
			}
			if (IMHANJHHIII.Count > 0)
			{
				return false;
			}
			if (MHLHGOEICBH.Count > 0)
			{
				return false;
			}
			if (LBBCJLGNJKI.Count > 0)
			{
				return false;
			}
			if (LOFPEPGMJJM.Count > 0)
			{
				return false;
			}
			if (OHALKMECEIG == 0)
			{
				return false;
			}
			if (EFKPCFMGLBF == 0)
			{
				return false;
			}
			if (KMFOCDIFOHK.Count > 0)
			{
				return false;
			}
			if (EBFPFMFPMDH.Count > 0)
			{
				return false;
			}
			if (GABEAFDKDCP == 0)
			{
				return false;
			}
			if (GGGHOKDEJJO.Count > 0)
			{
				return false;
			}
			return true;
		}
	}

	public struct OKNKKOCBEBO
	{
		public uint BJHIGAPDGBP;

		public uint IDCDOBMGOKG;
	}

	private enum JIBDEIDBAJK
	{
		NormalCafe = 1,
		SpecialCafe
	}

	public enum BBPACABGNMM
	{
		Empty,
		Punch,
		Bench,
		Treadmill
	}

	public enum KFIEOPFFIDK
	{
		None,
		LockedCuzTime,
		LockedCuzPre,
		Unlocked,
		Completed
	}

	public enum AKDIIHABLOL
	{
		Entry,
		Finish
	}

	public class JHGCJMHIIJA
	{
		public uint EEIHHPDOLBF;

		public bool KMFFNHHPOJK;

		public Dictionary<uint, FMNHLNNEMIO> MIMHFEHMJDI = new Dictionary<uint, FMNHLNNEMIO>();

		public Dictionary<uint, DJHIIOKMHGH> BAMCAIBECLO = new Dictionary<uint, DJHIIOKMHGH>();

		public HashSet<uint> HJKKMFCJNHG = new HashSet<uint>();
	}

	public abstract class NNKFPFMNIHM
	{
		public uint BJHIGAPDGBP;

		public uint FMGBEOFMIDM;

		public bool MOHBOENLPKG;

		public KFIEOPFFIDK BFNMHCFDELN => JFENICNKPPN(this);

		public abstract uint HCNJNDMAELJ();

		public abstract uint EPKDBBCGHFP();

		protected NNKFPFMNIHM()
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

	public class FMNHLNNEMIO : NNKFPFMNIHM
	{
		public MJMMGICIOHO AKFBPHIKGDJ => LKPKEOCIFAI.CKGGLKEHLCH.GetDataById(BJHIGAPDGBP);

		public override uint EPKDBBCGHFP()
		{
			return AKFBPHIKGDJ?.PJGLDKEOBNI ?? 0;
		}

		public unsafe FMNHLNNEMIO()
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = *(sbyte*)(nint)/*Error near IL_0003: Stack underflow*/;
			/*Error near IL_0003: Read out of bounds.*/;
		}

		public override uint HCNJNDMAELJ()
		{
			return AKFBPHIKGDJ?.IFAGECONKEA ?? 0;
		}
	}

	public class DJHIIOKMHGH : NNKFPFMNIHM
	{
		public IPGHLHANMKG AKFBPHIKGDJ => LKPKEOCIFAI.HPFLCALNDPE.GetDataById(BJHIGAPDGBP);

		public unsafe DJHIIOKMHGH()
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = *(sbyte*)(nint)/*Error near IL_0003: Stack underflow*/;
			/*Error near IL_0003: Read out of bounds.*/;
		}

		public override uint EPKDBBCGHFP()
		{
			return AKFBPHIKGDJ?.PJGLDKEOBNI ?? 0;
		}

		public override uint HCNJNDMAELJ()
		{
			return AKFBPHIKGDJ?.MCFNCFFNAAJ ?? 0;
		}
	}

	public class BBKEELCKPBK
	{
		public uint FGGOFDJBDKM;

		public Vector3 DNCMOGJBHBO;

		public Vector3 LGCOLNMHNPH;

		public float NEPKDKIAMII;

		public Vector3 KMAACKLHOIP;

		public Vector3 IEHDPEODBCF;

		public BBKEELCKPBK()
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
	private sealed class JEKKMMKOKFN
	{
		public uint _roomId;

		public Action callBack;

		public JEKKMMKOKFN()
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

		internal void KFGPLFKDCDF(int code)
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.UpdateRoomFurnitureOutfit, _roomId, true);
			callBack?.Invoke();
		}
	}

	[CompilerGenerated]
	private sealed class AAFFPFLAPHI
	{
		public GAFMNKPDBBB storyData;

		public uint storyId;

		public bool isRosterPanel;

		public bool loadModel;

		internal void ALAMPGKGDDI()
		{
			Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.ANKIKPLJDEB(1f);
			Vector3 oPADFCOKLIM = new Vector3((float)storyData.PAPLMJCIAEJ[0], (float)storyData.PAPLMJCIAEJ[1], (float)storyData.PAPLMJCIAEJ[2]);
			Quaternion lLKOLAIIBDB = Quaternion.Euler((float)storyData.KEGHJBDHOCF[0], (float)storyData.KEGHJBDHOCF[1], (float)storyData.KEGHJBDHOCF[2]);
			BIMHIAPDNGO.PHBOCIGOKEC iKBICKDANDO = new BIMHIAPDNGO.PHBOCIGOKEC(oPADFCOKLIM, lLKOLAIIBDB, Vector3.one);
			BIMHIAPDNGO oCOBNKEAJOB = new BIMHIAPDNGO(storyId, iKBICKDANDO)
			{
				FOPAOAMGKIC = (isRosterPanel ? $"RosterGachaAVG_{storyId}" : $"GachaAVG_{storyId}"),
				LOBDJJIGDGJ = false,
				BCOELJGOHMO = true,
				GIBMKMFOBHH = loadModel
			};
			AVG3DMainSystem.IMEHFOJFKKB.PLHHPCEHPML(oCOBNKEAJOB);
			Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.OnNpcDialogInteractGacha, null, null);
		}

		public AAFFPFLAPHI()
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
	private sealed class BGGBFACCJBF
	{
		public ELCLECKEIGP _003C_003E4__this;

		public Action callback;

		public BGGBFACCJBF()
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

		internal void PLGHFJLMKND()
		{
			Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.ENBAFMLACDM(0.3f);
			if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.EEIEEAHLPLH == _003C_003E4__this.FNFCBFNIDGP)
			{
				MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.FJOCHNHAOLH(_003C_003E4__this.DOPDCKHCOBN, _003C_003E4__this.KKPLDDJMHDF);
			}
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.FGGOBLEBCAP(NMBFAHLNFFF: true);
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.EventManager.PABMNOPOPGP = false;
			callback?.Invoke();
			_003C_003E4__this.FNFCBFNIDGP = 0u;
		}
	}

	[CompilerGenerated]
	private sealed class AJIEKHPEIOM
	{
		public uint storeId;

		public AJIEKHPEIOM()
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

		internal bool NMEODGCIAJP(CICEIHNEBKK data)
		{
			return data.NGLFBDAEJCB == storeId;
		}
	}

	[CompilerGenerated]
	private sealed class ODAJJEGCABJ
	{
		public BIMHIAPDNGO avg3DMetaData;

		public ELCLECKEIGP _003C_003E4__this;

		public IOCKFEFDBIH p;

		public Action<IMHOCDOPHBO> _003C_003E9__1;

		public ODAJJEGCABJ()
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

		internal void IBNOHANKHIL(IMHOCDOPHBO s)
		{
			if (!avg3DMetaData.DDBBDMFGOFN && !avg3DMetaData.CEGLHPJPGDC)
			{
				avg3DMetaData.KEJBAKJOBOF();
			}
			AVG3DMainSystem.IMEHFOJFKKB.PLHHPCEHPML(avg3DMetaData, p.OKDCGCHBAKE);
		}

		internal void GNNOGPNFBDP()
		{
			if (BicycleGameManager.CLIDAOGGMDM(out var _, out var CJMOHNKPPKA))
			{
				avg3DMetaData.AHICGOPLHOB = IIHAPHKNLBJ.BlackScreen;
				avg3DMetaData.EGBPHDEFJBI = true;
				avg3DMetaData.LOBDJJIGDGJ = false;
				avg3DMetaData.PBBCJAOBHCJ = false;
				avg3DMetaData.OLBGFPPNGOG.Add(CJMOHNKPPKA - 1);
				avg3DMetaData.GHLKLCGPOGA.set_Item(1, (uint)(CJMOHNKPPKA - 1));
				if (avg3DMetaData.OLBGFPPNGOG.Count == 2 && avg3DMetaData.GHLKLCGPOGA.Count == 3)
				{
					for (int i = 0; i < avg3DMetaData.OLBGFPPNGOG.Count; i++)
					{
						if (i != 1)
						{
							avg3DMetaData.GHLKLCGPOGA.set_Item(i, (uint)avg3DMetaData.OLBGFPPNGOG.get_Item(i));
						}
					}
				}
				if (0 < CJMOHNKPPKA && CJMOHNKPPKA <= _003C_003E4__this.MEPICKKAJCF.Count)
				{
					p.OKDCGCHBAKE = _003C_003E4__this.MEPICKKAJCF.get_Item(CJMOHNKPPKA - 1);
				}
				avg3DMetaData.JAHCDHJCNAE = p.OKDCGCHBAKE;
				Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.ANKIKPLJDEB(1f);
				Singleton<FBMILMFLJFI>.Instance.OFCBFEEBLGJ((IMHOCDOPHBO s) =>
				{
					if (!avg3DMetaData.DDBBDMFGOFN && !avg3DMetaData.CEGLHPJPGDC)
					{
						avg3DMetaData.KEJBAKJOBOF();
					}
					AVG3DMainSystem.IMEHFOJFKKB.PLHHPCEHPML(avg3DMetaData, p.OKDCGCHBAKE);
				});
			}
			else
			{
				LoggerHelper.Info("[AVG3D] SetBicycleGameAvg3DParam not GetLastGameResult.");
				Singleton<MessageSystemEx>.Instance.SendMessage(BCEMBMPDFGJ.OnAvg3DEnd, _003C_003E4__this, new INLAKKOIMAP(null, avg3DMetaData, avg3DMetaData.OLBGFPPNGOG));
			}
		}
	}

	[CompilerGenerated]
	private sealed class BKEPEOFOMLI
	{
		public ELCLECKEIGP _003C_003E4__this;

		public bool avgIsDay;

		public BIMHIAPDNGO tempMetaData;

		public bool delay;

		public Action onBeforeDelay;

		public Action noDelayExecution;

		public Action onCancel;

		internal void BPMBINGOFAD(object _)
		{
			onCancel?.Invoke();
		}

		public BKEPEOFOMLI()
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
	private sealed class AEGBCFICPLN
	{
		public bool needRoomSwitch;

		public uint targetRoom;

		public BKEPEOFOMLI CS_0024_003C_003E8__locals1;

		public AEGBCFICPLN()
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

		internal void DCJJNODIKBJ(Action execution)
		{
			CS_0024_003C_003E8__locals1._003C_003E4__this.FMEKCLFDDMM(CS_0024_003C_003E8__locals1.avgIsDay, CS_0024_003C_003E8__locals1.tempMetaData, execution, needRoomSwitch ? targetRoom : 0u);
		}

		internal void HEDEBFELLAK(object _)
		{
			if (CS_0024_003C_003E8__locals1.delay)
			{
				CS_0024_003C_003E8__locals1.onBeforeDelay?.Invoke();
			}
			else
			{
				CS_0024_003C_003E8__locals1._003C_003E4__this.FMEKCLFDDMM(CS_0024_003C_003E8__locals1.avgIsDay, CS_0024_003C_003E8__locals1.tempMetaData, CS_0024_003C_003E8__locals1.noDelayExecution, needRoomSwitch ? targetRoom : 0u);
			}
		}
	}

	[CompilerGenerated]
	private sealed class ONLNFADICLM
	{
		public ELCLECKEIGP _003C_003E4__this;

		public int schemeId;

		public string key;

		public string name;

		public Action<int> cb;

		public ONLNFADICLM()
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

		internal void JJBNMBFAELF(int no)
		{
			if (_003C_003E4__this.HCLIMEBBCLJ(schemeId) == null)
			{
				_003C_003E4__this.MGGJEEADLFK.Add(schemeId, new NOJDEJBIAGE());
				_003C_003E4__this.MGGJEEADLFK.get_Item(schemeId).DLENGHKMLKF = schemeId;
			}
			_003C_003E4__this.HCLIMEBBCLJ(schemeId).LLNFGHDDKGK(key);
			_003C_003E4__this.HCLIMEBBCLJ(schemeId).MHCBHMHCEJC(name);
			cb?.Invoke(no);
		}
	}

	[CompilerGenerated]
	private sealed class BNAAJJHJICC
	{
		public ELCLECKEIGP _003C_003E4__this;

		public int schemeId;

		public string key;

		public string name;

		public Action<int> cb;

		internal void GNOFEJJIFHF(int no)
		{
			if (_003C_003E4__this.HCLIMEBBCLJ(schemeId) == null)
			{
				_003C_003E4__this.MGGJEEADLFK.Add(schemeId, new NOJDEJBIAGE());
				_003C_003E4__this.MGGJEEADLFK.get_Item(schemeId).DLENGHKMLKF = schemeId;
			}
			_003C_003E4__this.HCLIMEBBCLJ(schemeId).LLNFGHDDKGK(key);
			_003C_003E4__this.HCLIMEBBCLJ(schemeId).MHCBHMHCEJC(name);
			cb?.Invoke(no);
		}

		public BNAAJJHJICC()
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
	private sealed class OMJFGPGDCGH
	{
		public ELCLECKEIGP _003C_003E4__this;

		public int schemeId;

		public NOJDEJBIAGE currScheme;

		public NOJDEJBIAGE scheme;

		public Action cb;

		internal void LILKPKDHMNI(int no)
		{
			if (no == -1000001)
			{
				if (_003C_003E4__this.HCLIMEBBCLJ(schemeId) == null)
				{
					_003C_003E4__this.MGGJEEADLFK.Add(schemeId, new NOJDEJBIAGE());
					_003C_003E4__this.MGGJEEADLFK.get_Item(schemeId).DLENGHKMLKF = schemeId;
				}
				_003C_003E4__this.HCLIMEBBCLJ(schemeId).LLNFGHDDKGK(currScheme.OMLJOLDNBOE);
				_003C_003E4__this.HCLIMEBBCLJ(schemeId).MHCBHMHCEJC(scheme?.LOFOELMBDBM ?? "");
				cb?.Invoke();
			}
		}

		public OMJFGPGDCGH()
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
	private sealed class OLPCOOBJCOH
	{
		public ELCLECKEIGP _003C_003E4__this;

		public uint schemeId;

		public NOJDEJBIAGE scheme;

		public ANPEJKABBJA oldScheme;

		internal void PMOKPBCDHJH(int r)
		{
			if (r.PDGJBGCPCDD())
			{
				oldScheme.PGOHNOALCCO = true;
			}
		}

		internal JNGBJHABHNP JCCEGPIFGEK(uint roomId)
		{
			if (!_003C_003E4__this.MFCHMGHJFGH.ContainsKey(roomId))
			{
				_003C_003E4__this.MFCHMGHJFGH.Add(roomId, new Dictionary<uint, JNGBJHABHNP>());
			}
			Dictionary<uint, JNGBJHABHNP> dictionary = _003C_003E4__this.MFCHMGHJFGH.get_Item(roomId);
			if (!dictionary.ContainsKey(schemeId))
			{
				dictionary.Add(schemeId, new JNGBJHABHNP());
			}
			dictionary.get_Item(schemeId).LOFOELMBDBM = scheme.LOFOELMBDBM;
			dictionary.get_Item(schemeId).DLENGHKMLKF = schemeId;
			dictionary.get_Item(schemeId).FGGOFDJBDKM = roomId;
			return dictionary.get_Item(schemeId);
		}

		public OLPCOOBJCOH()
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
	private sealed class GICJNCOGOAH
	{
		public Action cb;

		public GICJNCOGOAH()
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
	private sealed class GHKDPJDFGMP
	{
		public int count;

		public GICJNCOGOAH CS_0024_003C_003E8__locals1;

		public FPMEMJGMAJF _003C_003E9__0;

		public GHKDPJDFGMP()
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

		internal void JEFBNJLIHCP(int ret)
		{
			count--;
			if (count <= 0)
			{
				CS_0024_003C_003E8__locals1.cb?.Invoke();
			}
		}
	}

	[CompilerGenerated]
	private sealed class HEKLJFNJMCB
	{
		public Dictionary<uint, JNGBJHABHNP> roomSchemes;

		public uint schemeId;

		public JNGBJHABHNP room;

		public Action cb;

		internal void IANMCLLIECE(int no)
		{
			if (no.PDGJBGCPCDD())
			{
				roomSchemes.set_Item(schemeId, room);
			}
			cb?.Invoke();
		}

		public HEKLJFNJMCB()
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
	private sealed class LJNFBGEEPDB
	{
		public ELCLECKEIGP _003C_003E4__this;

		public uint roomId;

		public uint schemeId;

		public JNGBJHABHNP room;

		public Action<JNGBJHABHNP> cb;

		internal void BFMBMFFHIEL(int no)
		{
			if (no.PDGJBGCPCDD())
			{
				_003C_003E4__this.PILJOAKKLPL(roomId).set_Item(schemeId, room);
			}
			cb?.Invoke(room);
		}

		public LJNFBGEEPDB()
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
	private sealed class OEKBAANKOIK
	{
		public ELCLECKEIGP _003C_003E4__this;

		public uint roomId;

		public uint schemeId;

		public JNGBJHABHNP room;

		public Action<JNGBJHABHNP> onSuccess;

		public Action<int> onFail;

		public Action<JNGBJHABHNP> cb;

		internal void EPHGFINEAHI(int code)
		{
			if (code.PDGJBGCPCDD())
			{
				_003C_003E4__this.PILJOAKKLPL(roomId).set_Item(schemeId, room);
				onSuccess?.Invoke(room);
			}
			else
			{
				onFail?.Invoke(code);
			}
			cb?.Invoke(room);
		}

		public OEKBAANKOIK()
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
	private sealed class NPKGEINLPJP
	{
		public uint itemId;

		public NPKGEINLPJP()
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

		internal bool NNCODOMHPKJ(IHLIMPKMAMA magnetConfig)
		{
			return magnetConfig.IGODHGLMPKI == itemId;
		}
	}

	[CompilerGenerated]
	private sealed class NHAKEALKCKH
	{
		public uint stickerId;

		internal bool BCFIEJONJMI(IHLIMPKMAMA magnetConfig)
		{
			if (magnetConfig.PAPJDGEPNMB == 3)
			{
				return magnetConfig.HGPIFEECAEE == stickerId;
			}
			return false;
		}

		public NHAKEALKCKH()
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
	private sealed class CJKBAFNOLPD
	{
		public int version;

		public ELCLECKEIGP _003C_003E4__this;

		public int result;

		public int remaining;

		public FPMEMJGMAJF callback;

		public List<uint> roomIds;

		public CJKBAFNOLPD()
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
	private sealed class GMBKIGOAJGO
	{
		public uint roomId;

		public CJKBAFNOLPD CS_0024_003C_003E8__locals1;

		public GMBKIGOAJGO()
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
	private sealed class OMBMLJACBCK
	{
		public bool completed;

		public GMBKIGOAJGO CS_0024_003C_003E8__locals2;

		internal void BKNPFLGMMHE(int code)
		{
			if (completed)
			{
				return;
			}
			completed = true;
			if (code == -1000001 && CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1.version == CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1._003C_003E4__this.EPMFCJNEFAE)
			{
				CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1._003C_003E4__this.KNLLFDNGACH.Add(CS_0024_003C_003E8__locals2.roomId);
			}
			if (code != -1000001)
			{
				CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1.result = code;
			}
			int num = CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1.remaining - 1;
			CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1.remaining = num;
			if (num == 0)
			{
				if (CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1.version != CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1._003C_003E4__this.EPMFCJNEFAE)
				{
					CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1.callback?.Invoke(-1000002);
					return;
				}
				CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1._003C_003E4__this.OJFPNNPKJFB = CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1.result == -1000001;
				Singleton<EFGLCGLPMEC>.Instance.JNACHECLPAE();
				LoggerHelper.Info($"[CustomizeRoom] Room snapshot requests completed: count={CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1.roomIds.Count}, result={CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1.result}");
				CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1.callback?.Invoke(CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1.result);
			}
		}

		public OMBMLJACBCK()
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
	private sealed class PMMDGFLFJLF
	{
		public int remaining;

		public List<uint> roomIds;

		public FPMEMJGMAJF callback;

		public FPMEMJGMAJF _003C_003E9__0;

		internal void NKNOPJJIHCK(int _)
		{
			remaining--;
			if (remaining <= 0)
			{
				LoggerHelper.Info($"[CustomizeRoom] 已解锁自定义房间数据拉取完成，共 {roomIds.Count} 个");
				callback?.Invoke(-1000001);
			}
		}

		public PMMDGFLFJLF()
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
	private sealed class FEFHBNGENIA
	{
		public bool completed;

		public int version;

		public ELCLECKEIGP _003C_003E4__this;

		public PFIBMMPLHBI cmd;

		public FPMEMJGMAJF callback;

		internal void EBCGFKIAMIH(int errCode)
		{
			if (completed)
			{
				return;
			}
			completed = true;
			if (errCode == -1000001 && version == _003C_003E4__this.ENCOCDFHNGC)
			{
				foreach (uint item in cmd.IBDILGABGHC)
				{
					_003C_003E4__this.DKOEIHFJPBI.Remove(item);
				}
				foreach (uint item2 in cmd.DFKGMFNFIJF)
				{
					_003C_003E4__this.MBFADFONNLK.Remove(item2);
				}
				foreach (uint item3 in cmd.IJCPFOJDDME)
				{
					_003C_003E4__this.GGGAPHONBGD.Remove(item3);
				}
			}
			callback?.Invoke(errCode);
		}

		public FEFHBNGENIA()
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
	private sealed class MIFDLDIOBEJ
	{
		public RepeatedField<uint> gunIds;

		public Func<uint, bool> _003C_003E9__0;

		internal bool GGGJAMAFGAI(uint element)
		{
			return gunIds.Contains(element);
		}

		public MIFDLDIOBEJ()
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
	private sealed class AOIIIFKHGAK
	{
		public AIGIFIDLNLN topType;

		public ELCLECKEIGP _003C_003E4__this;

		internal int GBAKHKHAACI(MFIGHDBBMCJ _)
		{
			return _003C_003E4__this.KAAKILGBKAA(topType);
		}

		public AOIIIFKHGAK()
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
	private sealed class JBHGLGIADJD
	{
		public ELCLECKEIGP _003C_003E4__this;

		public uint avgId;

		public JBHGLGIADJD()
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
	private sealed class FAHNNHIELLL
	{
		public uint configId;

		public JBHGLGIADJD CS_0024_003C_003E8__locals1;

		internal void FPGEIANKNLN(int rtCode)
		{
			if (rtCode.PDGJBGCPCDD())
			{
				CS_0024_003C_003E8__locals1._003C_003E4__this.KFEGGCDOFAP(configId).HJKKMFCJNHG.Add(CS_0024_003C_003E8__locals1.avgId);
			}
		}

		public FAHNNHIELLL()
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
	private sealed class PKGLJCHPEOL
	{
		public MLICAFOJDLO uiLobbyMainPanel;

		public Action callBack;

		public PKGLJCHPEOL()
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
	private sealed class JBDDOEOBDBG
	{
		public int count;

		public POAKFPDCHCF partData;

		public PKGLJCHPEOL CS_0024_003C_003E8__locals1;

		public Action _003C_003E9__1;

		internal void JEIGDHJPOGE()
		{
			count--;
			if (count > 0)
			{
				return;
			}
			CS_0024_003C_003E8__locals1.uiLobbyMainPanel.DLODMMBEMDK(NGADOECMJMP: true);
			CS_0024_003C_003E8__locals1.callBack?.Invoke();
			foreach (uint item in partData.EMFLAKIJLKP)
			{
				Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.UpdateFurniture, null, item);
			}
		}

		public JBDDOEOBDBG()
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
	private sealed class MJNMLAPIIDI
	{
		public List<uint> completedIds;

		public Func<uint, bool> _003C_003E9__2;

		public MJNMLAPIIDI()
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

		internal bool GHLJCFFAMMO(uint _id)
		{
			return completedIds.Contains(_id);
		}
	}

	[CompilerGenerated]
	private sealed class GJCHEAHKGBH
	{
		public uint gunId;

		public uint clothesId;

		public uint costumeParts;

		public FPMEMJGMAJF callback;

		public ELCLECKEIGP _003C_003E4__this;

		public GJCHEAHKGBH()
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

		internal void ELDFFFHMDNL(int no)
		{
			if (no == -1000001)
			{
				Singleton<FHBNACNALEO>.Instance.BJLDIKGPLIC = true;
				Singleton<FHBNACNALEO>.Instance.FGJAGHNHGIF(gunId, clothesId, costumeParts);
				callback?.Invoke(no);
				Singleton<MessageSystemEx>.Instance.SendMessage(41504u, _003C_003E4__this, new LNLBGHFDECJ
				{
					OMPKIALFHKL = gunId,
					BLKCHHCFJLD = costumeParts
				});
			}
		}
	}

	[CompilerGenerated]
	private sealed class PMEFBDEADFA
	{
		public uint storeId;

		public uint priceType;

		internal void CMKHKKAEKFH()
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIStoreChrSkinBuyDialog, new DPAHFGLAJGK.KMCOJAJKKKK(storeId, priceType, LGKMAACCKOO.LobbyFurniture));
		}

		public PMEFBDEADFA()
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

		internal void NIHBDMKHDCP()
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIStoreChrSkinBuyDialog, new DPAHFGLAJGK.KMCOJAJKKKK(storeId, priceType, LGKMAACCKOO.LobbyFurnitureSuit));
		}
	}

	[CompilerGenerated]
	private sealed class LMBKBMACADD
	{
		public ELCLECKEIGP _003C_003E4__this;

		public uint id;

		public Action callback;

		internal void MHKLGLLEFMJ()
		{
			_003C_003E4__this.OJLFEEGFAHJ.TryGetValue(id, out var value);
			FOKCCLPGLAJ fOKCCLPGLAJ = new FOKCCLPGLAJ(0u, 0, id.ToString(), value, 1u);
			Singleton<MessageSystemEx>.Instance.SendMessage(LPHEALCCDFF.StageTimelineLog, null, fOKCCLPGLAJ);
			callback?.Invoke();
		}

		public LMBKBMACADD()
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

	public const string HIGIEAAMGHI = "DarkovBadgeSeen_{0}";

	private POCCCDAJGKG OAOENDJEIOE = POCCCDAJGKG.LFEJBIAGOFG(Array.Empty<uint>());

	private KDLPIMMJOOH JIDIBNEGNEA = KDLPIMMJOOH.LFEJBIAGOFG();

	[CompilerGenerated]
	private bool MHAKNCLAEAM__BackingField;

	private ANPEJKABBJA OFNCMHFOJHJ;

	private ANPEJKABBJA GMFFMHPIGJH;

	private List<ANPEJKABBJA> AOBFACAPPDM = new List<ANPEJKABBJA>();

	private List<string> BDLODFECBLA = new List<string>();

	private Dictionary<uint, List<JNJGMKLLICE>> JMMPKEOIJGL = new Dictionary<uint, List<JNJGMKLLICE>>();

	private Dictionary<uint, List<FFOKLPLMDBJ>> DNMJLHPDNFA = new Dictionary<uint, List<FFOKLPLMDBJ>>();

	private Dictionary<uint, List<KGKELGJCHDC>> ADMGNMCCHIE = new Dictionary<uint, List<KGKELGJCHDC>>();

	private List<uint> MBLIOLOCMAG = new List<uint>();

	private Dictionary<uint, bool> IADOKFNLELD = new Dictionary<uint, bool>();

	[CompilerGenerated]
	private Dictionary<uint, long> PEDLLKBKFBO__BackingField = new Dictionary<uint, long>();

	public Dictionary<uint, uint> OFPNBJBKEOG = new Dictionary<uint, uint>();

	private uint FNFCBFNIDGP;

	private Vector3 DOPDCKHCOBN = Vector3.zero;

	private Vector3 KKPLDDJMHDF = Vector3.zero;

	private bool OEOCIIDPCHN;

	public const uint MKJGEAIHEEM = 10211u;

	public bool BPOJOHHOHOE;

	private static uint PJLMOCJOOLN = 999001u;

	private BIMHIAPDNGO JKHCGFBKENB;

	private string OEFFGLCEBLN = "";

	private Action APIGIKOIKOH;

	private bool FJLDELEMPCN = true;

	private List<string> MEPICKKAJCF = new List<string>();

	public bool MBCFCHPADNK = true;

	public const string KEHIKOGFNAK = "LS:";

	public Dictionary<int, NOJDEJBIAGE> MGGJEEADLFK = new Dictionary<int, NOJDEJBIAGE>();

	public Dictionary<uint, EKLADIPPMBF.GHFDBJAHACI.EHJLJKPNIHD> KKJBLDNKJFL = new Dictionary<uint, EKLADIPPMBF.GHFDBJAHACI.EHJLJKPNIHD>();

	public Dictionary<uint, EKLADIPPMBF.GHFDBJAHACI.NNMAKNHDBOA> OENIPGMBOKB = new Dictionary<uint, EKLADIPPMBF.GHFDBJAHACI.NNMAKNHDBOA>();

	public const string FLFGNDJFJLK = "LSR:";

	public const int NKIECGBCNEA = 102;

	public const int PCBCECAGIDL = 104;

	private Dictionary<uint, Dictionary<uint, JNGBJHABHNP>> MFCHMGHJFGH = new Dictionary<uint, Dictionary<uint, JNGBJHABHNP>>();

	private Dictionary<uint, HashSet<uint>> ELPFIPIPNNC = new Dictionary<uint, HashSet<uint>>();

	public uint HADLJHNHFNC;

	public long AOAODCOMLEK;

	public long ECFNEKGJFGI;

	[CompilerGenerated]
	private KOPHNMLEBBA MNFMIJBLBJO__BackingField;

	[CompilerGenerated]
	private List<DLCKIJMFIAL> JNGKKHMANMM__BackingField;

	[CompilerGenerated]
	private List<JOICMKFCNCL> JLMKBECHBIH__BackingField;

	private readonly Dictionary<uint, LMHDAELCOLA> NJCNJHBENLF = new Dictionary<uint, LMHDAELCOLA>();

	[CompilerGenerated]
	private Dictionary<uint, List<uint>> MCGPJKOLGLP__BackingField = new Dictionary<uint, List<uint>>();

	public List<LMHDAELCOLA> HFGCHFIAHLA = new List<LMHDAELCOLA>();

	public List<LMHDAELCOLA> NAMHIFFPFHK = new List<LMHDAELCOLA>();

	public KIFAHDCJPML NLFLJONIMII;

	public uint HBALKPIPFJI;

	private uint ACNILPLLGIO;

	[CompilerGenerated]
	private bool IMMGOIPNMLF__BackingField;

	[CompilerGenerated]
	private uint KDKPLBKGIMN__BackingField;

	private readonly string IJECBCLPOAG = Singleton<AccountNetCmdHandler>.Instance.EEKPIJAHOFK + "--LastMakeCafe";

	private readonly Dictionary<uint, DIBHIKMOANN> CLGMFLPNPBC = new Dictionary<uint, DIBHIKMOANN>();

	private readonly Dictionary<uint, JHPDIBAJOBL> FKJFEAHPIGI = new Dictionary<uint, JHPDIBAJOBL>();

	private readonly Dictionary<uint, BDPBNDNFJPO> COGPIMLPFAB = new Dictionary<uint, BDPBNDNFJPO>();

	private readonly Dictionary<uint, int> IOHELFPGPFO = new Dictionary<uint, int>();

	private readonly List<CKIOEKAGNNF> GNIBIGABLIJ = new List<CKIOEKAGNNF>();

	private readonly List<uint> APCMODMOLHD = new List<uint>();

	public KIFAHDCJPML HHHHMHEAAHG;

	private Dictionary<uint, uint> NIOKOLMKADE = new Dictionary<uint, uint>();

	private uint BHBAFEOGIAF;

	private bool PNFLDBFNFPJ;

	public const uint GLGEBAJMOFI = 5u;

	public const uint PJPBJLEMENE = 6u;

	[CompilerGenerated]
	private uint COIGPEKBJPN__BackingField;

	[CompilerGenerated]
	private uint LOBPDJMBBOH__BackingField;

	private readonly List<DIBHIKMOANN> BGDCLPMGGLC = new List<DIBHIKMOANN>();

	private List<JHPDIBAJOBL> PJLKLNBOKAP = new List<JHPDIBAJOBL>();

	private List<BDPBNDNFJPO> MNOJFGEPFEH = new List<BDPBNDNFJPO>();

	private readonly List<CKIOEKAGNNF> GFNNBICOCAF = new List<CKIOEKAGNNF>();

	private uint HFAKIEBDBAO;

	private readonly string DALJPHPAEGC = "NewDishCookLocalCountKey_{0}";

	[CompilerGenerated]
	private bool KNADOIPOAIL__BackingField;

	private int EPMFCJNEFAE;

	private readonly HashSet<uint> KNLLFDNGACH = new HashSet<uint>();

	private readonly Dictionary<uint, uint> GFCGCMCCLPA = new Dictionary<uint, uint>();

	private readonly Dictionary<uint, Dictionary<uint, HGOCGFLJGEH>> MJHMAAIMLDN = new Dictionary<uint, Dictionary<uint, HGOCGFLJGEH>>();

	private readonly HashSet<uint> GLMHCJHLJOM = new HashSet<uint>();

	private int JDJGFPFOBGE = -1;

	private RepeatedField<uint> DKOEIHFJPBI = new RepeatedField<uint>();

	private RepeatedField<uint> MBFADFONNLK = new RepeatedField<uint>();

	private RepeatedField<uint> GGGAPHONBGD = new RepeatedField<uint>();

	private int ENCOCDFHNGC;

	private LobbyEventManagerData MIBPEAMAHKI;

	public Dictionary<uint, bool> IAPOELPMFMD = new Dictionary<uint, bool>();

	public Dictionary<uint, PHLLHIOEKEE> BMANFCANKEG = new Dictionary<uint, PHLLHIOEKEE>();

	public RepeatedField<uint> GAMDNPKLKMK = new RepeatedField<uint>();

	public RepeatedField<uint> EMFLMBNBBDI = new RepeatedField<uint>();

	public RepeatedField<uint> MEIHICOKLHD = new RepeatedField<uint>();

	private List<uint> NHIGCKAJLMG = new List<uint>();

	private HashSet<uint> HBFHFCJDMED = new HashSet<uint>();

	private List<uint> FAHBAANPPGG = new List<uint>();

	private bool LBMFLFFFNIL;

	public RepeatedField<uint> HCHBJEMGAFF = new RepeatedField<uint>();

	private List<AIGIFIDLNLN> KNOIGBGHNAJ = new List<AIGIFIDLNLN>
	{
		AIGIFIDLNLN.KeyEvents,
		AIGIFIDLNLN.CoreEvents,
		AIGIFIDLNLN.OrdinaryEvents,
		AIGIFIDLNLN.RandomEvents
	};

	private Dictionary<AIGIFIDLNLN, List<uint>> JBNLHDFBLBP = new Dictionary<AIGIFIDLNLN, List<uint>>();

	private List<uint> CNNCAMAJCMO = new List<uint>();

	[CompilerGenerated]
	private BJDIAEPAPMC LPDNBMLGBLI__BackingField;

	[CompilerGenerated]
	private int KLDKKIENLPG__BackingField;

	[CompilerGenerated]
	private int JLHNEHGHBDB__BackingField;

	private int LLFNBHIJBHP;

	[CompilerGenerated]
	private uint KNNHKFFGPNB__BackingField;

	[CompilerGenerated]
	private long AGMFLIEJEPI__BackingField;

	[CompilerGenerated]
	private long JOHLKFFIGBG__BackingField;

	private Dictionary<uint, JHGCJMHIIJA> BJDHGMIPBOB = new Dictionary<uint, JHGCJMHIIJA>();

	private static HashSet<NNKFPFMNIHM> FKOLKDPOLNC = new HashSet<NNKFPFMNIHM>();

	private int CIKJEHLNBCI = 2;

	private int MKEMAJFGGCH = 1000000;

	public BBKEELCKPBK AGKBNGOCHKH = new BBKEELCKPBK();

	private uint AMPPDFDJADB;

	public ADOINNKAGBJ NDLKHFMOPBG;

	private bool EOIBEGHEMAO;

	[CompilerGenerated]
	private INFPEFNEJMB OAAMGMGNCLC__BackingField;

	[CompilerGenerated]
	private AOCNCHBALPK BMLNKPCGONN__BackingField;

	[CompilerGenerated]
	private Dictionary<uint, KGMCKCGNLHH> CDACGIFAJME__BackingField = new Dictionary<uint, KGMCKCGNLHH>();

	[CompilerGenerated]
	private List<KGMCKCGNLHH> OHOOMCCNLLM__BackingField = new List<KGMCKCGNLHH>();

	[CompilerGenerated]
	private List<uint> ILBGPHNPIHF__BackingField = new List<uint>();

	[CompilerGenerated]
	private List<uint> KALBFGFOKJD__BackingField = new List<uint>();

	[CompilerGenerated]
	private List<uint> NIMOEKEAMOB__BackingField = new List<uint>();

	[CompilerGenerated]
	private List<uint> ELAJANLNGPN__BackingField = new List<uint>();

	[CompilerGenerated]
	private Dictionary<uint, BGJNMJNAADG> DGDPEGLBDKC__BackingField = new Dictionary<uint, BGJNMJNAADG>();

	[CompilerGenerated]
	private List<uint> OMJMBNFBMPP__BackingField = new List<uint>();

	public Dictionary<uint, INFPEFNEJMB> PKCBINGLDLA = new Dictionary<uint, INFPEFNEJMB>();

	public INFPEFNEJMB JCOMFDOMCBJ;

	[CompilerGenerated]
	private Dictionary<uint, AOCNCHBALPK> ABDIIICECNI__BackingField = new Dictionary<uint, AOCNCHBALPK>();

	[CompilerGenerated]
	private AOCNCHBALPK GKLBEKDNDAB__BackingField;

	[CompilerGenerated]
	private List<uint> NIKOJLDEHDH__BackingField = new List<uint>();

	[CompilerGenerated]
	private Dictionary<uint, KGMCKCGNLHH> PLKGLLMBBBD__BackingField = new Dictionary<uint, KGMCKCGNLHH>();

	[CompilerGenerated]
	private List<KGMCKCGNLHH> CPIPBDAGHAO__BackingField = new List<KGMCKCGNLHH>();

	[CompilerGenerated]
	private List<uint> GNOEACEGDDC__BackingField = new List<uint>();

	public readonly string NBNCOCKNHGI = "LobbyPartyLeaveKey";

	public int FNCBKNICLEC;

	[CompilerGenerated]
	private bool AAFKKEKOPMO__BackingField;

	[CompilerGenerated]
	private bool MAPPANMLELO__BackingField;

	private JEBBGGNHCHA HPGIOLDJHMG;

	public uint BLKBCBEFNOD;

	public List<IPBKBCBBFKC> JNBKDLIKDOP = new List<IPBKBCBBFKC>();

	public uint EKPEMAIIKLJ;

	public List<IPBKBCBBFKC> NODLLGGDHOP = new List<IPBKBCBBFKC>();

	private uint CDOFHINMJNM;

	private uint NEAPMINICNF;

	private uint LHAOIPDJHGN;

	private KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF JEDMHNGBLEE;

	[CompilerGenerated]
	private List<uint> BMIPEIKBGFB__BackingField = new List<uint>();

	[CompilerGenerated]
	private List<uint> HPAIHGNPIGO__BackingField = new List<uint>();

	[CompilerGenerated]
	private List<uint> ELPIPEHFKBC__BackingField = new List<uint>();

	[CompilerGenerated]
	private Dictionary<uint, BGJNMJNAADG> HJLGLINOEOA__BackingField = new Dictionary<uint, BGJNMJNAADG>();

	[CompilerGenerated]
	private List<uint> JBBLDEKJPDJ__BackingField = new List<uint>();

	private bool BKIEFPDBBOL;

	private const string LHFJHFADFJO = "UnReadLobbyInteractIdKey";

	private bool KJLHHLOMPCL;

	private List<NOIEPNFADMM> OPDBKJBKFCB = new List<NOIEPNFADMM>();

	private List<NOIEPNFADMM> KDKFFPCBDIG = new List<NOIEPNFADMM>();

	private List<NOIEPNFADMM> EMFGHAOPMNL = new List<NOIEPNFADMM>();

	private List<NOIEPNFADMM> BKOOLFOJGHD = new List<NOIEPNFADMM>();

	public readonly string COMOHOIIFJA = "Gun_Wedding_Skin_Key";

	public readonly string LOOFIHMHKLI = "Gun_Wedding_Skin_Store_Key";

	private bool GAJHOMIJPLH;

	private List<uint> JMNAFAJPADO = new List<uint>();

	public IHODNKDHKLD MBBPPKDJBKD;

	private Dictionary<uint, bool> OJLFEEGFAHJ = new Dictionary<uint, bool>();

	public static bool DENMOBKFDLD = false;

	public bool COMPJAGKDKN;

	public long FEBELJIIFMC;

	private string AAIHPEIEMEH = "BirthdayCardinfoKey_{0}";

	public POCCCDAJGKG MPGMELHCDOP => OAOENDJEIOE;

	public KDLPIMMJOOH GNPDCFPAEPP => JIDIBNEGNEA;

	public bool LEJFOMMKKKK
	{
		[CompilerGenerated]
		get
		{
			return MHAKNCLAEAM__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			MHAKNCLAEAM__BackingField = value;
		}
	}

	public Dictionary<uint, long> ACBHICBILPH
	{
		[CompilerGenerated]
		get
		{
			return PEDLLKBKFBO__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			PEDLLKBKFBO__BackingField = value;
		}
	}

	public KOPHNMLEBBA BFBECNMCDDJ
	{
		[CompilerGenerated]
		get
		{
			return MNFMIJBLBJO__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			MNFMIJBLBJO__BackingField = value;
		}
	}

	public List<DLCKIJMFIAL> NFBEEBMJGGG
	{
		[CompilerGenerated]
		get
		{
			return JNGKKHMANMM__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			JNGKKHMANMM__BackingField = value;
		}
	}

	public List<JOICMKFCNCL> GGCMGGJNMDD
	{
		[CompilerGenerated]
		get
		{
			return JLMKBECHBIH__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			JLMKBECHBIH__BackingField = value;
		}
	}

	public ICKLJKMFDCP JFAKHFNKKGD
	{
		get
		{
			ICKLJKMFDCP dataById = LKPKEOCIFAI.BPBGELPLALF.GetDataById(HADLJHNHFNC);
			if (dataById == null)
			{
				dataById = LKPKEOCIFAI.BPBGELPLALF.GetDataById(102L);
			}
			return dataById;
		}
	}

	public bool HALMBBOFNMJ
	{
		get
		{
			if (BFBECNMCDDJ != null)
			{
				return BFBECNMCDDJ.BFIAIPBIJDP;
			}
			return false;
		}
	}

	public Dictionary<uint, List<uint>> IBNDAPLPPCE
	{
		[CompilerGenerated]
		get
		{
			return MCGPJKOLGLP__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			MCGPJKOLGLP__BackingField = value;
		}
	}

	public uint JADFKEGOMPM => Singleton<JPNCPBHPNLA>.Instance.DNGCDPOAHFN(HBALKPIPFJI);

	public uint IMGHNIFGJKD => HBALKPIPFJI;

	public bool JINCGHEACFE
	{
		get
		{
			bool flag = Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.LobbyDailyDrink);
			bool flag2 = Singleton<EDKIFPKEJCF>.Instance.OLAHHGMIAMM(PLKEMDLEAEJ.DrinkNotice);
			return (flag && NBOAJFHLBBF == 0) & flag2;
		}
	}

	public uint NIHEDHBBFOA
	{
		get
		{
			return ACNILPLLGIO;
		}
		private set
		{
			ACNILPLLGIO = value;
			OHOIJMOCHMP = true;
			foreach (KIKJDCOFFCL item in LKPKEOCIFAI.LKIOOPGAHFC.GetList())
			{
				if (item.NMGLCKOGMPM > ACNILPLLGIO)
				{
					OHOIJMOCHMP = false;
				}
			}
		}
	}

	public bool OHOIJMOCHMP
	{
		[CompilerGenerated]
		get
		{
			return IMMGOIPNMLF__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			IMMGOIPNMLF__BackingField = value;
		}
	}

	public uint NBOAJFHLBBF
	{
		[CompilerGenerated]
		get
		{
			return KDKPLBKGIMN__BackingField;
		}
		[CompilerGenerated]
		set
		{
			KDKPLBKGIMN__BackingField = value;
		}
	}

	public bool HNAFFGBDBGK => NBOAJFHLBBF == 0;

	private uint FDIMELPBLFN
	{
		get
		{
			return (uint)PlayerPrefs.GetInt(IJECBCLPOAG);
		}
		set
		{
			PlayerPrefs.SetInt(IJECBCLPOAG, (int)value);
		}
	}

	public bool PEHFMEODGDJ
	{
		get
		{
			if (HHMJCBCMMBI == 0 && NBOAJFHLBBF == 0)
			{
				return JDBFFIOCHAC;
			}
			return true;
		}
	}

	public bool MAEHBIDPLCO
	{
		get
		{
			if (!KPDDEOFPLFA)
			{
				return JINCGHEACFE;
			}
			return true;
		}
	}

	public bool KJKDPGGBCGM => PNFLDBFNFPJ;

	public bool JDBFFIOCHAC => GNIBIGABLIJ.Count > 0;

	public uint HHMJCBCMMBI
	{
		[CompilerGenerated]
		get
		{
			return COIGPEKBJPN__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			COIGPEKBJPN__BackingField = value;
		}
	}

	public uint ICLOMKJALBP
	{
		[CompilerGenerated]
		get
		{
			return LOBPDJMBBOH__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			LOBPDJMBBOH__BackingField = value;
		}
	}

	public bool KPDDEOFPLFA
	{
		get
		{
			bool flag = Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.LobbyDailiyMeal);
			bool flag2 = Singleton<EDKIFPKEJCF>.Instance.OLAHHGMIAMM(PLKEMDLEAEJ.DinnerNotice);
			if ((flag && PNFLDBFNFPJ) & flag2)
			{
				return !JDBFFIOCHAC;
			}
			return false;
		}
	}

	public bool MFLKGPCHLOG
	{
		get
		{
			uint num = 0u;
			foreach (KeyValuePair<uint, BDPBNDNFJPO> item in COGPIMLPFAB)
			{
				if (item.Value.IGEOKNILOCF)
				{
					num++;
					if (!item.Value.AKDLELACIFF)
					{
						return true;
					}
				}
			}
			if (num == 0)
			{
				return false;
			}
			List<PJGPOJDKCLG> list = LKPKEOCIFAI.IGIKPPKKBLG.GetList();
			list.Sort((PJGPOJDKCLG x, PJGPOJDKCLG y) => x.IHCHOJFOAAJ.CompareTo(y.IHCHOJFOAAJ));
			for (int num2 = 0; num2 < list.Count; num2++)
			{
				if (num >= list.get_Item(num2).GJJAJOADEGG && list.get_Item(num2).JJDBINEHHEK > DNFFADJKAIF(list.get_Item(num2).OONMDNMDHJK))
				{
					return true;
				}
			}
			return false;
		}
	}

	public uint BMHBKICIBPC => BHBAFEOGIAF;

	public bool OJFPNNPKJFB
	{
		[CompilerGenerated]
		get
		{
			return KNADOIPOAIL__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			KNADOIPOAIL__BackingField = value;
		}
	}

	public LobbyEventManagerData KAALFCONENL => MIBPEAMAHKI;

	public BJDIAEPAPMC MDKMJFGKKPK
	{
		[CompilerGenerated]
		get
		{
			return LPDNBMLGBLI__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			LPDNBMLGBLI__BackingField = value;
		}
	}

	public int OEMGFNIOIGF
	{
		[CompilerGenerated]
		get
		{
			return KLDKKIENLPG__BackingField;
		}
		[CompilerGenerated]
		set
		{
			KLDKKIENLPG__BackingField = value;
		}
	}

	public int JAJFNHGFEDC
	{
		[CompilerGenerated]
		get
		{
			return JLHNEHGHBDB__BackingField;
		}
		[CompilerGenerated]
		set
		{
			JLHNEHGHBDB__BackingField = value;
		}
	}

	public uint OKGGAIJMDKK
	{
		[CompilerGenerated]
		get
		{
			return KNNHKFFGPNB__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			KNNHKFFGPNB__BackingField = value;
		}
	}

	public long IFJJKBIAPBP
	{
		[CompilerGenerated]
		get
		{
			return AGMFLIEJEPI__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			AGMFLIEJEPI__BackingField = value;
		}
	}

	public long ENJLJJHIAMP
	{
		[CompilerGenerated]
		get
		{
			return JOHLKFFIGBG__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			JOHLKFFIGBG__BackingField = value;
		}
	}

	public bool IIFGOEHAMLF => EOIBEGHEMAO;

	public INFPEFNEJMB FFFKEHBDACI
	{
		[CompilerGenerated]
		get
		{
			return OAAMGMGNCLC__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			OAAMGMGNCLC__BackingField = value;
		}
	}

	public AOCNCHBALPK JIKPDDCMFCP
	{
		[CompilerGenerated]
		get
		{
			return BMLNKPCGONN__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			BMLNKPCGONN__BackingField = value;
		}
	}

	public Dictionary<uint, KGMCKCGNLHH> IBGHFJAMJMF
	{
		[CompilerGenerated]
		get
		{
			return CDACGIFAJME__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			CDACGIFAJME__BackingField = value;
		}
	}

	public List<KGMCKCGNLHH> DNMKIFPEHNP
	{
		[CompilerGenerated]
		get
		{
			return OHOOMCCNLLM__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			OHOOMCCNLLM__BackingField = value;
		}
	}

	public List<uint> GLACPPFOGAM
	{
		[CompilerGenerated]
		get
		{
			return ILBGPHNPIHF__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			ILBGPHNPIHF__BackingField = value;
		}
	}

	public List<uint> KJDBJJLILGE
	{
		[CompilerGenerated]
		get
		{
			return KALBFGFOKJD__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			KALBFGFOKJD__BackingField = value;
		}
	}

	public List<uint> HAFPLPKFECL
	{
		[CompilerGenerated]
		get
		{
			return NIMOEKEAMOB__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			NIMOEKEAMOB__BackingField = value;
		}
	}

	public List<uint> FFHPCAIKGFO
	{
		[CompilerGenerated]
		get
		{
			return ELAJANLNGPN__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			ELAJANLNGPN__BackingField = value;
		}
	}

	public Dictionary<uint, BGJNMJNAADG> KDAOBDCMGHP
	{
		[CompilerGenerated]
		get
		{
			return DGDPEGLBDKC__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			DGDPEGLBDKC__BackingField = value;
		}
	}

	public List<uint> PIICILCOPLD
	{
		[CompilerGenerated]
		get
		{
			return OMJMBNFBMPP__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			OMJMBNFBMPP__BackingField = value;
		}
	}

	public bool AHDPAHGJGJH => JCOMFDOMCBJ != null;

	public Dictionary<uint, AOCNCHBALPK> LDODNLOMBNL
	{
		[CompilerGenerated]
		get
		{
			return ABDIIICECNI__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			ABDIIICECNI__BackingField = value;
		}
	}

	public AOCNCHBALPK GOIMCNGCGPJ
	{
		[CompilerGenerated]
		get
		{
			return GKLBEKDNDAB__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			GKLBEKDNDAB__BackingField = value;
		}
	}

	public List<uint> KGNOAIGGEHO
	{
		[CompilerGenerated]
		get
		{
			return NIKOJLDEHDH__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			NIKOJLDEHDH__BackingField = value;
		}
	}

	public Dictionary<uint, KGMCKCGNLHH> EKENMLGLFNJ
	{
		[CompilerGenerated]
		get
		{
			return PLKGLLMBBBD__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			PLKGLLMBBBD__BackingField = value;
		}
	}

	public List<KGMCKCGNLHH> GGDBNCELPPI
	{
		[CompilerGenerated]
		get
		{
			return CPIPBDAGHAO__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			CPIPBDAGHAO__BackingField = value;
		}
	}

	public List<uint> JJHLDJAOBEJ
	{
		[CompilerGenerated]
		get
		{
			return GNOEACEGDDC__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			GNOEACEGDDC__BackingField = value;
		}
	}

	public bool KGGPDLFJIFG
	{
		[CompilerGenerated]
		get
		{
			return AAFKKEKOPMO__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			AAFKKEKOPMO__BackingField = value;
		}
	}

	public bool KJGKBFAIOOH
	{
		[CompilerGenerated]
		get
		{
			return MAPPANMLELO__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			MAPPANMLELO__BackingField = value;
		}
	}

	public List<uint> OHEBLLNOIKM
	{
		[CompilerGenerated]
		get
		{
			return BMIPEIKBGFB__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			BMIPEIKBGFB__BackingField = value;
		}
	}

	public List<uint> FGBMOCJPJBP
	{
		[CompilerGenerated]
		get
		{
			return HPAIHGNPIGO__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			HPAIHGNPIGO__BackingField = value;
		}
	}

	public List<uint> MDNKBACHGFO
	{
		[CompilerGenerated]
		get
		{
			return ELPIPEHFKBC__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			ELPIPEHFKBC__BackingField = value;
		}
	}

	public Dictionary<uint, BGJNMJNAADG> JFGKBJCHKBP
	{
		[CompilerGenerated]
		get
		{
			return HJLGLINOEOA__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			HJLGLINOEOA__BackingField = value;
		}
	}

	public List<uint> OMILAFPFGGL
	{
		[CompilerGenerated]
		get
		{
			return JBBLDEKJPDJ__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			JBBLDEKJPDJ__BackingField = value;
		}
	}

	public List<uint> NLJBKCICMDN => JMNAFAJPADO;

	public void GHAADLEHMIG(uint DLENGHKMLKF, uint FGGOFDJBDKM, string JJHIEGJDPCP, Action<JNGBJHABHNP> PJOEPJLIBJB = null, Action<int> ECHGDCABOAM = null, Action<JNGBJHABHNP> OMIFNKBIAJJ = null, bool EHGKGFOHCHD = false)
	{
		OEKBAANKOIK CS_0024_003C_003E8__locals20 = new OEKBAANKOIK();
		CS_0024_003C_003E8__locals20._003C_003E4__this = this;
		CS_0024_003C_003E8__locals20.roomId = FGGOFDJBDKM;
		CS_0024_003C_003E8__locals20.schemeId = DLENGHKMLKF;
		CS_0024_003C_003E8__locals20.onSuccess = OMIFNKBIAJJ;
		CS_0024_003C_003E8__locals20.onFail = ECHGDCABOAM;
		CS_0024_003C_003E8__locals20.cb = PJOEPJLIBJB;
		CS_0024_003C_003E8__locals20.room = COPLLMLLGHN(JJHIEGJDPCP);
		JADLGHDNFMB jADLGHDNFMB = new JADLGHDNFMB();
		jADLGHDNFMB.PMKJECNDEND = CS_0024_003C_003E8__locals20.schemeId;
		jADLGHDNFMB.IDCDOBMGOKG = CS_0024_003C_003E8__locals20.roomId;
		jADLGHDNFMB.MOLMKCBPIAH = CS_0024_003C_003E8__locals20.room.LOFOELMBDBM;
		jADLGHDNFMB.GNLIGLGICJE = ByteString.FromBase64(CS_0024_003C_003E8__locals20.room.CKEOLNKEMKO);
		jADLGHDNFMB.PIMLJOBOJCL = EHGKGFOHCHD;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(jADLGHDNFMB, (int code) =>
		{
			if (code.PDGJBGCPCDD())
			{
				CS_0024_003C_003E8__locals20._003C_003E4__this.PILJOAKKLPL(CS_0024_003C_003E8__locals20.roomId).set_Item(CS_0024_003C_003E8__locals20.schemeId, CS_0024_003C_003E8__locals20.room);
				CS_0024_003C_003E8__locals20.onSuccess?.Invoke(CS_0024_003C_003E8__locals20.room);
			}
			else
			{
				CS_0024_003C_003E8__locals20.onFail?.Invoke(code);
			}
			CS_0024_003C_003E8__locals20.cb?.Invoke(CS_0024_003C_003E8__locals20.room);
		});
	}

	public ANPEJKABBJA MLHEDPBAPIM()
	{
		return GMFFMHPIGJH;
	}

	private void PNBIJMICIHH()
	{
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<JEBBGGNHCHA>(AFKDMDMGOAJ.MsgScLobbyPartyInfo, LNIBIKCBNAL);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<HKLOGCODAFL>(AFKDMDMGOAJ.MsgScLobbyPartyJoin, KLOJBLGGLOJ);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<NOFCHBHBCLG>(AFKDMDMGOAJ.MsgScLobbyPartyJoin, NDICGHLECKE);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<HFFAFNOCOEG>(AFKDMDMGOAJ.MsgScLobbyPartyNodeCommit, FIOJAKDHOOD);
	}

	public List<int> KIHCDIOFNCI(long KDKKLNLELFI, int AHJGAFOLMPA, int NPFIMMGKEMM)
	{
		List<int> list = new List<int>();
		DateTime localDateTime = DateTimeOffset.FromUnixTimeSeconds(KDKKLNLELFI).LocalDateTime;
		DateTime dateTime = new DateTime(localDateTime.Year, localDateTime.Month, localDateTime.Day);
		DateTime localDateTime2 = DateTimeOffset.FromUnixTimeSeconds(DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD()).LocalDateTime;
		if (AHJGAFOLMPA < 1 || AHJGAFOLMPA > 12 || NPFIMMGKEMM < 1 || NPFIMMGKEMM > 31)
		{
			return list;
		}
		int year = localDateTime.Year;
		int year2 = localDateTime2.Year;
		for (int i = year; i <= year2; i++)
		{
			if (LANDIHMPNPB(i, AHJGAFOLMPA, NPFIMMGKEMM))
			{
				DateTime dateTime2 = new DateTime(i, AHJGAFOLMPA, NPFIMMGKEMM);
				if (dateTime2 >= dateTime && dateTime2 <= localDateTime2)
				{
					list.Add(i);
				}
			}
		}
		return list;
	}

	public void NFGHFFDGALP(uint GLMHFKJLMDP, uint GNLLDGGGEAG)
	{
		if (GLMHFKJLMDP == 0 || GNLLDGGGEAG == 0)
		{
			return;
		}
		foreach (NOIEPNFADMM item in new List<NOIEPNFADMM>(BKOOLFOJGHD))
		{
			if (item.PFGFLECNPJF == GLMHFKJLMDP && item.ELICMKOKKFL == GNLLDGGGEAG)
			{
				BKOOLFOJGHD.Remove(item);
				if (HNLDGOADFIB(item))
				{
					OPDBKJBKFCB.Add(item);
					KDKFFPCBDIG.Remove(item);
					EMFGHAOPMNL.Remove(item);
					PGCDLFJOLEL.JLMFMPLFJFL("UnReadLobbyInteractIdKey" + item.IHCHOJFOAAJ, 3);
				}
				else
				{
					PGCDLFJOLEL.JLMFMPLFJFL("UnReadLobbyInteractIdKey" + item.IHCHOJFOAAJ, 1);
				}
			}
		}
	}

	[CompilerGenerated]
	private void NGBDFGJKPPI()
	{
		JFGOMGAOJAH();
	}

	private void HPJJOACKOMN(HABEMPHHGCO IHIJNGMLPPK)
	{
		if (MDKMJFGKKPK.KDLGOFFHGDH == IHIJNGMLPPK.KFADGNCMBGM.KDLGOFFHGDH)
		{
			MDKMJFGKKPK.KDLGOFFHGDH = 0u;
			MDKMJFGKKPK.LDGIGHCJCIM = 0u;
		}
	}

	public void MAOFCALMGAM(MapField<ulong, uint> MADFOLAHPFA)
	{
		ADMGNMCCHIE.Clear();
		foreach (KeyValuePair<ulong, uint> item in MADFOLAHPFA)
		{
			if (Singleton<KOBBPNOHLFJ>.Instance.HGDIFEELNNH(item.Key) == null)
			{
				continue;
			}
			KGKELGJCHDC kGKELGJCHDC = new KGKELGJCHDC(item.Key, item.Value);
			if (kGKELGJCHDC.IDCDOBMGOKG != 0)
			{
				if (!ADMGNMCCHIE.ContainsKey(kGKELGJCHDC.IDCDOBMGOKG))
				{
					ADMGNMCCHIE.Add(kGKELGJCHDC.IDCDOBMGOKG, new List<KGKELGJCHDC>());
				}
				ADMGNMCCHIE.get_Item(kGKELGJCHDC.IDCDOBMGOKG).Add(kGKELGJCHDC);
			}
		}
	}

	public void PCFOLCIHDBD(DGONGLMBHNI PAPJDGEPNMB, uint EMOAEIIAJCD, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		if (OKGGAIJMDKK != 0)
		{
			GOJEAKILHLK gOJEAKILHLK = new GOJEAKILHLK();
			gOJEAKILHLK.NLCEOGLCJCH = DAECCEJLGBO.FinessGame;
			gOJEAKILHLK.DKNJDLMAHBO = new DEACFAAHHEG
			{
				KPHCPDGPJBC = OKGGAIJMDKK,
				GICFPAGICGE = EMOAEIIAJCD,
				NLCEOGLCJCH = PAPJDGEPNMB
			};
			Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(gOJEAKILHLK, JJKNCOLEFOO);
		}
	}

	public bool ECOIOJKGFMG(uint GLMHFKJLMDP, uint GNLLDGGGEAG)
	{
		if (GLMHFKJLMDP == 0 || GNLLDGGGEAG == 0)
		{
			return false;
		}
		if (BKOOLFOJGHD == null || BKOOLFOJGHD.Count == 0)
		{
			return false;
		}
		foreach (NOIEPNFADMM item in BKOOLFOJGHD)
		{
			if (item.PFGFLECNPJF == GLMHFKJLMDP && item.ELICMKOKKFL == GNLLDGGGEAG)
			{
				return true;
			}
		}
		return false;
	}

	public void GIGOMNOHCDO()
	{
		HEEEPONCIDG();
	}

	public void PNKNFMPJKGH(uint EBIKBKEKOHI)
	{
		if (!NHIGCKAJLMG.Contains(EBIKBKEKOHI) && (BMANFCANKEG.ContainsKey(EBIKBKEKOHI) || HBFHFCJDMED.Contains(EBIKBKEKOHI)))
		{
			NHIGCKAJLMG.Add(EBIKBKEKOHI);
		}
	}

	public void BGNHOHOCPIN(uint JACONMNICNN)
	{
		PGCDLFJOLEL.HOFNHGOGACB(LOOFIHMHKLI + "/clothesId", false);
	}

	public bool HEDBBIJBPJE()
	{
		if (MBBPPKDJBKD == null || MBBPPKDJBKD.OLFKAJOBCHO == null)
		{
			return false;
		}
		return MBBPPKDJBKD.OLFKAJOBCHO.BFPDEPBEOAK == 1;
	}

	public void FBBGNAAKFAD()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(41600u, FHEHFHKMEEN);
		Singleton<MessageSystemEx>.Instance.RemoveListener(41601u, FHEHFHKMEEN);
		Singleton<MessageSystemEx>.Instance.RemoveListener(41602u, FHEHFHKMEEN);
		Singleton<MessageSystemEx>.Instance.RemoveListener(41603u, FHEHFHKMEEN);
		Singleton<MessageSystemEx>.Instance.RemoveListener(41504u, FHEHFHKMEEN);
		Singleton<MessageSystemEx>.Instance.RemoveListener(303122u, FHEHFHKMEEN);
		Singleton<MessageSystemEx>.Instance.RemoveListener(1045u, IMACHOCDEMG);
	}

	public static List<uint> GKNNCBJCCNG()
	{
		List<uint> list = new List<uint>();
		foreach (PBOENLBLGMA item in LKPKEOCIFAI.IIKMIAHENCA.GetList())
		{
			list.Add(item.BJHIGAPDGBP);
		}
		list.Sort();
		return list;
	}

	public bool FHJNEHOIMHD(int DLENGHKMLKF)
	{
		bool flag = true;
		if (DLENGHKMLKF >= 1 && DLENGHKMLKF <= AOBFACAPPDM.Count)
		{
			ANPEJKABBJA aNPEJKABBJA = AOBFACAPPDM.get_Item(DLENGHKMLKF - 1);
			if (aNPEJKABBJA.JHBJIBCCILG.Count > 0)
			{
				foreach (KeyValuePair<uint, FOGKDJMNAMG> item in aNPEJKABBJA.JHBJIBCCILG)
				{
					foreach (KeyValuePair<uint, uint> item2 in item.Value.GPENOCLDAFF)
					{
						if (item2.Value != 0)
						{
							flag = false;
							break;
						}
					}
					if (!flag)
					{
						break;
					}
				}
			}
			if (flag && !Singleton<JAFOLEPKFME>.Instance.NHHMGBMCLFK(DLENGHKMLKF))
			{
				flag = false;
			}
		}
		return flag;
	}

	public IOFINNGBLAP AFBIAIEONAN(uint KOKKEMABOMA)
	{
		IOFINNGBLAP result = null;
		OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(KOKKEMABOMA);
		if (dataById.PAPJDGEPNMB == 164)
		{
			IHDMGCPOKLN dataById2 = LKPKEOCIFAI.IGOLFCOGOJG.GetDataById(dataById.FJOHFBDLKDH[0]);
			result = LKPKEOCIFAI.ADAJHHOHGNK.GetDataById(dataById2.MEENMNCCEFJ);
		}
		else if (dataById.PAPJDGEPNMB == 161)
		{
			CONDFODNIPL dataById3 = LKPKEOCIFAI.HENHKMNDKJH.GetDataById(dataById.FJOHFBDLKDH[0]);
			if (dataById3.ICHENGEAMGJ != 0)
			{
				BNJBENDKAPP dataById4 = LKPKEOCIFAI.MIFGFBHKOBM.GetDataById(dataById3.ICHENGEAMGJ);
				if (dataById4 != null)
				{
					result = LKPKEOCIFAI.ADAJHHOHGNK.GetDataById(dataById4.LEJCBAAFINL);
				}
			}
			else
			{
				result = LKPKEOCIFAI.ADAJHHOHGNK.GetDataById(dataById3.LEJCBAAFINL);
			}
		}
		else if (dataById.PAPJDGEPNMB == 169)
		{
			LEHLFIHMDPK dataById5 = LKPKEOCIFAI.AKFPNKIJMND.GetDataById(dataById.FJOHFBDLKDH[0]);
			BNJBENDKAPP dataById6 = LKPKEOCIFAI.MIFGFBHKOBM.GetDataById(dataById5.ICHENGEAMGJ);
			if (dataById6 != null)
			{
				result = LKPKEOCIFAI.ADAJHHOHGNK.GetDataById(dataById6.LEJCBAAFINL);
			}
		}
		return result;
	}

	public bool BBGMCDOLLID(uint EBIKBKEKOHI)
	{
		return GameSettingConfig.GetInt($"{Singleton<AccountNetCmdHandler>.Instance.GetUID()}_lobby_event_hint_displayed_{EBIKBKEKOHI}") == 1;
	}

	public void JDNPODCNLOK(List<string> HKCJJPLFOEP)
	{
		MEPICKKAJCF = HKCJJPLFOEP;
	}

	private void JFOMHHLDIAA(IAOIBDGKFGE BPNAMLNEDMJ)
	{
		foreach (uint item in BPNAMLNEDMJ.GMNOFFPKLPG)
		{
			if (COGPIMLPFAB.TryGetValue(item, out var value))
			{
				value.AKDLELACIFF = true;
			}
		}
	}

	public bool JNLDCHLOGLB()
	{
		if (AHDPAHGJGJH || IIFGOEHAMLF)
		{
			return true;
		}
		return false;
	}

	private void BELLGJFIOLE(PKJKPNHHBDC DMLAAAJAFLL)
	{
		if (DMLAAAJAFLL.PMKJECNDEND <= BDLODFECBLA.Count)
		{
			BDLODFECBLA.set_Item((int)(DMLAAAJAFLL.PMKJECNDEND - 1), DMLAAAJAFLL.MOLMKCBPIAH);
		}
	}

	public void EEPIOHIOOAC()
	{
		AKPBJKEKEFI dKMPBDOFJNA = new AKPBJKEKEFI();
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA);
	}

	public void LBLPAHDFGHO(uint LCOENBNFJBE)
	{
		KGGPDLFJIFG = true;
	}

	private void OJEDFOALDJI(EDDEFFKKALI DMLAAAJAFLL)
	{
		if (DMLAAAJAFLL == null)
		{
			return;
		}
		uint num = DMLAAAJAFLL.IDCDOBMGOKG;
		DJPPPCCPCFN dJPPPCCPCFN = DMLAAAJAFLL.BHLPKLJDJBA;
		if (dJPPPCCPCFN != null)
		{
			GNKKNBCENDC(num, dJPPPCCPCFN);
			if (dJPPPCCPCFN.FHIJJKLFAHG != 0)
			{
				GFCGCMCCLPA.set_Item(num, dJPPPCCPCFN.FHIJJKLFAHG);
			}
			else
			{
				GFCGCMCCLPA.Remove(num);
			}
			LoggerHelper.Info($"[CustomizeRoom] 缓存房间 {num} 自定义数据，物品数: {dJPPPCCPCFN.CHBIKBFNFHL.Count}");
		}
		else
		{
			MJHMAAIMLDN.Remove(num);
			GFCGCMCCLPA.Remove(num);
			LoggerHelper.Info($"[CustomizeRoom] 房间 {num} 自定义数据为空，已清空缓存");
		}
		JOIKCEJELBK();
	}

	public void LAFGICPDECN(RepeatedField<NKONNFBHNPD> LBBCJLGNJKI)
	{
		DNMJLHPDNFA.Clear();
		foreach (NKONNFBHNPD item in LBBCJLGNJKI)
		{
			FFOKLPLMDBJ fFOKLPLMDBJ = new FFOKLPLMDBJ(item);
			if (fFOKLPLMDBJ.IDCDOBMGOKG != 0)
			{
				if (!DNMJLHPDNFA.ContainsKey(fFOKLPLMDBJ.IDCDOBMGOKG))
				{
					DNMJLHPDNFA.Add(fFOKLPLMDBJ.IDCDOBMGOKG, new List<FFOKLPLMDBJ>());
				}
				DNMJLHPDNFA.get_Item(fFOKLPLMDBJ.IDCDOBMGOKG).Add(fFOKLPLMDBJ);
			}
		}
	}

	public void JJGENJNAGML(bool LAGNNOOMHOE, RepeatedField<uint> MMPIALNPOBP, uint IGPBKBAOFDM, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		CBDLOLPEMOG cBDLOLPEMOG = new CBDLOLPEMOG();
		cBDLOLPEMOG.DFFGJGECAGO = LAGNNOOMHOE;
		cBDLOLPEMOG.CGNPBHKFMIK.AddRange(MMPIALNPOBP);
		cBDLOLPEMOG.NJDKFHALFAA = IGPBKBAOFDM;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(cBDLOLPEMOG, JJKNCOLEFOO);
	}

	private void GEPEOKAEKNH(ADOBCGBGOEE BPNAMLNEDMJ)
	{
		BHBAFEOGIAF = BPNAMLNEDMJ.JHNKHMMCCOJ;
	}

	private bool ICFFHLCGGLG()
	{
		if (Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.LobbyEvent) && MonoSingleton<LobbyHelper>.IMEHFOJFKKB.curThemeMode == LINLGPJHBJL.Normal && !MonoSingleton<LobbyHelper>.IMEHFOJFKKB.isHallScene)
		{
			return true;
		}
		return false;
	}

	private void CLGMAOJBGJD()
	{
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<AMOFIBNAOFO>(AFKDMDMGOAJ.MsgScLobbyPlantInfo, FBCDLNHMFNM);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<DFJJCJIEFOF>(AFKDMDMGOAJ.MsgScLobbyPlantNew, CMAHNMMMNDA);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<MPFPGKLNEOG>(AFKDMDMGOAJ.MsgScLobbyPlantWater, LBKMJLLHLBM);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<DFOMGCNHBLF>(AFKDMDMGOAJ.MsgScLobbyPlantAcce, EPEAEHGBKLI);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<KIODAPOBNGD>(AFKDMDMGOAJ.MsgScLobbyPlantPick, PNAIOPGKJJA);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<HABEMPHHGCO>(AFKDMDMGOAJ.MsgScLobbyPlantDig, HPJJOACKOMN);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<NFPPGADOEBC>(AFKDMDMGOAJ.MsgScLobbyPlantRescue, LIELOJONKOH);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<DCMHCMMBGIJ>(AFKDMDMGOAJ.MsgScLobbyPlantInvite, CPGOEMNNMOC);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<KINECLPFNEE>(AFKDMDMGOAJ.MsgScLobbyPlantSetPoint, IGBJLJFBLNB);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<EKHLFCEDFJM>(AFKDMDMGOAJ.MsgScLobbyPlantDress, NMDICANCCBB);
	}

	[KLHOELNDKEP]
	public void MMFDJPHMCIL(uint PKKBGPMCCOA, uint OFJABDAKEHP)
	{
		DHBPGOFNMLF(PKKBGPMCCOA, OFJABDAKEHP, new RepeatedField<uint>());
	}

	public void KJPIHMMJCPC()
	{
		JMNAFAJPADO.Clear();
	}

	private void JEDJGIFPADJ(DNJBEJGCEKM DKMPBDOFJNA)
	{
		LoggerHelper.Info("[LobbyPartyMission] [Node] OnLobbyPartyPhotoEnd！！");
		if (DKMPBDOFJNA.NGKDJOAJPGD != null)
		{
			uint lCOENBNFJBE = (DKMPBDOFJNA.NGKDJOAJPGD as HDJNJNKEFCE)?.OMLLHNECHED ?? 0;
			if (AHDPAHGJGJH && !Singleton<BNCAOIBMLMO>.Instance.CPJGDLIENFE)
			{
				Singleton<ELCLECKEIGP>.Instance.LBLPAHDFGHO(lCOENBNFJBE);
				PNMGBEFBAED();
			}
			else if (IIFGOEHAMLF && !Singleton<BNCAOIBMLMO>.Instance.CPJGDLIENFE)
			{
				Singleton<ELCLECKEIGP>.Instance.LBLPAHDFGHO(lCOENBNFJBE);
				JFGOMGAOJAH();
			}
		}
	}

	public bool HJIIMBKNKAO(uint PKKBGPMCCOA)
	{
		PGHHLLCJJJH dataById = LKPKEOCIFAI.EBBBJOHEIII.GetDataById(PKKBGPMCCOA);
		if (dataById == null)
		{
			LoggerHelper.Error($"[LobbyPartyMission] [NetCmdLobbyData] IsCurrentParty partyId: {PKKBGPMCCOA} config not found.");
			return false;
		}
		if (!new LobbyPartyStartChecker().PKKKNNGKGGD(dataById.NJDNNCLCLDD))
		{
			return false;
		}
		return true;
	}

	public bool LMMGEHEBNBH(uint FHHBKGNOLLD = 0u, List<uint> OFEPHGOECCH = null)
	{
		if (OKGGAIJMDKK == 0)
		{
			return false;
		}
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		IHPLEAGEJKA dataById = LKPKEOCIFAI.DKDEFNCLJFH.GetDataById(OKGGAIJMDKK);
		if (dataById == null)
		{
			return false;
		}
		foreach (uint item in dataById.NCJEBBJBGDG)
		{
			if (FHHBKGNOLLD != 0)
			{
				BLNKNFCEFFF dataById2 = LKPKEOCIFAI.LIHEEJDFDOG.GetDataById(item);
				if (dataById2 == null || dataById2.AIDMMIOOJHD != FHHBKGNOLLD)
				{
					continue;
				}
			}
			num2++;
			JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP jDHFDOCGBMJ = JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.FitnessGame;
			PNJFNFMIEAA pNJFNFMIEAA = Singleton<JIOGEJPBIEP>.Instance.LEALLLBDBLN(jDHFDOCGBMJ, item);
			if (pNJFNFMIEAA != PNJFNFMIEAA.NotComplete)
			{
				num3++;
			}
			if (pNJFNFMIEAA == PNJFNFMIEAA.CanReceive)
			{
				OFEPHGOECCH?.Add(item);
				num++;
			}
		}
		bool flag = num > 0;
		bool flag2 = FHHBKGNOLLD == 0 && num3 >= num2 && !NJNIJIJJNBH();
		return flag | flag2;
	}

	private void JNFCIPFEFAN(KHDKJCKEFAC BPNAMLNEDMJ)
	{
		if (BPNAMLNEDMJ.EIICMOHLGHK != null && COGPIMLPFAB.TryGetValue(BPNAMLNEDMJ.EIICMOHLGHK.HFECNFHCGGM, out var value))
		{
			value.IGEOKNILOCF = true;
			if (value.OENBIMHBMAG == 2)
			{
				HFAKIEBDBAO = BPNAMLNEDMJ.EIICMOHLGHK.HFECNFHCGGM;
			}
		}
	}

	public bool MBHIACBCHMG()
	{
		if (OKGGAIJMDKK == 0)
		{
			return false;
		}
		uint num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		if (IFJJKBIAPBP <= num)
		{
			return num <= ENJLJJHIAMP;
		}
		return false;
	}

	public RepeatedField<uint> APAGCCFHDAB(uint FGGOFDJBDKM = 0u)
	{
		RepeatedField<uint> repeatedField = new RepeatedField<uint>();
		foreach (KeyValuePair<uint, List<JNJGMKLLICE>> item in JMMPKEOIJGL)
		{
			if (FGGOFDJBDKM != 0 && FGGOFDJBDKM == item.Key)
			{
				continue;
			}
			foreach (JNJGMKLLICE item2 in item.Value)
			{
				repeatedField.Add(item2.EJNJEKKMDMC);
			}
		}
		if (FGGOFDJBDKM != 0)
		{
			foreach (JNJGMKLLICE item3 in MonoSingleton<LobbyHelper>.IMEHFOJFKKB.RoomMgr.KBLAJDFGNLJ(FGGOFDJBDKM))
			{
				repeatedField.Add(item3.EJNJEKKMDMC);
			}
		}
		return repeatedField;
	}

	private void AEPDAIDKPIC()
	{
		foreach (BaseLobbyEvent item in KAALFCONENL.Events.Where((BaseLobbyEvent e) => e.Status == IELHAICHKBE.Triggered || e.Status == IELHAICHKBE.Running || e.Status == IELHAICHKBE.Reseted || e.Status == IELHAICHKBE.Interrupt).ToList())
		{
			item.EPAEMFLAKDN();
		}
	}

	public int KIBLJDONEGB(uint GLMHFKJLMDP)
	{
		IOHELFPGPFO.TryGetValue(GLMHFKJLMDP, out var value);
		return value;
	}

	public void EKDDEOBGFKM(int DLENGHKMLKF, Action PJOEPJLIBJB = null)
	{
		OMJFGPGDCGH CS_0024_003C_003E8__locals24 = new OMJFGPGDCGH();
		CS_0024_003C_003E8__locals24._003C_003E4__this = this;
		CS_0024_003C_003E8__locals24.schemeId = DLENGHKMLKF;
		CS_0024_003C_003E8__locals24.cb = PJOEPJLIBJB;
		CS_0024_003C_003E8__locals24.currScheme = IIAILGEBOAC();
		ANPEJKABBJA value = BNBIEELLEML.MNCMHKPLCMO(MLHEDPBAPIM());
		AOBFACAPPDM.set_Item(CS_0024_003C_003E8__locals24.schemeId - 1, value);
		ANALOEFAKAO aNALOEFAKAO = new ANALOEFAKAO();
		CS_0024_003C_003E8__locals24.scheme = HCLIMEBBCLJ(CS_0024_003C_003E8__locals24.schemeId);
		aNALOEFAKAO.PMKJECNDEND = (uint)CS_0024_003C_003E8__locals24.schemeId;
		aNALOEFAKAO.ICGDDBANGMJ = ByteString.FromBase64(KGNOGECHPBE(CS_0024_003C_003E8__locals24.currScheme.OMLJOLDNBOE));
		aNALOEFAKAO.MOLMKCBPIAH = CS_0024_003C_003E8__locals24.scheme?.LOFOELMBDBM ?? "";
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(aNALOEFAKAO, (int no) =>
		{
			if (no == -1000001)
			{
				if (CS_0024_003C_003E8__locals24._003C_003E4__this.HCLIMEBBCLJ(CS_0024_003C_003E8__locals24.schemeId) == null)
				{
					CS_0024_003C_003E8__locals24._003C_003E4__this.MGGJEEADLFK.Add(CS_0024_003C_003E8__locals24.schemeId, new NOJDEJBIAGE());
					CS_0024_003C_003E8__locals24._003C_003E4__this.MGGJEEADLFK.get_Item(CS_0024_003C_003E8__locals24.schemeId).DLENGHKMLKF = CS_0024_003C_003E8__locals24.schemeId;
				}
				CS_0024_003C_003E8__locals24._003C_003E4__this.HCLIMEBBCLJ(CS_0024_003C_003E8__locals24.schemeId).LLNFGHDDKGK(CS_0024_003C_003E8__locals24.currScheme.OMLJOLDNBOE);
				CS_0024_003C_003E8__locals24._003C_003E4__this.HCLIMEBBCLJ(CS_0024_003C_003E8__locals24.schemeId).MHCBHMHCEJC(CS_0024_003C_003E8__locals24.scheme?.LOFOELMBDBM ?? "");
				CS_0024_003C_003E8__locals24.cb?.Invoke();
			}
		});
	}

	public void EOBFNPOFLIG(FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		COBAFNNINDK dKMPBDOFJNA = new COBAFNNINDK();
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, JJKNCOLEFOO);
	}

	public List<uint> KHCDMBADBCC(uint KANBFHACCCK)
	{
		List<uint> list = new List<uint>();
		OJDEJMLFBJN dataById = LKPKEOCIFAI.OMFGPANNOFJ.GetDataById(KANBFHACCCK);
		if (dataById != null)
		{
			list.AddRange(dataById.NBDEMEMMCEN);
		}
		return list;
	}

	public void CBBFOIAJDEK(uint AKLDKDNDKIP, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		if (EBLCDFNCHOG())
		{
			GOJEAKILHLK gOJEAKILHLK = new GOJEAKILHLK();
			gOJEAKILHLK.NLCEOGLCJCH = DAECCEJLGBO.LobbyGamTypeButtGame;
			gOJEAKILHLK.JPHPEOHJEFE = new EGLBGLEHHDF
			{
				NLCEOGLCJCH = HAIFNCGEELM.Normal,
				CNOHJEEMEFI = HADLJHNHFNC,
				GICFPAGICGE = AKLDKDNDKIP
			};
			Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(gOJEAKILHLK, JJKNCOLEFOO);
		}
	}

	public string MLLKJAFEBCF(BBPACABGNMM FCMKJABEDAA)
	{
		return FCMKJABEDAA switch
		{
			BBPACABGNMM.Punch => HOMJKCMHFCE.OEFJKLGKDEC((int)LKPKEOCIFAI.GFADLEJGFHI.FOMCKIJNIKP), 
			BBPACABGNMM.Bench => HOMJKCMHFCE.OEFJKLGKDEC((int)LKPKEOCIFAI.GFADLEJGFHI.ODAFNBJNBKB), 
			BBPACABGNMM.Treadmill => HOMJKCMHFCE.OEFJKLGKDEC((int)LKPKEOCIFAI.GFADLEJGFHI.DOJIPIJHOHB), 
			_ => string.Empty, 
		};
	}

	private void OJNGOICPEHJ(uint LCOENBNFJBE, Action LBMGENDDBAI)
	{
		PKGLJCHPEOL pKGLJCHPEOL = new PKGLJCHPEOL();
		pKGLJCHPEOL.callBack = LBMGENDDBAI;
		KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF mCCHHLJGDBF = Singleton<KOOODOBOGBA>.Instance.LLBFHOCCPKL();
		pKGLJCHPEOL.uiLobbyMainPanel = mCCHHLJGDBF as MLICAFOJDLO;
		pKGLJCHPEOL.uiLobbyMainPanel.NJDELDOMAME(JMIBAFKJDJF: false);
		IPBKBCBBFKC dataById = LKPKEOCIFAI.BKAOPPINNMM.GetDataById(LCOENBNFJBE);
		List<uint> list = (from s in dataById.GKDNIPBPBFM.Split(':')
			select s.KBPCOLMMOPB()).ToList();
		if (dataById.MEOBLINMHAE != 7 || list.Count != 2)
		{
			return;
		}
		JBDDOEOBDBG CS_0024_003C_003E8__locals11 = new JBDDOEOBDBG();
		CS_0024_003C_003E8__locals11.CS_0024_003C_003E8__locals1 = pKGLJCHPEOL;
		uint num = list.get_Item(1);
		CS_0024_003C_003E8__locals11.partData = LKPKEOCIFAI.HBCIGLLEPJB.GetDataById(num);
		CS_0024_003C_003E8__locals11.CS_0024_003C_003E8__locals1.uiLobbyMainPanel.DLODMMBEMDK(NGADOECMJMP: false);
		CS_0024_003C_003E8__locals11.count = CS_0024_003C_003E8__locals11.partData.EMFLAKIJLKP.Count;
		foreach (uint item in CS_0024_003C_003E8__locals11.partData.EMFLAKIJLKP)
		{
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FurnitureMgr.IEIAFCGFBHG(item).DLFMFHKOPDO.LMLELCEIMCF(() =>
			{
				CS_0024_003C_003E8__locals11.count--;
				if (CS_0024_003C_003E8__locals11.count <= 0)
				{
					CS_0024_003C_003E8__locals11.CS_0024_003C_003E8__locals1.uiLobbyMainPanel.DLODMMBEMDK(NGADOECMJMP: true);
					CS_0024_003C_003E8__locals11.CS_0024_003C_003E8__locals1.callBack?.Invoke();
					foreach (uint item2 in CS_0024_003C_003E8__locals11.partData.EMFLAKIJLKP)
					{
						Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.UpdateFurniture, null, item2);
					}
				}
			});
		}
	}

	public void ABLJGHADDGJ(uint AICMEPIPLBN, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		IDJNOKFIAHF dKMPBDOFJNA = new IDJNOKFIAHF
		{
			HFECNFHCGGM = AICMEPIPLBN
		};
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, JJKNCOLEFOO);
	}

	public void DGEHHNNBLEG(uint EBIKBKEKOHI)
	{
		GameSettingConfig.SetInt($"{Singleton<AccountNetCmdHandler>.Instance.GetUID()}_lobby_event_hint_displayed_{EBIKBKEKOHI}", 1);
	}

	public EKFEIILACBC KOILPEHMBJO()
	{
		uint num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		IFGMHAGOFKL dataById = LKPKEOCIFAI.LBFNJFCOEKB.GetDataById(803L);
		if (dataById != null)
		{
			foreach (uint item in dataById.OOHGMMINDGJ)
			{
				EKFEIILACBC dataById2 = LKPKEOCIFAI.DPGMMJLMJDK.GetDataById(item);
				if (dataById2.ACFFDNHHDGH <= num && num <= dataById2.GINCOJIAGKC)
				{
					return dataById2;
				}
			}
		}
		return null;
	}

	public static string KGNOGECHPBE(string JJHIEGJDPCP)
	{
		return JJHIEGJDPCP.Substring("LS:".Length, JJHIEGJDPCP.Length - "LS:".Length);
	}

	public void EHAIEGEJKJN(uint AICMEPIPLBN, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		ENIKKIPDGLD eNIKKIPDGLD = new ENIKKIPDGLD();
		eNIKKIPDGLD.GMNOFFPKLPG.Add(AICMEPIPLBN);
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(eNIKKIPDGLD, JJKNCOLEFOO);
	}

	public void KPEBNKACDCE(uint EBIKBKEKOHI, uint PLDBNLIKDNC)
	{
		CJLFEKENKIN cJLFEKENKIN = new CJLFEKENKIN();
		cJLFEKENKIN.EGMMPPMFOHG = EBIKBKEKOHI;
		cJLFEKENKIN.HNMCGDEECBM = PLDBNLIKDNC;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(cJLFEKENKIN);
	}

	public bool PHBPEOIHKGI()
	{
		return EGKECOKDFDE();
	}

	public bool FKJLAPLIIHM(uint ANMNDKFBGLL)
	{
		if (ANMNDKFBGLL == 0)
		{
			return true;
		}
		CONDFODNIPL dataById = LKPKEOCIFAI.HENHKMNDKJH.GetDataById(ANMNDKFBGLL);
		if (dataById != null && dataById.HFECNFHCGGM != 0)
		{
			return Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(dataById.HFECNFHCGGM, 0L) > 0;
		}
		IHDMGCPOKLN dataById2 = LKPKEOCIFAI.IGOLFCOGOJG.GetDataById(dataById?.EBGDFPKGDBA ?? 0);
		if (dataById2 == null)
		{
			return false;
		}
		return Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(dataById2.HFECNFHCGGM, 0L) > 0;
	}

	public static uint BNFCCKMOAOF(uint PIEEOCAEEPN)
	{
		return LKPKEOCIFAI.EIFIJOAHBNO.GetDataById(PIEEOCAEEPN, ignoreEmpty: true)?.PKIOIDKPECP ?? LKPKEOCIFAI.AKFPNKIJMND.GetDataById(PIEEOCAEEPN).PKIOIDKPECP;
	}

	private void EJEHCHKMNOE(ICBOHNNNDAG CBJNHMPKKCN)
	{
		KLHBIMPMBNC();
		IMPHIKGPAIN(CBJNHMPKKCN);
	}

	public JGBLHODACKO PELKHLFDPAE(List<uint> JBPKMAAEGDH)
	{
		List<uint> list = JBPKMAAEGDH.OrderBy((uint x) => x).ToList();
		List<uint> list2 = new List<uint>();
		for (int num = list.Count - 1; num >= 0; num--)
		{
			uint num2 = list.get_Item(num);
			if (LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(num2).NLCEOGLCJCH == 172)
			{
				list2.Add(num2);
				list.RemoveAt(num);
			}
		}
		LKPKEOCIFAI.KKMJBCFFNOM.ForcePreLoadAll();
		foreach (JGBLHODACKO item in LKPKEOCIFAI.KKMJBCFFNOM.GetList())
		{
			RepeatedField<uint> repeatedField = item.KBDANJBLDEE;
			repeatedField.Sort();
			if (repeatedField.Count != list.Count)
			{
				continue;
			}
			bool flag = true;
			for (int num3 = 0; num3 < repeatedField.Count; num3++)
			{
				uint num4 = repeatedField[num3];
				uint num5 = list.get_Item(num3);
				if (num4 != num5)
				{
					flag = false;
				}
			}
			if (!flag)
			{
				continue;
			}
			GPLIILIHENO dataById = LKPKEOCIFAI.JLIIKACHLGF.GetDataById(item.HFECNFHCGGM);
			if (LKPKEOCIFAI.LEHABKBAFEO.GetDataById(dataById.CGPBKDAGEHO).KAMEGJIFELG && list2.Count > 0)
			{
				return null;
			}
			foreach (uint item2 in list2)
			{
				if (LKPKEOCIFAI.PHPCAAFLICK.GetDataById(item2).KHCLLNAPLNJ.Contains(item.HFECNFHCGGM))
				{
					return null;
				}
			}
			if (APCMODMOLHD.Contains(item.HFECNFHCGGM))
			{
				return null;
			}
			return item;
		}
		return null;
	}

	private void PPCCDMAIMKK()
	{
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<ICBOHNNNDAG>(AFKDMDMGOAJ.MsgScLobbyGetCafeInfo, EJEHCHKMNOE);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<JFKNJGBKNNF>(AFKDMDMGOAJ.MsgScLobbyCafeUpgrade, MODHFIIDDFC);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<CNNKBEGLDLG>(AFKDMDMGOAJ.MsgScLobbyCafeCoffeeUpgrade, KMOEAMICLNL);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<JMIECDLGBGF>(AFKDMDMGOAJ.MsgScLobbyCafeUnlockSpCoffee, DFJDGLKFMMJ);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<IANAEJIGIOH>(AFKDMDMGOAJ.MsgScLobbyCafeMakeCoffee, DLGOEKDBGPF);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<HJJKEGOBLMK>(AFKDMDMGOAJ.MsgScLobbyCoffeetalkChoice, JMBOHMBKJAN);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<OKHLHPLGODF>(AFKDMDMGOAJ.MsgScLobbyCafeFavourite, OAKPFJKOLFM);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<JNOMHMBKJOK>(AFKDMDMGOAJ.MsgScLobbyCoffeeBuffRefresh, AEINDLIAPBD);
	}

	private void BDMOEGHEDFD()
	{
		Singleton<MessageSystemEx>.Instance.AddListener(BCEMBMPDFGJ.OnAvg3DFinalEnd, IHLDELEEGNP);
		Singleton<MessageSystemEx>.Instance.AddListener(BEPKGMHGKDF.PartyNodeBattleEnd, LHKGICMEMMO);
		Singleton<MessageSystemEx>.Instance.AddListener(BEPKGMHGKDF.PartyInteractItemFadeInEnd, LCMEKANJMEB);
		Singleton<MessageSystemEx>.Instance.AddListener(BEPKGMHGKDF.ChangeAnimaDoor, PPNBBKEFDOB);
		Singleton<MessageSystemEx>.Instance.AddListener(BEPKGMHGKDF.PartyInteractPhotoComplete, JEDJGIFPADJ);
		Singleton<MessageSystemEx>.Instance.AddListener(BEPKGMHGKDF.PartyUnlockFurniture, POFFFDHCHFC);
		Singleton<MessageSystemEx>.Instance.AddListener(BEPKGMHGKDF.PartyOpenDoor, LMHJCOCCPJD);
	}

	public MapField<ulong, uint> MPKIFBNKHCE(uint FGGOFDJBDKM = 0u)
	{
		MapField<ulong, uint> mapField = new MapField<ulong, uint>();
		foreach (KeyValuePair<uint, List<KGKELGJCHDC>> item in ADMGNMCCHIE)
		{
			if (FGGOFDJBDKM != 0 && FGGOFDJBDKM == item.Key)
			{
				continue;
			}
			foreach (KGKELGJCHDC item2 in item.Value)
			{
				mapField.Add(item2.HOHEFNPLCLH, item2.EJNJEKKMDMC);
			}
		}
		if (FGGOFDJBDKM != 0)
		{
			foreach (KGKELGJCHDC item3 in MonoSingleton<LobbyHelper>.IMEHFOJFKKB.RoomMgr.OGFCAMCKKPF(FGGOFDJBDKM))
			{
				mapField.Add(item3.HOHEFNPLCLH, item3.EJNJEKKMDMC);
			}
		}
		return mapField;
	}

	public uint FDBEKJBFDGB(AKDIIHABLOL PAPJDGEPNMB)
	{
		if (OKGGAIJMDKK == 0)
		{
			return 0u;
		}
		NGKKDGMEDHC dataById = LKPKEOCIFAI.KNONNLCMMDK.GetDataById(OKGGAIJMDKK);
		if (dataById == null)
		{
			return 0u;
		}
		return PAPJDGEPNMB switch
		{
			AKDIIHABLOL.Entry => dataById.LIEKHNPPHCP, 
			AKDIIHABLOL.Finish => dataById.KNBGJGFKEOM, 
			_ => 0u, 
		};
	}

	public bool PNLJICBNFMO()
	{
		uint num = Singleton<KCCEOAPFOEH>.Instance.CBPPKGOOKKL;
		if (!OHOIJMOCHMP)
		{
			uint num2 = LKPKEOCIFAI.LKIOOPGAHFC.GetDataById(NIHEDHBBFOA + 1).OGCAPAPBEFE;
			return num >= num2;
		}
		return false;
	}

	private void ILEHPBAHNED(APNBJHAGKLP BPNAMLNEDMJ)
	{
		NIOKOLMKADE.set_Item(BPNAMLNEDMJ.NIGNAOPNOIE, BPNAMLNEDMJ.CBLHHMLLKCE);
	}

	private void IMACHOCDEMG(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (DKMPBDOFJNA != null && DKMPBDOFJNA.NGKDJOAJPGD != null && DKMPBDOFJNA.NGKDJOAJPGD is uint)
		{
			uint num = (uint)DKMPBDOFJNA.NGKDJOAJPGD;
			if (num != 0 && num == 44001)
			{
				NDEFMOFJDJL();
				Singleton<KCCEOAPFOEH>.Instance.LGHGCLJBOGO();
			}
		}
	}

	private void DFJDGLKFMMJ(JMIECDLGBGF CBJNHMPKKCN)
	{
		if (NJCNJHBENLF.TryGetValue(CBJNHMPKKCN.NFFKJPBFJEF, out var value))
		{
			value.CJDBGAAANPA = false;
		}
		LKHFPGCABMD(HFGCHFIAHLA);
		LKHFPGCABMD(NAMHIFFPFHK);
	}

	public bool PBPOJAJCHNC(FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		return Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(new JODPGHKKBLE(), JJKNCOLEFOO) != 0;
	}

	public void BOHCCBJECKE(AKDIIHABLOL PAPJDGEPNMB, Action JJKNCOLEFOO = null)
	{
		uint num = FDBEKJBFDGB(PAPJDGEPNMB);
		if (LDFKILFNGJN(num))
		{
			JJKNCOLEFOO?.Invoke();
		}
		else if (PAPJDGEPNMB == AKDIIHABLOL.Finish && !PHBPEOIHKGI())
		{
			JJKNCOLEFOO?.Invoke();
		}
		else
		{
			APBCIGJPJPA(num, JJKNCOLEFOO);
		}
	}

	public bool IDNKIHNAPDD(uint PAPNJOHELJJ)
	{
		return GameSettingConfig.GetBool($"ButtGame_Stage_{Singleton<AccountNetCmdHandler>.Instance.GetUID()}_{HADLJHNHFNC}_{PAPNJOHELJJ}");
	}

	private void KAOFFHKDPPJ(INFPEFNEJMB HMNCHLGOCJC, uint DAGAKEGDGEA)
	{
		KEBCNIKEMDF dataById = LKPKEOCIFAI.MDFGFLKABEF.GetDataById(DAGAKEGDGEA);
		uint num = 0u;
		foreach (uint item in dataById.HLONONMPEDJ)
		{
			AOCNCHBALPK aOCNCHBALPK = new AOCNCHBALPK(item, HMNCHLGOCJC.MJBLFKOOPJB);
			num = aOCNCHBALPK.BBANDAPNOLB;
			HMNCHLGOCJC?.NFIHCIFAGCA(aOCNCHBALPK);
			HBHBEKIIKLE(aOCNCHBALPK, num);
		}
		foreach (AOCNCHBALPK value in HMNCHLGOCJC.PIONPJLJMGI.Values)
		{
			if (HMNCHLGOCJC.PIONPJLJMGI.ContainsKey(value.PPOPEMICMGO))
			{
				HMNCHLGOCJC.PIONPJLJMGI.get_Item(value.PPOPEMICMGO).MBPEKCKBCAC = value.PPOPEMICMGO;
			}
		}
	}

	public void CBOBGFJBHFE(FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		NLCLODLHDDL dKMPBDOFJNA = new NLCLODLHDDL();
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, JJKNCOLEFOO);
	}

	public JHGCJMHIIJA KFEGGCDOFAP(uint IMMJDDPMPDO)
	{
		if (!BJDHGMIPBOB.TryGetValue(IMMJDDPMPDO, out var value))
		{
			value = new JHGCJMHIIJA
			{
				EEIHHPDOLBF = IMMJDDPMPDO
			};
			BJDHGMIPBOB.set_Item(IMMJDDPMPDO, value);
		}
		return value;
	}

	public bool OFCNDAGGDOK(uint GCBENHIGDAP)
	{
		if (!HOMJKCMHFCE.LCKCNCHCODK(GCBENHIGDAP, HOMJKCMHFCE.AMIMOHLAOML.HandmadeWallPaper))
		{
			return false;
		}
		return LKPKEOCIFAI.KLEDGHPGDFA.GetDataById(GCBENHIGDAP, ignoreEmpty: true) != null;
	}

	private void HHGLKHACAFJ(EKLADIPPMBF BPNAMLNEDMJ)
	{
		foreach (KeyValuePair<uint, EKLADIPPMBF.GHFDBJAHACI.EHJLJKPNIHD> item in BPNAMLNEDMJ.PMFOKLJLHIE)
		{
			KKJBLDNKJFL.set_Item(item.Key, item.Value);
		}
		foreach (KeyValuePair<uint, EKLADIPPMBF.GHFDBJAHACI.NNMAKNHDBOA> item2 in BPNAMLNEDMJ.GGELGNPIKNO)
		{
			OENIPGMBOKB.set_Item(item2.Key, item2.Value);
		}
	}

	private void OOIBDAEOAPP()
	{
		Singleton<EDKIFPKEJCF>.Instance.HBADCEFODGB("Main/Lobby/PartyPlotEntrance/MultiPersion", FKFMFMJILNF);
		Singleton<EDKIFPKEJCF>.Instance.HBADCEFODGB("Main/Lobby/PartyPlotEntrance/Party", PMOBFIOEEKK);
		Singleton<EDKIFPKEJCF>.Instance.HBADCEFODGB("Main/Lobby/PartyPlotEntrance/Care", KFBHMFKFPKA);
		for (int i = 0; i < KNOIGBGHNAJ.Count; i++)
		{
			AOIIIFKHGAK CS_0024_003C_003E8__locals4 = new AOIIIFKHGAK();
			CS_0024_003C_003E8__locals4._003C_003E4__this = this;
			CS_0024_003C_003E8__locals4.topType = KNOIGBGHNAJ.get_Item(i);
			Singleton<EDKIFPKEJCF>.Instance.HBADCEFODGB(DIMDDAKHCEB.HMMECJOIDJG(KNOIGBGHNAJ.get_Item(i)), (MFIGHDBBMCJ _) => CS_0024_003C_003E8__locals4._003C_003E4__this.KAAKILGBKAA(CS_0024_003C_003E8__locals4.topType));
		}
	}

	public static string MEFDAFAJEGN(ByteString IMAABEPJCKI)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		checked
		{
			_ = /*Error near IL_0003: Stack underflow*/- /*Error near IL_0003: Stack underflow*/;
			/*Error near IL_0003: Unknown opcode: 0xC0*/;
		}
	}

	public bool OJIPNCBFBGC()
	{
		if (MBBPPKDJBKD == null)
		{
			return true;
		}
		return MBBPPKDJBKD.DFFGJGECAGO;
	}

	private void FBCDLNHMFNM(AMOFIBNAOFO IHIJNGMLPPK)
	{
		MDKMJFGKKPK = IHIJNGMLPPK.GNFCOGGNDKE;
		LLFNBHIJBHP = MDKMJFGKKPK.IDCDOBMGOKG;
	}

	private void CMAHNMMMNDA(DFJJCJIEFOF IHIJNGMLPPK)
	{
		MDKMJFGKKPK = IHIJNGMLPPK.GNFCOGGNDKE;
	}

	public static string JFPJMANMMCD(List<uint> DMLAAAJAFLL)
	{
		List<byte> list = new List<byte>();
		for (int i = 0; i < DMLAAAJAFLL.Count; i++)
		{
			list.AddRange(BitConverter.GetBytes(DMLAAAJAFLL.get_Item(i)));
		}
		byte[] inArray;
		using (MemoryStream memoryStream = new MemoryStream())
		{
			using (ZipOutputStream zipOutputStream = new ZipOutputStream(memoryStream))
			{
				zipOutputStream.SetLevel(9);
				ZipEntry entry = new ZipEntry("entry")
				{
					DateTime = DateTime.Now
				};
				zipOutputStream.PutNextEntry(entry);
				zipOutputStream.Write(list.ToArray(), 0, list.Count);
				zipOutputStream.CloseEntry();
			}
			inArray = memoryStream.ToArray();
		}
		return Convert.ToBase64String(inArray);
	}

	public int CMHIDIINCPK(uint KOKKEMABOMA)
	{
		int result = 0;
		OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(KOKKEMABOMA);
		if (dataById.PAPJDGEPNMB == 164)
		{
			IHDMGCPOKLN dataById2 = LKPKEOCIFAI.IGOLFCOGOJG.GetDataById(dataById.FJOHFBDLKDH[0]);
			if (dataById2.EMLOALDLNFJ != 0)
			{
				dataById2 = LKPKEOCIFAI.IGOLFCOGOJG.GetDataById(dataById2.EMLOALDLNFJ);
			}
			result = (int)dataById2.GOLBJICPKEE;
		}
		else if (dataById.PAPJDGEPNMB == 161)
		{
			CONDFODNIPL dataById3 = LKPKEOCIFAI.HENHKMNDKJH.GetDataById(dataById.FJOHFBDLKDH[0]);
			if (dataById3.GOLBJICPKEE == 0)
			{
				if (dataById3.ICHENGEAMGJ != 0)
				{
					result = (int)LKPKEOCIFAI.AKFPNKIJMND.GetDataById(dataById3.LEJCBAAFINL).GOLBJICPKEE;
				}
				else
				{
					dataById3 = LKPKEOCIFAI.HENHKMNDKJH.GetDataById(dataById3.PHKLLBNJFEF);
					result = (int)dataById3.GOLBJICPKEE;
				}
			}
			else
			{
				result = (int)dataById3.GOLBJICPKEE;
			}
		}
		else if (dataById.PAPJDGEPNMB == 169)
		{
			result = (int)LKPKEOCIFAI.AKFPNKIJMND.GetDataById(dataById.FJOHFBDLKDH[0]).GOLBJICPKEE;
		}
		return result;
	}

	public void MIOMKGDAFMA(uint FCPGFIFHLFO)
	{
		LEHLFIHMDPK dataById = LKPKEOCIFAI.AKFPNKIJMND.GetDataById(FCPGFIFHLFO, ignoreEmpty: true);
		if (dataById == null || dataById.CICBJAGANKJ == 0 || Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(dataById.CICBJAGANKJ, 0L) > 0)
		{
			GameSettingConfig.SetInt(Singleton<AccountNetCmdHandler>.Instance.GetUID() + NEHNHAKBBHB.JGKEMBOIDEM + FCPGFIFHLFO, 1);
		}
	}

	public void HHGHHKIFMMK(FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		if (!Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.Lobby))
		{
			JJKNCOLEFOO?.Invoke(-1000002);
			return;
		}
		GACAEDPOPEP dKMPBDOFJNA = new GACAEDPOPEP();
		if (Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, JJKNCOLEFOO) == 0)
		{
			JJKNCOLEFOO?.Invoke(-1000002);
		}
		EIIHFHAJMCL();
	}

	public void ILPCLNHKGPD(uint GLMHFKJLMDP, uint JACONMNICNN, uint JFFCBKFJCGF, FPMEMJGMAJF JJKNCOLEFOO = null, bool HNDLIBMKPFL = false)
	{
		GJCHEAHKGBH CS_0024_003C_003E8__locals22 = new GJCHEAHKGBH();
		CS_0024_003C_003E8__locals22.gunId = GLMHFKJLMDP;
		CS_0024_003C_003E8__locals22.clothesId = JACONMNICNN;
		CS_0024_003C_003E8__locals22.costumeParts = JFFCBKFJCGF;
		CS_0024_003C_003E8__locals22.callback = JJKNCOLEFOO;
		CS_0024_003C_003E8__locals22._003C_003E4__this = this;
		if (!MLGNCCODGOO(CS_0024_003C_003E8__locals22.gunId, CS_0024_003C_003E8__locals22.clothesId, CS_0024_003C_003E8__locals22.costumeParts))
		{
			LoggerHelper.Error($"大休息室切换人形皮肤失败，gunId：{CS_0024_003C_003E8__locals22.gunId}，clothesId：{CS_0024_003C_003E8__locals22.clothesId}");
			CS_0024_003C_003E8__locals22.callback?.Invoke(-2999999);
			return;
		}
		EHEHJKIOJHM eHEHJKIOJHM = new EHEHJKIOJHM();
		if (HNDLIBMKPFL)
		{
			eHEHJKIOJHM.OMPKIALFHKL = Singleton<JPNCPBHPNLA>.Instance.IGDDKNFGGNP(CS_0024_003C_003E8__locals22.gunId).get_Item(0);
		}
		else
		{
			eHEHJKIOJHM.OMPKIALFHKL = CS_0024_003C_003E8__locals22.gunId;
		}
		eHEHJKIOJHM.DJJLILLNKDF = CS_0024_003C_003E8__locals22.clothesId;
		eHEHJKIOJHM.NBJEJPIKNFM = CS_0024_003C_003E8__locals22.costumeParts;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(eHEHJKIOJHM, (int no) =>
		{
			if (no == -1000001)
			{
				Singleton<FHBNACNALEO>.Instance.BJLDIKGPLIC = true;
				Singleton<FHBNACNALEO>.Instance.FGJAGHNHGIF(CS_0024_003C_003E8__locals22.gunId, CS_0024_003C_003E8__locals22.clothesId, CS_0024_003C_003E8__locals22.costumeParts);
				CS_0024_003C_003E8__locals22.callback?.Invoke(no);
				Singleton<MessageSystemEx>.Instance.SendMessage(41504u, CS_0024_003C_003E8__locals22._003C_003E4__this, new LNLBGHFDECJ
				{
					OMPKIALFHKL = CS_0024_003C_003E8__locals22.gunId,
					BLKCHHCFJLD = CS_0024_003C_003E8__locals22.costumeParts
				});
			}
		});
	}

	public RepeatedField<NKONNFBHNPD> NIOLMNACBJE(uint FGGOFDJBDKM = 0u)
	{
		RepeatedField<NKONNFBHNPD> repeatedField = new RepeatedField<NKONNFBHNPD>();
		foreach (KeyValuePair<uint, List<FFOKLPLMDBJ>> item in DNMJLHPDNFA)
		{
			if (FGGOFDJBDKM != 0 && FGGOFDJBDKM == item.Key)
			{
				continue;
			}
			foreach (FFOKLPLMDBJ item2 in item.Value)
			{
				repeatedField.Add(item2.EJNJEKKMDMC);
			}
		}
		if (FGGOFDJBDKM != 0)
		{
			foreach (FFOKLPLMDBJ item3 in MonoSingleton<LobbyHelper>.IMEHFOJFKKB.RoomMgr.DPBENOCFOBB(FGGOFDJBDKM))
			{
				repeatedField.Add(item3.EJNJEKKMDMC);
			}
		}
		return repeatedField;
	}

	public List<uint> BHFDAJOBBOF()
	{
		List<uint> list = new List<uint>();
		foreach (KeyValuePair<uint, INFPEFNEJMB> item in PKCBINGLDLA)
		{
			if (item.Value.PJAPBDKPKHC)
			{
				list.Add(item.Key);
			}
		}
		return list;
	}

	public void GOKDOHAMPCK(Dictionary<uint, int> PKLKEAKBAFM, HashSet<uint> BDOILONBCEL, uint OGEMBDIMKJF)
	{
		foreach (KeyValuePair<uint, Dictionary<uint, HGOCGFLJGEH>> item in MJHMAAIMLDN)
		{
			if (item.Key == OGEMBDIMKJF)
			{
				continue;
			}
			foreach (HGOCGFLJGEH value in item.Value.Values)
			{
				if (value.IOFIAEPHKGL != 0 || Singleton<JAFOLEPKFME>.Instance.AKBCPHFDMFM(item.Key, value.FGCKOBMEKBH) || value.DIFPDBHBDAA == 0)
				{
					continue;
				}
				uint dIFPDBHBDAA = value.DIFPDBHBDAA;
				if (JANFHEFGGPD(dIFPDBHBDAA))
				{
					if (!PKLKEAKBAFM.ContainsKey(dIFPDBHBDAA))
					{
						PKLKEAKBAFM.set_Item(dIFPDBHBDAA, Singleton<EEDEOLNDCFF>.Instance.LGGMKEAIIDB(CHHIPDJJENF(dIFPDBHBDAA), MDNIILLFDAD: false, 0L));
					}
					PKLKEAKBAFM.get_Item(dIFPDBHBDAA)--;
					BDOILONBCEL?.Add(dIFPDBHBDAA);
				}
			}
		}
	}

	private void OGMOPLIADHK(FOPCCKBGNGJ CBJNHMPKKCN)
	{
		foreach (uint item in CBJNHMPKKCN.JAPKGJOGGIM)
		{
			if (BMANFCANKEG.ContainsKey(item))
			{
				BMANFCANKEG.Remove(item);
			}
			if (CPBNMFAKPBP() == item)
			{
				PEIPFPHIBEJ();
			}
		}
		GAMDNPKLKMK = CBJNHMPKKCN.PFJDPKLMFBG;
		NDADELHJKMG();
	}

	public void BDEECOFEAEL(uint GLMHFKJLMDP, uint GNLLDGGGEAG)
	{
		if (GLMHFKJLMDP == 0 || GNLLDGGGEAG == 0)
		{
			return;
		}
		foreach (NOIEPNFADMM item in new List<NOIEPNFADMM>(EMFGHAOPMNL))
		{
			if (item.PFGFLECNPJF == GLMHFKJLMDP && item.ELICMKOKKFL == GNLLDGGGEAG)
			{
				if (HNLDGOADFIB(item))
				{
					EMFGHAOPMNL.Remove(item);
					BKOOLFOJGHD.Remove(item);
					PGCDLFJOLEL.JLMFMPLFJFL("UnReadLobbyInteractIdKey" + item.IHCHOJFOAAJ, 3);
				}
				break;
			}
		}
	}

	public bool LJHHGGIOGCN(uint FCPGFIFHLFO)
	{
		LEHLFIHMDPK dataById = LKPKEOCIFAI.AKFPNKIJMND.GetDataById(FCPGFIFHLFO, ignoreEmpty: true);
		if (dataById != null && dataById.CICBJAGANKJ != 0 && Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(dataById.CICBJAGANKJ, 0L) <= 0)
		{
			return false;
		}
		return GameSettingConfig.GetInt(Singleton<AccountNetCmdHandler>.Instance.GetUID() + NEHNHAKBBHB.JGKEMBOIDEM + FCPGFIFHLFO) == 0;
	}

	private void PNAIOPGKJJA(KIODAPOBNGD IHIJNGMLPPK)
	{
		if (MDKMJFGKKPK.KDLGOFFHGDH == IHIJNGMLPPK.KFADGNCMBGM.KDLGOFFHGDH)
		{
			MDKMJFGKKPK.KDLGOFFHGDH = 0u;
			MDKMJFGKKPK.LDGIGHCJCIM = 0u;
		}
	}

	public List<DLCKIJMFIAL> OMLEPPEFCEI()
	{
		if (NFBEEBMJGGG == null)
		{
			NFBEEBMJGGG = new List<DLCKIJMFIAL>();
		}
		else
		{
			NFBEEBMJGGG.Clear();
		}
		if (JFAKHFNKKGD == null)
		{
			return NFBEEBMJGGG;
		}
		LFFGPNOPENI dataById = LKPKEOCIFAI.COOJJBMONPL.GetDataById(JFAKHFNKKGD.FIFDALEFCLO);
		if (dataById != null)
		{
			foreach (uint item in dataById.KJCIKGFCDEP)
			{
				DLCKIJMFIAL dLCKIJMFIAL = new DLCKIJMFIAL();
				dLCKIJMFIAL.OFKAECKPDPN = LKPKEOCIFAI.PEBEFNNLGOJ.GetDataById(item);
				IPCFDFNBLDJ dataById2 = LKPKEOCIFAI.PIFBIAHOOKG.GetDataById(dLCKIJMFIAL.OFKAECKPDPN.FDNFFLFHOKF);
				if (dataById2 != null)
				{
					dLCKIJMFIAL.HJAPNINMDFE = new List<MCHPIMHPNGB>();
					foreach (uint item2 in dataById2.OENEJHIJDPC)
					{
						MCHPIMHPNGB mCHPIMHPNGB = new MCHPIMHPNGB();
						mCHPIMHPNGB.PLIAKPIMEOB = LKPKEOCIFAI.FLIANNOCKBA.GetDataById(item2);
						mCHPIMHPNGB.BNNJGICMDMC = OCBPPEHODAH(item2);
						dLCKIJMFIAL.HJAPNINMDFE.Add(mCHPIMHPNGB);
					}
				}
				dLCKIJMFIAL.OGDBJFNOJBP = MMEBNDACJAJ(item);
				NFBEEBMJGGG.Add(dLCKIJMFIAL);
			}
		}
		return NFBEEBMJGGG;
	}

	public void NCPDOMKKCEB()
	{
		if (JEDMHNGBLEE == null)
		{
			KOOODOBOGBA.CEPFGOGEGON.EMKDEAHEJOG eMKDEAHEJOG = Singleton<KOOODOBOGBA>.Instance.NFACCGKJABF(LODPNJFOIBN.UILobbyPartyNetMaskDialog, 1) as KOOODOBOGBA.CEPFGOGEGON.EMKDEAHEJOG;
			JEDMHNGBLEE = eMKDEAHEJOG.GDFBCGBFABO;
		}
	}

	public void OKNFPCJGFCK()
	{
		KJDBJJLILGE.Clear();
		HAFPLPKFECL.Clear();
		FFHPCAIKGFO.Clear();
		KDAOBDCMGHP.Clear();
		PIICILCOPLD.Clear();
	}

	public JNJGMKLLICE PIKIHLEAHAE(uint MAPBNAFHLBB)
	{
		foreach (KeyValuePair<uint, List<JNJGMKLLICE>> item in JMMPKEOIJGL)
		{
			foreach (JNJGMKLLICE item2 in item.Value)
			{
				if (item2.NDOJOCLFNJM == MAPBNAFHLBB)
				{
					return item2;
				}
			}
		}
		return null;
	}

	public void AFDJCMKNFDI()
	{
		Singleton<MessageSystemEx>.Instance.AddListener(41600u, FHEHFHKMEEN);
		Singleton<MessageSystemEx>.Instance.AddListener(41601u, FHEHFHKMEEN);
		Singleton<MessageSystemEx>.Instance.AddListener(41602u, FHEHFHKMEEN);
		Singleton<MessageSystemEx>.Instance.AddListener(41603u, FHEHFHKMEEN);
		Singleton<MessageSystemEx>.Instance.AddListener(41504u, FHEHFHKMEEN);
		Singleton<MessageSystemEx>.Instance.AddListener(303122u, FHEHFHKMEEN);
		Singleton<MessageSystemEx>.Instance.AddListener(1045u, IMACHOCDEMG);
	}

	public void GNGNKDELCNA(uint KMFPLPHLAFP, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		HOPMHHFPBGO hOPMHHFPBGO = new HOPMHHFPBGO();
		hOPMHHFPBGO.KDLGOFFHGDH = KMFPLPHLAFP;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(hOPMHHFPBGO, JJKNCOLEFOO);
	}

	public int JAHLBJLHEGH(uint NOBEINPNNLE, uint FODFCDFMHCG = 0u, uint KPAGNABBJGL = 0u)
	{
		return Singleton<EFGLCGLPMEC>.Instance.FDNLLJKKJLB(NOBEINPNNLE, FODFCDFMHCG, KPAGNABBJGL);
	}

	public void PHPEANBGOBM()
	{
		JCOMFDOMCBJ = null;
		LDODNLOMBNL.Clear();
		GOIMCNGCGPJ = null;
		KGNOAIGGEHO.Clear();
		EKENMLGLFNJ.Clear();
		GGDBNCELPPI.Clear();
		JJHLDJAOBEJ.Clear();
		HPGIOLDJHMG = null;
		FNCBKNICLEC = 0;
	}

	public bool EFIIKKHOLJL(uint GLMHFKJLMDP, uint GNLLDGGGEAG)
	{
		if (GLMHFKJLMDP == 0 || GNLLDGGGEAG == 0)
		{
			return false;
		}
		if (EMFGHAOPMNL == null || EMFGHAOPMNL.Count == 0)
		{
			return false;
		}
		foreach (NOIEPNFADMM item in EMFGHAOPMNL)
		{
			if (item.PFGFLECNPJF == GLMHFKJLMDP && item.ELICMKOKKFL == GNLLDGGGEAG)
			{
				return true;
			}
		}
		return false;
	}

	private void BNOFIEKILGO()
	{
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<MLPIOPJBPEI>(AFKDMDMGOAJ.MsgScLobbyDarkShowcase, CHEOGOALOAG);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<ONGCGADDBOI>(AFKDMDMGOAJ.MsgScLobbyDarkShowcaseChangeSeason, MCECNABOFLI);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<ABHJJNAPMNO>(AFKDMDMGOAJ.MsgScLobbyDarkShowcaseChangeSeasonWall, PKKPJDHFCKC);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<JOJFOHHPCOK>(AFKDMDMGOAJ.MsgScLobbyDarkShowcaseLootUnlock, BLNDOOBAHNK);
	}

	private void AIOPANENDFJ(uint DLENGHKMLKF)
	{
		OLPCOOBJCOH CS_0024_003C_003E8__locals28 = new OLPCOOBJCOH();
		CS_0024_003C_003E8__locals28._003C_003E4__this = this;
		CS_0024_003C_003E8__locals28.schemeId = DLENGHKMLKF;
		CS_0024_003C_003E8__locals28.scheme = HCLIMEBBCLJ((int)CS_0024_003C_003E8__locals28.schemeId);
		CS_0024_003C_003E8__locals28.oldScheme = AOBFACAPPDM.get_Item((int)(CS_0024_003C_003E8__locals28.schemeId - 1));
		if (CS_0024_003C_003E8__locals28.oldScheme.PGOHNOALCCO)
		{
			return;
		}
		if (CS_0024_003C_003E8__locals28.scheme == null)
		{
			CS_0024_003C_003E8__locals28.scheme = new NOJDEJBIAGE();
		}
		foreach (KeyValuePair<uint, FOGKDJMNAMG> item in CS_0024_003C_003E8__locals28.oldScheme.JHBJIBCCILG)
		{
			foreach (KeyValuePair<uint, BMCDGBPFMNH> item2 in item.Value.DDOHBPOFMJF)
			{
				if (HHHIEONNGKB(item2.Key) && (item2.Value.BKGGEFEJHCM != 0 || item2.Value.KCAMJGOCJMB.Count != 0))
				{
					CS_0024_003C_003E8__locals28.JCCEGPIFGEK(item.Key).KMFOCDIFOHK.Add(item2.Key, new BMCDGBPFMNH(item2.Value));
				}
			}
		}
		foreach (KeyValuePair<uint, uint> item3 in CS_0024_003C_003E8__locals28.scheme.OJBGBCFGBAJ)
		{
			uint roomId = LKPKEOCIFAI.AKFPNKIJMND.GetDataById(item3.Key).PKIOIDKPECP;
			CS_0024_003C_003E8__locals28.JCCEGPIFGEK(roomId).OJBGBCFGBAJ.set_Item(item3.Key, item3.Value);
		}
		if (CS_0024_003C_003E8__locals28.scheme.EFKPCFMGLBF != 0 || CS_0024_003C_003E8__locals28.scheme.OHALKMECEIG != 0 || CS_0024_003C_003E8__locals28.scheme.MHLHGOEICBH.Count > 0)
		{
			JNGBJHABHNP jNGBJHABHNP = CS_0024_003C_003E8__locals28.JCCEGPIFGEK(102u);
			jNGBJHABHNP.EFKPCFMGLBF = CS_0024_003C_003E8__locals28.scheme.EFKPCFMGLBF;
			jNGBJHABHNP.OHALKMECEIG = CS_0024_003C_003E8__locals28.scheme.OHALKMECEIG;
			foreach (uint item4 in CS_0024_003C_003E8__locals28.scheme.MHLHGOEICBH)
			{
				jNGBJHABHNP.MHLHGOEICBH.Add(item4);
			}
		}
		JNJGMKLLICE jNJGMKLLICE = new JNJGMKLLICE();
		foreach (uint item5 in CS_0024_003C_003E8__locals28.scheme.IMHANJHHIII)
		{
			jNJGMKLLICE.KADCAENJOCG(item5);
			CS_0024_003C_003E8__locals28.JCCEGPIFGEK(jNJGMKLLICE.IDCDOBMGOKG).IMHANJHHIII.Add(item5);
		}
		foreach (KeyValuePair<uint, List<uint>> item6 in CS_0024_003C_003E8__locals28.scheme.LOFPEPGMJJM)
		{
			DFAMFLNIKOJ dataById = LKPKEOCIFAI.GIEJBFOJPGA.GetDataById(item6.Key);
			LEHLFIHMDPK dataById2 = LKPKEOCIFAI.AKFPNKIJMND.GetDataById(dataById.ONFNKGIOIAH);
			JNGBJHABHNP jNGBJHABHNP2 = CS_0024_003C_003E8__locals28.JCCEGPIFGEK(dataById2.PKIOIDKPECP);
			jNGBJHABHNP2.LOFPEPGMJJM.set_Item(item6.Key, new List<uint>());
			foreach (uint item7 in item6.Value)
			{
				jNGBJHABHNP2.LOFPEPGMJJM.get_Item(item6.Key).Add(item7);
			}
		}
		HECDANLGNEE hECDANLGNEE = new HECDANLGNEE();
		hECDANLGNEE.PMKJECNDEND = CS_0024_003C_003E8__locals28.schemeId;
		hECDANLGNEE.OAAIOELMGDF.Clear();
		foreach (KeyValuePair<uint, Dictionary<uint, JNGBJHABHNP>> item8 in MFCHMGHJFGH)
		{
			if (item8.Value.ContainsKey(CS_0024_003C_003E8__locals28.schemeId))
			{
				uint key = item8.Key;
				JNGBJHABHNP jNGBJHABHNP3 = item8.Value.get_Item(CS_0024_003C_003E8__locals28.schemeId);
				jNGBJHABHNP3.FLCNDPNJILN();
				GEBLENMLOMJ gEBLENMLOMJ = new GEBLENMLOMJ();
				gEBLENMLOMJ.MOLMKCBPIAH = jNGBJHABHNP3.LOFOELMBDBM;
				gEBLENMLOMJ.GNLIGLGICJE = ByteString.FromBase64(jNGBJHABHNP3.CKEOLNKEMKO);
				hECDANLGNEE.OAAIOELMGDF.Add(key, gEBLENMLOMJ);
			}
		}
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(hECDANLGNEE, (int r) =>
		{
			if (r.PDGJBGCPCDD())
			{
				CS_0024_003C_003E8__locals28.oldScheme.PGOHNOALCCO = true;
			}
		});
	}

	public void BJJOALAKANK(uint MEMIBMAANBM)
	{
		AMPPDFDJADB = MEMIBMAANBM;
	}

	private void BDDICMNDCJL(FDOKMGFJNPA BPNAMLNEDMJ)
	{
		Dictionary<uint, JNGBJHABHNP> dictionary = PILJOAKKLPL(BPNAMLNEDMJ.IDCDOBMGOKG);
		dictionary.set_Item(BPNAMLNEDMJ.PMKJECNDEND, new JNGBJHABHNP());
		dictionary.get_Item(BPNAMLNEDMJ.PMKJECNDEND).MPPNJKCPIFG(BPNAMLNEDMJ.AJJLDPAFKFH.GNLIGLGICJE.ToBase64());
	}

	public KGKELGJCHDC OIOKMBJKLKD(uint MAPBNAFHLBB)
	{
		foreach (KeyValuePair<uint, List<KGKELGJCHDC>> item in ADMGNMCCHIE)
		{
			foreach (KGKELGJCHDC item2 in item.Value)
			{
				if (item2.NDOJOCLFNJM == MAPBNAFHLBB)
				{
					return item2;
				}
			}
		}
		return null;
	}

	public JPHJIMGGMGB BEOLINMCHAA(uint GLMHFKJLMDP, uint BDNIKEFBNLG)
	{
		OEDINEKNEDO oEDINEKNEDO = FMIDLLOIGAK(GLMHFKJLMDP);
		if (oEDINEKNEDO != null)
		{
			return KOBMOFCIPGB(oEDINEKNEDO.KOHGLLMGNME);
		}
		return JPHJIMGGMGB.Normal;
	}

	private void JCBGIDPDAMO()
	{
		AFDJCMKNFDI();
		CEGHGJKEFGO();
	}

	[KLHOELNDKEP]
	public void MNDJECKOPMF()
	{
		FGIHGLLAOEC();
	}

	public bool EGKECOKDFDE()
	{
		if (OKGGAIJMDKK == 0)
		{
			return false;
		}
		foreach (FMNHLNNEMIO item in JJKGJFHCBOC(OKGGAIJMDKK))
		{
			if (item.BFNMHCFDELN != KFIEOPFFIDK.Completed)
			{
				return false;
			}
		}
		return true;
	}

	public void EGEHOAFAPLJ(uint PKKBGPMCCOA)
	{
		LoggerHelper.Info($"[LobbyPartyMission] [NetCmdLobbyData] StartPartyMission partyId: {PKKBGPMCCOA}.");
		if (PKKBGPMCCOA == 0)
		{
			return;
		}
		LoggerHelper.Info("[LobbyPartyMission] [NetCmdLobbyData] StartPartyMission.");
		JCOMFDOMCBJ = PKCBINGLDLA.get_Item(PKKBGPMCCOA);
		LDODNLOMBNL = JCOMFDOMCBJ.PIONPJLJMGI;
		foreach (AOCNCHBALPK value in LDODNLOMBNL.Values)
		{
			if (value.HKDJKMBBANP == AOCNCHBALPK.NNJBNKIHJJB.InProgress || value.HKDJKMBBANP == AOCNCHBALPK.NNJBNKIHJJB.Locked)
			{
				OFPIHKDNFPH(value);
				if (value.HKDJKMBBANP == AOCNCHBALPK.NNJBNKIHJJB.InProgress)
				{
					EKENMLGLFNJ = value.NCMEIHFIDKA;
				}
			}
			if (value.HKDJKMBBANP == AOCNCHBALPK.NNJBNKIHJJB.Completed)
			{
				KGNOAIGGEHO.Add(value.HLONONMPEDJ);
			}
		}
		foreach (KGMCKCGNLHH value2 in EKENMLGLFNJ.Values)
		{
			if (value2.PFHPKCEANMK == KGMCKCGNLHH.LJHICHKABBF.InProgress && !value2.NFPHIGDBHBG)
			{
				LGCCABJJNCP(value2);
			}
			if (value2.PFHPKCEANMK == KGMCKCGNLHH.LJHICHKABBF.InProgress && value2.NFPHIGDBHBG && value2.CNLMPCFIHMD.MEOBLINMHAE == 3)
			{
				List<uint> list = value2.INNBNOIPPKJ.ICKBDJJLNEH;
				if (Singleton<ELCLECKEIGP>.Instance.FGBMOCJPJBP.Contains(list.get_Item(1)))
				{
					LGCCABJJNCP(value2);
				}
			}
			if (value2.PFHPKCEANMK != KGMCKCGNLHH.LJHICHKABBF.Completed)
			{
				continue;
			}
			JJHLDJAOBEJ.Add(value2.OMLLHNECHED);
			bool flag = false;
			foreach (uint item in value2.JMHKANMJGPN)
			{
				if (EKENMLGLFNJ.get_Item(item).PFHPKCEANMK == KGMCKCGNLHH.LJHICHKABBF.NotAvailable)
				{
					flag = true;
					break;
				}
			}
			if (flag)
			{
				GGDBNCELPPI.Add(value2);
			}
		}
		Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.PartyNodeUpdate, null, null);
	}

	private void DANJMOAGGLC(IFIACAJEKHF FOKABPCGHLP)
	{
		IOHELFPGPFO.Clear();
		foreach (KeyValuePair<uint, uint> item in FOKABPCGHLP.CLIGFAEOBGL)
		{
			int num = LFPGGJECKFE(item.Key);
			IOHELFPGPFO.Add(item.Key, (int)item.Value + num);
		}
		foreach (PCODPEIDJAH item2 in Singleton<JPNCPBHPNLA>.Instance.DCAPFGJLHCI())
		{
			int num2 = LFPGGJECKFE(item2.IHCHOJFOAAJ);
			if (num2 > 0 && !IOHELFPGPFO.ContainsKey(item2.IHCHOJFOAAJ))
			{
				IOHELFPGPFO.Add(item2.IHCHOJFOAAJ, num2);
			}
		}
	}

	public void AKOLKBGKFHM(uint ANMNDKFBGLL)
	{
		GameSettingConfig.SetInt(Singleton<AccountNetCmdHandler>.Instance.GetUID() + NEHNHAKBBHB.LJMHLMDDHMA + ANMNDKFBGLL, 1);
	}

	private void MODHFIIDDFC(JFKNJGBKNNF CBJNHMPKKCN)
	{
		NIHEDHBBFOA = CBJNHMPKKCN.CDDNEHGMLHK;
	}

	private bool IKPBJECBPNO(BaseLobbyEvent ENHBGFAPOJE)
	{
		if (!ENHBGFAPOJE.PCBFAMEPKDG())
		{
			return false;
		}
		if (!ENHBGFAPOJE.JPGGJIDOMLD())
		{
			return false;
		}
		return true;
	}

	public bool KLIGLMJHGAD(uint JACONMNICNN)
	{
		if (LKPKEOCIFAI.FJEMBNGAPPC.GetDataById(JACONMNICNN, ignoreEmpty: true) == null)
		{
			return false;
		}
		return PGCDLFJOLEL.HMJGALHBBFB(LOOFIHMHKLI + "/clothesId", true);
	}

	private void CGLJIJCDOIA(DAAFOPHHJCN DKMPBDOFJNA)
	{
		OGLHEFOCICL(DKMPBDOFJNA.IBBMOGDENLI, AIDNDBJEMIK: true);
	}

	private void JMBOHMBKJAN(HJJKEGOBLMK CBJNHMPKKCN)
	{
		uint key = CBJNHMPKKCN.OMPKIALFHKL;
		uint item = CBJNHMPKKCN.BGKNPFPIBKK;
		if (!IBNDAPLPPCE.ContainsKey(key))
		{
			IBNDAPLPPCE.set_Item(key, new List<uint>());
		}
		IBNDAPLPPCE.get_Item(key).Add(item);
	}

	public bool ABHLJBJPPLI()
	{
		foreach (KeyValuePair<uint, BDPBNDNFJPO> item in COGPIMLPFAB)
		{
			BDPBNDNFJPO value = item.Value;
			if (value.IGEOKNILOCF && !value.AKDLELACIFF)
			{
				return true;
			}
		}
		return false;
	}

	public NOJDEJBIAGE HCLIMEBBCLJ(int IHCHOJFOAAJ)
	{
		if (!MGGJEEADLFK.ContainsKey(IHCHOJFOAAJ))
		{
			if (FHJNEHOIMHD(IHCHOJFOAAJ))
			{
				return null;
			}
			MGGJEEADLFK.Add(IHCHOJFOAAJ, new NOJDEJBIAGE());
			ANPEJKABBJA mEABNFPBPMN = AOBFACAPPDM.get_Item(IHCHOJFOAAJ - 1);
			MGGJEEADLFK.get_Item(IHCHOJFOAAJ).CLMEMJPJIIH(mEABNFPBPMN);
			MGGJEEADLFK.get_Item(IHCHOJFOAAJ).DLENGHKMLKF = IHCHOJFOAAJ;
		}
		if (string.IsNullOrEmpty(MGGJEEADLFK.get_Item(IHCHOJFOAAJ).OMLJOLDNBOE) && !FHJNEHOIMHD(IHCHOJFOAAJ))
		{
			ANPEJKABBJA mEABNFPBPMN2 = AOBFACAPPDM.get_Item(IHCHOJFOAAJ - 1);
			MGGJEEADLFK.get_Item(IHCHOJFOAAJ).CLMEMJPJIIH(mEABNFPBPMN2);
		}
		return MGGJEEADLFK.get_Item(IHCHOJFOAAJ);
	}

	private void JMAHNFMFPPA()
	{
		foreach (KeyValuePair<uint, PHLLHIOEKEE> item in Singleton<ELCLECKEIGP>.Instance.BMANFCANKEG)
		{
			if (KAALFCONENL.EventId2Event.ContainsKey(item.Key))
			{
				BaseLobbyEvent baseLobbyEvent = KAALFCONENL.EventId2Event.get_Item(item.Key);
				if (!baseLobbyEvent.JPGGJIDOMLD() && !baseLobbyEvent.MNLLALAGGIO())
				{
					baseLobbyEvent.EPAEMFLAKDN();
				}
			}
		}
		foreach (ImportantLobbyEvent triggerableImportantEvent in Singleton<ELCLECKEIGP>.Instance.KAALFCONENL.TriggerableImportantEvents)
		{
			if (!triggerableImportantEvent.JPGGJIDOMLD())
			{
				triggerableImportantEvent.LOPFJGKGAKK();
			}
		}
		foreach (NormalLobbyEvent triggerableNormalEvent in Singleton<ELCLECKEIGP>.Instance.KAALFCONENL.TriggerableNormalEvents)
		{
			if (!triggerableNormalEvent.JPGGJIDOMLD())
			{
				triggerableNormalEvent.LOPFJGKGAKK();
			}
		}
	}

	public FOGKDJMNAMG AOIFEFKKPFO(uint FGGOFDJBDKM)
	{
		if (GMFFMHPIGJH != null && GMFFMHPIGJH.JHBJIBCCILG.ContainsKey(FGGOFDJBDKM))
		{
			return GMFFMHPIGJH.JHBJIBCCILG[FGGOFDJBDKM];
		}
		return null;
	}

	private void NDICGHLECKE(NOFCHBHBCLG HOOENMGLEFD)
	{
		FIDHDFNDEDK((int msg) =>
		{
			if (LobbyHelper.CPNLJKGNMAK() && !MonoSingleton<LobbyHelper>.IMEHFOJFKKB.isHallScene)
			{
				Singleton<FBMILMFLJFI>.Instance.GEIOABBAJIF();
			}
		});
	}

	private void HNMJIACJBPD(HJPNBFOPFEM DMLAAAJAFLL)
	{
		if (!IADOKFNLELD.ContainsKey(DMLAAAJAFLL.LIIDPALFCAF))
		{
			IADOKFNLELD.Add(DMLAAAJAFLL.LIIDPALFCAF, value: false);
		}
	}

	private void NFIIJLEPLMH(JGGPIHBGPHA DMLAAAJAFLL)
	{
		if (DMLAAAJAFLL.PMJDMEGEPDK && MBLIOLOCMAG.Contains(DMLAAAJAFLL.OMPKIALFHKL))
		{
			MBLIOLOCMAG.Remove(DMLAAAJAFLL.OMPKIALFHKL);
		}
		else if (!DMLAAAJAFLL.PMJDMEGEPDK && !MBLIOLOCMAG.Contains(DMLAAAJAFLL.OMPKIALFHKL))
		{
			MBLIOLOCMAG.Add(DMLAAAJAFLL.OMPKIALFHKL);
		}
	}

	public uint KPCPCCBPCLA()
	{
		foreach (KeyValuePair<uint, INFPEFNEJMB> item in PKCBINGLDLA)
		{
			if (item.Value.FHCNEMIIKKN)
			{
				return item.Key;
			}
		}
		return 0u;
	}

	public void NKDHDJPLIOP(int FGGOFDJBDKM, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		AKOJOCOFACJ aKOJOCOFACJ = new AKOJOCOFACJ();
		aKOJOCOFACJ.IDCDOBMGOKG = FGGOFDJBDKM;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(aKOJOCOFACJ, JJKNCOLEFOO);
	}

	public bool MPMNNGPCDAE()
	{
		if (AHDPAHGJGJH)
		{
			return false;
		}
		return !OACPNJHIBNG();
	}

	public static bool HHHIEONNGKB(uint IOFIAEPHKGL)
	{
		BEJOBBHMBNI dataById = LKPKEOCIFAI.BIGAMEPBFIF.GetDataById(IOFIAEPHKGL);
		LEHLFIHMDPK dataById2 = LKPKEOCIFAI.AKFPNKIJMND.GetDataById(dataById.ONFNKGIOIAH);
		ICINGNDDFEK dataById3 = LKPKEOCIFAI.NCAHBHGBAKJ.GetDataById(dataById2.LIHMGAABBDM, ignoreEmpty: true);
		if (dataById3 == null || dataById3.NDOJOCLFNJM.Count <= 0)
		{
			return false;
		}
		return LKPKEOCIFAI.OFGCGHJPACJ.GetDataById(dataById3.NDOJOCLFNJM[0]).AFIBIPACKNA == 4;
	}

	public HGOCGFLJGEH NOKFMHJMOKE(uint FGGOFDJBDKM, uint FGCKOBMEKBH)
	{
		if (MJHMAAIMLDN.TryGetValue(FGGOFDJBDKM, out var value) && value.TryGetValue(FGCKOBMEKBH, out var value2))
		{
			return value2;
		}
		return null;
	}

	public bool PLOIFJCAIAL()
	{
		if (FNCBKNICLEC > 0)
		{
			NCPDOMKKCEB();
			return false;
		}
		return true;
	}

	public void HIEEPMPIBJD()
	{
		HGEDKIAHHLF();
		NPHCMBMDPAM();
		CBHAGPPKGCK();
		FMIPCPKNADB();
		JNGGKPGKAOG();
		NAPBOFGAOKN();
		MGGAJHAJJCK();
		HCHGOFIGGHM();
		CBKOLEEKHJB();
		OFPNBJBKEOG.Clear();
		LobbyHelper.GPFILNFGKDD(HAGLNLAFGNA: false);
		ADEKGOIIGFD();
		IOEGGHABODE();
		KJPIHMMJCPC();
		CJDALPLCLHE();
		MIHFPDNCDNM();
		PGEEJINANMH();
	}

	public void CEHNFOBPDHN()
	{
		ENCOCDFHNGC++;
		DKOEIHFJPBI.Clear();
		MBFADFONNLK.Clear();
		GGGAPHONBGD.Clear();
	}

	public uint LLLDLHFLGLP(uint FGGOFDJBDKM)
	{
		GFCGCMCCLPA.TryGetValue(FGGOFDJBDKM, out var value);
		return value;
	}

	private void KDKOLLOAAEE()
	{
		LKPKEOCIFAI.EBBBJOHEIII.ForcePreLoadAll();
		PKCBINGLDLA.Clear();
		foreach (PGHHLLCJJJH item in LKPKEOCIFAI.EBBBJOHEIII.GetList())
		{
			INFPEFNEJMB iNFPEFNEJMB = new INFPEFNEJMB(item.BJHIGAPDGBP);
			PKCBINGLDLA.set_Item(item.BJHIGAPDGBP, iNFPEFNEJMB);
			KAOFFHKDPPJ(iNFPEFNEJMB, iNFPEFNEJMB.KFONHAGKEMM);
		}
	}

	public int JEPINFGOPCN(uint KMAEHLLIODO)
	{
		int num = 0;
		foreach (MPCAEBJJGFD item in Singleton<OILGONAIODM>.Instance.ELPNKPBEDFN(KMAEHLLIODO).HNBNOGKEIIL)
		{
			int num2 = Singleton<EEDEOLNDCFF>.Instance.LGGMKEAIIDB((uint)item.IMJMMNPMIEH, MDNIILLFDAD: false, 0L);
			DDEFKNEELJK dataById = LKPKEOCIFAI.LBNNIDEPGFK.GetDataById(item.IMJMMNPMIEH);
			if (num2 < dataById.GPOMDCDLLJJ)
			{
				continue;
			}
			foreach (KeyValuePair<uint, uint> item2 in dataById.CNCCNOFGELO)
			{
				num += (int)item2.Value;
			}
		}
		return num;
	}

	private void EABLHIJKAHG()
	{
		OKGGAIJMDKK = 0u;
		IFJJKBIAPBP = 0L;
		ENJLJJHIAMP = 0L;
		uint num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		LKPKEOCIFAI.KNONNLCMMDK.ForcePreLoadAll();
		for (int i = 0; i < LKPKEOCIFAI.KNONNLCMMDK.Count; i++)
		{
			NGKKDGMEDHC dataByIndex = LKPKEOCIFAI.KNONNLCMMDK.GetDataByIndex(i);
			FIIHKPPPKLA dataById = LKPKEOCIFAI.ABDEIBIAMGA.GetDataById(dataByIndex.JCBIJCJMMHJ);
			if (dataById != null && num >= dataById.PJGLDKEOBNI && num <= dataById.DPNEGCDHJHI)
			{
				OKGGAIJMDKK = dataByIndex.FCOKPLKDGLF;
				IFJJKBIAPBP = dataById.PJGLDKEOBNI;
				ENJLJJHIAMP = dataById.DPNEGCDHJHI;
			}
		}
	}

	public bool OOGMFONKBIK(uint BIICPDOLGOP)
	{
		if (EMFGHAOPMNL == null || EMFGHAOPMNL.Count == 0)
		{
			return false;
		}
		foreach (NOIEPNFADMM item in EMFGHAOPMNL)
		{
			if (item.IHCHOJFOAAJ == BIICPDOLGOP)
			{
				return true;
			}
		}
		return false;
	}

	public void JOIKCEJELBK(bool MFGHGCDIPCM = true)
	{
		Singleton<JAFOLEPKFME>.Instance.JOIKCEJELBK(MJHMAAIMLDN);
		if (MFGHGCDIPCM)
		{
			Singleton<EFGLCGLPMEC>.Instance.JNACHECLPAE();
		}
	}

	public bool IHIFNHABBAL(uint FCPGFIFHLFO)
	{
		int frameCount = Time.frameCount;
		if (JDJGFPFOBGE != frameCount)
		{
			JDJGFPFOBGE = frameCount;
			GLMHCJHLJOM.Clear();
			foreach (KeyValuePair<uint, Dictionary<uint, HGOCGFLJGEH>> item in MJHMAAIMLDN)
			{
				foreach (KeyValuePair<uint, HGOCGFLJGEH> item2 in item.Value)
				{
					if (item2.Value.FCPGFIFHLFO != 0 && item2.Value.DIFPDBHBDAA == 0 && item2.Value.NOBEINPNNLE == 0)
					{
						GLMHCJHLJOM.Add(item2.Value.FCPGFIFHLFO);
					}
				}
			}
			foreach (KeyValuePair<uint, uint> item3 in GFCGCMCCLPA)
			{
				uint value = item3.Value;
				if (value == 0)
				{
					continue;
				}
				CICEIHNEBKK dataById = LKPKEOCIFAI.KPOFKNJGCFK.GetDataById(value);
				if (dataById == null)
				{
					continue;
				}
				uint num;
				if (dataById.APLNPAKBEMJ != 0)
				{
					CICEIHNEBKK dataById2 = LKPKEOCIFAI.KPOFKNJGCFK.GetDataById(dataById.APLNPAKBEMJ);
					if (dataById2 == null)
					{
						continue;
					}
					num = dataById2.DBBILEEFMPI;
				}
				else
				{
					num = dataById.DBBILEEFMPI;
				}
				DOCDMBPHLAF dataById3 = LKPKEOCIFAI.IDMBAGBLMNC.GetDataById(num);
				if (dataById3 == null || dataById3.BJHIGAPDGBP.Count == 0)
				{
					continue;
				}
				foreach (uint item4 in dataById3.BJHIGAPDGBP)
				{
					MFLBMHINIFA dataById4 = LKPKEOCIFAI.MOOIJAEABAI.GetDataById(item4);
					if (dataById4 != null && dataById4.EMFLAKIJLKP != 0)
					{
						GLMHCJHLJOM.Add(dataById4.EMFLAKIJLKP);
					}
				}
			}
		}
		return GLMHCJHLJOM.Contains(FCPGFIFHLFO);
	}

	public void ADEKGOIIGFD()
	{
		KGGPDLFJIFG = false;
	}

	public uint NEOFDBGNIGE()
	{
		foreach (KeyValuePair<uint, INFPEFNEJMB> item in PKCBINGLDLA)
		{
			if (DMGLKKFJDKI(item.Key))
			{
				return item.Key;
			}
		}
		return 0u;
	}

	public void MKGCDBEIKNG(uint PKKBGPMCCOA, uint OFJABDAKEHP, uint LCOENBNFJBE, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		AAGODLLDDDK aAGODLLDDDK = new AAGODLLDDDK();
		CDOFHINMJNM = PKKBGPMCCOA;
		NEAPMINICNF = OFJABDAKEHP;
		LHAOIPDJHGN = LCOENBNFJBE;
		aAGODLLDDDK.MJBLFKOOPJB = PKKBGPMCCOA;
		aAGODLLDDDK.HLONONMPEDJ = OFJABDAKEHP;
		aAGODLLDDDK.OMLLHNECHED = LCOENBNFJBE;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(aAGODLLDDDK, JJKNCOLEFOO);
	}

	public void MKODDFDCEPF(RepeatedField<int> MEMIBMAANBM)
	{
		if (MEMIBMAANBM != null && MEMIBMAANBM.Count != 0)
		{
			int num = MEMIBMAANBM[0];
			if (num == 1 && MEMIBMAANBM.Count >= 9)
			{
				AGKBNGOCHKH.FGGOFDJBDKM = (uint)MEMIBMAANBM[1];
				AGKBNGOCHKH.DNCMOGJBHBO = new Vector3((float)MEMIBMAANBM[2] / (float)MKEMAJFGGCH, (float)MEMIBMAANBM[3] / (float)MKEMAJFGGCH, (float)MEMIBMAANBM[4] / (float)MKEMAJFGGCH);
				AGKBNGOCHKH.LGCOLNMHNPH = new Vector3((float)MEMIBMAANBM[5] / (float)MKEMAJFGGCH, (float)MEMIBMAANBM[6] / (float)MKEMAJFGGCH, (float)MEMIBMAANBM[7] / (float)MKEMAJFGGCH);
				AGKBNGOCHKH.NEPKDKIAMII = (float)MEMIBMAANBM[8] / (float)MKEMAJFGGCH;
			}
			else if (num == 2 && MEMIBMAANBM.Count >= 15)
			{
				AGKBNGOCHKH.FGGOFDJBDKM = (uint)MEMIBMAANBM[1];
				AGKBNGOCHKH.DNCMOGJBHBO = new Vector3((float)MEMIBMAANBM[2] / (float)MKEMAJFGGCH, (float)MEMIBMAANBM[3] / (float)MKEMAJFGGCH, (float)MEMIBMAANBM[4] / (float)MKEMAJFGGCH);
				AGKBNGOCHKH.LGCOLNMHNPH = new Vector3((float)MEMIBMAANBM[5] / (float)MKEMAJFGGCH, (float)MEMIBMAANBM[6] / (float)MKEMAJFGGCH, (float)MEMIBMAANBM[7] / (float)MKEMAJFGGCH);
				AGKBNGOCHKH.NEPKDKIAMII = (float)MEMIBMAANBM[8] / (float)MKEMAJFGGCH;
				AGKBNGOCHKH.KMAACKLHOIP = new Vector3((float)MEMIBMAANBM[9] / (float)MKEMAJFGGCH, (float)MEMIBMAANBM[10] / (float)MKEMAJFGGCH, (float)MEMIBMAANBM[11] / (float)MKEMAJFGGCH);
				AGKBNGOCHKH.IEHDPEODBCF = new Vector3((float)MEMIBMAANBM[12] / (float)MKEMAJFGGCH, (float)MEMIBMAANBM[13] / (float)MKEMAJFGGCH, (float)MEMIBMAANBM[14] / (float)MKEMAJFGGCH);
			}
		}
	}

	public bool DKALHHEDHPA(uint GHBFIPLHELO)
	{
		if (GHBFIPLHELO == 0)
		{
			return false;
		}
		KIFAHDCJPML dataById = LKPKEOCIFAI.GCCFAOAADKO.GetDataById(GHBFIPLHELO);
		if (dataById == null)
		{
			return false;
		}
		uint num = BNBIEELLEML.HHDLIAPMGCE(dataById, KLDJMLMACHB.IsoDualInteraction);
		if (num == 0)
		{
			return false;
		}
		EFMNBKOPFBF dataById2 = LKPKEOCIFAI.LJMKHFNPJBI.GetDataById(num, ignoreEmpty: true);
		if (dataById2 == null)
		{
			return false;
		}
		foreach (uint item in dataById2.BJHIGAPDGBP)
		{
			bool flag = OOGMFONKBIK(item);
			bool flag2 = IGOBFOFIBIG(item);
			if (flag || flag2)
			{
				return true;
			}
		}
		return false;
	}

	public bool IOJJFIPCBIG(int DLENGHKMLKF)
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	public void LEAFFABBPPO(uint FGGOFDJBDKM, Dictionary<uint, IDPELMDLEKL> NIJCOCJJEPP, List<uint> DNEGBLFPBEJ, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		FEFHBNGENIA CS_0024_003C_003E8__locals24 = new FEFHBNGENIA();
		CS_0024_003C_003E8__locals24._003C_003E4__this = this;
		CS_0024_003C_003E8__locals24.callback = JJKNCOLEFOO;
		if (GGGAPHONBGD.Count > 0 && !Singleton<EFGLCGLPMEC>.Instance.CINABNAOGDB())
		{
			CS_0024_003C_003E8__locals24.callback?.Invoke(-1000002);
			return;
		}
		List<HGOCGFLJGEH> list = new List<HGOCGFLJGEH>();
		HashSet<uint> hashSet = new HashSet<uint>(DNEGBLFPBEJ);
		foreach (KeyValuePair<uint, Dictionary<uint, HGOCGFLJGEH>> item in MJHMAAIMLDN)
		{
			foreach (KeyValuePair<uint, HGOCGFLJGEH> item2 in item.Value)
			{
				if (item.Key != FGGOFDJBDKM || (!hashSet.Contains(item2.Key) && !NIJCOCJJEPP.ContainsKey(item2.Key)))
				{
					list.Add(item2.Value);
				}
			}
		}
		foreach (KeyValuePair<uint, IDPELMDLEKL> item3 in NIJCOCJJEPP)
		{
			HGOCGFLJGEH hGOCGFLJGEH = CDKIGJHJNID(FGGOFDJBDKM, item3.Key, item3.Value);
			if (hGOCGFLJGEH != null)
			{
				list.Add(hGOCGFLJGEH);
			}
		}
		if (!Singleton<EFGLCGLPMEC>.Instance.APNPAEAPAGO(FGGOFDJBDKM, list))
		{
			CS_0024_003C_003E8__locals24.callback?.Invoke(Singleton<EFGLCGLPMEC>.Instance.FKOBAHKLGFP ? (-10015) : (-1000002));
			return;
		}
		CS_0024_003C_003E8__locals24.cmd = new PFIBMMPLHBI
		{
			IDCDOBMGOKG = FGGOFDJBDKM
		};
		foreach (KeyValuePair<uint, IDPELMDLEKL> item4 in NIJCOCJJEPP)
		{
			CS_0024_003C_003E8__locals24.cmd.PNAJPFHFENA[item4.Key] = item4.Value;
		}
		foreach (uint item5 in DNEGBLFPBEJ)
		{
			CS_0024_003C_003E8__locals24.cmd.FJECHKIFHBM.Add(item5);
		}
		CS_0024_003C_003E8__locals24.cmd.IBDILGABGHC.AddRange(DKOEIHFJPBI);
		CS_0024_003C_003E8__locals24.cmd.DFKGMFNFIJF.AddRange(MBFADFONNLK);
		CS_0024_003C_003E8__locals24.cmd.IJCPFOJDDME.AddRange(GGGAPHONBGD);
		CS_0024_003C_003E8__locals24.version = ENCOCDFHNGC;
		CS_0024_003C_003E8__locals24.completed = false;
		FPMEMJGMAJF fPMEMJGMAJF = (int errCode) =>
		{
			if (!CS_0024_003C_003E8__locals24.completed)
			{
				CS_0024_003C_003E8__locals24.completed = true;
				if (errCode == -1000001 && CS_0024_003C_003E8__locals24.version == CS_0024_003C_003E8__locals24._003C_003E4__this.ENCOCDFHNGC)
				{
					foreach (uint item6 in CS_0024_003C_003E8__locals24.cmd.IBDILGABGHC)
					{
						CS_0024_003C_003E8__locals24._003C_003E4__this.DKOEIHFJPBI.Remove(item6);
					}
					foreach (uint item7 in CS_0024_003C_003E8__locals24.cmd.DFKGMFNFIJF)
					{
						CS_0024_003C_003E8__locals24._003C_003E4__this.MBFADFONNLK.Remove(item7);
					}
					foreach (uint item8 in CS_0024_003C_003E8__locals24.cmd.IJCPFOJDDME)
					{
						CS_0024_003C_003E8__locals24._003C_003E4__this.GGGAPHONBGD.Remove(item8);
					}
				}
				CS_0024_003C_003E8__locals24.callback?.Invoke(errCode);
			}
		};
		try
		{
			if (Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(CS_0024_003C_003E8__locals24.cmd, fPMEMJGMAJF) == 0)
			{
				fPMEMJGMAJF(-1000002);
			}
		}
		catch (Exception ex)
		{
			LoggerHelper.Error("[CustomizeRoom] Failed to send room save: " + ex);
			fPMEMJGMAJF(-1000002);
		}
		LoggerHelper.Info($"[CustomizeRoom] 差量保存 room={FGGOFDJBDKM} 变更={NIJCOCJJEPP.Count} 卸载={DNEGBLFPBEJ.Count}");
	}

	public string KHLMMGHBCKM(BBPACABGNMM FCMKJABEDAA)
	{
		return "UIRes/Sprites/Lobby/Gym/" + DFPBEDDMEBA(FCMKJABEDAA);
	}

	public void GEPCCHJCDKG(uint IHCHOJFOAAJ, bool NPCPLEDHJPN, Action JJKNCOLEFOO, uint MCIINMAPGGK, BIMHIAPDNGO AHDKHHLNAOO = null)
	{
		LMBKBMACADD CS_0024_003C_003E8__locals8 = new LMBKBMACADD();
		CS_0024_003C_003E8__locals8._003C_003E4__this = this;
		CS_0024_003C_003E8__locals8.id = IHCHOJFOAAJ;
		CS_0024_003C_003E8__locals8.callback = JJKNCOLEFOO;
		if (MCIINMAPGGK != 0)
		{
			MHKGCEFMEIE(MCIINMAPGGK);
		}
		BIMHIAPDNGO bIMHIAPDNGO = ((AHDKHHLNAOO == null) ? new BIMHIAPDNGO(CS_0024_003C_003E8__locals8.id)
		{
			FOPAOAMGKIC = "BirthdayCareInfo",
			HPPLELFEEAN = false,
			GJLMGFDKHII = false
		} : AHDKHHLNAOO);
		if (!NPCPLEDHJPN)
		{
			bIMHIAPDNGO.LCKMGCLKDGK = true;
			bIMHIAPDNGO.GKLNJBICKJJ = true;
			bIMHIAPDNGO.JINNJEGELDP = true;
		}
		bIMHIAPDNGO.JAGIHOMJNHF(() =>
		{
			CS_0024_003C_003E8__locals8._003C_003E4__this.OJLFEEGFAHJ.TryGetValue(CS_0024_003C_003E8__locals8.id, out var value);
			FOKCCLPGLAJ fOKCCLPGLAJ = new FOKCCLPGLAJ(0u, 0, CS_0024_003C_003E8__locals8.id.ToString(), value, 1u);
			Singleton<MessageSystemEx>.Instance.SendMessage(LPHEALCCDFF.StageTimelineLog, null, fOKCCLPGLAJ);
			CS_0024_003C_003E8__locals8.callback?.Invoke();
		});
		AVG3DMainSystem.IMEHFOJFKKB.PLHHPCEHPML(bIMHIAPDNGO);
	}

	public bool MKIODLAGNAD(uint FGGOFDJBDKM)
	{
		MapField<uint, FOGKDJMNAMG> mapField = NIMEFCPJJAB().JHBJIBCCILG;
		MapField<uint, FOGKDJMNAMG> mapField2 = MLHEDPBAPIM().JHBJIBCCILG;
		FOGKDJMNAMG iMLHJMNMDNG = (mapField.ContainsKey(FGGOFDJBDKM) ? mapField[FGGOFDJBDKM] : null);
		FOGKDJMNAMG aPCFKILEPDO = (mapField2.ContainsKey(FGGOFDJBDKM) ? mapField2[FGGOFDJBDKM] : null);
		return !BNBIEELLEML.JANOEIHONCA(iMLHJMNMDNG, aPCFKILEPDO);
	}

	public void KNONCIDCDHB(uint PAPJDGEPNMB, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		ODLMMFGNBNH dKMPBDOFJNA = new ODLMMFGNBNH
		{
			NLCEOGLCJCH = PAPJDGEPNMB
		};
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, JJKNCOLEFOO);
	}

	public bool CKGLMFKGFCO()
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	public void MHKGCEFMEIE(uint IHCHOJFOAAJ)
	{
		string key = string.Format(AAIHPEIEMEH, Singleton<AccountNetCmdHandler>.Instance.EEKPIJAHOFK);
		List<uint> list = BNDGLBBIOND();
		if (list.IndexOf(IHCHOJFOAAJ) < 0)
		{
			list.Add(IHCHOJFOAAJ);
			PlayerPrefs.SetString(key, string.Join("#", list));
		}
		Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("Main/Lobby/PartyPlotEntrance/Care");
	}

	private void OEGDMHCKFCF(CDLFPFAJKPF HFBEIJHBOKF)
	{
		HHMJCBCMMBI = HFBEIJHBOKF.BOKPIBODPIN;
		ICLOMKJALBP = HFBEIJHBOKF.BPKJGBCKEMK;
		PNFLDBFNFPJ = false;
	}

	public DJHIIOKMHGH BDHFLAHEKJI(uint IHCHOJFOAAJ, uint IMMJDDPMPDO = 0u)
	{
		foreach (DJHIIOKMHGH item in JNBGFPPIGCD(IMMJDDPMPDO))
		{
			if (item.BJHIGAPDGBP == IHCHOJFOAAJ)
			{
				return item;
			}
		}
		return null;
	}

	public void LKLGLEEFFOO(FMLELHKNGGH CONEILLICCH)
	{
	}

	public string HNEEFCIPKKO(uint JACONMNICNN)
	{
		return COMOHOIIFJA + "/" + JACONMNICNN;
	}

	private bool MGDJIMGBFPA(BaseLobbyEvent BABAMIFAOHO, List<BaseLobbyEvent> MIPJCDKDJLL)
	{
		if (MIPJCDKDJLL == null || MIPJCDKDJLL.Count == 0)
		{
			return true;
		}
		foreach (BaseLobbyEvent item in MIPJCDKDJLL)
		{
			if (item.Status == IELHAICHKBE.Running)
			{
				return false;
			}
			if (!FPJDCMHDOJI(BABAMIFAOHO, item))
			{
				return false;
			}
		}
		foreach (BaseLobbyEvent item2 in MIPJCDKDJLL)
		{
			LoggerHelper.Info($"[LobbyEvent] NormalEvent {BABAMIFAOHO.EventId} preempts {item2.EventId}");
			item2.EPAEMFLAKDN();
		}
		return true;
	}

	public void BDEMGFACNJJ(uint GLMHFKJLMDP)
	{
		int num = LFPGGJECKFE(GLMHFKJLMDP);
		PGCDLFJOLEL.JLMFMPLFJFL(DALJPHPAEGC, num + 1, GLMHFKJLMDP);
	}

	[KLHOELNDKEP]
	public void FELANHCKLFB(uint PKKBGPMCCOA)
	{
		EGEHOAFAPLJ(PKKBGPMCCOA);
	}

	private void MDLJHELBJNF(FBDLFPJAHBA DMLAAAJAFLL)
	{
	}

	public void NAPBOFGAOKN()
	{
		NDLKHFMOPBG = null;
		EOIBEGHEMAO = false;
		FFFKEHBDACI = null;
		JIKPDDCMFCP = null;
		IBGHFJAMJMF.Clear();
		DNMKIFPEHNP.Clear();
		GLACPPFOGAM.Clear();
	}

	public uint EMKEIBJJMGF(uint LCHBIFICKIB, int NDMNMGOMDAJ)
	{
		return LKPKEOCIFAI.KPOFKNJGCFK.GetDataById(AFBFJPFMDIP(LCHBIFICKIB, NDMNMGOMDAJ)).EKELIBABPCL;
	}

	public static uint BDCLHGDEJPE(uint CIKJEHLNBCI)
	{
		if (KBEBLHEANKM.LHPJEEKKJCE())
		{
			return CIKJEHLNBCI + 20000;
		}
		return CIKJEHLNBCI + 10000;
	}

	public void BIIGJAFCMAH(uint IHCHOJFOAAJ)
	{
		if (OKGGAIJMDKK != 0)
		{
			DateTime dateTime = DKPKAKAEJLO.ODOGCFLNIEM(DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD());
			PGCDLFJOLEL.HOFNHGOGACB($"GymGame_Level_{IHCHOJFOAAJ}_{OKGGAIJMDKK}_{dateTime.Year}_{dateTime.Month}_{dateTime.Day}", true);
			Singleton<MessageSystemEx>.Instance.SendMessage(43050u);
		}
	}

	private void CEGHGJKEFGO()
	{
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<GBAKEOOCGBH>(AFKDMDMGOAJ.MsgScLobbyGetEventInfo, GCJIAJAKLNB);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<CAMHEKFJCGH>(AFKDMDMGOAJ.MsgScLobbySaveEvent, INMKNMKFKEJ);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<MGOFHHNBOBC>(AFKDMDMGOAJ.MsgScLobbyRandomEventRefresh, CBILMNBNACC);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<FOPCCKBGNGJ>(AFKDMDMGOAJ.MsgScLobbyCancelEvent, OGMOPLIADHK);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<IDKPGIMNNJC>(AFKDMDMGOAJ.MsgScLobbyTriggerEvent, BDJGLFJIAKA);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<KJBPLEOEJPA>(AFKDMDMGOAJ.MsgScLobbyFinishEvent, CKLLDLPJPFD);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<LIGHEEGFAGB>(AFKDMDMGOAJ.MsgScLobbyEventUnlockOneCondition, KDKHPLMGBAJ);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<KEDLDNPFFKL>(AFKDMDMGOAJ.MsgScLobbyReadNewEvents, NPFCCBKKIBG);
	}

	public static bool GEACFOOKAEE(uint DIFPDBHBDAA)
	{
		CNMMKFNGAMN dataById = LKPKEOCIFAI.AKBPJDNDBLC.GetDataById(DIFPDBHBDAA);
		if (dataById != null)
		{
			return dataById.JDPLBAMGNAN != 0;
		}
		return LKPKEOCIFAI.JHDPPJJBEMI.GetDataById(DIFPDBHBDAA)?.GBPGEPLGCIK ?? false;
	}

	public bool OMEBFMEJINB(uint GLMHFKJLMDP, uint GNLLDGGGEAG)
	{
		if (GLMHFKJLMDP == 0 || GNLLDGGGEAG == 0)
		{
			return false;
		}
		foreach (NOIEPNFADMM item in KDKFFPCBDIG)
		{
			if (item.PFGFLECNPJF == GLMHFKJLMDP && item.ELICMKOKKFL == GNLLDGGGEAG)
			{
				return true;
			}
		}
		return false;
	}

	public bool AHIGKKEDJBG(uint JACONMNICNN)
	{
		if (JACONMNICNN == 1001)
		{
			return false;
		}
		return GameSettingConfig.GetInt(Singleton<AccountNetCmdHandler>.Instance.GetUID() + NEHNHAKBBHB.GIGDDPMLGNN + JACONMNICNN) == 0;
	}

	private void IBHOPDJLNJG()
	{
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<GBAKEOOCGBH>(AFKDMDMGOAJ.MsgScLobbyGetEventInfo, GCJIAJAKLNB);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<CAMHEKFJCGH>(AFKDMDMGOAJ.MsgScLobbySaveEvent, INMKNMKFKEJ);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<MGOFHHNBOBC>(AFKDMDMGOAJ.MsgScLobbyRandomEventRefresh, CBILMNBNACC);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<FOPCCKBGNGJ>(AFKDMDMGOAJ.MsgScLobbyCancelEvent, OGMOPLIADHK);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<IDKPGIMNNJC>(AFKDMDMGOAJ.MsgScLobbyTriggerEvent, BDJGLFJIAKA);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<KJBPLEOEJPA>(AFKDMDMGOAJ.MsgScLobbyFinishEvent, CKLLDLPJPFD);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<KEDLDNPFFKL>(AFKDMDMGOAJ.MsgScLobbyReadNewEvents, NPFCCBKKIBG);
	}

	private bool JONDCFFOIKD()
	{
		return MACIOGNMHOF<CoreLobbyEvent>().Any((CoreLobbyEvent e) => e.PCBFAMEPKDG());
	}

	public void BCAFKIFNCAB(Action<int> JJKNCOLEFOO)
	{
		uint num = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.EEIEEAHLPLH;
		if (!Singleton<KCCEOAPFOEH>.Instance.AOEHMNIPLBF(num))
		{
			NGGBAOMODNK dataById = LKPKEOCIFAI.JIBMJKOPLEJ.GetDataById(num);
			PDOCNHDPILG.DLPJCGHFIBL(string.Format(HOMJKCMHFCE.OEFJKLGKDEC(810064), dataById?.NAIMIILIFKG.EFBNCCHMFCE));
			JJKNCOLEFOO?.Invoke(-1000002);
		}
		else
		{
			JJKNCOLEFOO?.Invoke(-1000001);
			uint fGGOFDJBDKM = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.EEIEEAHLPLH;
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.RoomMgr.FDFGGHPEJGN(fGGOFDJBDKM);
		}
	}

	private void FIOJAKDHOOD(HFFAFNOCOEG CAMJLGKKFDF)
	{
		CABINFABCML();
		if (CAMJLGKKFDF.MJMJNILEJEB != null)
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(41323u, null);
		}
		_ = CAMJLGKKFDF.CJDPLJNJPHE;
	}

	private void KMOEAMICLNL(CNNKBEGLDLG CBJNHMPKKCN)
	{
		if (!NJCNJHBENLF.TryGetValue(CBJNHMPKKCN.NLCEOGLCJCH, out var value))
		{
			return;
		}
		foreach (OBBLLJMKINK item in LKPKEOCIFAI.HCDIEIJNCHP.GetList())
		{
			if (value.CBLHHMLLKCE < item.JAOCCBIECPE && value.LHOGICKJPMC == item.ICOKDFHIBAE)
			{
				value.IDGJGFOCDPD = false;
			}
			if (item.ICOKDFHIBAE == 1 && item.NPHIFIMDPEA == CBJNHMPKKCN.NLCEOGLCJCH && item.JHFEPMJBNEB == CBJNHMPKKCN.CDDNEHGMLHK)
			{
				LMHDAELCOLA lMHDAELCOLA = new LMHDAELCOLA(item);
				lMHDAELCOLA.IDGJGFOCDPD = true;
				lMHDAELCOLA.PMJDMEGEPDK = value.PMJDMEGEPDK;
				ECLEKHEMIDB dataById = LKPKEOCIFAI.CBMCJNAHDEL.GetDataById(item.JGDPFCOKAHL);
				try
				{
					lMHDAELCOLA.GCGIACEOBMB = uint.Parse(dataById.FJOHFBDLKDH.First().Split(':').First());
				}
				catch (Exception)
				{
					ICGIBJMKKJL.HCACLDKOOCC("DropPackage配置表错误{0} ", item.JGDPFCOKAHL);
				}
				int index = HFGCHFIAHLA.IndexOf(value);
				HFGCHFIAHLA.RemoveAt(index);
				NJCNJHBENLF.set_Item(CBJNHMPKKCN.NLCEOGLCJCH, lMHDAELCOLA);
				HFGCHFIAHLA.Insert(index, lMHDAELCOLA);
				value = lMHDAELCOLA;
			}
		}
		LKHFPGCABMD(HFGCHFIAHLA);
	}

	public void IBPILFIILPL()
	{
		LoggerHelper.Info("[LobbyPartyMission] [NetCmdLobbyData] UpdateAvailableMissionNodes.");
		bool flag = true;
		foreach (KGMCKCGNLHH value in GOIMCNGCGPJ.NCMEIHFIDKA.Values)
		{
			if (value.PFHPKCEANMK == KGMCKCGNLHH.LJHICHKABBF.NotAvailable)
			{
				LGCCABJJNCP(value);
				if (value.NFPHIGDBHBG || value.KALMNFALCDB(JJHLDJAOBEJ))
				{
					flag = false;
				}
			}
		}
		if (flag)
		{
			Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.ENBAFMLACDM(1f, null, Ease.Linear, EECHJBEKAJE: false);
		}
		Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.PartyNodeUpdate, null, null);
	}

	public void AJKPEKOPCGH(uint FGGOFDJBDKM, Dictionary<uint, IDPELMDLEKL> NIJCOCJJEPP, List<uint> DNEGBLFPBEJ)
	{
		if (!MJHMAAIMLDN.TryGetValue(FGGOFDJBDKM, out var value))
		{
			value = new Dictionary<uint, HGOCGFLJGEH>();
			MJHMAAIMLDN.set_Item(FGGOFDJBDKM, value);
		}
		foreach (uint item in DNEGBLFPBEJ)
		{
			value.Remove(item);
		}
		foreach (KeyValuePair<uint, IDPELMDLEKL> item2 in NIJCOCJJEPP)
		{
			HGOCGFLJGEH hGOCGFLJGEH = CDKIGJHJNID(FGGOFDJBDKM, item2.Key, item2.Value);
			if (hGOCGFLJGEH != null)
			{
				value.set_Item(item2.Key, hGOCGFLJGEH);
			}
		}
		foreach (KeyValuePair<uint, HGOCGFLJGEH> item3 in value)
		{
			item3.Value.HGBPLFLCJFI.Clear();
		}
		foreach (KeyValuePair<uint, HGOCGFLJGEH> item4 in value)
		{
			if (item4.Value.MDCJADGDMAD != 0 && value.TryGetValue(item4.Value.MDCJADGDMAD, out var value2))
			{
				value2.HGBPLFLCJFI.Add(item4.Key);
			}
		}
		Singleton<EFGLCGLPMEC>.Instance.JNACHECLPAE();
	}

	public int IMAODCMCELI()
	{
		int num = -1;
		foreach (AGCFEGAAFHJ item in LKPKEOCIFAI.EKBIDGCMPEN.GetList())
		{
			if (Singleton<JIOGEJPBIEP>.Instance.LEALLLBDBLN(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.LobbyPlant, item.IHCHOJFOAAJ) == PNJFNFMIEAA.NotComplete)
			{
				uint num2 = Singleton<JIOGEJPBIEP>.Instance.MFFAEPKEHON(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.LobbyPlant, item.IHCHOJFOAAJ);
				uint num3 = item.HBKAGACFDJP - num2;
				if (num < 0 || num > num3)
				{
					num = (int)num3;
				}
			}
		}
		return num;
	}

	public void ELFEEFCDHJB(List<uint> CJNGNFKPNBF, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		GAGOIFPJJAK gAGOIFPJJAK = new GAGOIFPJJAK();
		for (int i = 0; i < CJNGNFKPNBF.Count; i++)
		{
			gAGOIFPJJAK.IAFGCNBFPMI.Add(CJNGNFKPNBF.get_Item(i));
		}
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(gAGOIFPJJAK, JJKNCOLEFOO);
	}

	public void MFEGBIMLEBB(uint LCHBIFICKIB)
	{
		GameSettingConfig.SetInt(Singleton<AccountNetCmdHandler>.Instance.GetUID() + NEHNHAKBBHB.HJFBDKCEMMJ + LCHBIFICKIB, 1);
	}

	private void PGEEJINANMH()
	{
		OAOENDJEIOE = POCCCDAJGKG.LFEJBIAGOFG(Array.Empty<uint>());
		Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.DarkovBadgeDisplayChanged, null, null);
		ALBHLJGONPH();
	}

	public bool HJKDEAHPGOO(uint FGGOFDJBDKM)
	{
		NGGBAOMODNK dataById = LKPKEOCIFAI.JIBMJKOPLEJ.GetDataById(FGGOFDJBDKM, ignoreEmpty: true);
		if (dataById == null)
		{
			return false;
		}
		if (dataById.DJGPIFCAILJ == 1 || dataById.DJGPIFCAILJ == 3)
		{
			return LobbyHelper.AJNNEDLFFAO(dataById.FDKMFJFIDEI);
		}
		return false;
	}

	public void GGLJMNMIPJB(uint EBIKBKEKOHI)
	{
		FAHBAANPPGG.Add(EBIKBKEKOHI);
	}

	private void LIELOJONKOH(NFPPGADOEBC IHIJNGMLPPK)
	{
		if (MDKMJFGKKPK.KDLGOFFHGDH == IHIJNGMLPPK.KFADGNCMBGM.KDLGOFFHGDH)
		{
			MDKMJFGKKPK.JENMMJFKBCO = IHIJNGMLPPK.JENMMJFKBCO;
		}
	}

	public uint CPBNMFAKPBP()
	{
		int num = GameSettingConfig.GetInt($"{Singleton<AccountNetCmdHandler>.Instance.GetUID()}_lob_rand_eve_id");
		if (num == 0)
		{
			return 0u;
		}
		DateTime localDateTime = DateTimeOffset.FromUnixTimeSeconds(GameSettingConfig.GetInt($"{Singleton<AccountNetCmdHandler>.Instance.GetUID()}_lob_rand_eve_ts")).LocalDateTime;
		DateTime localDateTime2 = DateTimeOffset.FromUnixTimeSeconds(DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD()).LocalDateTime;
		if (localDateTime.Date == localDateTime2.Date)
		{
			return (uint)num;
		}
		return 0u;
	}

	public void DHBPGOFNMLF(uint PKKBGPMCCOA, uint OFJABDAKEHP, RepeatedField<uint> EMIPAMGGOOG)
	{
		if (FFFKEHBDACI == null)
		{
			FFFKEHBDACI = new INFPEFNEJMB(PKKBGPMCCOA);
			JKEILELKNDB(OFJABDAKEHP, EMIPAMGGOOG);
		}
	}

	public bool BKADJMLCHLK(uint EBIKBKEKOHI)
	{
		if (MIBPEAMAHKI == null)
		{
			return false;
		}
		if (MIBPEAMAHKI.EventId2Event.Count == 0)
		{
			return false;
		}
		if (MIBPEAMAHKI.EventId2Event.TryGetValue(EBIKBKEKOHI, out var value) && value.ANCLLGMIGPE())
		{
			return true;
		}
		return false;
	}

	public void MGGAJHAJJCK()
	{
		MGGJEEADLFK.Clear();
		MFCHMGHJFGH.Clear();
	}

	[KLHOELNDKEP]
	public void INLKJFCLBAI()
	{
		FNHPDPMGNFO();
	}

	public unsafe Action<Action> AMIKIKKOGLK(uint IPOPMAMCKGL, Action PFLAJCOKBBI, Action GIGPFOJDCLM = null, bool LDFDKFBCNIF = false, Action FFDDOLJDOJJ = null, KOOODOBOGBA.OFPKOLFGBEM NCIOMIIICEK = KOOODOBOGBA.OFPKOLFGBEM.Default)
	{
		BKEPEOFOMLI bKEPEOFOMLI = new BKEPEOFOMLI();
		bKEPEOFOMLI._003C_003E4__this = this;
		bKEPEOFOMLI.delay = LDFDKFBCNIF;
		bKEPEOFOMLI.onBeforeDelay = FFDDOLJDOJJ;
		bKEPEOFOMLI.noDelayExecution = PFLAJCOKBBI;
		bKEPEOFOMLI.onCancel = GIGPFOJDCLM;
		Action<Action> result = null;
		bKEPEOFOMLI.tempMetaData = new BIMHIAPDNGO(IPOPMAMCKGL);
		bool flag = bKEPEOFOMLI.tempMetaData.AEMNNNLIDJP.POEAKFJMHPM == 0;
		bKEPEOFOMLI.avgIsDay = bKEPEOFOMLI.tempMetaData.AEMNNNLIDJP.POEAKFJMHPM == 1;
		bool flag2 = bKEPEOFOMLI.tempMetaData.AEMNNNLIDJP.POEAKFJMHPM == 2;
		bool flag3 = LobbyHelper.ELPMFBDPLID();
		if (flag || bKEPEOFOMLI.avgIsDay == flag3 || flag2 == !flag3)
		{
			if (bKEPEOFOMLI.delay)
			{
				bKEPEOFOMLI.onBeforeDelay?.Invoke();
				result = (Action execution) =>
				{
					//IL_0006: Invalid comparison between Unknown and I4
					if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					if (/*Error near IL_0004: Stack underflow*/ < /*Error near IL_0004: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					*(_003F*)(nint)/*Error near IL_0005: Stack underflow*/ = /*Error near IL_0005: Stack underflow*/;
					if ((int)/*Error near IL_0008: Stack underflow*/ <= (int)checked((short)/*Error near IL_0006: Stack underflow*/))
					{
						/*Error: Invalid branch target*/;
					}
					if (/*Error near IL_0009: Stack underflow*/ == /*Error near IL_0009: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					/*Error near IL_0009: Read out of bounds.*/;
				};
			}
			else
			{
				bKEPEOFOMLI.noDelayExecution?.Invoke();
			}
		}
		else
		{
			AEGBCFICPLN CS_0024_003C_003E8__locals21 = new AEGBCFICPLN();
			CS_0024_003C_003E8__locals21.CS_0024_003C_003E8__locals1 = bKEPEOFOMLI;
			CS_0024_003C_003E8__locals21.targetRoom = LKPKEOCIFAI.JKHDOMDDFHL.GetDataById(IPOPMAMCKGL)?.GOPNHDMGGFL ?? 0;
			CS_0024_003C_003E8__locals21.needRoomSwitch = CS_0024_003C_003E8__locals21.targetRoom != 0 && MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.EEIEEAHLPLH != CS_0024_003C_003E8__locals21.targetRoom;
			string fCMKJABEDAA = HOMJKCMHFCE.OEFJKLGKDEC(CS_0024_003C_003E8__locals21.CS_0024_003C_003E8__locals1.avgIsDay ? 802301 : 802302);
			if (CS_0024_003C_003E8__locals21.CS_0024_003C_003E8__locals1.delay)
			{
				result = (Action execution) =>
				{
					CS_0024_003C_003E8__locals21.CS_0024_003C_003E8__locals1._003C_003E4__this.FMEKCLFDDMM(CS_0024_003C_003E8__locals21.CS_0024_003C_003E8__locals1.avgIsDay, CS_0024_003C_003E8__locals21.CS_0024_003C_003E8__locals1.tempMetaData, execution, CS_0024_003C_003E8__locals21.needRoomSwitch ? CS_0024_003C_003E8__locals21.targetRoom : 0u);
				};
			}
			MessageBox.DIONNNOHNPO(HOMJKCMHFCE.OEFJKLGKDEC(279050), fCMKJABEDAA, (object _) =>
			{
				if (CS_0024_003C_003E8__locals21.CS_0024_003C_003E8__locals1.delay)
				{
					CS_0024_003C_003E8__locals21.CS_0024_003C_003E8__locals1.onBeforeDelay?.Invoke();
				}
				else
				{
					CS_0024_003C_003E8__locals21.CS_0024_003C_003E8__locals1._003C_003E4__this.FMEKCLFDDMM(CS_0024_003C_003E8__locals21.CS_0024_003C_003E8__locals1.avgIsDay, CS_0024_003C_003E8__locals21.CS_0024_003C_003E8__locals1.tempMetaData, CS_0024_003C_003E8__locals21.CS_0024_003C_003E8__locals1.noDelayExecution, CS_0024_003C_003E8__locals21.needRoomSwitch ? CS_0024_003C_003E8__locals21.targetRoom : 0u);
				}
			}, (object _) =>
			{
				CS_0024_003C_003E8__locals21.CS_0024_003C_003E8__locals1.onCancel?.Invoke();
			}, null, null, null, null, null, NCIOMIIICEK);
		}
		return result;
	}

	public void PCMHCFFOPKB(uint OFGMMMIOIML)
	{
		if (!KJLHHLOMPCL)
		{
			MOHPAIPJLLC();
		}
		if (KDKFFPCBDIG == null || KDKFFPCBDIG.Count == 0)
		{
			return;
		}
		foreach (NOIEPNFADMM item in new List<NOIEPNFADMM>(KDKFFPCBDIG))
		{
			if (item.PKKACPLBJDE == OFGMMMIOIML && KCMJMPKJLCD(item))
			{
				KDKFFPCBDIG.Remove(item);
			}
		}
	}

	public void EIIHFHAJMCL(FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		MMPPDCPGKCD dKMPBDOFJNA = new MMPPDCPGKCD();
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA);
		MILKBGHHEEE dKMPBDOFJNA2 = new MILKBGHHEEE();
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA2, JJKNCOLEFOO);
	}

	private void GONMAAJBAIJ()
	{
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<GLIFCDCKOAJ>(AFKDMDMGOAJ.MsgScLobbyBadgeUniform, HIELIONMPAM);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<DAAFOPHHJCN>(AFKDMDMGOAJ.MsgScLobbyBadgeUniformPinning, CGLJIJCDOIA);
	}

	public void FNHBDOBFPCD(uint IPOPMAMCKGL, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		GLHLHBJFFGN gLHLHBJFFGN = new GLHLHBJFFGN();
		gLHLHBJFFGN.LIIDPALFCAF = IPOPMAMCKGL;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(gLHLHBJFFGN, JJKNCOLEFOO);
	}

	public RepeatedField<int> LJKNHCGJBOO()
	{
		return new RepeatedField<int>
		{
			CIKJEHLNBCI,
			(int)AGKBNGOCHKH.FGGOFDJBDKM,
			(int)(AGKBNGOCHKH.DNCMOGJBHBO.x * (float)MKEMAJFGGCH),
			(int)(AGKBNGOCHKH.DNCMOGJBHBO.y * (float)MKEMAJFGGCH),
			(int)(AGKBNGOCHKH.DNCMOGJBHBO.z * (float)MKEMAJFGGCH),
			(int)(AGKBNGOCHKH.LGCOLNMHNPH.x * (float)MKEMAJFGGCH),
			(int)(AGKBNGOCHKH.LGCOLNMHNPH.y * (float)MKEMAJFGGCH),
			(int)(AGKBNGOCHKH.LGCOLNMHNPH.z * (float)MKEMAJFGGCH),
			(int)(AGKBNGOCHKH.NEPKDKIAMII * (float)MKEMAJFGGCH),
			(int)(AGKBNGOCHKH.KMAACKLHOIP.x * (float)MKEMAJFGGCH),
			(int)(AGKBNGOCHKH.KMAACKLHOIP.y * (float)MKEMAJFGGCH),
			(int)(AGKBNGOCHKH.KMAACKLHOIP.z * (float)MKEMAJFGGCH),
			(int)(AGKBNGOCHKH.IEHDPEODBCF.x * (float)MKEMAJFGGCH),
			(int)(AGKBNGOCHKH.IEHDPEODBCF.y * (float)MKEMAJFGGCH),
			(int)(AGKBNGOCHKH.IEHDPEODBCF.z * (float)MKEMAJFGGCH)
		};
	}

	public FFOKLPLMDBJ PEJCGLEIAJI(uint MAPBNAFHLBB)
	{
		foreach (KeyValuePair<uint, List<FFOKLPLMDBJ>> item in DNMJLHPDNFA)
		{
			foreach (FFOKLPLMDBJ item2 in item.Value)
			{
				if (item2.NDOJOCLFNJM == MAPBNAFHLBB)
				{
					return item2;
				}
			}
		}
		return null;
	}

	public void PBDLKLEIFMM(FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		if (!Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.LobbyFestival))
		{
			JJKNCOLEFOO?.Invoke(-1000002);
			return;
		}
		CMOLAENLOKE dKMPBDOFJNA = new CMOLAENLOKE();
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, JJKNCOLEFOO);
	}

	public void PMDAJNFLJKP(FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		PJGNLALNGDJ dKMPBDOFJNA = new PJGNLALNGDJ();
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, JJKNCOLEFOO);
	}

	private void HBNKJDMCDAF()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(BCEMBMPDFGJ.OnAvg3DFinalEnd, IHLDELEEGNP);
		Singleton<MessageSystemEx>.Instance.RemoveListener(BEPKGMHGKDF.PartyNodeBattleEnd, LHKGICMEMMO);
		Singleton<MessageSystemEx>.Instance.RemoveListener(BEPKGMHGKDF.PartyInteractItemFadeInEnd, LCMEKANJMEB);
		Singleton<MessageSystemEx>.Instance.RemoveListener(BEPKGMHGKDF.ChangeAnimaDoor, PPNBBKEFDOB);
		Singleton<MessageSystemEx>.Instance.RemoveListener(BEPKGMHGKDF.PartyInteractPhotoComplete, JEDJGIFPADJ);
		Singleton<MessageSystemEx>.Instance.RemoveListener(BEPKGMHGKDF.PartyUnlockFurniture, POFFFDHCHFC);
		Singleton<MessageSystemEx>.Instance.RemoveListener(BEPKGMHGKDF.PartyOpenDoor, LMHJCOCCPJD);
	}

	public string DLGGKDPMJHB(int DLENGHKMLKF)
	{
		if (DLENGHKMLKF <= 0 || DLENGHKMLKF > BDLODFECBLA.Count)
		{
			return "";
		}
		if (MFOJJCADFLK.FNGCCMMKDEK(BDLODFECBLA.get_Item(DLENGHKMLKF - 1)))
		{
			return string.Format(HOMJKCMHFCE.OEFJKLGKDEC(810008), DLENGHKMLKF.ToString("00"));
		}
		return BDLODFECBLA.get_Item(DLENGHKMLKF - 1);
	}

	public static bool PCLGMFHGCAL()
	{
		return HOMJKCMHFCE.LCKCNCHCODK(PJLMOCJOOLN, HOMJKCMHFCE.AMIMOHLAOML.Lobby);
	}

	private CoreLobbyEvent BGGKMHEHABJ()
	{
		List<CoreLobbyEvent> list = MACIOGNMHOF<CoreLobbyEvent>().Where((CoreLobbyEvent e) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xF4*/;
		}).ToList();
		if (list.Count > 0)
		{
			return list.get_Item(0);
		}
		return null;
	}

	public void GNDDAICCFHE()
	{
		LoggerHelper.Info("[LobbyPartyMission] [NetCmdLobbyData] UpdateAvailableReviewingMissionNodes.");
		bool flag = true;
		foreach (KGMCKCGNLHH value in JIKPDDCMFCP.NCMEIHFIDKA.Values)
		{
			if (value.PFHPKCEANMK == KGMCKCGNLHH.LJHICHKABBF.NotAvailable)
			{
				HENJLBLGAEP(value);
				if (value.NFPHIGDBHBG || value.KALMNFALCDB(GLACPPFOGAM))
				{
					flag = false;
				}
			}
		}
		foreach (KGMCKCGNLHH value2 in JIKPDDCMFCP.NCMEIHFIDKA.Values)
		{
			if (value2.PFHPKCEANMK != KGMCKCGNLHH.LJHICHKABBF.Completed)
			{
				continue;
			}
			bool flag2 = false;
			foreach (uint item in value2.JMHKANMJGPN)
			{
				if (IBGHFJAMJMF.get_Item(item).PFHPKCEANMK == KGMCKCGNLHH.LJHICHKABBF.NotAvailable)
				{
					flag2 = true;
					break;
				}
			}
			if (flag2 && !DNMKIFPEHNP.Contains(value2))
			{
				DNMKIFPEHNP.Add(value2);
			}
		}
		DNMKIFPEHNP = ((IEnumerable<KGMCKCGNLHH>)DNMKIFPEHNP).OrderBy((Func<KGMCKCGNLHH, uint>)((KGMCKCGNLHH d) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = (sbyte)/*Error near IL_0003: Stack underflow*/;
			/*Error near IL_0003: Unknown opcode: 0xCB*/;
		})).ToList();
		if (flag)
		{
			Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.ENBAFMLACDM(1f, null, Ease.Linear, EECHJBEKAJE: false);
		}
		Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.PartyNodeUpdate, null, null);
	}

	public bool KOPIMPOAMIE()
	{
		uint num = Singleton<KCCEOAPFOEH>.Instance.CBPPKGOOKKL;
		uint cGHFLKCLPIG = Singleton<KCCEOAPFOEH>.Instance.MLKJCANDMGC.CGHFLKCLPIG;
		uint num2 = num - cGHFLKCLPIG;
		int num3 = Singleton<KCCEOAPFOEH>.Instance.MBMKNNBPBHF;
		if (num2 >= num3)
		{
			return false;
		}
		if (cGHFLKCLPIG != 0 && !Singleton<KCCEOAPFOEH>.Instance.APCHLAOOHJO)
		{
			return true;
		}
		return false;
	}

	public void OCBFDFEIANE()
	{
		GMFFMHPIGJH = BNBIEELLEML.MNCMHKPLCMO(OFNCMHFOJHJ);
		Singleton<EFGLCGLPMEC>.Instance.GILEHBMCMHA();
	}

	private bool KCMJMPKJLCD(NOIEPNFADMM MJJDLJOKAIP)
	{
		if (!HNLDGOADFIB(MJJDLJOKAIP))
		{
			return false;
		}
		BKOOLFOJGHD.Remove(MJJDLJOKAIP);
		if (EMFGHAOPMNL.Contains(MJJDLJOKAIP))
		{
			LoggerHelper.Info("已解锁，重复添加未读" + MJJDLJOKAIP.IHCHOJFOAAJ);
		}
		else
		{
			EMFGHAOPMNL.Add(MJJDLJOKAIP);
		}
		if (OPDBKJBKFCB.Contains(MJJDLJOKAIP))
		{
			LoggerHelper.Info("已解锁，重复添加解锁" + MJJDLJOKAIP.IHCHOJFOAAJ);
		}
		else
		{
			OPDBKJBKFCB.Add(MJJDLJOKAIP);
		}
		PGCDLFJOLEL.JLMFMPLFJFL("UnReadLobbyInteractIdKey" + MJJDLJOKAIP.IHCHOJFOAAJ, 1);
		return true;
	}

	public bool AJELDMEBJPG()
	{
		foreach (OOCMCAKJEOO item in MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FurnitureMgr.OLPFBCODHBE(MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.EEIEEAHLPLH))
		{
			if (item.JBOMIDILOMG == PJGBHLNFILI.Open || item.JBOMIDILOMG == PJGBHLNFILI.Waiting)
			{
				return false;
			}
		}
		return true;
	}

	public List<uint> LJEKLLIJNHP(uint GDMIIBJCHPI)
	{
		HALIBMEIGFH dataById = LKPKEOCIFAI.IHHMNNLBKKK.GetDataById(GDMIIBJCHPI);
		if (dataById == null)
		{
			return new List<uint>();
		}
		return dataById.CBNANIEIDMO.ToList();
	}

	public GMABEGALFID CKOBNMAMLOK()
	{
		if (MDKMJFGKKPK == null || MDKMJFGKKPK.KDLGOFFHGDH == 0)
		{
			return null;
		}
		GMABEGALFID result = null;
		foreach (GMABEGALFID item in LKPKEOCIFAI.CJIHFKBNOPN.GetList())
		{
			result = item;
			if (MDKMJFGKKPK.LDGIGHCJCIM >= item.LPPGMCFOACF[0] && MDKMJFGKKPK.LDGIGHCJCIM < item.LPPGMCFOACF[1])
			{
				break;
			}
		}
		return result;
	}

	public void DJNIEHLLFEJ(uint MKCJOCBBDMM)
	{
		DKOEIHFJPBI.Add(MKCJOCBBDMM);
	}

	public bool NHJBHCKPBDI(uint ANMNDKFBGLL)
	{
		return HOMJKCMHFCE.LCKCNCHCODK(ANMNDKFBGLL, HOMJKCMHFCE.AMIMOHLAOML.LobbyOutfit);
	}

	public void JKGKEAIPIJE(uint PKKBGPMCCOA, uint OFJABDAKEHP, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		HHEAJNBEHFA hHEAJNBEHFA = new HHEAJNBEHFA();
		ADOINNKAGBJ aDOINNKAGBJ = new ADOINNKAGBJ();
		aDOINNKAGBJ.BJHIGAPDGBP = PKKBGPMCCOA;
		aDOINNKAGBJ.HLONONMPEDJ = OFJABDAKEHP;
		hHEAJNBEHFA.DGDCMHNACAL = aDOINNKAGBJ;
		OKNFPCJGFCK();
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(hHEAJNBEHFA, JJKNCOLEFOO);
	}

	public void DGKMDNPMBJN()
	{
		if (NHIGCKAJLMG.Count <= 0)
		{
			return;
		}
		GDBICFKMHBK gDBICFKMHBK = new GDBICFKMHBK();
		foreach (uint item in NHIGCKAJLMG)
		{
			gDBICFKMHBK.JAPKGJOGGIM.Add(item);
			HBFHFCJDMED.Remove(item);
		}
		NHIGCKAJLMG.Clear();
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(gDBICFKMHBK);
	}

	public int KJJHFLMDDCF(uint FGGOFDJBDKM)
	{
		GFCGCMCCLPA.TryGetValue(FGGOFDJBDKM, out var value);
		MJHMAAIMLDN.TryGetValue(FGGOFDJBDKM, out var value2);
		if (value == 0 && value2 != null && value2.Count > 0)
		{
			return -1;
		}
		return (int)value;
	}

	public bool JANFHEFGGPD(uint DIFPDBHBDAA)
	{
		if (!HOMJKCMHFCE.LCKCNCHCODK(DIFPDBHBDAA, HOMJKCMHFCE.AMIMOHLAOML.Handmade))
		{
			return false;
		}
		return LKPKEOCIFAI.AKBPJDNDBLC.GetDataById(DIFPDBHBDAA, ignoreEmpty: true) != null;
	}

	public static bool MCFDHJHEOED(KIDLKBDFPBL AKOPIEPIMGE, uint FGGOFDJBDKM)
	{
		if (AKOPIEPIMGE.HJPKPEDKABM == ANKIMELBECF.Free)
		{
			BEJOBBHMBNI dataById = LKPKEOCIFAI.BIGAMEPBFIF.GetDataById(AKOPIEPIMGE.FELJPPCKCLO);
			if (dataById != null)
			{
				return BNFCCKMOAOF(dataById.ONFNKGIOIAH) == FGGOFDJBDKM;
			}
			return false;
		}
		return AKOPIEPIMGE.IDCDOBMGOKG == FGGOFDJBDKM;
	}

	public JNGBJHABHNP NBMGDMNNGPB(uint FGGOFDJBDKM)
	{
		JNGBJHABHNP jNGBJHABHNP = new JNGBJHABHNP();
		jNGBJHABHNP.GIKCODBAOOE(FGGOFDJBDKM);
		return jNGBJHABHNP;
	}

	public bool DEHAMMLHEHA(uint LCHBIFICKIB)
	{
		return (LKPKEOCIFAI.KPOFKNJGCFK.GetDataById(LCHBIFICKIB)?.APLNPAKBEMJ ?? 0) != 0;
	}

	public void JNNCDCMLLMG(uint OFJABDAKEHP)
	{
		LoggerHelper.Info($"[LobbyPartyMission] [NetCmdLobbyData] CompleteReviewingMissionSection section: {OFJABDAKEHP}.");
		if (JIKPDDCMFCP.ALDEGNPEDKB())
		{
			LoggerHelper.Info($"[LobbyPartyMission] [NetCmdLobbyData] CompleteReviewingMissionSection Success section: {OFJABDAKEHP}.");
			JIKPDDCMFCP.BECIBPDDHNL();
		}
		else
		{
			LoggerHelper.Info($"[LobbyPartyMission] [NetCmdLobbyData] CompleteReviewingMissionSection Failed section: {OFJABDAKEHP}.");
		}
	}

	private void CPGOEMNNMOC(DCMHCMMBGIJ IHIJNGMLPPK)
	{
		MDKMJFGKKPK.NBIAPIJPCMO = IHIJNGMLPPK.KFADGNCMBGM.LDGIGHCJCIM;
	}

	private void APIOGLLNOMO(BDPBNDNFJPO PDNKENOEABP, GPLIILIHENO GKLMPDFEGLD)
	{
		string[] array = GKLMPDFEGLD.DEEEGGEBJLL.Split(',');
		for (int i = 0; i < array.Length; i++)
		{
			string[] array2 = array[i].Split(':');
			if (array2.Length == 2)
			{
				uint.TryParse(array2[0], out var result);
				uint.TryParse(array2[1], out var result2);
				PDNKENOEABP.BKFANBEDHJN.Add(result, result2);
			}
		}
	}

	public ANPEJKABBJA NIMEFCPJJAB()
	{
		return OFNCMHFOJHJ;
	}

	public List<DJHIIOKMHGH> JNBGFPPIGCD(uint IMMJDDPMPDO = 0u)
	{
		if (IMMJDDPMPDO == 0)
		{
			IMMJDDPMPDO = OKGGAIJMDKK;
		}
		CMDCNJFGHFE();
		List<DJHIIOKMHGH> list = KFEGGCDOFAP(IMMJDDPMPDO)?.BAMCAIBECLO.Values.ToList() ?? new List<DJHIIOKMHGH>();
		GCMMNDGHFJP(list);
		return list;
	}

	public void HEEEPONCIDG(FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		EABLHIJKAHG();
		if (!MBHIACBCHMG())
		{
			JJKNCOLEFOO?.Invoke(0);
			return;
		}
		KJALBABADNO kJALBABADNO = new KJALBABADNO();
		kJALBABADNO.NLCEOGLCJCH = DAECCEJLGBO.FinessGame;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(kJALBABADNO, JJKNCOLEFOO);
	}

	public void NKDBDALCLGP()
	{
		Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("Main/Lobby/PartyPlotEntrance/MultiPersion");
		for (int i = 0; i < KNOIGBGHNAJ.Count; i++)
		{
			Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN(DIMDDAKHCEB.HMMECJOIDJG(KNOIGBGHNAJ.get_Item(i)));
		}
	}

	public void MHHFBNKGEOI(uint MKCJOCBBDMM)
	{
		MBFADFONNLK.Add(MKCJOCBBDMM);
	}

	public int PPDCAOMGABG()
	{
		List<ADFEIBNANCI> list = ECFABLCFKOP();
		int num = 0;
		foreach (ADFEIBNANCI item in list)
		{
			switch (PPDCAOMGABG(item.NFNNCOGKONI))
			{
			case 1:
				num = 1;
				break;
			case 2:
				if (num != 1)
				{
					num = 2;
				}
				break;
			}
		}
		return num;
	}

	private void MCECNABOFLI(ONGCGADDBOI DKMPBDOFJNA)
	{
		string PGJKIKKCAPJ = string.Empty;
		if (DKMPBDOFJNA == null || DKMPBDOFJNA.NEHAAJCANMG == 0 || !HGGEENAICLP(DKMPBDOFJNA.NEHAAJCANMG, out PGJKIKKCAPJ) || !KDLPIMMJOOH.HLCMLHODOEA(DKMPBDOFJNA.NEHAAJCANMG, JIDIBNEGNEA.LEFKNFDGGGJ(), JIDIBNEGNEA.IKHFGEBEKLH(), out var MJCKAFAFJCH, out PGJKIKKCAPJ))
		{
			LoggerHelper.Error("[DarkovLoot] SC_LobbyDarkShowcaseChangeSeason invalid response: " + PGJKIKKCAPJ + ".");
			return;
		}
		LEJFOMMKKKK = false;
		AMKCNNNOICL(MJCKAFAFJCH);
	}

	private void GCJIAJAKLNB(GBAKEOOCGBH CBJNHMPKKCN)
	{
		MIBPEAMAHKI = new LobbyEventManagerData();
		MIBPEAMAHKI.MPCNKJNKGOL(null);
		IAPOELPMFMD = new Dictionary<uint, bool>(CBJNHMPKKCN.NPBCDFCGMHO);
		BMANFCANKEG = new Dictionary<uint, PHLLHIOEKEE>(CBJNHMPKKCN.HHKKPMPJPNG);
		GAMDNPKLKMK = CBJNHMPKKCN.PFJDPKLMFBG;
		EMFLMBNBBDI = CBJNHMPKKCN.OOPLNNCGHJD;
		MEIHICOKLHD = CBJNHMPKKCN.JCMFPABFIDI;
		HCHBJEMGAFF = CBJNHMPKKCN.BDDPEOPODPE;
		JDFLNEIDEHP();
		OKHGJODCDLJ();
	}

	private void FAHCPPBEPPM(GNJNKPGNDJO IHIJNGMLPPK)
	{
		if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr != null)
		{
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.NLDFGLOGCIC(IHIJNGMLPPK.COEMAKJKJKP);
		}
	}

	public bool IGOBFOFIBIG(uint BIICPDOLGOP)
	{
		if (BKOOLFOJGHD == null || BKOOLFOJGHD.Count == 0)
		{
			return false;
		}
		foreach (NOIEPNFADMM item in BKOOLFOJGHD)
		{
			if (item.IHCHOJFOAAJ == BIICPDOLGOP)
			{
				return true;
			}
		}
		return false;
	}

	[CompilerGenerated]
	private void IIJPOMNDPIF()
	{
		PNMGBEFBAED();
	}

	private bool MLGNCCODGOO(uint GLMHFKJLMDP, uint JACONMNICNN, uint JFFCBKFJCGF)
	{
		if (Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(GLMHFKJLMDP) == null)
		{
			return false;
		}
		if (!Singleton<CPEBOKAGMIK>.Instance.IGEOKNILOCF(JACONMNICNN))
		{
			return false;
		}
		if (GLMHFKJLMDP == 0)
		{
			return false;
		}
		if (JACONMNICNN == 0)
		{
			return false;
		}
		return true;
	}

	public void KGKMIJCLIGA(Action JJKNCOLEFOO = null)
	{
		BGGBFACCJBF CS_0024_003C_003E8__locals8 = new BGGBFACCJBF();
		CS_0024_003C_003E8__locals8._003C_003E4__this = this;
		CS_0024_003C_003E8__locals8.callback = JJKNCOLEFOO;
		Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.ANKIKPLJDEB(1f);
		if (FNFCBFNIDGP != 0)
		{
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.LKJIOCONNNG(FNFCBFNIDGP, () =>
			{
				Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.ENBAFMLACDM(0.3f);
				if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.EEIEEAHLPLH == CS_0024_003C_003E8__locals8._003C_003E4__this.FNFCBFNIDGP)
				{
					MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.FJOCHNHAOLH(CS_0024_003C_003E8__locals8._003C_003E4__this.DOPDCKHCOBN, CS_0024_003C_003E8__locals8._003C_003E4__this.KKPLDDJMHDF);
				}
				MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.FGGOBLEBCAP(NMBFAHLNFFF: true);
				MonoSingleton<LobbyHelper>.IMEHFOJFKKB.EventManager.PABMNOPOPGP = false;
				CS_0024_003C_003E8__locals8.callback?.Invoke();
				CS_0024_003C_003E8__locals8._003C_003E4__this.FNFCBFNIDGP = 0u;
			});
		}
		else
		{
			Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.ENBAFMLACDM(0.3f);
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.FGGOBLEBCAP(NMBFAHLNFFF: true);
			CS_0024_003C_003E8__locals8.callback?.Invoke();
		}
	}

	public RepeatedField<uint> HKJJGCHLGDG()
	{
		if (MBBPPKDJBKD == null || MBBPPKDJBKD.OLFKAJOBCHO == null)
		{
			return new RepeatedField<uint>();
		}
		return MBBPPKDJBKD.OLFKAJOBCHO.MBKDIPHKEFF;
	}

	public void DCIDJKHHIFD(uint KOKKEMABOMA, uint MAPBNAFHLBB, uint BBDLNIAODFB, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		ALPGMFELLNJ aLPGMFELLNJ = new ALPGMFELLNJ();
		uint num = 0u;
		num |= BBDLNIAODFB;
		num |= MAPBNAFHLBB << 8;
		num |= KOKKEMABOMA << 16;
		aLPGMFELLNJ.AHECBGOILFI.Add(num);
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(aLPGMFELLNJ, JJKNCOLEFOO);
	}

	public void LEBEEKEKDHN(uint DLENGHKMLKF, uint FGGOFDJBDKM, Action<JNGBJHABHNP> PJOEPJLIBJB = null)
	{
		LJNFBGEEPDB CS_0024_003C_003E8__locals18 = new LJNFBGEEPDB();
		CS_0024_003C_003E8__locals18._003C_003E4__this = this;
		CS_0024_003C_003E8__locals18.roomId = FGGOFDJBDKM;
		CS_0024_003C_003E8__locals18.schemeId = DLENGHKMLKF;
		CS_0024_003C_003E8__locals18.cb = PJOEPJLIBJB;
		JNGBJHABHNP jNGBJHABHNP = KCPMBMNDJLK(CS_0024_003C_003E8__locals18.roomId, CS_0024_003C_003E8__locals18.schemeId);
		CS_0024_003C_003E8__locals18.room = NBMGDMNNGPB(CS_0024_003C_003E8__locals18.roomId);
		JADLGHDNFMB jADLGHDNFMB = new JADLGHDNFMB();
		jADLGHDNFMB.PMKJECNDEND = CS_0024_003C_003E8__locals18.schemeId;
		jADLGHDNFMB.IDCDOBMGOKG = CS_0024_003C_003E8__locals18.roomId;
		jADLGHDNFMB.MOLMKCBPIAH = ((jNGBJHABHNP == null) ? CS_0024_003C_003E8__locals18.room.LOFOELMBDBM : jNGBJHABHNP.LOFOELMBDBM);
		jADLGHDNFMB.GNLIGLGICJE = ByteString.FromBase64(CS_0024_003C_003E8__locals18.room.CKEOLNKEMKO);
		jADLGHDNFMB.PIMLJOBOJCL = false;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(jADLGHDNFMB, (int no) =>
		{
			if (no.PDGJBGCPCDD())
			{
				CS_0024_003C_003E8__locals18._003C_003E4__this.PILJOAKKLPL(CS_0024_003C_003E8__locals18.roomId).set_Item(CS_0024_003C_003E8__locals18.schemeId, CS_0024_003C_003E8__locals18.room);
			}
			CS_0024_003C_003E8__locals18.cb?.Invoke(CS_0024_003C_003E8__locals18.room);
		});
	}

	private bool GKLEIDLCGOD(BaseLobbyEvent ENHBGFAPOJE)
	{
		if (ENHBGFAPOJE == null)
		{
			return false;
		}
		if (IKPBJECBPNO(ENHBGFAPOJE))
		{
			ENHBGFAPOJE.ExecuteTime = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
			HMCHCGOPFNH(ENHBGFAPOJE);
			AGLPMHNLMNG(ENHBGFAPOJE);
			return true;
		}
		return false;
	}

	private void MPDCGGAMBHE(OMENFFOMMFN DMLAAAJAFLL)
	{
		OFNCMHFOJHJ = DMLAAAJAFLL.HJAEKIHJNBF;
		GMFFMHPIGJH = BNBIEELLEML.MNCMHKPLCMO(OFNCMHFOJHJ);
		AOBFACAPPDM.Clear();
		AOBFACAPPDM.AddRange(DMLAAAJAFLL.IJHBMDMMFHG);
		BDLODFECBLA.Clear();
		for (int i = 0; i < AOBFACAPPDM.Count; i++)
		{
			BDLODFECBLA.Add(AOBFACAPPDM.get_Item(i).MOLMKCBPIAH);
		}
		Singleton<EFGLCGLPMEC>.Instance.GILEHBMCMHA(CPFCLBDEDNB: true, CBNEMNODJAG: true);
		Singleton<EFGLCGLPMEC>.Instance.EAODHKKKBMC();
	}

	public void KOOGOLLMCKG(bool CCIOFBBPPBH)
	{
		if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB == null)
		{
			return;
		}
		if (!AJELDMEBJPG())
		{
			PDOCNHDPILG.LMNJKPJOPIG(801609);
			return;
		}
		AGKBNGOCHKH.FGGOFDJBDKM = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.EEIEEAHLPLH;
		Camera camera = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.IDIFDAKBCOE;
		AGKBNGOCHKH.DNCMOGJBHBO = camera.transform.position;
		AGKBNGOCHKH.LGCOLNMHNPH = camera.transform.eulerAngles;
		AGKBNGOCHKH.NEPKDKIAMII = camera.fieldOfView;
		Transform transform = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.LBOBFOJNCCN();
		AGKBNGOCHKH.KMAACKLHOIP = transform.position;
		AGKBNGOCHKH.IEHDPEODBCF = transform.eulerAngles;
		Singleton<AccountNetCmdHandler>.Instance.CFOFOOGPNDD();
		if (CCIOFBBPPBH)
		{
			Singleton<EBENCENPCAO>.Instance.LMCBIKNFMDJ(EBENCENPCAO.FNHMFCIFOKN, (int ret) =>
			{
				if (ret == -1000001)
				{
					Singleton<EBENCENPCAO>.Instance.JMJBOPOFNGL(EBENCENPCAO.FNHMFCIFOKN);
					Singleton<EBENCENPCAO>.Instance.ODGHLAEHJIJ(EBENCENPCAO.FNHMFCIFOKN);
					PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(113008));
				}
			});
		}
		else
		{
			PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(113008));
		}
	}

	private void EPEAEHGBKLI(DFOMGCNHBLF IHIJNGMLPPK)
	{
		if (MDKMJFGKKPK.KDLGOFFHGDH == IHIJNGMLPPK.KFADGNCMBGM.KDLGOFFHGDH)
		{
			OEMGFNIOIGF = (int)(IHIJNGMLPPK.JENMMJFKBCO - MDKMJFGKKPK.JENMMJFKBCO);
			MDKMJFGKKPK.JENMMJFKBCO = IHIJNGMLPPK.JENMMJFKBCO;
			JAJFNHGFEDC = (int)(IHIJNGMLPPK.LDGIGHCJCIM - MDKMJFGKKPK.LDGIGHCJCIM);
			MDKMJFGKKPK.LDGIGHCJCIM = IHIJNGMLPPK.LDGIGHCJCIM;
		}
	}

	public bool MEPONDBHHKC()
	{
		if (JKHCGFBKENB != null)
		{
			return true;
		}
		return false;
	}

	public FOGKDJMNAMG PCMAIFIDFBI(uint FGGOFDJBDKM)
	{
		if (OFNCMHFOJHJ != null && OFNCMHFOJHJ.JHBJIBCCILG.ContainsKey(FGGOFDJBDKM))
		{
			return OFNCMHFOJHJ.JHBJIBCCILG[FGGOFDJBDKM];
		}
		return null;
	}

	private void OAKPFJKOLFM(OKHLHPLGODF GDGNLFJPCFD)
	{
		if (NJCNJHBENLF.TryGetValue(GDGNLFJPCFD.NFFKJPBFJEF, out var value))
		{
			value.PMJDMEGEPDK = GDGNLFJPCFD.PMJDMEGEPDK;
		}
		LKHFPGCABMD(HFGCHFIAHLA);
		LKHFPGCABMD(NAMHIFFPFHK);
	}

	public FFOKLPLMDBJ JFHGOCOJJEB(uint FODFCDFMHCG)
	{
		foreach (KeyValuePair<uint, List<FFOKLPLMDBJ>> item in DNMJLHPDNFA)
		{
			foreach (FFOKLPLMDBJ item2 in item.Value)
			{
				if (item2.OEEJMMKLOLE == FODFCDFMHCG)
				{
					return item2;
				}
			}
		}
		return null;
	}

	public void OKHGJODCDLJ()
	{
		CNNCAMAJCMO.Clear();
		JBNLHDFBLBP.Clear();
		for (int i = 0; i < KNOIGBGHNAJ.Count; i++)
		{
			if (!JBNLHDFBLBP.TryGetValue(KNOIGBGHNAJ.get_Item(i), out var value))
			{
				value = new List<uint>();
				JBNLHDFBLBP.set_Item(KNOIGBGHNAJ.get_Item(i), value);
			}
			RepeatedField<uint> repeatedField = LKPKEOCIFAI.BNDLBKLOKMB.GetDataById((uint)KNOIGBGHNAJ.get_Item(i))?.BJHIGAPDGBP;
			if (repeatedField == null)
			{
				continue;
			}
			for (int j = 0; j < repeatedField.Count; j++)
			{
				if (!HOMJKCMHFCE.LCKCNCHCODK(repeatedField[j], HOMJKCMHFCE.AMIMOHLAOML.LobbyEventConfig))
				{
					continue;
				}
				AJACDABMNED dataById = LKPKEOCIFAI.EEPAJDPCLIH.GetDataById(repeatedField[j]);
				IELHAICHKBE iELHAICHKBE = Singleton<ELCLECKEIGP>.Instance.NCLCOOHOLJN(dataById.EAHLKOBOILN);
				if (KNOIGBGHNAJ.get_Item(i) == AIGIFIDLNLN.RandomEvents)
				{
					if (iELHAICHKBE != IELHAICHKBE.Disable)
					{
						value.Add(repeatedField[j]);
						CNNCAMAJCMO.Add(repeatedField[j]);
					}
				}
				else
				{
					value.Add(repeatedField[j]);
					CNNCAMAJCMO.Add(repeatedField[j]);
				}
			}
		}
		NKDBDALCLGP();
	}

	public bool LBPMEPMJCDC(uint IHCHOJFOAAJ)
	{
		DateTime dateTime = DKPKAKAEJLO.ODOGCFLNIEM(DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD());
		return PGCDLFJOLEL.HMJGALHBBFB($"GymGame_Witness_{IHCHOJFOAAJ}_{OKGGAIJMDKK}_{dateTime.Year}_{dateTime.Month}_{dateTime.Day}", false);
	}

	public static string DIMCCCJKNLM(uint FGGOFDJBDKM)
	{
		return LKPKEOCIFAI.JIBMJKOPLEJ.GetDataById(FGGOFDJBDKM)?.NAIMIILIFKG?.EFBNCCHMFCE ?? "";
	}

	[KLHOELNDKEP]
	public void OHIEEJIEJDH(uint LCOENBNFJBE)
	{
		HHCIADLPDPD(LCOENBNFJBE);
	}

	public bool LIEGBCPFOOM()
	{
		foreach (DLCKIJMFIAL item in NFBEEBMJGGG)
		{
			KGPEDMPELBH dataById = LKPKEOCIFAI.GPPLGHBFOMK.GetDataById(item.OFKAECKPDPN.OLJNLKIMMFB);
			if (dataById == null)
			{
				continue;
			}
			foreach (uint item2 in dataById.NCJEBBJBGDG)
			{
				if (Singleton<JIOGEJPBIEP>.Instance.LEALLLBDBLN(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.ButtGameV2, item2) != PNJFNFMIEAA.Received)
				{
					return false;
				}
			}
		}
		return true;
	}

	private void BBOKDDOPAKC()
	{
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<AMOFIBNAOFO>(AFKDMDMGOAJ.MsgScLobbyPlantInfo, FBCDLNHMFNM);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<DFJJCJIEFOF>(AFKDMDMGOAJ.MsgScLobbyPlantNew, CMAHNMMMNDA);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<MPFPGKLNEOG>(AFKDMDMGOAJ.MsgScLobbyPlantWater, LBKMJLLHLBM);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<DFOMGCNHBLF>(AFKDMDMGOAJ.MsgScLobbyPlantAcce, EPEAEHGBKLI);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<KIODAPOBNGD>(AFKDMDMGOAJ.MsgScLobbyPlantPick, PNAIOPGKJJA);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<HABEMPHHGCO>(AFKDMDMGOAJ.MsgScLobbyPlantDig, HPJJOACKOMN);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<NFPPGADOEBC>(AFKDMDMGOAJ.MsgScLobbyPlantRescue, LIELOJONKOH);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<DCMHCMMBGIJ>(AFKDMDMGOAJ.MsgScLobbyPlantInvite, CPGOEMNNMOC);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<KINECLPFNEE>(AFKDMDMGOAJ.MsgScLobbyPlantSetPoint, IGBJLJFBLNB);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<EKHLFCEDFJM>(AFKDMDMGOAJ.MsgScLobbyPlantDress, NMDICANCCBB);
	}

	public void MLJLIHAFNKC()
	{
	}

	public void JKIMFKHPCBA(FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		MKCFMEEGBOC dKMPBDOFJNA = new MKCFMEEGBOC();
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, JJKNCOLEFOO);
	}

	private void CMDCNJFGHFE(uint IMMJDDPMPDO = 0u)
	{
		if (IMMJDDPMPDO == 0)
		{
			IMMJDDPMPDO = OKGGAIJMDKK;
		}
		JHGCJMHIIJA jHGCJMHIIJA = KFEGGCDOFAP(IMMJDDPMPDO);
		LJKFJEMCMJF dataById = LKPKEOCIFAI.ONAJJIPCMOL.GetDataById(IMMJDDPMPDO);
		if (dataById != null)
		{
			foreach (uint item in dataById.KJCIKGFCDEP)
			{
				if (!jHGCJMHIIJA.MIMHFEHMJDI.ContainsKey(item))
				{
					jHGCJMHIIJA.MIMHFEHMJDI.set_Item(item, new FMNHLNNEMIO
					{
						BJHIGAPDGBP = item,
						FMGBEOFMIDM = 0u,
						MOHBOENLPKG = false
					});
				}
			}
		}
		EAMNGFKBJKJ dataById2 = LKPKEOCIFAI.PAFCCDDLDOK.GetDataById(IMMJDDPMPDO);
		if (dataById2 == null)
		{
			return;
		}
		foreach (uint item2 in dataById2.FOCADKENHOP)
		{
			if (!jHGCJMHIIJA.BAMCAIBECLO.ContainsKey(item2))
			{
				jHGCJMHIIJA.BAMCAIBECLO.set_Item(item2, new DJHIIOKMHGH
				{
					BJHIGAPDGBP = item2,
					FMGBEOFMIDM = 0u,
					MOHBOENLPKG = false
				});
			}
		}
	}

	public void BPGINKKCGEE(BIMHIAPDNGO OCOBNKEAJOB, string FGLFAKPDCAB = "", Action EKKHGACDHMG = null)
	{
		JKHCGFBKENB = OCOBNKEAJOB;
		OEFFGLCEBLN = FGLFAKPDCAB;
		JKHCGFBKENB.JAHCDHJCNAE = FGLFAKPDCAB;
		APIGIKOIKOH = EKKHGACDHMG;
		FJLDELEMPCN = true;
	}

	public bool OHFGAHAMAPN(uint PLCELLCIPBA)
	{
		return Singleton<BJMKLHLNMJL>.Instance.PKDFMFKJBBC(162u, PLCELLCIPBA);
	}

	public FMNHLNNEMIO PMGJEKCEGKB(uint IHCHOJFOAAJ, uint IMMJDDPMPDO = 0u)
	{
		foreach (FMNHLNNEMIO item in JJKGJFHCBOC(IMMJDDPMPDO))
		{
			if (item.BJHIGAPDGBP == IHCHOJFOAAJ)
			{
				return item;
			}
		}
		return null;
	}

	private void GKNMPLLPDDM(HPHFMCLCAKI IHIJNGMLPPK)
	{
		MBBPPKDJBKD = IHIJNGMLPPK.EGIMDJAIKPH;
	}

	private void MKGNNEHCCGN()
	{
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<ELJKFCPJICJ>(AFKDMDMGOAJ.MsgScLobbyUpGrade, AMNEDOPJIPJ);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<IFIACAJEKHF>(AFKDMDMGOAJ.MsgScLobbyBuffInfo, FDHGLHCHDEL);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<NIKEFBOCILB>(AFKDMDMGOAJ.MsgScLobbyCookBuffUpgrade, DGJDKKDKNKN);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<CDLFPFAJKPF>(AFKDMDMGOAJ.MsgScLobbyStartCook, OEGDMHCKFCF);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<LHLHBEPIBPK>(AFKDMDMGOAJ.MsgScLobbyCookBuffRefresh, ACNAIKIDNJD);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<ADOBCGBGOEE>(AFKDMDMGOAJ.MsgScLobbyCookingProficiency, GEPEOKAEKNH);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<KHDKJCKEFAC>(AFKDMDMGOAJ.MsgScLobbyDishCook, JNFCIPFEFAN);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<IAOIBDGKFGE>(AFKDMDMGOAJ.MsgScLobbyDishIndexClaim, JFOMHHLDIAA);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<APNBJHAGKLP>(AFKDMDMGOAJ.MsgScLobbyDishIndexMilestoneClaim, ILEHPBAHNED);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<ODNLHDHKMPO>(AFKDMDMGOAJ.MsgScLobbyDishIndexFavorite, ODDNAGJMKEH);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<PNMLFKLKMIP>(AFKDMDMGOAJ.MsgScLobbyDishBuffUpdate, FEHKFMAIBEG);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<FFJLLBHONEG>(AFKDMDMGOAJ.MsgScLobbyCookingInfo, CCMJIPNOANK);
	}

	public void FELFLDCNHFD(uint FGGOFDJBDKM, uint LCHBIFICKIB, MapField<uint, uint> AADGPCEGBNP = null, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		CLLPAIEBCFO cLLPAIEBCFO = new CLLPAIEBCFO
		{
			IDCDOBMGOKG = FGGOFDJBDKM,
			FHIJJKLFAHG = LCHBIFICKIB
		};
		if (AADGPCEGBNP != null)
		{
			foreach (KeyValuePair<uint, uint> item in AADGPCEGBNP)
			{
				cLLPAIEBCFO.GPENOCLDAFF[item.Key] = item.Value;
			}
		}
		if (Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(cLLPAIEBCFO, JJKNCOLEFOO) == 0)
		{
			JJKNCOLEFOO?.Invoke(-1000002);
		}
		LoggerHelper.Info($"[CustomizeRoom] 应用主题 room={FGGOFDJBDKM} theme={LCHBIFICKIB} 外观数={AADGPCEGBNP?.Count ?? 0}");
	}

	private IEnumerable<TResult> MACIOGNMHOF<TResult>()
	{
		return KAALFCONENL.Events.OfType<TResult>();
	}

	public bool KINHEPLAPFO(uint GLMHFKJLMDP, uint GNLLDGGGEAG)
	{
		if (GLMHFKJLMDP == 0 || GNLLDGGGEAG == 0)
		{
			return false;
		}
		foreach (NOIEPNFADMM item in OPDBKJBKFCB)
		{
			if (item.PFGFLECNPJF == GLMHFKJLMDP && item.ELICMKOKKFL == GNLLDGGGEAG)
			{
				return true;
			}
		}
		return false;
	}

	public JPCGLJLEFIE MMEBNDACJAJ(uint NAJIIMOICOE)
	{
		NJLBAIADAGE dataById = LKPKEOCIFAI.PEBEFNNLGOJ.GetDataById(NAJIIMOICOE);
		long num = AOAODCOMLEK + dataById.PJGLDKEOBNI;
		if (DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() < num)
		{
			return JPCGLJLEFIE.TimeLocked;
		}
		if (dataById.IFAGECONKEA != 0)
		{
			NJLBAIADAGE dataById2 = LKPKEOCIFAI.PEBEFNNLGOJ.GetDataById(dataById.IFAGECONKEA);
			IPCFDFNBLDJ dataById3 = LKPKEOCIFAI.PIFBIAHOOKG.GetDataById(dataById2.FDNFFLFHOKF);
			if (dataById3 != null)
			{
				using IEnumerator<uint> enumerator = dataById3.OENEJHIJDPC.GetEnumerator();
				if (enumerator.MoveNext())
				{
					uint current = enumerator.Current;
					if (OCBPPEHODAH(current) != JPCGLJLEFIE.Finished)
					{
						return JPCGLJLEFIE.PreLocked;
					}
				}
			}
		}
		IPCFDFNBLDJ dataById4 = LKPKEOCIFAI.PIFBIAHOOKG.GetDataById(dataById.FDNFFLFHOKF);
		if (dataById4 != null)
		{
			foreach (uint item in dataById4.OENEJHIJDPC)
			{
				if (OCBPPEHODAH(item) == JPCGLJLEFIE.Finished)
				{
					return JPCGLJLEFIE.Finished;
				}
			}
		}
		return JPCGLJLEFIE.Unlocked;
	}

	public void FGIHGLLAOEC()
	{
		LoggerHelper.Info("[LobbyPartyMission] [NetCmdLobbyData] UpdateAvailableMissionSections.");
		foreach (AOCNCHBALPK value in LDODNLOMBNL.Values)
		{
			if (value.HKDJKMBBANP == AOCNCHBALPK.NNJBNKIHJJB.Locked)
			{
				OFPIHKDNFPH(value);
				if (value.HKDJKMBBANP == AOCNCHBALPK.NNJBNKIHJJB.InProgress)
				{
					EKENMLGLFNJ = value.NCMEIHFIDKA;
					LoggerHelper.Info($"[LobbyPartyMission] [NetCmdLobbyData] NewNode Start,doing SectionId: {value.HLONONMPEDJ}.");
				}
			}
		}
	}

	private void HAPNEGDGFPH()
	{
		if (APCMODMOLHD.Count > 0)
		{
			return;
		}
		JNPMBMOANCH dataById = LKPKEOCIFAI.FOBIDBHMBFK.GetDataById(50L);
		if (dataById == null)
		{
			return;
		}
		foreach (uint item in dataById.BJHIGAPDGBP)
		{
			if (!HOMJKCMHFCE.LCKCNCHCODK(item, HOMJKCMHFCE.AMIMOHLAOML.LobbyCookDish))
			{
				APCMODMOLHD.Add(LKPKEOCIFAI.KBOPGFPGOIA.GetDataById(item).LNJFNFJHPJH);
				break;
			}
		}
	}

	private void NPFCCBKKIBG(KEDLDNPFFKL BPNAMLNEDMJ)
	{
		HCHBJEMGAFF.AddRange(BPNAMLNEDMJ.KFADGNCMBGM.IAFGCNBFPMI);
		NKDBDALCLGP();
	}

	private void AMKCNNNOICL(KDLPIMMJOOH MJCKAFAFJCH)
	{
		JIDIBNEGNEA = MJCKAFAFJCH;
		Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.DarkovLootSnapshotChanged, null, null);
	}

	public List<AIGIFIDLNLN> CDHBBEEOGND()
	{
		return KNOIGBGHNAJ;
	}

	private void HIELIONMPAM(GLIFCDCKOAJ DKMPBDOFJNA)
	{
		OGLHEFOCICL(DKMPBDOFJNA.OIPKGCJPNGC.IBBMOGDENLI);
	}

	public bool DIKNPGBJHNM(uint PKKBGPMCCOA)
	{
		PGHHLLCJJJH dataById = LKPKEOCIFAI.EBBBJOHEIII.GetDataById(PKKBGPMCCOA);
		if (dataById == null)
		{
			LoggerHelper.Error($"[LobbyPartyMission] [NetCmdLobbyData] IsCurrentParty partyId: {PKKBGPMCCOA} config not found.");
			return false;
		}
		FIIHKPPPKLA dataById2 = LKPKEOCIFAI.ABDEIBIAMGA.GetDataById(dataById.OBEPKIONOOC);
		uint num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		if (num >= dataById2.PJGLDKEOBNI)
		{
			return num >= dataById2.DPNEGCDHJHI;
		}
		return false;
	}

	private int IJGPNKKICEP(MFIGHDBBMCJ CBJNHMPKKCN)
	{
		return 1;
	}

	private void MNIIFDLIKEA()
	{
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<GLIFCDCKOAJ>(AFKDMDMGOAJ.MsgScLobbyBadgeUniform, HIELIONMPAM);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<DAAFOPHHJCN>(AFKDMDMGOAJ.MsgScLobbyBadgeUniformPinning, CGLJIJCDOIA);
	}

	private void GANAPKDGHKI(ICOKDFDNGJB BPNAMLNEDMJ)
	{
		COMPJAGKDKN = false;
	}

	private void MFABBJDDGMO(CMOCFOGNGGA IHIJNGMLPPK)
	{
		if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr != null)
		{
			if (IHIJNGMLPPK.OMAPAFHFMIK != 0 && IHIJNGMLPPK.NMNNDHHFFIC == ADKKOFDHNJG.LobbyAvatarNpc)
			{
				MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.BFIHLAJFNAA(IHIJNGMLPPK.OMAPAFHFMIK);
			}
			else
			{
				MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.FIALNDPKNIC(IHIJNGMLPPK.OMAPAFHFMIK);
			}
		}
	}

	public bool BIPKFAEDICM()
	{
		LKPKEOCIFAI.JKHDOMDDFHL.ForcePreLoadAll();
		foreach (GAFMNKPDBBB item in LKPKEOCIFAI.JKHDOMDDFHL.GetList())
		{
			if (OFKKANLJHPP(item.IHCHOJFOAAJ) == CDMDIBCMDIF.Unlocked)
			{
				return true;
			}
		}
		return false;
	}

	public List<CKIOEKAGNNF> JPHDBEEABIE()
	{
		GFNNBICOCAF.Clear();
		GFNNBICOCAF.AddRange(GNIBIGABLIJ);
		return GFNNBICOCAF;
	}

	public void KKMIGEKBCBE()
	{
		ELPFIPIPNNC.Clear();
		KAFLLFACCKD dKMPBDOFJNA = new KAFLLFACCKD();
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA);
	}

	public bool MIBIBHGLLOB(uint ACOMAGONNML, uint IOFIAEPHKGL, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		if (!OKLFGBPGCNG(ACOMAGONNML, IOFIAEPHKGL, out var PGJKIKKCAPJ))
		{
			LoggerHelper.Error($"[DarkovLoot] CS_LobbyDarkShowcaseChangeSeasonWall rejected season {ACOMAGONNML}, wall {IOFIAEPHKGL}: {PGJKIKKCAPJ}.");
			return false;
		}
		if (IOFIAEPHKGL != 0 && Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(IOFIAEPHKGL, 0L) <= 0)
		{
			LoggerHelper.Error($"[DarkovLoot] CS_LobbyDarkShowcaseChangeSeasonWall rejected unowned wall {IOFIAEPHKGL}.");
			return false;
		}
		OIMDFNIBLGM oIMDFNIBLGM = new OIMDFNIBLGM();
		oIMDFNIBLGM.NEHAAJCANMG = ACOMAGONNML;
		oIMDFNIBLGM.FELJPPCKCLO = IOFIAEPHKGL;
		return Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(oIMDFNIBLGM, JJKNCOLEFOO) != 0;
	}

	public bool JHPDBPGDENA(out uint NIANKGLFHDK)
	{
		if (!PlayerPrefs.HasKey(IJECBCLPOAG) || !NJCNJHBENLF.ContainsKey(FDIMELPBLFN))
		{
			NIANKGLFHDK = 0u;
			return false;
		}
		NIANKGLFHDK = FDIMELPBLFN;
		return true;
	}

	private void PKBINIKBBKL(ANPEJKABBJA PAAMEFLHNON, uint FGGOFDJBDKM, MapField<uint, uint> AADGPCEGBNP)
	{
		if (PAAMEFLHNON == null)
		{
			return;
		}
		if (!PAAMEFLHNON.JHBJIBCCILG.TryGetValue(FGGOFDJBDKM, out var value))
		{
			value = new FOGKDJMNAMG();
			PAAMEFLHNON.JHBJIBCCILG.Add(FGGOFDJBDKM, value);
		}
		value.GPENOCLDAFF.Clear();
		foreach (KeyValuePair<uint, uint> item in AADGPCEGBNP)
		{
			value.GPENOCLDAFF[item.Key] = item.Value;
		}
	}

	public void BEPALJMGHDG()
	{
		OFPNBJBKEOG.Clear();
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FurnitureMgr.FKLOFBNCMEI();
	}

	private unsafe void KLOJBLGGLOJ(HKLOGCODAFL HOOENMGLEFD)
	{
		FIDHDFNDEDK((int msg) =>
		{
			//IL_0002: Invalid comparison between Unknown and F8
			if ((double)/*Error near IL_0004: Stack underflow*/ <= *(double*)5)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0009: Stack underflow*/ < /*Error near IL_0009: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0009: Unknown opcode: 0xAD*/;
		});
	}

	public void CJKNMMDIJMD()
	{
		OJFPNNPKJFB = false;
		EPMFCJNEFAE++;
		KNLLFDNGACH.Clear();
	}

	public void OBFIHMPOKAL(PIAFEAIJNEP CBJNHMPKKCN)
	{
		if (CBJNHMPKKCN.BKGCMKDGOLP?.DMCEFHHALJA != null && CBJNHMPKKCN.BKGCMKDGOLP.DMCEFHHALJA.ContainsKey(HADLJHNHFNC))
		{
			BFBECNMCDDJ = CBJNHMPKKCN.BKGCMKDGOLP.DMCEFHHALJA[HADLJHNHFNC];
			OMLEPPEFCEI();
			IGMIAMBKENA();
		}
		GFFHJNCPKGG(CBJNHMPKKCN);
	}

	public uint DGOPIFCFJHB()
	{
		return KOILPEHMBJO()?.DFIEAENAOEP ?? 106;
	}

	public void NDEFMOFJDJL()
	{
		if (Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.Lobby))
		{
			MIBPEAMAHKI = new LobbyEventManagerData();
			MIBPEAMAHKI.MPCNKJNKGOL(null);
			GAACHBDLGCF();
		}
	}

	public void KIFNJPCHOHE(BAOKGOCAALM KCIPCCIDDNC, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		APKEJBBGGCF aPKEJBBGGCF = new APKEJBBGGCF();
		foreach (MDLIGFFKGIA item in OAOENDJEIOE.KDJHGPCBHLB())
		{
			if (!KCIPCCIDDNC.KKFFJNGPEKD(item.DCPIPPLDOFG))
			{
				aPKEJBBGGCF.IBBMOGDENLI.Add(item.DCPIPPLDOFG, item.HFECNFHCGGM);
			}
		}
		foreach (MDLIGFFKGIA item2 in KCIPCCIDDNC.KDJHGPCBHLB())
		{
			aPKEJBBGGCF.IBBMOGDENLI.Add(item2.DCPIPPLDOFG, item2.HFECNFHCGGM);
		}
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(aPKEJBBGGCF, JJKNCOLEFOO);
	}

	private List<RandomLobbyEvent> KGFOEOFNEGJ()
	{
		return (from e in MACIOGNMHOF<RandomLobbyEvent>()
			where e.PCBFAMEPKDG()
			orderby e.EventWeight descending, e.EventId
			select e).ToList();
	}

	public bool EBLCDFNCHOG()
	{
		if (HADLJHNHFNC == 0)
		{
			return false;
		}
		uint num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		int num2;
		if (num >= AOAODCOMLEK)
		{
			num2 = ((num < ECFNEKGJFGI) ? 1 : 0);
			if (num2 != 0)
			{
				goto IL_0069;
			}
		}
		else
		{
			num2 = 0;
		}
		MessageBox.ShowTopMessageBox(HOMJKCMHFCE.OEFJKLGKDEC(64), HOMJKCMHFCE.OEFJKLGKDEC(272001), null, (object o) =>
		{
			uint fGGOFDJBDKM = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.EEIEEAHLPLH;
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.RoomMgr.IPKAMEFANOC(fGGOFDJBDKM);
			Singleton<KOOODOBOGBA>.Instance.CDKNLJENFCO();
		}, null, -100, showCancelButton: false);
		goto IL_0069;
		IL_0069:
		return (byte)num2 != 0;
	}

	public void PDJDJJFKKHN(uint MKCJOCBBDMM)
	{
		foreach (KeyValuePair<uint, List<JNJGMKLLICE>> item in JMMPKEOIJGL)
		{
			JNJGMKLLICE jNJGMKLLICE = null;
			foreach (JNJGMKLLICE item2 in item.Value)
			{
				if (item2.EJNJEKKMDMC == MKCJOCBBDMM)
				{
					jNJGMKLLICE = item2;
					break;
				}
			}
			if (jNJGMKLLICE != null)
			{
				item.Value.Remove(jNJGMKLLICE);
				break;
			}
		}
	}

	public static uint CHHIPDJJENF(uint DIFPDBHBDAA)
	{
		return LKPKEOCIFAI.AKBPJDNDBLC.GetDataById(DIFPDBHBDAA)?.OIAPNLFMIFI ?? 0;
	}

	public POAKFPDCHCF CPHBCOFAJJN(uint KOKKEMABOMA)
	{
		POAKFPDCHCF result = null;
		OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(KOKKEMABOMA);
		if (dataById.PAPJDGEPNMB == 164)
		{
			IHDMGCPOKLN dataById2 = LKPKEOCIFAI.IGOLFCOGOJG.GetDataById(dataById.FJOHFBDLKDH[0]);
			BDFCAFEJNNF dataById3 = LKPKEOCIFAI.EIFIJOAHBNO.GetDataById(dataById2.MEENMNCCEFJ);
			result = Singleton<KCCEOAPFOEH>.Instance.BAFNCNKPPJJ(dataById3.ONFNKGIOIAH[0]);
		}
		else if (dataById.PAPJDGEPNMB == 161)
		{
			CONDFODNIPL dataById4 = LKPKEOCIFAI.HENHKMNDKJH.GetDataById(dataById.FJOHFBDLKDH[0]);
			MJKGILDKGDH dataById5 = LKPKEOCIFAI.DNLBEKCAKKN.GetDataById(dataById4.LEJCBAAFINL);
			if (dataById5 != null)
			{
				result = Singleton<KCCEOAPFOEH>.Instance.BAFNCNKPPJJ(dataById5.HGDCIDANMCL[0]);
			}
		}
		return result;
	}

	public KGKELGJCHDC IDGBHMMFBCO(ulong EICKOKPLAJM)
	{
		foreach (KeyValuePair<uint, List<KGKELGJCHDC>> item in ADMGNMCCHIE)
		{
			foreach (KGKELGJCHDC item2 in item.Value)
			{
				if (item2.HOHEFNPLCLH == EICKOKPLAJM)
				{
					return item2;
				}
			}
		}
		return null;
	}

	public NNKFPFMNIHM COKIJKHGJHB(NNKFPFMNIHM AMMIMNMLBLG, uint IMMJDDPMPDO = 0u)
	{
		if (IMMJDDPMPDO == 0)
		{
			IMMJDDPMPDO = OKGGAIJMDKK;
		}
		if (!KFEGGCDOFAP(IMMJDDPMPDO).MIMHFEHMJDI.TryGetValue(AMMIMNMLBLG.HCNJNDMAELJ(), out var value))
		{
			return null;
		}
		return value;
	}

	public int FKFMFMJILNF(MFIGHDBBMCJ CHLOOJCBMLD)
	{
		for (int i = 0; i < CNNCAMAJCMO.Count; i++)
		{
			if (HCHBJEMGAFF.IndexOf(CNNCAMAJCMO.get_Item(i)) < 0)
			{
				return 1;
			}
		}
		return 0;
	}

	private List<ImportantLobbyEvent> AABKNBFDCBC()
	{
		return (from e in MACIOGNMHOF<ImportantLobbyEvent>()
			where e.PCBFAMEPKDG()
			orderby e.EventWeight descending, e.EventId
			select e).ToList();
	}

	private void JKAHHPDLNDP(FBGKHJPGAHK BPNAMLNEDMJ)
	{
		MGGJEEADLFK.Clear();
		foreach (KeyValuePair<uint, FBGKHJPGAHK.HJCMLNHGGEO.MBLDIGIEIBO> item in BPNAMLNEDMJ.PKKMIJGHMLA)
		{
			MGGJEEADLFK.set_Item((int)item.Key, new NOJDEJBIAGE());
			MGGJEEADLFK.get_Item((int)item.Key).LOFOELMBDBM = item.Value.MOLMKCBPIAH;
			MGGJEEADLFK.get_Item((int)item.Key).DLENGHKMLKF = (int)item.Key;
			GMPBDHHALAK gMPBDHHALAK = new GMPBDHHALAK();
			gMPBDHHALAK.DLEKOMJHMGP = item.Key;
			Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(gMPBDHHALAK);
		}
		for (int i = 1; i <= 4; i++)
		{
			if (!MGGJEEADLFK.ContainsKey(i) && !FHJNEHOIMHD(i))
			{
				MGGJEEADLFK.Add(i, new NOJDEJBIAGE());
				ANPEJKABBJA mEABNFPBPMN = AOBFACAPPDM.get_Item(i - 1);
				NOJDEJBIAGE nOJDEJBIAGE = MGGJEEADLFK.get_Item(i);
				nOJDEJBIAGE.DLENGHKMLKF = i;
				nOJDEJBIAGE.CLMEMJPJIIH(mEABNFPBPMN);
				PGBJMJHKDBH(i, nOJDEJBIAGE.LOFOELMBDBM, nOJDEJBIAGE.OMLJOLDNBOE);
			}
		}
	}

	private static bool PLNJLNJCONE(uint PNFFHACFCAO, out EMJNKIJHGKG HBPIDIGCCAA, out uint KOKKEMABOMA, out string PGJKIKKCAPJ)
	{
		HBPIDIGCCAA = default;
		KOKKEMABOMA = 0u;
		PGJKIKKCAPJ = null;
		if (PNFFHACFCAO == 0)
		{
			PGJKIKKCAPJ = "loot id is empty";
			return false;
		}
		CBAHADHLOLO dataById = LKPKEOCIFAI.AJOECPFIAEO.GetDataById(PNFFHACFCAO, ignoreEmpty: true);
		if (dataById == null || dataById.NEHAAJCANMG == 0 || dataById.HFECNFHCGGM == 0)
		{
			PGJKIKKCAPJ = $"LobbyDarkovLootData is missing or invalid for loot {PNFFHACFCAO}";
			return false;
		}
		HBPIDIGCCAA = new EMJNKIJHGKG(dataById.NEHAAJCANMG, PNFFHACFCAO);
		KOKKEMABOMA = dataById.HFECNFHCGGM;
		return true;
	}

	public bool DCNNMLINANK(uint ACOMAGONNML, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		if (!HGGEENAICLP(ACOMAGONNML, out var PGJKIKKCAPJ))
		{
			LoggerHelper.Error($"[DarkovLoot] CS_LobbyDarkShowcaseChangeSeason rejected season {ACOMAGONNML}: {PGJKIKKCAPJ}.");
			return false;
		}
		BKIHGGEIIJG bKIHGGEIIJG = new BKIHGGEIIJG();
		bKIHGGEIIJG.NEHAAJCANMG = ACOMAGONNML;
		return Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(bKIHGGEIIJG, JJKNCOLEFOO) != 0;
	}

	public void FNFGLGPHAJH(uint DLENGHKMLKF, uint FGGOFDJBDKM, string LOFOELMBDBM, Action PJOEPJLIBJB = null)
	{
		HEKLJFNJMCB CS_0024_003C_003E8__locals17 = new HEKLJFNJMCB();
		CS_0024_003C_003E8__locals17.schemeId = DLENGHKMLKF;
		CS_0024_003C_003E8__locals17.cb = PJOEPJLIBJB;
		CS_0024_003C_003E8__locals17.roomSchemes = PILJOAKKLPL(FGGOFDJBDKM);
		CS_0024_003C_003E8__locals17.room = ((!CS_0024_003C_003E8__locals17.roomSchemes.ContainsKey(CS_0024_003C_003E8__locals17.schemeId)) ? CS_0024_003C_003E8__locals17.roomSchemes.get_Item(CS_0024_003C_003E8__locals17.schemeId) : new JNGBJHABHNP());
		CS_0024_003C_003E8__locals17.room.LOFOELMBDBM = LOFOELMBDBM;
		CS_0024_003C_003E8__locals17.room.FLCNDPNJILN();
		JADLGHDNFMB jADLGHDNFMB = new JADLGHDNFMB();
		jADLGHDNFMB.PMKJECNDEND = CS_0024_003C_003E8__locals17.schemeId;
		jADLGHDNFMB.IDCDOBMGOKG = FGGOFDJBDKM;
		jADLGHDNFMB.MOLMKCBPIAH = CS_0024_003C_003E8__locals17.room.LOFOELMBDBM;
		jADLGHDNFMB.GNLIGLGICJE = ByteString.FromBase64(CS_0024_003C_003E8__locals17.room.CKEOLNKEMKO);
		jADLGHDNFMB.PIMLJOBOJCL = true;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(jADLGHDNFMB, (int no) =>
		{
			if (no.PDGJBGCPCDD())
			{
				CS_0024_003C_003E8__locals17.roomSchemes.set_Item(CS_0024_003C_003E8__locals17.schemeId, CS_0024_003C_003E8__locals17.room);
			}
			CS_0024_003C_003E8__locals17.cb?.Invoke();
		});
	}

	[KLHOELNDKEP]
	public void LDAGCEOPDKF(uint LCOENBNFJBE)
	{
		BJAJBBHICGC(LCOENBNFJBE);
	}

	public List<uint> HCINHGBBOAN()
	{
		List<uint> list = new List<uint>();
		foreach (AGCFEGAAFHJ item in LKPKEOCIFAI.EKBIDGCMPEN.GetList())
		{
			if (Singleton<JIOGEJPBIEP>.Instance.LEALLLBDBLN(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.LobbyPlant, item.IHCHOJFOAAJ) == PNJFNFMIEAA.CanReceive)
			{
				list.Add(item.IHCHOJFOAAJ);
			}
		}
		return list;
	}

	public uint LMHDMIIJAPK(uint GLMHFKJLMDP, out bool OOCIJJKLLCI)
	{
		OOCIJJKLLCI = false;
		if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.curThemeMode == LINLGPJHBJL.Party || MonoSingleton<LobbyHelper>.IMEHFOJFKKB.curThemeMode == LINLGPJHBJL.AmoParty)
		{
			return 0u;
		}
		EHLDLLAJEFM dataById = LKPKEOCIFAI.FMCCBHAGNNM.GetDataById(GLMHFKJLMDP, ignoreEmpty: true);
		if (dataById == null || dataById.BJHIGAPDGBP.Count <= 0)
		{
			return 0u;
		}
		List<uint> list = new List<uint>(dataById.BJHIGAPDGBP);
		list.Sort();
		foreach (uint item in list)
		{
			switch (OFKKANLJHPP(item))
			{
			case CDMDIBCMDIF.Unlocked:
				OOCIJJKLLCI = true;
				return item;
			case CDMDIBCMDIF.FullUnlock:
				OOCIJJKLLCI = false;
				return item;
			}
		}
		return 0u;
	}

	public void GOGIKJBJIBD(uint JMKKBGLBBEP, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		if (EBLCDFNCHOG())
		{
			GOJEAKILHLK gOJEAKILHLK = new GOJEAKILHLK();
			gOJEAKILHLK.NLCEOGLCJCH = DAECCEJLGBO.LobbyGamTypeButtGame;
			gOJEAKILHLK.JPHPEOHJEFE = new EGLBGLEHHDF
			{
				NLCEOGLCJCH = HAIFNCGEELM.Witness,
				CNOHJEEMEFI = HADLJHNHFNC,
				GICFPAGICGE = JMKKBGLBBEP
			};
			Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(gOJEAKILHLK, JJKNCOLEFOO);
		}
	}

	private void MIHFPDNCDNM()
	{
		OKGGAIJMDKK = 0u;
		IFJJKBIAPBP = 0L;
		ENJLJJHIAMP = 0L;
		BJDHGMIPBOB.Clear();
	}

	public bool ODGAAGFHIIL()
	{
		if (NFBEEBMJGGG == null)
		{
			return false;
		}
		foreach (DLCKIJMFIAL item in NFBEEBMJGGG)
		{
			if (item.OGDBJFNOJBP != JPCGLJLEFIE.Unlocked)
			{
				continue;
			}
			foreach (MCHPIMHPNGB item2 in item.HJAPNINMDFE)
			{
				if (item2.BNNJGICMDMC == JPCGLJLEFIE.Unlocked && !NALBDJKHNPN())
				{
					return true;
				}
			}
		}
		return false;
	}

	private void EBAGJONNBDO(PEDNIDHPHNE BPNAMLNEDMJ)
	{
		COMPJAGKDKN = BPNAMLNEDMJ.PADJHECFOCO;
		FEBELJIIFMC = BPNAMLNEDMJ.FEBELJIIFMC;
	}

	public void BLOMLJENLGB(uint FGGOFDJBDKM, Action PJOEPJLIBJB = null)
	{
		GICJNCOGOAH gICJNCOGOAH = new GICJNCOGOAH();
		gICJNCOGOAH.cb = PJOEPJLIBJB;
		if (ELPFIPIPNNC.ContainsKey(FGGOFDJBDKM) && ELPFIPIPNNC.get_Item(FGGOFDJBDKM).Count > 0)
		{
			GHKDPJDFGMP CS_0024_003C_003E8__locals5 = new GHKDPJDFGMP();
			CS_0024_003C_003E8__locals5.CS_0024_003C_003E8__locals1 = gICJNCOGOAH;
			CS_0024_003C_003E8__locals5.count = ELPFIPIPNNC.get_Item(FGGOFDJBDKM).Count;
			foreach (uint item in ELPFIPIPNNC.get_Item(FGGOFDJBDKM))
			{
				HKANEEDDCGA dKMPBDOFJNA = new HKANEEDDCGA
				{
					IDCDOBMGOKG = FGGOFDJBDKM,
					PMKJECNDEND = item
				};
				Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, (int ret) =>
				{
					CS_0024_003C_003E8__locals5.count--;
					if (CS_0024_003C_003E8__locals5.count <= 0)
					{
						CS_0024_003C_003E8__locals5.CS_0024_003C_003E8__locals1.cb?.Invoke();
					}
				});
			}
			ELPFIPIPNNC.Remove(FGGOFDJBDKM);
		}
		else
		{
			gICJNCOGOAH.cb?.Invoke();
		}
	}

	private void FDHGLHCHDEL(IFIACAJEKHF IHIJNGMLPPK)
	{
		EJAHCFDHNKI(IHIJNGMLPPK);
		HHMJCBCMMBI = IHIJNGMLPPK.BOKPIBODPIN;
		ICLOMKJALBP = IHIJNGMLPPK.BPKJGBCKEMK;
		PNFLDBFNFPJ = !IHIJNGMLPPK.PLKEIJCDHDJ;
		DANJMOAGGLC(IHIJNGMLPPK);
	}

	[KLHOELNDKEP]
	public void LOBEMLPFCDH()
	{
		GNDDAICCFHE();
	}

	public JNGBJHABHNP COPLLMLLGHN(string JJHIEGJDPCP)
	{
		JNGBJHABHNP jNGBJHABHNP = new JNGBJHABHNP();
		if (jNGBJHABHNP.LLNFGHDDKGK(JJHIEGJDPCP))
		{
			return jNGBJHABHNP;
		}
		return null;
	}

	private int EFMAAKNIEKI(uint FGGOFDJBDKM, bool BAPPCCJPBMM, Func<IHLIMPKMAMA, bool> EPJFKFADHLN)
	{
		int num = 0;
		foreach (KeyValuePair<uint, FOGKDJMNAMG> item in Singleton<ELCLECKEIGP>.Instance.OFNCMHFOJHJ.JHBJIBCCILG)
		{
			if (BAPPCCJPBMM)
			{
				if (item.Key == FGGOFDJBDKM)
				{
					continue;
				}
			}
			else if (item.Key != FGGOFDJBDKM)
			{
				continue;
			}
			FOGKDJMNAMG value = item.Value;
			if (value == null)
			{
				continue;
			}
			foreach (KeyValuePair<uint, BMCDGBPFMNH> item2 in value.DDOHBPOFMJF)
			{
				List<uint> list = new List<uint>();
				list.AddRange(item2.Value.KCAMJGOCJMB);
				list.AddRange(item2.Value.JHPOKIEFDAF.Values);
				foreach (uint item3 in list)
				{
					uint num2 = item3 >> 17;
					IHLIMPKMAMA dataById = LKPKEOCIFAI.JHDPPJJBEMI.GetDataById(num2);
					if (dataById != null && EPJFKFADHLN(dataById))
					{
						num++;
					}
				}
			}
		}
		return num;
	}

	private void EKFJNOJMMMM(GMDEGEHJBKJ IHIJNGMLPPK)
	{
		if (IHIJNGMLPPK.NPHDBBOJGNH != null && MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr != null)
		{
			if (IHIJNGMLPPK.NPHDBBOJGNH.OMAPAFHFMIK == 0 && AOCELBLBPCF())
			{
				JBGOINHDFMM(LKPKEOCIFAI.IHMIGPPBMCB.DKDGEHJJHBO, ADKKOFDHNJG.LobbyAvatarNpc);
				return;
			}
			if (IHIJNGMLPPK.NPHDBBOJGNH.OMAPAFHFMIK != 0 && IHIJNGMLPPK.NPHDBBOJGNH.NMNNDHHFFIC == ADKKOFDHNJG.LobbyAvatarNpc)
			{
				MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.BFIHLAJFNAA(IHIJNGMLPPK.NPHDBBOJGNH.OMAPAFHFMIK);
				return;
			}
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.FIALNDPKNIC(IHIJNGMLPPK.NPHDBBOJGNH.OMAPAFHFMIK);
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.NLDFGLOGCIC(IHIJNGMLPPK.NPHDBBOJGNH.PBOBOKNLCEF);
		}
	}

	public static string JIKOOEGGIMF(ByteString IMAABEPJCKI)
	{
		if (IMAABEPJCKI.Length == 0)
		{
			return string.Empty;
		}
		return "LS:" + IMAABEPJCKI.ToBase64();
	}

	public Dictionary<uint, JNGBJHABHNP> PILJOAKKLPL(uint FGGOFDJBDKM)
	{
		if (!MFCHMGHJFGH.ContainsKey(FGGOFDJBDKM))
		{
			MFCHMGHJFGH.Add(FGGOFDJBDKM, new Dictionary<uint, JNGBJHABHNP>());
		}
		return MFCHMGHJFGH.get_Item(FGGOFDJBDKM);
	}

	public bool LDFKILFNGJN(uint KANBFHACCCK)
	{
		return KFEGGCDOFAP(OKGGAIJMDKK)?.HJKKMFCJNHG.Contains(KANBFHACCCK) ?? false;
	}

	public void HPGAHKDECJE()
	{
		if (!Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.Lobby))
		{
			string text = HOMJKCMHFCE.MLEHGIHHCMN(PIMBOIHDNAI.Lobby);
			if (!string.IsNullOrEmpty(text))
			{
				PDOCNHDPILG.DLPJCGHFIBL(text);
			}
		}
		else
		{
			if (AHDPAHGJGJH || IIFGOEHAMLF)
			{
				CBOBGFJBHFE();
			}
			Singleton<FBMILMFLJFI>.Instance.GEIOABBAJIF(103u);
		}
	}

	public List<DIBHIKMOANN> JFJOLMAJNAB()
	{
		BGDCLPMGGLC.Clear();
		foreach (KeyValuePair<uint, DIBHIKMOANN> item in CLGMFLPNPBC)
		{
			BGDCLPMGGLC.Add(item.Value);
		}
		return BGDCLPMGGLC;
	}

	public void DHANMJGGAFN()
	{
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<OMENFFOMMFN>(AFKDMDMGOAJ.MsgScLobbyGetSchemeV2, MPDCGGAMBHE);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<CJLEGBGFHGC>(AFKDMDMGOAJ.MsgScLobbySetSchemeV2, NPPOCEKNADO);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<GJAHKKNLDID>(AFKDMDMGOAJ.MsgScLobbyOverwriteScheme, DNOPAFDONHK);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<PKMBHNJIHIN>(AFKDMDMGOAJ.MsgScLobbySwitchScheme, BILDGKCMCLL);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<PKJKPNHHBDC>(AFKDMDMGOAJ.MsgScLobbySchemeModifyName, BELLGJFIOLE);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<NBCFKAJNOBF>(AFKDMDMGOAJ.MsgScLobbyCharacterInfo, HCJCNBNOOLA);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<HJPNBFOPFEM>(AFKDMDMGOAJ.MsgScLobbyCharacterUnlockStory, HNMJIACJBPD);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<PNKCDLICNBN>(AFKDMDMGOAJ.MsgScLobbyCharacterClaimReward, IOJLGOJBMBL);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<JGGPIHBGPHA>(AFKDMDMGOAJ.MsgScLobbyCharacterFavouriteGun, NFIIJLEPLMH);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<FBDLFPJAHBA>(AFKDMDMGOAJ.MsgScLobbyGunCostumeParts, MDLJHELBJNF);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<OLLFAEDDPBD>(AFKDMDMGOAJ.MsgScLobbyCharacterWatchStory, OMCODHAMEDN);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<GMDEGEHJBKJ>(AFKDMDMGOAJ.MsgScLobbyAvatarInfo, EKFJNOJMMMM);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<CMOCFOGNGGA>(AFKDMDMGOAJ.MsgScLobbyAvatarSwitch, MFABBJDDGMO);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<GNJNKPGNDJO>(AFKDMDMGOAJ.MsgScLobbyAvatarClotheChange, FAHCPPBEPPM);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<EKLADIPPMBF>(AFKDMDMGOAJ.MsgScLobbyGetSchemeV2, HHGLKHACAFJ);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<FBGKHJPGAHK>(AFKDMDMGOAJ.MsgScGetLobbyShareCodeIdx, JKAHHPDLNDP);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<CAHBIAIOPDM>(AFKDMDMGOAJ.MsgScGetLobbyShareCodeByIdx, JPKGHJGMMEI);
		FNPPMJJBGHI();
		PPCCDMAIMKK();
		GANCACOPBFL();
		PCJFMLFMKAG();
		OFEJHFBEKPD();
		KJBHKCMAFEP();
		KFGKIGBCMPO();
		CLGMAOJBGJD();
		HHBIPAOCPGK();
		Singleton<EFGLCGLPMEC>.Instance.GLCNGJDDBOK();
		BNOFIEKILGO();
		MNIIFDLIKEA();
	}

	public bool MHOBBCPDKGI(uint PNFFHACFCAO, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		if (!PLNJLNJCONE(PNFFHACFCAO, out var HBPIDIGCCAA, out var KOKKEMABOMA, out var PGJKIKKCAPJ) || JIDIBNEGNEA.OJKOCAHJMAD(HBPIDIGCCAA.NEHAAJCANMG, PNFFHACFCAO) || Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(KOKKEMABOMA, 0L) <= 0)
		{
			LoggerHelper.Error(string.Format("[DarkovLoot] CS_LobbyDarkShowcaseLootUnlock rejected loot {0}: {1}.", PNFFHACFCAO, PGJKIKKCAPJ ?? "already unlocked or item is unavailable"));
			return false;
		}
		AKICJCCGEOA aKICJCCGEOA = new AKICJCCGEOA();
		aKICJCCGEOA.DDJBFOIOGCC = PNFFHACFCAO;
		return Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(aKICJCCGEOA, JJKNCOLEFOO) != 0;
	}

	public void LPGHBBNLIFA()
	{
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<OMENFFOMMFN>(AFKDMDMGOAJ.MsgScLobbyGetSchemeV2, MPDCGGAMBHE);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<CJLEGBGFHGC>(AFKDMDMGOAJ.MsgScLobbySetSchemeV2, NPPOCEKNADO);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<GJAHKKNLDID>(AFKDMDMGOAJ.MsgScLobbyOverwriteScheme, DNOPAFDONHK);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<PKMBHNJIHIN>(AFKDMDMGOAJ.MsgScLobbySwitchScheme, BILDGKCMCLL);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<PKJKPNHHBDC>(AFKDMDMGOAJ.MsgScLobbySchemeModifyName, BELLGJFIOLE);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<NBCFKAJNOBF>(AFKDMDMGOAJ.MsgScLobbyCharacterInfo, HCJCNBNOOLA);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<HJPNBFOPFEM>(AFKDMDMGOAJ.MsgScLobbyCharacterUnlockStory, HNMJIACJBPD);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<PNKCDLICNBN>(AFKDMDMGOAJ.MsgScLobbyCharacterClaimReward, IOJLGOJBMBL);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<JGGPIHBGPHA>(AFKDMDMGOAJ.MsgScLobbyCharacterFavouriteGun, NFIIJLEPLMH);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<FBDLFPJAHBA>(AFKDMDMGOAJ.MsgScLobbyGunCostumeParts, MDLJHELBJNF);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<OLLFAEDDPBD>(AFKDMDMGOAJ.MsgScLobbyCharacterWatchStory, OMCODHAMEDN);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<GMDEGEHJBKJ>(AFKDMDMGOAJ.MsgScLobbyAvatarInfo, EKFJNOJMMMM);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<CMOCFOGNGGA>(AFKDMDMGOAJ.MsgScLobbyAvatarSwitch, MFABBJDDGMO);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<GNJNKPGNDJO>(AFKDMDMGOAJ.MsgScLobbyAvatarClotheChange, FAHCPPBEPPM);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<EKLADIPPMBF>(AFKDMDMGOAJ.MsgScGetAllOldScheme, HHGLKHACAFJ);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<FBGKHJPGAHK>(AFKDMDMGOAJ.MsgScGetLobbyShareCodeIdx, JKAHHPDLNDP);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<CAHBIAIOPDM>(AFKDMDMGOAJ.MsgScGetLobbyShareCodeByIdx, JPKGHJGMMEI);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<FNFHGMBNFKF>(AFKDMDMGOAJ.MsgScLobbyShareCodeModifyName, OIMBIOLGJGM);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<JJLIDMJFINN>(AFKDMDMGOAJ.MsgScGetLobbySchemeBriefV3, POKNIPFIBHG);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<FDOKMGFJNPA>(AFKDMDMGOAJ.MsgScGetLobbySchemeV3, BDDICMNDCJL);
		MKGNNEHCCGN();
		LEDOBPBGGKP();
		JCBGIDPDAMO();
		LBHMNCJKIJK();
		GOLACAJHIOD();
		FCKLEJDFJJO();
		OOIBDAEOAPP();
		HBHJMHPGPMK();
		BBOKDDOPAKC();
		KDAHEHIFNBG();
		Singleton<EFGLCGLPMEC>.Instance.LEHEMNIOMDF();
		GFDKDBMJJDO();
		GONMAAJBAIJ();
		Singleton<EDKIFPKEJCF>.Instance.HBADCEFODGB("Main/OnlyLobby", HBIMFDCPLAO);
	}

	private void PPNBBKEFDOB(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (DKMPBDOFJNA.NGKDJOAJPGD == null)
		{
			return;
		}
		GAIGLBELALP gAIGLBELALP = (GAIGLBELALP)DKMPBDOFJNA.NGKDJOAJPGD;
		if (AHDPAHGJGJH && !Singleton<BNCAOIBMLMO>.Instance.CPJGDLIENFE)
		{
			if (JFGKBJCHKBP.ContainsKey(gAIGLBELALP.HGDCIDANMCL))
			{
				JFGKBJCHKBP.set_Item(gAIGLBELALP.HGDCIDANMCL, gAIGLBELALP.FEFNOHGFJBP);
			}
			else
			{
				JFGKBJCHKBP.Add(gAIGLBELALP.HGDCIDANMCL, gAIGLBELALP.FEFNOHGFJBP);
			}
			PNMGBEFBAED();
		}
		else if (IIFGOEHAMLF && !Singleton<BNCAOIBMLMO>.Instance.CPJGDLIENFE)
		{
			if (KDAOBDCMGHP.ContainsKey(gAIGLBELALP.HGDCIDANMCL))
			{
				KDAOBDCMGHP.set_Item(gAIGLBELALP.HGDCIDANMCL, gAIGLBELALP.FEFNOHGFJBP);
			}
			else
			{
				KDAOBDCMGHP.Add(gAIGLBELALP.HGDCIDANMCL, gAIGLBELALP.FEFNOHGFJBP);
			}
			JFGOMGAOJAH();
		}
	}

	public KPCACHBODFN BLCNOPDCMBB()
	{
		return new KPCACHBODFN(JIDIBNEGNEA);
	}

	public void HEIPOHGMKDC(FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		MBCMACMDANN dKMPBDOFJNA = new MBCMACMDANN();
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, JJKNCOLEFOO);
	}

	public void PEADKGCPBHD(uint GLMELCHINHI, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		MOMKEHMDFHP mOMKEHMDFHP = new MOMKEHMDFHP();
		mOMKEHMDFHP.COEMAKJKJKP = GLMELCHINHI;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(mOMKEHMDFHP, JJKNCOLEFOO);
	}

	private bool HFKBOJPMFMI()
	{
		uint num = CPBNMFAKPBP();
		List<RandomLobbyEvent> list = MACIOGNMHOF<RandomLobbyEvent>().ToList();
		if (!list.Any())
		{
			return false;
		}
		if (num == list.get_Item(0).EventId)
		{
			return true;
		}
		return false;
	}

	public bool ICBIBALHGNM(uint FGGOFDJBDKM)
	{
		if (!Singleton<KCCEOAPFOEH>.Instance.AOEHMNIPLBF(FGGOFDJBDKM))
		{
			return false;
		}
		uint num = 0u;
		PBILKBKPBKH dataById = LKPKEOCIFAI.IBHAFNNGKBP.GetDataById(FGGOFDJBDKM, ignoreEmpty: true);
		if (dataById != null && dataById.GLDNBCBEKBC.Count > 0)
		{
			foreach (uint item in dataById.GLDNBCBEKBC)
			{
				if (PNLOKIMEJNL(item))
				{
					num++;
				}
			}
		}
		return num != 0;
	}

	public void IMKFBNFMDBG(int EBIKBKEKOHI)
	{
		GameSettingConfig.SetInt($"{Singleton<AccountNetCmdHandler>.Instance.GetUID()}_lob_rand_eve_id", EBIKBKEKOHI);
		GameSettingConfig.SetInt($"{Singleton<AccountNetCmdHandler>.Instance.GetUID()}_lob_rand_eve_ts", (int)DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD());
	}

	public void FNHPDPMGNFO()
	{
		if (FFFKEHBDACI == null)
		{
			LoggerHelper.Error("[LobbyPartyMission] [NetCmdLobbyData] StartReviewingPartyMissionData LobbyPartyMissionReviewingData == null.");
			return;
		}
		if (JIKPDDCMFCP == null)
		{
			LoggerHelper.Error("[LobbyPartyMission] [NetCmdLobbyData] StartReviewingPartyMissionData ReviewingSection == null." + $" partyId: {FFFKEHBDACI.MJBLFKOOPJB}.");
			return;
		}
		LoggerHelper.Info("[LobbyPartyMission] [NetCmdLobbyData] StartReviewingPartyMissionData " + $"partyId: {FFFKEHBDACI.MJBLFKOOPJB}. " + $"section: {JIKPDDCMFCP.HLONONMPEDJ}.");
		if (JIKPDDCMFCP.HKDJKMBBANP == AOCNCHBALPK.NNJBNKIHJJB.Locked)
		{
			JIKPDDCMFCP.LFFPMHHJEAF();
		}
		else
		{
			GNDDAICCFHE();
		}
		if (LobbyHelper.CPNLJKGNMAK() && GLACPPFOGAM.Count >= JIKPDDCMFCP.NCMEIHFIDKA.Count)
		{
			JNNCDCMLLMG(JIKPDDCMFCP.HLONONMPEDJ);
		}
	}

	private void HGEDKIAHHLF()
	{
		EMFGHAOPMNL.Clear();
		BKOOLFOJGHD.Clear();
		OPDBKJBKFCB.Clear();
		KDKFFPCBDIG.Clear();
	}

	public void PMGBFLGNLJC(uint KMFPLPHLAFP, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		OKAPNELIIIL oKAPNELIIIL = new OKAPNELIIIL();
		oKAPNELIIIL.KDLGOFFHGDH = KMFPLPHLAFP;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(oKAPNELIIIL, JJKNCOLEFOO);
	}

	public List<uint> MCLIDHOMPFN()
	{
		List<uint> list = new List<uint>();
		if (!Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.LobbyFestival))
		{
			return list;
		}
		DateTime dateTime = DKPKAKAEJLO.ODOGCFLNIEM(DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD());
		LKPKEOCIFAI.JIPBKELBMME.ForcePreLoadAll();
		for (int i = 0; i < LKPKEOCIFAI.JIPBKELBMME.Count; i++)
		{
			if (LKPKEOCIFAI.JIPBKELBMME[i].ILKDELKKEJM < dateTime.Year)
			{
				list.Add(LKPKEOCIFAI.JIPBKELBMME[i].BJHIGAPDGBP);
			}
			else if (LKPKEOCIFAI.JIPBKELBMME[i].ILKDELKKEJM == dateTime.Year)
			{
				bool flag = false;
				uint num = Singleton<AccountNetCmdHandler>.Instance.IBNKKCGBOPB();
				uint num2 = num / 100;
				uint num3 = num - num2 * 100;
				if (num2 < dateTime.Month)
				{
					flag = true;
				}
				else if (dateTime.Month == num2 && num3 <= dateTime.Day)
				{
					flag = true;
				}
				if (flag)
				{
					list.Add(LKPKEOCIFAI.JIPBKELBMME[i].BJHIGAPDGBP);
				}
			}
		}
		return list;
	}

	public bool HGJOCDJKAKA(uint IHCHOJFOAAJ)
	{
		return EMFLMBNBBDI.Contains(IHCHOJFOAAJ);
	}

	public bool IFCIBAHAFED()
	{
		if (OKGGAIJMDKK == 0)
		{
			return false;
		}
		foreach (FMNHLNNEMIO item in JJKGJFHCBOC())
		{
			if (item.BFNMHCFDELN == KFIEOPFFIDK.Unlocked && !JBGGMDCNIFB(item.BJHIGAPDGBP))
			{
				return true;
			}
		}
		foreach (DJHIIOKMHGH item2 in JNBGFPPIGCD())
		{
			if (item2.BFNMHCFDELN == KFIEOPFFIDK.Unlocked && !LBPMEPMJCDC(item2.BJHIGAPDGBP))
			{
				return true;
			}
		}
		return false;
	}

	public CDMDIBCMDIF OFKKANLJHPP(uint IPOPMAMCKGL)
	{
		GAFMNKPDBBB dataById = LKPKEOCIFAI.JKHDOMDDFHL.GetDataById(IPOPMAMCKGL);
		if (dataById == null)
		{
			return CDMDIBCMDIF.Locked;
		}
		if (IADOKFNLELD.ContainsKey(IPOPMAMCKGL))
		{
			if (IADOKFNLELD.get_Item(IPOPMAMCKGL))
			{
				return CDMDIBCMDIF.Claimed;
			}
			return CDMDIBCMDIF.Unlocked;
		}
		uint num = dataById.OONNNPCGPIO;
		if (num != 0)
		{
			CDMDIBCMDIF cDMDIBCMDIF = OFKKANLJHPP(num);
			if (cDMDIBCMDIF != CDMDIBCMDIF.Claimed && cDMDIBCMDIF != CDMDIBCMDIF.Unlocked)
			{
				return CDMDIBCMDIF.Locked;
			}
		}
		foreach (KeyValuePair<uint, uint> item in dataById.NJOJPMADGME)
		{
			if (Singleton<EEDEOLNDCFF>.Instance.LGGMKEAIIDB(item.Key, MDNIILLFDAD: false, 0L) < item.Value)
			{
				return CDMDIBCMDIF.LackUnlock;
			}
		}
		return CDMDIBCMDIF.FullUnlock;
	}

	private void GFFHJNCPKGG(PIAFEAIJNEP CBJNHMPKKCN)
	{
		MapField<uint, NMKFJAGKOGN> mapField = CBJNHMPKKCN?.MMKCIDKDIEC?.DAJFJKALPFM;
		if (mapField == null)
		{
			return;
		}
		foreach (KeyValuePair<uint, NMKFJAGKOGN> item in mapField)
		{
			uint key = item.Key;
			NMKFJAGKOGN value = item.Value;
			JHGCJMHIIJA jHGCJMHIIJA = new JHGCJMHIIJA
			{
				EEIHHPDOLBF = key
			};
			foreach (uint item2 in value.DMHCKOJOPNN)
			{
				jHGCJMHIIJA.HJKKMFCJNHG.Add(item2);
			}
			foreach (KeyValuePair<uint, GABHOBNAHEL> item3 in value.NAFMLNDGLNP)
			{
				jHGCJMHIIJA.MIMHFEHMJDI.set_Item(item3.Key, new FMNHLNNEMIO
				{
					BJHIGAPDGBP = item3.Key,
					FMGBEOFMIDM = item3.Value.FMGBEOFMIDM,
					MOHBOENLPKG = true
				});
			}
			foreach (KeyValuePair<uint, GGHBFEHHNBK> item4 in value.DEDLIGKPMBE)
			{
				jHGCJMHIIJA.BAMCAIBECLO.set_Item(item4.Key, new DJHIIOKMHGH
				{
					BJHIGAPDGBP = item4.Key,
					FMGBEOFMIDM = item4.Value.FMGBEOFMIDM,
					MOHBOENLPKG = true
				});
			}
			jHGCJMHIIJA.KMFFNHHPOJK = value.BFIAIPBIJDP;
			CMDCNJFGHFE(key);
			BJDHGMIPBOB.set_Item(key, jHGCJMHIIJA);
		}
		Singleton<MessageSystemEx>.Instance.SendMessage(43051u);
	}

	private void AGLPMHNLMNG(BaseLobbyEvent ENHBGFAPOJE)
	{
		GGLJMNMIPJB(ENHBGFAPOJE.EventId);
		ENHBGFAPOJE.KGMMCOPECNL(LBMFLFFFNIL);
	}

	public bool HNLDGOADFIB(NOIEPNFADMM MJJDLJOKAIP)
	{
		OIJFLKHENML oIJFLKHENML = HOMJKCMHFCE.OMFPOKKFHHO(MJJDLJOKAIP.PKKACPLBJDE);
		if (oIJFLKHENML == null)
		{
			return false;
		}
		int jACONMNICNN = oIJFLKHENML.FJOHFBDLKDH[0];
		bool flag = Singleton<CPEBOKAGMIK>.Instance.IGEOKNILOCF((uint)jACONMNICNN);
		bool flag2 = Singleton<ELCLECKEIGP>.Instance.OHFGAHAMAPN(MJJDLJOKAIP.NONLFBHJEGI);
		if (!flag || !flag2)
		{
			return false;
		}
		return true;
	}

	public void FHEHFHKMEEN(DNJBEJGCEKM IHIJNGMLPPK)
	{
		if (!(MonoSingleton<LobbyHelper>.IMEHFOJFKKB == null) && MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager != null && ICFFHLCGGLG())
		{
			BFFFMELBDIK(MonoSingleton<LobbyHelper>.IMEHFOJFKKB == null);
			MIBPEAMAHKI.CKLCOEJHIBK();
		}
	}

	private void CHEOGOALOAG(MLPIOPJBPEI DKMPBDOFJNA)
	{
		string PGJKIKKCAPJ = null;
		if (DKMPBDOFJNA == null || DKMPBDOFJNA.GFJKHCCKKCP == null || !CGGKOHAKJDN(DKMPBDOFJNA.GFJKHCCKKCP.LGDLKCCMDDM, out PGJKIKKCAPJ) || !HCHGCCFAILA(DKMPBDOFJNA.GFJKHCCKKCP, out var MJCKAFAFJCH, out PGJKIKKCAPJ))
		{
			LoggerHelper.Error("[DarkovLoot] SC_LobbyDarkShowcase invalid response: " + (PGJKIKKCAPJ ?? "missing payload") + ".");
			return;
		}
		LEJFOMMKKKK = DKMPBDOFJNA.GFJKHCCKKCP.NEHAAJCANMG == 0;
		AMKCNNNOICL(MJCKAFAFJCH);
	}

	private void MEBKNDCGJEB(KFHBCFMJHEN IHIJNGMLPPK)
	{
		MBBPPKDJBKD = IHIJNGMLPPK.EGIMDJAIKPH;
	}

	public void JCEEPCOOKPA(uint MKCJOCBBDMM)
	{
		foreach (KeyValuePair<uint, List<KGKELGJCHDC>> item in ADMGNMCCHIE)
		{
			KGKELGJCHDC kGKELGJCHDC = null;
			foreach (KGKELGJCHDC item2 in item.Value)
			{
				if (item2.EJNJEKKMDMC == MKCJOCBBDMM)
				{
					kGKELGJCHDC = item2;
					break;
				}
			}
			if (kGKELGJCHDC != null)
			{
				item.Value.Remove(kGKELGJCHDC);
				break;
			}
		}
	}

	public uint APKGJAKJCKJ(int EKCNEEEADNC = 0)
	{
		LKPKEOCIFAI.JIPBKELBMME.ForcePreLoadAll();
		if (EKCNEEEADNC <= 0)
		{
			EKCNEEEADNC = DateTimeOffset.FromUnixTimeSeconds(DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD()).LocalDateTime.Year;
		}
		for (int i = 0; i < LKPKEOCIFAI.JIPBKELBMME.Count; i++)
		{
			if (EKCNEEEADNC == LKPKEOCIFAI.JIPBKELBMME[i].EKCNEEEADNC)
			{
				return LKPKEOCIFAI.JIPBKELBMME[i].IHCHOJFOAAJ;
			}
		}
		return 0u;
	}

	public int LFPGGJECKFE(uint GLMHFKJLMDP)
	{
		return PGCDLFJOLEL.OOCOIBFDPPE(DALJPHPAEGC, GLMHFKJLMDP);
	}

	public INFPEFNEJMB OGIKFKDILNO(uint CJJKMPMJOGB)
	{
		if (PKCBINGLDLA.TryGetValue(CJJKMPMJOGB, out var value))
		{
			return value;
		}
		return null;
	}

	public void MPAMJHGDMNB()
	{
		PGCDLFJOLEL.JLMFMPLFJFL("SetEnterLobbyBgPanel", 1);
	}

	public bool PNLOKIMEJNL(uint LCHBIFICKIB)
	{
		return HOMJKCMHFCE.LCKCNCHCODK(LCHBIFICKIB, HOMJKCMHFCE.AMIMOHLAOML.LobbyOutfitTheme);
	}

	public void IBCIEJNFNAG(uint KMFPLPHLAFP, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		HLJJDINDFCH hLJJDINDFCH = new HLJJDINDFCH();
		hLJJDINDFCH.KDLGOFFHGDH = KMFPLPHLAFP;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(hLJJDINDFCH, JJKNCOLEFOO);
	}

	public static uint LLCFEKFBDPD(uint CLPIBAHMDDP)
	{
		if (KBEBLHEANKM.LHPJEEKKJCE())
		{
			return CLPIBAHMDDP - 20000;
		}
		return CLPIBAHMDDP - 10000;
	}

	public void GOODJCCDMDC(uint GLMHFKJLMDP, List<uint> LBPCMPBFGAM, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		POGCJOPLNGB pOGCJOPLNGB = new POGCJOPLNGB
		{
			OMPKIALFHKL = GLMHFKJLMDP
		};
		pOGCJOPLNGB.IBKNCJOEIAG = PELKHLFDPAE(LBPCMPBFGAM)?.BJHIGAPDGBP ?? 0;
		pOGCJOPLNGB.GMNOFFPKLPG.AddRange(LBPCMPBFGAM);
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(pOGCJOPLNGB, JJKNCOLEFOO);
		if (NLFLJONIMII == null)
		{
			LKPKEOCIFAI.GCCFAOAADKO.ForcePreLoadAll();
			foreach (KIFAHDCJPML item in LKPKEOCIFAI.GCCFAOAADKO.GetList())
			{
				if (item.FIPEMHKGJEO.IndexOf(604u) > -1)
				{
					NLFLJONIMII = item;
					break;
				}
			}
		}
		Singleton<BNBBMLJDNKF>.Instance.DHMFNHAFLIH(HHHHMHEAAHG, KLDJMLMACHB.Kitchen);
	}

	public void FKHOOGPHOPF(uint OFGMMMIOIML)
	{
		if (!KJLHHLOMPCL)
		{
			MOHPAIPJLLC();
		}
		if (KDKFFPCBDIG == null || KDKFFPCBDIG.Count == 0)
		{
			return;
		}
		foreach (NOIEPNFADMM item in new List<NOIEPNFADMM>(KDKFFPCBDIG))
		{
			if (item.NONLFBHJEGI == OFGMMMIOIML && KCMJMPKJLCD(item))
			{
				KDKFFPCBDIG.Remove(item);
			}
		}
	}

	public bool JLKGONPFEDH(uint KOKKEMABOMA)
	{
		OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(KOKKEMABOMA);
		if (dataById == null || dataById.PAPJDGEPNMB != 6)
		{
			return false;
		}
		LKPKEOCIFAI.KPOFKNJGCFK.ForcePreLoadAll();
		foreach (CICEIHNEBKK item in LKPKEOCIFAI.KPOFKNJGCFK.GetList())
		{
			if (item.EKELIBABPCL == KOKKEMABOMA)
			{
				return true;
			}
		}
		return false;
	}

	public int DFCFBLLHIKL(uint HDJGMLMGAGK, uint KPAGNABBJGL)
	{
		IHLIMPKMAMA dataById = LKPKEOCIFAI.JHDPPJJBEMI.GetDataById(HDJGMLMGAGK);
		if (dataById == null)
		{
			return 0;
		}
		if (!Singleton<EFGLCGLPMEC>.Instance.FKOBAHKLGFP)
		{
			Singleton<EFGLCGLPMEC>.Instance.HPMNJEFJFLC();
			return CKGOHEAIACG.FAECAPLECFI(KPAGNABBJGL, HDJGMLMGAGK);
		}
		if (!CKGOHEAIACG.FFFFOCIJAFN(dataById.PAPJDGEPNMB))
		{
			return int.MaxValue;
		}
		EFGLCGLPMEC eFGLCGLPMEC = Singleton<EFGLCGLPMEC>.Instance;
		uint num = ((dataById.PAPJDGEPNMB == 3) ? dataById.CICBJAGANKJ : dataById.IGODHGLMPKI);
		if (num == 0)
		{
			return 0;
		}
		int num2 = (dataById.GBPGEPLGCIK ? eFGLCGLPMEC.JLOKCDPKBPA(num) : Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(num, 0L));
		int num3 = 0;
		foreach (KIDLKBDFPBL item in eFGLCGLPMEC.MKGCHJJMDPI)
		{
			if (!MCFDHJHEOED(item, KPAGNABBJGL) && item.CMFNKEPCOID(HDJGMLMGAGK, num, 0u))
			{
				num3++;
			}
		}
		return Math.Max(0, num2 - num3);
	}

	public bool AGDDNCFCCJO(uint FGGOFDJBDKM)
	{
		return PDMPPPLNLDM(FGGOFDJBDKM);
	}

	public void GBEEEOABEFH(uint PAPJDGEPNMB, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		EKOBIJCMDGO dKMPBDOFJNA = new EKOBIJCMDGO
		{
			NLCEOGLCJCH = PAPJDGEPNMB
		};
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, JJKNCOLEFOO);
		if (NLFLJONIMII == null)
		{
			LKPKEOCIFAI.GCCFAOAADKO.ForcePreLoadAll();
			foreach (KIFAHDCJPML item in LKPKEOCIFAI.GCCFAOAADKO.GetList())
			{
				if (item.FIPEMHKGJEO.IndexOf(605u) > -1)
				{
					NLFLJONIMII = item;
					break;
				}
			}
		}
		Singleton<BNBBMLJDNKF>.Instance.DHMFNHAFLIH(NLFLJONIMII, KLDJMLMACHB.CaffeBar);
	}

	private void GANCACOPBFL()
	{
		FBBGNAAKFAD();
		IBHOPDJLNJG();
	}

	public void JBGOINHDFMM(uint LOFLACBIOLH, ADKKOFDHNJG GFHNAHCPKBN, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		GJNFHGOFJFI gJNFHGOFJFI = new GJNFHGOFJFI();
		gJNFHGOFJFI.OMAPAFHFMIK = LOFLACBIOLH;
		gJNFHGOFJFI.NMNNDHHFFIC = GFHNAHCPKBN;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(gJNFHGOFJFI, JJKNCOLEFOO);
	}

	private void CBILMNBNACC(MGOFHHNBOBC CBJNHMPKKCN)
	{
		_ = CBJNHMPKKCN.PFJDPKLMFBG;
	}

	private void HHBIPAOCPGK()
	{
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<EDDEFFKKALI>(AFKDMDMGOAJ.MsgScLobbyCustomizeRoomInfo, OJEDFOALDJI);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<IBNPMAKPONJ>(AFKDMDMGOAJ.MsgScLobbySetCustomizeRoom, NHGMAFBNCIN);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<GIFDIFENJNP>(AFKDMDMGOAJ.MsgScLobbyCustomizeRoomSetTheme, NJAMDMIANDO);
	}

	private void FMIPCPKNADB()
	{
		MIBPEAMAHKI = new LobbyEventManagerData();
		MIBPEAMAHKI.MPCNKJNKGOL(null);
		IAPOELPMFMD = new Dictionary<uint, bool>();
		BMANFCANKEG = new Dictionary<uint, PHLLHIOEKEE>();
		GAMDNPKLKMK = new RepeatedField<uint>();
		EMFLMBNBBDI = new RepeatedField<uint>();
		MEIHICOKLHD = new RepeatedField<uint>();
		NHIGCKAJLMG.Clear();
		FAHBAANPPGG.Clear();
		HBFHFCJDMED.Clear();
	}

	private static bool HCHGCCFAILA(DGBBKFOBINP DMLAAAJAFLL, out KDLPIMMJOOH MJCKAFAFJCH, out string PGJKIKKCAPJ)
	{
		uint ACOMAGONNML = DMLAAAJAFLL.NEHAAJCANMG;
		if ((ACOMAGONNML == 0 && !JHHAMJHEILC.DKHBFNCBGMF(out ACOMAGONNML, out PGJKIKKCAPJ)) || !HGGEENAICLP(ACOMAGONNML, out PGJKIKKCAPJ))
		{
			MJCKAFAFJCH = null;
			return false;
		}
		List<EMJNKIJHGKG> list = new List<EMJNKIJHGKG>(DMLAAAJAFLL.JLJHKDKKIOE.Count);
		foreach (uint item in DMLAAAJAFLL.JLJHKDKKIOE)
		{
			if (!PLNJLNJCONE(item, out var HBPIDIGCCAA, out var _, out PGJKIKKCAPJ))
			{
				MJCKAFAFJCH = null;
				return false;
			}
			list.Add(HBPIDIGCCAA);
		}
		return KDLPIMMJOOH.HLCMLHODOEA(ACOMAGONNML, DMLAAAJAFLL.LGDLKCCMDDM, list, out MJCKAFAFJCH, out PGJKIKKCAPJ);
	}

	public void OCOHDNINMFN()
	{
		JFGKBJCHKBP.Clear();
		KDAOBDCMGHP.Clear();
	}

	public void GAACHBDLGCF(FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		if (PCLGMFHGCAL())
		{
			PEBKLHFNOCA dKMPBDOFJNA = new PEBKLHFNOCA();
			Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, JJKNCOLEFOO);
		}
	}

	public bool FDDMKHACAFN(uint ANMNDKFBGLL)
	{
		return GameSettingConfig.GetInt(Singleton<AccountNetCmdHandler>.Instance.GetUID() + NEHNHAKBBHB.LJMHLMDDHMA + ANMNDKFBGLL) == 0;
	}

	public bool HPOHGHHEBLA(uint MGKBJEMCFNC)
	{
		return GameSettingConfig.GetInt(Singleton<AccountNetCmdHandler>.Instance.GetUID() + NEHNHAKBBHB.CBJDANDMGBJ + MGKBJEMCFNC) == 0;
	}

	public int JHEPOFMBINP(uint FGGOFDJBDKM)
	{
		NGGBAOMODNK dataById = LKPKEOCIFAI.JIBMJKOPLEJ.GetDataById(FGGOFDJBDKM);
		if (dataById == null)
		{
			return -1;
		}
		List<int> list = EPFPMJLNHCF(FGGOFDJBDKM);
		if (dataById.DJGPIFCAILJ != 3 && list.Count > 0)
		{
			return list.get_Item(0);
		}
		int result = -1;
		foreach (int item in list)
		{
			int num = KJJHFLMDDCF(FGGOFDJBDKM);
			if (item == num)
			{
				result = num;
				break;
			}
		}
		return result;
	}

	public List<ADFEIBNANCI> ECFABLCFKOP()
	{
		LKPKEOCIFAI.FJEMBNGAPPC.ForcePreLoadAll();
		return LKPKEOCIFAI.FJEMBNGAPPC.GetList();
	}

	public bool MJFBAPPCGKG()
	{
		bool result = false;
		LKPKEOCIFAI.MINKPNHIEAA.ForcePreLoadAll();
		foreach (AFLDDPJFLJD item in LKPKEOCIFAI.MINKPNHIEAA.GetList())
		{
			if ((item.CICBJAGANKJ == 0 || Singleton<BJMKLHLNMJL>.Instance.FJMOFKDCHHI((uint)LGKMAACCKOO.LobbyCommanderClothes.GetHashCode(), item.CICBJAGANKJ) != 0) && true && AHIGKKEDJBG(item.NFNNCOGKONI))
			{
				result = true;
				break;
			}
		}
		return result;
	}

	public void KFOACCOJONM(ANPEJKABBJA PAAMEFLHNON, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		HGIKLFEAPPN hGIKLFEAPPN = new HGIKLFEAPPN();
		hGIKLFEAPPN.HHBIILALFBA = PAAMEFLHNON;
		if (Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(hGIKLFEAPPN, JJKNCOLEFOO) == 0)
		{
			JJKNCOLEFOO?.Invoke(-1000002);
		}
	}

	private int PMOBFIOEEKK(MFIGHDBBMCJ CHLOOJCBMLD)
	{
		if (!GLJLMPLKPEK.BDHAHJPBOBF())
		{
			return 0;
		}
		return 1;
	}

	public List<FMNHLNNEMIO> JJKGJFHCBOC(uint IMMJDDPMPDO = 0u)
	{
		if (IMMJDDPMPDO == 0)
		{
			IMMJDDPMPDO = OKGGAIJMDKK;
		}
		CMDCNJFGHFE();
		List<FMNHLNNEMIO> list = KFEGGCDOFAP(IMMJDDPMPDO)?.MIMHFEHMJDI.Values.ToList() ?? new List<FMNHLNNEMIO>();
		GCMMNDGHFJP(list);
		return list;
	}

	public void BEDGDJOGPAH(uint GOLBJICPKEE, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		GNLLAOPBLGL gNLLAOPBLGL = new GNLLAOPBLGL();
		gNLLAOPBLGL.LDGIGHCJCIM = GOLBJICPKEE;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(gNLLAOPBLGL, JJKNCOLEFOO);
	}

	public bool NILIEPDGPNB()
	{
		if (NFBEEBMJGGG == null)
		{
			return false;
		}
		foreach (DLCKIJMFIAL item in NFBEEBMJGGG)
		{
			if (item.OGDBJFNOJBP != JPCGLJLEFIE.Unlocked)
			{
				continue;
			}
			foreach (MCHPIMHPNGB item2 in item.HJAPNINMDFE)
			{
				if (item2.BNNJGICMDMC == JPCGLJLEFIE.Unlocked && !IDNKIHNAPDD(item2.PLIAKPIMEOB.EHPGDGCOFFM))
				{
					return true;
				}
			}
		}
		return false;
	}

	public void CBIGBMCJPPF(uint PKKBGPMCCOA, uint OFJABDAKEHP, uint LCOENBNFJBE)
	{
		Singleton<MessageSystemEx>.Instance.SendMessage(41309u, null);
		_ = EKENMLGLFNJ.get_Item(LCOENBNFJBE)?.CNLMPCFIHMD.LFKFLCEBIGO;
	}

	public bool CJJHIDLABAL()
	{
		if (!Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.Lobby))
		{
			return false;
		}
		return AMPPDFDJADB != 0;
	}

	private void KDAHEHIFNBG()
	{
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<EDDEFFKKALI>(AFKDMDMGOAJ.MsgScLobbyCustomizeRoomInfo, OJEDFOALDJI);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<IBNPMAKPONJ>(AFKDMDMGOAJ.MsgScLobbySetCustomizeRoom, NHGMAFBNCIN);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<GIFDIFENJNP>(AFKDMDMGOAJ.MsgScLobbyCustomizeRoomSetTheme, NJAMDMIANDO);
	}

	private void EEGNDNEDFHL(uint OFJABDAKEHP)
	{
		LoggerHelper.Info($"[LobbyPartyMission] [NetCmdLobbyData] CompleteMissionSection section: {OFJABDAKEHP}.");
		AOCNCHBALPK aOCNCHBALPK = LDODNLOMBNL.get_Item(OFJABDAKEHP);
		if (aOCNCHBALPK.ALDEGNPEDKB())
		{
			LoggerHelper.Info($"[LobbyPartyMission] [NetCmdLobbyData] CompleteMissionSection Success section: {OFJABDAKEHP}.");
			KGNOAIGGEHO.Add(aOCNCHBALPK.HLONONMPEDJ);
			aOCNCHBALPK.BECIBPDDHNL();
			GOIMCNGCGPJ = null;
		}
		else
		{
			LoggerHelper.Info($"[LobbyPartyMission] [NetCmdLobbyData] CompleteMissionSection Failed section: {OFJABDAKEHP}.");
		}
	}

	private void POFFFDHCHFC(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (DKMPBDOFJNA.NGKDJOAJPGD == null)
		{
			return;
		}
		uint num = (uint)DKMPBDOFJNA.NGKDJOAJPGD;
		if (AHDPAHGJGJH && !Singleton<BNCAOIBMLMO>.Instance.CPJGDLIENFE)
		{
			if (!OMILAFPFGGL.Contains(num))
			{
				OMILAFPFGGL.Add(num);
			}
			OJNGOICPEHJ(num, () =>
			{
				PNMGBEFBAED();
			});
		}
		else if (IIFGOEHAMLF && !Singleton<BNCAOIBMLMO>.Instance.CPJGDLIENFE)
		{
			if (!PIICILCOPLD.Contains(num))
			{
				PIICILCOPLD.Add(num);
			}
			OJNGOICPEHJ(num, () =>
			{
				JFGOMGAOJAH();
			});
		}
	}

	public void OCOEBHDILBA(FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(new CCNNOFDKFEG(), JJKNCOLEFOO);
	}

	private void LBKMJLLHLBM(MPFPGKLNEOG IHIJNGMLPPK)
	{
		if (MDKMJFGKKPK.KDLGOFFHGDH == IHIJNGMLPPK.KFADGNCMBGM.KDLGOFFHGDH)
		{
			OEMGFNIOIGF = (int)(IHIJNGMLPPK.JENMMJFKBCO - MDKMJFGKKPK.JENMMJFKBCO);
			MDKMJFGKKPK.JENMMJFKBCO = IHIJNGMLPPK.JENMMJFKBCO;
			MDKMJFGKKPK.JCNCAPNCKAC = IHIJNGMLPPK.JCNCAPNCKAC;
			MDKMJFGKKPK.PKCIPKKJBOH = true;
		}
	}

	public int CFMAALMNJFH()
	{
		int num = 0;
		foreach (KeyValuePair<uint, PHLLHIOEKEE> item in BMANFCANKEG)
		{
			if (item.Value == null)
			{
				continue;
			}
			KNJIPKOPCLH dataById = LKPKEOCIFAI.KFMKALECNJI.GetDataById(item.Value.EGMMPPMFOHG);
			if (dataById != null)
			{
				if (dataById.NLCEOGLCJCH == 1)
				{
					num |= 2;
				}
				else if (dataById.NLCEOGLCJCH == 2)
				{
					num |= 4;
				}
			}
		}
		return num;
	}

	public static string LHCCACIILLI(ByteString IMAABEPJCKI)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		checked
		{
			_ = /*Error near IL_0003: Stack underflow*/- /*Error near IL_0003: Stack underflow*/;
			/*Error near IL_0003: Unknown opcode: 0xC0*/;
		}
	}

	public int PPDCAOMGABG(uint JACONMNICNN)
	{
		bool flag = PGCDLFJOLEL.HMJGALHBBFB(GGKPHEFGOLL(JACONMNICNN), false);
		PGCDLFJOLEL.HMJGALHBBFB(CPFOGGOGHBA(JACONMNICNN), false);
		OOEDOMCFFAM dataById = LKPKEOCIFAI.CJPJOENAHLN.GetDataById(JACONMNICNN);
		bool flag2 = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(dataById.AHIMLLJCLLP) != null;
		if (!Singleton<CPEBOKAGMIK>.Instance.IGEOKNILOCF(JACONMNICNN) || !flag2)
		{
			if (!flag)
			{
				return 1;
			}
		}
		else if (Singleton<COGHNFFEMCF>.Instance.EHDHLJFCMGO(JACONMNICNN))
		{
			return 2;
		}
		return 0;
	}

	private int KAAKILGBKAA(AIGIFIDLNLN PNAABFMFOBI)
	{
		if (JBNLHDFBLBP.TryGetValue(PNAABFMFOBI, out var value))
		{
			for (int i = 0; i < value.Count; i++)
			{
				if (HCHBJEMGAFF.IndexOf(value.get_Item(i)) < 0)
				{
					return 1;
				}
			}
		}
		return 0;
	}

	private void HMCHCGOPFNH(BaseLobbyEvent ENHBGFAPOJE, BaseLobbyEvent MMHGCCFHOFN = null)
	{
		switch (ENHBGFAPOJE.Priority)
		{
		case LDLFGDNEKJI.Core:
			AEPDAIDKPIC();
			break;
		case LDLFGDNEKJI.Important:
			GCJJEICENFN(MMHGCCFHOFN);
			break;
		case LDLFGDNEKJI.Normal:
			GCJJEICENFN(MMHGCCFHOFN);
			break;
		case LDLFGDNEKJI.Random:
			GCJJEICENFN(MMHGCCFHOFN);
			break;
		}
	}

	private void LKHFPGCABMD(List<LMHDAELCOLA> NNCJEGFNDKP)
	{
		NNCJEGFNDKP.Sort((LMHDAELCOLA MDLJCPCEJCM, LMHDAELCOLA JNMGEKPDOCF) =>
		{
			int num = ((MDLJCPCEJCM.OMPKIALFHKL != IMGHNIFGJKD) ? 16 : 0);
			int num2 = ((JNMGEKPDOCF.OMPKIALFHKL != IMGHNIFGJKD) ? 16 : 0);
			int num3 = (MDLJCPCEJCM.CJDBGAAANPA ? 8 : 0);
			int num4 = (JNMGEKPDOCF.CJDBGAAANPA ? 8 : 0);
			int num5 = 0;
			if (MDLJCPCEJCM.HKFDNEOLLAE != 0 && MDLJCPCEJCM.CJDBGAAANPA)
			{
				num5 = ((MDLJCPCEJCM.CBHMMBFJCDA > Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(MDLJCPCEJCM.HKFDNEOLLAE, 0L)) ? 4 : 0);
			}
			int num6 = 0;
			if (JNMGEKPDOCF.HKFDNEOLLAE != 0 && JNMGEKPDOCF.CJDBGAAANPA)
			{
				num6 = ((JNMGEKPDOCF.CBHMMBFJCDA > Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(JNMGEKPDOCF.HKFDNEOLLAE, 0L)) ? 4 : 0);
			}
			int num7 = (MDLJCPCEJCM.PMJDMEGEPDK ? 2 : 0);
			int num8 = (JNMGEKPDOCF.PMJDMEGEPDK ? 2 : 0);
			int num9 = MDLJCPCEJCM.MCECGOJNAPA.CompareTo(JNMGEKPDOCF.MCECGOJNAPA);
			return (num + num3 + num5 + num9 + num7).CompareTo(num2 + num4 + num6 + num8);
		});
	}

	public static uint PPLMNCFPKGC(uint FCPGFIFHLFO)
	{
		LKPKEOCIFAI.MOOIJAEABAI.ForcePreLoadAll();
		foreach (MFLBMHINIFA item in LKPKEOCIFAI.MOOIJAEABAI.GetList())
		{
			if (item.EMFLAKIJLKP == FCPGFIFHLFO)
			{
				return item.IHCHOJFOAAJ;
			}
		}
		return 0u;
	}

	private void OMCODHAMEDN(OLLFAEDDPBD DMLAAAJAFLL)
	{
	}

	private void IMPHIKGPAIN(ICBOHNNNDAG KHNHDDMOFLH)
	{
		NJCNJHBENLF.Clear();
		NAMHIFFPFHK.Clear();
		HFGCHFIAHLA.Clear();
		NIHEDHBBFOA = KHNHDDMOFLH.KONOAELJELG;
		NBOAJFHLBBF = KHNHDDMOFLH.DLAGPGFOOAC;
		DIIOIIICFKJ(KHNHDDMOFLH);
		LKPKEOCIFAI.HCDIEIJNCHP.ForcePreLoadAll();
		foreach (OBBLLJMKINK item in LKPKEOCIFAI.HCDIEIJNCHP.GetList())
		{
			if (item.ICOKDFHIBAE == 2)
			{
				bool flag = false;
				foreach (uint item2 in item.KCOLPEGLFBH)
				{
					FIIHKPPPKLA dataById = LKPKEOCIFAI.ABDEIBIAMGA.GetDataById(item2);
					if (dataById != null && DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() >= dataById.PJGLDKEOBNI)
					{
						flag = true;
						break;
					}
				}
				if (!flag)
				{
					continue;
				}
			}
			bool flag2 = KHNHDDMOFLH.EPCGPDFAONL.Contains(item.NFFKJPBFJEF);
			if (NJCNJHBENLF.TryGetValue(item.NPHIFIMDPEA, out var value))
			{
				if (value.CBLHHMLLKCE < item.JAOCCBIECPE)
				{
					value.IDGJGFOCDPD = false;
				}
				continue;
			}
			bool flag3 = false;
			uint cBLHHMLLKCE = 1u;
			if (item.ICOKDFHIBAE == 1)
			{
				flag3 = KHNHDDMOFLH.OFECINKCBKB.TryGetValue(item.NPHIFIMDPEA, out var value2);
				if (value2 != item.JHFEPMJBNEB)
				{
					continue;
				}
				cBLHHMLLKCE = value2;
			}
			else
			{
				flag3 = KHNHDDMOFLH.CAINCBCHJDP.Contains(item.NPHIFIMDPEA) || item.ABCNBFPICGG;
			}
			value = new LMHDAELCOLA(item)
			{
				CBLHHMLLKCE = cBLHHMLLKCE,
				CJDBGAAANPA = !flag3,
				IDGJGFOCDPD = (item.ICOKDFHIBAE != 2),
				PMJDMEGEPDK = !flag2
			};
			NJCNJHBENLF.Add(item.NPHIFIMDPEA, value);
			if (value.MKMCIDGAHED)
			{
				NAMHIFFPFHK.Add(value);
			}
			else
			{
				HFGCHFIAHLA.Add(value);
			}
		}
		LKHFPGCABMD(HFGCHFIAHLA);
		LKHFPGCABMD(NAMHIFFPFHK);
	}

	private bool OOKIHGCDHAL()
	{
		CoreLobbyEvent coreLobbyEvent = BGMNEOOOMNM();
		CoreLobbyEvent coreLobbyEvent2 = BGGKMHEHABJ();
		if (KPJCAOEMJHA() && coreLobbyEvent2 != null)
		{
			return true;
		}
		if (coreLobbyEvent != null)
		{
			GKLEIDLCGOD(coreLobbyEvent);
			Singleton<ELCLECKEIGP>.Instance.DGKMDNPMBJN();
			return true;
		}
		return false;
	}

	public void BPGINKKCGEE(IOCKFEFDBIH BLBAOLKJKLI)
	{
		JKHCGFBKENB = BLBAOLKJKLI.CFHGOMLELFD;
		OEFFGLCEBLN = BLBAOLKJKLI.OKDCGCHBAKE;
		JKHCGFBKENB.JAHCDHJCNAE = BLBAOLKJKLI.OKDCGCHBAKE;
		APIGIKOIKOH = BLBAOLKJKLI.LKCIBCPIEEO;
		FJLDELEMPCN = BLBAOLKJKLI.IFAEHDNEFBF;
	}

	public void HHEDEJAOGNI(uint DIEJBGCHHHM)
	{
		OKGOEDEILHK oKGOEDEILHK = new OKGOEDEILHK();
		oKGOEDEILHK.MLABPKIEJKK = DIEJBGCHHHM;
		HBFHFCJDMED.Add(DIEJBGCHHHM);
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(oKGOEDEILHK);
	}

	public void NEMNPOGCGCO()
	{
		if (HPGIOLDJHMG == null || MonoSingleton<LobbyHelper>.IMEHFOJFKKB.curThemeMode != LINLGPJHBJL.Party)
		{
			return;
		}
		if (HPGIOLDJHMG.DGDCMHNACAL == null)
		{
			EGEHOAFAPLJ(HPGIOLDJHMG.JKPNMLBFEJG);
			if (BKIEFPDBBOL)
			{
				BKIEFPDBBOL = false;
				PNMGBEFBAED();
			}
		}
		else
		{
			NDLKHFMOPBG = HPGIOLDJHMG.DGDCMHNACAL;
			EOIBEGHEMAO = true;
			DHBPGOFNMLF(HPGIOLDJHMG.DGDCMHNACAL.BJHIGAPDGBP, HPGIOLDJHMG.DGDCMHNACAL.HLONONMPEDJ, HPGIOLDJHMG.DGDCMHNACAL.MCLEDFNPEPE);
			FNHPDPMGNFO();
			if (BKIEFPDBBOL)
			{
				BKIEFPDBBOL = false;
				JFGOMGAOJAH();
			}
		}
		Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.PartyStartEntrance, null, null);
	}

	private void CGNINCOBBBK(JEFIGOPPJIB FJKDPDBAOCJ)
	{
		foreach (KeyValuePair<uint, GBFJCKGNEJP> item in FJKDPDBAOCJ.JFPOJBGBCDM)
		{
			if (!PKCBINGLDLA.ContainsKey(item.Key))
			{
				INFPEFNEJMB iNFPEFNEJMB = new INFPEFNEJMB(item.Value.BJHIGAPDGBP);
				PKCBINGLDLA.set_Item(item.Key, iNFPEFNEJMB);
				KAOFFHKDPPJ(iNFPEFNEJMB, iNFPEFNEJMB.KFONHAGKEMM);
				iNFPEFNEJMB.BBJIHDFJIDN(item.Value);
			}
		}
	}

	public List<FFOKLPLMDBJ> BGGHANDHMPL(uint IHCHOJFOAAJ)
	{
		List<FFOKLPLMDBJ> list = new List<FFOKLPLMDBJ>();
		foreach (KeyValuePair<uint, List<FFOKLPLMDBJ>> item in DNMJLHPDNFA)
		{
			foreach (FFOKLPLMDBJ item2 in item.Value)
			{
				if (item2.HFECNFHCGGM == IHCHOJFOAAJ)
				{
					list.Add(item2);
				}
			}
		}
		return list;
	}

	public unsafe void CKBOEMDIMBE()
	{
		uint num = NEOFDBGNIGE();
		if (num != 0)
		{
			INFPEFNEJMB iNFPEFNEJMB = OGIKFKDILNO(num);
			if (iNFPEFNEJMB != null && iNFPEFNEJMB.DNGDKJONIMN())
			{
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UILobbyPartyPlotEntrancePanel, new BEAKDACNHBE
				{
					PEBLLKKKKPK = true,
					KFJMDNJECFJ = false,
					GGILAEAEPBG = false
				});
			}
			else if (Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.LobbyParty) && HJIIMBKNKAO(num))
			{
				if (LADMEBKGCEO(num))
				{
					if (!AHDPAHGJGJH)
					{
						LLNIFLLHDHH(num, (int msg) =>
						{
							//IL_0002: Invalid comparison between Unknown and F8
							if ((double)/*Error near IL_0004: Stack underflow*/ <= *(double*)5)
							{
								/*Error: Invalid branch target*/;
							}
							if (/*Error near IL_0009: Stack underflow*/ < /*Error near IL_0009: Stack underflow*/)
							{
								/*Error: Invalid branch target*/;
							}
							/*Error near IL_0009: Unknown opcode: 0xAD*/;
						});
					}
					else
					{
						Singleton<FBMILMFLJFI>.Instance.GEIOABBAJIF();
					}
				}
				else
				{
					if (AHDPAHGJGJH || IIFGOEHAMLF)
					{
						CBOBGFJBHFE();
					}
					Singleton<FBMILMFLJFI>.Instance.GEIOABBAJIF();
				}
			}
			else
			{
				Singleton<FBMILMFLJFI>.Instance.GEIOABBAJIF();
			}
		}
		else
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UILobbyPartyPlotEntrancePanel, new BEAKDACNHBE
			{
				PEBLLKKKKPK = true,
				KFJMDNJECFJ = false,
				GGILAEAEPBG = false
			});
		}
	}

	public void BOICKMKGLEA(uint BADOOEGGGPL)
	{
		KJGKBFAIOOH = true;
	}

	private void ALBHLJGONPH()
	{
		LEJFOMMKKKK = false;
		AMKCNNNOICL(KDLPIMMJOOH.LFEJBIAGOFG());
	}

	private void HBHJMHPGPMK()
	{
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<HPHFMCLCAKI>(AFKDMDMGOAJ.MsgScLobbyWelcomeSettingInfo, GKNMPLLPDDM);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<KFHBCFMJHEN>(AFKDMDMGOAJ.MsgScLobbyWelcomeSettingUpdate, MEBKNDCGJEB);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<DBEINLFFOIN>(AFKDMDMGOAJ.MsgScLobbyWelcomeSettingPlayed, NDELMCGJECI);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<PEDNIDHPHNE>(AFKDMDMGOAJ.MsgScLobbyBirthdayCareInfo, EBAGJONNBDO);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<ICOKDFDNGJB>(AFKDMDMGOAJ.MsgScLobbyBirthdayCarePlayedNtf, GANAPKDGHKI);
		Singleton<MessageSystemEx>.Instance.AddListener(3001u, DNMCCHNOIBF);
	}

	public void IHNEADICOHA(List<uint> LEBGJJHFBNF, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		ENIKKIPDGLD eNIKKIPDGLD = new ENIKKIPDGLD();
		eNIKKIPDGLD.GMNOFFPKLPG.AddRange(LEBGJJHFBNF);
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(eNIKKIPDGLD, JJKNCOLEFOO);
	}

	public LMHDAELCOLA BHBFLCLOHOL(uint COMOPPJNCBP)
	{
		NJCNJHBENLF.TryGetValue(COMOPPJNCBP, out var value);
		return value;
	}

	public bool LADMEBKGCEO(uint PKKBGPMCCOA)
	{
		PGHHLLCJJJH dataById = LKPKEOCIFAI.EBBBJOHEIII.GetDataById(PKKBGPMCCOA);
		if (dataById != null && (dataById.MILDAHJLCEO == 0 || BKADJMLCHLK(dataById.MILDAHJLCEO)))
		{
			return true;
		}
		return false;
	}

	private void BJAJBBHICGC(uint LCOENBNFJBE)
	{
		LoggerHelper.Info($"[LobbyPartyMission] [NetCmdLobbyData] TryCompleteReviewingMissionNode node: {LCOENBNFJBE}.");
		if (!IBGHFJAMJMF.ContainsKey(LCOENBNFJBE))
		{
			LoggerHelper.Error($"[LobbyPartyMission] [NetCmdLobbyData] TryCompleteReviewingMissionNode do not ContainsKey node: {LCOENBNFJBE}");
			return;
		}
		KGMCKCGNLHH kGMCKCGNLHH = IBGHFJAMJMF.get_Item(LCOENBNFJBE);
		if (kGMCKCGNLHH.ANCLLGMIGPE())
		{
			LoggerHelper.Info($"[LobbyPartyMission] [NetCmdLobbyData] TryCompleteReviewingMissionNode node: {LCOENBNFJBE} already completed");
		}
		else if (kGMCKCGNLHH.OEIILKPCOBO())
		{
			LoggerHelper.Info($"[LobbyPartyMission] [NetCmdLobbyData] TryCompleteReviewingMissionNode Success node: {LCOENBNFJBE}.");
			kGMCKCGNLHH.GGMPJJACEKC();
			if (kGMCKCGNLHH.HGIDIBJHFPF == 1)
			{
				GLACPPFOGAM.Add(kGMCKCGNLHH.OMLLHNECHED);
				return;
			}
			GLACPPFOGAM.Add(kGMCKCGNLHH.OMLLHNECHED);
			NGKGONKALGI();
			bool flag = true;
			foreach (KGMCKCGNLHH item in DNMKIFPEHNP)
			{
				if (item.PFHPKCEANMK == KGMCKCGNLHH.LJHICHKABBF.InProgress)
				{
					flag = false;
					break;
				}
			}
			if (flag)
			{
				DNMKIFPEHNP.Clear();
			}
			if (!kGMCKCGNLHH.FKOJLNCAIDB())
			{
				GNDDAICCFHE();
				if (kGMCKCGNLHH.JBEKNFMMCIM)
				{
					LoggerHelper.Info($"[LobbyPartyMission] [NetCmdLobbyData] TryCompleteReviewingMissionNode node: {LCOENBNFJBE} is last node.");
					JNNCDCMLLMG(kGMCKCGNLHH.HLONONMPEDJ);
				}
			}
		}
		else
		{
			LoggerHelper.Info($"[LobbyPartyMission] [NetCmdLobbyData] TryCompleteReviewingMissionNode Failed node: {LCOENBNFJBE}.");
		}
	}

	private void BLNDOOBAHNK(JOJFOHHPCOK DKMPBDOFJNA)
	{
		string PGJKIKKCAPJ = null;
		if (DKMPBDOFJNA == null || !PLNJLNJCONE(DKMPBDOFJNA.DDJBFOIOGCC, out var HBPIDIGCCAA, out var _, out PGJKIKKCAPJ))
		{
			LoggerHelper.Error("[DarkovLoot] SC_LobbyDarkShowcaseLootUnlock invalid response: " + (PGJKIKKCAPJ ?? "missing payload") + ".");
			return;
		}
		List<EMJNKIJHGKG> list = new List<EMJNKIJHGKG>(JIDIBNEGNEA.IKHFGEBEKLH());
		if (!JIDIBNEGNEA.OJKOCAHJMAD(HBPIDIGCCAA.NEHAAJCANMG, HBPIDIGCCAA.DDJBFOIOGCC))
		{
			list.Add(HBPIDIGCCAA);
		}
		if (!KDLPIMMJOOH.HLCMLHODOEA(JIDIBNEGNEA.JICINJDPCJL, JIDIBNEGNEA.LEFKNFDGGGJ(), list, out var MJCKAFAFJCH, out PGJKIKKCAPJ))
		{
			LoggerHelper.Error("[DarkovLoot] SC_LobbyDarkShowcaseLootUnlock invalid response: " + PGJKIKKCAPJ + ".");
		}
		else
		{
			AMKCNNNOICL(MJCKAFAFJCH);
		}
	}

	private void PKCDKFAKNAH(uint PPJOKDJIJAJ, RepeatedField<uint> EMIPAMGGOOG)
	{
		foreach (uint item in LKPKEOCIFAI.FCFGMNMKBNK.GetDataById(PPJOKDJIJAJ).OMLLHNECHED)
		{
			if (!IBGHFJAMJMF.ContainsKey(item))
			{
				KGMCKCGNLHH kGMCKCGNLHH = new KGMCKCGNLHH(item);
				IBGHFJAMJMF.set_Item(item, kGMCKCGNLHH);
				if (JIKPDDCMFCP != null)
				{
					JIKPDDCMFCP.NGNHMPOIACE(kGMCKCGNLHH);
				}
				if (EMIPAMGGOOG.Contains(item))
				{
					GLACPPFOGAM.Add(item);
					kGMCKCGNLHH.JOKCNLLPJHK(KGMCKCGNLHH.LJHICHKABBF.Completed);
				}
			}
		}
		foreach (KGMCKCGNLHH value in IBGHFJAMJMF.Values)
		{
			foreach (uint item2 in value.ANOIKEDAKMM)
			{
				if (IBGHFJAMJMF.ContainsKey(item2))
				{
					KGMCKCGNLHH kGMCKCGNLHH2 = IBGHFJAMJMF.get_Item(item2);
					if (!kGMCKCGNLHH2.JMHKANMJGPN.Contains(value.OMLLHNECHED))
					{
						kGMCKCGNLHH2.JMHKANMJGPN.Add(value.OMLLHNECHED);
					}
				}
			}
		}
		if (EMIPAMGGOOG.Length > 0)
		{
			JIKPDDCMFCP.LLCOFDPGIFE(AOCNCHBALPK.NNJBNKIHJJB.InProgress, GLACPPFOGAM);
		}
		bool flag = false;
		foreach (KGMCKCGNLHH value2 in IBGHFJAMJMF.Values)
		{
			if (value2.NFPHIGDBHBG && value2.CNLMPCFIHMD.MEOBLINMHAE == 3)
			{
				List<uint> list = value2.INNBNOIPPKJ.ICKBDJJLNEH;
				if (HAFPLPKFECL.Contains(list.get_Item(1)))
				{
					flag = true;
				}
			}
		}
		if (flag)
		{
			JIKPDDCMFCP.LLCOFDPGIFE(AOCNCHBALPK.NNJBNKIHJJB.InProgress, GLACPPFOGAM);
		}
	}

	private int CDGJJLLGDLL(MFIGHDBBMCJ CBJNHMPKKCN)
	{
		return 1;
	}

	private void AEINDLIAPBD(JNOMHMBKJOK GDMFDEIHLCK)
	{
		NBOAJFHLBBF = GDMFDEIHLCK.NLCEOGLCJCH;
	}

	private void BILDGKCMCLL(PKMBHNJIHIN PAAMEFLHNON)
	{
		OFNCMHFOJHJ = BNBIEELLEML.MNCMHKPLCMO(AOBFACAPPDM.get_Item((int)(PAAMEFLHNON.PMKJECNDEND - 1)));
		GMFFMHPIGJH = BNBIEELLEML.MNCMHKPLCMO(AOBFACAPPDM.get_Item((int)(PAAMEFLHNON.PMKJECNDEND - 1)));
		Singleton<JAFOLEPKFME>.Instance.AEBADNIDNDA(PAAMEFLHNON.NPFHDMLGELF);
		Singleton<EFGLCGLPMEC>.Instance.GILEHBMCMHA();
		Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.OnSchemeSwitchSuccess, PAAMEFLHNON.PMKJECNDEND, null);
	}

	public void CGBKAIECHOD(RepeatedField<uint> KALFPPGNNLH)
	{
		JMMPKEOIJGL.Clear();
		foreach (uint item in KALFPPGNNLH)
		{
			JNJGMKLLICE jNJGMKLLICE = new JNJGMKLLICE(item);
			if (jNJGMKLLICE.IDCDOBMGOKG != 0)
			{
				if (!JMMPKEOIJGL.ContainsKey(jNJGMKLLICE.IDCDOBMGOKG))
				{
					JMMPKEOIJGL.Add(jNJGMKLLICE.IDCDOBMGOKG, new List<JNJGMKLLICE>());
				}
				JMMPKEOIJGL.get_Item(jNJGMKLLICE.IDCDOBMGOKG).Add(jNJGMKLLICE);
			}
		}
	}

	public bool AHPDLPLOALI()
	{
		return Singleton<KCCEOAPFOEH>.Instance.ILKCDDJHNFD(10211u);
	}

	public CICEIHNEBKK PMCFBPINLCN(uint KMAEHLLIODO)
	{
		AJIEKHPEIOM CS_0024_003C_003E8__locals4 = new AJIEKHPEIOM();
		CS_0024_003C_003E8__locals4.storeId = KMAEHLLIODO;
		LDLDDKKCPLH lDLDDKKCPLH = Singleton<OILGONAIODM>.Instance.ELPNKPBEDFN(CS_0024_003C_003E8__locals4.storeId);
		if (lDLDDKKCPLH.MLJBDOFEPOG.NNIGEIDJMFH == 3 || lDLDDKKCPLH.MLJBDOFEPOG.NNIGEIDJMFH == 4)
		{
			CS_0024_003C_003E8__locals4.storeId = lDLDDKKCPLH.MLJBDOFEPOG.EPAKHCCCINF;
		}
		LKPKEOCIFAI.KPOFKNJGCFK.ForcePreLoadAll();
		return LKPKEOCIFAI.KPOFKNJGCFK.GetList().FirstOrDefault((CICEIHNEBKK data) => data.NGLFBDAEJCB == CS_0024_003C_003E8__locals4.storeId);
	}

	public string GGKPHEFGOLL(uint JACONMNICNN)
	{
		return HNEEFCIPKKO(JACONMNICNN) + "/new";
	}

	private void LCMEKANJMEB(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (DKMPBDOFJNA.NGKDJOAJPGD == null)
		{
			return;
		}
		uint item = (uint)DKMPBDOFJNA.NGKDJOAJPGD;
		if (AHDPAHGJGJH && !Singleton<BNCAOIBMLMO>.Instance.CPJGDLIENFE)
		{
			if (!MDNKBACHGFO.Contains(item))
			{
				MDNKBACHGFO.Add(item);
			}
			PNMGBEFBAED();
		}
		else if (IIFGOEHAMLF && !Singleton<BNCAOIBMLMO>.Instance.CPJGDLIENFE)
		{
			if (!FFHPCAIKGFO.Contains(item))
			{
				FFHPCAIKGFO.Add(item);
			}
			JFGOMGAOJAH();
		}
	}

	private BDPBNDNFJPO CGBHIKJAMCE(GPLIILIHENO FHKLPANKFML)
	{
		BDPBNDNFJPO bDPBNDNFJPO = new BDPBNDNFJPO(FHKLPANKFML.HFECNFHCGGM)
		{
			BJHIGAPDGBP = FHKLPANKFML.HFECNFHCGGM,
			OENBIMHBMAG = FHKLPANKFML.OMAMNPMLDHC,
			OCLJNEHJJDN = FHKLPANKFML.MGIIGGGIDGL,
			BNOPGDJMHKF = FHKLPANKFML.PLBODAIFKPH,
			PMKPIBAPPDK = FHKLPANKFML.BLAKGILKCIP
		};
		string[] array = FHKLPANKFML.KBDANJBLDEE.Split(',');
		for (int i = 0; i < array.Length; i++)
		{
			if (uint.TryParse(array[i], out var result))
			{
				bDPBNDNFJPO.PPFCBACKJLJ.Add(result);
			}
		}
		APIOGLLNOMO(bDPBNDNFJPO, FHKLPANKFML);
		COGPIMLPFAB.set_Item(bDPBNDNFJPO.BJHIGAPDGBP, bDPBNDNFJPO);
		return bDPBNDNFJPO;
	}

	public DKHEGGIMPPA CFOEENOLJBD()
	{
		if (MDKMJFGKKPK == null || MDKMJFGKKPK.KDLGOFFHGDH == 0)
		{
			return null;
		}
		DKHEGGIMPPA dKHEGGIMPPA = null;
		DKHEGGIMPPA dKHEGGIMPPA2 = null;
		foreach (uint item in LKPKEOCIFAI.IFDBGFFJKHH.GetDataById(MDKMJFGKKPK.KDLGOFFHGDH).BJHIGAPDGBP)
		{
			DKHEGGIMPPA dataById = LKPKEOCIFAI.FOJKFBDINPF.GetDataById(item);
			if (MDKMJFGKKPK.LDGIGHCJCIM >= dataById.GOLBJICPKEE)
			{
				dKHEGGIMPPA = dataById;
			}
			if (MDKMJFGKKPK.LDGIGHCJCIM < dataById.GOLBJICPKEE)
			{
				dKHEGGIMPPA2 = ((dKHEGGIMPPA == null || MDKMJFGKKPK.NBIAPIJPCMO >= dKHEGGIMPPA.GOLBJICPKEE) ? dataById : dKHEGGIMPPA);
				break;
			}
		}
		if (dKHEGGIMPPA2 == null && dKHEGGIMPPA != null && MDKMJFGKKPK.NBIAPIJPCMO < dKHEGGIMPPA.GOLBJICPKEE)
		{
			return dKHEGGIMPPA;
		}
		return dKHEGGIMPPA2;
	}

	public void FMEKCLFDDMM(bool IEOFCKMDNLC, BIMHIAPDNGO JBLCPAFLFGE, Action OAAPCNOIPCO, uint FKMAJGBGGDM)
	{
		LobbyHelper.EGGCOLENKMM((!IEOFCKMDNLC) ? 1 : 0);
		IOCKFEFDBIH iOCKFEFDBIH = new IOCKFEFDBIH();
		iOCKFEFDBIH.CFHGOMLELFD = JBLCPAFLFGE;
		iOCKFEFDBIH.LKCIBCPIEEO = OAAPCNOIPCO;
		iOCKFEFDBIH.IFAEHDNEFBF = false;
		BPGINKKCGEE(iOCKFEFDBIH);
		Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.NEDHMMFFCGB(0.5f, null, Ease.Linear, EECHJBEKAJE: false);
		if (FKMAJGBGGDM != 0)
		{
			OEOCIIDPCHN = true;
			FNFCBFNIDGP = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.EEIEEAHLPLH;
			DOPDCKHCOBN = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.LBOBFOJNCCN().position;
			KKPLDDJMHDF = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.LBOBFOJNCCN().eulerAngles;
			LobbyHelper.isSceneDayNightSwitching = true;
			if (LobbyHelper.CPNLJKGNMAK() && !MonoSingleton<LobbyHelper>.IMEHFOJFKKB.isHallScene)
			{
				MonoSingleton<LobbyHelper>.IMEHFOJFKKB.AFPJBABPMGM();
			}
			LobbyHelper.MFLOMKLHODD();
			OEOEHHODOMN iAFDJEGAPCB = Singleton<FBMILMFLJFI>.Instance.MOGKHLNBHJG(FKMAJGBGGDM);
			Singleton<FBMILMFLJFI>.Instance.CGPFHCFLGKE(OPAIOHOAACK.Lobby, iAFDJEGAPCB, KLPOLAPCBLG: false, JBHNDMEFFFM: false, LODPNJFOIBN.UILobbyTransitionLoadingPanel);
			HFKAEGCLGKO.GMMDHBMHBLH();
		}
		else
		{
			Singleton<FBMILMFLJFI>.Instance.LADJEOPPLMH(KLPOLAPCBLG: false, CBNCMFIAABF: true);
		}
	}

	public void PNMNJGEOHOC(BIMHIAPDNGO OCOBNKEAJOB)
	{
		ODAJJEGCABJ CS_0024_003C_003E8__locals32 = new ODAJJEGCABJ();
		CS_0024_003C_003E8__locals32.avg3DMetaData = OCOBNKEAJOB;
		CS_0024_003C_003E8__locals32._003C_003E4__this = this;
		CS_0024_003C_003E8__locals32.p = new IOCKFEFDBIH();
		CS_0024_003C_003E8__locals32.p.CFHGOMLELFD = CS_0024_003C_003E8__locals32.avg3DMetaData;
		CS_0024_003C_003E8__locals32.p.IFAEHDNEFBF = false;
		CS_0024_003C_003E8__locals32.p.LKCIBCPIEEO = () =>
		{
			if (BicycleGameManager.CLIDAOGGMDM(out var _, out var CJMOHNKPPKA))
			{
				CS_0024_003C_003E8__locals32.avg3DMetaData.AHICGOPLHOB = IIHAPHKNLBJ.BlackScreen;
				CS_0024_003C_003E8__locals32.avg3DMetaData.EGBPHDEFJBI = true;
				CS_0024_003C_003E8__locals32.avg3DMetaData.LOBDJJIGDGJ = false;
				CS_0024_003C_003E8__locals32.avg3DMetaData.PBBCJAOBHCJ = false;
				CS_0024_003C_003E8__locals32.avg3DMetaData.OLBGFPPNGOG.Add(CJMOHNKPPKA - 1);
				CS_0024_003C_003E8__locals32.avg3DMetaData.GHLKLCGPOGA.set_Item(1, (uint)(CJMOHNKPPKA - 1));
				if (CS_0024_003C_003E8__locals32.avg3DMetaData.OLBGFPPNGOG.Count == 2 && CS_0024_003C_003E8__locals32.avg3DMetaData.GHLKLCGPOGA.Count == 3)
				{
					for (int i = 0; i < CS_0024_003C_003E8__locals32.avg3DMetaData.OLBGFPPNGOG.Count; i++)
					{
						if (i != 1)
						{
							CS_0024_003C_003E8__locals32.avg3DMetaData.GHLKLCGPOGA.set_Item(i, (uint)CS_0024_003C_003E8__locals32.avg3DMetaData.OLBGFPPNGOG.get_Item(i));
						}
					}
				}
				if (0 < CJMOHNKPPKA && CJMOHNKPPKA <= CS_0024_003C_003E8__locals32._003C_003E4__this.MEPICKKAJCF.Count)
				{
					CS_0024_003C_003E8__locals32.p.OKDCGCHBAKE = CS_0024_003C_003E8__locals32._003C_003E4__this.MEPICKKAJCF.get_Item(CJMOHNKPPKA - 1);
				}
				CS_0024_003C_003E8__locals32.avg3DMetaData.JAHCDHJCNAE = CS_0024_003C_003E8__locals32.p.OKDCGCHBAKE;
				Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.ANKIKPLJDEB(1f);
				Singleton<FBMILMFLJFI>.Instance.OFCBFEEBLGJ((IMHOCDOPHBO s) =>
				{
					if (!CS_0024_003C_003E8__locals32.avg3DMetaData.DDBBDMFGOFN && !CS_0024_003C_003E8__locals32.avg3DMetaData.CEGLHPJPGDC)
					{
						CS_0024_003C_003E8__locals32.avg3DMetaData.KEJBAKJOBOF();
					}
					AVG3DMainSystem.IMEHFOJFKKB.PLHHPCEHPML(CS_0024_003C_003E8__locals32.avg3DMetaData, CS_0024_003C_003E8__locals32.p.OKDCGCHBAKE);
				});
			}
			else
			{
				LoggerHelper.Info("[AVG3D] SetBicycleGameAvg3DParam not GetLastGameResult.");
				Singleton<MessageSystemEx>.Instance.SendMessage(BCEMBMPDFGJ.OnAvg3DEnd, CS_0024_003C_003E8__locals32._003C_003E4__this, new INLAKKOIMAP(null, CS_0024_003C_003E8__locals32.avg3DMetaData, CS_0024_003C_003E8__locals32.avg3DMetaData.OLBGFPPNGOG));
			}
		};
		BPGINKKCGEE(CS_0024_003C_003E8__locals32.p);
	}

	private void OGLHEFOCICL(IEnumerable<KeyValuePair<uint, uint>> PGKLMDMKLIC, bool AIDNDBJEMIK = false)
	{
		OAOENDJEIOE = POCCCDAJGKG.HPBALHJKEFM(GKNNCBJCCNG(), PGKLMDMKLIC);
		Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.DarkovBadgeDisplayChanged, this, AIDNDBJEMIK);
	}

	public void MOHPAIPJLLC()
	{
		if (KJLHHLOMPCL)
		{
			return;
		}
		OPDBKJBKFCB = new List<NOIEPNFADMM>();
		KDKFFPCBDIG = new List<NOIEPNFADMM>();
		EMFGHAOPMNL = new List<NOIEPNFADMM>();
		BKOOLFOJGHD = new List<NOIEPNFADMM>();
		LKPKEOCIFAI.LJMKHFNPJBI.ForcePreLoadAll();
		foreach (EFMNBKOPFBF item in LKPKEOCIFAI.LJMKHFNPJBI.GetList())
		{
			foreach (uint item2 in item.BJHIGAPDGBP)
			{
				NOIEPNFADMM dataById = LKPKEOCIFAI.HNDHGACNFMG.GetDataById(item2);
				bool flag = PGCDLFJOLEL.DJBIKILEOPP("UnReadLobbyInteractIdKey" + item2);
				int num = PGCDLFJOLEL.OOCOIBFDPPE("UnReadLobbyInteractIdKey" + item2);
				if (!HNLDGOADFIB(dataById))
				{
					KDKFFPCBDIG.Add(dataById);
				}
				else
				{
					OPDBKJBKFCB.Add(dataById);
				}
				if (!flag || num == 0)
				{
					BKOOLFOJGHD.Add(dataById);
				}
				if (num == 2)
				{
					EMFGHAOPMNL.Add(dataById);
				}
			}
		}
		KJLHHLOMPCL = true;
	}

	public bool EBKNMNIPJOG()
	{
		if (MBBPPKDJBKD == null)
		{
			return false;
		}
		return !MBBPPKDJBKD.KPHPBIHGPOJ;
	}

	public bool DMFFOIICPBC(uint NAJIIMOICOE)
	{
		return GameSettingConfig.GetBool($"ButtGame_Level_{Singleton<AccountNetCmdHandler>.Instance.GetUID()}_{HADLJHNHFNC}_{NAJIIMOICOE}");
	}

	private void GCJJEICENFN(BaseLobbyEvent MMHGCCFHOFN)
	{
		MMHGCCFHOFN?.GHNPBJBDBLI();
	}

	public List<uint> HKNJFEGIPKO()
	{
		List<uint> list = new List<uint>();
		LKPKEOCIFAI.JIPBKELBMME.ForcePreLoadAll();
		DateTime localDateTime = DateTimeOffset.FromUnixTimeSeconds(DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD()).LocalDateTime;
		new DateTime(localDateTime.Year, localDateTime.Month, localDateTime.Day);
		int year = localDateTime.Year;
		List<uint> list2 = MCLIDHOMPFN();
		for (int i = 0; i < list2.Count; i++)
		{
			int num = (int)LKPKEOCIFAI.JIPBKELBMME.GetDataById(list2.get_Item(i)).EKCNEEEADNC;
			uint num2 = list2.get_Item(i);
			if (num < year)
			{
				list.Add(num2);
			}
			else
			{
				if (num != year)
				{
					continue;
				}
				bool flag = false;
				uint num3 = Singleton<AccountNetCmdHandler>.Instance.IBNKKCGBOPB();
				uint num4 = num3 / 100;
				uint num5 = num3 - num4 * 100;
				if (num4 < localDateTime.Month)
				{
					flag = true;
				}
				else if (localDateTime.Month == num4 && num5 <= localDateTime.Day)
				{
					flag = true;
				}
				if (!flag)
				{
					continue;
				}
				if (localDateTime.Month == num4 && num5 == localDateTime.Day)
				{
					if (OCBPMJEENAK(num2))
					{
						list.Add(num2);
					}
				}
				else
				{
					list.Add(num2);
				}
			}
		}
		return list;
	}

	public void BGFECALJEAO(uint GLMHFKJLMDP, uint JACONMNICNN, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		EHEHJKIOJHM eHEHJKIOJHM = new EHEHJKIOJHM();
		eHEHJKIOJHM.OMPKIALFHKL = GLMHFKJLMDP;
		eHEHJKIOJHM.DJJLILLNKDF = JACONMNICNN;
		eHEHJKIOJHM.NBJEJPIKNFM = 0u;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(eHEHJKIOJHM, JJKNCOLEFOO);
	}

	public void HHEDEJAOGNI()
	{
		if (FAHBAANPPGG.Count <= 0)
		{
			return;
		}
		foreach (uint item in FAHBAANPPGG)
		{
			HHEDEJAOGNI(item);
		}
		FAHBAANPPGG.Clear();
	}

	public void PINAJBJNLNG(uint PAPNJOHELJJ)
	{
		GameSettingConfig.SetBool($"ButtGame_Stage_{Singleton<AccountNetCmdHandler>.Instance.GetUID()}_{HADLJHNHFNC}_{PAPNJOHELJJ}", value: true);
	}

	public bool OCBPMJEENAK(uint IHCHOJFOAAJ)
	{
		if (Singleton<INJOENDPKPA>.Instance.BADHABIEAPK.TryGetValue(4u, out var value))
		{
			return value.AILLJFKNAEJ.Contains(IHCHOJFOAAJ);
		}
		return false;
	}

	public void IDEICCIHJCF(FPMEMJGMAJF JJKNCOLEFOO = null, bool AJOEKPKOLLE = false)
	{
		CJKBAFNOLPD cJKBAFNOLPD = new CJKBAFNOLPD();
		cJKBAFNOLPD._003C_003E4__this = this;
		cJKBAFNOLPD.callback = JJKNCOLEFOO;
		if (!AJOEKPKOLLE)
		{
			KNLLFDNGACH.Clear();
		}
		OJFPNNPKJFB = false;
		Singleton<EFGLCGLPMEC>.Instance.OEGEDLDBAII();
		cJKBAFNOLPD.version = ++EPMFCJNEFAE;
		LKPKEOCIFAI.JIBMJKOPLEJ.ForcePreLoadAll();
		cJKBAFNOLPD.roomIds = new List<uint>();
		foreach (NGGBAOMODNK item in LKPKEOCIFAI.JIBMJKOPLEJ.GetList())
		{
			if (item.DJGPIFCAILJ == 3 && !cJKBAFNOLPD.roomIds.Contains(item.FDKMFJFIDEI) && (!AJOEKPKOLLE || !KNLLFDNGACH.Contains(item.FDKMFJFIDEI)))
			{
				cJKBAFNOLPD.roomIds.Add(item.FDKMFJFIDEI);
			}
		}
		if (cJKBAFNOLPD.roomIds.Count == 0)
		{
			if (!AJOEKPKOLLE || KNLLFDNGACH.Count == 0)
			{
				MJHMAAIMLDN.Clear();
			}
			OJFPNNPKJFB = true;
			Singleton<EFGLCGLPMEC>.Instance.JNACHECLPAE();
			cJKBAFNOLPD.callback?.Invoke(-1000001);
			return;
		}
		cJKBAFNOLPD.remaining = cJKBAFNOLPD.roomIds.Count;
		cJKBAFNOLPD.result = -1000001;
		using List<uint>.Enumerator enumerator2 = cJKBAFNOLPD.roomIds.GetEnumerator();
		while (enumerator2.MoveNext())
		{
			GMBKIGOAJGO gMBKIGOAJGO = new GMBKIGOAJGO();
			gMBKIGOAJGO.CS_0024_003C_003E8__locals1 = cJKBAFNOLPD;
			gMBKIGOAJGO.roomId = enumerator2.Current;
			OMBMLJACBCK CS_0024_003C_003E8__locals21 = new OMBMLJACBCK();
			CS_0024_003C_003E8__locals21.CS_0024_003C_003E8__locals2 = gMBKIGOAJGO;
			EAMLMDPDNIB dKMPBDOFJNA = new EAMLMDPDNIB
			{
				IDCDOBMGOKG = CS_0024_003C_003E8__locals21.CS_0024_003C_003E8__locals2.roomId
			};
			CS_0024_003C_003E8__locals21.completed = false;
			FPMEMJGMAJF fPMEMJGMAJF = (int code) =>
			{
				if (!CS_0024_003C_003E8__locals21.completed)
				{
					CS_0024_003C_003E8__locals21.completed = true;
					if (code == -1000001 && CS_0024_003C_003E8__locals21.CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1.version == CS_0024_003C_003E8__locals21.CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1._003C_003E4__this.EPMFCJNEFAE)
					{
						CS_0024_003C_003E8__locals21.CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1._003C_003E4__this.KNLLFDNGACH.Add(CS_0024_003C_003E8__locals21.CS_0024_003C_003E8__locals2.roomId);
					}
					if (code != -1000001)
					{
						CS_0024_003C_003E8__locals21.CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1.result = code;
					}
					int num = CS_0024_003C_003E8__locals21.CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1.remaining - 1;
					CS_0024_003C_003E8__locals21.CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1.remaining = num;
					if (num == 0)
					{
						if (CS_0024_003C_003E8__locals21.CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1.version != CS_0024_003C_003E8__locals21.CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1._003C_003E4__this.EPMFCJNEFAE)
						{
							CS_0024_003C_003E8__locals21.CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1.callback?.Invoke(-1000002);
						}
						else
						{
							CS_0024_003C_003E8__locals21.CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1._003C_003E4__this.OJFPNNPKJFB = CS_0024_003C_003E8__locals21.CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1.result == -1000001;
							Singleton<EFGLCGLPMEC>.Instance.JNACHECLPAE();
							LoggerHelper.Info($"[CustomizeRoom] Room snapshot requests completed: count={CS_0024_003C_003E8__locals21.CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1.roomIds.Count}, result={CS_0024_003C_003E8__locals21.CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1.result}");
							CS_0024_003C_003E8__locals21.CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1.callback?.Invoke(CS_0024_003C_003E8__locals21.CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1.result);
						}
					}
				}
			};
			try
			{
				if (Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, fPMEMJGMAJF) == 0)
				{
					fPMEMJGMAJF(-1000002);
				}
			}
			catch (Exception ex)
			{
				Debug.LogError("[CustomizeRoom] Snapshot request failed: " + ex);
				fPMEMJGMAJF(-1000002);
			}
		}
	}

	public static HashSet<uint> CNAGCHAHOBA(Dictionary<uint, uint> BODGJAKMEJC, uint MJEDPCANPAK)
	{
		HashSet<uint> hashSet = new HashSet<uint>();
		Dictionary<uint, int> dictionary = new Dictionary<uint, int>();
		Dictionary<uint, List<(uint, uint)>> dictionary2 = new Dictionary<uint, List<(uint, uint)>>();
		Dictionary<uint, HashSet<uint>> dictionary3 = new Dictionary<uint, HashSet<uint>>();
		foreach (KeyValuePair<uint, uint> item in BODGJAKMEJC)
		{
			uint key = item.Key;
			uint value = item.Value;
			LEHLFIHMDPK dataById = LKPKEOCIFAI.AKFPNKIJMND.GetDataById(key);
			CONDFODNIPL dataById2 = LKPKEOCIFAI.HENHKMNDKJH.GetDataById(value, ignoreEmpty: true);
			bool flag = (dataById?.ICHENGEAMGJ ?? 0) != 0;
			if (!flag && !Singleton<KCCEOAPFOEH>.Instance.ILKCDDJHNFD(key))
			{
				continue;
			}
			if (flag)
			{
				LEHLFIHMDPK dataById3 = LKPKEOCIFAI.AKFPNKIJMND.GetDataById(key);
				int num = Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(dataById3.CICBJAGANKJ, 0L);
				int num2 = Singleton<ELCLECKEIGP>.Instance.MFIELALHFNE(key, MJEDPCANPAK);
				if (math.max(0, num - num2) <= 0)
				{
					continue;
				}
			}
			uint num3 = 0u;
			LKPKEOCIFAI.MOOIJAEABAI.ForcePreLoadAll();
			if (flag)
			{
				for (int i = 0; i < LKPKEOCIFAI.MOOIJAEABAI.Count; i++)
				{
					MFLBMHINIFA dataByIndex = LKPKEOCIFAI.MOOIJAEABAI.GetDataByIndex(i);
					if (dataByIndex == null || dataByIndex.EMFLAKIJLKP != key)
					{
						continue;
					}
					uint num4 = dataByIndex.DBBILEEFMPI;
					if (num4 == 0)
					{
						break;
					}
					for (int j = 0; j < LKPKEOCIFAI.KPOFKNJGCFK.Count; j++)
					{
						CICEIHNEBKK dataByIndex2 = LKPKEOCIFAI.KPOFKNJGCFK.GetDataByIndex(j);
						if (dataByIndex2 == null || dataByIndex2.DBBILEEFMPI != num4)
						{
							continue;
						}
						num3 = dataByIndex2.EJAINCBCOHJ;
						if (dataByIndex2.APLNPAKBEMJ != 0)
						{
							DBFCIJNFINL dataById4 = LKPKEOCIFAI.HBABODDINNL.GetDataById(dataByIndex2.APLNPAKBEMJ);
							if (dataById4 != null && dataById4.GLDNBCBEKBC.Count > 0)
							{
								num3 = dataById4.GLDNBCBEKBC[0];
							}
						}
						break;
					}
					break;
				}
			}
			else
			{
				num3 = dataById2?.EJAINCBCOHJ ?? 0;
			}
			if (num3 != 0)
			{
				if (!dictionary.ContainsKey(num3))
				{
					dictionary3.set_Item(num3, new HashSet<uint>());
					dictionary.set_Item(num3, BIJDGGGIHGC(num3, dictionary3.get_Item(num3)));
					dictionary2.set_Item(num3, new List<(uint, uint)>());
				}
				dictionary2.get_Item(num3).Add((key, value));
			}
		}
		foreach (KeyValuePair<uint, List<(uint, uint)>> item2 in dictionary2)
		{
			uint key2 = item2.Key;
			int count = item2.Value.Count;
			int num5 = dictionary.get_Item(key2);
			if (count >= num5)
			{
				hashSet.Add(key2);
				continue;
			}
			foreach (var item3 in item2.Value)
			{
				dictionary3.get_Item(key2).Remove(item3.Item1);
				dictionary3.get_Item(key2).Remove(item3.Item2);
			}
			foreach (KeyValuePair<uint, HashSet<uint>> item4 in dictionary3)
			{
				LoggerHelper.Info(string.Format("[ShareCode] {0} 套装缺少: [{1}]", item4.Key, string.Join(", ", item4.Value.ToList())));
			}
		}
		return hashSet;
	}

	private void CBHAGPPKGCK()
	{
		HFGCHFIAHLA.Clear();
		NAMHIFFPFHK.Clear();
		NJCNJHBENLF.Clear();
		IBNDAPLPPCE.Clear();
		NLFLJONIMII = null;
		ACNILPLLGIO = 0u;
		NBOAJFHLBBF = 0u;
		HBALKPIPFJI = 0u;
	}

	public void LFNKILNHGFJ(uint KMFPLPHLAFP, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		PNPMKELKNDJ pNPMKELKNDJ = new PNPMKELKNDJ();
		pNPMKELKNDJ.KDLGOFFHGDH = KMFPLPHLAFP;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(pNPMKELKNDJ, JJKNCOLEFOO);
	}

	public int MFIELALHFNE(uint FCPGFIFHLFO, uint OGEMBDIMKJF)
	{
		int num = 0;
		foreach (KeyValuePair<uint, Dictionary<uint, HGOCGFLJGEH>> item in MJHMAAIMLDN)
		{
			if (item.Key == OGEMBDIMKJF)
			{
				continue;
			}
			foreach (HGOCGFLJGEH value in item.Value.Values)
			{
				if (value.DIFPDBHBDAA == 0 && value.FCPGFIFHLFO == FCPGFIFHLFO)
				{
					num++;
				}
			}
		}
		return num;
	}

	public void NJLBOHGHAPN()
	{
		DateTime dateTime = DKPKAKAEJLO.ODOGCFLNIEM(DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD());
		GameSettingConfig.SetBool($"ButtGame_{Singleton<AccountNetCmdHandler>.Instance.GetUID()}_{HADLJHNHFNC}_{dateTime.Month}_{dateTime.Day}", value: true);
	}

	public int CBIOGBOKBIL(uint KOKKEMABOMA)
	{
		if (MDKMJFGKKPK == null || MDKMJFGKKPK.DPOFEFNKBDA.Count == 0)
		{
			return 0;
		}
		int num = 0;
		for (int i = 0; i < MDKMJFGKKPK.DPOFEFNKBDA.Count; i++)
		{
			if (MDKMJFGKKPK.DPOFEFNKBDA[i] == KOKKEMABOMA)
			{
				num++;
			}
		}
		return num;
	}

	private void EJAHCFDHNKI(IFIACAJEKHF FOKABPCGHLP)
	{
		CLGMFLPNPBC.Clear();
		uint num = Singleton<KCCEOAPFOEH>.Instance.CBPPKGOOKKL;
		LKPKEOCIFAI.MHFBFDBOKCF.ForcePreLoadAll();
		foreach (FGJFHJBAGHM item in LKPKEOCIFAI.MHFBFDBOKCF.GetList())
		{
			if (CLGMFLPNPBC.TryGetValue(item.NPHIFIMDPEA, out var value))
			{
				if (value.CBLHHMLLKCE < item.JAOCCBIECPE)
				{
					value.IDGJGFOCDPD = false;
				}
				continue;
			}
			bool flag = FOKABPCGHLP.NOLHBBGCGJI.TryGetValue(item.NPHIFIMDPEA, out var value2);
			value = new DIBHIKMOANN(item.NPHIFIMDPEA, (value2 == 0) ? 1u : value2)
			{
				CBLHHMLLKCE = value2,
				FGNBELOMJEB = (num >= item.OGCAPAPBEFE),
				CJDBGAAANPA = !flag,
				IDGJGFOCDPD = true
			};
			CLGMFLPNPBC.Add(item.NPHIFIMDPEA, value);
		}
	}

	public void IGICPDFOBNG()
	{
		if (!Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.Lobby))
		{
			string text = HOMJKCMHFCE.MLEHGIHHCMN(PIMBOIHDNAI.Lobby);
			if (!string.IsNullOrEmpty(text))
			{
				PDOCNHDPILG.DLPJCGHFIBL(text);
			}
			return;
		}
		if (AHDPAHGJGJH || IIFGOEHAMLF)
		{
			CBOBGFJBHFE();
		}
		uint fGGOFDJBDKM = DGOPIFCFJHB();
		Singleton<FBMILMFLJFI>.Instance.GEIOABBAJIF(fGGOFDJBDKM);
	}

	public void MBEIMKLGJOF(uint PAPJDGEPNMB, bool PFABNBLJPBK, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		FKDDLFCEINI dKMPBDOFJNA = new FKDDLFCEINI
		{
			NFFKJPBFJEF = PAPJDGEPNMB,
			BOFKDBPIFIF = !PFABNBLJPBK
		};
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, JJKNCOLEFOO);
	}

	public bool DHAMPKMCHLP()
	{
		return Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.Lobby);
	}

	private void IHLDELEEGNP(DNJBEJGCEKM DKMPBDOFJNA)
	{
		INLAKKOIMAP iNLAKKOIMAP = (INLAKKOIMAP)DKMPBDOFJNA.NGKDJOAJPGD;
		if (iNLAKKOIMAP == null)
		{
			return;
		}
		List<uint> nPLONMCKDBL = iNLAKKOIMAP.NPLONMCKDBL;
		LoggerHelper.Info("[LobbyPartyMission] [OnAvg3DEnd]");
		if (AHDPAHGJGJH && !Singleton<BNCAOIBMLMO>.Instance.CPJGDLIENFE)
		{
			foreach (uint item in nPLONMCKDBL)
			{
				LoggerHelper.Info($"[LobbyPartyMission] [OnAvg3DEnd] id = {item}");
				if (!OHEBLLNOIKM.Contains(item))
				{
					OHEBLLNOIKM.Add(item);
				}
			}
			PNMGBEFBAED();
		}
		else
		{
			if (!IIFGOEHAMLF || Singleton<BNCAOIBMLMO>.Instance.CPJGDLIENFE)
			{
				return;
			}
			foreach (uint item2 in nPLONMCKDBL)
			{
				LoggerHelper.Info($"[LobbyPartyMission][Reviewing] [OnAvg3DEnd] id = {item2}");
				if (!KJDBJJLILGE.Contains(item2))
				{
					KJDBJJLILGE.Add(item2);
				}
			}
			JFGOMGAOJAH();
		}
	}

	public bool EEGBBGEJJCL(uint CLJKOPMDEHI)
	{
		FKMNILKEKEL dataById = LKPKEOCIFAI.EDNMADKKMCG.GetDataById(CLJKOPMDEHI);
		if (dataById == null)
		{
			return false;
		}
		if (dataById.ALIEKLKFKJL == 0)
		{
			return true;
		}
		return Singleton<MGBNOPPFPEK>.Instance.ILHHHFJDEOA(dataById.ALIEKLKFKJL);
	}

	private static bool HGGEENAICLP(uint ACOMAGONNML, out string PGJKIKKCAPJ)
	{
		PGJKIKKCAPJ = null;
		if (ACOMAGONNML == 0 || LKPKEOCIFAI.IPJACOGDCJK.GetDataById(ACOMAGONNML, ignoreEmpty: true) == null)
		{
			PGJKIKKCAPJ = $"LobbyDarkovSeasonData is missing or invalid for season {ACOMAGONNML}";
			return false;
		}
		return true;
	}

	public JPCGLJLEFIE OCBPPEHODAH(uint PAPNJOHELJJ)
	{
		if (BFBECNMCDDJ != null && BFBECNMCDDJ.NAFMLNDGLNP.ContainsKey(PAPNJOHELJJ))
		{
			return JPCGLJLEFIE.Finished;
		}
		IIPOBAOBDHJ dataById = LKPKEOCIFAI.FLIANNOCKBA.GetDataById(PAPNJOHELJJ);
		if (dataById != null)
		{
			if (dataById.FHGHOBHELNK == 0 || OCBPPEHODAH(dataById.FHGHOBHELNK) == JPCGLJLEFIE.Finished)
			{
				return JPCGLJLEFIE.Unlocked;
			}
			return JPCGLJLEFIE.PreLocked;
		}
		return JPCGLJLEFIE.None;
	}

	private void CJDALPLCLHE()
	{
		CJKNMMDIJMD();
		Singleton<EFGLCGLPMEC>.Instance.OEGEDLDBAII();
		GFCGCMCCLPA.Clear();
		MJHMAAIMLDN.Clear();
		CEHNFOBPDHN();
	}

	private static bool CGGKOHAKJDN(IEnumerable<KeyValuePair<uint, uint>> HILFEBNGGFD, out string PGJKIKKCAPJ)
	{
		PGJKIKKCAPJ = null;
		if (HILFEBNGGFD == null)
		{
			return true;
		}
		foreach (KeyValuePair<uint, uint> item in HILFEBNGGFD)
		{
			if (!OKLFGBPGCNG(item.Key, item.Value, out PGJKIKKCAPJ))
			{
				return false;
			}
		}
		return true;
	}

	private void HCJCNBNOOLA(NBCFKAJNOBF DMLAAAJAFLL)
	{
		MBLIOLOCMAG.Clear();
		MBLIOLOCMAG.AddRange(DMLAAAJAFLL.OJLGGELJIEA);
		IADOKFNLELD.Clear();
		foreach (KeyValuePair<uint, bool> item in DMLAAAJAFLL.DKMGDGCJGDK)
		{
			IADOKFNLELD.Add(item.Key, item.Value);
		}
	}

	public DIBHIKMOANN NBOJFPLDEOJ(uint BDNIKEFBNLG)
	{
		CLGMFLPNPBC.TryGetValue(BDNIKEFBNLG, out var value);
		return value;
	}

	public void GCMMNDGHFJP<T>(List<T> JPFCMHEDDEJ) where T : NNKFPFMNIHM
	{
		JPFCMHEDDEJ.Sort((T a, T b) =>
		{
			KFIEOPFFIDK kFIEOPFFIDK = a.BFNMHCFDELN;
			KFIEOPFFIDK kFIEOPFFIDK2 = b.BFNMHCFDELN;
			bool flag = kFIEOPFFIDK == KFIEOPFFIDK.LockedCuzPre || kFIEOPFFIDK == KFIEOPFFIDK.LockedCuzTime;
			bool flag2 = kFIEOPFFIDK2 == KFIEOPFFIDK.LockedCuzPre || kFIEOPFFIDK2 == KFIEOPFFIDK.LockedCuzTime;
			return (flag != flag2) ? flag.CompareTo(flag2) : a.BJHIGAPDGBP.CompareTo(b.BJHIGAPDGBP);
		});
	}

	private void DLGOEKDBGPF(IANAEJIGIOH CBJNHMPKKCN)
	{
		FDIMELPBLFN = CBJNHMPKKCN.NLCEOGLCJCH;
		NBOAJFHLBBF = CBJNHMPKKCN.DLAGPGFOOAC;
	}

	private void HENJLBLGAEP(KGMCKCGNLHH NMHIDLMLBHE)
	{
		LoggerHelper.Info($"[LobbyPartyMission] [NetCmdLobbyData] StartReviewingMissionNode node: {NMHIDLMLBHE.OMLLHNECHED}.");
		if (NMHIDLMLBHE.NFPHIGDBHBG || NMHIDLMLBHE.KALMNFALCDB(GLACPPFOGAM))
		{
			LoggerHelper.Info($"[LobbyPartyMission] [NetCmdLobbyData] StartReviewingMissionNode Success node: {NMHIDLMLBHE.OMLLHNECHED}.");
			NMHIDLMLBHE.JFNPINMPGEB();
			DNMKIFPEHNP.Add(NMHIDLMLBHE);
			Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.PartyChangeNodeId, null, NMHIDLMLBHE.OMLLHNECHED);
		}
		else
		{
			LoggerHelper.Info($"[LobbyPartyMission] [NetCmdLobbyData] StartReviewingMissionNode Failed node: {NMHIDLMLBHE.OMLLHNECHED}.");
		}
		Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.PartyRefresh, null, null);
	}

	private void BDJGLFJIAKA(IDKPGIMNNJC CBJNHMPKKCN)
	{
		HBFHFCJDMED.Remove(CBJNHMPKKCN.GJPPMAPDKKF.EGMMPPMFOHG);
		BMANFCANKEG.set_Item(CBJNHMPKKCN.GJPPMAPDKKF.EGMMPPMFOHG, CBJNHMPKKCN.GJPPMAPDKKF);
		GAMDNPKLKMK = CBJNHMPKKCN.PFJDPKLMFBG;
		NDADELHJKMG();
	}

	public List<IPBKBCBBFKC> GIAHOINLKBA(uint OFJABDAKEHP, List<uint> IBCAOEENANJ)
	{
		MJNMLAPIIDI CS_0024_003C_003E8__locals2 = new MJNMLAPIIDI();
		CS_0024_003C_003E8__locals2.completedIds = IBCAOEENANJ;
		FCHBBIOKNLE dataById = LKPKEOCIFAI.LPIFMKDHAAG.GetDataById(OFJABDAKEHP);
		OMCLJJJOAIM dataById2 = LKPKEOCIFAI.FCFGMNMKBNK.GetDataById(dataById.BPNFFFEEKIF);
		List<IPBKBCBBFKC> list = new List<IPBKBCBBFKC>();
		RepeatedField<uint> repeatedField = dataById2.OMLLHNECHED;
		foreach (uint item in dataById2.OMLLHNECHED)
		{
			IPBKBCBBFKC dataById3 = LKPKEOCIFAI.BKAOPPINNMM.GetDataById(item);
			if (!dataById3.HKJNMIBOJOJ.All((uint _id) => CS_0024_003C_003E8__locals2.completedIds.Contains(_id)))
			{
				list.Add(dataById3);
			}
		}
		((IEnumerable<IPBKBCBBFKC>)list).OrderBy((Func<IPBKBCBBFKC, uint>)((IPBKBCBBFKC v) =>
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0004: Stack underflow*/ != /*Error near IL_0003: Stack underflow*/- /*Error near IL_0003: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0006: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = 4;
			/*Error: End of method reached without returning.*/;
		}));
		repeatedField.OrderBy((uint v) => v);
		if (list.Count <= 0)
		{
			IPBKBCBBFKC dataById4 = LKPKEOCIFAI.BKAOPPINNMM.GetDataById(repeatedField[repeatedField.Count - 1]);
			list.Add(dataById4);
		}
		return list;
	}

	public static bool KJCNAGHJJCO(List<uint> IOCKMKKDMFC)
	{
		foreach (uint item in IOCKMKKDMFC)
		{
			uint fCPGFIFHLFO = LDCIGPIBDKF(item);
			if (!Singleton<KCCEOAPFOEH>.Instance.ILKCDDJHNFD(fCPGFIFHLFO))
			{
				return false;
			}
		}
		return true;
	}

	public void NNJFNLFOKIO(uint PKKBGPMCCOA, uint OFJABDAKEHP, uint LCOENBNFJBE, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		if (PLOIFJCAIAL())
		{
			FNCBKNICLEC++;
			AAGODLLDDDK aAGODLLDDDK = new AAGODLLDDDK();
			CDOFHINMJNM = PKKBGPMCCOA;
			NEAPMINICNF = OFJABDAKEHP;
			LHAOIPDJHGN = LCOENBNFJBE;
			aAGODLLDDDK.MJBLFKOOPJB = PKKBGPMCCOA;
			aAGODLLDDDK.HLONONMPEDJ = OFJABDAKEHP;
			aAGODLLDDDK.OMLLHNECHED = LCOENBNFJBE;
			Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(aAGODLLDDDK, JJKNCOLEFOO);
		}
	}

	public void MKJBGIOMGJM(List<uint> BMLPELJCAKG, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		MEDGAMLIFME mEDGAMLIFME = new MEDGAMLIFME();
		mEDGAMLIFME.DPOFEFNKBDA.AddRange(BMLPELJCAKG);
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(mEDGAMLIFME, JJKNCOLEFOO);
	}

	public void ACJDCAEBMMF()
	{
		OMILAFPFGGL.Clear();
		PIICILCOPLD.Clear();
	}

	public Dictionary<uint, Dictionary<uint, HGOCGFLJGEH>> DAFNBMLAGDC()
	{
		return MJHMAAIMLDN;
	}

	private void DGJDKKDKNKN(NIKEFBOCILB IHIJNGMLPPK)
	{
		if (!CLGMFLPNPBC.TryGetValue(IHIJNGMLPPK.NLCEOGLCJCH, out var value))
		{
			return;
		}
		value = new DIBHIKMOANN(IHIJNGMLPPK.NLCEOGLCJCH, IHIJNGMLPPK.CDDNEHGMLHK)
		{
			IDGJGFOCDPD = true,
			CJDBGAAANPA = false,
			FGNBELOMJEB = true
		};
		CLGMFLPNPBC.set_Item(IHIJNGMLPPK.NLCEOGLCJCH, value);
		foreach (FGJFHJBAGHM item in LKPKEOCIFAI.MHFBFDBOKCF.GetList())
		{
			if (value.CBLHHMLLKCE < item.JAOCCBIECPE && value.BAKHEJABFIH == item.NPHIFIMDPEA)
			{
				value.IDGJGFOCDPD = false;
				break;
			}
		}
	}

	private void NDELMCGJECI(DBEINLFFOIN IHIJNGMLPPK)
	{
		MBBPPKDJBKD = IHIJNGMLPPK.EGIMDJAIKPH;
	}

	public void KPAFPGKGMCJ(uint IPOPMAMCKGL, bool BABCMDDDGOA = true, bool FNAMHDNENNE = false, bool BFLJIHBIHIG = false)
	{
		AAFFPFLAPHI CS_0024_003C_003E8__locals30 = new AAFFPFLAPHI();
		CS_0024_003C_003E8__locals30.storyId = IPOPMAMCKGL;
		CS_0024_003C_003E8__locals30.isRosterPanel = BFLJIHBIHIG;
		CS_0024_003C_003E8__locals30.loadModel = FNAMHDNENNE;
		CS_0024_003C_003E8__locals30.storyData = LKPKEOCIFAI.JKHDOMDDFHL.GetDataById(CS_0024_003C_003E8__locals30.storyId);
		if (CS_0024_003C_003E8__locals30.storyData == null)
		{
			return;
		}
		if (!OEOCIIDPCHN)
		{
			FNFCBFNIDGP = 0u;
		}
		OEOCIIDPCHN = false;
		if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.EEIEEAHLPLH == CS_0024_003C_003E8__locals30.storyData.GOPNHDMGGFL)
		{
			Vector3 oPADFCOKLIM = new Vector3((float)CS_0024_003C_003E8__locals30.storyData.PAPLMJCIAEJ[0], (float)CS_0024_003C_003E8__locals30.storyData.PAPLMJCIAEJ[1], (float)CS_0024_003C_003E8__locals30.storyData.PAPLMJCIAEJ[2]);
			Quaternion lLKOLAIIBDB = Quaternion.Euler((float)CS_0024_003C_003E8__locals30.storyData.KEGHJBDHOCF[0], (float)CS_0024_003C_003E8__locals30.storyData.KEGHJBDHOCF[1], (float)CS_0024_003C_003E8__locals30.storyData.KEGHJBDHOCF[2]);
			BIMHIAPDNGO.PHBOCIGOKEC iKBICKDANDO = new BIMHIAPDNGO.PHBOCIGOKEC(oPADFCOKLIM, lLKOLAIIBDB, Vector3.one);
			BIMHIAPDNGO bIMHIAPDNGO = new BIMHIAPDNGO(CS_0024_003C_003E8__locals30.storyId, iKBICKDANDO);
			bIMHIAPDNGO.FOPAOAMGKIC = (CS_0024_003C_003E8__locals30.isRosterPanel ? $"RosterGachaAVG_{CS_0024_003C_003E8__locals30.storyId}" : $"GachaAVG_{CS_0024_003C_003E8__locals30.storyId}");
			bIMHIAPDNGO.LOBDJJIGDGJ = BABCMDDDGOA;
			bIMHIAPDNGO.BCOELJGOHMO = true;
			bIMHIAPDNGO.GIBMKMFOBHH = CS_0024_003C_003E8__locals30.loadModel;
			AVG3DMainSystem.IMEHFOJFKKB.PLHHPCEHPML(bIMHIAPDNGO);
			Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.OnNpcDialogInteractGacha, null, null);
			return;
		}
		FNFCBFNIDGP = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.EEIEEAHLPLH;
		DOPDCKHCOBN = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.LBOBFOJNCCN().position;
		KKPLDDJMHDF = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.LBOBFOJNCCN().eulerAngles;
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.EventManager.PABMNOPOPGP = true;
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.NGNMKJHNLLJ(CS_0024_003C_003E8__locals30.storyData.GOPNHDMGGFL, FHLHNHNONFG: false, () =>
		{
			Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.ANKIKPLJDEB(1f);
			Vector3 oPADFCOKLIM2 = new Vector3((float)CS_0024_003C_003E8__locals30.storyData.PAPLMJCIAEJ[0], (float)CS_0024_003C_003E8__locals30.storyData.PAPLMJCIAEJ[1], (float)CS_0024_003C_003E8__locals30.storyData.PAPLMJCIAEJ[2]);
			Quaternion lLKOLAIIBDB2 = Quaternion.Euler((float)CS_0024_003C_003E8__locals30.storyData.KEGHJBDHOCF[0], (float)CS_0024_003C_003E8__locals30.storyData.KEGHJBDHOCF[1], (float)CS_0024_003C_003E8__locals30.storyData.KEGHJBDHOCF[2]);
			BIMHIAPDNGO.PHBOCIGOKEC iKBICKDANDO2 = new BIMHIAPDNGO.PHBOCIGOKEC(oPADFCOKLIM2, lLKOLAIIBDB2, Vector3.one);
			BIMHIAPDNGO oCOBNKEAJOB = new BIMHIAPDNGO(CS_0024_003C_003E8__locals30.storyId, iKBICKDANDO2)
			{
				FOPAOAMGKIC = (CS_0024_003C_003E8__locals30.isRosterPanel ? $"RosterGachaAVG_{CS_0024_003C_003E8__locals30.storyId}" : $"GachaAVG_{CS_0024_003C_003E8__locals30.storyId}"),
				LOBDJJIGDGJ = false,
				BCOELJGOHMO = true,
				GIBMKMFOBHH = CS_0024_003C_003E8__locals30.loadModel
			};
			AVG3DMainSystem.IMEHFOJFKKB.PLHHPCEHPML(oCOBNKEAJOB);
			Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.OnNpcDialogInteractGacha, null, null);
		});
	}

	public void IAHCJALDPFO()
	{
		if (JEDMHNGBLEE != null)
		{
			Singleton<KOOODOBOGBA>.Instance.GCMPDPMGDHN(JEDMHNGBLEE);
			JEDMHNGBLEE = null;
		}
	}

	private void AMNEDOPJIPJ(ELJKFCPJICJ IHIJNGMLPPK)
	{
		foreach (KeyValuePair<uint, DIBHIKMOANN> item in CLGMFLPNPBC)
		{
			if (!item.Value.FGNBELOMJEB && IHIJNGMLPPK.FAPKFNKKECK >= item.Value.HODFFJBJHIN)
			{
				item.Value.FGNBELOMJEB = true;
			}
		}
	}

	private void NJAMDMIANDO(GIFDIFENJNP DMLAAAJAFLL)
	{
		if (DMLAAAJAFLL != null)
		{
			uint num = DMLAAAJAFLL.IDCDOBMGOKG;
			if (DMLAAAJAFLL.FHIJJKLFAHG != 0)
			{
				GFCGCMCCLPA.set_Item(num, DMLAAAJAFLL.FHIJJKLFAHG);
			}
			else
			{
				GFCGCMCCLPA.Remove(num);
			}
			if (MJHMAAIMLDN.TryGetValue(num, out var value))
			{
				value.Clear();
			}
			PKBINIKBBKL(OFNCMHFOJHJ, num, DMLAAAJAFLL.GPENOCLDAFF);
			PKBINIKBBKL(GMFFMHPIGJH, num, DMLAAAJAFLL.GPENOCLDAFF);
			Singleton<JAFOLEPKFME>.Instance.FOECHHPCAFN();
			Singleton<EFGLCGLPMEC>.Instance.JNACHECLPAE();
			LoggerHelper.Info($"[CustomizeRoom] 主题设置成功 room={num} theme={DMLAAAJAFLL.FHIJJKLFAHG}，已更新主题映射并清空旧 cores");
		}
	}

	public void MOBKBAOEOLH(DAECCEJLGBO PAPJDGEPNMB, uint BBADBPKMNDA, uint KANBFHACCCK, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		FAHEJJFHEDH dKMPBDOFJNA = new FAHEJJFHEDH
		{
			NLCEOGLCJCH = PAPJDGEPNMB,
			JNNLBDGFFEO = new GLELPPMIPFO
			{
				KPHCPDGPJBC = BBADBPKMNDA,
				DMHCKOJOPNN = KANBFHACCCK
			}
		};
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, JJKNCOLEFOO);
	}

	private void PKKPJDHFCKC(ABHJJNAPMNO DKMPBDOFJNA)
	{
		string PGJKIKKCAPJ = null;
		if (DKMPBDOFJNA == null || DKMPBDOFJNA.NEHAAJCANMG == 0 || !OKLFGBPGCNG(DKMPBDOFJNA.NEHAAJCANMG, DKMPBDOFJNA.FELJPPCKCLO, out PGJKIKKCAPJ))
		{
			LoggerHelper.Error("[DarkovLoot] SC_LobbyDarkShowcaseChangeSeasonWall invalid response: " + (PGJKIKKCAPJ ?? "missing payload or season") + ".");
			return;
		}
		Dictionary<uint, uint> dictionary = JIDIBNEGNEA.LEFKNFDGGGJ();
		dictionary.set_Item(DKMPBDOFJNA.NEHAAJCANMG, DKMPBDOFJNA.FELJPPCKCLO);
		if (!KDLPIMMJOOH.HLCMLHODOEA(JIDIBNEGNEA.JICINJDPCJL, dictionary, JIDIBNEGNEA.IKHFGEBEKLH(), out var MJCKAFAFJCH, out PGJKIKKCAPJ))
		{
			LoggerHelper.Error("[DarkovLoot] SC_LobbyDarkShowcaseChangeSeasonWall invalid response: " + PGJKIKKCAPJ + ".");
		}
		else
		{
			AMKCNNNOICL(MJCKAFAFJCH);
		}
	}

	public void HPJHEIJGKAA(uint NAJIIMOICOE)
	{
		GameSettingConfig.SetBool($"ButtGame_Level_{Singleton<AccountNetCmdHandler>.Instance.GetUID()}_{HADLJHNHFNC}_{NAJIIMOICOE}", value: true);
	}

	private void FEHKFMAIBEG(PNMLFKLKMIP BPNAMLNEDMJ)
	{
		GNIBIGABLIJ.Clear();
		foreach (FBABFDCANHJ item in BPNAMLNEDMJ.CKIOEKAGNNF)
		{
			GNIBIGABLIJ.Add(new CKIOEKAGNNF(item.HFECNFHCGGM, item.JEMCDOEBHOF, item.IILPPJKCLIO));
		}
	}

	public bool BCHCAAEOLJC(uint GDMIIBJCHPI)
	{
		return HOMJKCMHFCE.LCKCNCHCODK(GDMIIBJCHPI, HOMJKCMHFCE.AMIMOHLAOML.LobbyOutfitCombo);
	}

	public void PPHPHMENGEJ(uint FGGOFDJBDKM, DJPPPCCPCFN FDDMBOMMIPI)
	{
		if (FDDMBOMMIPI != null)
		{
			if (FDDMBOMMIPI.FHIJJKLFAHG != 0)
			{
				GFCGCMCCLPA.set_Item(FGGOFDJBDKM, FDDMBOMMIPI.FHIJJKLFAHG);
				MJHMAAIMLDN.set_Item(FGGOFDJBDKM, new Dictionary<uint, HGOCGFLJGEH>());
			}
			else
			{
				GFCGCMCCLPA.Remove(FGGOFDJBDKM);
				GNKKNBCENDC(FGGOFDJBDKM, FDDMBOMMIPI);
			}
		}
	}

	public void CABINFABCML()
	{
		FNCBKNICLEC--;
		FNCBKNICLEC = Mathf.Max(FNCBKNICLEC, 0);
		if (FNCBKNICLEC == 0)
		{
			IAHCJALDPFO();
		}
	}

	public int KFBHMFKFPKA(MFIGHDBBMCJ CHLOOJCBMLD)
	{
		if (!Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.LobbyWelcome))
		{
			return 0;
		}
		List<uint> list = HKNJFEGIPKO();
		for (int i = 0; i < list.Count; i++)
		{
			if (!OCBPMJEENAK(list.get_Item(i)))
			{
				return 1;
			}
		}
		return 0;
	}

	private static bool LANDIHMPNPB(int EKCNEEEADNC, int AHJGAFOLMPA, int NPFIMMGKEMM)
	{
		try
		{
			new DateTime(EKCNEEEADNC, AHJGAFOLMPA, NPFIMMGKEMM);
			return true;
		}
		catch (ArgumentOutOfRangeException)
		{
			return false;
		}
	}

	public IReadOnlyList<NPBOBPCDFKG> FNOJPDJNBPP()
	{
		List<NPBOBPCDFKG> list = new List<NPBOBPCDFKG>();
		foreach (KeyValuePair<uint, int> item in Singleton<EEDEOLNDCFF>.Instance.NNFGCJBDKME(LGKMAACCKOO.LobbyDarkovBadge))
		{
			OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(item.Key, ignoreEmpty: true);
			if (dataById == null)
			{
				LoggerHelper.Error($"[DarkovBadge] Missing ItemData for item id {item.Key}.");
				continue;
			}
			KCECAPEFGIJ dataById2 = LKPKEOCIFAI.FPEAHFMGDOC.GetDataById(item.Key, ignoreEmpty: true);
			list.Add(new NPBOBPCDFKG(item.Key, dataById.IILPPJKCLIO, dataById2?.DBHNGFBALDP ?? 0));
		}
		return list;
	}

	private void NMDICANCCBB(EKHLFCEDFJM IHIJNGMLPPK)
	{
		MDKMJFGKKPK.DPOFEFNKBDA.Clear();
		MDKMJFGKKPK.DPOFEFNKBDA.AddRange(IHIJNGMLPPK.KFADGNCMBGM.DPOFEFNKBDA);
		Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.ChangeHelenaFlowerPart, null, null);
	}

	public bool PDMPPPLNLDM(uint FGGOFDJBDKM)
	{
		NGGBAOMODNK dataById = LKPKEOCIFAI.JIBMJKOPLEJ.GetDataById(FGGOFDJBDKM, ignoreEmpty: true);
		if (dataById == null)
		{
			return false;
		}
		if (dataById.DJGPIFCAILJ == 3)
		{
			return LobbyHelper.AJNNEDLFFAO(dataById.FDKMFJFIDEI);
		}
		return false;
	}

	public void KJBHKCMAFEP()
	{
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<GDLPEDNHEAK>(AFKDMDMGOAJ.MsgScLobbyGameFinish, DLMEGOFCICC);
	}

	private static bool OKLFGBPGCNG(uint ACOMAGONNML, uint IOFIAEPHKGL, out string PGJKIKKCAPJ)
	{
		if (!HGGEENAICLP(ACOMAGONNML, out PGJKIKKCAPJ) || IOFIAEPHKGL == 0)
		{
			return PGJKIKKCAPJ == null;
		}
		BGKPBIPLNAN dataById = LKPKEOCIFAI.IPJACOGDCJK.GetDataById(ACOMAGONNML, ignoreEmpty: true);
		if (IOFIAEPHKGL != dataById.HFECNFHCGGM)
		{
			PGJKIKKCAPJ = $"WallId {IOFIAEPHKGL} must be 0 or LobbyDarkovSeasonData.ItemId {dataById.HFECNFHCGGM} for season {ACOMAGONNML}";
			return false;
		}
		return true;
	}

	public void GOLACAJHIOD()
	{
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<PIAFEAIJNEP>(AFKDMDMGOAJ.MsgScLobbyGameInfo, OBFIHMPOKAL);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<FMLELHKNGGH>(AFKDMDMGOAJ.MsgScLobbyGameStart, LKLGLEEFFOO);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<GDLPEDNHEAK>(AFKDMDMGOAJ.MsgScLobbyGameFinish, PPACJBGNAGC);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<LBBGOHIPNDA>(AFKDMDMGOAJ.MsgScLobbyGameClaimUltimateRewards, LMBOHNBADGO);
		Singleton<MessageSystemEx>.Instance.AddListener(1152u, FGIGFEIJEMG);
	}

	public void NBJMNPGEMFE(uint GLMHFKJLMDP)
	{
		HBALKPIPFJI = GLMHFKJLMDP;
	}

	private void DNMCCHNOIBF(DNJBEJGCEKM DKMPBDOFJNA)
	{
		object[] array = DKMPBDOFJNA.NGKDJOAJPGD as object[];
		if (array.Length >= 2)
		{
			uint key = (uint)array[0];
			bool value = (bool)array[1];
			if (OJLFEEGFAHJ.ContainsKey(key))
			{
				OJLFEEGFAHJ.set_Item(key, value);
			}
			else
			{
				OJLFEEGFAHJ.Add(key, value);
			}
		}
	}

	public void POFNKEMFOFB(uint FGGOFDJBDKM, uint FGCKOBMEKBH)
	{
		if (MJHMAAIMLDN.TryGetValue(FGGOFDJBDKM, out var value))
		{
			value.Remove(FGCKOBMEKBH);
		}
	}

	public void GDPNKKMOFEA()
	{
		if (!GAJHOMIJPLH)
		{
			GAJHOMIJPLH = true;
			LKPKEOCIFAI.FJEMBNGAPPC.ForcePreLoadAll();
			foreach (ADFEIBNANCI item in LKPKEOCIFAI.FJEMBNGAPPC.GetList())
			{
				string jOKMLKMJMFD = GGKPHEFGOLL(item.NFNNCOGKONI);
				string jOKMLKMJMFD2 = CPFOGGOGHBA(item.NFNNCOGKONI);
				Singleton<EDKIFPKEJCF>.Instance.HBADCEFODGB(jOKMLKMJMFD, IJGPNKKICEP, 0u, BPKBEEDKILM: false, item.NFNNCOGKONI);
				Singleton<EDKIFPKEJCF>.Instance.HBADCEFODGB(jOKMLKMJMFD2, CDGJJLLGDLL, 0u, BPKBEEDKILM: false, item.NFNNCOGKONI);
			}
		}
		Singleton<EDKIFPKEJCF>.Instance.NIHOFCBKNGI(COMOHOIIFJA);
	}

	public bool IKGEFCKIADF(uint FGGOFDJBDKM)
	{
		if (!Singleton<KCCEOAPFOEH>.Instance.AOEHMNIPLBF(FGGOFDJBDKM))
		{
			return false;
		}
		NGGBAOMODNK dataById = LKPKEOCIFAI.JIBMJKOPLEJ.GetDataById(FGGOFDJBDKM);
		if (dataById == null)
		{
			return false;
		}
		AGAHMDALJKE dataById2 = LKPKEOCIFAI.AGKFOALJKCC.GetDataById(dataById.PKIOIDKPECP);
		if (dataById2 == null)
		{
			return false;
		}
		foreach (uint item in dataById2.HGDCIDANMCL)
		{
			LEHLFIHMDPK dataById3 = LKPKEOCIFAI.AKFPNKIJMND.GetDataById(item);
			if (dataById3 != null && dataById3.LIHMGAABBDM != 0)
			{
				return true;
			}
		}
		return false;
	}

	public void PJALCGICFCL(DGONGLMBHNI PAPJDGEPNMB, uint PAPNJOHELJJ, bool PLDNADKNAIA, uint PLBJLNMMDCI, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		if (MBHIACBCHMG())
		{
			ODGNFHIPOIE oDGNFHIPOIE = new ODGNFHIPOIE();
			oDGNFHIPOIE.NLCEOGLCJCH = DAECCEJLGBO.FinessGame;
			oDGNFHIPOIE.DCFBJEFBAKH = new KHILGANIIMC
			{
				DKNJDLMAHBO = new DEACFAAHHEG
				{
					KPHCPDGPJBC = OKGGAIJMDKK,
					GICFPAGICGE = PAPNJOHELJJ,
					NLCEOGLCJCH = PAPJDGEPNMB
				},
				KMJFHKHIHJC = (PLDNADKNAIA ? PLPKFGMHBGG.LobbyGameWin : PLPKFGMHBGG.LobbyGameLose)
			};
			if (PAPJDGEPNMB == DGONGLMBHNI.Witness)
			{
				oDGNFHIPOIE.DCFBJEFBAKH.JOFALBJKEDA = new LHCAGBKBMGF
				{
					FMGBEOFMIDM = PLBJLNMMDCI
				};
			}
			else
			{
				oDGNFHIPOIE.DCFBJEFBAKH.KOJOMMBIEEA = new FMPONMEFOII
				{
					FMGBEOFMIDM = PLBJLNMMDCI
				};
			}
			Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(oDGNFHIPOIE, JJKNCOLEFOO);
		}
	}

	public bool AKMIDBHGPDA()
	{
		return LLFNBHIJBHP < 0;
	}

	public void HBDOLLABNJK(uint PAPNJOHELJJ, bool PLDNADKNAIA, uint DAIMOCOMPCE, uint GJKMLANHGDD, uint FBGGANHPOHP, uint LBCLCNJIKGI, uint MKLGCENPBKL, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		if (EBLCDFNCHOG())
		{
			ODGNFHIPOIE oDGNFHIPOIE = new ODGNFHIPOIE();
			oDGNFHIPOIE.NLCEOGLCJCH = DAECCEJLGBO.LobbyGamTypeButtGame;
			oDGNFHIPOIE.HAGPFOPJKKJ = new CDDAFNMPFNI();
			oDGNFHIPOIE.HAGPFOPJKKJ.JPHPEOHJEFE = new EGLBGLEHHDF
			{
				NLCEOGLCJCH = HAIFNCGEELM.Normal,
				CNOHJEEMEFI = HADLJHNHFNC,
				GICFPAGICGE = PAPNJOHELJJ
			};
			oDGNFHIPOIE.HAGPFOPJKKJ.KMJFHKHIHJC = (PLDNADKNAIA ? PLPKFGMHBGG.LobbyGameWin : PLPKFGMHBGG.LobbyGameLose);
			oDGNFHIPOIE.HAGPFOPJKKJ.FHGFCABIMMN = MKLGCENPBKL;
			oDGNFHIPOIE.HAGPFOPJKKJ.KOJOMMBIEEA = new DLCBBAPMEMH
			{
				DCKABONAMOO = DAIMOCOMPCE,
				FDFNMPCNEHC = GJKMLANHGDD,
				FHNOPIJEJMA = FBGGANHPOHP,
				LKAKJIBHLNI = LBCLCNJIKGI
			};
			Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(oDGNFHIPOIE, JJKNCOLEFOO);
		}
	}

	public bool HMCJJLOLKJD(uint GLMHFKJLMDP)
	{
		EOICOPLMKAL eOICOPLMKAL = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(GLMHFKJLMDP);
		if (eOICOPLMKAL == null)
		{
			eOICOPLMKAL = Singleton<JPNCPBHPNLA>.Instance.EDIDLJDOPMF(GLMHFKJLMDP);
		}
		if (eOICOPLMKAL == null)
		{
			return false;
		}
		if (HOMJKCMHFCE.LCKCNCHCODK(eOICOPLMKAL.FFHKAFDGNAD.IHCHOJFOAAJ, HOMJKCMHFCE.AMIMOHLAOML.LobbyCommander))
		{
			return eOICOPLMKAL.FFHKAFDGNAD.GEGJFFENGFG;
		}
		return false;
	}

	private int HBIMFDCPLAO(MFIGHDBBMCJ CHLOOJCBMLD)
	{
		return ACCCGMPIKGO();
	}

	public bool PEHNCFMNGIP(uint ANMNDKFBGLL)
	{
		foreach (KeyValuePair<uint, FOGKDJMNAMG> item in NIMEFCPJJAB().JHBJIBCCILG)
		{
			foreach (KeyValuePair<uint, uint> item2 in item.Value.GPENOCLDAFF)
			{
				if (item2.Value == ANMNDKFBGLL)
				{
					return true;
				}
			}
		}
		return false;
	}

	public void PPACJBGNAGC(GDLPEDNHEAK IDHNLKIIHLM)
	{
		if (IDHNLKIIHLM.NLCEOGLCJCH != DAECCEJLGBO.LobbyGamTypeButtGame)
		{
			return;
		}
		if (BFBECNMCDDJ == null)
		{
			PKGMJMIIMDO();
		}
		else if (IDHNLKIIHLM.HAGPFOPJKKJ.JPHPEOHJEFE.NLCEOGLCJCH == HAIFNCGEELM.Normal)
		{
			if (!BFBECNMCDDJ.NAFMLNDGLNP.ContainsKey(IDHNLKIIHLM.HAGPFOPJKKJ.JPHPEOHJEFE.GICFPAGICGE))
			{
				BFBECNMCDDJ.NAFMLNDGLNP.Add(IDHNLKIIHLM.HAGPFOPJKKJ.JPHPEOHJEFE.GICFPAGICGE, new EFMLKKGCMEK
				{
					KPJMJDBIFAE = (IDHNLKIIHLM.HAGPFOPJKKJ.KMJFHKHIHJC == PLPKFGMHBGG.LobbyGameWin)
				});
			}
			else
			{
				BFBECNMCDDJ.NAFMLNDGLNP[IDHNLKIIHLM.HAGPFOPJKKJ.JPHPEOHJEFE.GICFPAGICGE].KPJMJDBIFAE = IDHNLKIIHLM.HAGPFOPJKKJ.KMJFHKHIHJC == PLPKFGMHBGG.LobbyGameWin;
			}
			OMLEPPEFCEI();
		}
		else if (IDHNLKIIHLM.HAGPFOPJKKJ.JPHPEOHJEFE.NLCEOGLCJCH == HAIFNCGEELM.Witness)
		{
			if (!BFBECNMCDDJ.DEDLIGKPMBE.ContainsKey(IDHNLKIIHLM.HAGPFOPJKKJ.JPHPEOHJEFE.GICFPAGICGE))
			{
				BFBECNMCDDJ.DEDLIGKPMBE.Add(IDHNLKIIHLM.HAGPFOPJKKJ.JPHPEOHJEFE.GICFPAGICGE, new CBJENGNJDBJ
				{
					KPJMJDBIFAE = (IDHNLKIIHLM.HAGPFOPJKKJ.KMJFHKHIHJC == PLPKFGMHBGG.LobbyGameWin)
				});
			}
			else
			{
				BFBECNMCDDJ.DEDLIGKPMBE[IDHNLKIIHLM.HAGPFOPJKKJ.JPHPEOHJEFE.GICFPAGICGE].KPJMJDBIFAE = IDHNLKIIHLM.HAGPFOPJKKJ.KMJFHKHIHJC == PLPKFGMHBGG.LobbyGameWin;
			}
			IGMIAMBKENA();
		}
	}

	public static bool KMHOIFPNFLC(uint IPOPMAMCKGL, out bool OFHBBENMCJI)
	{
		BIMHIAPDNGO bIMHIAPDNGO = new BIMHIAPDNGO(IPOPMAMCKGL);
		bool flag = bIMHIAPDNGO.AEMNNNLIDJP.POEAKFJMHPM == 0;
		bool flag2 = bIMHIAPDNGO.AEMNNNLIDJP.POEAKFJMHPM == 1;
		bool flag3 = bIMHIAPDNGO.AEMNNNLIDJP.POEAKFJMHPM == 2;
		bool flag4 = LobbyHelper.ELPMFBDPLID();
		bool flag5 = !flag && flag2 != flag4 && flag3 != !flag4;
		OFHBBENMCJI = flag5 & flag2;
		return flag5;
	}

	private bool FPJDCMHDOJI(BaseLobbyEvent AHDNMPCLDBC, BaseLobbyEvent DOEKJNCOPMC)
	{
		if (AHDNMPCLDBC == null || DOEKJNCOPMC == null || AHDNMPCLDBC.Priority != DOEKJNCOPMC.Priority)
		{
			return false;
		}
		if (AHDNMPCLDBC.EventWeight != DOEKJNCOPMC.EventWeight)
		{
			return AHDNMPCLDBC.EventWeight > DOEKJNCOPMC.EventWeight;
		}
		return AHDNMPCLDBC.EventId < DOEKJNCOPMC.EventId;
	}

	public bool BMJKHBCLGMM(out string IHOJBNAMOAI)
	{
		bool result = false;
		IHOJBNAMOAI = "";
		using (List<JOICMKFCNCL>.Enumerator enumerator = Singleton<ELCLECKEIGP>.Instance.IGMIAMBKENA().GetEnumerator())
		{
			if (enumerator.MoveNext())
			{
				JOICMKFCNCL current = enumerator.Current;
				if (current.DOCPLLNIPDC == JPCGLJLEFIE.TimeLocked)
				{
					string arg = DKPKAKAEJLO.FGFEBGGJAKA((uint)(int)(Singleton<ELCLECKEIGP>.Instance.AOAODCOMLEK + current.CDINNLJGAOJ.AONOBFFFPFK) - DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD());
					IHOJBNAMOAI = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(802510), arg);
				}
				else if (current.DOCPLLNIPDC == JPCGLJLEFIE.PreLocked)
				{
					NJLBAIADAGE dataById = LKPKEOCIFAI.PEBEFNNLGOJ.GetDataById(current.CDINNLJGAOJ.MCFNCFFNAAJ);
					IHOJBNAMOAI = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(802547), dataById?.KFJCBOOLFIP.EFBNCCHMFCE);
				}
				else
				{
					result = true;
				}
			}
		}
		return result;
	}

	private void DNOPAFDONHK(GJAHKKNLDID PAAMEFLHNON)
	{
		if (PAAMEFLHNON.PMKJECNDEND != 0 && PAAMEFLHNON.PMKJECNDEND <= AOBFACAPPDM.Count)
		{
			ANPEJKABBJA value = BNBIEELLEML.MNCMHKPLCMO(MLHEDPBAPIM());
			AOBFACAPPDM.set_Item((int)(PAAMEFLHNON.PMKJECNDEND - 1), value);
		}
		Singleton<JAFOLEPKFME>.Instance.MPBAJBKABOH(PAAMEFLHNON.LLIELCGENCE);
		Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.OnSchemeOverwriteSuccess, PAAMEFLHNON.PMKJECNDEND, null);
	}

	public bool MCPAPMNIEMK(KHLHEMECDPM MONHIAFDPBF)
	{
		foreach (MPCAEBJJGFD item in new LDLDDKKCPLH(MONHIAFDPBF, MONHIAFDPBF.OBMPCABEPHF).HNBNOGKEIIL)
		{
			if (JLKGONPFEDH((uint)item.IMJMMNPMIEH))
			{
				return true;
			}
		}
		return false;
	}

	public void HFCACIJDAFP()
	{
		if (APIGIKOIKOH != null)
		{
			APIGIKOIKOH?.Invoke();
			APIGIKOIKOH = null;
		}
		if (FJLDELEMPCN)
		{
			JKHCGFBKENB.LOBDJJIGDGJ = false;
			Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.ANKIKPLJDEB(1f);
			JKHCGFBKENB.KEJBAKJOBOF();
			AVG3DMainSystem.IMEHFOJFKKB.PLHHPCEHPML(JKHCGFBKENB, JKHCGFBKENB.JAHCDHJCNAE);
		}
		JKHCGFBKENB = null;
		OEFFGLCEBLN = "";
		APIGIKOIKOH = null;
		FJLDELEMPCN = true;
		MEPICKKAJCF.Clear();
	}

	private void IOJLGOJBMBL(PNKCDLICNBN DMLAAAJAFLL)
	{
		if (IADOKFNLELD.ContainsKey(DMLAAAJAFLL.LIIDPALFCAF))
		{
			IADOKFNLELD.set_Item(DMLAAAJAFLL.LIIDPALFCAF, true);
		}
	}

	public static string MMFLCMAPILB(uint IHCHOJFOAAJ)
	{
		return LKPKEOCIFAI.KPOFKNJGCFK.GetDataById(IHCHOJFOAAJ)?.FFDHEHBMLEA?.EFBNCCHMFCE ?? "";
	}

	public void AKIMCBBDINO(uint LCOENBNFJBE)
	{
		KGMCKCGNLHH kGMCKCGNLHH = IBGHFJAMJMF.get_Item(LCOENBNFJBE);
		GNDDAICCFHE();
		if (kGMCKCGNLHH.JBEKNFMMCIM)
		{
			LoggerHelper.Info($"[LobbyPartyMission] [NetCmdLobbyData] TryCompleteMissionNode node: {LCOENBNFJBE} is last node.");
			JNNCDCMLLMG(kGMCKCGNLHH.HLONONMPEDJ);
		}
	}

	public bool GCCLIMMGDDK(KHLHEMECDPM AEMNBFLDPLA)
	{
		if (AEMNBFLDPLA == null)
		{
			return false;
		}
		if (AEMNBFLDPLA.LCHEENAAGGA == 1005)
		{
			if (AEMNBFLDPLA.PMPFKPHJBBP == 0)
			{
				return false;
			}
			DBFCIJNFINL dataById = LKPKEOCIFAI.HBABODDINNL.GetDataById(AEMNBFLDPLA.PMPFKPHJBBP, ignoreEmpty: true);
			if (dataById != null)
			{
				return dataById.GLDNBCBEKBC.Count > 0;
			}
			return false;
		}
		if (AEMNBFLDPLA.LCHEENAAGGA == 1007)
		{
			return false;
		}
		OIJFLKHENML oIJFLKHENML = HOMJKCMHFCE.OMFPOKKFHHO(AEMNBFLDPLA.PMPFKPHJBBP);
		if (oIJFLKHENML.PAPJDGEPNMB == 164)
		{
			PDKJEBJKKFJ dataById2 = LKPKEOCIFAI.LEDIHLCHMHO.GetDataById(oIJFLKHENML.FJOHFBDLKDH[0], ignoreEmpty: true);
			if (dataById2 != null)
			{
				return dataById2.PDMKPKOJOFD.Count > 0;
			}
			return false;
		}
		if (oIJFLKHENML.PAPJDGEPNMB == 161)
		{
			EDFFAMOCNCM dataById3 = LKPKEOCIFAI.EPGDHCEDEEH.GetDataById(oIJFLKHENML.FJOHFBDLKDH[0], ignoreEmpty: true);
			if (dataById3 != null)
			{
				return dataById3.CBNANIEIDMO.Count > 0;
			}
			return false;
		}
		return false;
	}

	public uint BMPJJPBOEPD()
	{
		return 1u;
	}

	public void FADEDDHIDIK()
	{
		LoggerHelper.Info("[LobbyEvent] UpdateLobbyEventInfoAndGenerate");
		if (!(MonoSingleton<LobbyHelper>.IMEHFOJFKKB == null) && MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager != null)
		{
			LoggerHelper.Info("[LobbyEvent] UpdateLobbyEventInfoAndGenerate Start");
			BFFFMELBDIK(LBMFLFFFNIL: false);
			MIBPEAMAHKI.CKLCOEJHIBK();
			LoggerHelper.Info("[LobbyEvent] UpdateLobbyEventInfoAndGenerate END");
		}
	}

	public uint MMKHLOECEBH()
	{
		if (MBBPPKDJBKD == null)
		{
			return 0u;
		}
		return MBBPPKDJBKD.KJLEDNFPDCP;
	}

	public void FCKLEJDFJJO()
	{
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<GDLPEDNHEAK>(AFKDMDMGOAJ.MsgScLobbyGameFinish, DLMEGOFCICC);
	}

	private void LHKGICMEMMO(DNJBEJGCEKM DKMPBDOFJNA)
	{
		OFHIIGJNAPD oFHIIGJNAPD = (OFHIIGJNAPD)DKMPBDOFJNA.NGKDJOAJPGD;
		if (oFHIIGJNAPD == null || oFHIIGJNAPD.AKKIOHAPEMJ != EGAHAJMOIEO.Win)
		{
			return;
		}
		if (AHDPAHGJGJH && !Singleton<BNCAOIBMLMO>.Instance.CPJGDLIENFE)
		{
			if (!FGBMOCJPJBP.Contains(oFHIIGJNAPD.GICFPAGICGE))
			{
				FGBMOCJPJBP.Add(oFHIIGJNAPD.GICFPAGICGE);
			}
		}
		else if (IIFGOEHAMLF && !Singleton<BNCAOIBMLMO>.Instance.CPJGDLIENFE && !HAFPLPKFECL.Contains(oFHIIGJNAPD.GICFPAGICGE))
		{
			HAFPLPKFECL.Add(oFHIIGJNAPD.GICFPAGICGE);
		}
		BKIEFPDBBOL = true;
	}

	public bool BBGNBEDPCNH()
	{
		OMLEPPEFCEI();
		if (NFBEEBMJGGG == null)
		{
			return false;
		}
		uint num = 0u;
		uint num2 = 0u;
		uint num3 = 0u;
		foreach (DLCKIJMFIAL item in NFBEEBMJGGG)
		{
			KGPEDMPELBH dataById = LKPKEOCIFAI.GPPLGHBFOMK.GetDataById(item.OFKAECKPDPN.OLJNLKIMMFB);
			if (dataById == null)
			{
				continue;
			}
			foreach (uint item2 in dataById.NCJEBBJBGDG)
			{
				num2++;
				PNJFNFMIEAA pNJFNFMIEAA = Singleton<JIOGEJPBIEP>.Instance.LEALLLBDBLN(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.ButtGameV2, item2);
				if (pNJFNFMIEAA != PNJFNFMIEAA.NotComplete)
				{
					num3++;
				}
				if (pNJFNFMIEAA == PNJFNFMIEAA.CanReceive)
				{
					num++;
				}
			}
		}
		KGPEDMPELBH dataById2 = LKPKEOCIFAI.GPPLGHBFOMK.GetDataById(JFAKHFNKKGD.NMILBIFJKLP);
		if (dataById2 != null)
		{
			foreach (uint item3 in dataById2.NCJEBBJBGDG)
			{
				num2++;
				PNJFNFMIEAA pNJFNFMIEAA2 = Singleton<JIOGEJPBIEP>.Instance.LEALLLBDBLN(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.ButtGameV2, item3);
				if (pNJFNFMIEAA2 != PNJFNFMIEAA.NotComplete)
				{
					num3++;
				}
				if (pNJFNFMIEAA2 == PNJFNFMIEAA.CanReceive)
				{
					num++;
				}
			}
		}
		bool flag = num != 0;
		return (!HALMBBOFNMJ && num2 == num3) | flag;
	}

	private static HGOCGFLJGEH CDKIGJHJNID(uint FGGOFDJBDKM, uint FJLPDJOIEAI, IDPELMDLEKL OIAPNLFMIFI)
	{
		if (OIAPNLFMIFI == null)
		{
			return null;
		}
		(int gridX, int gridZ, int rotationY, uint wallId) tuple = JDMKLIPEKKE.KDJBPEBBJKF(OIAPNLFMIFI.PLEEDILDINE);
		int item = tuple.gridX;
		int item2 = tuple.gridZ;
		int item3 = tuple.rotationY;
		uint item4 = tuple.wallId;
		uint num = 0u;
		uint aNMNDKFBGLL = 0u;
		uint num2 = 0u;
		uint num3 = 0u;
		uint num4 = 0u;
		uint num5 = 0u;
		switch (OIAPNLFMIFI.LGIKIKHMCCN)
		{
		case IDPELMDLEKL.JJLBKGHEHDI.Furiture:
			if (OIAPNLFMIFI.HFJNDOENKJK != null)
			{
				num = OIAPNLFMIFI.HFJNDOENKJK.IPHJHNCCIPG;
				aNMNDKFBGLL = OIAPNLFMIFI.HFJNDOENKJK.CBNANIEIDMO;
			}
			break;
		case IDPELMDLEKL.JJLBKGHEHDI.Handmade:
			if (OIAPNLFMIFI.ONGIJBPKOLF != null)
			{
				num2 = OIAPNLFMIFI.ONGIJBPKOLF.GCOIMLPPGIH;
			}
			break;
		case IDPELMDLEKL.JJLBKGHEHDI.WhiteHandmade:
			if (OIAPNLFMIFI.ABAMODMLFOF != null)
			{
				num3 = OIAPNLFMIFI.ABAMODMLFOF.ACIBPBNJPFD;
				EHHOIKPPCHM eHHOIKPPCHM = Singleton<OCOKBDONLOK>.Instance.ICKJCAGKHFN(num3);
				if (eHHOIKPPCHM != null)
				{
					num2 = eHHOIKPPCHM.GCOIMLPPGIH;
				}
			}
			break;
		case IDPELMDLEKL.JJLBKGHEHDI.Magnet:
			if (OIAPNLFMIFI.FLCNJMLKNBP != null)
			{
				num4 = OIAPNLFMIFI.FLCNJMLKNBP.BHKLIAFGFBL;
			}
			break;
		case IDPELMDLEKL.JJLBKGHEHDI.MayMagnet:
			if (OIAPNLFMIFI.GAGOFEBALGB != null)
			{
				num5 = OIAPNLFMIFI.GAGOFEBALGB.ACIBPBNJPFD;
				NIEGLFOPNPO nIEGLFOPNPO = Singleton<EFGLCGLPMEC>.Instance.ECNAEJFBLOH(num5);
				if (nIEGLFOPNPO != null)
				{
					num4 = nIEGLFOPNPO.GCOIMLPPGIH;
				}
			}
			break;
		}
		return new HGOCGFLJGEH
		{
			FGGOFDJBDKM = FGGOFDJBDKM,
			FGCKOBMEKBH = FJLPDJOIEAI,
			FCPGFIFHLFO = ((num2 != 0) ? (num2 + 10000000) : ((num4 != 0) ? (num4 + 20000000) : num)),
			DIFPDBHBDAA = num2,
			ALOAMFEFOGN = num3,
			NOBEINPNNLE = num4,
			DMNBBFLEDNA = num5,
			ANMNDKFBGLL = aNMNDKFBGLL,
			CKCAOMJBIKB = new Vector2Int(item, item2),
			IIDLNHFNHMB = OIAPNLFMIFI.AOHJHBNOAIM,
			GPMJNEKMNGG = item3,
			IOFIAEPHKGL = item4,
			MDCJADGDMAD = OIAPNLFMIFI.MFIOLNEKLBA
		};
	}

	private void HCHGOFIGGHM()
	{
		KKJBLDNKJFL.Clear();
		OENIPGMBOKB.Clear();
	}

	public bool BJIIDNFLEBL()
	{
		bool result = false;
		foreach (JOICMKFCNCL item in Singleton<ELCLECKEIGP>.Instance.IGMIAMBKENA())
		{
			if (item.DOCPLLNIPDC != JPCGLJLEFIE.PreLocked && item.DOCPLLNIPDC != JPCGLJLEFIE.TimeLocked && !CBADLHDIKMN(item.CDINNLJGAOJ.JMKKBGLBBEP))
			{
				result = true;
				break;
			}
		}
		return result;
	}

	private void PCJFMLFMKAG()
	{
		HBNKJDMCDAF();
		PNBIJMICIHH();
	}

	public bool NKHPANDHAGB(uint GLMHFKJLMDP)
	{
		foreach (uint item in Singleton<JPNCPBHPNLA>.Instance.IGDDKNFGGNP(GLMHFKJLMDP))
		{
			if (MBLIOLOCMAG.Contains(item))
			{
				return true;
			}
		}
		return false;
	}

	public void CIDEGPHCNLM(FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		LBGIKBPBDHK dKMPBDOFJNA = new LBGIKBPBDHK();
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, JJKNCOLEFOO);
	}

	public void DFMKHJFCFJL(uint IPOPMAMCKGL, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		FLGIGNNLGGK fLGIGNNLGGK = new FLGIGNNLGGK();
		fLGIGNNLGGK.LIIDPALFCAF = IPOPMAMCKGL;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(fLGIGNNLGGK, JJKNCOLEFOO);
	}

	public void NLBKFMGNEHK(uint GLMHFKJLMDP, uint AOFLPHNJFON, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		if (AOFLPHNJFON > 6 || AOFLPHNJFON < 1)
		{
			LoggerHelper.Error($"NetCmdLobbyData CoffeeTalkChoice ERROR gunId:{GLMHFKJLMDP} talkChoice:{AOFLPHNJFON}");
			return;
		}
		NPNCHPNBNGO nPNCHPNBNGO = new NPNCHPNBNGO();
		nPNCHPNBNGO.OMPKIALFHKL = GLMHFKJLMDP;
		nPNCHPNBNGO.BGKNPFPIBKK = AOFLPHNJFON;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(nPNCHPNBNGO, JJKNCOLEFOO);
	}

	public bool FPNOLBJCOFD()
	{
		OAPCJLJDEDA oAPCJLJDEDA = KBIMHCOBFIF();
		if (oAPCJLJDEDA == OAPCJLJDEDA.Mature || (oAPCJLJDEDA == OAPCJLJDEDA.Growing && MDKMJFGKKPK.JCNCAPNCKAC == 0L))
		{
			return true;
		}
		return HCINHGBBOAN().Count > 0;
	}

	public void OHGKFMDBNFF(FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		EPNIHDMCBNL dKMPBDOFJNA = new EPNIHDMCBNL();
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, JJKNCOLEFOO);
	}

	private void KLHBIMPMBNC()
	{
		List<OBBLLJMKINK> list = LKPKEOCIFAI.HCDIEIJNCHP.GetList();
		uint hBALKPIPFJI = 0u;
		foreach (OBBLLJMKINK item in list)
		{
			foreach (uint item2 in item.KCOLPEGLFBH)
			{
				FIIHKPPPKLA dataById = LKPKEOCIFAI.ABDEIBIAMGA.GetDataById(item2, ignoreEmpty: true);
				if (dataById != null)
				{
					long num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
					uint num2 = dataById.JJJJFNFNCAI.First();
					hBALKPIPFJI = num2;
					if (dataById.DPNEGCDHJHI > num && num > dataById.PJGLDKEOBNI)
					{
						HBALKPIPFJI = num2;
					}
				}
			}
		}
		if (HBALKPIPFJI == 0)
		{
			HBALKPIPFJI = hBALKPIPFJI;
		}
	}

	private void HBHBEKIIKLE(AOCNCHBALPK FMLLEMBLDKL, uint PPJOKDJIJAJ)
	{
		OMCLJJJOAIM dataById = LKPKEOCIFAI.FCFGMNMKBNK.GetDataById(PPJOKDJIJAJ);
		if (dataById == null)
		{
			return;
		}
		foreach (uint item in dataById.OMLLHNECHED)
		{
			KGMCKCGNLHH nMHIDLMLBHE = new KGMCKCGNLHH(item);
			FMLLEMBLDKL?.NGNHMPOIACE(nMHIDLMLBHE);
		}
		foreach (KGMCKCGNLHH value in FMLLEMBLDKL.NCMEIHFIDKA.Values)
		{
			foreach (uint item2 in value.ANOIKEDAKMM)
			{
				if (FMLLEMBLDKL.NCMEIHFIDKA.ContainsKey(item2))
				{
					KGMCKCGNLHH kGMCKCGNLHH = FMLLEMBLDKL.NCMEIHFIDKA.get_Item(item2);
					if (!kGMCKCGNLHH.JMHKANMJGPN.Contains(value.OMLLHNECHED))
					{
						kGMCKCGNLHH.JMHKANMJGPN.Add(value.OMLLHNECHED);
					}
				}
			}
		}
	}

	private void LNIBIKCBNAL(JEBBGGNHCHA HPGIOLDJHMG)
	{
		LKPKEOCIFAI.EBBBJOHEIII.ForcePreLoadAll();
		LKPKEOCIFAI.LPIFMKDHAAG.ForcePreLoadAll();
		LKPKEOCIFAI.MDFGFLKABEF.ForcePreLoadAll();
		LKPKEOCIFAI.BKAOPPINNMM.ForcePreLoadAll();
		LKPKEOCIFAI.FCFGMNMKBNK.ForcePreLoadAll();
		PKCBINGLDLA.Clear();
		foreach (PGHHLLCJJJH item in LKPKEOCIFAI.EBBBJOHEIII.GetList())
		{
			INFPEFNEJMB iNFPEFNEJMB = new INFPEFNEJMB(item.BJHIGAPDGBP);
			PKCBINGLDLA.set_Item(item.BJHIGAPDGBP, iNFPEFNEJMB);
			KAOFFHKDPPJ(iNFPEFNEJMB, iNFPEFNEJMB.KFONHAGKEMM);
			if (HPGIOLDJHMG.JFPOJBGBCDM.TryGetValue(item.BJHIGAPDGBP, out var value))
			{
				iNFPEFNEJMB.BBJIHDFJIDN(value);
			}
		}
		NAPBOFGAOKN();
		PHPEANBGOBM();
		BLKBCBEFNOD = 0u;
		JNBKDLIKDOP.Clear();
		EKPEMAIIKLJ = 0u;
		NODLLGGDHOP.Clear();
		JCOMFDOMCBJ = null;
		if (HPGIOLDJHMG.JKPNMLBFEJG != 0 && PKCBINGLDLA.ContainsKey(HPGIOLDJHMG.JKPNMLBFEJG))
		{
			JCOMFDOMCBJ = PKCBINGLDLA.get_Item(HPGIOLDJHMG.JKPNMLBFEJG);
			LDODNLOMBNL = JCOMFDOMCBJ.PIONPJLJMGI;
			if (HPGIOLDJHMG.JFPOJBGBCDM[HPGIOLDJHMG.JKPNMLBFEJG].JLJPHCCJFEG != null)
			{
				BLKBCBEFNOD = HPGIOLDJHMG.JFPOJBGBCDM[HPGIOLDJHMG.JKPNMLBFEJG].JLJPHCCJFEG.HLONONMPEDJ;
				if (HPGIOLDJHMG.JFPOJBGBCDM[HPGIOLDJHMG.JKPNMLBFEJG].JLJPHCCJFEG.HADINCFPJCC != null)
				{
					foreach (NDOLFDMGNHD item2 in HPGIOLDJHMG.JFPOJBGBCDM[HPGIOLDJHMG.JKPNMLBFEJG].JLJPHCCJFEG.HADINCFPJCC)
					{
						IPBKBCBBFKC dataById = LKPKEOCIFAI.BKAOPPINNMM.GetDataById(item2.BJHIGAPDGBP);
						JNBKDLIKDOP.Add(dataById);
					}
				}
				else
				{
					List<uint> list = new List<uint>();
					foreach (KeyValuePair<uint, NDOLFDMGNHD> item3 in HPGIOLDJHMG.JFPOJBGBCDM[HPGIOLDJHMG.JKPNMLBFEJG].JLJPHCCJFEG.CONMKNPOAPA)
					{
						list.Add(item3.Key);
					}
					JNBKDLIKDOP = GIAHOINLKBA(BLKBCBEFNOD, list);
				}
			}
		}
		else if (HPGIOLDJHMG.DGDCMHNACAL != null)
		{
			NDLKHFMOPBG = HPGIOLDJHMG.DGDCMHNACAL;
			EOIBEGHEMAO = true;
			DHBPGOFNMLF(HPGIOLDJHMG.DGDCMHNACAL.BJHIGAPDGBP, HPGIOLDJHMG.DGDCMHNACAL.HLONONMPEDJ, HPGIOLDJHMG.DGDCMHNACAL.MCLEDFNPEPE);
			EKPEMAIIKLJ = HPGIOLDJHMG.DGDCMHNACAL.HLONONMPEDJ;
			foreach (uint item4 in HPGIOLDJHMG.DGDCMHNACAL.IAGEEGPEBIN)
			{
				IPBKBCBBFKC dataById2 = LKPKEOCIFAI.BKAOPPINNMM.GetDataById(item4);
				NODLLGGDHOP.Add(dataById2);
			}
		}
		this.HPGIOLDJHMG = HPGIOLDJHMG;
	}

	private void NDADELHJKMG()
	{
		if (!HFKBOJPMFMI())
		{
			KAALFCONENL.BCKMFGPALON();
		}
		KAALFCONENL.TriggerableRandomEvents = KGFOEOFNEGJ();
		foreach (RandomLobbyEvent triggerableRandomEvent in KAALFCONENL.TriggerableRandomEvents)
		{
			if (FDNBBBOOPGP(triggerableRandomEvent).FirstOrDefault() == null)
			{
				BaseLobbyEvent baseLobbyEvent = MEKMIDAEIJC(triggerableRandomEvent).FirstOrDefault();
				BaseLobbyEvent baseLobbyEvent2 = GJBNNJMMNDI(triggerableRandomEvent.EventGuns).FirstOrDefault();
				if (baseLobbyEvent == null && baseLobbyEvent2 == null && GKLEIDLCGOD(triggerableRandomEvent))
				{
					break;
				}
			}
		}
	}

	private void GFDKDBMJJDO()
	{
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<MLPIOPJBPEI>(AFKDMDMGOAJ.MsgScLobbyDarkShowcase, CHEOGOALOAG);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<ONGCGADDBOI>(AFKDMDMGOAJ.MsgScLobbyDarkShowcaseChangeSeason, MCECNABOFLI);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<ABHJJNAPMNO>(AFKDMDMGOAJ.MsgScLobbyDarkShowcaseChangeSeasonWall, PKKPJDHFCKC);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<JOJFOHHPCOK>(AFKDMDMGOAJ.MsgScLobbyDarkShowcaseLootUnlock, BLNDOOBAHNK);
	}

	public List<BDPBNDNFJPO> MJIMHLBBDLK(bool KJFPKNIAEDE = false)
	{
		MNOJFGEPFEH.Clear();
		foreach (KeyValuePair<uint, BDPBNDNFJPO> item in COGPIMLPFAB)
		{
			BDPBNDNFJPO value = item.Value;
			if (KJFPKNIAEDE || value.IGEOKNILOCF)
			{
				MNOJFGEPFEH.Add(value);
			}
		}
		MNOJFGEPFEH = ((IEnumerable<BDPBNDNFJPO>)MNOJFGEPFEH).OrderByDescending((Func<BDPBNDNFJPO, bool>)((BDPBNDNFJPO x) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xF5*/;
		})).ThenBy((BDPBNDNFJPO x) => x.AMOAPPGEFKK).ThenBy((BDPBNDNFJPO x) => x.OENBIMHBMAG)
			.ThenBy((BDPBNDNFJPO x) => x.BJHIGAPDGBP)
			.ToList();
		return MNOJFGEPFEH;
	}

	public IELHAICHKBE NCLCOOHOLJN(uint EBIKBKEKOHI)
	{
		if (MIBPEAMAHKI == null)
		{
			return IELHAICHKBE.Disable;
		}
		if (MIBPEAMAHKI.EventId2Event.Count == 0)
		{
			return IELHAICHKBE.Disable;
		}
		if (MIBPEAMAHKI.EventId2Event.TryGetValue(EBIKBKEKOHI, out var value))
		{
			return value.Status;
		}
		if (MEIHICOKLHD.IndexOf(EBIKBKEKOHI) > -1)
		{
			return IELHAICHKBE.Completed;
		}
		return IELHAICHKBE.Disable;
	}

	public Dictionary<uint, HGOCGFLJGEH> KLGAMOKFHJJ(uint FGGOFDJBDKM)
	{
		MJHMAAIMLDN.TryGetValue(FGGOFDJBDKM, out var value);
		return value;
	}

	private void LEDOBPBGGKP()
	{
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<ICBOHNNNDAG>(AFKDMDMGOAJ.MsgScLobbyGetCafeInfo, EJEHCHKMNOE);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<JFKNJGBKNNF>(AFKDMDMGOAJ.MsgScLobbyCafeUpgrade, MODHFIIDDFC);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<CNNKBEGLDLG>(AFKDMDMGOAJ.MsgScLobbyCafeCoffeeUpgrade, KMOEAMICLNL);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<JMIECDLGBGF>(AFKDMDMGOAJ.MsgScLobbyCafeUnlockSpCoffee, DFJDGLKFMMJ);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<IANAEJIGIOH>(AFKDMDMGOAJ.MsgScLobbyCafeMakeCoffee, DLGOEKDBGPF);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<HJJKEGOBLMK>(AFKDMDMGOAJ.MsgScLobbyCoffeetalkChoice, JMBOHMBKJAN);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<OKHLHPLGODF>(AFKDMDMGOAJ.MsgScLobbyCafeFavourite, OAKPFJKOLFM);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<JNOMHMBKJOK>(AFKDMDMGOAJ.MsgScLobbyCoffeeBuffRefresh, AEINDLIAPBD);
	}

	public void PFJPGOONCCG(uint EBIKBKEKOHI)
	{
		if (!IAPOELPMFMD.ContainsKey(EBIKBKEKOHI))
		{
			BHPFLPEJMIC bHPFLPEJMIC = new BHPFLPEJMIC();
			bHPFLPEJMIC.EGMMPPMFOHG = EBIKBKEKOHI;
			Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(bHPFLPEJMIC);
		}
	}

	public void LJKJHMLFDLI(uint FGGOFDJBDKM, bool CCIOFBBPPBH)
	{
		AMPPDFDJADB = FGGOFDJBDKM;
		Singleton<AccountNetCmdHandler>.Instance.CFOFOOGPNDD();
		if (CCIOFBBPPBH)
		{
			Singleton<EBENCENPCAO>.Instance.LMCBIKNFMDJ(EBENCENPCAO.FCENLOONMBP, (int ret) =>
			{
				if (ret == -1000001)
				{
					Singleton<EBENCENPCAO>.Instance.JMJBOPOFNGL(EBENCENPCAO.FCENLOONMBP);
					Singleton<EBENCENPCAO>.Instance.ODGHLAEHJIJ(EBENCENPCAO.FCENLOONMBP);
					PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(113008));
				}
			});
		}
		else
		{
			PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(113008));
		}
	}

	public void LFJLGILPLPD(FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		BPNOMBBCMFH dKMPBDOFJNA = new BPNOMBBCMFH();
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, JJKNCOLEFOO);
	}

	public bool NALBDJKHNPN()
	{
		DateTime dateTime = DKPKAKAEJLO.ODOGCFLNIEM(DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD());
		return GameSettingConfig.GetBool($"ButtGame_{Singleton<AccountNetCmdHandler>.Instance.GetUID()}_{HADLJHNHFNC}_{dateTime.Month}_{dateTime.Day}");
	}

	private void POKNIPFIBHG(JJLIDMJFINN BPNAMLNEDMJ)
	{
		foreach (KeyValuePair<uint, LIHEMPMDILF> item in BPNAMLNEDMJ.LAODELBGGDM.GFAOHGIGEOA)
		{
			if (item.Value.OAAIOELMGDF.Count <= 0)
			{
				continue;
			}
			ELPFIPIPNNC.Add(item.Key, new HashSet<uint>());
			foreach (KeyValuePair<uint, GEBLENMLOMJ> item2 in item.Value.OAAIOELMGDF)
			{
				ELPFIPIPNNC.get_Item(item.Key).Add(item2.Key);
			}
		}
	}

	private JPHJIMGGMGB KOBMOFCIPGB(string DIPAJEKPJDK)
	{
		string[] array = DIPAJEKPJDK.Split(',');
		List<int> list = new List<int>();
		int num = 0;
		string[] array2 = array;
		for (int i = 0; i < array2.Length; i++)
		{
			int.TryParse(array2[i], out var result);
			num += result;
			list.Add(num);
		}
		int num2 = list.Last();
		int num3 = UnityEngine.Random.Range(1, num2 + 1);
		for (int j = 0; j < list.Count; j++)
		{
			int num4 = list.get_Item(j);
			if (num3 < num4)
			{
				return (JPHJIMGGMGB)j;
			}
		}
		return JPHJIMGGMGB.Normal;
	}

	private void NGKGONKALGI()
	{
		LoggerHelper.Info("[LobbyPartyMission] [Node] CompleteAllReviewingOptionalNode");
		bool flag = true;
		foreach (KGMCKCGNLHH item in DNMKIFPEHNP.ToList())
		{
			if (item.HGIDIBJHFPF == 0 && !item.ANCLLGMIGPE())
			{
				flag = false;
			}
		}
		if (!flag)
		{
			return;
		}
		foreach (KGMCKCGNLHH item2 in DNMKIFPEHNP.ToList())
		{
			if (item2.HGIDIBJHFPF == 1 && !item2.ANCLLGMIGPE())
			{
				item2.GGMPJJACEKC(JBALBELFHBF: true);
				GLACPPFOGAM.Add(item2.OMLLHNECHED);
				AADILEOKBAK aADILEOKBAK = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.PartyItemsManager.OMOJADDIPLE(item2.OMLLHNECHED);
				if (aADILEOKBAK != null)
				{
					MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FurnitureMgr.LLAFGECPEEC(aADILEOKBAK.BBGNPLHACDB);
					MonoSingleton<LobbyHelper>.IMEHFOJFKKB.PartyItemsManager.AMMFEFKLEGD(aADILEOKBAK);
				}
			}
		}
	}

	public JNGBJHABHNP KCPMBMNDJLK(uint FGGOFDJBDKM, uint JFDBEBMJNEE)
	{
		if (PILJOAKKLPL(FGGOFDJBDKM).TryGetValue(JFDBEBMJNEE, out var value))
		{
			return value;
		}
		return null;
	}

	private void CBKOLEEKHJB()
	{
	}

	private void LMHJCOCCPJD(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (DKMPBDOFJNA.NGKDJOAJPGD != null)
		{
			uint bADOOEGGGPL = (uint)DKMPBDOFJNA.NGKDJOAJPGD;
			if (AHDPAHGJGJH && !Singleton<BNCAOIBMLMO>.Instance.CPJGDLIENFE)
			{
				Singleton<ELCLECKEIGP>.Instance.BOICKMKGLEA(bADOOEGGGPL);
				PNMGBEFBAED();
			}
			else if (IIFGOEHAMLF && !Singleton<BNCAOIBMLMO>.Instance.CPJGDLIENFE)
			{
				Singleton<ELCLECKEIGP>.Instance.BOICKMKGLEA(bADOOEGGGPL);
				JFGOMGAOJAH();
			}
		}
	}

	public void NCDNLDKIKLG(uint LCOENBNFJBE)
	{
		KGMCKCGNLHH kGMCKCGNLHH = EKENMLGLFNJ.get_Item(LCOENBNFJBE);
		IBPILFIILPL();
		if (kGMCKCGNLHH.JBEKNFMMCIM)
		{
			LoggerHelper.Info($"[LobbyPartyMission] [NetCmdLobbyData] TryCompleteMissionNode node: {LCOENBNFJBE} is last node.");
			EEGNDNEDFHL(kGMCKCGNLHH.HLONONMPEDJ);
		}
	}

	private void NPHCMBMDPAM()
	{
		CLGMFLPNPBC.Clear();
		IOHELFPGPFO.Clear();
		HHHHMHEAAHG = null;
		BGDCLPMGGLC.Clear();
		HHMJCBCMMBI = 0u;
		ICLOMKJALBP = 0u;
	}

	private void CCMJIPNOANK(FFJLLBHONEG BPNAMLNEDMJ)
	{
		HAPNEGDGFPH();
		COGPIMLPFAB.Clear();
		foreach (GPLIILIHENO item in PBINNNDAOBG())
		{
			BDPBNDNFJPO value = CGBHIKJAMCE(item);
			COGPIMLPFAB.set_Item(item.HFECNFHCGGM, value);
		}
		MapField<uint, FKJEKFHMLGG.EIHFLLLNMKD.AGABLDBJKCB> mapField = BPNAMLNEDMJ.GNFCOGGNDKE.CIEGMJLDADI;
		BHBAFEOGIAF = BPNAMLNEDMJ.GNFCOGGNDKE.BMHBKICIBPC;
		foreach (KeyValuePair<uint, FKJEKFHMLGG.EIHFLLLNMKD.AGABLDBJKCB> item2 in mapField)
		{
			NIOKOLMKADE.set_Item(item2.Key, item2.Value.FAJNOBILAIG);
			foreach (KeyValuePair<uint, AGGFACEECLB> item3 in item2.Value.PGEFKNOHHMM)
			{
				uint key = item3.Key;
				if (!COGPIMLPFAB.TryGetValue(key, out var value2))
				{
					GPLIILIHENO dataById = LKPKEOCIFAI.JLIIKACHLGF.GetDataById(key);
					value2 = CGBHIKJAMCE(dataById);
					COGPIMLPFAB.set_Item(key, value2);
				}
				value2.AMOAPPGEFKK = item3.Value.CIJDKNMHBAE;
				value2.AKDLELACIFF = item3.Value.CAIJOAOFJOK;
				value2.IGEOKNILOCF = true;
			}
		}
		GNIBIGABLIJ.Clear();
		foreach (FBABFDCANHJ item4 in BPNAMLNEDMJ.GNFCOGGNDKE.CKIOEKAGNNF)
		{
			GNIBIGABLIJ.Add(new CKIOEKAGNNF(item4.HFECNFHCGGM, item4.JEMCDOEBHOF, item4.IILPPJKCLIO));
		}
	}

	private CoreLobbyEvent BGMNEOOOMNM()
	{
		foreach (CoreLobbyEvent item in from e in MACIOGNMHOF<CoreLobbyEvent>()
			where e.PCBFAMEPKDG()
			orderby e.EventWeight descending, e.EventId
			select e)
		{
			if (item.JPGGJIDOMLD())
			{
				return item;
			}
		}
		return null;
	}

	public static uint LDCIGPIBDKF(uint CHPFFEPOFPN)
	{
		return LKPKEOCIFAI.GIEJBFOJPGA.GetDataById(CHPFFEPOFPN)?.ONFNKGIOIAH ?? 0;
	}

	public Dictionary<AIGIFIDLNLN, List<uint>> PKLEKLBFOID()
	{
		return JBNLHDFBLBP;
	}

	public List<JNJGMKLLICE> OKNMPCLFLJC(uint IHCHOJFOAAJ)
	{
		List<JNJGMKLLICE> list = new List<JNJGMKLLICE>();
		foreach (KeyValuePair<uint, List<JNJGMKLLICE>> item in JMMPKEOIJGL)
		{
			foreach (JNJGMKLLICE item2 in item.Value)
			{
				if (item2.HFECNFHCGGM == IHCHOJFOAAJ)
				{
					list.Add(item2);
				}
			}
		}
		return list;
	}

	private void JPKGHJGMMEI(CAHBIAIOPDM BPNAMLNEDMJ)
	{
		MGGJEEADLFK.get_Item((int)BPNAMLNEDMJ.DLEKOMJHMGP).LLNFGHDDKGK(JIKOOEGGIMF(BPNAMLNEDMJ.ELBMMBGAEAN.ICGDDBANGMJ));
		MGGJEEADLFK.get_Item((int)BPNAMLNEDMJ.DLEKOMJHMGP).MHCBHMHCEJC(BPNAMLNEDMJ.ELBMMBGAEAN.MOLMKCBPIAH);
	}

	public void AJPOBLLAJHO(LMHDAELCOLA AMAFJHBKGGC, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		EFNPIPGDAPO eFNPIPGDAPO = new EFNPIPGDAPO();
		eFNPIPGDAPO.NFFKJPBFJEF = AMAFJHBKGGC.NFFKJPBFJEF;
		eFNPIPGDAPO.PMJDMEGEPDK = !AMAFJHBKGGC.PMJDMEGEPDK;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(eFNPIPGDAPO, JJKNCOLEFOO);
	}

	private void ODDNAGJMKEH(ODNLHDHKMPO BPNAMLNEDMJ)
	{
		if (COGPIMLPFAB.TryGetValue(BPNAMLNEDMJ.HFECNFHCGGM, out var value))
		{
			value.AMOAPPGEFKK = BPNAMLNEDMJ.CIJDKNMHBAE;
		}
	}

	private void HHCIADLPDPD(uint LCOENBNFJBE)
	{
		LoggerHelper.Info($"[LobbyPartyMission] [NetCmdLobbyData] TryCompleteMissionNode node: {LCOENBNFJBE}.");
		KGMCKCGNLHH kGMCKCGNLHH = EKENMLGLFNJ.get_Item(LCOENBNFJBE);
		if (kGMCKCGNLHH.ANCLLGMIGPE())
		{
			LoggerHelper.Info($"[LobbyPartyMission] [NetCmdLobbyData] TryCompleteMissionNode node: {LCOENBNFJBE} already completed");
		}
		else if (kGMCKCGNLHH.OEIILKPCOBO())
		{
			LoggerHelper.Info($"[LobbyPartyMission] [NetCmdLobbyData] TryCompleteMissionNode Success node: {LCOENBNFJBE}.");
			kGMCKCGNLHH.GGMPJJACEKC();
			if (kGMCKCGNLHH.HGIDIBJHFPF == 1)
			{
				JJHLDJAOBEJ.Add(kGMCKCGNLHH.OMLLHNECHED);
				return;
			}
			JJHLDJAOBEJ.Add(kGMCKCGNLHH.OMLLHNECHED);
			OINBMJIMCCK();
			bool flag = true;
			foreach (KGMCKCGNLHH item in GGDBNCELPPI)
			{
				if (item.PFHPKCEANMK == KGMCKCGNLHH.LJHICHKABBF.InProgress)
				{
					flag = false;
					break;
				}
			}
			if (flag)
			{
				GGDBNCELPPI.Clear();
			}
			if (!kGMCKCGNLHH.FKOJLNCAIDB())
			{
				IBPILFIILPL();
				if (kGMCKCGNLHH.JBEKNFMMCIM)
				{
					LoggerHelper.Info($"[LobbyPartyMission] [NetCmdLobbyData] TryCompleteMissionNode node: {LCOENBNFJBE} is last node.");
					EEGNDNEDFHL(kGMCKCGNLHH.HLONONMPEDJ);
				}
			}
		}
		else
		{
			LoggerHelper.Info($"[LobbyPartyMission] [NetCmdLobbyData] TryCompleteMissionNode Failed node: {LCOENBNFJBE}.");
		}
	}

	public void DLMEGOFCICC(GDLPEDNHEAK IDHNLKIIHLM)
	{
		if (IDHNLKIIHLM.NLCEOGLCJCH == DAECCEJLGBO.FinessGame)
		{
			IBDAJIDLBJK(IDHNLKIIHLM.DCFBJEFBAKH);
			Singleton<MessageSystemEx>.Instance.SendMessage(43052u);
		}
	}

	public void IOEGGHABODE()
	{
		KJGKBFAIOOH = false;
	}

	public JPHJIMGGMGB IPPGMCOIAFJ(uint GLMHFKJLMDP, uint BDNIKEFBNLG)
	{
		OEDINEKNEDO oEDINEKNEDO = Singleton<ELCLECKEIGP>.Instance.FMIDLLOIGAK(GLMHFKJLMDP);
		if (oEDINEKNEDO != null)
		{
			return KOBMOFCIPGB(oEDINEKNEDO.ICECAHIFMNP);
		}
		return JPHJIMGGMGB.Normal;
	}

	public void PEFNDLPGGIP(uint MOGOHJJCBPB, bool PLDNADKNAIA, uint MKLGCENPBKL, uint GLMHFKJLMDP, RepeatedField<KHEPAIEFEOO.OMKJBGCNHIK.KEPEFPCOOCM> NODIEAEBPOF, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		if (EBLCDFNCHOG())
		{
			ODGNFHIPOIE oDGNFHIPOIE = new ODGNFHIPOIE();
			oDGNFHIPOIE.NLCEOGLCJCH = DAECCEJLGBO.LobbyGamTypeButtGame;
			oDGNFHIPOIE.HAGPFOPJKKJ = new CDDAFNMPFNI();
			oDGNFHIPOIE.HAGPFOPJKKJ.JPHPEOHJEFE = new EGLBGLEHHDF
			{
				NLCEOGLCJCH = HAIFNCGEELM.Witness,
				CNOHJEEMEFI = HADLJHNHFNC,
				GICFPAGICGE = MOGOHJJCBPB
			};
			oDGNFHIPOIE.HAGPFOPJKKJ.KMJFHKHIHJC = (PLDNADKNAIA ? PLPKFGMHBGG.LobbyGameWin : PLPKFGMHBGG.LobbyGameLose);
			oDGNFHIPOIE.HAGPFOPJKKJ.FHGFCABIMMN = MKLGCENPBKL;
			oDGNFHIPOIE.HAGPFOPJKKJ.JOFALBJKEDA = new KHEPAIEFEOO
			{
				OMPKIALFHKL = GLMHFKJLMDP
			};
			oDGNFHIPOIE.HAGPFOPJKKJ.JOFALBJKEDA.MBPJEKAFCGK.AddRange(NODIEAEBPOF);
			Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(oDGNFHIPOIE, JJKNCOLEFOO);
		}
	}

	public void OKKBGNFIDFH(uint JACONMNICNN)
	{
		PGCDLFJOLEL.HOFNHGOGACB(CPFOGGOGHBA(JACONMNICNN), true);
		Singleton<EDKIFPKEJCF>.Instance.NIHOFCBKNGI(HNEEFCIPKKO(JACONMNICNN));
	}

	public void GAGAHAINCIG(uint KANBFHACCCK)
	{
		JBHGLGIADJD jBHGLGIADJD = new JBHGLGIADJD();
		jBHGLGIADJD._003C_003E4__this = this;
		jBHGLGIADJD.avgId = KANBFHACCCK;
		if (LDFKILFNGJN(jBHGLGIADJD.avgId))
		{
			return;
		}
		if (OKGGAIJMDKK != 0)
		{
			FAHNNHIELLL CS_0024_003C_003E8__locals7 = new FAHNNHIELLL();
			CS_0024_003C_003E8__locals7.CS_0024_003C_003E8__locals1 = jBHGLGIADJD;
			CS_0024_003C_003E8__locals7.configId = OKGGAIJMDKK;
			MOBKBAOEOLH(DAECCEJLGBO.FinessGame, CS_0024_003C_003E8__locals7.configId, CS_0024_003C_003E8__locals7.CS_0024_003C_003E8__locals1.avgId, (int rtCode) =>
			{
				if (rtCode.PDGJBGCPCDD())
				{
					CS_0024_003C_003E8__locals7.CS_0024_003C_003E8__locals1._003C_003E4__this.KFEGGCDOFAP(CS_0024_003C_003E8__locals7.configId).HJKKMFCJNHG.Add(CS_0024_003C_003E8__locals7.CS_0024_003C_003E8__locals1.avgId);
				}
			});
		}
		else
		{
			LoggerHelper.Error($"[GymGame] 上报AVG已读失败: GymGameConfigId[{OKGGAIJMDKK}]");
		}
	}

	public void BFFFMELBDIK(bool LBMFLFFFNIL)
	{
		if (!Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.LobbyEvent))
		{
			LoggerHelper.Info("NetCmdLobbyData InternalGenerateEvents CheckEventSystem Is Locked");
			return;
		}
		if (!ICFFHLCGGLG())
		{
			LoggerHelper.Info("NetCmdLobbyData InternalGenerateEvents CheckEventSystemIsUnlock Is False");
			return;
		}
		if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.EventManager.HCGAAHFKMGH)
		{
			LoggerHelper.Info("NetCmdLobbyData InternalGenerateEvents PartyLocked Is Locked");
			return;
		}
		this.LBMFLFFFNIL = LBMFLFFFNIL;
		JMAHNFMFPPA();
		if (!OOKIHGCDHAL())
		{
			HGEPGGOFGHH();
			EEPNAGMFFNF();
			NDADELHJKMG();
		}
		Singleton<ELCLECKEIGP>.Instance.DGKMDNPMBJN();
		Singleton<ELCLECKEIGP>.Instance.HHEDEJAOGNI();
	}

	private bool PKMGEJJBLHM()
	{
		return MACIOGNMHOF<CoreLobbyEvent>().Any((CoreLobbyEvent e) => e.PKDGPAJBEAC());
	}

	public bool CBADLHDIKMN(uint MOGOHJJCBPB)
	{
		return GameSettingConfig.GetBool($"ButtGame_Witness_{Singleton<AccountNetCmdHandler>.Instance.GetUID()}_{HADLJHNHFNC}_{MOGOHJJCBPB}");
	}

	public void GKIJDJAFKCK(uint NAMCNIHPEPF)
	{
		GGGAPHONBGD.Add(NAMCNIHPEPF);
	}

	public uint AFBFJPFMDIP(uint LCHBIFICKIB, int NDMNMGOMDAJ)
	{
		if (NDMNMGOMDAJ == 0)
		{
			return LCHBIFICKIB;
		}
		DBFCIJNFINL dataById = LKPKEOCIFAI.HBABODDINNL.GetDataById(LCHBIFICKIB);
		List<CICEIHNEBKK> list = new List<CICEIHNEBKK>();
		foreach (uint item in dataById.GLDNBCBEKBC)
		{
			CICEIHNEBKK dataById2 = LKPKEOCIFAI.KPOFKNJGCFK.GetDataById(item);
			list.Add(dataById2);
		}
		list = list.OrderBy((CICEIHNEBKK data) => data.EDCONHJIDOF).ToList();
		return list.get_Item(NDMNMGOMDAJ - 1).EJAINCBCOHJ;
	}

	public bool JMPNNDHBLIK(uint LCHBIFICKIB)
	{
		return GameSettingConfig.GetInt(Singleton<AccountNetCmdHandler>.Instance.GetUID() + NEHNHAKBBHB.HJFBDKCEMMJ + LCHBIFICKIB) == 0;
	}

	public bool ANHALOINFEN(uint LCHBIFICKIB)
	{
		CICEIHNEBKK dataById = LKPKEOCIFAI.KPOFKNJGCFK.GetDataById(LCHBIFICKIB);
		LDLDDKKCPLH lDLDDKKCPLH;
		if (!DEHAMMLHEHA(LCHBIFICKIB))
		{
			lDLDDKKCPLH = Singleton<OILGONAIODM>.Instance.KBAOOIEIGHE(dataById?.BBHADLCJJBB ?? 0);
			if (lDLDDKKCPLH != null)
			{
				return !lDLDDKKCPLH.KGDOJPLMHGN();
			}
			return false;
		}
		uint num = dataById?.APLNPAKBEMJ ?? 0;
		CICEIHNEBKK dataById2 = LKPKEOCIFAI.KPOFKNJGCFK.GetDataById(num);
		if (dataById2 == null)
		{
			return false;
		}
		lDLDDKKCPLH = Singleton<OILGONAIODM>.Instance.KBAOOIEIGHE(dataById2.BBHADLCJJBB);
		if (lDLDDKKCPLH != null && !lDLDDKKCPLH.KGDOJPLMHGN())
		{
			foreach (uint item in dataById2.EJPAFNHIGIC)
			{
				LDLDDKKCPLH lDLDDKKCPLH2 = Singleton<OILGONAIODM>.Instance.KBAOOIEIGHE(item);
				if (lDLDDKKCPLH2 != null && lDLDDKKCPLH2.KGDOJPLMHGN())
				{
					return false;
				}
			}
		}
		return true;
	}

	public List<JOICMKFCNCL> IGMIAMBKENA()
	{
		if (GGCMGGJNMDD == null)
		{
			GGCMGGJNMDD = new List<JOICMKFCNCL>();
		}
		else
		{
			GGCMGGJNMDD.Clear();
		}
		if (JFAKHFNKKGD == null)
		{
			return GGCMGGJNMDD;
		}
		IBAGJKDFMID dataById = LKPKEOCIFAI.GGHHOHHABPB.GetDataById(JFAKHFNKKGD.FCOAFLGGEJH);
		if (dataById != null)
		{
			foreach (uint item in dataById.FOCADKENHOP)
			{
				JOICMKFCNCL jOICMKFCNCL = new JOICMKFCNCL();
				jOICMKFCNCL.CDINNLJGAOJ = LKPKEOCIFAI.AMEIKKCNDGI.GetDataById(item);
				jOICMKFCNCL.DOCPLLNIPDC = FOLBNLDIJDG(item);
				GGCMGGJNMDD.Add(jOICMKFCNCL);
			}
		}
		return GGCMGGJNMDD;
	}

	public void PEIPFPHIBEJ()
	{
		GameSettingConfig.SetInt($"{Singleton<AccountNetCmdHandler>.Instance.GetUID()}_lob_rand_eve_id", 0);
		GameSettingConfig.SetInt($"{Singleton<AccountNetCmdHandler>.Instance.GetUID()}_lob_rand_eve_ts", 0);
	}

	public bool LEGMKGBFFJE(KHLHEMECDPM AEMNBFLDPLA)
	{
		return BJODGOLHPCN(AEMNBFLDPLA).Count > 0;
	}

	public List<uint> BJODGOLHPCN(KHLHEMECDPM AEMNBFLDPLA)
	{
		List<uint> result = new List<uint>();
		if (AEMNBFLDPLA == null)
		{
			return result;
		}
		if (AEMNBFLDPLA.PMPFKPHJBBP == 0)
		{
			return result;
		}
		if (AEMNBFLDPLA.LCHEENAAGGA == 1005)
		{
			DBFCIJNFINL dataById = LKPKEOCIFAI.HBABODDINNL.GetDataById(AEMNBFLDPLA.PMPFKPHJBBP, ignoreEmpty: true);
			if (dataById != null)
			{
				result = new List<uint>(dataById.GLDNBCBEKBC);
				result = result.OrderBy((uint x) => LKPKEOCIFAI.KPOFKNJGCFK.GetDataById(x).EDCONHJIDOF).ToList();
			}
		}
		else
		{
			OIJFLKHENML oIJFLKHENML = HOMJKCMHFCE.OMFPOKKFHHO(AEMNBFLDPLA.PMPFKPHJBBP);
			if (oIJFLKHENML.PAPJDGEPNMB == 164)
			{
				PDKJEBJKKFJ dataById2 = LKPKEOCIFAI.LEDIHLCHMHO.GetDataById(oIJFLKHENML.FJOHFBDLKDH[0], ignoreEmpty: true);
				if (dataById2 != null)
				{
					result = new List<uint>(dataById2.PDMKPKOJOFD);
					result = result.OrderBy((uint x) => LKPKEOCIFAI.IGOLFCOGOJG.GetDataById(x).EDCONHJIDOF).ToList();
				}
			}
			else if (oIJFLKHENML.PAPJDGEPNMB == 161)
			{
				EDFFAMOCNCM dataById3 = LKPKEOCIFAI.EPGDHCEDEEH.GetDataById(oIJFLKHENML.FJOHFBDLKDH[0], ignoreEmpty: true);
				if (dataById3 != null)
				{
					result = new List<uint>(dataById3.CBNANIEIDMO);
					result = result.OrderBy((uint x) => LKPKEOCIFAI.HENHKMNDKJH.GetDataById(x).EDCONHJIDOF).ToList();
				}
			}
		}
		return result;
	}

	private void OFPIHKDNFPH(AOCNCHBALPK PADGDNLDBBF)
	{
		LoggerHelper.Info($"[LobbyPartyMission] [NetCmdLobbyData] StartMissionSection section: {PADGDNLDBBF.HLONONMPEDJ}.");
		if (PADGDNLDBBF.EJEFHADAPBL() && PADGDNLDBBF.NIDOEACANED(KGNOAIGGEHO))
		{
			LoggerHelper.Info($"[LobbyPartyMission] [NetCmdLobbyData] StartMissionSection Success section: {PADGDNLDBBF.HLONONMPEDJ}.");
			PADGDNLDBBF.LFFPMHHJEAF();
			GOIMCNGCGPJ = PADGDNLDBBF;
		}
		else
		{
			LoggerHelper.Info($"[LobbyPartyMission] [NetCmdLobbyData] StartMissionSection Failed section: {PADGDNLDBBF.HLONONMPEDJ}.");
		}
	}

	public void EJEJLDKDMCG(uint IHCHOJFOAAJ)
	{
		if (OKGGAIJMDKK != 0)
		{
			DateTime dateTime = DKPKAKAEJLO.ODOGCFLNIEM(DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD());
			PGCDLFJOLEL.HOFNHGOGACB($"GymGame_Witness_{IHCHOJFOAAJ}_{OKGGAIJMDKK}_{dateTime.Year}_{dateTime.Month}_{dateTime.Day}", true);
			Singleton<MessageSystemEx>.Instance.SendMessage(43050u);
		}
	}

	public NOJDEJBIAGE IIAILGEBOAC()
	{
		NOJDEJBIAGE nOJDEJBIAGE = new NOJDEJBIAGE();
		nOJDEJBIAGE.NLPBKPKJDOD();
		return nOJDEJBIAGE;
	}

	public void EIBNKMNMGLD(uint GLMHFKJLMDP, bool LHCONBJMCEP, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		HPOJBLGBPHM hPOJBLGBPHM = new HPOJBLGBPHM();
		hPOJBLGBPHM.OMPKIALFHKL = GLMHFKJLMDP;
		hPOJBLGBPHM.PMJDMEGEPDK = !LHCONBJMCEP;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(hPOJBLGBPHM, JJKNCOLEFOO);
	}

	public bool AAPMJPECAMB(uint FGGOFDJBDKM)
	{
		return KNLLFDNGACH.Contains(FGGOFDJBDKM);
	}

	public void CALHJCNBOLL(FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		INMJACKJHKK dKMPBDOFJNA = new INMJACKJHKK();
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, JJKNCOLEFOO);
	}

	private List<NormalLobbyEvent> GHLNNDKIAON()
	{
		return (from e in MACIOGNMHOF<NormalLobbyEvent>()
			where e.PCBFAMEPKDG()
			orderby e.EventWeight descending, e.EventId
			select e).ToList();
	}

	private void LBHMNCJKIJK()
	{
		BDMOEGHEDFD();
		PINEEEIIAAK();
	}

	private void FNPPMJJBGHI()
	{
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<ELJKFCPJICJ>(AFKDMDMGOAJ.MsgScLobbyUpGrade, AMNEDOPJIPJ);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<IFIACAJEKHF>(AFKDMDMGOAJ.MsgScLobbyBuffInfo, FDHGLHCHDEL);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<NIKEFBOCILB>(AFKDMDMGOAJ.MsgScLobbyCookBuffUpgrade, DGJDKKDKNKN);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<CDLFPFAJKPF>(AFKDMDMGOAJ.MsgScLobbyStartCook, OEGDMHCKFCF);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<LHLHBEPIBPK>(AFKDMDMGOAJ.MsgScLobbyCookBuffRefresh, ACNAIKIDNJD);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<ADOBCGBGOEE>(AFKDMDMGOAJ.MsgScLobbyCookingProficiency, GEPEOKAEKNH);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<LHLHBEPIBPK>(AFKDMDMGOAJ.MsgScLobbyCookBuffRefresh, ACNAIKIDNJD);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<KHDKJCKEFAC>(AFKDMDMGOAJ.MsgScLobbyDishCook, JNFCIPFEFAN);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<IAOIBDGKFGE>(AFKDMDMGOAJ.MsgScLobbyDishIndexClaim, JFOMHHLDIAA);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<APNBJHAGKLP>(AFKDMDMGOAJ.MsgScLobbyDishIndexMilestoneClaim, ILEHPBAHNED);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<ODNLHDHKMPO>(AFKDMDMGOAJ.MsgScLobbyDishIndexFavorite, ODDNAGJMKEH);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<PNMLFKLKMIP>(AFKDMDMGOAJ.MsgScLobbyDishBuffUpdate, FEHKFMAIBEG);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<FFJLLBHONEG>(AFKDMDMGOAJ.MsgScLobbyCookingInfo, CCMJIPNOANK);
	}

	private void JFGOMGAOJAH()
	{
		LoggerHelper.Info("[LobbyPartyMission] [Node] RefreshReviewingNodeCompletedStatus");
		foreach (KGMCKCGNLHH item in DNMKIFPEHNP.ToList())
		{
			if (!item.ANCLLGMIGPE())
			{
				BJAJBBHICGC(item.OMLLHNECHED);
			}
		}
	}

	private void KFGKIGBCMPO()
	{
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<HPHFMCLCAKI>(AFKDMDMGOAJ.MsgScLobbyWelcomeSettingInfo, GKNMPLLPDDM);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<KFHBCFMJHEN>(AFKDMDMGOAJ.MsgScLobbyWelcomeSettingUpdate, MEBKNDCGJEB);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<DBEINLFFOIN>(AFKDMDMGOAJ.MsgScLobbyWelcomeSettingPlayed, NDELMCGJECI);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<PEDNIDHPHNE>(AFKDMDMGOAJ.MsgScLobbyBirthdayCareInfo, EBAGJONNBDO);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<ICOKDFDNGJB>(AFKDMDMGOAJ.MsgScLobbyBirthdayCarePlayedNtf, GANAPKDGHKI);
		Singleton<MessageSystemEx>.Instance.RemoveListener(3001u, DNMCCHNOIBF);
	}

	public void LGCCABJJNCP(KGMCKCGNLHH NMHIDLMLBHE)
	{
		LoggerHelper.Info($"[LobbyPartyMission] [NetCmdLobbyData] StartMissionNode node: {NMHIDLMLBHE.OMLLHNECHED}.");
		if (NMHIDLMLBHE.NFPHIGDBHBG || NMHIDLMLBHE.KALMNFALCDB(JJHLDJAOBEJ))
		{
			LoggerHelper.Info($"[LobbyPartyMission] [NetCmdLobbyData] StartMissionNode Success node: {NMHIDLMLBHE.OMLLHNECHED}.");
			NMHIDLMLBHE.JFNPINMPGEB();
			GGDBNCELPPI.Add(NMHIDLMLBHE);
			Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.PartyChangeNodeId, null, NMHIDLMLBHE.OMLLHNECHED);
		}
		else
		{
			LoggerHelper.Info($"[LobbyPartyMission] [NetCmdLobbyData] StartMissionNode Failed node: {NMHIDLMLBHE.OMLLHNECHED}.");
		}
		Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.PartyRefresh, null, null);
	}

	public void CAKLBHBJDKG(uint ACJCNAEDBAE, uint GGABHNCBJJA, Action LBMGENDDBAI = null)
	{
		JEKKMMKOKFN CS_0024_003C_003E8__locals7 = new JEKKMMKOKFN();
		CS_0024_003C_003E8__locals7._roomId = ACJCNAEDBAE;
		CS_0024_003C_003E8__locals7.callBack = LBMGENDDBAI;
		List<Tuple<uint, CONDFODNIPL>> list = new List<Tuple<uint, CONDFODNIPL>>();
		PBILKBKPBKH dataById = LKPKEOCIFAI.IBHAFNNGKBP.GetDataById(CS_0024_003C_003E8__locals7._roomId);
		if (dataById == null)
		{
			return;
		}
		list.Clear();
		foreach (uint item in dataById.GLDNBCBEKBC)
		{
			if (item != GGABHNCBJJA)
			{
				continue;
			}
			CICEIHNEBKK dataById2 = LKPKEOCIFAI.KPOFKNJGCFK.GetDataById(item);
			foreach (uint item2 in dataById2.ANIKJFPGFHO)
			{
				CONDFODNIPL dataById3 = LKPKEOCIFAI.HENHKMNDKJH.GetDataById(item2);
				if (dataById3 == null)
				{
					continue;
				}
				MJKGILDKGDH dataById4 = LKPKEOCIFAI.DNLBEKCAKKN.GetDataById(dataById3.LEJCBAAFINL);
				if (dataById4 == null)
				{
					continue;
				}
				foreach (uint item3 in dataById4.HGDCIDANMCL)
				{
					if (Singleton<KCCEOAPFOEH>.Instance.ILKCDDJHNFD(item3))
					{
						list.Add(Tuple.Create(item3, dataById3));
					}
				}
			}
			foreach (uint item4 in dataById2.NLALHJPFMHC)
			{
				IHDMGCPOKLN dataById5 = LKPKEOCIFAI.IGOLFCOGOJG.GetDataById(item4);
				if (dataById5 == null)
				{
					continue;
				}
				BDFCAFEJNNF dataById6 = LKPKEOCIFAI.EIFIJOAHBNO.GetDataById(dataById5.MEENMNCCEFJ);
				if (dataById6 == null)
				{
					continue;
				}
				foreach (uint item5 in dataById6.ONFNKGIOIAH)
				{
					if (!Singleton<KCCEOAPFOEH>.Instance.ILKCDDJHNFD(item5))
					{
						continue;
					}
					LEHLFIHMDPK dataById7 = LKPKEOCIFAI.AKFPNKIJMND.GetDataById(item5);
					NCKCOELMFJL dataById8 = LKPKEOCIFAI.NBGBAELAJDE.GetDataById(dataById7.LEJCBAAFINL);
					if (dataById8 == null)
					{
						continue;
					}
					foreach (uint item6 in dataById8.CBNANIEIDMO)
					{
						CONDFODNIPL dataById9 = LKPKEOCIFAI.HENHKMNDKJH.GetDataById(item6);
						if (dataById9.EBGDFPKGDBA == item4 && dataById9.EJAINCBCOHJ == item)
						{
							list.Add(Tuple.Create(item5, dataById9));
							break;
						}
					}
				}
			}
		}
		ANPEJKABBJA aNPEJKABBJA = MLHEDPBAPIM();
		FOGKDJMNAMG fOGKDJMNAMG = AOIFEFKKPFO(CS_0024_003C_003E8__locals7._roomId);
		if (fOGKDJMNAMG == null)
		{
			fOGKDJMNAMG = new FOGKDJMNAMG();
			aNPEJKABBJA.JHBJIBCCILG.Add(CS_0024_003C_003E8__locals7._roomId, fOGKDJMNAMG);
		}
		if (GGABHNCBJJA != 0)
		{
			foreach (Tuple<uint, CONDFODNIPL> item7 in list)
			{
				if (!fOGKDJMNAMG.GPENOCLDAFF.ContainsKey(item7.Item1))
				{
					fOGKDJMNAMG.GPENOCLDAFF.Add(item7.Item1, 0u);
				}
				fOGKDJMNAMG.GPENOCLDAFF[item7.Item1] = item7.Item2.CBNANIEIDMO;
			}
		}
		else
		{
			fOGKDJMNAMG.GPENOCLDAFF.Clear();
		}
		KFOACCOJONM(aNPEJKABBJA, (int code) =>
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.UpdateRoomFurnitureOutfit, CS_0024_003C_003E8__locals7._roomId, true);
			CS_0024_003C_003E8__locals7.callBack?.Invoke();
		});
	}

	public CKIOEKAGNNF LPNNOIJIILG(uint KOKKEMABOMA)
	{
		foreach (CKIOEKAGNNF item in GNIBIGABLIJ)
		{
			if (item.DHEJJEENMJE == KOKKEMABOMA)
			{
				return item;
			}
		}
		return null;
	}

	public bool LFAAEDIHGDG(uint FGGOFDJBDKM)
	{
		if (!Singleton<KCCEOAPFOEH>.Instance.AOEHMNIPLBF(FGGOFDJBDKM))
		{
			return false;
		}
		NGGBAOMODNK dataById = LKPKEOCIFAI.JIBMJKOPLEJ.GetDataById(FGGOFDJBDKM);
		if (dataById == null)
		{
			return false;
		}
		if (dataById.JHDMDHAHHCG != 0)
		{
			return true;
		}
		AGAHMDALJKE dataById2 = LKPKEOCIFAI.AGKFOALJKCC.GetDataById(dataById.PKIOIDKPECP);
		if (dataById2 == null)
		{
			return false;
		}
		foreach (uint item in dataById2.HGDCIDANMCL)
		{
			if (NPGAEABKPEN(item))
			{
				LEHLFIHMDPK dataById3 = LKPKEOCIFAI.AKFPNKIJMND.GetDataById(item);
				if (dataById3 != null && dataById3.LEJCBAAFINL != 0)
				{
					return true;
				}
			}
		}
		return false;
	}

	public void LMBOHNBADGO(LBBGOHIPNDA MJBEIBBKNIN)
	{
		if (MJBEIBBKNIN.HCILACBCNEI != null && BFBECNMCDDJ != null && HADLJHNHFNC == MJBEIBBKNIN.HCILACBCNEI.CNOHJEEMEFI)
		{
			BFBECNMCDDJ.BFIAIPBIJDP = true;
		}
		if (MJBEIBBKNIN.PBCJPPFBKBO != null && OKGGAIJMDKK == MJBEIBBKNIN.PBCJPPFBKBO.KPHCPDGPJBC)
		{
			if (!BJDHGMIPBOB.ContainsKey(OKGGAIJMDKK))
			{
				CMDCNJFGHFE(OKGGAIJMDKK);
			}
			BJDHGMIPBOB.get_Item(OKGGAIJMDKK).KMFFNHHPOJK = true;
		}
	}

	public void LLNIFLLHDHH(uint PKKBGPMCCOA, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		HHEAJNBEHFA hHEAJNBEHFA = new HHEAJNBEHFA();
		hHEAJNBEHFA.MJBLFKOOPJB = PKKBGPMCCOA;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(hHEAJNBEHFA, JJKNCOLEFOO);
	}

	public static int BIJDGGGIHGC(uint HNMCCABOJNJ, HashSet<uint> NAEGAPEOPEP = null)
	{
		DOCDMBPHLAF dataById = LKPKEOCIFAI.IDMBAGBLMNC.GetDataById(HNMCCABOJNJ);
		if (dataById != null && dataById.BJHIGAPDGBP.Count > 0)
		{
			if (NAEGAPEOPEP != null)
			{
				NAEGAPEOPEP.Clear();
				foreach (uint item in dataById.BJHIGAPDGBP)
				{
					MFLBMHINIFA dataById2 = LKPKEOCIFAI.MOOIJAEABAI.GetDataById(item);
					NAEGAPEOPEP.Add(dataById2.EMFLAKIJLKP);
				}
			}
			return dataById.BJHIGAPDGBP.Count;
		}
		ACPGIPAFMEK dataById3 = LKPKEOCIFAI.CEKFFHKHNFP.GetDataById(HNMCCABOJNJ);
		if (dataById3 == null)
		{
			return 0;
		}
		if (NAEGAPEOPEP != null)
		{
			NAEGAPEOPEP.Clear();
			NAEGAPEOPEP.AddRange(dataById3.CBNANIEIDMO);
		}
		return dataById3.CBNANIEIDMO.Count;
	}

	public uint GAOHINMIEEM(uint DIFPDBHBDAA, HashSet<uint> BPGFLOLCCGB = null)
	{
		foreach (uint item in Singleton<JAFOLEPKFME>.Instance.NGNOGMOAOKE)
		{
			if (BPGFLOLCCGB == null || !BPGFLOLCCGB.Contains(item))
			{
				DAFJBIAPLNJ dAFJBIAPLNJ = Singleton<JAFOLEPKFME>.Instance.DDADDHHOIML(item);
				if (dAFJBIAPLNJ != null && dAFJBIAPLNJ.GCOIMLPPGIH == DIFPDBHBDAA)
				{
					return item;
				}
			}
		}
		foreach (KeyValuePair<uint, NIEGLFOPNPO> item2 in Singleton<EFGLCGLPMEC>.Instance.KAECBHPGKLN())
		{
			uint key = item2.Key;
			if ((BPGFLOLCCGB == null || !BPGFLOLCCGB.Contains(key)) && item2.Value.GCOIMLPPGIH == DIFPDBHBDAA)
			{
				return key;
			}
		}
		return 0u;
	}

	public void EGHDNKPBLMM(uint KMFPLPHLAFP, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		EFEMDOFFMJE eFEMDOFFMJE = new EFEMDOFFMJE();
		eFEMDOFFMJE.KDLGOFFHGDH = KMFPLPHLAFP;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(eFEMDOFFMJE, JJKNCOLEFOO);
	}

	public void CDCDGPLPHKP()
	{
		HHMJCBCMMBI = 0u;
		ICLOMKJALBP = 0u;
		NBOAJFHLBBF = 0u;
	}

	public bool HAEMPNMFLAD()
	{
		return Singleton<KCCEOAPFOEH>.Instance.ILKCDDJHNFD(10401u);
	}

	public LLHCECNLDLK LFOLJCMJIBJ()
	{
		return new LLHCECNLDLK(OAOENDJEIOE);
	}

	public List<int> EPFPMJLNHCF(uint FGGOFDJBDKM)
	{
		List<int> list = new List<int>();
		int num = 0;
		ANPEJKABBJA aNPEJKABBJA = MLHEDPBAPIM();
		if (aNPEJKABBJA != null && aNPEJKABBJA.JHBJIBCCILG.ContainsKey(FGGOFDJBDKM) && aNPEJKABBJA.JHBJIBCCILG[FGGOFDJBDKM].GPENOCLDAFF.Count > 0)
		{
			foreach (KeyValuePair<uint, uint> item in aNPEJKABBJA.JHBJIBCCILG[FGGOFDJBDKM].GPENOCLDAFF)
			{
				if (item.Value != 0)
				{
					num = -1;
					break;
				}
			}
		}
		if (num == 0)
		{
			list.Add(0);
		}
		PBILKBKPBKH dataById = LKPKEOCIFAI.IBHAFNNGKBP.GetDataById(FGGOFDJBDKM);
		if (dataById == null)
		{
			return list;
		}
		foreach (uint item2 in dataById.GLDNBCBEKBC)
		{
			num = (int)item2;
			CICEIHNEBKK dataById2 = LKPKEOCIFAI.KPOFKNJGCFK.GetDataById(item2);
			if (dataById2.ANIKJFPGFHO.Count == 0 && dataById2.NLALHJPFMHC.Count == 0 && aNPEJKABBJA != null && aNPEJKABBJA.JHBJIBCCILG.ContainsKey(FGGOFDJBDKM) && aNPEJKABBJA.JHBJIBCCILG[FGGOFDJBDKM].GPENOCLDAFF.Count > 0)
			{
				foreach (KeyValuePair<uint, uint> item3 in aNPEJKABBJA.JHBJIBCCILG[FGGOFDJBDKM].GPENOCLDAFF)
				{
					if (item3.Value != 0)
					{
						num = -1;
						break;
					}
				}
			}
			foreach (uint item4 in dataById2.ANIKJFPGFHO)
			{
				CONDFODNIPL dataById3 = LKPKEOCIFAI.HENHKMNDKJH.GetDataById(item4);
				if (dataById3 == null)
				{
					continue;
				}
				MJKGILDKGDH dataById4 = LKPKEOCIFAI.DNLBEKCAKKN.GetDataById(dataById3.LEJCBAAFINL);
				if (dataById4 == null)
				{
					continue;
				}
				foreach (uint item5 in dataById4.HGDCIDANMCL)
				{
					if (Singleton<KCCEOAPFOEH>.Instance.ILKCDDJHNFD(item5))
					{
						uint num2 = 0u;
						if (aNPEJKABBJA != null && aNPEJKABBJA.JHBJIBCCILG.ContainsKey(FGGOFDJBDKM) && aNPEJKABBJA.JHBJIBCCILG[FGGOFDJBDKM].GPENOCLDAFF.ContainsKey(item5))
						{
							num2 = aNPEJKABBJA.JHBJIBCCILG[FGGOFDJBDKM].GPENOCLDAFF[item5];
						}
						if (num2 != item4)
						{
							num = -1;
							break;
						}
					}
				}
				if (num == -1)
				{
					break;
				}
			}
			foreach (uint item6 in dataById2.NLALHJPFMHC)
			{
				IHDMGCPOKLN dataById5 = LKPKEOCIFAI.IGOLFCOGOJG.GetDataById(item6);
				if (dataById5 == null)
				{
					continue;
				}
				BDFCAFEJNNF dataById6 = LKPKEOCIFAI.EIFIJOAHBNO.GetDataById(dataById5.MEENMNCCEFJ);
				if (dataById6 == null)
				{
					continue;
				}
				foreach (uint item7 in dataById6.ONFNKGIOIAH)
				{
					if (!Singleton<KCCEOAPFOEH>.Instance.ILKCDDJHNFD(item7))
					{
						continue;
					}
					LEHLFIHMDPK dataById7 = LKPKEOCIFAI.AKFPNKIJMND.GetDataById(item7);
					NCKCOELMFJL dataById8 = LKPKEOCIFAI.NBGBAELAJDE.GetDataById(dataById7.LEJCBAAFINL);
					if (dataById8 != null)
					{
						foreach (uint item8 in dataById8.CBNANIEIDMO)
						{
							CONDFODNIPL dataById9 = LKPKEOCIFAI.HENHKMNDKJH.GetDataById(item8);
							if (dataById9.EBGDFPKGDBA == item6 && dataById9.EJAINCBCOHJ == num)
							{
								uint num3 = 0u;
								if (aNPEJKABBJA != null && aNPEJKABBJA.JHBJIBCCILG.ContainsKey(FGGOFDJBDKM) && aNPEJKABBJA.JHBJIBCCILG[FGGOFDJBDKM].GPENOCLDAFF.ContainsKey(item7))
								{
									num3 = aNPEJKABBJA.JHBJIBCCILG[FGGOFDJBDKM].GPENOCLDAFF[item7];
								}
								if (num3 != item8)
								{
									num = -1;
									break;
								}
							}
						}
					}
					if (num == -1)
					{
						break;
					}
				}
				if (num == -1)
				{
					break;
				}
			}
			if (num != -1)
			{
				list.Add(num);
			}
		}
		return list;
	}

	public void KNJBPOBBJHG()
	{
		FONDGNGAHHE dKMPBDOFJNA = new FONDGNGAHHE();
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA);
	}

	public static string JEHDJANLMIJ(string JJHIEGJDPCP)
	{
		return JJHIEGJDPCP.Substring("LSR:".Length, JJHIEGJDPCP.Length - "LSR:".Length);
	}

	public void JNGGKPGKAOG()
	{
		PKCBINGLDLA.Clear();
		JCOMFDOMCBJ = null;
		LDODNLOMBNL.Clear();
		GOIMCNGCGPJ = null;
		KGNOAIGGEHO.Clear();
		EKENMLGLFNJ.Clear();
		GGDBNCELPPI.Clear();
		JJHLDJAOBEJ.Clear();
		OHEBLLNOIKM.Clear();
		FGBMOCJPJBP.Clear();
		MDNKBACHGFO.Clear();
		JFGKBJCHKBP.Clear();
		HPGIOLDJHMG = null;
	}

	private void OIMBIOLGJGM(FNFHGMBNFKF BPNAMLNEDMJ)
	{
		int key = (int)BPNAMLNEDMJ.DLEKOMJHMGP;
		if (!MGGJEEADLFK.ContainsKey(key))
		{
			MGGJEEADLFK.Add(key, new NOJDEJBIAGE());
		}
		MGGJEEADLFK.get_Item(key).MHCBHMHCEJC(BPNAMLNEDMJ.MOLMKCBPIAH);
	}

	public void ODGIMAOGHOD(uint ACJCNAEDBAE, KOALNCOOKKG OEFJHNCGODM, uint JFPANMFKGLB, uint PKGNNPJMCFJ)
	{
		EHHOIKPPCHM eHHOIKPPCHM = Singleton<OCOKBDONLOK>.Instance.AHFJGHKCOEB(PKGNNPJMCFJ);
		if (eHHOIKPPCHM != null)
		{
			HDBDOJNLIMC dataById = LKPKEOCIFAI.OFGCGHJPACJ.GetDataById(JFPANMFKGLB);
			Vector3 oPADFCOKLIM = Vector3.zero;
			Transform transform = OEFJHNCGODM.CBAOPPPPHLO(dataById.CJNEODFGAGP);
			if (transform != null)
			{
				oPADFCOKLIM = transform.position;
			}
			float y = OEFJHNCGODM.GBNCDMBLKMC().transform.localEulerAngles.y;
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.RoomMgr.GHNNMNBIHLN(ACJCNAEDBAE, JFPANMFKGLB, eHHOIKPPCHM, oPADFCOKLIM, y);
			Singleton<JAFOLEPKFME>.Instance.JIMDLBGOBOB(ACJCNAEDBAE);
		}
	}

	public void ECGGKDKBHGC(uint BDNIKEFBNLG, uint GLMHFKJLMDP, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		KAHOGCNLAGJ dKMPBDOFJNA = new KAHOGCNLAGJ
		{
			NLCEOGLCJCH = BDNIKEFBNLG,
			OMPKIALFHKL = Singleton<JPNCPBHPNLA>.Instance.EBKECMLHDEK(GLMHFKJLMDP)
		};
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, JJKNCOLEFOO);
		if (NLFLJONIMII == null)
		{
			LKPKEOCIFAI.GCCFAOAADKO.ForcePreLoadAll();
			foreach (KIFAHDCJPML item in LKPKEOCIFAI.GCCFAOAADKO.GetList())
			{
				if (item.FIPEMHKGJEO.IndexOf(604u) > -1)
				{
					NLFLJONIMII = item;
					break;
				}
			}
		}
		Singleton<BNBBMLJDNKF>.Instance.DHMFNHAFLIH(HHHHMHEAAHG, KLDJMLMACHB.Kitchen);
	}

	public List<uint> BNDGLBBIOND()
	{
		return (from s in PlayerPrefs.GetString(string.Format(AAIHPEIEMEH, Singleton<AccountNetCmdHandler>.Instance.EEKPIJAHOFK), "").Split('#')
			where !string.IsNullOrEmpty(s) && uint.TryParse(s, out var _)
			select uint.Parse(s)).ToList();
	}

	public List<BaseLobbyEvent> MEKMIDAEIJC(BaseLobbyEvent BABAMIFAOHO)
	{
		List<BaseLobbyEvent> list = new List<BaseLobbyEvent>();
		foreach (BaseLobbyEvent @event in KAALFCONENL.Events)
		{
			if (@event.HLNNCLKBOMJ(BABAMIFAOHO) && @event.Status >= IELHAICHKBE.Triggered && @event.Status <= IELHAICHKBE.Running)
			{
				list.Add(@event);
			}
		}
		return list;
	}

	public int HFCCHMMHIBA(uint FGGOFDJBDKM, uint HDJGMLMGAGK, bool BAPPCCJPBMM)
	{
		NHAKEALKCKH CS_0024_003C_003E8__locals2 = new NHAKEALKCKH();
		CS_0024_003C_003E8__locals2.stickerId = HDJGMLMGAGK;
		return EFMAAKNIEKI(FGGOFDJBDKM, BAPPCCJPBMM, (IHLIMPKMAMA magnetConfig) => magnetConfig.PAPJDGEPNMB == 3 && magnetConfig.HGPIFEECAEE == CS_0024_003C_003E8__locals2.stickerId);
	}

	[KLHOELNDKEP]
	public void OOJJNBOLALM()
	{
		JNGGKPGKAOG();
	}

	public uint FDDAMBGENNH()
	{
		return AMPPDFDJADB;
	}

	public bool AOCELBLBPCF()
	{
		long num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		if (num >= LKPKEOCIFAI.IHMIGPPBMCB.HCJCGOHAKOI)
		{
			return num <= LKPKEOCIFAI.IHMIGPPBMCB.PIBBDLCKEDP;
		}
		return false;
	}

	public int KNCGPGMHKHL(uint FGGOFDJBDKM, uint KOKKEMABOMA, bool BAPPCCJPBMM)
	{
		NPKGEINLPJP CS_0024_003C_003E8__locals2 = new NPKGEINLPJP();
		CS_0024_003C_003E8__locals2.itemId = KOKKEMABOMA;
		return EFMAAKNIEKI(FGGOFDJBDKM, BAPPCCJPBMM, (IHLIMPKMAMA magnetConfig) => magnetConfig.IGODHGLMPKI == CS_0024_003C_003E8__locals2.itemId);
	}

	public OEDINEKNEDO FMIDLLOIGAK(uint GLMHFKJLMDP)
	{
		OEDINEKNEDO dataById = LKPKEOCIFAI.GIHKKHMCANE.GetDataById(GLMHFKJLMDP, ignoreEmpty: true);
		if (dataById != null)
		{
			return dataById;
		}
		uint num = Singleton<JPNCPBHPNLA>.Instance.EBKECMLHDEK(Singleton<ELCLECKEIGP>.Instance.JADFKEGOMPM);
		return LKPKEOCIFAI.GIHKKHMCANE.GetDataById(num);
	}

	public void OIPCMFGPCHA(uint BDNIKEFBNLG, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		GNGCEIBKCGE dKMPBDOFJNA = new GNGCEIBKCGE
		{
			NLCEOGLCJCH = BDNIKEFBNLG
		};
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, JJKNCOLEFOO);
	}

	public List<HGOCGFLJGEH> LPDNFJKONPM(uint DIFPDBHBDAA, uint ALOAMFEFOGN = 0u)
	{
		List<HGOCGFLJGEH> list = new List<HGOCGFLJGEH>();
		foreach (KeyValuePair<uint, Dictionary<uint, HGOCGFLJGEH>> item in MJHMAAIMLDN)
		{
			foreach (KeyValuePair<uint, HGOCGFLJGEH> item2 in item.Value)
			{
				if (!Singleton<JAFOLEPKFME>.Instance.AKBCPHFDMFM(item.Key, item2.Key) && item2.Value.DIFPDBHBDAA == DIFPDBHBDAA && item2.Value.ALOAMFEFOGN == ALOAMFEFOGN)
				{
					list.Add(item2.Value);
				}
			}
		}
		return list;
	}

	public void AAAHGDJEIJJ(uint JACONMNICNN)
	{
		GameSettingConfig.SetInt(Singleton<AccountNetCmdHandler>.Instance.GetUID() + NEHNHAKBBHB.GIGDDPMLGNN + JACONMNICNN, 1);
	}

	public void MBMBOKOMPKM(uint KMAEHLLIODO, uint ODKBAMLOAGJ, bool POGJDLICPKC)
	{
		PMEFBDEADFA CS_0024_003C_003E8__locals20 = new PMEFBDEADFA();
		CS_0024_003C_003E8__locals20.storeId = KMAEHLLIODO;
		CS_0024_003C_003E8__locals20.priceType = ODKBAMLOAGJ;
		LDLDDKKCPLH lDLDDKKCPLH = Singleton<OILGONAIODM>.Instance.ELPNKPBEDFN(CS_0024_003C_003E8__locals20.storeId);
		if (lDLDDKKCPLH.MLJBDOFEPOG.FIPMIFJAMLE != EDICJCDNKOF.LobbySuit && lDLDDKKCPLH.MLJBDOFEPOG.FIPMIFJAMLE != EDICJCDNKOF.LobbyDetachableSuit && lDLDDKKCPLH.MLJBDOFEPOG.FIPMIFJAMLE != EDICJCDNKOF.LobbyDetachable)
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIStoreChrSkinBuyDialog, new DPAHFGLAJGK.KMCOJAJKKKK(CS_0024_003C_003E8__locals20.storeId, CS_0024_003C_003E8__locals20.priceType, LGKMAACCKOO.LobbyFurniture));
		}
		else if (!POGJDLICPKC)
		{
			if (lDLDDKKCPLH.MLJBDOFEPOG.FIPMIFJAMLE == EDICJCDNKOF.LobbySuit || lDLDDKKCPLH.MLJBDOFEPOG.FIPMIFJAMLE == EDICJCDNKOF.LobbyDetachableSuit)
			{
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIStoreChrSkinBuyDialog, new DPAHFGLAJGK.KMCOJAJKKKK(CS_0024_003C_003E8__locals20.storeId, CS_0024_003C_003E8__locals20.priceType, LGKMAACCKOO.LobbyFurnitureSuit));
			}
			else
			{
				if (lDLDDKKCPLH.MLJBDOFEPOG.FIPMIFJAMLE != EDICJCDNKOF.LobbyDetachable)
				{
					return;
				}
				if (HKKFOKILNDE.IKKGEFPPECE(lDLDDKKCPLH.MLJBDOFEPOG.CHNCGNJPPOH))
				{
					HKKFOKILNDE.LIMLPLBENDJ(lDLDDKKCPLH.MLJBDOFEPOG.CHNCGNJPPOH, CS_0024_003C_003E8__locals20.priceType, () =>
					{
						Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIStoreChrSkinBuyDialog, new DPAHFGLAJGK.KMCOJAJKKKK(CS_0024_003C_003E8__locals20.storeId, CS_0024_003C_003E8__locals20.priceType, LGKMAACCKOO.LobbyFurniture));
					});
				}
				else
				{
					Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIStoreChrSkinBuyDialog, new DPAHFGLAJGK.KMCOJAJKKKK(CS_0024_003C_003E8__locals20.storeId, CS_0024_003C_003E8__locals20.priceType, LGKMAACCKOO.LobbyFurniture));
				}
			}
		}
		else if (HKKFOKILNDE.FCJOMMBEOLL(CS_0024_003C_003E8__locals20.storeId))
		{
			HKKFOKILNDE.HAJOGOCPIGE(CS_0024_003C_003E8__locals20.storeId, () =>
			{
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIStoreChrSkinBuyDialog, new DPAHFGLAJGK.KMCOJAJKKKK(CS_0024_003C_003E8__locals20.storeId, CS_0024_003C_003E8__locals20.priceType, LGKMAACCKOO.LobbyFurnitureSuit));
			});
		}
		else
		{
			CS_0024_003C_003E8__locals20.storeId = LLGAEHOKBEM(CS_0024_003C_003E8__locals20.storeId);
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIStoreChrSkinBuyDialog, new DPAHFGLAJGK.KMCOJAJKKKK(CS_0024_003C_003E8__locals20.storeId, CS_0024_003C_003E8__locals20.priceType, LGKMAACCKOO.LobbyFurnitureSuit));
		}
	}

	public int FFBAIGDBLNO(uint KOKKEMABOMA)
	{
		int result = 0;
		OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(KOKKEMABOMA);
		if (dataById.PAPJDGEPNMB == 164)
		{
			result = (int)LKPKEOCIFAI.IGOLFCOGOJG.GetDataById(dataById.FJOHFBDLKDH[0]).GOLBJICPKEE;
		}
		else if (dataById.PAPJDGEPNMB == 161)
		{
			result = (int)LKPKEOCIFAI.HENHKMNDKJH.GetDataById(dataById.FJOHFBDLKDH[0]).GOLBJICPKEE;
		}
		else if (dataById.PAPJDGEPNMB == 169)
		{
			result = (int)LKPKEOCIFAI.AKFPNKIJMND.GetDataById(dataById.FJOHFBDLKDH[0]).GOLBJICPKEE;
		}
		return result;
	}

	public JPCGLJLEFIE FOLBNLDIJDG(uint MOGOHJJCBPB)
	{
		if (BFBECNMCDDJ != null && BFBECNMCDDJ.DEDLIGKPMBE.ContainsKey(MOGOHJJCBPB))
		{
			return JPCGLJLEFIE.Finished;
		}
		IBDIIODGAHP dataById = LKPKEOCIFAI.AMEIKKCNDGI.GetDataById(MOGOHJJCBPB);
		long num = AOAODCOMLEK + dataById.AONOBFFFPFK;
		if (DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() < num)
		{
			return JPCGLJLEFIE.TimeLocked;
		}
		if (dataById.MCFNCFFNAAJ != 0 && MMEBNDACJAJ(dataById.MCFNCFFNAAJ) != JPCGLJLEFIE.Finished)
		{
			return JPCGLJLEFIE.PreLocked;
		}
		return JPCGLJLEFIE.Unlocked;
	}

	private void EEPNAGMFFNF()
	{
		KAALFCONENL.TriggerableNormalEvents = GHLNNDKIAON();
		foreach (NormalLobbyEvent triggerableNormalEvent in KAALFCONENL.TriggerableNormalEvents)
		{
			List<BaseLobbyEvent> mIPJCDKDJLL = KCHDJOBIEDE(triggerableNormalEvent);
			if (MGDJIMGBFPA(triggerableNormalEvent, mIPJCDKDJLL))
			{
				GKLEIDLCGOD(triggerableNormalEvent);
			}
		}
	}

	public List<ANPEJKABBJA> GPAHGMPKKGO()
	{
		return AOBFACAPPDM;
	}

	public BDPBNDNFJPO EAHHNGOFJMB(uint AICMEPIPLBN)
	{
		if (AICMEPIPLBN == 0)
		{
			return null;
		}
		if (!COGPIMLPFAB.TryGetValue(AICMEPIPLBN, out var value))
		{
			GPLIILIHENO dataById = LKPKEOCIFAI.JLIIKACHLGF.GetDataById(AICMEPIPLBN);
			return CGBHIKJAMCE(dataById);
		}
		return value;
	}

	public int EBGIBAEJOHI()
	{
		return LLFNBHIJBHP;
	}

	public string IGGBHDLIINO(int JFDBEBMJNEE)
	{
		return string.Format(HOMJKCMHFCE.OEFJKLGKDEC(810008), JFDBEBMJNEE.ToString("00"));
	}

	private void CKLLDLPJPFD(KJBPLEOEJPA CBJNHMPKKCN)
	{
		uint num = CBJNHMPKKCN.EGMMPPMFOHG;
		if (CPBNMFAKPBP() == num)
		{
			PEIPFPHIBEJ();
		}
		IAPOELPMFMD.set_Item(num, true);
		if (BMANFCANKEG.ContainsKey(num))
		{
			BMANFCANKEG.Remove(num);
		}
		MIBPEAMAHKI.PJLNIINFAGF();
		BFFFMELBDIK(LBMFLFFFNIL: false);
		MIBPEAMAHKI.CKLCOEJHIBK();
		Singleton<MessageSystemEx>.Instance.SendMessage(41309u, false);
	}

	public List<BaseLobbyEvent> FDNBBBOOPGP(BaseLobbyEvent BABAMIFAOHO)
	{
		List<BaseLobbyEvent> list = new List<BaseLobbyEvent>();
		if (BABAMIFAOHO == null || BABAMIFAOHO.EventRoomId == 0)
		{
			return list;
		}
		foreach (BaseLobbyEvent @event in KAALFCONENL.Events)
		{
			if (@event != BABAMIFAOHO && @event.EventRoomId != 0 && @event.EventRoomId == BABAMIFAOHO.EventRoomId && @event.Status >= IELHAICHKBE.Triggered && @event.Status <= IELHAICHKBE.Running)
			{
				list.Add(@event);
			}
		}
		return list;
	}

	public uint DNFFADJKAIF(uint JDLADDHIFOH)
	{
		NIOKOLMKADE.TryGetValue(JDLADDHIFOH, out var value);
		return value;
	}

	public void PKGMJMIIMDO(FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		KENOIEPMJFP();
		if (!EBLCDFNCHOG())
		{
			JJKNCOLEFOO?.Invoke(0);
			return;
		}
		KJALBABADNO kJALBABADNO = new KJALBABADNO();
		kJALBABADNO.NLCEOGLCJCH = DAECCEJLGBO.LobbyGamTypeButtGame;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(kJALBABADNO, JJKNCOLEFOO);
	}

	public OAPCJLJDEDA KBIMHCOBFIF()
	{
		if (MDKMJFGKKPK == null || MDKMJFGKKPK.KDLGOFFHGDH == 0)
		{
			return OAPCJLJDEDA.None;
		}
		if (MDKMJFGKKPK.LDGIGHCJCIM >= LKPKEOCIFAI.AJNEACNDGFF.HOMMKGDJJHJ)
		{
			return OAPCJLJDEDA.Mature;
		}
		if (MDKMJFGKKPK.JENMMJFKBCO == 0)
		{
			if (MDKMJFGKKPK.OBIJLPDNDIA < LKPKEOCIFAI.AJNEACNDGFF.HCPMKMIFFOC && !MDKMJFGKKPK.JPJDKCENFOM)
			{
				return OAPCJLJDEDA.Withered;
			}
			return OAPCJLJDEDA.Dead;
		}
		return OAPCJLJDEDA.Growing;
	}

	private void JKEILELKNDB(uint OFJABDAKEHP, RepeatedField<uint> EMIPAMGGOOG)
	{
		AOCNCHBALPK aOCNCHBALPK = new AOCNCHBALPK(OFJABDAKEHP, FFFKEHBDACI.MJBLFKOOPJB);
		aOCNCHBALPK.LLCOFDPGIFE(AOCNCHBALPK.NNJBNKIHJJB.Locked, new List<uint>(EMIPAMGGOOG));
		foreach (uint item in LKPKEOCIFAI.MDFGFLKABEF.GetDataById(FFFKEHBDACI.KFONHAGKEMM).HLONONMPEDJ)
		{
			FCHBBIOKNLE dataById = LKPKEOCIFAI.LPIFMKDHAAG.GetDataById(item);
			if (dataById.EHGJCKPLDLJ == aOCNCHBALPK.HLONONMPEDJ)
			{
				aOCNCHBALPK.MBPEKCKBCAC = dataById.HLONONMPEDJ;
			}
		}
		JIKPDDCMFCP = aOCNCHBALPK;
		if (FFFKEHBDACI != null)
		{
			FFFKEHBDACI.NFIHCIFAGCA(aOCNCHBALPK);
		}
		PKCDKFAKNAH(aOCNCHBALPK.BBANDAPNOLB, EMIPAMGGOOG);
	}

	public string DFPBEDDMEBA(BBPACABGNMM FCMKJABEDAA)
	{
		return FCMKJABEDAA switch
		{
			BBPACABGNMM.Punch => LKPKEOCIFAI.GFADLEJGFHI.GHALEGNKADM, 
			BBPACABGNMM.Bench => LKPKEOCIFAI.GFADLEJGFHI.FMIIOBKNBGP, 
			BBPACABGNMM.Treadmill => LKPKEOCIFAI.GFADLEJGFHI.EPNNLIKGMGM, 
			_ => string.Empty, 
		};
	}

	private void KDKHPLMGBAJ(LIGHEEGFAGB CBJNHMPKKCN)
	{
		EMFLMBNBBDI.Add(CBJNHMPKKCN.BJHIGAPDGBP);
		FADEDDHIDIK();
	}

	public uint LLGAEHOKBEM(uint KMAEHLLIODO)
	{
		CICEIHNEBKK cICEIHNEBKK = Singleton<ELCLECKEIGP>.Instance.PMCFBPINLCN(KMAEHLLIODO);
		if (cICEIHNEBKK == null)
		{
			return KMAEHLLIODO;
		}
		foreach (uint item in cICEIHNEBKK.EJPAFNHIGIC)
		{
			LDLDDKKCPLH lDLDDKKCPLH = Singleton<OILGONAIODM>.Instance.ELPNKPBEDFN(item);
			if (lDLDDKKCPLH.MLJBDOFEPOG.NNIGEIDJMFH == 3 && lDLDDKKCPLH.JFJCAGEAKFK == 0)
			{
				return lDLDDKKCPLH.MLJBDOFEPOG.IHCHOJFOAAJ;
			}
		}
		foreach (uint item2 in cICEIHNEBKK.EJPAFNHIGIC)
		{
			LDLDDKKCPLH lDLDDKKCPLH2 = Singleton<OILGONAIODM>.Instance.ELPNKPBEDFN(item2);
			if (lDLDDKKCPLH2.MLJBDOFEPOG.NNIGEIDJMFH == 4 && lDLDDKKCPLH2.JFJCAGEAKFK == 0)
			{
				return lDLDDKKCPLH2.MLJBDOFEPOG.IHCHOJFOAAJ;
			}
		}
		return KMAEHLLIODO;
	}

	public bool MPANDBJCJAO(out string CKHELPNANHC)
	{
		CKHELPNANHC = string.Empty;
		if (OKGGAIJMDKK == 0)
		{
			return false;
		}
		List<DJHIIOKMHGH> list = JNBGFPPIGCD(OKGGAIJMDKK);
		if (list.Count == 0)
		{
			return false;
		}
		foreach (DJHIIOKMHGH item in list)
		{
			KFIEOPFFIDK kFIEOPFFIDK = item.BFNMHCFDELN;
			if (kFIEOPFFIDK != KFIEOPFFIDK.LockedCuzTime && kFIEOPFFIDK != KFIEOPFFIDK.LockedCuzPre)
			{
				return true;
			}
		}
		DJHIIOKMHGH dJHIIOKMHGH = list.get_Item(0);
		IPGHLHANMKG iPGHLHANMKG = dJHIIOKMHGH.AKFBPHIKGDJ;
		if (iPGHLHANMKG == null)
		{
			return false;
		}
		switch (dJHIIOKMHGH.BFNMHCFDELN)
		{
		case KFIEOPFFIDK.LockedCuzTime:
		{
			string text = DKPKAKAEJLO.FGFEBGGJAKA((uint)(int)(IFJJKBIAPBP + iPGHLHANMKG.PJGLDKEOBNI) - DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD());
			CKHELPNANHC = HOMJKCMHFCE.OEFJKLGKDEC(802510, text);
			return false;
		}
		case KFIEOPFFIDK.LockedCuzPre:
		{
			MJMMGICIOHO dataById = LKPKEOCIFAI.CKGGLKEHLCH.GetDataById(iPGHLHANMKG.MCFNCFFNAAJ);
			CKHELPNANHC = HOMJKCMHFCE.OEFJKLGKDEC(808006, dataById?.KFJCBOOLFIP.EFBNCCHMFCE);
			return false;
		}
		default:
			return true;
		}
	}

	private void ACNAIKIDNJD(LHLHBEPIBPK GDMFDEIHLCK)
	{
		HHMJCBCMMBI = GDMFDEIHLCK.BOKPIBODPIN;
		ICLOMKJALBP = GDMFDEIHLCK.BPKJGBCKEMK;
		PNFLDBFNFPJ = !GDMFDEIHLCK.PLKEIJCDHDJ;
	}

	private void FGIGFEIJEMG(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (Singleton<OLOPEGPBALI>.Instance.AAGNOLEPHPC(OLOPEGPBALI.JIIHPOBAENM.Main))
		{
			OLOPEGPBALI.JIIHPOBAENM jIIHPOBAENM = (OLOPEGPBALI.JIIHPOBAENM)DKMPBDOFJNA.PGLIFEADPLM;
			if (jIIHPOBAENM == OLOPEGPBALI.JIIHPOBAENM.Main)
			{
				PKGMJMIIMDO();
			}
		}
	}

	[CompilerGenerated]
	private int CIJOALEBLMD(LMHDAELCOLA MDLJCPCEJCM, LMHDAELCOLA JNMGEKPDOCF)
	{
		int num = ((MDLJCPCEJCM.OMPKIALFHKL != IMGHNIFGJKD) ? 16 : 0);
		int num2 = ((JNMGEKPDOCF.OMPKIALFHKL != IMGHNIFGJKD) ? 16 : 0);
		int num3 = (MDLJCPCEJCM.CJDBGAAANPA ? 8 : 0);
		int num4 = (JNMGEKPDOCF.CJDBGAAANPA ? 8 : 0);
		int num5 = 0;
		if (MDLJCPCEJCM.HKFDNEOLLAE != 0 && MDLJCPCEJCM.CJDBGAAANPA)
		{
			num5 = ((MDLJCPCEJCM.CBHMMBFJCDA > Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(MDLJCPCEJCM.HKFDNEOLLAE, 0L)) ? 4 : 0);
		}
		int num6 = 0;
		if (JNMGEKPDOCF.HKFDNEOLLAE != 0 && JNMGEKPDOCF.CJDBGAAANPA)
		{
			num6 = ((JNMGEKPDOCF.CBHMMBFJCDA > Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(JNMGEKPDOCF.HKFDNEOLLAE, 0L)) ? 4 : 0);
		}
		int num7 = (MDLJCPCEJCM.PMJDMEGEPDK ? 2 : 0);
		int num8 = (JNMGEKPDOCF.PMJDMEGEPDK ? 2 : 0);
		int num9 = MDLJCPCEJCM.MCECGOJNAPA.CompareTo(JNMGEKPDOCF.MCECGOJNAPA);
		return (num + num3 + num5 + num9 + num7).CompareTo(num2 + num4 + num6 + num8);
	}

	public void DNGENEKAIMB(uint EICKOKPLAJM, uint MAPBNAFHLBB, uint BBDLNIAODFB, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		PLGHFNNAOBC pLGHFNNAOBC = new PLGHFNNAOBC();
		uint num = 0u;
		num |= BBDLNIAODFB;
		num |= MAPBNAFHLBB << 8;
		pLGHFNNAOBC.LOIGJGJHIAN.Add(EICKOKPLAJM, num);
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(pLGHFNNAOBC, JJKNCOLEFOO);
	}

	public NOJDEJBIAGE DOOPCNGEGEK(string JJHIEGJDPCP)
	{
		NOJDEJBIAGE nOJDEJBIAGE = new NOJDEJBIAGE();
		if (nOJDEJBIAGE.LLNFGHDDKGK(JJHIEGJDPCP))
		{
			return nOJDEJBIAGE;
		}
		return null;
	}

	public bool JBGGMDCNIFB(uint IHCHOJFOAAJ)
	{
		DateTime dateTime = DKPKAKAEJLO.ODOGCFLNIEM(DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD());
		return PGCDLFJOLEL.HMJGALHBBFB($"GymGame_Level_{IHCHOJFOAAJ}_{OKGGAIJMDKK}_{dateTime.Year}_{dateTime.Month}_{dateTime.Day}", false);
	}

	public void PGBJMJHKDBH(int DLENGHKMLKF, string LOFOELMBDBM, string JJHIEGJDPCP, Action<int> PJOEPJLIBJB = null)
	{
		BNAAJJHJICC CS_0024_003C_003E8__locals22 = new BNAAJJHJICC();
		CS_0024_003C_003E8__locals22._003C_003E4__this = this;
		CS_0024_003C_003E8__locals22.schemeId = DLENGHKMLKF;
		CS_0024_003C_003E8__locals22.key = JJHIEGJDPCP;
		CS_0024_003C_003E8__locals22.name = LOFOELMBDBM;
		CS_0024_003C_003E8__locals22.cb = PJOEPJLIBJB;
		ANPEJKABBJA value = BNBIEELLEML.MNCMHKPLCMO(MLHEDPBAPIM());
		AOBFACAPPDM.set_Item(CS_0024_003C_003E8__locals22.schemeId - 1, value);
		HBENNLLMBOO hBENNLLMBOO = new HBENNLLMBOO();
		hBENNLLMBOO.PMKJECNDEND = (uint)CS_0024_003C_003E8__locals22.schemeId;
		string bytes = KGNOGECHPBE(CS_0024_003C_003E8__locals22.key);
		hBENNLLMBOO.ICGDDBANGMJ = ByteString.FromBase64(bytes);
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(hBENNLLMBOO, (int no) =>
		{
			if (CS_0024_003C_003E8__locals22._003C_003E4__this.HCLIMEBBCLJ(CS_0024_003C_003E8__locals22.schemeId) == null)
			{
				CS_0024_003C_003E8__locals22._003C_003E4__this.MGGJEEADLFK.Add(CS_0024_003C_003E8__locals22.schemeId, new NOJDEJBIAGE());
				CS_0024_003C_003E8__locals22._003C_003E4__this.MGGJEEADLFK.get_Item(CS_0024_003C_003E8__locals22.schemeId).DLENGHKMLKF = CS_0024_003C_003E8__locals22.schemeId;
			}
			CS_0024_003C_003E8__locals22._003C_003E4__this.HCLIMEBBCLJ(CS_0024_003C_003E8__locals22.schemeId).LLNFGHDDKGK(CS_0024_003C_003E8__locals22.key);
			CS_0024_003C_003E8__locals22._003C_003E4__this.HCLIMEBBCLJ(CS_0024_003C_003E8__locals22.schemeId).MHCBHMHCEJC(CS_0024_003C_003E8__locals22.name);
			CS_0024_003C_003E8__locals22.cb?.Invoke(no);
		});
	}

	public uint CEMLKAOOPJK()
	{
		uint hFAKIEBDBAO = HFAKIEBDBAO;
		HFAKIEBDBAO = 0u;
		return hFAKIEBDBAO;
	}

	public bool OACPNJHIBNG()
	{
		return PGCDLFJOLEL.OOCOIBFDPPE("SetEnterLobbyBgPanel", 0) > 0;
	}

	public void OKJDHCEKNDO(uint MGKBJEMCFNC)
	{
		GameSettingConfig.SetInt(Singleton<AccountNetCmdHandler>.Instance.GetUID() + NEHNHAKBBHB.CBJDANDMGBJ + MGKBJEMCFNC, 1);
	}

	public void IPDFMCNPALI(DAECCEJLGBO PAPJDGEPNMB, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		NEDJJPBICCH nEDJJPBICCH = new NEDJJPBICCH();
		nEDJJPBICCH.NLCEOGLCJCH = PAPJDGEPNMB;
		switch (PAPJDGEPNMB)
		{
		case DAECCEJLGBO.LobbyGamTypeButtGame:
			nEDJJPBICCH.HCILACBCNEI = new FDHHBLNLOPF
			{
				CNOHJEEMEFI = HADLJHNHFNC
			};
			break;
		case DAECCEJLGBO.FinessGame:
			nEDJJPBICCH.PBCJPPFBKBO = new IHIIHACFJBF
			{
				KPHCPDGPJBC = OKGGAIJMDKK
			};
			break;
		}
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(nEDJJPBICCH, JJKNCOLEFOO);
	}

	public void NAJMJPMOIDK(FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		NEIDLIELDFL nEIDLIELDFL = new NEIDLIELDFL();
		nEIDLIELDFL.NIGNAOPNOIE = 1u;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(nEIDLIELDFL, JJKNCOLEFOO);
	}

	private void HGEPGGOFGHH()
	{
		KAALFCONENL.TriggerableImportantEvents = AABKNBFDCBC();
		foreach (ImportantLobbyEvent triggerableImportantEvent in KAALFCONENL.TriggerableImportantEvents)
		{
			if (!triggerableImportantEvent.JPGGJIDOMLD())
			{
				continue;
			}
			BaseLobbyEvent baseLobbyEvent = FDNBBBOOPGP(triggerableImportantEvent).FirstOrDefault();
			BaseLobbyEvent baseLobbyEvent2 = MEKMIDAEIJC(triggerableImportantEvent).FirstOrDefault();
			BaseLobbyEvent baseLobbyEvent3 = GJBNNJMMNDI(triggerableImportantEvent.EventGuns).FirstOrDefault();
			if (baseLobbyEvent != null)
			{
				if (!(baseLobbyEvent is NormalLobbyEvent) && !(baseLobbyEvent is RandomLobbyEvent))
				{
					continue;
				}
				baseLobbyEvent.EPAEMFLAKDN();
			}
			if (baseLobbyEvent2 != null)
			{
				if (!(baseLobbyEvent2 is NormalLobbyEvent) && !(baseLobbyEvent2 is RandomLobbyEvent))
				{
					continue;
				}
				baseLobbyEvent2.EPAEMFLAKDN();
			}
			if (baseLobbyEvent3 != null)
			{
				if (!(baseLobbyEvent3 is NormalLobbyEvent) && !(baseLobbyEvent3 is RandomLobbyEvent))
				{
					continue;
				}
				baseLobbyEvent3.EPAEMFLAKDN();
			}
			GKLEIDLCGOD(triggerableImportantEvent);
		}
	}

	private void NPPOCEKNADO(CJLEGBGFHGC DMLAAAJAFLL)
	{
		OFNCMHFOJHJ = DMLAAAJAFLL.HHBIILALFBA;
		GMFFMHPIGJH = BNBIEELLEML.MNCMHKPLCMO(OFNCMHFOJHJ);
		Singleton<EFGLCGLPMEC>.Instance.MFAICFHGPKB();
		Singleton<MessageSystemEx>.Instance.SendMessage(301102u, null);
		BEPALJMGHDG();
	}

	private void IGBJLJFBLNB(KINECLPFNEE IHIJNGMLPPK)
	{
		LLFNBHIJBHP = IHIJNGMLPPK.KFADGNCMBGM.IDCDOBMGOKG;
		if (LobbyHelper.CPNLJKGNMAK())
		{
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.curSelFlowerRoomId = DEPJCCGLNBD();
		}
	}

	private bool KPJCAOEMJHA()
	{
		return MACIOGNMHOF<CoreLobbyEvent>().Any((CoreLobbyEvent e) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xF4*/;
		});
	}

	public uint DEPJCCGLNBD()
	{
		if (LLFNBHIJBHP < 0)
		{
			List<uint> list = new List<uint>();
			LKPKEOCIFAI.AKFPNKIJMND.ForcePreLoadAll();
			foreach (LEHLFIHMDPK item in LKPKEOCIFAI.AKFPNKIJMND.GetList())
			{
				if (item.JIIPDDKNOML == 2 && !list.Contains(item.PKIOIDKPECP))
				{
					list.Add(item.PKIOIDKPECP);
				}
			}
			uint result = LKPKEOCIFAI.AJNEACNDGFF.LOOPJBFBEEC;
			if (list.Count > 0)
			{
				int index = UnityEngine.Random.Range(0, list.Count);
				result = list.get_Item(index);
			}
			return result;
		}
		if (LLFNBHIJBHP == 0)
		{
			return LKPKEOCIFAI.AJNEACNDGFF.LOOPJBFBEEC;
		}
		return (uint)LLFNBHIJBHP;
	}

	public void FEGENLFKJEN(int DLENGHKMLKF, string LOFOELMBDBM, string JJHIEGJDPCP, Action<int> PJOEPJLIBJB = null)
	{
		ONLNFADICLM CS_0024_003C_003E8__locals24 = new ONLNFADICLM();
		CS_0024_003C_003E8__locals24._003C_003E4__this = this;
		CS_0024_003C_003E8__locals24.schemeId = DLENGHKMLKF;
		CS_0024_003C_003E8__locals24.key = JJHIEGJDPCP;
		CS_0024_003C_003E8__locals24.name = LOFOELMBDBM;
		CS_0024_003C_003E8__locals24.cb = PJOEPJLIBJB;
		ANPEJKABBJA value = BNBIEELLEML.MNCMHKPLCMO(MLHEDPBAPIM());
		AOBFACAPPDM.set_Item(CS_0024_003C_003E8__locals24.schemeId - 1, value);
		ANALOEFAKAO aNALOEFAKAO = new ANALOEFAKAO();
		aNALOEFAKAO.PMKJECNDEND = (uint)CS_0024_003C_003E8__locals24.schemeId;
		string bytes = KGNOGECHPBE(CS_0024_003C_003E8__locals24.key);
		aNALOEFAKAO.ICGDDBANGMJ = ByteString.FromBase64(bytes);
		aNALOEFAKAO.MOLMKCBPIAH = (MFOJJCADFLK.FNGCCMMKDEK(CS_0024_003C_003E8__locals24.name) ? HOMJKCMHFCE.OEFJKLGKDEC(802243) : CS_0024_003C_003E8__locals24.name);
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(aNALOEFAKAO, (int no) =>
		{
			if (CS_0024_003C_003E8__locals24._003C_003E4__this.HCLIMEBBCLJ(CS_0024_003C_003E8__locals24.schemeId) == null)
			{
				CS_0024_003C_003E8__locals24._003C_003E4__this.MGGJEEADLFK.Add(CS_0024_003C_003E8__locals24.schemeId, new NOJDEJBIAGE());
				CS_0024_003C_003E8__locals24._003C_003E4__this.MGGJEEADLFK.get_Item(CS_0024_003C_003E8__locals24.schemeId).DLENGHKMLKF = CS_0024_003C_003E8__locals24.schemeId;
			}
			CS_0024_003C_003E8__locals24._003C_003E4__this.HCLIMEBBCLJ(CS_0024_003C_003E8__locals24.schemeId).LLNFGHDDKGK(CS_0024_003C_003E8__locals24.key);
			CS_0024_003C_003E8__locals24._003C_003E4__this.HCLIMEBBCLJ(CS_0024_003C_003E8__locals24.schemeId).MHCBHMHCEJC(CS_0024_003C_003E8__locals24.name);
			CS_0024_003C_003E8__locals24.cb?.Invoke(no);
		});
	}

	public bool PMAKKIINJIG(uint NAJIIMOICOE)
	{
		foreach (DLCKIJMFIAL item in NFBEEBMJGGG)
		{
			if (item.OFKAECKPDPN.CGBPBKEOHLI != NAJIIMOICOE)
			{
				continue;
			}
			KGPEDMPELBH dataById = LKPKEOCIFAI.GPPLGHBFOMK.GetDataById(item.OFKAECKPDPN.OLJNLKIMMFB);
			if (dataById == null)
			{
				continue;
			}
			foreach (uint item2 in dataById.NCJEBBJBGDG)
			{
				if (Singleton<JIOGEJPBIEP>.Instance.LEALLLBDBLN(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.ButtGameV2, item2) != PNJFNFMIEAA.Received)
				{
					return false;
				}
			}
		}
		return true;
	}

	public bool NJNIJIJJNBH(uint IMMJDDPMPDO = 0u)
	{
		if (IMMJDDPMPDO == 0)
		{
			IMMJDDPMPDO = OKGGAIJMDKK;
		}
		return KFEGGCDOFAP(IMMJDDPMPDO).KMFFNHHPOJK;
	}

	[KLHOELNDKEP]
	public void PAMODHHFHPH()
	{
		NAPBOFGAOKN();
	}

	public static bool DAHIJOLJPNM(string EFBNCCHMFCE, out List<uint> JPFCMHEDDEJ)
	{
		byte[] array = null;
		try
		{
			using MemoryStream baseInputStream = new MemoryStream(Convert.FromBase64String(EFBNCCHMFCE));
			using ZipInputStream zipInputStream = new ZipInputStream(baseInputStream);
			if (zipInputStream.GetNextEntry() != null)
			{
				using MemoryStream memoryStream = new MemoryStream();
				int num = 2048;
				byte[] array2 = new byte[2048];
				while (true)
				{
					num = zipInputStream.Read(array2, 0, array2.Length);
					if (num <= 0)
					{
						break;
					}
					memoryStream.Write(array2, 0, num);
				}
				array = memoryStream.ToArray();
			}
		}
		catch (Exception message)
		{
			LoggerHelper.Error(message);
		}
		if (array == null)
		{
			JPFCMHEDDEJ = null;
			return false;
		}
		List<uint> list = new List<uint>();
		for (int i = 0; i < array.Length / 4; i++)
		{
			list.Add(BitConverter.ToUInt32(array, i * 4));
		}
		JPFCMHEDDEJ = list;
		return true;
	}

	public void DIJFMMEPDIP(uint MOGOHJJCBPB)
	{
		GameSettingConfig.SetBool($"ButtGame_Witness_{Singleton<AccountNetCmdHandler>.Instance.GetUID()}_{HADLJHNHFNC}_{MOGOHJJCBPB}", value: true);
	}

	public void PEIEGLCOAMM(uint IPOPMAMCKGL, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		MALICPJKECD mALICPJKECD = new MALICPJKECD();
		mALICPJKECD.LIIDPALFCAF = IPOPMAMCKGL;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(mALICPJKECD, JJKNCOLEFOO);
	}

	public static KFIEOPFFIDK JFENICNKPPN(NNKFPFMNIHM AMMIMNMLBLG, bool IEOCOKEJLHI = false)
	{
		if (!IEOCOKEJLHI)
		{
			FKOLKDPOLNC.Clear();
		}
		if (!FKOLKDPOLNC.Add(AMMIMNMLBLG))
		{
			LoggerHelper.Error($"[GymGame] add set failed: {AMMIMNMLBLG.BJHIGAPDGBP}, may cause stack overflow");
			return KFIEOPFFIDK.LockedCuzPre;
		}
		if (Singleton<ELCLECKEIGP>.Instance.IFJJKBIAPBP == 0L)
		{
			return KFIEOPFFIDK.LockedCuzTime;
		}
		if (DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() < Singleton<ELCLECKEIGP>.Instance.IFJJKBIAPBP + AMMIMNMLBLG.EPKDBBCGHFP())
		{
			return KFIEOPFFIDK.LockedCuzTime;
		}
		uint num = AMMIMNMLBLG.HCNJNDMAELJ();
		if (num != 0)
		{
			NNKFPFMNIHM nNKFPFMNIHM = Singleton<ELCLECKEIGP>.Instance.COKIJKHGJHB(AMMIMNMLBLG);
			if (nNKFPFMNIHM == null)
			{
				LoggerHelper.Info($"[GymGame] 配置了前置关卡, 但缓存里没有对应数据: {num}");
				return KFIEOPFFIDK.LockedCuzPre;
			}
			if (JFENICNKPPN(nNKFPFMNIHM, IEOCOKEJLHI: true) != KFIEOPFFIDK.Completed)
			{
				return KFIEOPFFIDK.LockedCuzPre;
			}
		}
		if (!AMMIMNMLBLG.MOHBOENLPKG)
		{
			return KFIEOPFFIDK.Unlocked;
		}
		return KFIEOPFFIDK.Completed;
	}

	public bool NPGAEABKPEN(uint FCPGFIFHLFO)
	{
		return HOMJKCMHFCE.LCKCNCHCODK(FCPGFIFHLFO, HOMJKCMHFCE.AMIMOHLAOML.LobbyFurnitureEdit);
	}

	public void JGIOGHBNKBO(uint JACONMNICNN)
	{
		PGCDLFJOLEL.HOFNHGOGACB(GGKPHEFGOLL(JACONMNICNN), true);
		Singleton<EDKIFPKEJCF>.Instance.NIHOFCBKNGI(HNEEFCIPKKO(JACONMNICNN));
	}

	private void DIIOIIICFKJ(ICBOHNNNDAG KHNHDDMOFLH)
	{
		IBNDAPLPPCE.Clear();
		foreach (KeyValuePair<uint, uint> item in KHNHDDMOFLH.BGKNPFPIBKK)
		{
			uint key = item.Key;
			List<uint> value = (from x in Convert.ToString(item.Value, 2).PadLeft(6, '0').Select((char c, int i) => new
				{
					Char = c,
					Index = i
				})
				where x.Char == '1'
				select (uint)(6 - x.Index)).ToList();
			IBNDAPLPPCE.set_Item(key, value);
		}
	}

	public void HBIBEKEAEEF()
	{
		if (AOBFACAPPDM.Count > 0)
		{
			for (int i = 1; i <= 4; i++)
			{
				AIOPANENDFJ((uint)i);
			}
		}
	}

	public bool GJGGPFAEFHD(uint JPLMBIDLJPA)
	{
		if (!HOMJKCMHFCE.LCKCNCHCODK(JPLMBIDLJPA, HOMJKCMHFCE.AMIMOHLAOML.LoadingPic))
		{
			return false;
		}
		return LKPKEOCIFAI.CGBMHPKFHMB.GetDataById(JPLMBIDLJPA, ignoreEmpty: true) != null;
	}

	public string CPFOGGOGHBA(uint JACONMNICNN)
	{
		return HNEEFCIPKKO(JACONMNICNN) + "/buy";
	}

	public void BFBCFDBBFPD(uint JACONMNICNN)
	{
		if (LKPKEOCIFAI.FJEMBNGAPPC.GetDataById(JACONMNICNN, ignoreEmpty: true) != null)
		{
			JMNAFAJPADO.Add(JACONMNICNN);
		}
	}

	public void KENOIEPMJFP()
	{
		HADLJHNHFNC = 0u;
		LKPKEOCIFAI.BPBGELPLALF.GetList().ForEach((ICKLJKMFDCP OIAPNLFMIFI) =>
		{
			uint num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
			FIIHKPPPKLA dataById = LKPKEOCIFAI.ABDEIBIAMGA.GetDataById(OIAPNLFMIFI.JCBIJCJMMHJ);
			if (dataById != null && num >= dataById.PJGLDKEOBNI && num <= dataById.DPNEGCDHJHI)
			{
				HADLJHNHFNC = OIAPNLFMIFI.FGLOBCFHEAG;
				AOAODCOMLEK = dataById.PJGLDKEOBNI;
				ECFNEKGJFGI = dataById.DPNEGCDHJHI;
			}
		});
	}

	public void APBCIGJPJPA(uint KFAFBIIBHCC, Action JJKNCOLEFOO = null)
	{
		if (KFAFBIIBHCC == 0)
		{
			JJKNCOLEFOO?.Invoke();
			return;
		}
		CDNHHGOMKJE dataById = LKPKEOCIFAI.IMIGILKJJHB.GetDataById(KFAFBIIBHCC);
		if (dataById == null)
		{
			JJKNCOLEFOO?.Invoke();
			return;
		}
		GAGAHAINCIG(KFAFBIIBHCC);
		Vector3 oPADFCOKLIM = Vector3.zero;
		Quaternion lLKOLAIIBDB = Quaternion.identity;
		if (dataById.NDIKNCGPKHL.Count >= 3)
		{
			oPADFCOKLIM = new Vector3((float)dataById.NDIKNCGPKHL[0], (float)dataById.NDIKNCGPKHL[1], (float)dataById.NDIKNCGPKHL[2]);
		}
		if (dataById.GGAIFFOAEHC.Count >= 3)
		{
			lLKOLAIIBDB = Quaternion.Euler(new Vector3((float)dataById.GGAIFFOAEHC[0], (float)dataById.GGAIFFOAEHC[1], (float)dataById.GGAIFFOAEHC[2]));
		}
		BIMHIAPDNGO.PHBOCIGOKEC iKBICKDANDO = new BIMHIAPDNGO.PHBOCIGOKEC(oPADFCOKLIM, lLKOLAIIBDB, Vector3.one);
		BIMHIAPDNGO bIMHIAPDNGO = new BIMHIAPDNGO(dataById.LIEKHNPPHCP, iKBICKDANDO)
		{
			FOPAOAMGKIC = "LobbyGymGame"
		};
		bIMHIAPDNGO.JAGIHOMJNHF(JJKNCOLEFOO);
		AVG3DMainSystem.IMEHFOJFKKB.PLHHPCEHPML(bIMHIAPDNGO);
	}

	public void OFEJHFBEKPD()
	{
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<PIAFEAIJNEP>(AFKDMDMGOAJ.MsgScLobbyGameInfo, OBFIHMPOKAL);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<FMLELHKNGGH>(AFKDMDMGOAJ.MsgScLobbyGameStart, LKLGLEEFFOO);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<GDLPEDNHEAK>(AFKDMDMGOAJ.MsgScLobbyGameFinish, PPACJBGNAGC);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<LBBGOHIPNDA>(AFKDMDMGOAJ.MsgScLobbyGameClaimUltimateRewards, LMBOHNBADGO);
		Singleton<MessageSystemEx>.Instance.RemoveListener(1152u, FGIGFEIJEMG);
	}

	public void FIDHDFNDEDK(FPMEMJGMAJF JJKNCOLEFOO = null, bool LEMABOIPJDN = false)
	{
		if (LEMABOIPJDN)
		{
			KDKOLLOAAEE();
		}
		if (Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.Lobby) && Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.LobbyParty) && Singleton<NCKLJKNEGLD>.Instance.DLDODDIOEEN(100066) == 1 && PCLGMFHGCAL())
		{
			KFGMMCHDJOO dKMPBDOFJNA = new KFGMMCHDJOO();
			Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, JJKNCOLEFOO);
		}
	}

	public List<BaseLobbyEvent> GJBNNJMMNDI(RepeatedField<uint> EGEPAPIPAOE)
	{
		MIFDLDIOBEJ CS_0024_003C_003E8__locals2 = new MIFDLDIOBEJ();
		CS_0024_003C_003E8__locals2.gunIds = EGEPAPIPAOE;
		List<BaseLobbyEvent> list = new List<BaseLobbyEvent>();
		foreach (BaseLobbyEvent @event in KAALFCONENL.Events)
		{
			if (@event.EventGuns.Any((uint element) => CS_0024_003C_003E8__locals2.gunIds.Contains(element)) && @event.Status >= IELHAICHKBE.Triggered && @event.Status <= IELHAICHKBE.Running)
			{
				list.Add(@event);
			}
		}
		return list;
	}

	private void PNMGBEFBAED()
	{
		LoggerHelper.Info("[LobbyPartyMission] [Node] RefreshNodeCompletedStatus");
		foreach (KGMCKCGNLHH item in GGDBNCELPPI.ToList())
		{
			if (!item.ANCLLGMIGPE())
			{
				HHCIADLPDPD(item.OMLLHNECHED);
			}
		}
	}

	private void PINEEEIIAAK()
	{
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<JEBBGGNHCHA>(AFKDMDMGOAJ.MsgScLobbyPartyInfo, LNIBIKCBNAL);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<HKLOGCODAFL>(AFKDMDMGOAJ.MsgScLobbyPartyJoin, KLOJBLGGLOJ);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<NOFCHBHBCLG>(AFKDMDMGOAJ.MsgScLobbyPartyLeave, NDICGHLECKE);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<HFFAFNOCOEG>(AFKDMDMGOAJ.MsgScLobbyPartyNodeCommit, FIOJAKDHOOD);
	}

	public bool PLLIDLDJADH()
	{
		bool result = false;
		if (KBIMHCOBFIF() == OAPCJLJDEDA.Growing)
		{
			FMIKJCHLNDK dataById = LKPKEOCIFAI.BKFKOEDBLAK.GetDataById(MDKMJFGKKPK.JIPCCPADALL);
			if (dataById == null || dataById.DKNPHMJDEEP > MDKMJFGKKPK.LDGIGHCJCIM)
			{
				result = true;
			}
		}
		return result;
	}

	public List<JHPDIBAJOBL> NDLGHMKBDDA()
	{
		PJLKLNBOKAP.Clear();
		List<KeyValuePair<uint, int>> list = Singleton<EEDEOLNDCFF>.Instance.NNFGCJBDKME(LGKMAACCKOO.LobbyIngredient);
		List<KeyValuePair<uint, int>> collection = Singleton<EEDEOLNDCFF>.Instance.NNFGCJBDKME(LGKMAACCKOO.LobbyMagicIngredient);
		list.AddRange(collection);
		foreach (KeyValuePair<uint, int> item in list)
		{
			if (FKJFEAHPIGI.TryGetValue(item.Key, out var value))
			{
				PJLKLNBOKAP.Add(value);
				continue;
			}
			OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(item.Key);
			value = new JHPDIBAJOBL
			{
				BJHIGAPDGBP = item.Key,
				MOLMKCBPIAH = JPKBLHJDOAI.MEKONCAOKFG(dataById.MOLMKCBPIAH),
				OCLJNEHJJDN = dataById.GPCAEFFCAME,
				DLNMMODBIIJ = item.Value,
				IENNCEGHABH = dataById.PAPJDGEPNMB,
				AJMMNLAEJDP = (uint)dataById.IILPPJKCLIO
			};
			FKJFEAHPIGI.Add(item.Key, value);
			PJLKLNBOKAP.Add(value);
		}
		PJLKLNBOKAP = ((IEnumerable<JHPDIBAJOBL>)PJLKLNBOKAP).OrderBy((Func<JHPDIBAJOBL, uint>)((JHPDIBAJOBL x) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xA9*/;
		})).ToList();
		return PJLKLNBOKAP;
	}

	private void NHGMAFBNCIN(IBNPMAKPONJ DMLAAAJAFLL)
	{
		if (DMLAAAJAFLL == null)
		{
			return;
		}
		uint num = DMLAAAJAFLL.IDCDOBMGOKG;
		if (!MJHMAAIMLDN.TryGetValue(num, out var value))
		{
			value = new Dictionary<uint, HGOCGFLJGEH>();
			MJHMAAIMLDN.set_Item(num, value);
		}
		foreach (uint item in DMLAAAJAFLL.FJECHKIFHBM)
		{
			value.Remove(item);
		}
		foreach (KeyValuePair<uint, IDPELMDLEKL> item2 in DMLAAAJAFLL.PNAJPFHFENA)
		{
			HGOCGFLJGEH hGOCGFLJGEH = CDKIGJHJNID(num, item2.Key, item2.Value);
			if (hGOCGFLJGEH != null)
			{
				value.set_Item(item2.Key, hGOCGFLJGEH);
			}
		}
		foreach (KeyValuePair<uint, HGOCGFLJGEH> item3 in value)
		{
			item3.Value.HGBPLFLCJFI.Clear();
		}
		foreach (KeyValuePair<uint, HGOCGFLJGEH> item4 in value)
		{
			if (item4.Value.MDCJADGDMAD != 0 && value.TryGetValue(item4.Value.MDCJADGDMAD, out var value2))
			{
				value2.HGBPLFLCJFI.Add(item4.Key);
			}
		}
		GFCGCMCCLPA.Remove(num);
		LoggerHelper.Info($"[CustomizeRoom] 差量更新 cores room={num} 变更={DMLAAAJAFLL.PNAJPFHFENA.Count} 卸载={DMLAAAJAFLL.FJECHKIFHBM.Count}");
		Singleton<JAFOLEPKFME>.Instance.NFBKIINOMCG(DMLAAAJAFLL.IBDILGABGHC, DMLAAAJAFLL.DFKGMFNFIJF, DMLAAAJAFLL.IJCPFOJDDME);
		JOIKCEJELBK();
	}

	public int ACCCGMPIKGO()
	{
		if (!Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.Lobby))
		{
			return 0;
		}
		int num = 0;
		if (BIPKFAEDICM())
		{
			num++;
		}
		if (FPNOLBJCOFD())
		{
			num++;
		}
		if (Singleton<OCOKBDONLOK>.Instance.DNKLCCDCDNN())
		{
			num++;
		}
		if (Singleton<ELCLECKEIGP>.Instance.PPDCAOMGABG() > 0)
		{
			num++;
		}
		if (Singleton<ELCLECKEIGP>.Instance.KFBHMFKFPKA(null) > 0)
		{
			num++;
		}
		return num + Singleton<BNBBMLJDNKF>.Instance.KIFHFCIAOHF();
	}

	private void IBDAJIDLBJK(KHILGANIIMC IDHNLKIIHLM)
	{
		DEACFAAHHEG dEACFAAHHEG = IDHNLKIIHLM?.DKNJDLMAHBO;
		if (dEACFAAHHEG == null)
		{
			return;
		}
		JHGCJMHIIJA jHGCJMHIIJA = KFEGGCDOFAP(dEACFAAHHEG.KPHCPDGPJBC);
		if (dEACFAAHHEG.NLCEOGLCJCH == DGONGLMBHNI.Witness)
		{
			if (!jHGCJMHIIJA.BAMCAIBECLO.TryGetValue(dEACFAAHHEG.GICFPAGICGE, out var value))
			{
				value = new DJHIIOKMHGH
				{
					BJHIGAPDGBP = dEACFAAHHEG.GICFPAGICGE
				};
				jHGCJMHIIJA.BAMCAIBECLO.set_Item(dEACFAAHHEG.GICFPAGICGE, value);
			}
			value.MOHBOENLPKG = true;
			if (IDHNLKIIHLM.JOFALBJKEDA != null)
			{
				value.FMGBEOFMIDM = IDHNLKIIHLM.JOFALBJKEDA.FMGBEOFMIDM;
			}
		}
		else
		{
			if (!jHGCJMHIIJA.MIMHFEHMJDI.TryGetValue(dEACFAAHHEG.GICFPAGICGE, out var value2))
			{
				value2 = new FMNHLNNEMIO
				{
					BJHIGAPDGBP = dEACFAAHHEG.GICFPAGICGE
				};
				jHGCJMHIIJA.MIMHFEHMJDI.set_Item(dEACFAAHHEG.GICFPAGICGE, value2);
			}
			value2.MOHBOENLPKG = true;
			if (IDHNLKIIHLM.KOJOMMBIEEA != null)
			{
				value2.FMGBEOFMIDM = IDHNLKIIHLM.KOJOMMBIEEA.FMGBEOFMIDM;
			}
		}
	}

	private void GNKKNBCENDC(uint FGGOFDJBDKM, DJPPPCCPCFN DMLAAAJAFLL)
	{
		if (DMLAAAJAFLL == null)
		{
			return;
		}
		Dictionary<uint, HGOCGFLJGEH> dictionary = new Dictionary<uint, HGOCGFLJGEH>();
		foreach (KeyValuePair<uint, IDPELMDLEKL> item in DMLAAAJAFLL.CHBIKBFNFHL)
		{
			uint key = item.Key;
			IDPELMDLEKL value = item.Value;
			HGOCGFLJGEH hGOCGFLJGEH = CDKIGJHJNID(FGGOFDJBDKM, key, value);
			if (hGOCGFLJGEH != null)
			{
				dictionary.set_Item(key, hGOCGFLJGEH);
			}
		}
		foreach (KeyValuePair<uint, HGOCGFLJGEH> item2 in dictionary)
		{
			HGOCGFLJGEH value2 = item2.Value;
			if (value2.MDCJADGDMAD != 0 && dictionary.TryGetValue(value2.MDCJADGDMAD, out var value3))
			{
				value3.HGBPLFLCJFI.Add(value2.FGCKOBMEKBH);
			}
		}
		MJHMAAIMLDN.set_Item(FGGOFDJBDKM, dictionary);
		LoggerHelper.Info($"[CustomizeRoom] 已构建房间 {FGGOFDJBDKM} 的 PlacementCore 字典，共 {dictionary.Count} 条");
	}

	private void INMKNMKFKEJ(CAMHEKFJCGH CBJNHMPKKCN)
	{
		_ = CBJNHMPKKCN.EGMMPPMFOHG;
		_ = CBJNHMPKKCN.HNMCGDEECBM;
	}

	[CompilerGenerated]
	private void DPFGLAJMLNN(ICKLJKMFDCP OIAPNLFMIFI)
	{
		uint num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		FIIHKPPPKLA dataById = LKPKEOCIFAI.ABDEIBIAMGA.GetDataById(OIAPNLFMIFI.JCBIJCJMMHJ);
		if (dataById != null && num >= dataById.PJGLDKEOBNI && num <= dataById.DPNEGCDHJHI)
		{
			HADLJHNHFNC = OIAPNLFMIFI.FGLOBCFHEAG;
			AOAODCOMLEK = dataById.PJGLDKEOBNI;
			ECFNEKGJFGI = dataById.DPNEGCDHJHI;
		}
	}

	private void JDFLNEIDEHP()
	{
		MIBPEAMAHKI.PJLNIINFAGF();
		FHEHFHKMEEN(null);
	}

	public List<BaseLobbyEvent> KCHDJOBIEDE(BaseLobbyEvent BABAMIFAOHO)
	{
		HashSet<BaseLobbyEvent> hashSet = new HashSet<BaseLobbyEvent>();
		if (BABAMIFAOHO == null)
		{
			return hashSet.ToList();
		}
		List<BaseLobbyEvent> list = FDNBBBOOPGP(BABAMIFAOHO);
		for (int i = 0; i < list.Count; i++)
		{
			hashSet.Add(list.get_Item(i));
		}
		List<BaseLobbyEvent> list2 = MEKMIDAEIJC(BABAMIFAOHO);
		for (int j = 0; j < list2.Count; j++)
		{
			hashSet.Add(list2.get_Item(j));
		}
		List<BaseLobbyEvent> list3 = GJBNNJMMNDI(BABAMIFAOHO.EventGuns);
		for (int k = 0; k < list3.Count; k++)
		{
			hashSet.Add(list3.get_Item(k));
		}
		List<BaseLobbyEvent> list4 = hashSet.ToList();
		list4.Sort((BaseLobbyEvent a, BaseLobbyEvent b) =>
		{
			int num = a.EventWeight.CompareTo(b.EventWeight);
			return (num != 0) ? num : a.EventId.CompareTo(b.EventId);
		});
		return list4;
	}

	public List<GPLIILIHENO> PBINNNDAOBG()
	{
		LKPKEOCIFAI.JLIIKACHLGF.ForcePreLoadAll();
		List<GPLIILIHENO> list = LKPKEOCIFAI.JLIIKACHLGF.GetList();
		if (LKPKEOCIFAI.FOBIDBHMBFK.GetDataById(50L) == null)
		{
			return list;
		}
		for (int num = list.Count - 1; num >= 0; num--)
		{
			if (APCMODMOLHD.Contains(list.get_Item(num).HFECNFHCGGM))
			{
				list.Remove(list.get_Item(num));
			}
		}
		return list;
	}

	private void OINBMJIMCCK()
	{
		LoggerHelper.Info("[LobbyPartyMission] [Node] CompleteAllOptionalNode");
		bool flag = true;
		foreach (KGMCKCGNLHH item in GGDBNCELPPI.ToList())
		{
			if (item.HGIDIBJHFPF == 0 && !item.ANCLLGMIGPE())
			{
				flag = false;
			}
		}
		if (!flag)
		{
			return;
		}
		foreach (KGMCKCGNLHH item2 in GGDBNCELPPI.ToList())
		{
			if (item2.HGIDIBJHFPF == 1 && !item2.ANCLLGMIGPE())
			{
				item2.GGMPJJACEKC(JBALBELFHBF: true);
				JJHLDJAOBEJ.Add(item2.OMLLHNECHED);
				AADILEOKBAK aADILEOKBAK = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.PartyItemsManager.OMOJADDIPLE(item2.OMLLHNECHED);
				if (aADILEOKBAK != null)
				{
					MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FurnitureMgr.LLAFGECPEEC(aADILEOKBAK.BBGNPLHACDB);
					MonoSingleton<LobbyHelper>.IMEHFOJFKKB.PartyItemsManager.AMMFEFKLEGD(aADILEOKBAK);
				}
			}
		}
	}

	public void HCFPLNCMGFO(uint KMFPLPHLAFP, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		GHGBODNBJLO gHGBODNBJLO = new GHGBODNBJLO();
		gHGBODNBJLO.KDLGOFFHGDH = KMFPLPHLAFP;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(gHGBODNBJLO, JJKNCOLEFOO);
	}

	[KLHOELNDKEP]
	public void DIJHDPFBGIL()
	{
		IBPILFIILPL();
	}

	public bool DMGLKKFJDKI(uint PKKBGPMCCOA)
	{
		PGHHLLCJJJH dataById = LKPKEOCIFAI.EBBBJOHEIII.GetDataById(PKKBGPMCCOA);
		if (dataById == null)
		{
			LoggerHelper.Error($"[LobbyPartyMission] [NetCmdLobbyData] IsCurrentParty partyId: {PKKBGPMCCOA} config not found.");
			return false;
		}
		FIIHKPPPKLA dataById2 = LKPKEOCIFAI.ABDEIBIAMGA.GetDataById(dataById.OBEPKIONOOC);
		uint num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		if (num >= dataById2.PJGLDKEOBNI)
		{
			return num < dataById2.DPNEGCDHJHI;
		}
		return false;
	}

	public bool NJGOKNICHMB(uint KMAEHLLIODO)
	{
		LDLDDKKCPLH lDLDDKKCPLH = Singleton<OILGONAIODM>.Instance.ELPNKPBEDFN(KMAEHLLIODO);
		if (lDLDDKKCPLH.NGIAOPAAMNG())
		{
			return true;
		}
		if (lDLDDKKCPLH.MLJBDOFEPOG.FIPMIFJAMLE == EDICJCDNKOF.LobbyDetachableSuit)
		{
			foreach (MPCAEBJJGFD item in lDLDDKKCPLH.HNBNOGKEIIL)
			{
				OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(item.IMJMMNPMIEH);
				LEHLFIHMDPK dataById2 = LKPKEOCIFAI.AKFPNKIJMND.GetDataById(dataById.FJOHFBDLKDH[0]);
				if (dataById2 != null && !Singleton<OILGONAIODM>.Instance.KBAOOIEIGHE(dataById2.BBHADLCJJBB).NGIAOPAAMNG())
				{
					return false;
				}
			}
			return true;
		}
		if (lDLDDKKCPLH.MLJBDOFEPOG.FIPMIFJAMLE == EDICJCDNKOF.LobbyDetachable)
		{
			if (Singleton<OILGONAIODM>.Instance.KBAOOIEIGHE(lDLDDKKCPLH.MLJBDOFEPOG.CHNCGNJPPOH).NGIAOPAAMNG())
			{
				return true;
			}
			return false;
		}
		return lDLDDKKCPLH.NGIAOPAAMNG();
	}

	public void IGOICEHMPFN(FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		PMMDGFLFJLF CS_0024_003C_003E8__locals12 = new PMMDGFLFJLF();
		CS_0024_003C_003E8__locals12.callback = JJKNCOLEFOO;
		LKPKEOCIFAI.JIBMJKOPLEJ.ForcePreLoadAll();
		CS_0024_003C_003E8__locals12.roomIds = new List<uint>();
		foreach (NGGBAOMODNK item in LKPKEOCIFAI.JIBMJKOPLEJ.GetList())
		{
			uint num = item.FDKMFJFIDEI;
			if (item.DJGPIFCAILJ == 3 && Singleton<KCCEOAPFOEH>.Instance.AOEHMNIPLBF(num))
			{
				CS_0024_003C_003E8__locals12.roomIds.Add(num);
			}
		}
		if (CS_0024_003C_003E8__locals12.roomIds.Count == 0)
		{
			LoggerHelper.Info("[CustomizeRoom] 房间列表为空");
			CS_0024_003C_003E8__locals12.callback?.Invoke(-1000001);
			return;
		}
		CS_0024_003C_003E8__locals12.remaining = CS_0024_003C_003E8__locals12.roomIds.Count;
		foreach (uint item2 in CS_0024_003C_003E8__locals12.roomIds)
		{
			EAMLMDPDNIB dKMPBDOFJNA = new EAMLMDPDNIB
			{
				IDCDOBMGOKG = item2
			};
			Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, (int _) =>
			{
				CS_0024_003C_003E8__locals12.remaining--;
				if (CS_0024_003C_003E8__locals12.remaining <= 0)
				{
					LoggerHelper.Info($"[CustomizeRoom] 已解锁自定义房间数据拉取完成，共 {CS_0024_003C_003E8__locals12.roomIds.Count} 个");
					CS_0024_003C_003E8__locals12.callback?.Invoke(-1000001);
				}
			});
		}
	}
}
