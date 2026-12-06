using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.FixedMath;
using GF2.Message;
using UnityEngine;

public class MJDBCJAFDFE : FMABEJIKOKB, JFFCBHPKHEL, KJKCOMAABEA
{
	public class CGPPNGDIHIG
	{
		[CompilerGenerated]
		private int NOLPFDJFOIJ__BackingField;

		[CompilerGenerated]
		private int JBHHLNOJGOG__BackingField;

		[CompilerGenerated]
		private float HGPCNFJMLKC__BackingField;

		[CompilerGenerated]
		private float KFIBDICNDLO__BackingField;

		public int GLMHFKJLMDP
		{
			[CompilerGenerated]
			get
			{
				return NOLPFDJFOIJ__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				NOLPFDJFOIJ__BackingField = value;
			}
		}

		public int DJNFPLOFLIE
		{
			[CompilerGenerated]
			get
			{
				return JBHHLNOJGOG__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				JBHHLNOJGOG__BackingField = value;
			}
		}

		public float BCFDPBHBALF
		{
			[CompilerGenerated]
			get
			{
				return HGPCNFJMLKC__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				HGPCNFJMLKC__BackingField = value;
			}
		}

		public float FFOCAJJHHKB
		{
			[CompilerGenerated]
			get
			{
				return KFIBDICNDLO__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				KFIBDICNDLO__BackingField = value;
			}
		}

		public CGPPNGDIHIG(int DJNFPLOFLIE, int GLMHFKJLMDP)
		{
			this.GLMHFKJLMDP = GLMHFKJLMDP;
			this.DJNFPLOFLIE = DJNFPLOFLIE;
		}

		public void JOJKLMHPBEM(float ODLGJBEFNKN)
		{
			FFOCAJJHHKB = ODLGJBEFNKN - BCFDPBHBALF;
			BCFDPBHBALF = ODLGJBEFNKN;
		}
	}

	[CompilerGenerated]
	private sealed class IHHGMEHHPBJ
	{
		public MJDBCJAFDFE _003C_003E4__this;

		public int curAreaId;

		public DGKGADOHDMJ curDzRoom;

		internal void IEELNEFOHHI(bool success)
		{
			if (success)
			{
				_003C_003E4__this.AFCBONIDECP.Add(curAreaId, value: true);
			}
			Singleton<MessageSystemEx>.Instance.SendMessage(110060u, curAreaId);
			_003C_003E4__this.MJPMAMFFIAN(IHFBLBCKPEO.DzCameraState, 301040u, curDzRoom);
		}

		public IHHGMEHHPBJ()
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

	protected BDMBBEEBBJP OGAHJJLDFAI;

	private int PDDJEEIMJIL;

	private float LOKMKBEJCIN = 1f;

	private float BAIILEDIBOA;

	private HashSet<BDMBBEEBBJP> IEOBJMGHCAM = new HashSet<BDMBBEEBBJP>();

	private HashSet<BDMBBEEBBJP> JNLMPKBCDIJ = new HashSet<BDMBBEEBBJP>();

	private HashSet<BDMBBEEBBJP> EKCKPICCMPC = new HashSet<BDMBBEEBBJP>();

	private Dictionary<int, CGPPNGDIHIG> LOGMGIDHDEO = new Dictionary<int, CGPPNGDIHIG>();

	private Dictionary<int, Dictionary<int, CGPPNGDIHIG>> MDPDDAHMHME = new Dictionary<int, Dictionary<int, CGPPNGDIHIG>>();

	private Dictionary<int, bool> AFCBONIDECP = new Dictionary<int, bool>();

	private global::CBJBMMNFNCJ<ALJIKAHIJIO> MHLGICNIOFG = new global::CBJBMMNFNCJ<ALJIKAHIJIO>(10);

