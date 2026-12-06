using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.Playables;

public abstract class JENFJHDLHHO : LFLLPMBIKGI
{
	protected readonly INNEPKDCCGK PEIMNEINELE;

	protected HCMEGELGGDA HPAFCLOADNP;

	protected PlayableDirector EFNDAKEGJKM;

	protected GameObject JFBLHAEAFBO;

	private OIHCGDHOFOO DACBOICIEFH;

	private GameObject PMBKJNLOAKI;

	private GameObject DIOHKMLDKFM;

	protected Vector3 LCBNCENBMPG;

	protected Vector3 AGEMJKIIPJH;

	private JIOOIDKNHCO AIKPLDAEOAG;

	private Vector3 OBGDHNJGJJK;

	private Vector3 ODKHGKCBDLF;

	protected void PKBFCMHNHAO()
	{
		if (PMBKJNLOAKI != null)
		{
			PMBKJNLOAKI.GetComponent<LODCustomGroup>()?.FOILKELLMPC(1);
		}
		if (DACBOICIEFH != null)
		{
			DACBOICIEFH.JEMOHMDKCNI.KEDKDBNFCJF = ODKHGKCBDLF;
			DACBOICIEFH.JEMOHMDKCNI.BMPKMJAHGJB = OBGDHNJGJJK;
			DACBOICIEFH.JEMOHMDKCNI.ACPDBHOHOEF.DOPNDNCHIAB = true;
			DACBOICIEFH.JEMOHMDKCNI.PPLFOJFOEFD.OFELFAJCNEG = false;
			DACBOICIEFH.JEMOHMDKCNI.ACPDBHOHOEF.OFEOOINBPKE();
			DACBOICIEFH.JEMOHMDKCNI.FOILKELLMPC(1);
		}
		if (DACBOICIEFH == null && PMBKJNLOAKI != null)
		{
			HGDAPNHKOBM hGDAPNHKOBM = HPAFCLOADNP.JEMOHMDKCNI.CIENNEBFEHB.DJLBNPHAHOE();
			hGDAPNHKOBM.HGNEHDNOFMH = 4u;
			if (AIKPLDAEOAG != null)
			{
				AIKPLDAEOAG.NIJCKENBIHJ();
				AIKPLDAEOAG = null;
			}
			Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.ILNCDBKKCJG(new OHMJJOBIMHE(hGDAPNHKOBM, HPAFCLOADNP.GEHDGIPELJC, HPAFCLOADNP.GOOJKACKHMK), PMBKJNLOAKI);
		}
		if (DIOHKMLDKFM != null && DIOHKMLDKFM.GetComponent<Animator>() != null)
		{
			Object.DestroyImmediate(DIOHKMLDKFM.GetComponent<Animator>());
		}
		PMBKJNLOAKI = null;
		DACBOICIEFH = null;
		DIOHKMLDKFM = null;
	}

	protected JENFJHDLHHO(INNEPKDCCGK LBAGFFMFJLC, NKHLABCOKNA DOHNFJGIJDP)
	{
		PEIMNEINELE = LBAGFFMFJLC;
		HPAFCLOADNP = LBAGFFMFJLC.NKGFNBPBCGI<JPIBEPHOMCD>().EPNMLFLMPJF(DOHNFJGIJDP.OLGAMPAGFCE);
	}

