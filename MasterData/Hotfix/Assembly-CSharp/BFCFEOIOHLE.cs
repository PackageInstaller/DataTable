using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using Google.Protobuf.Collections;

public class BFCFEOIOHLE : Singleton<BFCFEOIOHLE>
{
	[CompilerGenerated]
	private uint PKILKHBLHPE__BackingField;

	[CompilerGenerated]
	private uint CEBFPCBPKIB__BackingField;

	private MapField<uint, DPDENFIDFMB> NGHAFONBJCE;

	private List<BNKLMFHDFIM> CNNKFHGFNAK = new List<BNKLMFHDFIM>();

	public uint OEHKBFHLGKG
	{
		[CompilerGenerated]
		get
		{
			return PKILKHBLHPE__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			PKILKHBLHPE__BackingField = value;
		}
	}

	public uint DBAOJAMOMGC
	{
		[CompilerGenerated]
		get
		{
			return CEBFPCBPKIB__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			CEBFPCBPKIB__BackingField = value;
		}
	}

	public List<BNKLMFHDFIM> FIFGAJNPBNC => CNNKFHGFNAK;

	public void EHCDGPHLPLH(uint IMCKINLHIGP, MODIPILGDDB KBNNPFBJMDN, uint IHCHOJFOAAJ, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		LNLIDELJFPI lNLIDELJFPI = new LNLIDELJFPI();
		lNLIDELJFPI.CNOHJEEMEFI = IMCKINLHIGP;
		lNLIDELJFPI.PPHLBJNANOJ = KBNNPFBJMDN;
		lNLIDELJFPI.HBLLANIANHO = IHCHOJFOAAJ;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(lNLIDELJFPI, JJKNCOLEFOO);
	}

	private void ODMGBAJCFGJ(GLFPDCJGILN LLHOLOLDGHL)
	{
		if (LLHOLOLDGHL.CNOHJEEMEFI == 1)
		{
			Singleton<BMDIPEFJKEB>.Instance.HDMOJMJNJHN.set_Item(LLHOLOLDGHL.AHLAFIEFBED, LLHOLOLDGHL.NGBCLNIBILH);
			{
				foreach (KeyValuePair<GLFPDCJGILN.GLODCKNEHJF.JKFAPOCBCEL, RepeatedField<DEPHOBFOHLE>> item in Singleton<BMDIPEFJKEB>.Instance.HDMOJMJNJHN)
				{
					for (int num = item.Value.Count - 1; num >= 0; num--)
					{
						if (item.Value[num].OOPCDMFNNIE > Singleton<BDFHNBHCONP>.Instance.DFDPHAEAPJB.OOPCDMFNNIE)
						{
							item.Value.RemoveAt(num);
						}
					}
				}
				return;
			}
		}
		if (LLHOLOLDGHL.CNOHJEEMEFI == 2)
		{
			Singleton<NBKALKLCGJC>.Instance.FOANHFLDAIN.set_Item(LLHOLOLDGHL.AHLAFIEFBED, LLHOLOLDGHL.NGBCLNIBILH);
		}
	}

	private void JNHCLOLJLBF(LMPJLHIGJOI BPNAMLNEDMJ)
	{
		Singleton<MessageSystemEx>.Instance.SendMessage(41311u, null, BPNAMLNEDMJ);
	}

	private void LBLLCGAMIAJ(FDNOMOHBFPP BPNAMLNEDMJ)
	{
		NGHAFONBJCE[BPNAMLNEDMJ.CNOHJEEMEFI] = BPNAMLNEDMJ.OLGFGHIJANP;
		NNGNIFKLOIE();
		Singleton<MessageSystemEx>.Instance.SendMessage(41313u, null, BPNAMLNEDMJ);
	}

	private void GPPEJGJCAJI(BMLALILGJNH CBJNHMPKKCN)
	{
		NGHAFONBJCE = CBJNHMPKKCN.FELOLLKHBDD;
		NNGNIFKLOIE();
	}