	private void BNDNNGAPHMG(int GFOOKNJODLJ, DGKGADOHDMJ PGEFFGGLIJO, BDMBBEEBBJP DNDKMFEANLJ)
	{
		IHHGMEHHPBJ CS_0024_003C_003E8__locals11 = new IHHGMEHHPBJ();
		CS_0024_003C_003E8__locals11._003C_003E4__this = this;
		CS_0024_003C_003E8__locals11.curAreaId = GFOOKNJODLJ;
		CS_0024_003C_003E8__locals11.curDzRoom = PGEFFGGLIJO;
		if (DMAIBPDOCDD.DBHMFICPLEC.FPIOIHDBDNE.IJPBNGKKNBN(JDHFEOIGKOI.PlayEnterBattlePerform) || DMAIBPDOCDD.DBHMFICPLEC.FPIOIHDBDNE.IJPBNGKKNBN(JDHFEOIGKOI.DzGameSettle))
		{
			return;
		}
		if (!DMAIBPDOCDD.DBHMFICPLEC.FPIOIHDBDNE.IJPBNGKKNBN(JDHFEOIGKOI.IsReconnectDzGame))
		{
			if (DNDKMFEANLJ == null || DNDKMFEANLJ.DOFMJJNEHJK == ICKNDEEKFDO.Destroy)
			{
				return;
			}
			new AKOOGMGHPGE(DNDKMFEANLJ, (bool success) =>
			{
				if (success)
				{
					CS_0024_003C_003E8__locals11._003C_003E4__this.AFCBONIDECP.Add(CS_0024_003C_003E8__locals11.curAreaId, value: true);
				}
				Singleton<MessageSystemEx>.Instance.SendMessage(110060u, CS_0024_003C_003E8__locals11.curAreaId);
				CS_0024_003C_003E8__locals11._003C_003E4__this.MJPMAMFFIAN(IHFBLBCKPEO.DzCameraState, 301040u, CS_0024_003C_003E8__locals11.curDzRoom);
			}, CS_0024_003C_003E8__locals11.curAreaId, GALBENAGFEI).AAPECOGNIOC(IHFBLBCKPEO.DzCameraState);
		}
		else
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(110060u, CS_0024_003C_003E8__locals11.curAreaId);
			MJPMAMFFIAN(IHFBLBCKPEO.DzCameraState, 301040u, CS_0024_003C_003E8__locals11.curDzRoom);
		}
	}

	public void OMPIIGHOHFL(DMKIJJNKNLA MOOIAKONNFG, BDMBBEEBBJP LHNLBNABPBD)
	{
		if (MOOIAKONNFG == DMKIJJNKNLA.Guide)
		{
			IEOBJMGHCAM.Add(LHNLBNABPBD);
		}
	}

	public void MAKOAMNJHFF(uint CPMNBHEACOO)
	{
		BEEGGNBPIMD(301094u, CPMNBHEACOO);
	}

	private void DPFIFFGLPOC(BDMBBEEBBJP LHNLBNABPBD)
	{
		int num = OGAHJJLDFAI.COAJIAIFHLN.FHLDLJFHCML.PPPFEEDEDIK();
		if (DMAIBPDOCDD.JOFCDBFLMNO.PLOMCILFBBK.BLKOEBLOPKK(num, out var FDDMBOMMIPI))
		{
			if (FDDMBOMMIPI.OFDHGCNOHGB == LIBKHDKBKHE.BossRoom)
			{
				BNDNNGAPHMG(num, FDDMBOMMIPI, LHNLBNABPBD);
			}
		}
	}

	public void LFBLPAHKHEM(uint GLMHFKJLMDP, uint JJHIEGJDPCP, uint IMBDBDFDNLH)
	{
		if (!MDPDDAHMHME.TryGetValue((int)GLMHFKJLMDP, out var value))
		{
			value = new Dictionary<int, CGPPNGDIHIG>();
			MDPDDAHMHME.Add((int)GLMHFKJLMDP, value);
		}
		if (!value.TryGetValue((int)JJHIEGJDPCP, out var value2))
		{
			value2 = new CGPPNGDIHIG((int)JJHIEGJDPCP, (int)GLMHFKJLMDP);
			value.set_Item((int)JJHIEGJDPCP, value2);
		}
		value2.JOJKLMHPBEM(IMBDBDFDNLH);
		BEEGGNBPIMD(301042u, value2);
	}

