using System;
using System.Collections.Generic;
using System.Linq;
using CommonFrameWork;
using Google.Protobuf.Collections;
using UnityEngine;

public class OMJKCNPMLBH : Singleton<OMJKCNPMLBH>
{
	private class PDNBOPCCAEA
	{
		public uint OOPCDMFNNIE;

		public bool HCMBHJDHBLG;

		public ulong BJHIGAPDGBP;

		public PDNBOPCCAEA()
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

	public static string KEIFMNIEBHI = "Player_Shootspace.prefab";

	public static string HJNHHPHCHDA = "Player_Bullet.prefab";

	public static string BPPKAFPCHBO = "Monster_Bullet.prefab";

	public static string GFJAANONHPB = "drop.prefab";

	public static string HBNNLMOEPCJ = "Bomb.prefab";

	public static string HNEPIGLLHEK = "Assets/ConfigPrefab/MiniShoot/Prefabs/player/MNgame_shootspace_firelineReal.prefab";

	public static string KCALJGFEMDP = "Assets/ConfigPrefab/MiniShoot/Prefabs/Normal/DamageJumpText.prefab";

	public static int AGGGAKDJHFJ = 1;

	public static int JONKHCFJJNM = 2;

	public uint JCLGNBPDKJO = 1034u;

	public uint DBAOJAMOMGC = 101u;

	public uint MOKIPCALLAB;

	public DANBANMBJHL DFDPHAEAPJB;

	private List<PDNBOPCCAEA> BNPHAJKGABH = new List<PDNBOPCCAEA>();

	private List<PDNBOPCCAEA> IELLGHLLCDD = new List<PDNBOPCCAEA>();

	public uint AAENLLDDNON;

	private uint ODJHMFOLPOD;

	public RepeatedField<uint> DNDNKIGPCDN
	{
		get
		{
			if (MOKIPCALLAB == BMDIPEFJKEB.HALKIJFLACK)
			{
				return Singleton<BMDIPEFJKEB>.Instance.ONINMDFOHNK.DNDNKIGPCDN;
			}
			return Singleton<BDFHNBHCONP>.Instance.DNDNKIGPCDN;
		}
	}

	private void IIJGKPBLAAD(uint IHCHOJFOAAJ)
	{
		JCLGNBPDKJO = IHCHOJFOAAJ;
	}

	public List<LJPIDECHBCG> AOBHPNOJKHE()
	{
		List<LJPIDECHBCG> list = new List<LJPIDECHBCG>();
		List<EABFGOFLDAK> list2 = Singleton<LLDABKLNGOM>.Instance.GECNIGDFLJL().DBLGDPELFAF.FLAEIHHNCPF.DIKKGLMDMIN();
		for (int i = 0; i < list2.Count; i++)
		{
			if (list2.get_Item(i).JNJMGPMMKMM == PJAIJCGIBEH.Buff && !list2.get_Item(i).LNNLPNAHFGH)
			{
				LJPIDECHBCG item = HLOFELBABKB.FJAFKHJABON(list2.get_Item(i) as AIAMOKHKEJG);
				list.Add(item);
			}
		}
		return list;
	}

	public void PEFPIKNIMCM()
	{
		FDCGDMMMHNB();
		AAENLLDDNON = 0u;
		foreach (PDNBOPCCAEA item in BNPHAJKGABH)
		{
			item.HCMBHJDHBLG = false;
		}
		foreach (PDNBOPCCAEA item2 in IELLGHLLCDD)
		{
			item2.HCMBHJDHBLG = false;
		}
	}

	public List<uint> EBCPGBGNBKH()
	{
		return Singleton<LLDABKLNGOM>.Instance.GECNIGDFLJL().DBLGDPELFAF.FLAEIHHNCPF.OECJHHOLDLL();
	}

	public int FGCBOCCFIDC(uint CMIJCFHPPEM)
	{
		LKPKEOCIFAI.GFIKOJMBLOO.ForcePreLoadAll();
		for (int i = 0; i < LKPKEOCIFAI.GFIKOJMBLOO.Count; i++)
		{
			if (LKPKEOCIFAI.GFIKOJMBLOO[i].AFJABENEOGG == CMIJCFHPPEM)
			{
				return LKPKEOCIFAI.GFIKOJMBLOO[i].BJHIGAPDGBP;
			}
		}
		return 0;
	}

	public void GCOIBHGFMOC()
	{
		JCLGNBPDKJO = 0u;
		DBAOJAMOMGC = 0u;
		PEFPIKNIMCM();
	}