	protected void AOPGEAKBLNI()
	{
		if (FEBFGMODJPK.HBIKDBCOJMC(EFNDAKEGJKM, "Mirage_Body"))
		{
			List<HCMEGELGGDA> list = global::CBJBMMNFNCJ<List<HCMEGELGGDA>>.BPNNBLKPKGL();
			list.Clear();
			Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.FIODGKHBNAF(HPAFCLOADNP.HPMLIOLJFFH, list);
			foreach (HCMEGELGGDA item2 in list)
			{
				if (!item2.LADOMFNPHAO && item2.JEMOHMDKCNI != null && !(item2.JEMOHMDKCNI.JLJJLHALGAD == null) && item2 is OIHCGDHOFOO oIHCGDHOFOO && oIHCGDHOFOO.KJHHMPMPNLN == HPAFCLOADNP)
				{
					DACBOICIEFH = oIHCGDHOFOO;
					oIHCGDHOFOO.JEMOHMDKCNI.ACPDBHOHOEF.DOPNDNCHIAB = false;
					oIHCGDHOFOO.JEMOHMDKCNI.PPLFOJFOEFD.OFELFAJCNEG = true;
					PMBKJNLOAKI = item2.JEMOHMDKCNI.JLJJLHALGAD as GameObject;
					ODKHGKCBDLF = DACBOICIEFH.JEMOHMDKCNI.KEDKDBNFCJF;
					OBGDHNJGJJK = DACBOICIEFH.JEMOHMDKCNI.BMPKMJAHGJB;
					item2.JEMOHMDKCNI.FOILKELLMPC(0, NFLBBPIPLCH: true);
				}
			}
			if (PMBKJNLOAKI == null)
			{
				PMBKJNLOAKI = JJIHCAPFEHO.JAFLKLEDPLA(HPAFCLOADNP);
				if (PMBKJNLOAKI != null)
				{
					List<Renderer> list2 = new List<Renderer>();
					for (int i = 0; i <= 1; i++)
					{
						Renderer renderer = JJIHCAPFEHO.JGNCEDFAIHC(PMBKJNLOAKI, HPAFCLOADNP.GOOJKACKHMK, i)?.GetComponent<Renderer>();
						if (renderer != null)
						{
							list2.Add(renderer);
						}
					}
					Transform transform = PMBKJNLOAKI.transform.Find("Weapon");
					if (transform != null)
					{
						Renderer[] componentsInChildren = transform.GetComponentsInChildren<Renderer>();
						foreach (Renderer item in componentsInChildren)
						{
							list2.Add(item);
						}
					}
					AIKPLDAEOAG = new JIOOIDKNHCO(list2);
					AIKPLDAEOAG.NNGHNNEAEMH(Singleton<JIHMNDGPNMF>.Instance.MBGKFNGPJBI());
				}
			}
			if (PMBKJNLOAKI == null)
			{
				Debug.LogError("mirageGameObject加载失败");
				return;
			}
			PMBKJNLOAKI.transform.position = LCBNCENBMPG;
			PMBKJNLOAKI.transform.forward = AGEMJKIIPJH;
			LODCustomGroup component = PMBKJNLOAKI.GetComponent<LODCustomGroup>();
			if (component != null)
			{
				component.FOILKELLMPC(0);
			}
			Animator component2 = PMBKJNLOAKI.GetComponent<Animator>();
			if (!FEBFGMODJPK.MBGPIAIBCJA(EFNDAKEGJKM, component2, "Mirage_Body"))
			{
				Debug.LogError("演出Timeline" + EFNDAKEGJKM.gameObject.name + "里没有找到名为Mirage_Body的轨道！", EFNDAKEGJKM);
			}
		}
		if (!(PMBKJNLOAKI != null) || !FEBFGMODJPK.HBIKDBCOJMC(EFNDAKEGJKM, "Mirage_Weapon"))
		{
			return;
		}
		DIOHKMLDKFM = JJIHCAPFEHO.JGNCEDFAIHC(PMBKJNLOAKI, HPAFCLOADNP.GOOJKACKHMK, 0);
		if (DIOHKMLDKFM == null)
		{
			Debug.LogError("mirageWeapon加载失败");
			return;
		}
		Animator iMBDBDFDNLH = DIOHKMLDKFM.GGIKAPJFCNL<Animator>();
		if (!FEBFGMODJPK.MBGPIAIBCJA(EFNDAKEGJKM, iMBDBDFDNLH, "Mirage_Weapon"))
		{
			Debug.LogError("演出Timeline" + EFNDAKEGJKM.gameObject.name + "里没有找到名为Mirage_Weapon的轨道！", EFNDAKEGJKM);
		}
	}
}
