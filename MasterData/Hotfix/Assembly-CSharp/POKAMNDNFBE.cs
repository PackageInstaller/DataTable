using System.Collections.Generic;
using CommonFrameWork;
using Lobby.World;
using LogEngine;
using UnityEngine;
using XLua.LuaUiBind;

public class POKAMNDNFBE
{
	private DGLCHOKHAGD BEEFKMBCCPL;

	private OHJJMFDGDOF NLCFHHKCIEE;

	private List<ADCEECEKCGL> ACIOILLPFND = new List<ADCEECEKCGL>();

	private List<int> PAGEHGJNGFJ = new List<int>();

	private bool HNLKIDHHNKD = true;

	private Dictionary<uint, DJFCOPFGBLA> NAKBIPMAEND = new Dictionary<uint, DJFCOPFGBLA>();

	private Dictionary<uint, PNNGEHPGCCC> ADJALMADHFH = new Dictionary<uint, PNNGEHPGCCC>();

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private RectTransform LAAFPKIIJNJ;

	private RectTransform AEJKHIPKDNJ;

	public void MFKMAEHMMCK()
	{
		uint key = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.HAOCDJKOFDL() + AEHEKFDGHAJ.CGKPJCMCJLN;
		ADJALMADHFH.set_Item(key, PNNGEHPGCCC.None);
		NAKBIPMAEND.set_Item(key, DJFCOPFGBLA.None);
		List<uint> list = new List<uint>();
		foreach (KeyValuePair<uint, PNNGEHPGCCC> item in ADJALMADHFH)
		{
			if (item.Key >= AEHEKFDGHAJ.CGKPJCMCJLN)
			{
				list.Add(item.Key);
			}
		}
		for (int i = 0; i < list.Count; i++)
		{
			ADJALMADHFH.set_Item(list.get_Item(i), PNNGEHPGCCC.Default);
			NAKBIPMAEND.set_Item(list.get_Item(i), DJFCOPFGBLA.None);
		}
		for (int j = 0; j < ACIOILLPFND.Count; j++)
		{
			if (ACIOILLPFND.get_Item(j).BGMNOFJDNNH)
			{
				ACIOILLPFND.get_Item(j).BHHGAOODPKH = PNNGEHPGCCC.None;
				ACIOILLPFND.get_Item(j).DLAFENEMMBH = DJFCOPFGBLA.None;
			}
		}
		GJAHIDKEBMG();
	}

	public void EGEBJJFPHPE()
	{
		NLCFHHKCIEE?.EGEBJJFPHPE();
	}

	public bool OBGEOGNPEDM()
	{
		return HNLKIDHHNKD;
	}

	public POKAMNDNFBE(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		if (BEEFKMBCCPL == null)
		{
			BEEFKMBCCPL = new DGLCHOKHAGD(LAAFPKIIJNJ, this);
		}
		if (NLCFHHKCIEE == null)
		{
			NLCFHHKCIEE = new OHJJMFDGDOF(AEJKHIPKDNJ, this);
		}
		COHEKJIAPEH.JLCGDBCDOJM = NAKBIPMAEND;
		COHEKJIAPEH.HHPMEFBCMOJ = ADJALMADHFH;
		NMPGMBPPJGM(IDJOLHPECMD: true);
	}

