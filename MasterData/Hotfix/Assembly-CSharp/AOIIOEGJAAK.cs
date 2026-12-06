using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using Cinemachine;
using CommonFrameWork;
using GF2.Message;
using Lobby.World;
using Lobby.World.Model;
using LogEngine;
using Sirenix.Utilities;
using UnityEngine;

public class AOIIOEGJAAK
{
	[CompilerGenerated]
	private sealed class HCDKOANBACH
	{
		public DJGINOBGDMO outfitActionData;

		internal bool HDHKGAFNGLI(DPDLFJPGOEA i)
		{
			return i.NEFLNFPCDFO == outfitActionData.DLPENACKIEB;
		}

		public HCDKOANBACH()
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
	private sealed class LIOOPNOGBFM
	{
		public int index;

		public LIOOPNOGBFM()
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

		internal bool KGCHPCHHPAM(DPDLFJPGOEA i)
		{
			return i.NEFLNFPCDFO == OGOMMMIFJEI.get_Item(index);
		}
	}

	public static string FBIHLBMACFJ = "Assets/Config/Lobby/Data/Model/";

	public static string HMMEFHPFLOB = FBIHLBMACFJ + "CompoundAnimRangeData.json";

	public static string FJNGAHNEHLN = FBIHLBMACFJ + "Path/";

	public GameObject DMOEBOMNCGI;

	private Dictionary<uint, CompoundAnimRangeData> OFNIFBIFKNO = new Dictionary<uint, CompoundAnimRangeData>();

	private Dictionary<uint, CinemachineSmoothPath> JBBKNLGMDLM = new Dictionary<uint, CinemachineSmoothPath>();

	private List<DPDLFJPGOEA> HJNKGGFBLEO = new List<DPDLFJPGOEA>();

	private Dictionary<uint, GLMOCAAGKNH> GOOABBMGILF = new Dictionary<uint, GLMOCAAGKNH>();

	private Dictionary<uint, HNPPBHHFKFE> DDENBAKEDDA = new Dictionary<uint, HNPPBHHFKFE>();

	public Dictionary<uint, uint> HCIHIJMAFGE = new Dictionary<uint, uint>();

	public static bool BOLADDIJCOF = true;

	public static List<uint> OGOMMMIFJEI = new List<uint>();

	private HNPPBHHFKFE FALJHBLCCPF(HNPPBHHFKFE PBNDLCFPLGE, bool NIBCFIJMEDJ = false)
	{
		if (PBNDLCFPLGE == null)
		{
			return null;
		}
		uint num = 0u;
		foreach (KeyValuePair<uint, uint> item in PBNDLCFPLGE.OMFBJEJOLEN)
		{
			if (NIBCFIJMEDJ)
			{
				HNPPBHHFKFE dataById = LKPKEOCIFAI.IMNIMPJPOCE.GetDataById(item.Key);
				if (dataById == null || dataById.ENJFAHGNLKK == 0)
				{
					continue;
				}
			}
			num += item.Value;
		}
		uint num2 = (uint)UnityEngine.Random.Range(0f, num);
		uint num3 = 0u;
		uint num4 = 0u;
		foreach (KeyValuePair<uint, uint> item2 in PBNDLCFPLGE.OMFBJEJOLEN)
		{
			if (NIBCFIJMEDJ)
			{
				HNPPBHHFKFE dataById2 = LKPKEOCIFAI.IMNIMPJPOCE.GetDataById(item2.Key);
				if (dataById2 == null || dataById2.ENJFAHGNLKK == 0)
				{
					continue;
				}
			}
			num3 += item2.Value;
			if (num2 < num3)
			{
				num4 = item2.Key;
				break;
			}
		}
		if (num4 != 0)
		{
			HNPPBHHFKFE dataById3 = LKPKEOCIFAI.IMNIMPJPOCE.GetDataById(num4);
			if (dataById3 == null)
			{
				LoggerHelper.Error($"策划配置错误，actionId:{num4}在配置LobbyActionList中找不到");
			}
			return dataById3;
		}
		return null;
	}