	public void LPGHBBNLIFA()
	{
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<BMLALILGJNH>(AFKDMDMGOAJ.MsgScLobbyMiniGameInfo, GPPEJGJCAJI);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<LBMBFKIFAKP>(AFKDMDMGOAJ.MsgScLobbyMiniGameStart, DBFANDNPCDB);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<LMPJLHIGJOI>(AFKDMDMGOAJ.MsgScLobbyMiniGameFinish, JNHCLOLJLBF);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<IKECIDBMICP>(AFKDMDMGOAJ.MsgScLobbyMiniGameGetSkill, NJFNKAJAJDE);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<GLFPDCJGILN>(AFKDMDMGOAJ.MsgScLobbyMiniGameRank, ODMGBAJCFGJ);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<FDNOMOHBFPP>(AFKDMDMGOAJ.MsgScLobbyMiniGamePay, LBLLCGAMIAJ);
	}

	private void NJFNKAJAJDE(IKECIDBMICP BPNAMLNEDMJ)
	{
		Singleton<MessageSystemEx>.Instance.SendMessage(41312u, null, BPNAMLNEDMJ);
	}

	public void JFMDIINDDKD(uint IMCKINLHIGP, FLGNOCOJBGK.JDMJHNDKKEA.AGLOHJMFIBK OIALAHJEHLH, List<uint> CLBDNLJNFBD = null, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		FLGNOCOJBGK fLGNOCOJBGK = new FLGNOCOJBGK();
		fLGNOCOJBGK.CNOHJEEMEFI = IMCKINLHIGP;
		fLGNOCOJBGK.AHLAFIEFBED = OIALAHJEHLH;
		if (CLBDNLJNFBD != null)
		{
			for (int i = 0; i < CLBDNLJNFBD.Count; i++)
			{
				fLGNOCOJBGK.DCJJADHDICH.Add(CLBDNLJNFBD.get_Item(i));
			}
		}
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(fLGNOCOJBGK, JJKNCOLEFOO);
	}

	public DPDENFIDFMB CMJNCFANHOA(uint IHCHOJFOAAJ)
	{
		NGHAFONBJCE.TryGetValue(IHCHOJFOAAJ, out var value);
		return value;
	}

	private void DBFANDNPCDB(LBMBFKIFAKP BPNAMLNEDMJ)
	{
		OEHKBFHLGKG = BPNAMLNEDMJ.CNOHJEEMEFI;
		DBAOJAMOMGC = BPNAMLNEDMJ.GICFPAGICGE;
		Singleton<MessageSystemEx>.Instance.SendMessage(41310u, null, BPNAMLNEDMJ);
	}

	private void NNGNIFKLOIE()
	{
		CNNKFHGFNAK.Clear();
		foreach (KeyValuePair<uint, DPDENFIDFMB> item in NGHAFONBJCE)
		{
			BNKLMFHDFIM bNKLMFHDFIM = new BNKLMFHDFIM();
			bNKLMFHDFIM.BJHIGAPDGBP = item.Key;
			bNKLMFHDFIM.GKOCPPCFGLO = item.Value;
			CNNKFHGFNAK.Add(bNKLMFHDFIM);
		}
		CNNKFHGFNAK = CNNKFHGFNAK.OrderBy((BNKLMFHDFIM o) => o.BJHIGAPDGBP).ToList();
	}

	public void DHANMJGGAFN()
	{
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<BMLALILGJNH>(AFKDMDMGOAJ.MsgScLobbyMiniGameInfo, GPPEJGJCAJI);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<LBMBFKIFAKP>(AFKDMDMGOAJ.MsgScLobbyMiniGameStart, DBFANDNPCDB);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<LMPJLHIGJOI>(AFKDMDMGOAJ.MsgScLobbyMiniGameFinish, JNHCLOLJLBF);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<IKECIDBMICP>(AFKDMDMGOAJ.MsgScLobbyMiniGameGetSkill, NJFNKAJAJDE);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<GLFPDCJGILN>(AFKDMDMGOAJ.MsgScLobbyMiniGameRank, ODMGBAJCFGJ);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<FDNOMOHBFPP>(AFKDMDMGOAJ.MsgScLobbyMiniGamePay, LBLLCGAMIAJ);
	}

	public void BNFHKAAFANN(FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		NOCIFIKFEKP dKMPBDOFJNA = new NOCIFIKFEKP();
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, JJKNCOLEFOO);
	}
}
