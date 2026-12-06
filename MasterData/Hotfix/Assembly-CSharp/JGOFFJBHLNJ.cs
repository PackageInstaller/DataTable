using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using CommonFrameWork;

public class JGOFFJBHLNJ : Singleton<JGOFFJBHLNJ>
{
	public enum KANKMOKFEMF
	{
		PlayerInfo,
		ResourceSetting,
		Settings
	}

	[CompilerGenerated]
	private uint BEGIBLOKOCI__BackingField;

	public uint PGLEBAJPLKF
	{
		[CompilerGenerated]
		get
		{
			return BEGIBLOKOCI__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			BEGIBLOKOCI__BackingField = value;
		}
	}

	public async Task<global::GCIKIDGGLHL<GJIHLIAMOJE>> CBHPMFIBHOE(IList<uint> EGEPAPIPAOE, IList<uint> NDIKEFMDNGC)
	{
		if (EGEPAPIPAOE == null)
		{
			return await Task.FromException<global::GCIKIDGGLHL<GJIHLIAMOJE>>(new Exception("gunIds不可为空!"));
		}
		if (NDIKEFMDNGC == null)
		{
			return await Task.FromException<global::GCIKIDGGLHL<GJIHLIAMOJE>>(new Exception("gunFormationIds不可为空!"));
		}
		uint[] array = new uint[3];
		for (int i = 0; i < array.Length; i++)
		{
			if (NDIKEFMDNGC.PIDHLKAKPIE(i, 0u) == 0)
			{
				uint num = Singleton<JPNCPBHPNLA>.Instance.EBKECMLHDEK(EGEPAPIPAOE.PIDHLKAKPIE(i, 0u));
				array[i] = num;
			}
			else
			{
				uint num2 = EGEPAPIPAOE.PIDHLKAKPIE(i, 0u);
				array[i] = num2;
			}
		}
		uint[] array2 = new uint[3];
		for (int j = 0; j < array2.Length; j++)
		{
			array2[j] = NDIKEFMDNGC.PIDHLKAKPIE(j, 0u);
		}
		DJIJLFGJGAD dJIJLFGJGAD = new DJIJLFGJGAD();
		dJIJLFGJGAD.MBKDIPHKEFF.AddRange(array);
		dJIJLFGJGAD.OFCJCHADMFI.AddRange(array2);
		global::GCIKIDGGLHL<GJIHLIAMOJE> result = await OGOCIJPIFPC.JCFDFAPAGLN<GJIHLIAMOJE, DJIJLFGJGAD>(dJIJLFGJGAD);
		if (result.FFLPOHGNOJL())
		{
			FAKAOGGEFPN oOOGHJHIOOK = Singleton<AccountNetCmdHandler>.Instance.LICNPMADMLO.OJMMBKNFBDC;
			NGLDKDFCHDD(oOOGHJHIOOK, EGEPAPIPAOE, NDIKEFMDNGC);
		}
		return result;
	}

	private void OLIGKOHCNAB(GJIHLIAMOJE BPNAMLNEDMJ)
	{
	}

	public IList<GANMEJNIFLK> GMGFEHPCGML(FAKAOGGEFPN OOOGHJHIOOK)
	{
		return OOOGHJHIOOK?.GIEFPOOBOPL;
	}

	private void MDDHKBOKBHA(DIKCODMMJMF BPNAMLNEDMJ)
	{
		FAKAOGGEFPN oOOGHJHIOOK = Singleton<AccountNetCmdHandler>.Instance.LICNPMADMLO.OJMMBKNFBDC;
		NGLDKDFCHDD(oOOGHJHIOOK, BPNAMLNEDMJ.MBKDIPHKEFF, BPNAMLNEDMJ.OFCJCHADMFI);
		PGLEBAJPLKF = BPNAMLNEDMJ.EOJAHHEKDMA;
		Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("Main/NameCardDetail/PlayerInfoTab/Assist");
		Singleton<JPNCPBHPNLA>.Instance.LCJFACMOJJA();
	}

	public void ABHOEMAOEBL(ulong FJLPDJOIEAI, uint IHCHOJFOAAJ, uint MMCPMPPMPFD)
	{
		IGHDDMDBAMI.ABHOEMAOEBL(FJLPDJOIEAI, IHCHOJFOAAJ, 0, MMCPMPPMPFD);
	}

