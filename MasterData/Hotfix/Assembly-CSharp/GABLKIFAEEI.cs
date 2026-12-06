using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using DarkSpace;
using UnityEngine;

public class GABLKIFAEEI : JIIDFEPFEID
{
	[CompilerGenerated]
	private sealed class DBMCLNDCMGN
	{
		public GABLKIFAEEI _003C_003E4__this;

		public BDMBBEEBBJP attacker;

		public BDMBBEEBBJP defender;

		public int hpDamage;

		public int willDamage;

		internal void PPEFCLNKLMJ(int allBulletNum, int bulletIndex)
		{
			_003C_003E4__this.FMDNPOFOAAN(defender, hpDamage, willDamage, allBulletNum, bulletIndex);
		}

		public DBMCLNDCMGN()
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

		internal void MELHPOJBOIN(string str, Object gameObject, object obj)
		{
			_003C_003E4__this.AJDHHFNDMBI = gameObject as GameObject;
			_003C_003E4__this.AJDHHFNDMBI.transform.parent = DarkGameRoot.Ins.OtherRoot.transform;
			_003C_003E4__this.AJDHHFNDMBI.transform.localEulerAngles = Vector3.zero;
			_003C_003E4__this.AJDHHFNDMBI.transform.position = attacker.COAJIAIFHLN.NNIKPDKALCI;
		}

		internal void PEJIAGNDBDK(object data)
		{
			_003C_003E4__this.FMDNPOFOAAN(defender, hpDamage, willDamage);
			_003C_003E4__this.HPEIKBOCHAI.MFNJDMDKFLP.MCMNCLPAAAJ.OJJNDBPJCFB(null);
		}
	}

	public MICJOAPKCJA ADGLINAMCNP;

	private const string DKLAJPIPBPN = "StableU_dz";

	private GameObject AJDHHFNDMBI;

	private AJKNCHEJGEA APKANMDOLDO;

	private List<BDMBBEEBBJP> AMKEIJDJJBB = new List<BDMBBEEBBJP>();

	protected override void MHEEICBDOEE()
	{
		PLPFJHHHODC.HDKLOGKOANF(HPEIKBOCHAI.CJFMKBOELMI);
		BDMBBEEBBJP bDMBBEEBBJP = HPEIKBOCHAI.MFNJDMDKFLP;
		BDMBBEEBBJP bDMBBEEBBJP2 = HPEIKBOCHAI.CJFMKBOELMI;
		if (bDMBBEEBBJP.KFBECIBMOEF != null)
		{
			bDMBBEEBBJP.KFBECIBMOEF.GBNOEHEOHOI = false;
		}
		if (bDMBBEEBBJP2.KFBECIBMOEF != null)
		{
			bDMBBEEBBJP2.KFBECIBMOEF.GBNOEHEOHOI = false;
		}
		foreach (BDMBBEEBBJP item in AMKEIJDJJBB)
		{
			PLPFJHHHODC.HDKLOGKOANF(item);
		}
	}