	public void FAGHHFMMNLH()
	{
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.GBMLOPPDCKN += GBMLOPPDCKN;
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.MLFDDCJFJMM += MLFDDCJFJMM;
		Singleton<MessageSystemEx>.Instance.AddListener(BEPKGMHGKDF.PartyNodeUpdate, NNALDHBMEGJ);
		DMOEBOMNCGI = new GameObject("[LobbyCompoundAnimPath]");
		DMOEBOMNCGI.transform.SetParent(MonoSingleton<LobbyHelper>.IMEHFOJFKKB.transform);
		IFJAEFKKJOB();
		JAJBPKJDKGG();
		JDFIIMCKHFM();
	}

	public void JKBCFMHJEBC(GPDCPOHFKPD BNJHMPKLOAL, out HNPPBHHFKFE JJCCBOMLIHD)
	{
		JJCCBOMLIHD = null;
		if (BNJHMPKLOAL != null && BNJHMPKLOAL.PNABJLJHOHJ != null && BNJHMPKLOAL.EBCMAMLOPAA != null)
		{
			HNPPBHHFKFE hNPPBHHFKFE = FALJHBLCCPF(BNJHMPKLOAL.EBCMAMLOPAA);
			if (hNPPBHHFKFE == null)
			{
				hNPPBHHFKFE = BNJHMPKLOAL.EBCMAMLOPAA;
			}
			JJCCBOMLIHD = hNPPBHHFKFE;
		}
	}

	private void MLFDDCJFJMM(uint FGGOFDJBDKM, bool MJGPOGGHDLM)
	{
		GOOABBMGILF.Remove(FGGOFDJBDKM);
	}

	public HashSet<HNPPBHHFKFE> AOCGMGMHNJF(HNPPBHHFKFE PBNDLCFPLGE)
	{
		HashSet<HNPPBHHFKFE> hashSet = new HashSet<HNPPBHHFKFE>();
		if (PBNDLCFPLGE == null)
		{
			return hashSet;
		}
		Queue<HNPPBHHFKFE> queue = new Queue<HNPPBHHFKFE>();
		queue.Enqueue(PBNDLCFPLGE);
		while (queue.Count > 0)
		{
			HNPPBHHFKFE hNPPBHHFKFE = queue.Dequeue();
			if (hashSet.Contains(hNPPBHHFKFE))
			{
				continue;
			}
			hashSet.Add(hNPPBHHFKFE);
			foreach (KeyValuePair<uint, uint> item in hNPPBHHFKFE.OMFBJEJOLEN)
			{
				HNPPBHHFKFE dataById = LKPKEOCIFAI.IMNIMPJPOCE.GetDataById(item.Key);
				if (dataById != null)
				{
					queue.Enqueue(dataById);
				}
			}
		}
		return hashSet;
	}

	public void PAMKELKLEMJ(GPDCPOHFKPD BNJHMPKLOAL)
	{
		if (BNJHMPKLOAL == null || BNJHMPKLOAL.CJGMPBIJDOL == BMBAMAFMGMP.Path || BNJHMPKLOAL.CJGMPBIJDOL == BMBAMAFMGMP.IdleAnim || !GOOABBMGILF.TryGetValue(BNJHMPKLOAL.IDCDOBMGOKG, out var value) || !value.AEOAJPPINBK.TryGetValue(BNJHMPKLOAL.GHOANJEJADK, out var value2))
		{
			return;
		}
		PAMKELKLEMJ(BNJHMPKLOAL, value2.PNABJLJHOHJ, value2.EBCMAMLOPAA);
		if (BNJHMPKLOAL.CJGMPBIJDOL != BMBAMAFMGMP.IdleAnim || !(BNJHMPKLOAL.DJCLJPCHIPH != null) || !value.NFEKHPIMGLG.TryGetValue(value2.PNABJLJHOHJ, out var value3))
		{
			return;
		}
		foreach (uint item in value3)
		{
			if (item != BNJHMPKLOAL.GHOANJEJADK)
			{
				GPDCPOHFKPD gPDCPOHFKPD = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.GunModelManager.DEEDIMPHIBA(item);
				if (gPDCPOHFKPD != null && gPDCPOHFKPD.CJGMPBIJDOL == BMBAMAFMGMP.IdleAnim && gPDCPOHFKPD.DJCLJPCHIPH != null)
				{
					double time = gPDCPOHFKPD.DJCLJPCHIPH.time;
					BNJHMPKLOAL.DJCLJPCHIPH.time = time + (double)Time.deltaTime;
					break;
				}
			}
		}
	}