	private void NGLDKDFCHDD(FAKAOGGEFPN OOOGHJHIOOK, IList<uint> EGEPAPIPAOE, IList<uint> NDIKEFMDNGC)
	{
		if (OOOGHJHIOOK == null)
		{
			throw new ArgumentNullException("user");
		}
		if (EGEPAPIPAOE == null)
		{
			throw new ArgumentNullException("gunIds");
		}
		if (NDIKEFMDNGC == null)
		{
			throw new ArgumentNullException("gunFormationIds");
		}
		OOOGHJHIOOK.EAIDKDPDABO.Clear();
		for (int i = 0; i < EGEPAPIPAOE.Count; i++)
		{
			uint num = EGEPAPIPAOE.get_Item(i);
			if (num != 0)
			{
				JNGHCLDEGDI jNGHCLDEGDI = new JNGHCLDEGDI();
				jNGHCLDEGDI.DLEKOMJHMGP = i;
				jNGHCLDEGDI.LKOCAJICBBD = NINMODLMPCJ(num, NDIKEFMDNGC.get_Item(i));
				OOOGHJHIOOK.EAIDKDPDABO.Add(jNGHCLDEGDI);
			}
		}
	}

	public void DHANMJGGAFN()
	{
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<DIKCODMMJMF>(AFKDMDMGOAJ.MsgScAssistant, MDDHKBOKBHA);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<GJIHLIAMOJE>(AFKDMDMGOAJ.MsgScAssistantSet, OLIGKOHCNAB);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<IGOMDDCJPOG>(AFKDMDMGOAJ.MsgScAssistantRewardPick, GMCJDGPKEIP);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<MLENBFBIHLE>(AFKDMDMGOAJ.MsgScDisplaySetting, CHHPNNNPBLB);
	}

