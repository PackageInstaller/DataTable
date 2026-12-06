using CommonFrameWork;
using FireLineOut.Logic;
using Google.Protobuf.Collections;

public class AIAMOKHKEJG : EABFGOFLDAK, JGJBDCBPIIK
{
	public OBMCHEEFBLL OOFNHKBPKHK;

	private int GIMBDDPOLPK = 1;

	private LKBAIMDPCLA PCNOGLOILNI;

	private float DNFPLPJENID;

	private float CKMIGLNLFDP;

	private bool LDMAPJCJJBA;

	private float KIAHAJOPBGL;

	private ANKGNOJFCMD FFKMJAGFILL;

	public override PJAIJCGIBEH JNJMGPMMKMM
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	private void FDMGGGOHIFM()
	{
		int num = GDOAJILECCL(CKFJEAHGBBK());
		if (num < 0)
		{
			EKAPGCHIKMP(HBDBPEHOLAP: true);
			return;
		}
		PCNOGLOILNI = LKPKEOCIFAI.OFBFHBKKPCA.GetDataById(num);
		if (PCNOGLOILNI == null)
		{
			return;
		}
		ANKGNOJFCMD aNKGNOJFCMD = EGHPPCJIHKA(PCNOGLOILNI);
		if (aNKGNOJFCMD != null)
		{
			CBFKEDIKMII.FMHOOJFGPFB((NBCKPKBLDHA)PCNOGLOILNI.MGECHKNIMJO, aNKGNOJFCMD);
			FFKMJAGFILL?.EKAPGCHIKMP(HBDBPEHOLAP: true, LCLMAJGCADD: true);
			FFKMJAGFILL = aNKGNOJFCMD;
			aNKGNOJFCMD.MAMKBLLKKKE(HECFJJOGKNP);
			if (FFKMJAGFILL.LICBEEKJNFM.BHJJHABHLIL == 0)
			{
				FFKMJAGFILL.MOCIFMCAHLK(CBFKEDIKMII, CBFKEDIKMII);
			}
		}
		if (JCPEEIGOKKF())
		{
			LJPIDECHBCG hCPOADIFHII = HLOFELBABKB.FJAFKHJABON(this);
			Singleton<LLDABKLNGOM>.Instance.AHKDAIECCMM?.PGAGEKFONLL(hCPOADIFHII);
		}
	}

	public void LEHMAPKLIKO(uint JDIOPLGDMBD)
	{
		OOFNHKBPKHK = LKPKEOCIFAI.GFCOCIHAIKB.GetDataById(JDIOPLGDMBD);
	}

	public override void DDPPCKBJBHN(JMKLFMHKNJN HLENOEFFOKD)
	{
		base.DDPPCKBJBHN(HLENOEFFOKD);
		IBHKELEBGGP();
		FDMGGGOHIFM();
	}

	public void EKAPGCHIKMP(bool HBDBPEHOLAP, bool LCLMAJGCADD = false)
	{
		if (JCPEEIGOKKF())
		{
			LJPIDECHBCG hCPOADIFHII = HLOFELBABKB.FJAFKHJABON(this, JMIBAFKJDJF: false);
			Singleton<LLDABKLNGOM>.Instance.AHKDAIECCMM?.PGAGEKFONLL(hCPOADIFHII);
		}
		LNNLPNAHFGH = HBDBPEHOLAP;
		FFKMJAGFILL?.EKAPGCHIKMP(HBDBPEHOLAP, LCLMAJGCADD);
		CBFKEDIKMII.DIKKGLMDMIN().Remove(this);
		TickManager.IMEHFOJFKKB.BJNEOJNPEPI(this);
	}

	public int KALAKEACIPL()
	{
		return OOFNHKBPKHK.DIODKDCNOPM;
	}

	public float MLHKADFJLFG()
	{
		return DNFPLPJENID;
	}

	private void OFHCKDNPMNL(int INBEPFFJIJG)
	{
		JPLIIDPIKBM(INBEPFFJIJG);
	}

	public int JDNBNOOPFOA()
	{
		return OOFNHKBPKHK.BJHIGAPDGBP;
	}

	public void JPLIIDPIKBM(int INBEPFFJIJG)
	{
		switch ((HEEMOLOLINA)OOFNHKBPKHK.AMJKFOBFANP)
		{
		case HEEMOLOLINA.NoAdd:
			break;
		case HEEMOLOLINA.NotChangeTime:
			GIMBDDPOLPK += INBEPFFJIJG;
			if (CBFKEDIKMII != null)
			{
				FDMGGGOHIFM();
			}
			break;
		case HEEMOLOLINA.ChangeAll:
			KIAHAJOPBGL = 0f;
			GIMBDDPOLPK += INBEPFFJIJG;
			if (CBFKEDIKMII != null)
			{
				IBHKELEBGGP();
				FDMGGGOHIFM();
			}
			break;
		}
	}

	public int IGKNLNMFBCF()
	{
		return CGEMHMDNGBH.BBENFCPEDII(HLOFELBABKB.LFJCBBNFKIB(OOFNHKBPKHK.KNNLEEGHJAI, (BFGKEMILACB.Count > 0) ? BFGKEMILACB : MCBHNPHGENA, CBFKEDIKMII));
	}

	private float FHFPGGDDHCE()
	{
		return HLOFELBABKB.LFJCBBNFKIB(OOFNHKBPKHK.FJGEBJEBPJG, (BFGKEMILACB.Count > 0) ? BFGKEMILACB : MCBHNPHGENA, CBFKEDIKMII);
	}