	public void MHEEICBDOEE()
	{
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void GJAHIDKEBMG()
	{
		if (HNLKIDHHNKD)
		{
			BEEFKMBCCPL.IPPHGLHMOEI();
		}
		else
		{
			NLCFHHKCIEE.IPPHGLHMOEI();
		}
	}

	public void AFANNJFNGHI(uint GLMHFKJLMDP, DJFCOPFGBLA OLINKMKKBIH)
	{
		NAKBIPMAEND.set_Item(GLMHFKJLMDP, OLINKMKKBIH);
	}

	public PNNGEHPGCCC NHHGLKDJGNA(uint GLMHFKJLMDP)
	{
		if (ADJALMADHFH.TryGetValue(GLMHFKJLMDP, out var value))
		{
			return value;
		}
		return PNNGEHPGCCC.None;
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		LAAFPKIIJNJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Chr");
		AEJKHIPKDNJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Action");
	}

	public List<ADCEECEKCGL> EGDAMKAAOEA()
	{
		return ACIOILLPFND;
	}

	public void LINABOPJFBO(uint GLMHFKJLMDP, PNNGEHPGCCC EKKHGACDHMG)
	{
		ADJALMADHFH.set_Item(GLMHFKJLMDP, EKKHGACDHMG);
	}

	public void NMPGMBPPJGM(bool IDJOLHPECMD)
	{
		HNLKIDHHNKD = IDJOLHPECMD;
		BEEFKMBCCPL.AGHHMENBCAK(IDJOLHPECMD);
		NLCFHHKCIEE.AGHHMENBCAK(!IDJOLHPECMD);
	}

	public void IPPHGLHMOEI()
	{
		ACIOILLPFND.Clear();
		PAGEHGJNGFJ.Clear();
		if (!AEHEKFDGHAJ.IEOKHJPFLCO)
		{
			IHHBMCADHEK iHHBMCADHEK = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.InteractMgr.AEAEJFGCDFP;
			uint num = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.KMAMEEAPIGE();
			ADCEECEKCGL aDCEECEKCGL = new ADCEECEKCGL();
			aDCEECEKCGL.OMPKIALFHKL = num + AEHEKFDGHAJ.CGKPJCMCJLN;
			aDCEECEKCGL.BIHNGPBLLGD = iHHBMCADHEK == null;
			aDCEECEKCGL.BGMNOFJDNNH = true;
			ACIOILLPFND.Add(aDCEECEKCGL);
			if (NAKBIPMAEND.TryGetValue(aDCEECEKCGL.OMPKIALFHKL, out var value))
			{
				aDCEECEKCGL.DLAFENEMMBH = value;
			}
			if (ADJALMADHFH.TryGetValue(aDCEECEKCGL.OMPKIALFHKL, out var value2))
			{
				aDCEECEKCGL.BHHGAOODPKH = value2;
			}
		}
		foreach (KeyValuePair<uint, List<GPDCPOHFKPD>> item in MonoSingleton<LobbyHelper>.IMEHFOJFKKB.GunModelManager.OLAKIHFDNGD())
		{
			for (int i = 0; i < item.Value.Count; i++)
			{
				GPDCPOHFKPD gPDCPOHFKPD = item.Value.get_Item(i);
				if (gPDCPOHFKPD.GHOANJEJADK <= 9999 && gPDCPOHFKPD != null && gPDCPOHFKPD.LLJMDMEOLKJ != null)
				{
					ADCEECEKCGL aDCEECEKCGL2 = new ADCEECEKCGL();
					aDCEECEKCGL2.OMPKIALFHKL = gPDCPOHFKPD.GHOANJEJADK;
					if (gPDCPOHFKPD.CJANKHHIGMA() != 0)
					{
						KIFAHDCJPML dataById = LKPKEOCIFAI.GCCFAOAADKO.GetDataById(gPDCPOHFKPD.CJANKHHIGMA());
						aDCEECEKCGL2.BIHNGPBLLGD = dataById != null && dataById.NEFOGMJNOGK == 3 && gPDCPOHFKPD.CJGMPBIJDOL == BMBAMAFMGMP.Lobby;
					}
					else if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.curThemeMode == LINLGPJHBJL.Normal)
					{
						aDCEECEKCGL2.BIHNGPBLLGD = !MonoSingleton<LobbyHelper>.IMEHFOJFKKB.EventManager.AGGJONELHOE(gPDCPOHFKPD.GHOANJEJADK);
					}
					else
					{
						aDCEECEKCGL2.BIHNGPBLLGD = true;
					}
					ACIOILLPFND.Add(aDCEECEKCGL2);
					if (NAKBIPMAEND.TryGetValue(aDCEECEKCGL2.OMPKIALFHKL, out var value3))
					{
						aDCEECEKCGL2.DLAFENEMMBH = value3;
					}
					if (ADJALMADHFH.TryGetValue(aDCEECEKCGL2.OMPKIALFHKL, out var value4))
					{
						aDCEECEKCGL2.BHHGAOODPKH = value4;
					}
				}
			}
		}
		for (int j = 0; j < ACIOILLPFND.Count; j++)
		{
			if (ACIOILLPFND.get_Item(j).BIHNGPBLLGD)
			{
				PAGEHGJNGFJ.Add(j);
			}
		}
		BEEFKMBCCPL.IPPHGLHMOEI();
	}

	public DJFCOPFGBLA BFHFJBFFLJF(uint GLMHFKJLMDP)
	{
		if (NAKBIPMAEND.TryGetValue(GLMHFKJLMDP, out var value))
		{
			return value;
		}
		return DJFCOPFGBLA.None;
	}

	public void OKGGHBJDBFL(int JFDBEBMJNEE)
	{
		NMPGMBPPJGM(IDJOLHPECMD: false);
		if (PAGEHGJNGFJ.IndexOf(JFDBEBMJNEE) > -1)
		{
			NLCFHHKCIEE.IPPHGLHMOEI(PAGEHGJNGFJ.IndexOf(JFDBEBMJNEE), PAGEHGJNGFJ);
		}
		else
		{
			LoggerHelper.Error("不应该存在找不到的索引值");
		}
	}
}