	public bool JOJMBPMNEON(uint FGGOFDJBDKM, uint GLMHFKJLMDP, out JNBNFCGDENC PPNNPBHKKAC)
	{
		PPNNPBHKKAC = null;
		if (!BOLADDIJCOF)
		{
			return false;
		}
		if (GOOABBMGILF.TryGetValue(FGGOFDJBDKM, out var value) && value.AEOAJPPINBK.TryGetValue(GLMHFKJLMDP, out PPNNPBHKKAC))
		{
			if (value.NFEKHPIMGLG.TryGetValue(PPNNPBHKKAC.PNABJLJHOHJ, out var value2))
			{
				foreach (uint item in value2)
				{
					if (item != GLMHFKJLMDP && !LIEECPCAALO(FGGOFDJBDKM, item))
					{
						return false;
					}
				}
			}
			if (LIEECPCAALO(FGGOFDJBDKM, GLMHFKJLMDP))
			{
				return true;
			}
		}
		return false;
	}

	public static void KODCLKONLGO(Dictionary<uint, CompoundAnimRangeData> AEHOBKJIEPP)
	{
		try
		{
			string directoryName = Path.GetDirectoryName(HMMEFHPFLOB);
			if (!Directory.Exists(directoryName))
			{
				Directory.CreateDirectory(directoryName);
			}
			List<CompoundAnimRangeData> list = new List<CompoundAnimRangeData>();
			foreach (KeyValuePair<uint, CompoundAnimRangeData> item in AEHOBKJIEPP)
			{
				list.Add(item.Value);
			}
			string contents = JsonUtility.ToJson(new SerializationWrapper<List<CompoundAnimRangeData>>(list), prettyPrint: true);
			File.WriteAllText(HMMEFHPFLOB, contents);
		}
		catch (Exception ex)
		{
			LoggerHelper.Error("Failed to write data: " + ex.Message);
		}
	}

