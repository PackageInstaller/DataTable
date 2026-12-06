using System.Collections.Generic;
using CommonFrameWork;
using GF2.Message;
using Google.Protobuf.Collections;
using Playstation.SDKBridge;
using UnityEngine;

public class CHPNENJNDLM : Singleton<CHPNENJNDLM>
{
	public enum KMOIADMPCAD
	{
		SimEx = 1,
		PastActivity = 2,
		DirectionalRefinement = 3,
		TimeActivity = 4,
		LobbyEntrance = 5,
		DarkZoneEntrance = 6,
		ChangeBackground = 7,
		Friend = 8,
		Formation = 9,
		Guild = 10,
		Afk = 11,
		Archives = 12,
		Checkin = 13,
		OutfitCollection = 14,
		GundetailWeaponpart = 15,
		WeaponSkin = 16,
		ActivityReset = 17,
		ChrPowerUpSetTalentItem = 18,
		Pattern = 19,
		ControlRoom = 20,
		Jump = 501,
		Banner = 502,
		Announcement = 503,
		GachaStore = 504,
		QuestStore = 505,
		BattleSettingKeyboard = 506
	}

	private Dictionary<uint, uint> MJADOBIAHFF;

	private HashSet<uint> GLBPCMHNNKL = new HashSet<uint>();

	private bool MONIHBHMEGP;

	private uint KKCNLMKOIEF;

	public void LPGHBBNLIFA()
	{
		if (KBEBLHEANKM.JMCMDBIOGOP())
		{
			Singleton<MessageSystemEx>.Instance.AddListener(6000u, KEAAKOABPKC);
			Singleton<MessageSystemEx>.Instance.AddListener(6001u, AFNFGDEDMIL);
			Singleton<MessageSystemEx>.Instance.AddListener(1174u, NELJOIFHACN);
			Singleton<MessageSystemEx>.Instance.AddListener(1175u, OMJACDEGMBO);
			Singleton<MessageSystemEx>.Instance.AddListener(35012u, DBALFBBCPMC);
		}
	}

	public void BCFPBHNMAOC()
	{
		if (KBEBLHEANKM.JMCMDBIOGOP())
		{
			Singleton<MessageSystemEx>.Instance.RemoveListener(6000u, KEAAKOABPKC);
			Singleton<MessageSystemEx>.Instance.RemoveListener(6001u, AFNFGDEDMIL);
			Singleton<MessageSystemEx>.Instance.RemoveListener(1174u, NELJOIFHACN);
			Singleton<MessageSystemEx>.Instance.RemoveListener(1175u, OMJACDEGMBO);
			Singleton<MessageSystemEx>.Instance.RemoveListener(35012u, DBALFBBCPMC);
		}
	}

	public static bool ENABDBIBJFH(uint NLINMCGAIDH)
	{
		if (NLINMCGAIDH == 23000 && !CPPBOAMPKCK(KMOIADMPCAD.Friend))
		{
			return false;
		}
		if (NLINMCGAIDH == 19000 && !CPPBOAMPKCK(KMOIADMPCAD.Guild))
		{
			return false;
		}
		if (NLINMCGAIDH == 41002 && !CPPBOAMPKCK(KMOIADMPCAD.Formation))
		{
			return false;
		}
		if (NLINMCGAIDH == 26002 && !CPPBOAMPKCK(KMOIADMPCAD.Checkin))
		{
			return false;
		}
		if (NLINMCGAIDH == 45001 && !CPPBOAMPKCK(KMOIADMPCAD.OutfitCollection))
		{
			return false;
		}
		if (NLINMCGAIDH == 44001 && !CPPBOAMPKCK(KMOIADMPCAD.LobbyEntrance))
		{
			return false;
		}
		if (NLINMCGAIDH == 20000 && !CPPBOAMPKCK(KMOIADMPCAD.Archives))
		{
			return false;
		}
		return true;
	}