	public void CMOAPHLBAJD(uint IMMJDDPMPDO, uint GGBMHAALEKE, uint EBOECFBDJOD)
	{
		MOKIPCALLAB = IMMJDDPMPDO;
		DFDPHAEAPJB = LKPKEOCIFAI.NLLCGKOLKID.GetDataById(IMMJDDPMPDO);
		IIJGKPBLAAD(GGBMHAALEKE);
		EHFHBPIPCIF(EBOECFBDJOD);
		if (!CPNLJKGNMAK())
		{
			return;
		}
		Singleton<BMDIPEFJKEB>.Instance.HDMOJMJNJHN.TryGetValue(GLFPDCJGILN.GLODCKNEHJF.JKFAPOCBCEL.RankGun, out var value);
		if (value != null)
		{
			BNPHAJKGABH.Clear();
			for (int i = 0; i < value.Count; i++)
			{
				DEPHOBFOHLE dEPHOBFOHLE = value[i];
				BNPHAJKGABH.Add(new PDNBOPCCAEA
				{
					OOPCDMFNNIE = dEPHOBFOHLE.OOPCDMFNNIE,
					HCMBHJDHBLG = false,
					BJHIGAPDGBP = dEPHOBFOHLE.EEKPIJAHOFK
				});
			}
			BNPHAJKGABH = ((IEnumerable<PDNBOPCCAEA>)BNPHAJKGABH).OrderBy((Func<PDNBOPCCAEA, uint>)((PDNBOPCCAEA o) =>
			{
				if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = (nuint)/*Error near IL_0003: Stack underflow*/;
				/*Error near IL_0003: Unknown opcode: 0x77*/;
			})).ToList();
		}
		JBHMEOLFPDG dataById = LKPKEOCIFAI.EBHOKKADIEN.GetDataById(Singleton<LLDABKLNGOM>.Instance.DCMDGJBDAFI);
		if (dataById == null)
		{
			return;
		}
		IELLGHLLCDD.Clear();
		for (int num = 0; num < dataById.PCKOMINCCGN.Count; num++)
		{
			IELLGHLLCDD.Add(new PDNBOPCCAEA
			{
				OOPCDMFNNIE = dataById.PCKOMINCCGN[num],
				HCMBHJDHBLG = false
			});
		}
		IELLGHLLCDD = ((IEnumerable<PDNBOPCCAEA>)IELLGHLLCDD).OrderBy((Func<PDNBOPCCAEA, uint>)((PDNBOPCCAEA o) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = (nuint)/*Error near IL_0003: Stack underflow*/;
			/*Error near IL_0003: Unknown opcode: 0x77*/;
		})).ToList();
	}

	public bool CPNLJKGNMAK()
	{
		return MOKIPCALLAB == BMDIPEFJKEB.HALKIJFLACK;
	}

	public bool LIINLCJCKHI(int CFPDINLKEEA, out uint GLMHFKJLMDP)
	{
		GLMHFKJLMDP = 0u;
		if (!CPNLJKGNMAK())
		{
			return false;
		}
		for (int i = 0; i < BNPHAJKGABH.Count; i++)
		{
			PDNBOPCCAEA pDNBOPCCAEA = BNPHAJKGABH.get_Item(i);
			if (pDNBOPCCAEA.OOPCDMFNNIE <= CFPDINLKEEA && !pDNBOPCCAEA.HCMBHJDHBLG)
			{
				GLMHFKJLMDP = (uint)pDNBOPCCAEA.BJHIGAPDGBP;
				pDNBOPCCAEA.HCMBHJDHBLG = true;
				return true;
			}
		}
		return false;
	}

	private void EHFHBPIPCIF(uint IHCHOJFOAAJ)
	{
		DBAOJAMOMGC = IHCHOJFOAAJ;
	}

	public bool CGGEADGBLHB(int CFPDINLKEEA, out uint JENOFJIMMJG)
	{
		JENOFJIMMJG = 0u;
		for (int i = 0; i < IELLGHLLCDD.Count; i++)
		{
			PDNBOPCCAEA pDNBOPCCAEA = IELLGHLLCDD.get_Item(i);
			if (pDNBOPCCAEA.OOPCDMFNNIE <= CFPDINLKEEA && !pDNBOPCCAEA.HCMBHJDHBLG)
			{
				JENOFJIMMJG = pDNBOPCCAEA.OOPCDMFNNIE;
				IELLGHLLCDD.get_Item(i).HCMBHJDHBLG = true;
				return true;
			}
		}
		return false;
	}

	public uint IJFNLFGNOCC()
	{
		return ++ODJHMFOLPOD;
	}

	public int NNOLHHDCDNL(uint GLMHFKJLMDP, uint LJNOBPMNHKL)
	{
		RepeatedField<int> repeatedField = LKPKEOCIFAI.OJLJNPDNPOF.GetDataById(GLMHFKJLMDP)?.BJHIGAPDGBP;
		RepeatedField<int> repeatedField2 = null;
		if (LJNOBPMNHKL != 0)
		{
			repeatedField2 = LKPKEOCIFAI.OJLJNPDNPOF.GetDataById(LJNOBPMNHKL)?.BJHIGAPDGBP;
		}
		RepeatedField<int> repeatedField3 = new RepeatedField<int>();
		if (repeatedField != null)
		{
			for (int i = 0; i < repeatedField.Count; i++)
			{
				if (LKPKEOCIFAI.GFIKOJMBLOO.GetDataById(repeatedField[i]).BHJJHABHLIL == 1)
				{
					repeatedField3.Add(repeatedField[i]);
				}
			}
		}
		if (repeatedField2 != null)
		{
			for (int j = 0; j < repeatedField2.Count; j++)
			{
				if (LKPKEOCIFAI.GFIKOJMBLOO.GetDataById(repeatedField2[j]).BHJJHABHLIL == 1)
				{
					repeatedField3.Add(repeatedField2[j]);
				}
			}
		}
		if (repeatedField3.Count <= 0)
		{
			return 0;
		}
		int index = UnityEngine.Random.Range(0, repeatedField3.Count);
		return repeatedField3[index];
	}

	public uint MNNBGECKPMN()
	{
		if (CPNLJKGNMAK())
		{
			return Singleton<BMDIPEFJKEB>.Instance.MNNBGECKPMN;
		}
		return uint.MaxValue;
	}

	public void FDCGDMMMHNB()
	{
		ODJHMFOLPOD = 0u;
	}
}