	private void NPOGLADCANP(DGDGLHGLCLC IAIFFMAPALJ)
	{
		if (OGAHJJLDFAI != null)
		{
			BEEGGNBPIMD(301044u, OGAHJJLDFAI);
			int num = OGAHJJLDFAI.COAJIAIFHLN.FHLDLJFHCML.PPPFEEDEDIK();
			if (num != PDDJEEIMJIL)
			{
				Singleton<MessageSystemEx>.Instance.SendMessage(110060u, num);
				CIPCGKMKBKK(num, PDDJEEIMJIL);
				PDDJEEIMJIL = num;
			}
		}
	}

	public void NDDAKDBONJE(BDMBBEEBBJP DNDKMFEANLJ)
	{
		BEEGGNBPIMD(301043u, DNDKMFEANLJ, OGAHJJLDFAI);
	}

	private bool GALBENAGFEI(int GMIJPBBOKEE)
	{
		return AFCBONIDECP.ContainsKey(GMIJPBBOKEE);
	}

	private void MJPMAMFFIAN(IHFBLBCKPEO PEBIEFNMIGM, uint CNENGNCGGEA, object KLEKEKBHFIK, object FCMKJABEDAA = null)
	{
		new ALJIKAHIJIO(CNENGNCGGEA, KLEKEKBHFIK, FCMKJABEDAA).DKFGGMGIDHM(PEBIEFNMIGM);
	}

	private void BEEGGNBPIMD(uint CNENGNCGGEA, object KLEKEKBHFIK, object FCMKJABEDAA = null)
	{
		ALJIKAHIJIO aLJIKAHIJIO = MHLGICNIOFG.KIOMHMGBHLJ();
		aLJIKAHIJIO.KBLCJDNEPII(CNENGNCGGEA, KLEKEKBHFIK, FCMKJABEDAA, OLLCCEODAKE);
		aLJIKAHIJIO.DGFCIHCNDKP();
	}

	private void OLLCCEODAKE(ALJIKAHIJIO KJCIAFAIAHF)
	{
		MHLGICNIOFG?.GCOIBHGFMOC(KJCIAFAIAHF);
	}

	public void DKHNCKMDAOI(DMKIJJNKNLA MOOIAKONNFG, BDMBBEEBBJP LHNLBNABPBD)
	{
		if (MOOIAKONNFG == DMKIJJNKNLA.Guide)
		{
			IEOBJMGHCAM.Remove(LHNLBNABPBD);
		}
	}