	public void BLGNOCKKDMJ(FPMEMJGMAJF PJOEPJLIBJB)
	{
		PGLEBAJPLKF = 0u;
		Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("Main/NameCardDetail/PlayerInfoTab/Assist");
		PIEMDCJNFLL dKMPBDOFJNA = new PIEMDCJNFLL();
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, PJOEPJLIBJB);
	}

	public async Task<global::GCIKIDGGLHL<MLENBFBIHLE>> CNBAKJNNDGB(IList<uint> EGEPAPIPAOE)
	{
		if (EGEPAPIPAOE == null)
		{
			return await Task.FromException<global::GCIKIDGGLHL<MLENBFBIHLE>>(new Exception("gunIds不可为空!"));
		}
		uint[] array = new uint[5];
		for (int i = 0; i < array.Length; i++)
		{
			uint num = Singleton<JPNCPBHPNLA>.Instance.EBKECMLHDEK(EGEPAPIPAOE.PIDHLKAKPIE(i, 0u));
			array[i] = num;
		}
		ODJLHAHPPKP oDJLHAHPPKP = new ODJLHAHPPKP();
		oDJLHAHPPKP.MBKDIPHKEFF.AddRange(array);
		global::GCIKIDGGLHL<MLENBFBIHLE> result = await OGOCIJPIFPC.JCFDFAPAGLN<MLENBFBIHLE, ODJLHAHPPKP>(oDJLHAHPPKP);
		if (result.FFLPOHGNOJL())
		{
			FAKAOGGEFPN oOOGHJHIOOK = Singleton<AccountNetCmdHandler>.Instance.LICNPMADMLO.OJMMBKNFBDC;
			LNJHNPPKFGD(oOOGHJHIOOK, EGEPAPIPAOE);
		}
		return result;
	}

	public GBFPBLJIDCP NINMODLMPCJ(uint GLMHFKJLMDP, uint MMCPMPPMPFD = 0u)
	{
		EOICOPLMKAL eOICOPLMKAL = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(GLMHFKJLMDP);
		if (eOICOPLMKAL == null)
		{
			return null;
		}
		return new GBFPBLJIDCP
		{
			BJHIGAPDGBP = eOICOPLMKAL.OMPKIALFHKL,
			GEHDGIPELJC = eOICOPLMKAL.LLAAIHEOMDD,
			CBLHHMLLKCE = eOICOPLMKAL.CBLHHMLLKCE,
			EIBILALLMAF = (uint)eOICOPLMKAL.EIBILALLMAF,
			OKKOOLHAJIJ = eOICOPLMKAL.BOHJCMEPBHO,
			BOFNDDFNGMD = MMCPMPPMPFD
		};
	}

	public void HIEEPMPIBJD()
	{
		PGLEBAJPLKF = 0u;
	}

	private void LNJHNPPKFGD(FAKAOGGEFPN OOOGHJHIOOK, IList<uint> EGEPAPIPAOE)
	{
		if (OOOGHJHIOOK == null)
		{
			throw new ArgumentNullException("user");
		}
		if (EGEPAPIPAOE == null)
		{
			throw new ArgumentNullException("gunIds");
		}
		OOOGHJHIOOK.GIEFPOOBOPL.Clear();
		for (int i = 0; i < EGEPAPIPAOE.Count; i++)
		{
			uint num = EGEPAPIPAOE.get_Item(i);
			if (num != 0)
			{
				GANMEJNIFLK gANMEJNIFLK = new GANMEJNIFLK();
				gANMEJNIFLK.DLEKOMJHMGP = i;
				gANMEJNIFLK.FJFJHNBDGDA = NINMODLMPCJ(num);
				OOOGHJHIOOK.GIEFPOOBOPL.Add(gANMEJNIFLK);
			}
		}
	}

	public async Task<global::GCIKIDGGLHL<IGOMDDCJPOG>> BLGNOCKKDMJ()
	{
		global::GCIKIDGGLHL<IGOMDDCJPOG> result = await OGOCIJPIFPC.JCFDFAPAGLN<IGOMDDCJPOG, PIEMDCJNFLL>(new PIEMDCJNFLL());
		if (result.FFLPOHGNOJL())
		{
			PGLEBAJPLKF = 0u;
			Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("Main/NameCardDetail/PlayerInfoTab/Assist");
		}
		return result;
	}

	public bool DCJCLCLFKEO()
	{
		return PGLEBAJPLKF != 0;
	}

	public void LPGHBBNLIFA()
	{
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<DIKCODMMJMF>(AFKDMDMGOAJ.MsgScAssistant, MDDHKBOKBHA);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<GJIHLIAMOJE>(AFKDMDMGOAJ.MsgScAssistantSet, OLIGKOHCNAB);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<IGOMDDCJPOG>(AFKDMDMGOAJ.MsgScAssistantRewardPick, GMCJDGPKEIP);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<MLENBFBIHLE>(AFKDMDMGOAJ.MsgScDisplaySetting, CHHPNNNPBLB);
	}

	public void DIGFNBCNIMJ(uint GLMHFKJLMDP, IList<uint> GDGPGPFDLCE)
	{
		if (GDGPGPFDLCE == null)
		{
			return;
		}
		FAKAOGGEFPN fAKAOGGEFPN = Singleton<AccountNetCmdHandler>.Instance.LICNPMADMLO.OJMMBKNFBDC;
		IList<uint> list = new List<uint>();
		IList<uint> list2 = new List<uint>();
		int count = fAKAOGGEFPN.EAIDKDPDABO.Count;
		for (int i = 0; i < count; i++)
		{
			JNGHCLDEGDI jNGHCLDEGDI = fAKAOGGEFPN.EAIDKDPDABO[i];
			uint num = jNGHCLDEGDI.LKOCAJICBBD.BJHIGAPDGBP;
			uint item = jNGHCLDEGDI.LKOCAJICBBD.BOFNDDFNGMD;
			if (num != GLMHFKJLMDP || !GDGPGPFDLCE.Contains(item))
			{
				list.Add(num);
				list2.Add(item);
			}
		}
		NGLDKDFCHDD(fAKAOGGEFPN, list, list2);
		Singleton<JPNCPBHPNLA>.Instance.LCJFACMOJJA();
	}

	public IList<JNGHCLDEGDI> PDHAFFCEFHD(FAKAOGGEFPN OOOGHJHIOOK)
	{
		return OOOGHJHIOOK?.EAIDKDPDABO;
	}

	public Task<global::GCIKIDGGLHL<DIKCODMMJMF>> ICFPBHAIDKN()
	{
		if (Singleton<NCKLJKNEGLD>.Instance.DLDODDIOEEN(23002) != 1)
		{
			return null;
		}
		return OGOCIJPIFPC.JCFDFAPAGLN<DIKCODMMJMF, EDKECFPEIAC>(new EDKECFPEIAC());
	}

	private void CHHPNNNPBLB(MLENBFBIHLE BPNAMLNEDMJ)
	{
	}

	private void GMCJDGPKEIP(IGOMDDCJPOG BPNAMLNEDMJ)
	{
	}
}
