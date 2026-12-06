using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using AVG3DSystem;
using CommonFrameWork;
using GF2.Message;
using Google.Protobuf.Collections;
using Lobby.World;
using LogEngine;
using UnityEngine;

public class BKEHAFOPMIA : Singleton<BKEHAFOPMIA>
{
	[CompilerGenerated]
	private sealed class PLGDDKODCFC
	{
		public BKEHAFOPMIA _003C_003E4__this;

		public BIMHIAPDNGO avg3DMetaData;

		internal void PBMELNGAAIH(object obj)
		{
			_003C_003E4__this.DAPLOMDAHIK = false;
		}

		public PLGDDKODCFC()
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

		internal void IBIIPDHLLJP()
		{
			Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.ANKIKPLJDEB(1f);
			AVG3DMainSystem.IMEHFOJFKKB.PLHHPCEHPML(avg3DMetaData);
		}

		internal void NBAGMEGIKJD()
		{
			_003C_003E4__this.LNOFIMJCLBF();
		}

		internal void HMNCDBIOGGE()
		{
			_003C_003E4__this.JEPPCAKGIGJ?.OFCHJEBIIKP();
			_003C_003E4__this.JEPPCAKGIGJ = null;
			_003C_003E4__this.DAPLOMDAHIK = false;
			_003C_003E4__this.GLBNIKILANP(() =>
			{
			});
		}
	}

	[CompilerGenerated]
	private sealed class FOEAEEHFMIA
	{
		public BKEHAFOPMIA _003C_003E4__this;

		public Action callback;

		public FOEAEEHFMIA()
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