	private void GENNCJNKMLB(float LNMBPJHDCHD)
	{
		BAIILEDIBOA += LNMBPJHDCHD;
		if (BAIILEDIBOA < LOKMKBEJCIN)
		{
			return;
		}
		BAIILEDIBOA = 0f;
		foreach (BDMBBEEBBJP item in IEOBJMGHCAM)
		{
			if (item == null)
			{
				EKCKPICCMPC.Add(item);
			}
			else if ((!item.PEELCAIIGNC() || item.DIMLPEDMIBI.DDKIJEEJJIM()) && DMAIBPDOCDD.CNEGNMJOJDI.APILLHCGNJF(item))
			{
				float a = DMAIBPDOCDD.OAENGIFIFHA.JBEAHFDLHAI() * 100f;
				float b = LKPKEOCIFAI.FNDKCHDODEH.AILKDHPOEGG;
				float num = Mathf.Min(a, b);
				if (!fix64.FNCJFNAMCBH(DMAIBPDOCDD.CNEGNMJOJDI.FMAOECIGFBO(item, OGAHJJLDFAI, JHHDGEAOBGG: true), fix64.MEKONCAOKFG(num * num)))
				{
					BEEGGNBPIMD(301035u, item);
					EKCKPICCMPC.Add(item);
				}
			}
		}
		foreach (BDMBBEEBBJP item2 in EKCKPICCMPC)
		{
			IEOBJMGHCAM.Remove(item2);
			if (item2 != null)
			{
				JNLMPKBCDIJ.Add(item2);
			}
		}
		EKCKPICCMPC.Clear();
		foreach (BDMBBEEBBJP item3 in JNLMPKBCDIJ)
		{
			if (item3 == null)
			{
				EKCKPICCMPC.Add(item3);
				continue;
			}
			if (item3.NOKINELJHBP())
			{
				EKCKPICCMPC.Add(item3);
				continue;
			}
			if (!DMAIBPDOCDD.CNEGNMJOJDI.APILLHCGNJF(item3))
			{
				EKCKPICCMPC.Add(item3);
				continue;
			}
			float a2 = DMAIBPDOCDD.OAENGIFIFHA.JBEAHFDLHAI() * 100f;
			float b2 = LKPKEOCIFAI.FNDKCHDODEH.AILKDHPOEGG;
			float num2 = Mathf.Min(a2, b2);
			if (fix64.FNCJFNAMCBH(DMAIBPDOCDD.CNEGNMJOJDI.FMAOECIGFBO(item3, OGAHJJLDFAI, JHHDGEAOBGG: true), fix64.MEKONCAOKFG(num2 * num2)))
			{
				EKCKPICCMPC.Add(item3);
			}
		}
		foreach (BDMBBEEBBJP item4 in EKCKPICCMPC)
		{
			JNLMPKBCDIJ.Remove(item4);
			if (item4 != null)
			{
				IEOBJMGHCAM.Add(item4);
			}
		}
		EKCKPICCMPC.Clear();
	}

	internal void LHBBNPMLHHG(uint ANGGCFPLCIJ)
	{
		BEEGGNBPIMD(301092u, ANGGCFPLCIJ);
	}

	public override void Init()
	{
		MEIGKFFGNAO.MKCMJMIJBOI.BKLNOBHICGJ(NPOGLADCANP);
		Singleton<MessageSystemEx>.Instance.AddListener(1000035u, OPPLLHMPKEK);
		MEIGKFFGNAO.CBCMMOMCHAJ.BKLNOBHICGJ(DPFIFFGLPOC);
		FPBFKNMHPJF.HJDOGMMOIGF.DBGOLOGCEBL.MODJBIPIJDB(KMPJBPKICKI);
		FPBFKNMHPJF.HJDOGMMOIGF.GGOCPEJEPNA.BKLNOBHICGJ(LFBLPAHKHEM);
	}

	private void KMPJBPKICKI(NIHDAEAFJCK JJHIEGJDPCP, uint JOCLPKEJGPM, uint MBDGOKCACLG)
	{
		CGPPNGDIHIG value = null;
		if (!LOGMGIDHDEO.TryGetValue((int)JJHIEGJDPCP, out value))
		{
			value = new CGPPNGDIHIG((int)JJHIEGJDPCP, 0);
			LOGMGIDHDEO.set_Item((int)JJHIEGJDPCP, value);
		}
		value.JOJKLMHPBEM(JOCLPKEJGPM);
		BEEGGNBPIMD(301041u, value);
	}

	public void KJODNNNEFBG()
	{
		MJPMAMFFIAN(IHFBLBCKPEO.DzStart, 301055u, DMAIBPDOCDD.BNNAOFANOEO.JIIPEPEMJPO);
	}

	public void GMLIDEGFIOM(fix64 PHLIBECGKMO, fix64 FFABEPFMOEI)
	{
		GENNCJNKMLB(fix64.EPKDOJLJKKD(PHLIBECGKMO, FFABEPFMOEI).AEGDKGKFIEC());
	}

	private void OPPLLHMPKEK(DNJBEJGCEKM DKMPBDOFJNA)
	{
		BEEGGNBPIMD(301045u, DKMPBDOFJNA.PGLIFEADPLM);
	}