	private void IFAMCPIFEEN()
	{
		DBMCLNDCMGN CS_0024_003C_003E8__locals26 = new DBMCLNDCMGN();
		CS_0024_003C_003E8__locals26._003C_003E4__this = this;
		if (ADGLINAMCNP == null)
		{
			return;
		}
		MICJOAPKCJA aDGLINAMCNP = ADGLINAMCNP;
		CS_0024_003C_003E8__locals26.attacker = HPEIKBOCHAI.MFNJDMDKFLP;
		CS_0024_003C_003E8__locals26.defender = HPEIKBOCHAI.CJFMKBOELMI;
		CS_0024_003C_003E8__locals26.attacker.KFBECIBMOEF.GBNOEHEOHOI = true;
		CS_0024_003C_003E8__locals26.defender.KFBECIBMOEF.GBNOEHEOHOI = true;
		DMAIBPDOCDD.NBAOPNIFJJL.BHMPPGDLHDH(CS_0024_003C_003E8__locals26.attacker);
		if (CS_0024_003C_003E8__locals26.attacker.BINOPALHLCI && aDGLINAMCNP != null && aDGLINAMCNP.HLPFBCFMBNI != null && aDGLINAMCNP.HLPFBCFMBNI.StartParams != null && aDGLINAMCNP.HLPFBCFMBNI.StartParams.CLHPNMHFABA != 0)
		{
			Singleton<AHLDGDCHIPA>.Instance.IJKAHFLAHLG("Assets/ArtsResource/Effect/Effect_sum/Buff/StableU_dz.prefab", (string str, Object gameObject, object obj) =>
			{
				CS_0024_003C_003E8__locals26._003C_003E4__this.AJDHHFNDMBI = gameObject as GameObject;
				CS_0024_003C_003E8__locals26._003C_003E4__this.AJDHHFNDMBI.transform.parent = DarkGameRoot.Ins.OtherRoot.transform;
				CS_0024_003C_003E8__locals26._003C_003E4__this.AJDHHFNDMBI.transform.localEulerAngles = Vector3.zero;
				CS_0024_003C_003E8__locals26._003C_003E4__this.AJDHHFNDMBI.transform.position = CS_0024_003C_003E8__locals26.attacker.COAJIAIFHLN.NNIKPDKALCI;
			});
		}
		DMAIBPDOCDD.NODFGGCKOLL.HDKJIMPPDBB(out CS_0024_003C_003E8__locals26.hpDamage, out CS_0024_003C_003E8__locals26.willDamage);
		HPEIKBOCHAI.MFNJDMDKFLP.GPOLBJDHLIF.AFFJFIKMNJI(HPEIKBOCHAI.AOGFJJLNIOD);
		if (HPEIKBOCHAI.MFNJDMDKFLP.EOOGFICNNAN != CCPAMCMKACC.Character && !HPEIKBOCHAI.MFNJDMDKFLP.MCMNCLPAAAJ.IALMCCKOFJJ(HPEIKBOCHAI.CJFMKBOELMI, LOOHGDHAOOF: false).Result)
		{
			FMDNPOFOAAN(CS_0024_003C_003E8__locals26.defender, CS_0024_003C_003E8__locals26.hpDamage, CS_0024_003C_003E8__locals26.willDamage);
			ICGIBJMKKJL.HCACLDKOOCC("[slg shot]服务器下发进战,播放攻击表演错误");
			return;
		}
		HPEIKBOCHAI.MFNJDMDKFLP.MCMNCLPAAAJ.OJJNDBPJCFB((int allBulletNum, int bulletIndex) =>
		{
			CS_0024_003C_003E8__locals26._003C_003E4__this.FMDNPOFOAAN(CS_0024_003C_003E8__locals26.defender, CS_0024_003C_003E8__locals26.hpDamage, CS_0024_003C_003E8__locals26.willDamage, allBulletNum, bulletIndex);
		});
		APKANMDOLDO = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(10f, (object data) =>
		{
			CS_0024_003C_003E8__locals26._003C_003E4__this.FMDNPOFOAAN(CS_0024_003C_003E8__locals26.defender, CS_0024_003C_003E8__locals26.hpDamage, CS_0024_003C_003E8__locals26.willDamage);
			CS_0024_003C_003E8__locals26._003C_003E4__this.HPEIKBOCHAI.MFNJDMDKFLP.MCMNCLPAAAJ.OJJNDBPJCFB(null);
		});
	}

	private void FMDNPOFOAAN(BDMBBEEBBJP JFOOMIGHDBP, int MNMPFGBEPLO, int CDNPBBCEPAO, int HGLFKDOLOIE = 1, int IABNFFCPJNA = 1)
	{
		MICJOAPKCJA aDGLINAMCNP = ADGLINAMCNP;
		if (!JFOOMIGHDBP.PDCEKHJIOLE())
		{
			return;
		}
		bool flag = LKPKEOCIFAI.FNDKCHDODEH.MCGHAHBGNBK == 1;
		if ((JFOOMIGHDBP.BINOPALHLCI && !flag) || !JFOOMIGHDBP.DIMLPEDMIBI.ILMDGPGDHBI(PIMILFHPNJI.ChestNode, out var DBJOIDADKOE))
		{
			return;
		}
		bool dFOHHLDOJHC = false;
		if (aDGLINAMCNP != null && aDGLINAMCNP.HLPFBCFMBNI.StartParams != null)
		{
			dFOHHLDOJHC = aDGLINAMCNP.HLPFBCFMBNI.StartParams.IINBGHLAGCI != 0;
		}
		if (HGLFKDOLOIE == IABNFFCPJNA)
		{
			if (CDNPBBCEPAO != 0)
			{
				new DNJBEJGCEKM(101035u, 0L, new OMJMMCOALNI(CDNPBBCEPAO, LBFHNIPAJJH: false, DBJOIDADKOE.position)).LOICCCNFFCA();
			}
			new DNJBEJGCEKM(101035u, 0L, new DKGHIIBCMMF(MNMPFGBEPLO, dFOHHLDOJHC, DBJOIDADKOE.position)).LOICCCNFFCA();
			PLPFJHHHODC.NGKDOHBKJGJ(JFOOMIGHDBP, MNMPFGBEPLO, CDNPBBCEPAO);
			HPEIKBOCHAI.MFNJDMDKFLP.GPOLBJDHLIF.KKNCELNHENH(HPEIKBOCHAI.AOGFJJLNIOD);
			APKANMDOLDO?.CMDIPCEEPHO();
			Singleton<GIFAMAJJIJH>.Instance.LACFIFENPBK(APKANMDOLDO);
		}
	}

	protected override void HEDCNIKFCDC()
	{
		ADGLINAMCNP = DMAIBPDOCDD.NODFGGCKOLL.AAAPEKDGIPO;
		IFAMCPIFEEN();
	}
}