		internal void MOJBCONJPAJ()
		{
			Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.ENBAFMLACDM(0.3f);
			if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.EEIEEAHLPLH == _003C_003E4__this.FNFCBFNIDGP)
			{
				MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.FJOCHNHAOLH(_003C_003E4__this.DOPDCKHCOBN, _003C_003E4__this.KKPLDDJMHDF);
			}
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.FGGOBLEBCAP(NMBFAHLNFFF: true);
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.EventManager.PABMNOPOPGP = false;
			callback?.Invoke();
			_003C_003E4__this.FNFCBFNIDGP = 0u;
		}
	}

	[CompilerGenerated]
	private sealed class HBNKPGCCPHI
	{
		public GKCBAPJODHF data;

		public BKEHAFOPMIA _003C_003E4__this;

		public HBNKPGCCPHI()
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

		internal void JLGKHFJNCED(int code)
		{
			if (code == -1000001)
			{
				if (data.OKJNCNPKMJO.Count > 0)
				{
					_003C_003E4__this.KHELBGLBGMD();
				}
				else
				{
					Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.OnCleanliness_RemoveCLEventData, null, null);
				}
			}
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct HEOJMBMEJEF
	{
		public List<HAFPHHJAOLK> sortedRecords;

		public DNGADFMMIEE gunLoveData;
	}

	[CompilerGenerated]
	private sealed class MBHBLDOLICJ
	{
		public uint gunId;

		public MBHBLDOLICJ()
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

		internal bool BDGBIEGNHDL(MOLPPOLJGOE g)
		{
			return g.OMPKIALFHKL == gunId;
		}
	}

	[CompilerGenerated]
	private sealed class APMMPOKNKOB
	{
		public List<uint> choosedGunIds;

		internal int GHFIMIOAEPF(MOLPPOLJGOE a, MOLPPOLJGOE b)
		{
			bool flag = choosedGunIds.IndexOf(a.OMPKIALFHKL) >= 0;
			bool flag2 = choosedGunIds.IndexOf(b.OMPKIALFHKL) >= 0;
			if (flag != flag2)
			{
				if (!flag)
				{
					return 1;
				}
				return -1;
			}
			return (b.ECBEBNHCIAK - b.MDEKOKKAEED).CompareTo(a.ECBEBNHCIAK - a.MDEKOKKAEED);
		}

		public APMMPOKNKOB()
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

	public ILNNGPOCBDD BGBGGKCDOJC;

	public long IAOOMKHPKAL;

	public List<MKHFHBDDPGC> DCFDFGIIGIN = new List<MKHFHBDDPGC>();

	public BPFLPEPFCEE MOJJDDMMIGE = new BPFLPEPFCEE();

	private bool DAPLOMDAHIK;

	private uint FNFCBFNIDGP;

	private Vector3 DOPDCKHCOBN = Vector3.zero;

	private Vector3 KKPLDDJMHDF = Vector3.zero;

	private MapField<uint, ILNNGPOCBDD.AMGOMDIFPNO.NNLNKMJOGEA> IJGPDOJALJM = new MapField<uint, ILNNGPOCBDD.AMGOMDIFPNO.NNLNKMJOGEA>();

	private AJKNCHEJGEA JEPPCAKGIGJ;

	public Dictionary<uint, List<(uint neighborRoom, uint doorId)>> ECGBGKKKGHP = new Dictionary<uint, List<(uint, uint)>>();

	public uint EBKFIDGMLLM => BGBGGKCDOJC.KJCIKGFCDEP;

	public void ICFHIKEFDLK()
	{
		MOJJDDMMIGE.ONCCNADKNHO = EECCAIEJDDD.None;
		MOJJDDMMIGE.EGMMPPMFOHG = 0u;
		MOJJDDMMIGE.OMLLHNECHED = 0u;
		MOJJDDMMIGE.DNCPHADKJMG = 0u;
	}

	public Vector3 BHLEINJEGBP()
	{
		Vector3 zero = Vector3.zero;
		uint num = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.EEIEEAHLPLH;
		uint dNCPHADKJMG = MOJJDDMMIGE.DNCPHADKJMG;
		if (num == dNCPHADKJMG)
		{
			if (MOJJDDMMIGE.ONCCNADKNHO == EECCAIEJDDD.Vitality)
			{
				NNIAJFAHOHP dataById = LKPKEOCIFAI.LHPBCFMNOPJ.GetDataById(MOJJDDMMIGE.EGMMPPMFOHG);
				if (dataById.ELICMKOKKFL == 623)
				{
					if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.GunNpcManager.GMDCLLADOAM != null && MonoSingleton<LobbyHelper>.IMEHFOJFKKB.GunNpcManager.GMDCLLADOAM.LLJMDMEOLKJ != null)
					{
						zero = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.GunNpcManager.GMDCLLADOAM.LLJMDMEOLKJ.transform.position;
						if (dataById.BDBGBONBKBI.Length >= 3)
						{
							zero += new Vector3((float)dataById.BDBGBONBKBI[0], (float)dataById.BDBGBONBKBI[1], (float)dataById.BDBGBONBKBI[2]);
						}
						MonoSingleton<LobbyHelper>.IMEHFOJFKKB.PartyItemsManager.CJOCCHEFILI(zero, MOJJDDMMIGE.ONCCNADKNHO, dataById.ELICMKOKKFL, dataById.GNOJAGDFLEL);
						return zero;
					}
				}
				else
				{
					List<uint> list = Singleton<BNBBMLJDNKF>.Instance.FAPLAKNLLPC(dNCPHADKJMG, dataById.ELICMKOKKFL);
					if (list.Count > 0)
					{
						uint num2 = list.get_Item(UnityEngine.Random.Range(0, list.Count));
						KIFAHDCJPML dataById2 = LKPKEOCIFAI.GCCFAOAADKO.GetDataById(num2);
						KOALNCOOKKG kOALNCOOKKG = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FurnitureMgr.IEIAFCGFBHG(dataById2.PMCABJDFNDH);
						if (kOALNCOOKKG != null)
						{
							Vector3 vector = kOALNCOOKKG.GBNCDMBLKMC().transform.TransformPoint(HJFIHDFHLNM.NFDAGKBGOFP(dataById2));
							if (dataById.BDBGBONBKBI.Length >= 3)
							{
								vector += new Vector3((float)dataById.BDBGBONBKBI[0], (float)dataById.BDBGBONBKBI[1], (float)dataById.BDBGBONBKBI[2]);
							}
							MonoSingleton<LobbyHelper>.IMEHFOJFKKB.PartyItemsManager.CJOCCHEFILI(vector, MOJJDDMMIGE.ONCCNADKNHO, dataById.ELICMKOKKFL, dataById.GNOJAGDFLEL);
							return vector;
						}
					}
				}
			}
			else if (MOJJDDMMIGE.ONCCNADKNHO == EECCAIEJDDD.Cleanliness)
			{
				GKCBAPJODHF dataById3 = LKPKEOCIFAI.DKNCNJIBOGH.GetDataById(MOJJDDMMIGE.OMLLHNECHED);
				if (dataById3.MEOBLINMHAE == 1)
				{
					AADILEOKBAK aADILEOKBAK = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.PartyItemsManager.OMOJADDIPLE(dataById3.IFBNBJDBGCH);
					if (aADILEOKBAK != null && aADILEOKBAK.AMGEEMKONGM != null)
					{
						zero = aADILEOKBAK.AMGEEMKONGM.transform.position;
						MonoSingleton<LobbyHelper>.IMEHFOJFKKB.PartyItemsManager.CJOCCHEFILI(zero, MOJJDDMMIGE.ONCCNADKNHO, 0u, IDJOLHPECMD: false);
						return zero;
					}
				}
				else if (dataById3.MEOBLINMHAE == 2)
				{
					AFNDNLGEJBF aFNDNLGEJBF = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.PartyItemsManager.BMPKOJIDJHP(dataById3.IFBNBJDBGCH);
					if (aFNDNLGEJBF != null && aFNDNLGEJBF.AMGEEMKONGM != null)
					{
						zero = aFNDNLGEJBF.AMGEEMKONGM.transform.position;
						MonoSingleton<LobbyHelper>.IMEHFOJFKKB.PartyItemsManager.CJOCCHEFILI(zero, MOJJDDMMIGE.ONCCNADKNHO, 0u, IDJOLHPECMD: false);
						return zero;
					}
				}
			}
		}
		else
		{
			uint num3 = OEOOJINENLI(num, dNCPHADKJMG);
			if (num3 != 0)
			{
				OOCMCAKJEOO oOCMCAKJEOO = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FurnitureMgr.HIBMCMKMJAK(num3);
				if (oOCMCAKJEOO != null && oOCMCAKJEOO.GBNCDMBLKMC() != null)
				{
					Transform transform = oOCMCAKJEOO.GBNCDMBLKMC().transform.Find("TracePoint_" + num);
					zero = ((!(transform == null)) ? transform.position : oOCMCAKJEOO.GBNCDMBLKMC().transform.position);
					if (MOJJDDMMIGE.ONCCNADKNHO == EECCAIEJDDD.Vitality)
					{
						NNIAJFAHOHP dataById4 = LKPKEOCIFAI.LHPBCFMNOPJ.GetDataById(MOJJDDMMIGE.EGMMPPMFOHG);
						MonoSingleton<LobbyHelper>.IMEHFOJFKKB.PartyItemsManager.CJOCCHEFILI(zero, MOJJDDMMIGE.ONCCNADKNHO, dataById4.ELICMKOKKFL);
					}
					else if (MOJJDDMMIGE.ONCCNADKNHO == EECCAIEJDDD.Cleanliness)
					{
						MonoSingleton<LobbyHelper>.IMEHFOJFKKB.PartyItemsManager.CJOCCHEFILI(zero, MOJJDDMMIGE.ONCCNADKNHO);
					}
					return zero;
				}
			}
		}
		return zero;
	}

	public bool ANBLLJCOING(uint IHCHOJFOAAJ)
	{
		if (Singleton<INJOENDPKPA>.Instance.BADHABIEAPK.TryGetValue(2u, out var value))
		{
			return !value.AILLJFKNAEJ.Contains(IHCHOJFOAAJ);
		}
		return true;
	}

	public void HIEEPMPIBJD()
	{
		ICFHIKEFDLK();
		DAPLOMDAHIK = false;
		JEPPCAKGIGJ?.OFCHJEBIIKP();
		JEPPCAKGIGJ = null;
	}

	private void GIOFCHKKHFJ(GKCBAPJODHF DMLAAAJAFLL)
	{
		_ = 5;
		/*Error near IL_0001: Unknown opcode: 0xEC*/;
	}

	public void DICGJPDJEME(uint EBIKBKEKOHI, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		MBDEDFOIJOI mBDEDFOIJOI = new MBDEDFOIJOI();
		mBDEDFOIJOI.EGMMPPMFOHG = EBIKBKEKOHI;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(mBDEDFOIJOI, JJKNCOLEFOO);
	}

	public LJJEAEFGPCO NJANNGFLOCI(MKHFHBDDPGC LBCLNAGMJJH)
	{
		LJJEAEFGPCO result = LJJEAEFGPCO.None;
		if (LBCLNAGMJJH.KAALFCONENL.OFCHBADIANN == ILNNGPOCBDD.AMGOMDIFPNO.NPDLNLNKHCJ.Chasing && LBCLNAGMJJH.MCLEDFNPEPE.Count > LBCLNAGMJJH.KAALFCONENL.FHCCAHFHDEL.Count && MOJJDDMMIGE.ONCCNADKNHO != EECCAIEJDDD.Vitality)
		{
			result = LJJEAEFGPCO.Tracking;
		}
		else if (LBCLNAGMJJH.KAALFCONENL.OFCHBADIANN == ILNNGPOCBDD.AMGOMDIFPNO.NPDLNLNKHCJ.Chasing && LBCLNAGMJJH.MCLEDFNPEPE.Count <= LBCLNAGMJJH.KAALFCONENL.FHCCAHFHDEL.Count)
		{
			result = LJJEAEFGPCO.CanReceive;
		}
		else if (LBCLNAGMJJH.KAALFCONENL.FHCCAHFHDEL.Count == 0 && LBCLNAGMJJH.KAALFCONENL.OFCHBADIANN == ILNNGPOCBDD.AMGOMDIFPNO.NPDLNLNKHCJ.None && LBCLNAGMJJH.KAALFCONENL.CCNOIABIKMH != 0)
		{
			result = LJJEAEFGPCO.Complete;
		}
		return result;
	}

	private void BIIODGFDLNM(KAEHAHOPEJM BPNAMLNEDMJ)
	{
		IJGPDOJALJM = BPNAMLNEDMJ.BLEEPHPJDJO;
		HPDJGFMNCHF();
		Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.OnCleanliness_RefreshCleanlinessUI, null, null);
	}

	private void HPDJGFMNCHF()
	{
		DCFDFGIIGIN.Clear();
		if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB != null && MonoSingleton<LobbyHelper>.IMEHFOJFKKB.curThemeMode != LINLGPJHBJL.Normal)
		{
			ICFHIKEFDLK();
			return;
		}
		foreach (KeyValuePair<uint, ILNNGPOCBDD.AMGOMDIFPNO.NNLNKMJOGEA> item in IJGPDOJALJM)
		{
			List<uint> list = new List<uint>();
			RepeatedField<uint> repeatedField = LKPKEOCIFAI.EAABNJOBKJK.GetDataById(item.Key)?.OMLLHNECHED;
			if (repeatedField != null)
			{
				list.AddRange(repeatedField);
			}
			list.Sort();
			if (list.Count > 0)
			{
				DCFDFGIIGIN.Add(new MKHFHBDDPGC
				{
					EGMMPPMFOHG = item.Key,
					KAALFCONENL = item.Value,
					ANBLLJCOING = ANBLLJCOING(item.Key),
					MCLEDFNPEPE = list
				});
			}
		}
		DCFDFGIIGIN = DCFDFGIIGIN.OrderBy((MKHFHBDDPGC BPNAMLNEDMJ) =>
		{
			LJJEAEFGPCO lJJEAEFGPCO = NJANNGFLOCI(BPNAMLNEDMJ);
			return (int)(BPNAMLNEDMJ.ANBLLJCOING ? (1 + lJJEAEFGPCO) : (10 + lJJEAEFGPCO));
		}).ToList();
		if (MOJJDDMMIGE.ONCCNADKNHO == EECCAIEJDDD.Vitality)
		{
			return;
		}
		for (int num = 0; num < DCFDFGIIGIN.Count; num++)
		{
			if (NJANNGFLOCI(DCFDFGIIGIN.get_Item(num)) == LJJEAEFGPCO.Tracking)
			{
				uint num2 = DCFDFGIIGIN.get_Item(num).MCLEDFNPEPE.get_Item(0);
				if (DCFDFGIIGIN.get_Item(num).KAALFCONENL.FHCCAHFHDEL.Count > 0)
				{
					int num3 = DCFDFGIIGIN.get_Item(num).MCLEDFNPEPE.IndexOf(DCFDFGIIGIN.get_Item(num).KAALFCONENL.FHCCAHFHDEL[DCFDFGIIGIN.get_Item(num).KAALFCONENL.FHCCAHFHDEL.Count - 1]);
					num3++;
					num3 = CGEMHMDNGBH.LACLIAFNBKE(num3, 0, DCFDFGIIGIN.get_Item(num).MCLEDFNPEPE.Count - 1);
					num2 = DCFDFGIIGIN.get_Item(num).MCLEDFNPEPE.get_Item(num3);
				}
				GKCBAPJODHF dataById = LKPKEOCIFAI.DKNCNJIBOGH.GetDataById(num2);
				KGNAIHHKFDI(EECCAIEJDDD.Cleanliness, DCFDFGIIGIN.get_Item(num).EGMMPPMFOHG, num2, dataById.FDDMBOMMIPI);
			}
		}
	}

	public void NECJELMJAPE(uint EBIKBKEKOHI, uint LCOENBNFJBE, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		NOJLKNCLPLO nOJLKNCLPLO = new NOJLKNCLPLO();
		nOJLKNCLPLO.EGMMPPMFOHG = EBIKBKEKOHI;
		nOJLKNCLPLO.OMLLHNECHED = LCOENBNFJBE;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(nOJLKNCLPLO, JJKNCOLEFOO);
	}

	public List<uint> BGONHFEBAKF()
	{
		List<uint> list = new List<uint>();
		for (int i = 0; i < LKPKEOCIFAI.CCGFEDMGJKD.Count; i++)
		{
			list.Add(LKPKEOCIFAI.CCGFEDMGJKD[i].KDMOAMEMAHK);
		}
		list.Sort();
		return list;
	}

	public void PPINNGNLLPA()
	{
		ECGBGKKKGHP.Clear();
		LKPKEOCIFAI.FKIBPNEIPHK.ForcePreLoadAll();
		ECGBGKKKGHP = new Dictionary<uint, List<(uint, uint)>>();
		foreach (IMDMKIDNBDE item2 in LKPKEOCIFAI.FKIBPNEIPHK.GetList())
		{
			string[] array = item2.KFNMDMCJOCD.Split(',');
			uint result = 0u;
			uint result2 = 0u;
			if (array.Length != 0)
			{
				uint.TryParse(array[0], out result);
			}
			if (array.Length > 1)
			{
				uint.TryParse(array[1], out result2);
			}
			uint item = item2.ONFNKGIOIAH;
			if (!ECGBGKKKGHP.ContainsKey(result))
			{
				ECGBGKKKGHP.set_Item(result, new List<(uint, uint)>());
			}
			ECGBGKKKGHP.get_Item(result).Add((result2, item));
			if (!ECGBGKKKGHP.ContainsKey(result2))
			{
				ECGBGKKKGHP.set_Item(result2, new List<(uint, uint)>());
			}
			ECGBGKKKGHP.get_Item(result2).Add((result, item));
		}
	}

	private void NDLEMPFINCE(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (MOJJDDMMIGE.ONCCNADKNHO != EECCAIEJDDD.Vitality || !(DKMPBDOFJNA.NGKDJOAJPGD is DIIPMHFOPOD dIIPMHFOPOD))
		{
			return;
		}
		LEHLFIHMDPK dataById = LKPKEOCIFAI.AKFPNKIJMND.GetDataById(dIIPMHFOPOD.HGDCIDANMCL);
		if (dataById != null)
		{
			if (MOJJDDMMIGE.DNCPHADKJMG == dataById.PKIOIDKPECP)
			{
				NNIAJFAHOHP dataById2 = LKPKEOCIFAI.LHPBCFMNOPJ.GetDataById(MOJJDDMMIGE.EGMMPPMFOHG);
				if (dataById2 != null && dataById2.ELICMKOKKFL == dIIPMHFOPOD.LPKHEECLCMA)
				{
					LNOFIMJCLBF();
				}
			}
		}
		else
		{
			NNIAJFAHOHP dataById3 = LKPKEOCIFAI.LHPBCFMNOPJ.GetDataById(MOJJDDMMIGE.EGMMPPMFOHG);
			if (dataById3 != null && dataById3.ELICMKOKKFL == dIIPMHFOPOD.LPKHEECLCMA)
			{
				LNOFIMJCLBF();
			}
		}
	}

	private void LBDBKENKPGC(DNJBEJGCEKM DKMPBDOFJNA)
	{
		KHELBGLBGMD();
	}

	private void GLBNIKILANP(Action JJKNCOLEFOO = null)
	{
		FOEAEEHFMIA CS_0024_003C_003E8__locals8 = new FOEAEEHFMIA();
		CS_0024_003C_003E8__locals8._003C_003E4__this = this;
		CS_0024_003C_003E8__locals8.callback = JJKNCOLEFOO;
		Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.ANKIKPLJDEB(1f);
		if (FNFCBFNIDGP != 0)
		{
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.LKJIOCONNNG(FNFCBFNIDGP, () =>
			{
				Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.ENBAFMLACDM(0.3f);
				if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.EEIEEAHLPLH == CS_0024_003C_003E8__locals8._003C_003E4__this.FNFCBFNIDGP)
				{
					MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.FJOCHNHAOLH(CS_0024_003C_003E8__locals8._003C_003E4__this.DOPDCKHCOBN, CS_0024_003C_003E8__locals8._003C_003E4__this.KKPLDDJMHDF);
				}
				MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.FGGOBLEBCAP(NMBFAHLNFFF: true);
				MonoSingleton<LobbyHelper>.IMEHFOJFKKB.EventManager.PABMNOPOPGP = false;
				CS_0024_003C_003E8__locals8.callback?.Invoke();
				CS_0024_003C_003E8__locals8._003C_003E4__this.FNFCBFNIDGP = 0u;
			});
		}
		else
		{
			Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.ENBAFMLACDM(0.3f);
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.FGGOBLEBCAP(NMBFAHLNFFF: true);
			CS_0024_003C_003E8__locals8.callback?.Invoke();
		}
	}

	public int FKGOFJLHKNK(MFIGHDBBMCJ CHLOOJCBMLD)
	{
		if (Singleton<BNBBMLJDNKF>.Instance.DDBFNFMKLKJ != 0)
		{
			return Singleton<BNBBMLJDNKF>.Instance.KIFHFCIAOHF();
		}
		return 0;
	}

	public int JBKEODOFBDF()
	{
		OGLMIDJKPFM dataById = LKPKEOCIFAI.MPKPFICCHGL.GetDataById(Singleton<KCCEOAPFOEH>.Instance.CBPPKGOOKKL);
		int num = (int)((int)(LKPKEOCIFAI.IHMIGPPBMCB.DGFNBINCECH / dataById.AHKIKIIJJNJ) * dataById.KEBPCGHDCNO);
		List<uint> list = BGONHFEBAKF();
		if (list.Count > 0)
		{
			CJLKJKECION dataById2 = LKPKEOCIFAI.CCGFEDMGJKD.GetDataById(list.get_Item(list.Count - 1));
			if (dataById2 != null)
			{
				num += (int)dataById2.HDEHPHMCDCJ;
			}
		}
		return num;
	}

	public void KGNAIHHKFDI(EECCAIEJDDD PAPJDGEPNMB, uint EBIKBKEKOHI, uint LCOENBNFJBE = 0u, uint FGGOFDJBDKM = 0u)
	{
		MOJJDDMMIGE.ONCCNADKNHO = PAPJDGEPNMB;
		MOJJDDMMIGE.EGMMPPMFOHG = EBIKBKEKOHI;
		MOJJDDMMIGE.OMLLHNECHED = LCOENBNFJBE;
		MOJJDDMMIGE.DNCPHADKJMG = FGGOFDJBDKM;
	}

	[CompilerGenerated]
	private int MCPGLAFIMFL(MKHFHBDDPGC BPNAMLNEDMJ)
	{
		LJJEAEFGPCO lJJEAEFGPCO = NJANNGFLOCI(BPNAMLNEDMJ);
		if (BPNAMLNEDMJ.ANBLLJCOING)
		{
			return (int)(1 + lJJEAEFGPCO);
		}
		return (int)(10 + lJJEAEFGPCO);
	}

	public List<JIAEJPGPFDG> KJINHJOKLBH()
	{
		List<JIAEJPGPFDG> list = new List<JIAEJPGPFDG>();
		List<EOICOPLMKAL> list2 = Singleton<JPNCPBHPNLA>.Instance.JOCJKMLDPKK();
		uint num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		DateTime dateTime = DKPKAKAEJLO.EEOAMDDGONL(num);
		DateTime dateTime2 = ((dateTime.Hour < 5) ? dateTime.Date.AddDays(-1.0) : dateTime.Date);
		int num2 = (int)(dateTime2.DayOfWeek - 1);
		if (num2 < 0)
		{
			num2 += 7;
		}
		DateTime dateTime3 = dateTime2.AddDays(-num2).AddHours(5.0);
		DateTime dateTime4 = DKPKAKAEJLO.EEOAMDDGONL(0u);
		long num3 = (long)(dateTime3.AddDays(-14.0) - dateTime4).TotalSeconds;
		long num4 = (long)(dateTime3.AddDays(-7.0) - dateTime4).TotalSeconds;
		long num5 = (long)(dateTime3 - dateTime4).TotalSeconds;
		_ = (dateTime3.AddDays(7.0) - dateTime4).TotalSeconds;
		JIAEJPGPFDG jIAEJPGPFDG = new JIAEJPGPFDG
		{
			OLFFCCHBKAN = num3,
			OLHCEDOOEKK = num4 - 1
		};
		JIAEJPGPFDG jIAEJPGPFDG2 = new JIAEJPGPFDG
		{
			OLFFCCHBKAN = num4,
			OLHCEDOOEKK = num5 - 1
		};
		JIAEJPGPFDG jIAEJPGPFDG3 = new JIAEJPGPFDG
		{
			OLFFCCHBKAN = num5,
			OLHCEDOOEKK = num
		};
		HEOJMBMEJEF hEOJMBMEJEF = default;
		for (int i = 0; i < list2.Count; i++)
		{
			hEOJMBMEJEF.gunLoveData = list2.get_Item(i).GNJKHHNHNDO;
			if (hEOJMBMEJEF.gunLoveData == null || hEOJMBMEJEF.gunLoveData.HHIKEHFPENP == null)
			{
				continue;
			}
			uint oMPKIALFHKL = list2.get_Item(i).OMPKIALFHKL;
			hEOJMBMEJEF.sortedRecords = new List<HAFPHHJAOLK>();
			if (hEOJMBMEJEF.gunLoveData.HHIKEHFPENP != null)
			{
				for (int j = 0; j < hEOJMBMEJEF.gunLoveData.HHIKEHFPENP.Count; j++)
				{
					hEOJMBMEJEF.sortedRecords.Add(hEOJMBMEJEF.gunLoveData.HHIKEHFPENP[j]);
				}
				hEOJMBMEJEF.sortedRecords.Sort((HAFPHHJAOLK a, HAFPHHJAOLK b) => a.KBHCBAHHAOO.CompareTo(b.KBHCBAHHAOO));
			}
			(long exp, uint level) tuple = KKLAKMGJFAM(num3, ref hEOJMBMEJEF);
			long item = tuple.exp;
			uint item2 = tuple.level;
			(long exp, uint level) tuple2 = KKLAKMGJFAM(num4, ref hEOJMBMEJEF);
			long item3 = tuple2.exp;
			uint item4 = tuple2.level;
			long num6 = item3;
			uint cGHPFELKMFI = item4;
			(long exp, uint level) tuple3 = KKLAKMGJFAM(num5, ref hEOJMBMEJEF);
			long item5 = tuple3.exp;
			uint item6 = tuple3.level;
			long num7 = item5;
			uint cGHPFELKMFI2 = item6;
			long num8 = hEOJMBMEJEF.gunLoveData.KEBPCGHDCNO;
			uint cEIHLIIFHKG = hEOJMBMEJEF.gunLoveData.IKFEJIEOGIP;
			int count = hEOJMBMEJEF.sortedRecords.Count;
			if (count >= 3 && item3 - item > 0)
			{
				jIAEJPGPFDG.JCMBEAOJKLB.Add(new MOLPPOLJGOE
				{
					OMPKIALFHKL = oMPKIALFHKL,
					MDEKOKKAEED = (uint)item,
					ECBEBNHCIAK = (uint)item3,
					APDIBAPKNLG = JHKDJKDJCFN(num3, num4, ref hEOJMBMEJEF),
					CGHPFELKMFI = item2,
					CEIHLIIFHKG = item4
				});
			}
			if (count >= 2 && item5 - num6 > 0)
			{
				jIAEJPGPFDG2.JCMBEAOJKLB.Add(new MOLPPOLJGOE
				{
					OMPKIALFHKL = oMPKIALFHKL,
					MDEKOKKAEED = (uint)num6,
					ECBEBNHCIAK = (uint)item5,
					APDIBAPKNLG = JHKDJKDJCFN(num4, num5, ref hEOJMBMEJEF),
					CGHPFELKMFI = cGHPFELKMFI,
					CEIHLIIFHKG = item6
				});
			}
			if (count >= 1)
			{
				jIAEJPGPFDG3.JCMBEAOJKLB.Add(new MOLPPOLJGOE
				{
					OMPKIALFHKL = oMPKIALFHKL,
					MDEKOKKAEED = (uint)num7,
					ECBEBNHCIAK = (uint)num8,
					APDIBAPKNLG = JHKDJKDJCFN(num5, num, ref hEOJMBMEJEF),
					CGHPFELKMFI = cGHPFELKMFI2,
					CEIHLIIFHKG = cEIHLIIFHKG
				});
			}
		}
		for (int num9 = 0; num9 < Singleton<FHBNACNALEO>.Instance.IHGCCNLODPF.Count; num9++)
		{
			if (num9 < FHBNACNALEO.HMLAALELLIB && Singleton<FHBNACNALEO>.Instance.IHGCCNLODPF.get_Item(num9) != null)
			{
				MBHBLDOLICJ CS_0024_003C_003E8__locals5 = new MBHBLDOLICJ();
				BIEKJCNGBCH bIEKJCNGBCH = Singleton<FHBNACNALEO>.Instance.IHGCCNLODPF.get_Item(num9);
				CS_0024_003C_003E8__locals5.gunId = bIEKJCNGBCH.ODIOMGCMBHK.OMPKIALFHKL;
				KGLGPOBFABJ kGLGPOBFABJ = bIEKJCNGBCH.ODIOMGCMBHK.IECIINGBPCE;
				MOLPPOLJGOE mOLPPOLJGOE = jIAEJPGPFDG3.JCMBEAOJKLB.Find((MOLPPOLJGOE g) => g.OMPKIALFHKL == CS_0024_003C_003E8__locals5.gunId);
				if (mOLPPOLJGOE != null && kGLGPOBFABJ != null && kGLGPOBFABJ.OGOCEOFAONF != 0)
				{
					mOLPPOLJGOE.APDIBAPKNLG += (uint)Singleton<BKEHAFOPMIA>.Instance.GCFIOHHDJGM(CS_0024_003C_003E8__locals5.gunId);
					int num10 = Singleton<IPBMGBAOIHH>.Instance.OFICAGNHCAO(CS_0024_003C_003E8__locals5.gunId);
					DNGADFMMIEE dNGADFMMIEE = NAGHCMLMMDE(list2, CS_0024_003C_003E8__locals5.gunId);
					long num11 = dNGADFMMIEE?.KEBPCGHDCNO ?? mOLPPOLJGOE.ECBEBNHCIAK;
					mOLPPOLJGOE.ECBEBNHCIAK = (uint)((int)num11 + num10);
					mOLPPOLJGOE.CEIHLIIFHKG = dNGADFMMIEE?.IKFEJIEOGIP ?? mOLPPOLJGOE.CEIHLIIFHKG;
				}
			}
		}
		for (int num12 = jIAEJPGPFDG3.JCMBEAOJKLB.Count - 1; num12 >= 0; num12--)
		{
			if (jIAEJPGPFDG3.JCMBEAOJKLB.get_Item(num12).ECBEBNHCIAK <= jIAEJPGPFDG3.JCMBEAOJKLB.get_Item(num12).MDEKOKKAEED)
			{
				jIAEJPGPFDG3.JCMBEAOJKLB.RemoveAt(num12);
			}
		}
		List<uint> iCJEGIHCAKI = Singleton<FHBNACNALEO>.Instance.GPLECCNCKMN.Where((uint id) =>
		{
			if (/*Error near IL_0005: Stack underflow*/ == /*Error near IL_0005: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}).ToList();
		BKBKONBMOHP(jIAEJPGPFDG.JCMBEAOJKLB, iCJEGIHCAKI);
		BKBKONBMOHP(jIAEJPGPFDG2.JCMBEAOJKLB, iCJEGIHCAKI);
		BKBKONBMOHP(jIAEJPGPFDG3.JCMBEAOJKLB, iCJEGIHCAKI);
		if (jIAEJPGPFDG.JCMBEAOJKLB.Count > 0)
		{
			list.Add(jIAEJPGPFDG);
		}
		if (jIAEJPGPFDG2.JCMBEAOJKLB.Count > 0)
		{
			list.Add(jIAEJPGPFDG2);
		}
		list.Add(jIAEJPGPFDG3);
		return list;
	}

	private void CPBHKKBMKDA(EOBHDCHJMDH BPNAMLNEDMJ)
	{
		foreach (KeyValuePair<uint, DNGADFMMIEE> item in BPNAMLNEDMJ.JNIIDHIFMBF)
		{
			EOICOPLMKAL eOICOPLMKAL = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(item.Key);
			if (eOICOPLMKAL != null)
			{
				DNGADFMMIEE dNGADFMMIEE = eOICOPLMKAL.GNJKHHNHNDO;
				if (dNGADFMMIEE != null)
				{
					dNGADFMMIEE.IKFEJIEOGIP = item.Value.IKFEJIEOGIP;
					dNGADFMMIEE.KEBPCGHDCNO = item.Value.KEBPCGHDCNO;
					dNGADFMMIEE.AOOEAKNIMKB = item.Value.AOOEAKNIMKB;
					dNGADFMMIEE.HJHIMCMNHJD = item.Value.HJHIMCMNHJD;
					dNGADFMMIEE.LJNEHPNEOLD = item.Value.LJNEHPNEOLD;
					dNGADFMMIEE.HHIKEHFPENP.Clear();
					dNGADFMMIEE.HHIKEHFPENP.Add(item.Value.HHIKEHFPENP);
					dNGADFMMIEE.IECIINGBPCE.Clear();
					dNGADFMMIEE.IECIINGBPCE.Add(item.Value.IECIINGBPCE);
				}
			}
		}
		Singleton<MAIACLPCDLN>.Instance.JIAIGKNMLJO = true;
	}

	private void MMNKEAONNLB(DNJBEJGCEKM DKMPBDOFJNA)
	{
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.PartyItemsManager.NFFDJEPFJAO();
		ICFHIKEFDLK();
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.PartyItemsManager.JBGJNFGOPGC();
	}

	public void AKKGDPEPKKC(FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		if (!Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.LobbyDurability))
		{
			JJKNCOLEFOO?.Invoke(-1000002);
			return;
		}
		KOHACPFLJMN dKMPBDOFJNA = new KOHACPFLJMN();
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, JJKNCOLEFOO);
	}

	private DNGADFMMIEE NAGHCMLMMDE(List<EOICOPLMKAL> DGENDJHBAOM, uint GLMHFKJLMDP)
	{
		for (int i = 0; i < DGENDJHBAOM.Count; i++)
		{
			if (DGENDJHBAOM.get_Item(i).OMPKIALFHKL == GLMHFKJLMDP)
			{
				return DGENDJHBAOM.get_Item(i).GNJKHHNHNDO;
			}
		}
		return null;
	}

	public bool OIHAPFBBAOG()
	{
		if (MOJJDDMMIGE.ONCCNADKNHO == EECCAIEJDDD.Cleanliness)
		{
			for (int i = 0; i < DCFDFGIIGIN.Count; i++)
			{
				if (DCFDFGIIGIN.get_Item(i).EGMMPPMFOHG == MOJJDDMMIGE.EGMMPPMFOHG)
				{
					return NJANNGFLOCI(DCFDFGIIGIN.get_Item(i)) == LJJEAEFGPCO.Tracking;
				}
			}
			return false;
		}
		if (MOJJDDMMIGE.ONCCNADKNHO == EECCAIEJDDD.Vitality && LKPKEOCIFAI.LHPBCFMNOPJ.GetDataById(MOJJDDMMIGE.EGMMPPMFOHG).PAPJDGEPNMB == 1)
		{
			return true;
		}
		return false;
	}

	private void HONDOEGBPHO(GKCBAPJODHF DMLAAAJAFLL)
	{
		_ = 5;
		/*Error near IL_0001: Unknown opcode: 0xEC*/;
	}

	public void ANOFDNHMIDE(uint EBIKBKEKOHI, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		KKLOFDGEMFH kKLOFDGEMFH = new KKLOFDGEMFH();
		kKLOFDGEMFH.EGMMPPMFOHG = EBIKBKEKOHI;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(kKLOFDGEMFH, JJKNCOLEFOO);
	}

	public bool MDNFNKCANMD()
	{
		List<uint> list = BGONHFEBAKF();
		if (EBKFIDGMLLM == list.get_Item(list.Count - 1))
		{
			return false;
		}
		for (int i = 0; i < DCFDFGIIGIN.Count; i++)
		{
			if (NJANNGFLOCI(DCFDFGIIGIN.get_Item(i)) != LJJEAEFGPCO.Complete)
			{
				return true;
			}
		}
		return false;
	}

	public void OHGJHBFFJOD(FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		GAINCKKOKPG dKMPBDOFJNA = new GAINCKKOKPG();
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, JJKNCOLEFOO);
	}

	private void DNCDLPBAMDA(IBPBDNJOGAC BPNAMLNEDMJ)
	{
		IJGPDOJALJM[BPNAMLNEDMJ.EGMMPPMFOHG] = BPNAMLNEDMJ.CGIENHDBKFE;
		HPDJGFMNCHF();
		Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.OnCleanliness_RefreshCleanlinessUI, null, null);
		Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("Main/LobbyDailyQuest/LobbyCleanliness");
	}

	public void KHELBGLBGMD()
	{
		if (MOJJDDMMIGE.ONCCNADKNHO == EECCAIEJDDD.Cleanliness)
		{
			GKCBAPJODHF dataById = LKPKEOCIFAI.DKNCNJIBOGH.GetDataById(MOJJDDMMIGE.OMLLHNECHED);
			switch (dataById.MEOBLINMHAE)
			{
			case 1u:
				HONDOEGBPHO(dataById);
				break;
			case 2u:
				GIOFCHKKHFJ(dataById);
				break;
			case 3u:
				MJCGJPPMLNB(dataById);
				break;
			}
		}
	}

	public uint OEOOJINENLI(uint OHBDFBNBPPB, uint FAELCLFIMFF)
	{
		if (OHBDFBNBPPB == FAELCLFIMFF)
		{
			return 0u;
		}
		Queue<uint> queue = new Queue<uint>();
		Dictionary<uint, uint> dictionary = new Dictionary<uint, uint>();
		Dictionary<uint, uint> dictionary2 = new Dictionary<uint, uint>();
		HashSet<uint> hashSet = new HashSet<uint>();
		queue.Enqueue(OHBDFBNBPPB);
		hashSet.Add(OHBDFBNBPPB);
		while (queue.Count > 0)
		{
			uint num = queue.Dequeue();
			if (!ECGBGKKKGHP.TryGetValue(num, out List<(uint, uint)> value))
			{
				continue;
			}
			foreach (var (num2, value2) in value)
			{
				if (hashSet.Contains(num2))
				{
					continue;
				}
				hashSet.Add(num2);
				dictionary.set_Item(num2, num);
				dictionary2.set_Item(num2, value2);
				if (num2 == FAELCLFIMFF)
				{
					uint num3 = FAELCLFIMFF;
					uint result = 0u;
					while (num3 != OHBDFBNBPPB)
					{
						result = dictionary2.get_Item(num3);
						num3 = dictionary.get_Item(num3);
					}
					return result;
				}
				queue.Enqueue(num2);
			}
		}
		return 0u;
	}

	private void EENPDIFLDBP(LJKBGIIHHBO BPNAMLNEDMJ)
	{
		BGBGGKCDOJC = BPNAMLNEDMJ.GNFCOGGNDKE;
		IJGPDOJALJM = BGBGGKCDOJC.BLEEPHPJDJO;
		IAOOMKHPKAL = BGBGGKCDOJC.BMDNDGKMNJD;
		HPDJGFMNCHF();
		Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.OnCleanliness_RefreshCleanlinessUI, null, null);
	}

	public int AHEPGJCCOMO(MFIGHDBBMCJ CHLOOJCBMLD)
	{
		switch (Singleton<ELCLECKEIGP>.Instance.KBIMHCOBFIF())
		{
		case OAPCJLJDEDA.None:
		case OAPCJLJDEDA.Mature:
			return 1;
		case OAPCJLJDEDA.Growing:
			if (!Singleton<ELCLECKEIGP>.Instance.MDKMJFGKKPK.PKCIPKKJBOH)
			{
				return 1;
			}
			return 0;
		default:
			return 0;
		}
	}

	private void JFJGEKLDLHO(PLNCOLIMAGL BPNAMLNEDMJ)
	{
		foreach (KeyValuePair<uint, ILNNGPOCBDD.AMGOMDIFPNO.NNLNKMJOGEA> item in BPNAMLNEDMJ.BLEEPHPJDJO)
		{
			IJGPDOJALJM[item.Key] = item.Value;
		}
		IAOOMKHPKAL = BPNAMLNEDMJ.BMDNDGKMNJD;
		HPDJGFMNCHF();
		Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.OnCleanliness_RefreshCleanlinessUI, null, null);
		Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("Main/LobbyDailyQuest/LobbyCleanliness");
	}

	public int KOFFDGPKFJF(MFIGHDBBMCJ CHLOOJCBMLD)
	{
		for (int i = 0; i < DCFDFGIIGIN.Count; i++)
		{
			if (NJANNGFLOCI(DCFDFGIIGIN.get_Item(i)) == LJJEAEFGPCO.CanReceive)
			{
				return 1;
			}
		}
		if (Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.LobbyDurability))
		{
			CJLKJKECION dataById = LKPKEOCIFAI.CCGFEDMGJKD.GetDataById(Singleton<BKEHAFOPMIA>.Instance.EBKFIDGMLLM);
			uint num = Singleton<BKEHAFOPMIA>.Instance.IMBNCNLIOKH();
			bool flag = false;
			int num2 = 0;
			if (num != 0)
			{
				flag = Singleton<CBKFICBBIIB>.Instance.LHKFHFBCIJK(num).hasMax;
				num2 = Singleton<IPBMGBAOIHH>.Instance.OFICAGNHCAO(num);
			}
			int num3 = (int)(LKPKEOCIFAI.IHMIGPPBMCB.JPHEKCGIAEK + dataById.HDEHPHMCDCJ);
			if (!flag && num2 < num3)
			{
				return 0;
			}
			return 1;
		}
		return 0;
	}

	private void MJCGJPPMLNB(GKCBAPJODHF DMLAAAJAFLL)
	{
		PLGDDKODCFC CS_0024_003C_003E8__locals16 = new PLGDDKODCFC();
		CS_0024_003C_003E8__locals16._003C_003E4__this = this;
		if (DAPLOMDAHIK || CPCHHGOFGPK.NADKMOPHAHO())
		{
			return;
		}
		CPCHHGOFGPK.HLOBHDPCLOL(2f);
		JEPPCAKGIGJ?.OFCHJEBIIKP();
		JEPPCAKGIGJ = null;
		DAPLOMDAHIK = true;
		FNFCBFNIDGP = 0u;
		DOPDCKHCOBN = Vector3.zero;
		KKPLDDJMHDF = Vector3.zero;
		Vector3 oPADFCOKLIM = Vector3.zero;
		Vector3 vector = Vector3.zero;
		if (DMLAAAJAFLL.IIDJJJGGNBA.Count >= 3)
		{
			oPADFCOKLIM = new Vector3((float)DMLAAAJAFLL.IIDJJJGGNBA[0], (float)DMLAAAJAFLL.IIDJJJGGNBA[1], (float)DMLAAAJAFLL.IIDJJJGGNBA[2]);
		}
		if (DMLAAAJAFLL.ELOLGFLMBIA.Count >= 3)
		{
			vector = new Vector3((float)DMLAAAJAFLL.ELOLGFLMBIA[0], (float)DMLAAAJAFLL.ELOLGFLMBIA[1], (float)DMLAAAJAFLL.ELOLGFLMBIA[2]);
		}
		Quaternion lLKOLAIIBDB = Quaternion.Euler(vector.x, vector.y, vector.z);
		BIMHIAPDNGO.PHBOCIGOKEC iKBICKDANDO = new BIMHIAPDNGO.PHBOCIGOKEC(oPADFCOKLIM, lLKOLAIIBDB, Vector3.one);
		CS_0024_003C_003E8__locals16.avg3DMetaData = new BIMHIAPDNGO(DMLAAAJAFLL.GKDNIPBPBFM, iKBICKDANDO);
		CS_0024_003C_003E8__locals16.avg3DMetaData.HPPLELFEEAN = false;
		CS_0024_003C_003E8__locals16.avg3DMetaData.BCOELJGOHMO = true;
		CS_0024_003C_003E8__locals16.avg3DMetaData.AOGMLPPEDNC(() =>
		{
			CS_0024_003C_003E8__locals16._003C_003E4__this.LNOFIMJCLBF();
		});
		CS_0024_003C_003E8__locals16.avg3DMetaData.JAGIHOMJNHF(() =>
		{
			CS_0024_003C_003E8__locals16._003C_003E4__this.JEPPCAKGIGJ?.OFCHJEBIIKP();
			CS_0024_003C_003E8__locals16._003C_003E4__this.JEPPCAKGIGJ = null;
			CS_0024_003C_003E8__locals16._003C_003E4__this.DAPLOMDAHIK = false;
			CS_0024_003C_003E8__locals16._003C_003E4__this.GLBNIKILANP(() =>
			{
			});
		});
		uint num = DMLAAAJAFLL.FDDMBOMMIPI;
		if (num == 0)
		{
			num = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.EEIEEAHLPLH;
		}
		if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.EEIEEAHLPLH == num)
		{
			CS_0024_003C_003E8__locals16.avg3DMetaData.LOBDJJIGDGJ = true;
			AVG3DMainSystem.IMEHFOJFKKB.PLHHPCEHPML(CS_0024_003C_003E8__locals16.avg3DMetaData);
			return;
		}
		CS_0024_003C_003E8__locals16.avg3DMetaData.LOBDJJIGDGJ = false;
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.EventManager.PABMNOPOPGP = true;
		FNFCBFNIDGP = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.EEIEEAHLPLH;
		Transform transform = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.LBOBFOJNCCN();
		if (transform != null)
		{
			DOPDCKHCOBN = transform.position;
			KKPLDDJMHDF = transform.eulerAngles;
		}
		else
		{
			LoggerHelper.Error("[Cleanliness] Commander Ctrl is NULL!");
		}
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.NGNMKJHNLLJ(num, FHLHNHNONFG: false, () =>
		{
			Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.ANKIKPLJDEB(1f);
			AVG3DMainSystem.IMEHFOJFKKB.PLHHPCEHPML(CS_0024_003C_003E8__locals16.avg3DMetaData);
		});
		JEPPCAKGIGJ = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(3f, (object obj) =>
		{
			CS_0024_003C_003E8__locals16._003C_003E4__this.DAPLOMDAHIK = false;
		});
	}

	private void KAKKBKMJCIJ(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: ldarg 3 (out-of-bounds)*/;
		/*Error near IL_0003: Unknown opcode: 0xC5*/;
	}

	public int GCFIOHHDJGM(uint GLMHFKJLMDP, bool BIALKNEMEKK = true)
	{
		CJLKJKECION dataById = LKPKEOCIFAI.CCGFEDMGJKD.GetDataById(EBKFIDGMLLM);
		if (dataById == null)
		{
			return 0;
		}
		OGLMIDJKPFM dataById2 = LKPKEOCIFAI.MPKPFICCHGL.GetDataById(Singleton<KCCEOAPFOEH>.Instance.CBPPKGOOKKL);
		if (dataById2 == null)
		{
			return 0;
		}
		GLMHFKJLMDP = Singleton<JPNCPBHPNLA>.Instance.PLKPHEPIFHK(GLMHFKJLMDP);
		long num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		BIEKJCNGBCH bIEKJCNGBCH = Singleton<FHBNACNALEO>.Instance.CENGANPBDPE(GLMHFKJLMDP);
		if (bIEKJCNGBCH == null || bIEKJCNGBCH.ODIOMGCMBHK == null || bIEKJCNGBCH.ODIOMGCMBHK.IECIINGBPCE == null)
		{
			return 0;
		}
		long num2 = bIEKJCNGBCH.ODIOMGCMBHK.IECIINGBPCE.OLHCEDOOEKK;
		if (num2 <= 0)
		{
			num2 = num;
		}
		uint num3 = bIEKJCNGBCH.ODIOMGCMBHK.IECIINGBPCE.OGOCEOFAONF;
		long num4 = Singleton<IPBMGBAOIHH>.Instance.KBLKNPBJAJL(num2, num, num3);
		if (BIALKNEMEKK)
		{
			return (int)dataById.FKGFNGJKOON * (int)(num4 / dataById2.AHKIKIIJJNJ) + (int)num3;
		}
		return (int)dataById.FKGFNGJKOON * (int)(num4 / dataById2.AHKIKIIJJNJ);
	}

	private void KDOFCBAANID(DNJBEJGCEKM IHIJNGMLPPK)
	{
		OHGJHBFFJOD();
	}

	private void PLCOPIPIEPK(HBMHNBILOLL BPNAMLNEDMJ)
	{
		BGBGGKCDOJC = BPNAMLNEDMJ.GNFCOGGNDKE;
		IJGPDOJALJM = BGBGGKCDOJC.BLEEPHPJDJO;
		HPDJGFMNCHF();
		Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.OnCleanliness_RefreshCleanlinessUI, null, null);
		Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("Main/LobbyDailyQuest/LobbyCleanliness");
	}

	private void BKBKONBMOHP(List<MOLPPOLJGOE> LIMPKINAFNG, List<uint> ICJEGIHCAKI)
	{
		APMMPOKNKOB CS_0024_003C_003E8__locals3 = new APMMPOKNKOB();
		CS_0024_003C_003E8__locals3.choosedGunIds = ICJEGIHCAKI;
		LIMPKINAFNG.Sort((MOLPPOLJGOE a, MOLPPOLJGOE b) =>
		{
			bool flag = CS_0024_003C_003E8__locals3.choosedGunIds.IndexOf(a.OMPKIALFHKL) >= 0;
			bool flag2 = CS_0024_003C_003E8__locals3.choosedGunIds.IndexOf(b.OMPKIALFHKL) >= 0;
			return (flag != flag2) ? ((!flag) ? 1 : (-1)) : (b.ECBEBNHCIAK - b.MDEKOKKAEED).CompareTo(a.ECBEBNHCIAK - a.MDEKOKKAEED);
		});
	}

	public uint IMBNCNLIOKH()
	{
		uint result = 0u;
		int num = 0;
		for (int i = 0; i < Singleton<FHBNACNALEO>.Instance.GPLECCNCKMN.Count; i++)
		{
			uint num2 = Singleton<FHBNACNALEO>.Instance.GPLECCNCKMN.get_Item(i);
			if (i < FHBNACNALEO.HMLAALELLIB && num2 != 0 && !Singleton<CBKFICBBIIB>.Instance.LHKFHFBCIJK(num2).hasMax)
			{
				int num3 = Singleton<IPBMGBAOIHH>.Instance.OFICAGNHCAO(num2);
				if (num3 > num)
				{
					num = num3;
					result = num2;
				}
			}
		}
		for (int j = 0; j < Singleton<FHBNACNALEO>.Instance.GPLECCNCKMN.Count; j++)
		{
			uint num4 = Singleton<FHBNACNALEO>.Instance.GPLECCNCKMN.get_Item(j);
			if (j < FHBNACNALEO.HMLAALELLIB && num4 != 0)
			{
				result = num4;
			}
		}
		return result;
	}

	private void KLKGDPHEFIO(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: ldarg 3 (out-of-bounds)*/;
		/*Error near IL_0003: Unknown opcode: 0xC5*/;
	}

	public void LPGHBBNLIFA()
	{
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<LJKBGIIHHBO>(AFKDMDMGOAJ.MsgScLobbyDurabilityInfo, EENPDIFLDBP);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<PLNCOLIMAGL>(AFKDMDMGOAJ.MsgScLobbyDurabilityEventFresh, JFJGEKLDLHO);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<KAEHAHOPEJM>(AFKDMDMGOAJ.MsgScLobbyDurabilityReadFreshEvent, BIIODGFDLNM);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<IBPBDNJOGAC>(AFKDMDMGOAJ.MsgScLobbyDurabilityFinishNode, DNCDLPBAMDA);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<HBMHNBILOLL>(AFKDMDMGOAJ.MsgScLobbyDurabilityFinishEvent, PLCOPIPIEPK);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<EOBHDCHJMDH>(AFKDMDMGOAJ.MsgScLobbyWeeklyFresh, CPBHKKBMKDA);
		Singleton<MessageSystemEx>.Instance.AddListener(BEPKGMHGKDF.OnCleanliness_RemoveCLEventData, MMNKEAONNLB);
		Singleton<MessageSystemEx>.Instance.AddListener(BEPKGMHGKDF.OnCleanliness_EventStart, LBDBKENKPGC);
		Singleton<MessageSystemEx>.Instance.AddListener(BEPKGMHGKDF.PartyInteractItemEnd, KAKKBKMJCIJ);
		Singleton<MessageSystemEx>.Instance.AddListener(BEPKGMHGKDF.PartyInteractPhotoComplete, KLKGDPHEFIO);
		Singleton<MessageSystemEx>.Instance.AddListener(BEPKGMHGKDF.OnClickLobbyInteraction, NDLEMPFINCE);
		Singleton<MessageSystemEx>.Instance.AddListener(BEPKGMHGKDF.LobbyWeekChange, KDOFCBAANID);
		Singleton<EDKIFPKEJCF>.Instance.HBADCEFODGB("Main/LobbyDailyQuest/LobbyHeatDaily", FKGOFJLHKNK);
		Singleton<EDKIFPKEJCF>.Instance.HBADCEFODGB("Main/LobbyDailyQuest/LobbyCleanliness", KOFFDGPKFJF);
		Singleton<EDKIFPKEJCF>.Instance.HBADCEFODGB("Main/LobbyDailyQuest/LobbyFlower", AHEPGJCCOMO);
	}

	[CompilerGenerated]
	internal static (long exp, uint level) KKLAKMGJFAM(long PEMJEKBFNOP, ref HEOJMBMEJEF P_1)
	{
		DateTime dateTime = DKPKAKAEJLO.ODOGCFLNIEM(PEMJEKBFNOP);
		DateTime dateTime2 = dateTime.AddDays(7.0);
		for (int i = 0; i < P_1.sortedRecords.Count; i++)
		{
			DateTime dateTime3 = DKPKAKAEJLO.ODOGCFLNIEM(P_1.sortedRecords.get_Item(i).KBHCBAHHAOO);
			if (dateTime3 >= dateTime && dateTime3 < dateTime2)
			{
				return (exp: P_1.sortedRecords.get_Item(i).LDGIGHCJCIM, level: P_1.sortedRecords.get_Item(i).CBLHHMLLKCE);
			}
		}
		return (exp: 0L, level: 1u);
	}

	[CompilerGenerated]
	internal static uint JHKDJKDJCFN(long PDIEBDFKDOP, long GLJPHNJFGKP, ref HEOJMBMEJEF P_2)
	{
		uint num = 0u;
		if (P_2.gunLoveData.IECIINGBPCE != null)
		{
			for (int i = 0; i < P_2.gunLoveData.IECIINGBPCE.Count; i++)
			{
				long num2 = P_2.gunLoveData.IECIINGBPCE[i].OLHCEDOOEKK;
				if (num2 >= PDIEBDFKDOP && num2 < GLJPHNJFGKP)
				{
					num += P_2.gunLoveData.IECIINGBPCE[i].OGOCEOFAONF;
				}
			}
		}
		return num;
	}

	private void LNOFIMJCLBF()
	{
		if (MOJJDDMMIGE.ONCCNADKNHO == EECCAIEJDDD.Vitality)
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.OnCleanliness_RemoveCLEventData, null, null);
		}
		else
		{
			if (MOJJDDMMIGE.ONCCNADKNHO != EECCAIEJDDD.Cleanliness)
			{
				return;
			}
			HBNKPGCCPHI CS_0024_003C_003E8__locals4 = new HBNKPGCCPHI();
			CS_0024_003C_003E8__locals4._003C_003E4__this = this;
			CS_0024_003C_003E8__locals4.data = LKPKEOCIFAI.DKNCNJIBOGH.GetDataById(MOJJDDMMIGE.OMLLHNECHED);
			NECJELMJAPE(MOJJDDMMIGE.EGMMPPMFOHG, MOJJDDMMIGE.OMLLHNECHED, (int code) =>
			{
				if (code == -1000001)
				{
					if (CS_0024_003C_003E8__locals4.data.OKJNCNPKMJO.Count > 0)
					{
						CS_0024_003C_003E8__locals4._003C_003E4__this.KHELBGLBGMD();
					}
					else
					{
						Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.OnCleanliness_RemoveCLEventData, null, null);
					}
				}
			});
		}
	}
}