	public void PGNJMENPDIH(List<ENHANIIMJNA> HFNJCCGIJNB)
	{
		BEEGGNBPIMD(301090u, HFNJCCGIJNB);
	}

	private void CIPCGKMKBKK(int GFOOKNJODLJ, int EBGJFBGJDKE)
	{
		if (!DMAIBPDOCDD.JOFCDBFLMNO.PLOMCILFBBK.BLKOEBLOPKK(GFOOKNJODLJ, out var FDDMBOMMIPI))
		{
			return;
		}
		DMAIBPDOCDD.CNEGNMJOJDI.NPGJOLGAIPL(FDDMBOMMIPI);
		switch (FDDMBOMMIPI.OFDHGCNOHGB)
		{
		case LIBKHDKBKHE.BattleRoom:
			if (!FDDMBOMMIPI.GOJEBGBGHFL())
			{
				CHJKJFJFAFM cHJKJFJFAFM = new CHJKJFJFAFM();
				cHJKJFJFAFM.DMLAAAJAFLL = new object[2]
				{
					IDNKDAHDCBA.EnterNewRoom,
					903491
				};
				CHJKJFJFAFM fCMKJABEDAA = cHJKJFJFAFM;
				DMAIBPDOCDD.PGCECJFLBIG.KMNADPMNPJA(JMEPNBPMMML.DzMainTips, fCMKJABEDAA);
			}
			break;
		case LIBKHDKBKHE.PoisonGasRoom:
		{
			CHJKJFJFAFM cHJKJFJFAFM = new CHJKJFJFAFM();
			cHJKJFJFAFM.DMLAAAJAFLL = new object[2]
			{
				IDNKDAHDCBA.EnterNewRoom,
				903492
			};
			CHJKJFJFAFM fCMKJABEDAA2 = cHJKJFJFAFM;
			DMAIBPDOCDD.PGCECJFLBIG.KMNADPMNPJA(JMEPNBPMMML.DzMainTips, fCMKJABEDAA2);
			break;
		}
		case LIBKHDKBKHE.BossRoom:
		{
			if (DMAIBPDOCDD.LJDOEGJAKGD.OKCDMNFPBKC(GFOOKNJODLJ, out var OEAJKDKINKN))
			{
				BNDNNGAPHMG(GFOOKNJODLJ, FDDMBOMMIPI, OEAJKDKINKN);
			}
			break;
		}
		}
	}

	internal void MKIPMDMJMJI(int EHFDLFGJPFI)
	{
		BEEGGNBPIMD(301093u, EHFDLFGJPFI);
	}

	public override void Destroy()
	{
		FPBFKNMHPJF.HJDOGMMOIGF.DBGOLOGCEBL.NHHMLMMACDK(KMPJBPKICKI);
		FPBFKNMHPJF.HJDOGMMOIGF.GGOCPEJEPNA.MODICEEOPPK(LFBLPAHKHEM);
		Singleton<MessageSystemEx>.Instance.RemoveListener(1000035u, OPPLLHMPKEK);
		MEIGKFFGNAO.CBCMMOMCHAJ.MODICEEOPPK(DPFIFFGLPOC);
		MEIGKFFGNAO.MKCMJMIJBOI.MODICEEOPPK(NPOGLADCANP);
		IEOBJMGHCAM.Clear();
		JNLMPKBCDIJ.Clear();
		EKCKPICCMPC.Clear();
		MHLGICNIOFG?.FCPGOMPBDOK(0);
	}

	public bool BHLBEJBMKPI()
	{
		return true;
	}

	public MJDBCJAFDFE(BDMBBEEBBJP AGFOOEIJDHF)
		: base(AGFOOEIJDHF)
	{
		OGAHJJLDFAI = GIHKAGKCKEL;
	}

	public void DFGJMFJCAEJ(BDMBBEEBBJP JFBOPDPJMIN, uint DCNCKLOKFJM)
	{
		BEEGGNBPIMD(301046u, JFBOPDPJMIN, DCNCKLOKFJM);
	}
}