	private void ABJBJKEGOOL()
	{
		if (!KBEBLHEANKM.JMCMDBIOGOP())
		{
			return;
		}
		if (MJADOBIAHFF == null)
		{
			MJADOBIAHFF = new Dictionary<uint, uint>();
			RepeatedField<uint> repeatedField = LKPKEOCIFAI.KDIAAJEAMFE.GetDataById(1L).BJHIGAPDGBP;
			if (repeatedField != null)
			{
				for (int i = 0; i < repeatedField.Count; i++)
				{
					AAINJJBBNDM dataById = LKPKEOCIFAI.HGMFFMCAHOO.GetDataById(repeatedField[i]);
					if (dataById != null && dataById.LLCFCPHDLLG == 1 && !MJADOBIAHFF.ContainsKey(dataById.MGKMNPILIHJ))
					{
						MJADOBIAHFF.Add(dataById.EKHBJHLEMNL, repeatedField[i]);
					}
				}
			}
		}
		if (MONIHBHMEGP)
		{
			return;
		}
		PlaystationSDKBridge.IMEHFOJFKKB.MFJEFFFGBJB();
		List<string> list = new List<string>();
		RepeatedField<uint> repeatedField2 = LKPKEOCIFAI.KDIAAJEAMFE.GetDataById(1L).BJHIGAPDGBP;
		if (repeatedField2 != null)
		{
			for (int j = 0; j < repeatedField2.Count; j++)
			{
				AAINJJBBNDM dataById2 = LKPKEOCIFAI.HGMFFMCAHOO.GetDataById(repeatedField2[j]);
				if (dataById2 != null && dataById2.LLCFCPHDLLG == 1)
				{
					list.Add($"Chapter-{dataById2}");
				}
			}
		}
		PlaystationSDKBridge.IMEHFOJFKKB.GFECKLCKGPD(list.ToArray());
		MONIHBHMEGP = true;
	}

	private void AFNFGDEDMIL(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (!KBEBLHEANKM.JMCMDBIOGOP() || LKPKEOCIFAI.AAGNHJKFOAB == null)
		{
			return;
		}
		List<FIIOJIMHAEK> list = LKPKEOCIFAI.AAGNHJKFOAB.GetList();
		for (int i = 0; i < list.Count; i++)
		{
			FIIOJIMHAEK fIIOJIMHAEK = list.get_Item(i);
			if (fIIOJIMHAEK != null)
			{
				string text = fIIOJIMHAEK.BPKEFJPENKB;
				uint num = Singleton<MGBNOPPFPEK>.Instance.CFGCPCKAMNN(fIIOJIMHAEK.IHCHOJFOAAJ);
				Debug.Log($"发送成就事件 {fIIOJIMHAEK.IHCHOJFOAAJ} - {num}. ");
				if (!MFOJJCADFLK.FNGCCMMKDEK(text) && num != 0)
				{
					PlaystationSDKBridge.IMEHFOJFKKB.DIMGGLNGCPF(text, num);
				}
			}
		}
	}

	private void OACBALCPCCP()
	{
		if (!KBEBLHEANKM.JMCMDBIOGOP())
		{
			return;
		}
		uint num = 0u;
		RepeatedField<uint> repeatedField = LKPKEOCIFAI.KDIAAJEAMFE.GetDataById(1L).BJHIGAPDGBP;
		if (repeatedField != null)
		{
			for (int i = 0; i < repeatedField.Count; i++)
			{
				if (!Singleton<ANLAMDLLMCM>.Instance.KODODJLEEBG(repeatedField[i]))
				{
					num = repeatedField[i];
					break;
				}
			}
		}
		if (num != 0 && num != KKCNLMKOIEF)
		{
			KKCNLMKOIEF = num;
			PlaystationSDKBridge.IMEHFOJFKKB.JDFKFEIJMHO($"Chapter-{KKCNLMKOIEF}");
		}
	}

	public static bool CPPBOAMPKCK(KMOIADMPCAD EPCOOECJFFH)
	{
		if (KBEBLHEANKM.JMCMDBIOGOP())
		{
			if (!CFHBIDFKCHO(EPCOOECJFFH))
			{
				return false;
			}
			LAKABJMAAGG dataById = LKPKEOCIFAI.NDDBEAMPBJP.GetDataById((uint)EPCOOECJFFH);
			if (dataById == null)
			{
				return true;
			}
			return dataById.IJGFEIPLPLK == 1;
		}
		return true;
	}