	public void OKLKJLAPMGP(float PBJNMIALFIJ, float AOBPMBEANDC)
	{
		KIAHAJOPBGL += PBJNMIALFIJ;
		if (DNFPLPJENID > 0f && KIAHAJOPBGL >= DNFPLPJENID - CKMIGLNLFDP)
		{
			EKAPGCHIKMP(HBDBPEHOLAP: true);
		}
		if (FFKMJAGFILL != null && !FFKMJAGFILL.LNNLPNAHFGH)
		{
			FFKMJAGFILL.MBPKIKLANAJ(PBJNMIALFIJ, CBFKEDIKMII);
		}
	}

	public float MJDKAKKJFIJ()
	{
		return KIAHAJOPBGL;
	}

	private bool JCPEEIGOKKF()
	{
		if (CBFKEDIKMII is OCGAJBLMNAC)
		{
			return !(CBFKEDIKMII is NDJJBNPAELA);
		}
		return false;
	}

	private int GDOAJILECCL(int OGLJJFKJLIO)
	{
		RepeatedField<int> repeatedField = LKPKEOCIFAI.LJOGMPKBAPP.GetDataById(OOFNHKBPKHK.BJHIGAPDGBP)?.BJHIGAPDGBP;
		if (repeatedField != null)
		{
			for (int i = 0; i < repeatedField.Count; i++)
			{
				LKBAIMDPCLA dataById = LKPKEOCIFAI.OFBFHBKKPCA.GetDataById(repeatedField[i]);
				if (dataById.AKPDMDMOEBL == OGLJJFKJLIO)
				{
					return dataById.BJHIGAPDGBP;
				}
			}
		}
		return -1;
	}

	private void IBHKELEBGGP()
	{
		DNFPLPJENID = FHFPGGDDHCE();
		CKMIGLNLFDP = LDLDGHMEECG();
		if (DNFPLPJENID > 0f && !LDMAPJCJJBA)
		{
			LDMAPJCJJBA = true;
			TickManager.IMEHFOJFKKB.DKPIJOFJJNI(this);
		}
	}

	public ANKGNOJFCMD NGNENMAGGEC()
	{
		return FFKMJAGFILL;
	}

	public int CKFJEAHGBBK()
	{
		if (GIMBDDPOLPK <= IGKNLNMFBCF())
		{
			return GIMBDDPOLPK;
		}
		return IGKNLNMFBCF();
	}

	private ANKGNOJFCMD EGHPPCJIHKA(LKBAIMDPCLA FIKEACJJCLF)
	{
		ANKGNOJFCMD aNKGNOJFCMD = Singleton<DGECAIEOKKE>.Instance.IDENILMHLFJ((NBCKPKBLDHA)FIKEACJJCLF.MGECHKNIMJO);
		if (aNKGNOJFCMD == null)
		{
			return null;
		}
		aNKGNOJFCMD.LEHMAPKLIKO(FIKEACJJCLF.BJHIGAPDGBP, CBFKEDIKMII);
		return aNKGNOJFCMD;
	}

	public static string GDMJIBDIKEN(NBCKPKBLDHA PEDPBELODOD)
	{
		return PEDPBELODOD switch
		{
			NBCKPKBLDHA.CreateSelf => "自身创建的时候", 
			NBCKPKBLDHA.AddBuff => "添加buff的时候", 
			NBCKPKBLDHA.AfterFire => "主动发射子弹后触发", 
			NBCKPKBLDHA.BulletHited => "主动发射子弹命中后触发", 
			NBCKPKBLDHA.BeforeDead => "死亡前触发", 
			NBCKPKBLDHA.GetShieldHp => "拥有临时生命值时触发", 
			NBCKPKBLDHA.BeHit => "受击时触发", 
			NBCKPKBLDHA.KillFixedNum => "击杀一定数量的敌人后触发", 
			NBCKPKBLDHA.UpGrade => "升级时触发", 
			NBCKPKBLDHA.InitiativeBulletDestory => "主动子弹销毁时触发", 
			NBCKPKBLDHA.AttrChange => "属性变化", 
			NBCKPKBLDHA.GetDrop => "拾取一定数量的拾取物后触发", 
			NBCKPKBLDHA.MonsterBorn => "怪物出生时", 
			NBCKPKBLDHA.HpHasChange => "玩家playerHp发生改变", 
			NBCKPKBLDHA.SheildHpExpend => "临时生命被消耗", 
			NBCKPKBLDHA.BulletHitWithBuffId => "子弹命中指定buff单位", 
			NBCKPKBLDHA.KillNumWithBuffId => "击杀拥有指定buff的敌人x数量", 
			NBCKPKBLDHA.AfterMoveDistance => "移动一定距离后", 
			NBCKPKBLDHA.AfterStaticTime => "静止x秒后触发", 
			NBCKPKBLDHA.AfterStaticMove => "静止后移动时触发", 
			_ => "未知触发类型", 
		};
	}

	public void HECFJJOGKNP(int INBEPFFJIJG)
	{
		GIMBDDPOLPK += INBEPFFJIJG;
		IBHKELEBGGP();
		FDMGGGOHIFM();
	}

	private float LDLDGHMEECG()
	{
		return HLOFELBABKB.LFJCBBNFKIB(OOFNHKBPKHK.HKGMKIIJJAE, (BFGKEMILACB.Count > 0) ? BFGKEMILACB : MCBHNPHGENA, CBFKEDIKMII);
	}
}