	private void CLCDIOOEFCB(uint FGGOFDJBDKM)
	{
		GOOABBMGILF.set_Item(FGGOFDJBDKM, new GLMOCAAGKNH());
		List<DPDLFJPGOEA> list = new List<DPDLFJPGOEA>();
		GLMOCAAGKNH gLMOCAAGKNH = GOOABBMGILF.get_Item(FGGOFDJBDKM);
		HashSet<uint> hashSet = new HashSet<uint>();
		if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.curThemeMode == LINLGPJHBJL.Normal)
		{
			foreach (DPDLFJPGOEA item in HJNKGGFBLEO)
			{
				list.Add(item);
			}
			if (Singleton<FHBNACNALEO>.Instance.LDJPCIHIOFH.TryGetValue(FGGOFDJBDKM, out var value))
			{
				foreach (KeyValuePair<uint, BIEKJCNGBCH> item2 in value.IHGCCNLODPF)
				{
					uint num = item2.Value.EOICOPLMKAL.OMPKIALFHKL;
					if (!MonoSingleton<LobbyHelper>.IMEHFOJFKKB.EventManager.AGGJONELHOE(num))
					{
						hashSet.Add(num);
					}
				}
			}
		}
		else if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.curThemeMode == LINLGPJHBJL.Party)
		{
			List<KGMCKCGNLHH> list2 = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.PartyManager.BJEIKPKFIPD();
			if (list2 == null || list2.Count <= 0)
			{
				return;
			}
			KGMCKCGNLHH kGMCKCGNLHH = ((list2.Count > 0) ? list2.get_Item(0) : null);
			if (kGMCKCGNLHH != null)
			{
				HashSet<uint> hashSet2 = kGMCKCGNLHH.CNLMPCFIHMD.FEKELJGDPOM.ToHashSet();
				foreach (DPDLFJPGOEA item3 in HJNKGGFBLEO)
				{
					if (hashSet2.Contains(item3.NEFLNFPCDFO))
					{
						list.Add(item3);
					}
				}
				foreach (uint item4 in kGMCKCGNLHH.CNLMPCFIHMD.KHNMMFIMMGG)
				{
					hashSet.Add(item4);
				}
			}
		}
		List<uint> list3 = Singleton<FHBNACNALEO>.Instance.JINMKMDDMJD(FGGOFDJBDKM);
		for (int num2 = list3.Count - 1; num2 >= 0; num2--)
		{
			HCDKOANBACH CS_0024_003C_003E8__locals7 = new HCDKOANBACH();
			CS_0024_003C_003E8__locals7.outfitActionData = LKPKEOCIFAI.INDBBDHFKEL.GetDataById(list3.get_Item(num2));
			if (CS_0024_003C_003E8__locals7.outfitActionData != null)
			{
				DPDLFJPGOEA dPDLFJPGOEA = list.Find((DPDLFJPGOEA i) => i.NEFLNFPCDFO == CS_0024_003C_003E8__locals7.outfitActionData.DLPENACKIEB);
				if (dPDLFJPGOEA != null)
				{
					list.Remove(dPDLFJPGOEA);
					list.Insert(0, dPDLFJPGOEA);
				}
			}
		}
		LIOOPNOGBFM CS_0024_003C_003E8__locals8 = new LIOOPNOGBFM();
		CS_0024_003C_003E8__locals8.index = OGOMMMIFJEI.Count - 1;
		while (CS_0024_003C_003E8__locals8.index >= 0)
		{
			DPDLFJPGOEA dPDLFJPGOEA2 = list.Find((DPDLFJPGOEA i) => i.NEFLNFPCDFO == OGOMMMIFJEI.get_Item(CS_0024_003C_003E8__locals8.index));
			if (dPDLFJPGOEA2 != null)
			{
				list.Remove(dPDLFJPGOEA2);
				list.Insert(0, dPDLFJPGOEA2);
			}
			CS_0024_003C_003E8__locals8.index--;
		}
		foreach (DPDLFJPGOEA item5 in list)
		{
			if (item5.FDDMBOMMIPI != FGGOFDJBDKM || (item5.ECLELPKIONA != 0 && gLMOCAAGKNH.CMCABCCPHPD.Contains(item5.ECLELPKIONA)))
			{
				continue;
			}
			HashSet<uint> hashSet3 = new HashSet<uint>();
			if (item5.ECLELPKIONA != 0)
			{
				COFGEIDIHDM dataById = LKPKEOCIFAI.GGFPMBMHBNG.GetDataById(item5.ECLELPKIONA);
				if (dataById != null)
				{
					hashSet3.AddRange(dataById.FHPEIBHNCNJ);
					hashSet3.AddRange(dataById.ODKPJDPIGOE);
					bool flag = false;
					foreach (uint item6 in hashSet3)
					{
						CompoundAnimRangeData compoundAnimRangeData = HOPMICBICOJ(item6);
						if (compoundAnimRangeData != null)
						{
							if (gLMOCAAGKNH.DEMFPNFFKAP.Contains(item6))
							{
								flag = true;
								break;
							}
							if (compoundAnimRangeData.conflictIds != null && compoundAnimRangeData.conflictIds.Intersect(gLMOCAAGKNH.DEMFPNFFKAP).Any())
							{
								flag = true;
								break;
							}
						}
					}
					if (flag)
					{
						continue;
					}
				}
			}
			HashSet<uint> hashSet4 = new HashSet<uint>();
			if (item5.EHEMNOHPNOM == 1)
			{
				string[] array = item5.KOPEKKOAHAD.Split(',');
				for (int num3 = 0; num3 < array.Length; num3++)
				{
					if (uint.TryParse(array[num3], out var result) && !gLMOCAAGKNH.DDANPMAOFIE.Contains(result) && hashSet.Contains(result))
					{
						hashSet4.Add(result);
					}
				}
			}
			else if (item5.EHEMNOHPNOM == 2)
			{
				HashSet<uint> hashSet5 = new HashSet<uint>();
				string[] array = item5.KOPEKKOAHAD.Split(',');
				for (int num3 = 0; num3 < array.Length; num3++)
				{
					if (uint.TryParse(array[num3], out var result2) && !gLMOCAAGKNH.DDANPMAOFIE.Contains(result2) && hashSet.Contains(result2))
					{
						hashSet5.Add(result2);
					}
				}
				for (int num4 = 0; num4 < item5.GGJLKLIECAM; num4++)
				{
					if (hashSet5.Count == 0)
					{
						break;
					}
					int index = UnityEngine.Random.Range(0, hashSet5.Count);
					hashSet4.Add(hashSet5.ElementAt(index));
					hashSet5.Remove(hashSet5.ElementAt(index));
				}
			}
			else if (item5.EHEMNOHPNOM == 3)
			{
				string[] array = item5.KOPEKKOAHAD.Split(';');
				foreach (string obj in array)
				{
					HashSet<uint> hashSet6 = new HashSet<uint>();
					string[] array2 = obj.Split(',');
					for (int num5 = 0; num5 < array2.Length; num5++)
					{
						if (uint.TryParse(array2[num5], out var result3) && !gLMOCAAGKNH.DDANPMAOFIE.Contains(result3) && !hashSet4.Contains(result3) && hashSet.Contains(result3))
						{
							hashSet6.Add(result3);
						}
					}
					if (hashSet6.Count > 0)
					{
						int index2 = UnityEngine.Random.Range(0, hashSet6.Count);
						hashSet4.Add(hashSet6.ElementAt(index2));
					}
				}
			}
			if (hashSet4.Count != item5.GGJLKLIECAM)
			{
				continue;
			}
			List<List<uint>> list4 = new List<List<uint>>();
			string[] array3 = item5.AEFGIBDDDPM.Split(';');
			for (int num6 = 0; num6 < array3.Length; num6++)
			{
				list4.Add(new List<uint>());
				string[] array = array3[num6].Split(',');
				for (int num3 = 0; num3 < array.Length; num3++)
				{
					if (uint.TryParse(array[num3], out var result4))
					{
						list4.get_Item(num6).Add(result4);
					}
				}
			}
			HashSet<uint> hashSet7 = new HashSet<uint>();
			bool flag2 = false;
			int num7 = -1;
			foreach (uint item7 in hashSet4)
			{
				num7++;
				if (num7 >= list4.Count)
				{
					continue;
				}
				if (item5.GGJLKLIECAM == 1)
				{
					uint num8 = item5.NFNNCOGKONI;
					if (num8 != 0 && Singleton<FHBNACNALEO>.Instance.PHJMIMBMIEN(item7).Item1 != num8)
					{
						flag2 = true;
						break;
					}
				}
				List<uint> list5 = list4.get_Item(num7);
				HNPPBHHFKFE hNPPBHHFKFE = null;
				if (DDENBAKEDDA.TryGetValue(item7, out var value2))
				{
					if (value2 != null && list5.Contains(value2.NEFLNFPCDFO) && MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FurnitureMgr.HBEJLFBHLGG(value2.ENJFAHGNLKK))
					{
						hNPPBHHFKFE = FALJHBLCCPF(value2, NIBCFIJMEDJ: true) ?? value2;
					}
					else
					{
						DDENBAKEDDA.Remove(item7);
					}
				}
				if (hNPPBHHFKFE == null)
				{
					uint num9 = 0u;
					List<HNPPBHHFKFE> list6 = new List<HNPPBHHFKFE>();
					foreach (uint item8 in list5)
					{
						HNPPBHHFKFE dataById2 = LKPKEOCIFAI.IMNIMPJPOCE.GetDataById(item8);
						if (dataById2 != null && dataById2.ENJFAHGNLKK != 0 && MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FurnitureMgr.HBEJLFBHLGG(dataById2.ENJFAHGNLKK))
						{
							num9 += dataById2.AALAAOMHFKJ;
							list6.Add(dataById2);
						}
					}
					uint num10 = (uint)UnityEngine.Random.Range(0f, num9);
					uint num11 = 0u;
					HNPPBHHFKFE hNPPBHHFKFE2 = null;
					foreach (HNPPBHHFKFE item9 in list6)
					{
						num11 += item9.AALAAOMHFKJ;
						if (num10 < num11)
						{
							hNPPBHHFKFE2 = item9;
							break;
						}
					}
					if (hNPPBHHFKFE2 != null)
					{
						hNPPBHHFKFE = hNPPBHHFKFE2;
					}
				}
				if (hNPPBHHFKFE != null)
				{
					gLMOCAAGKNH.AEOAJPPINBK.set_Item(item7, new JNBNFCGDENC(item7, item5, hNPPBHHFKFE));
					foreach (HNPPBHHFKFE item10 in AOCGMGMHNJF(hNPPBHHFKFE))
					{
						hashSet7.Add(item10.ENJFAHGNLKK);
					}
					continue;
				}
				flag2 = true;
				break;
			}
			if (flag2)
			{
				foreach (uint item11 in hashSet4)
				{
					gLMOCAAGKNH.AEOAJPPINBK.Remove(item11);
				}
				continue;
			}
			bool flag3 = false;
			uint num12 = 0u;
			foreach (KeyValuePair<uint, HashSet<uint>> item12 in gLMOCAAGKNH.KJPLNHFEEGD)
			{
				if (item12.Value.Intersect(hashSet7).Any())
				{
					flag3 = true;
					num12 = item12.Key;
					break;
				}
			}
			if (flag3)
			{
				foreach (uint item13 in hashSet4)
				{
					gLMOCAAGKNH.AEOAJPPINBK.Remove(item13);
				}
				LoggerHelper.Info($"当前人形锚点位和之前的人形锚点位一致导致冲突，不能触发整个复合动作，curCompositeActionId：{item5.NEFLNFPCDFO}，conflictCompositeActionId：{num12}");
				continue;
			}
			if (item5.ECLELPKIONA != 0)
			{
				gLMOCAAGKNH.CMCABCCPHPD.Add(item5.ECLELPKIONA);
			}
			gLMOCAAGKNH.DEMFPNFFKAP.AddRange(hashSet3);
			gLMOCAAGKNH.KJPLNHFEEGD.set_Item(item5.NEFLNFPCDFO, hashSet7);
			gLMOCAAGKNH.DDANPMAOFIE.AddRange(hashSet4);
		}
		foreach (KeyValuePair<uint, JNBNFCGDENC> item14 in gLMOCAAGKNH.AEOAJPPINBK)
		{
			if (!gLMOCAAGKNH.NFEKHPIMGLG.TryGetValue(item14.Value.PNABJLJHOHJ, out var value3))
			{
				value3 = new HashSet<uint>();
				gLMOCAAGKNH.NFEKHPIMGLG.set_Item(item14.Value.PNABJLJHOHJ, value3);
			}
			value3.Add(item14.Key);
		}
		Dictionary<uint, JNBNFCGDENC>.KeyCollection keys = GOOABBMGILF.get_Item(FGGOFDJBDKM).AEOAJPPINBK.Keys;
		LoggerHelper.Info(string.Format("{0} 房间能触发复合动作的人形:{1}", FGGOFDJBDKM, string.Join(",", keys)));
	}

	public CinemachineSmoothPath NOGCAMAGOOJ(uint AGPOBHPNDFI)
	{
		if (JBBKNLGMDLM.TryGetValue(AGPOBHPNDFI, out var value))
		{
			return value;
		}
		return null;
	}

	private void JAJBPKJDKGG()
	{
		foreach (KeyValuePair<uint, CompoundAnimRangeData> item in OFNIFBIFKNO)
		{
			GameObject gameObject = item.Value.CKFBPICHJPB();
			if (!(gameObject == null))
			{
				gameObject.transform.SetParent(DMOEBOMNCGI.transform);
				CinemachineSmoothPath component = gameObject.GetComponent<CinemachineSmoothPath>();
				if (component == null)
				{
					LoggerHelper.Error("CinemachineSmoothPath is null,id:" + item.Key);
				}
				JBBKNLGMDLM.set_Item(item.Value.id, component);
			}
		}
	}

	public void MHEEICBDOEE()
	{
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.GBMLOPPDCKN -= GBMLOPPDCKN;
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.MLFDDCJFJMM -= MLFDDCJFJMM;
		Singleton<MessageSystemEx>.Instance.RemoveListener(BEPKGMHGKDF.PartyNodeUpdate, NNALDHBMEGJ);
		foreach (KeyValuePair<uint, CinemachineSmoothPath> item in JBBKNLGMDLM)
		{
			if (item.Value != null)
			{
				Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(item.Value.gameObject);
			}
		}
	}

	private void NNALDHBMEGJ(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.curThemeMode == LINLGPJHBJL.Party)
		{
			uint num = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.EEIEEAHLPLH;
			if (num != 0)
			{
				CLCDIOOEFCB(num);
			}
		}
	}

	public void LNIEDALEFHN(GPDCPOHFKPD BNJHMPKLOAL)
	{
		if (GOOABBMGILF.TryGetValue(BNJHMPKLOAL.IDCDOBMGOKG, out var value) && value.AEOAJPPINBK.TryGetValue(BNJHMPKLOAL.GHOANJEJADK, out var value2))
		{
			PAMKELKLEMJ(BNJHMPKLOAL, value2.PNABJLJHOHJ, value2.EBCMAMLOPAA);
		}
	}

	public void FNDDOBDAFCA(GPDCPOHFKPD BNJHMPKLOAL, out HNPPBHHFKFE JJCCBOMLIHD)
	{
		JKBCFMHJEBC(BNJHMPKLOAL, out JJCCBOMLIHD);
		if (GOOABBMGILF.TryGetValue(BNJHMPKLOAL.IDCDOBMGOKG, out var value) && value.AEOAJPPINBK.TryGetValue(BNJHMPKLOAL.GHOANJEJADK, out var value2))
		{
			value2.EBCMAMLOPAA = JJCCBOMLIHD;
		}
	}

	private void JDFIIMCKHFM()
	{
		LKPKEOCIFAI.OOMDBPOMENE.ForcePreLoadAll();
		List<DPDLFJPGOEA> list = LKPKEOCIFAI.OOMDBPOMENE.GetList();
		uint num = 0u;
		foreach (DPDLFJPGOEA item in list)
		{
			num += item.HKBKMKOIBMD;
		}
		HJNKGGFBLEO.Clear();
		List<DPDLFJPGOEA> list2 = new List<DPDLFJPGOEA>(list);
		uint num2 = num;
		System.Random random = new System.Random();
		while (list2.Count > 0)
		{
			uint num3 = (uint)random.Next((int)num2);
			uint num4 = 0u;
			DPDLFJPGOEA dPDLFJPGOEA = null;
			foreach (DPDLFJPGOEA item2 in list2)
			{
				num4 += item2.HKBKMKOIBMD;
				if (num3 < num4)
				{
					dPDLFJPGOEA = item2;
					break;
				}
			}
			if (dPDLFJPGOEA != null)
			{
				HJNKGGFBLEO.Add(dPDLFJPGOEA);
				list2.Remove(dPDLFJPGOEA);
				num2 -= dPDLFJPGOEA.HKBKMKOIBMD;
			}
		}
		HJNKGGFBLEO.Sort((DPDLFJPGOEA a, DPDLFJPGOEA b) =>
		{
			if (a.NFNNCOGKONI != 0 && b.NFNNCOGKONI == 0)
			{
				return -1;
			}
			return (a.NFNNCOGKONI == 0 && b.NFNNCOGKONI != 0) ? 1 : 0;
		});
	}

	private void GBMLOPPDCKN(uint FGGOFDJBDKM, bool NMKBPEICFOB)
	{
		if (NMKBPEICFOB)
		{
			CDMLJHMPLAB(FGGOFDJBDKM);
		}
	}

	public void NOJLCLCPLDA()
	{
		if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.EEIEEAHLPLH != 0)
		{
			List<uint> list = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.MIPIGJNHMBK();
			for (int i = 0; i < list.Count; i++)
			{
				CDMLJHMPLAB(list.get_Item(i));
			}
		}
	}

	private void CDMLJHMPLAB(uint FGGOFDJBDKM)
	{
		CLCDIOOEFCB(FGGOFDJBDKM);
		Singleton<FHBNACNALEO>.Instance.HFEGHOGLAGF(FGGOFDJBDKM);
	}

	private void IFJAEFKKJOB()
	{
		try
		{
			TextAsset textAsset = Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<TextAsset>(HMMEFHPFLOB);
			SerializationWrapper<List<CompoundAnimRangeData>> serializationWrapper = JsonUtility.FromJson<SerializationWrapper<List<CompoundAnimRangeData>>>(textAsset.text);
			OFNIFBIFKNO.Clear();
			foreach (CompoundAnimRangeData datum in serializationWrapper.data)
			{
				if (!OFNIFBIFKNO.ContainsKey(datum.id))
				{
					OFNIFBIFKNO.Add(datum.id, datum);
				}
				else
				{
					LoggerHelper.Error("重复的CompoundAnimRangeData Id: " + datum.id);
				}
			}
			Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(textAsset);
		}
		catch (Exception ex)
		{
			LoggerHelper.Error($"Failed to read data: {ex.GetType()} - {ex.Message}");
		}
	}

	private bool LIEECPCAALO(uint FGGOFDJBDKM, uint GLMHFKJLMDP)
	{
		if (GOOABBMGILF.TryGetValue(FGGOFDJBDKM, out var value) && value.AEOAJPPINBK.TryGetValue(GLMHFKJLMDP, out var value2))
		{
			if (Singleton<FHBNACNALEO>.Instance.AJBEILIIDEP(value2.EBCMAMLOPAA.ENJFAHGNLKK))
			{
				return false;
			}
			if (Singleton<FHBNACNALEO>.Instance.MOCENJGKIPI().IndexOf(value2.EBCMAMLOPAA.ENJFAHGNLKK) > -1)
			{
				return false;
			}
			DJGINOBGDMO dataById = LKPKEOCIFAI.INDBBDHFKEL.GetDataById(value2.EBCMAMLOPAA.ENJFAHGNLKK, ignoreEmpty: true);
			if (dataById != null)
			{
				KIFAHDCJPML dataById2 = LKPKEOCIFAI.GCCFAOAADKO.GetDataById(value2.EBCMAMLOPAA.ENJFAHGNLKK);
				LEHLFIHMDPK dataById3 = LKPKEOCIFAI.AKFPNKIJMND.GetDataById(dataById2.PMCABJDFNDH);
				if (dataById3 != null)
				{
					FOGKDJMNAMG fOGKDJMNAMG = Singleton<ELCLECKEIGP>.Instance.AOIFEFKKPFO(dataById3.PKIOIDKPECP);
					if (fOGKDJMNAMG != null && fOGKDJMNAMG.GPENOCLDAFF.TryGetValue(dataById3.ONFNKGIOIAH, out var value3))
					{
						return value3 == dataById.HNIDJCFPKDO;
					}
				}
				return false;
			}
			if (value2.EBCMAMLOPAA.NHGHFOOABHC == 1 && Singleton<FHBNACNALEO>.Instance.LAIDNMAOHJJ(value2.EBCMAMLOPAA.ENJFAHGNLKK) != FGGOFDJBDKM)
			{
				LoggerHelper.Error($"请检查复合动画配置数据:{value2.PNABJLJHOHJ.NEFLNFPCDFO}/{value2.EBCMAMLOPAA.NEFLNFPCDFO}");
			}
			return true;
		}
		return false;
	}

	private void PAMKELKLEMJ(GPDCPOHFKPD BNJHMPKLOAL, DPDLFJPGOEA PNABJLJHOHJ, HNPPBHHFKFE EBCMAMLOPAA)
	{
		BNJHMPKLOAL.PAMKELKLEMJ(PNABJLJHOHJ, EBCMAMLOPAA);
		HCIHIJMAFGE.set_Item(PNABJLJHOHJ.NEFLNFPCDFO, DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD());
		DDENBAKEDDA.set_Item(BNJHMPKLOAL.GHOANJEJADK, EBCMAMLOPAA);
	}

	public CompoundAnimRangeData HOPMICBICOJ(uint IHCHOJFOAAJ)
	{
		if (OFNIFBIFKNO.TryGetValue(IHCHOJFOAAJ, out var value))
		{
			return value;
		}
		return null;
	}
}