	private void KEAAKOABPKC(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (!KBEBLHEANKM.JMCMDBIOGOP() || DKMPBDOFJNA == null || !(DKMPBDOFJNA.PGLIFEADPLM is uint) || !(DKMPBDOFJNA.NGKDJOAJPGD is uint) || LKPKEOCIFAI.AAGNHJKFOAB == null)
		{
			return;
		}
		uint num = (uint)DKMPBDOFJNA.PGLIFEADPLM;
		if (DKMPBDOFJNA.NGKDJOAJPGD == null)
		{
			return;
		}
		uint num2 = (uint)DKMPBDOFJNA.NGKDJOAJPGD;
		if (num != 1)
		{
			return;
		}
		FIIOJIMHAEK dataById = LKPKEOCIFAI.AAGNHJKFOAB.GetDataById(num2, ignoreEmpty: true);
		if (dataById != null)
		{
			string text = dataById.BPKEFJPENKB;
			uint num3 = Singleton<MGBNOPPFPEK>.Instance.CFGCPCKAMNN(dataById.IHCHOJFOAAJ);
			Debug.Log($"发送成就事件 {dataById.IHCHOJFOAAJ} - {num3}. ");
			if (!MFOJJCADFLK.FNGCCMMKDEK(text) && num3 != 0)
			{
				PlaystationSDKBridge.IMEHFOJFKKB.DIMGGLNGCPF(text, num3);
			}
		}
	}

	private void OMJACDEGMBO(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (!KBEBLHEANKM.JMCMDBIOGOP() || DKMPBDOFJNA == null || DKMPBDOFJNA.PGLIFEADPLM == null || !(DKMPBDOFJNA.PGLIFEADPLM is BNJJPIHDBEO bNJJPIHDBEO))
		{
			return;
		}
		ABJBJKEGOOL();
		uint value = 0u;
		if (bNJJPIHDBEO != null)
		{
			uint num = bNJJPIHDBEO.GICFPAGICGE;
			AKDKJKAILNF dataById = LKPKEOCIFAI.AIPELNJKMBO.GetDataById(num, ignoreEmpty: true);
			if (dataById != null)
			{
				uint key = dataById.MGKMNPILIHJ;
				if (!MJADOBIAHFF.TryGetValue(key, out value))
				{
					return;
				}
			}
		}
		if (Singleton<ANLAMDLLMCM>.Instance.KODODJLEEBG(value))
		{
			PlaystationSDKBridge.IMEHFOJFKKB.DEECHOOHOFK($"Chapter-{value}", OPOFAINEIKD.Completed);
		}
		OACBALCPCCP();
	}

	private void NELJOIFHACN(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (!KBEBLHEANKM.JMCMDBIOGOP() || DKMPBDOFJNA == null || DKMPBDOFJNA.PGLIFEADPLM == null || !(DKMPBDOFJNA.PGLIFEADPLM is ICollection<BNJJPIHDBEO> collection))
		{
			return;
		}
		ABJBJKEGOOL();
		GLBPCMHNNKL.Clear();
		foreach (BNJJPIHDBEO item in collection)
		{
			if (item == null)
			{
				continue;
			}
			uint num = item.GICFPAGICGE;
			AKDKJKAILNF dataById = LKPKEOCIFAI.AIPELNJKMBO.GetDataById(num, ignoreEmpty: true);
			if (dataById != null)
			{
				uint key = dataById.MGKMNPILIHJ;
				if (MJADOBIAHFF.TryGetValue(key, out var value))
				{
					GLBPCMHNNKL.Add(value);
				}
			}
		}
		foreach (uint item2 in GLBPCMHNNKL)
		{
			if (Singleton<ANLAMDLLMCM>.Instance.KODODJLEEBG(item2))
			{
				PlaystationSDKBridge.IMEHFOJFKKB.DEECHOOHOFK($"Chapter-{item2}", OPOFAINEIKD.Completed);
			}
		}
		OACBALCPCCP();
		GLBPCMHNNKL.Clear();
	}

	public static bool CPPBOAMPKCK(int EPCOOECJFFH)
	{
		return CPPBOAMPKCK((KMOIADMPCAD)EPCOOECJFFH);
	}

	private static bool CFHBIDFKCHO(KMOIADMPCAD EPCOOECJFFH)
	{
		return EPCOOECJFFH switch
		{
			KMOIADMPCAD.Jump => false, 
			KMOIADMPCAD.Announcement => false, 
			KMOIADMPCAD.Banner => false, 
			KMOIADMPCAD.GachaStore => false, 
			KMOIADMPCAD.QuestStore => false, 
			KMOIADMPCAD.BattleSettingKeyboard => false, 
			_ => true, 
		};
	}

	private void DBALFBBCPMC(DNJBEJGCEKM IHIJNGMLPPK)
	{
		KKCNLMKOIEF = 0u;
	}
}
