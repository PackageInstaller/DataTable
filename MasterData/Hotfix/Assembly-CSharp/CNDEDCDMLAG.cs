using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using Google.Protobuf.Collections;
using UnityEngine;
using UnityEngine.UI;

public class CNDEDCDMLAG : Singleton<CNDEDCDMLAG>
{
	public enum LIGNBGIFEIO
	{
		Completed,
		NotComplete,
		Received
	}

	public class PGLEPDPAEFN
	{
		[CompilerGenerated]
		private EOGNKJGOLKP HGACHNICIFD__BackingField;

		public EOGNKJGOLKP AKFBPHIKGDJ
		{
			[CompilerGenerated]
			get
			{
				return HGACHNICIFD__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				HGACHNICIFD__BackingField = value;
			}
		}

		public JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP NLCEOGLCJCH => JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.BackBattlePass;

		public uint BJHIGAPDGBP => AKFBPHIKGDJ.BJHIGAPDGBP;

		public bool PNPKGJGDIMB => Singleton<CNDEDCDMLAG>.Instance.ILHHHFJDEOA(this);

		public bool CEBFNMDHFAA => Singleton<CNDEDCDMLAG>.Instance.LGFOFLHBBGN(this);

		public LIGNBGIFEIO JJJALFFELEN()
		{
			if (PNPKGJGDIMB)
			{
				if (CEBFNMDHFAA)
				{
					return LIGNBGIFEIO.Received;
				}
				return LIGNBGIFEIO.Completed;
			}
			return LIGNBGIFEIO.NotComplete;
		}

		private float OIKKCBJGPPP()
		{
			if (Singleton<JIOGEJPBIEP>.Instance.PFFEHNLGLAG(47u, BJHIGAPDGBP))
			{
				return AKFBPHIKGDJ.HBKAGACFDJP;
			}
			return (float)Singleton<JIOGEJPBIEP>.Instance.MFFAEPKEHON(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.BackBattlePass, BJHIGAPDGBP) * 1f;
		}

		public PGLEPDPAEFN(EOGNKJGOLKP OHOBGIGFMNL)
		{
			AKFBPHIKGDJ = OHOBGIGFMNL;
		}

		public string MIEBFNKDPDE(Text EFAOABPGIJN)
		{
			uint num = (uint)OIKKCBJGPPP();
			if (num > AKFBPHIKGDJ.HBKAGACFDJP)
			{
				num = AKFBPHIKGDJ.HBKAGACFDJP;
			}
			_ = AKFBPHIKGDJ.HBKAGACFDJP;
			string text = MHCKECCEIAH.PMCCOBJEEKE(num);
			string text2 = MHCKECCEIAH.PMCCOBJEEKE(AKFBPHIKGDJ.HBKAGACFDJP);
			string text3 = text + "/" + text2;
			if (EFAOABPGIJN != null)
			{
				EFAOABPGIJN.text = text3;
				if (CPCHHGOFGPK.KMEIPDMMCHG(EFAOABPGIJN) > 1)
				{
					text3 = text + "\n/" + text2;
				}
			}
			return text3;
		}

		public float DIKLJMOJEML()
		{
			return Mathf.Min(OIKKCBJGPPP() / (float)AKFBPHIKGDJ.HBKAGACFDJP, 1f);
		}
	}

	private PDHDFHIKGPF EDBNANBBGJC;

	[CompilerGenerated]
	private uint JELNFIHMKDI__BackingField;

	[CompilerGenerated]
	private uint FKBJBMHKHLE__BackingField;

	[CompilerGenerated]
	private uint DBDGCKEMJEG__BackingField;

	[CompilerGenerated]
	private JEBNLEKBNIM MNBAHFEBMPO__BackingField;

	[CompilerGenerated]
	private OEGLCICNAOB JLDJGCCMELD__BackingField;

	[CompilerGenerated]
	private RepeatedField<uint> NICJBOPIADI__BackingField;

	[CompilerGenerated]
	private RepeatedField<uint> FELMAEJPKPK__BackingField;

	[CompilerGenerated]
	private bool PLMKMFFJFPH__BackingField;

	private List<PGLEPDPAEFN> ANGGDABIGGP = new List<PGLEPDPAEFN>();

	private List<PGLEPDPAEFN> HOFKDLODKME = new List<PGLEPDPAEFN>();

	private bool GGPCNLGBNII;

	public uint KLKFILKBPDC
	{
		[CompilerGenerated]
		get
		{
			return JELNFIHMKDI__BackingField;
		}
		[CompilerGenerated]
		set
		{
			JELNFIHMKDI__BackingField = value;
		}
	}

	public uint NAOHOCOFNIP
	{
		[CompilerGenerated]
		get
		{
			return FKBJBMHKHLE__BackingField;
		}
		[CompilerGenerated]
		set
		{
			FKBJBMHKHLE__BackingField = value;
		}
	}

	public uint BBMHAJNMJMA => EDBNANBBGJC.LDGIGHCJCIM;

	public uint LLFCBMABAKH
	{
		[CompilerGenerated]
		get
		{
			return DBDGCKEMJEG__BackingField;
		}
		[CompilerGenerated]
		set
		{
			DBDGCKEMJEG__BackingField = value;
		}
	}

	public uint IAJPMJFHICB => EDBNANBBGJC?.CBLHHMLLKCE ?? 0;

	public JEBNLEKBNIM MBIOLPEPLBM
	{
		[CompilerGenerated]
		get
		{
			return MNBAHFEBMPO__BackingField;
		}
		[CompilerGenerated]
		set
		{
			MNBAHFEBMPO__BackingField = value;
		}
	}

	public OEGLCICNAOB OCJNIGJJBJF
	{
		[CompilerGenerated]
		get
		{
			return JLDJGCCMELD__BackingField;
		}
		[CompilerGenerated]
		set
		{
			JLDJGCCMELD__BackingField = value;
		}
	}

	public long ONICPOLHFEP => Singleton<MKEEOCNKMMM>.Instance.DMOHGDOLALP();

	public bool CEACAKHIHKN
	{
		get
		{
			for (uint num = 1u; num <= IAJPMJFHICB; num++)
			{
				if (JFOHCHJKKKG(BPLAIKECKJD: true, num))
				{
					return true;
				}
				if (OCJNIGJJBJF == OEGLCICNAOB.Advance && JFOHCHJKKKG(BPLAIKECKJD: false, num))
				{
					return true;
				}
			}
			return false;
		}
	}

	public RepeatedField<uint> MOOFNPKNHHK
	{
		[CompilerGenerated]
		get
		{
			return NICJBOPIADI__BackingField;
		}
		[CompilerGenerated]
		set
		{
			NICJBOPIADI__BackingField = value;
		}
	}

	public RepeatedField<uint> DIKOPEHJJJN
	{
		[CompilerGenerated]
		get
		{
			return FELMAEJPKPK__BackingField;
		}
		[CompilerGenerated]
		set
		{
			FELMAEJPKPK__BackingField = value;
		}
	}

	public bool FKDCICCNLKE
	{
		[CompilerGenerated]
		get
		{
			return PLMKMFFJFPH__BackingField;
		}
		[CompilerGenerated]
		set
		{
			PLMKMFFJFPH__BackingField = value;
		}
	}

	public unsafe void MOLDMDJLGOC(uint INBEPFFJIJG, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		//IL_0001: Invalid comparison between Unknown and I4
		if ((int)/*Error near IL_0003: Stack underflow*/ > (int)(*(sbyte*)(nint)/*Error near IL_0001: Stack underflow*/))
		{
			/*Error near IL_0003: Invalid branch target*/;
		}
		_ = 0;
		/*Error near IL_0025: stloc 49 (out-of-bounds)*/;
		if (/*Error near IL_0029: Stack underflow*/ < /*Error near IL_0029: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0029: Invalid metadata token*/;
	}

	public void PFLNGHNENDM(BFNGAIJDAAE FJIJPJEHALB)
	{
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(FJIJPJEHALB, (int errorCode) =>
		{
			PBAGCMJFFDJ hEOHPEAKKPJ = new PBAGCMJFFDJ(() =>
			{
				Singleton<MessageSystemEx>.Instance.SendMessage(1183u, null);
			});
			Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL(hEOHPEAKKPJ);
		});
	}

	public void HGMKFLMBBGM(uint DBCBGBNOAKK, PDHDFHIKGPF LLCOFIOOFPA)
	{
		KLKFILKBPDC = DBCBGBNOAKK;
		if (DBCBGBNOAKK != 0)
		{
			MBIOLPEPLBM = LKPKEOCIFAI.KEBKGLGICAJ.GetDataById(DBCBGBNOAKK);
		}
		EDBNANBBGJC = LLCOFIOOFPA;
		if (EDBNANBBGJC != null)
		{
			OCJNIGJJBJF = EDBNANBBGJC.NLCEOGLCJCH;
			MOOFNPKNHHK = EDBNANBBGJC.MOOFNPKNHHK;
			DIKOPEHJJJN = EDBNANBBGJC.DIKOPEHJJJN;
			NAOHOCOFNIP = EDBNANBBGJC.LDGIGHCJCIM;
			LLFCBMABAKH = EDBNANBBGJC.CBLHHMLLKCE;
		}
	}

	public void JJFNGIMNJJM()
	{
	}

	public int ECHMDEJMKLG()
	{
		int num = 0;
		if (HOFKDLODKME != null)
		{
			for (int i = 0; i < HOFKDLODKME.Count; i++)
			{
				if (HOFKDLODKME.get_Item(i).PNPKGJGDIMB && !HOFKDLODKME.get_Item(i).CEBFNMDHFAA)
				{
					num++;
				}
			}
		}
		return num;
	}

	public DateTime GMOJLPKNMAG()
	{
		string[] array = LKPKEOCIFAI.NMFNAFAPICH.GetDataById(15L, ignoreEmpty: true).JAEAJPOPOIN.Split(FOLNGIKNDAM.JCPGMGCIBNJ);
		DateTime dateTime = DKPKAKAEJLO.ODOGCFLNIEM(DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD());
		int.Parse(array[0]);
		int.Parse(array[1]);
		DateTime result;
		if (dateTime.Hour < int.Parse(array[0]) || (dateTime.Hour == int.Parse(array[0]) && dateTime.Minute < int.Parse(array[1])) || (dateTime.Hour == int.Parse(array[0]) && dateTime.Minute == int.Parse(array[1]) && dateTime.Second < 0))
		{
			result = new DateTime(dateTime.Year, dateTime.Month, dateTime.Day, int.Parse(array[0]), int.Parse(array[1]), 0);
		}
		else
		{
			DateTime dateTime2 = dateTime.AddDays(1.0);
			result = new DateTime(dateTime2.Year, dateTime2.Month, dateTime2.Day, int.Parse(array[0]), int.Parse(array[1]), 0);
		}
		return result;
	}

	public void BKLNOBHICGJ()
	{
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<OAJBOCNGKKP>(AFKDMDMGOAJ.MsgScActivityBackClaimBattlePassReward, PBBCBNHOBMM);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<IJEGIKNOHPF>(AFKDMDMGOAJ.MsgScActivityBackBattlePassLvUp, JPGJFALILII);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<ALKKPEDONEI>(AFKDMDMGOAJ.MsgScActivityBackStatusUpgrade, KEINCBFOPLF);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<HHBLIEAEAEO>(AFKDMDMGOAJ.MsgScActivityBackBattlePassRewardUpdate, OCFNCMBCKPH);
	}

	private bool ILHHHFJDEOA(PGLEPDPAEFN NLLPBEFALMP)
	{
		return Singleton<JIOGEJPBIEP>.Instance.PJJEOBAKIAN(NLLPBEFALMP.NLCEOGLCJCH, NLLPBEFALMP.BJHIGAPDGBP);
	}

	public List<PGLEPDPAEFN> KEIBOFHLFDC(int HENHAHAMDOK)
	{
		List<PGLEPDPAEFN> list = new List<PGLEPDPAEFN>();
		list = ((HENHAHAMDOK != 1) ? HOFKDLODKME : ANGGDABIGGP);
		list.Sort((PGLEPDPAEFN left, PGLEPDPAEFN right) =>
		{
			if (left.JJJALFFELEN() > right.JJJALFFELEN())
			{
				return 1;
			}
			return (left.JJJALFFELEN() < right.JJJALFFELEN()) ? (-1) : left.AKFBPHIKGDJ.BJHIGAPDGBP.CompareTo(right.AKFBPHIKGDJ.BJHIGAPDGBP);
		});
		return list;
	}

	public void ODMLCFMFOKJ(Action<int> ANBPMPFDAIL)
	{
	}

	public bool EIFJHKHAKLF(uint PAPJDGEPNMB)
	{
		if (PAPJDGEPNMB == 1)
		{
			return CCBMGALAJEO() > 0;
		}
		return ECHMDEJMKLG() > 0;
	}

	private void GPIMNOPIILN(List<PGLEPDPAEFN> DMLAAAJAFLL)
	{
		if (HOFKDLODKME == null)
		{
			return;
		}
		for (int i = 0; i < HOFKDLODKME.Count; i++)
		{
			if (HOFKDLODKME.get_Item(i).PNPKGJGDIMB && !HOFKDLODKME.get_Item(i).CEBFNMDHFAA && !DMLAAAJAFLL.Contains(HOFKDLODKME.get_Item(i)))
			{
				DMLAAAJAFLL.Add(HOFKDLODKME.get_Item(i));
			}
		}
	}

	public unsafe void EEBFBHBEEOG(uint INBEPFFJIJG, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		//IL_0001: Invalid comparison between Unknown and I4
		if ((int)/*Error near IL_0003: Stack underflow*/ > (int)(*(sbyte*)(nint)/*Error near IL_0001: Stack underflow*/))
		{
			/*Error near IL_0003: Invalid branch target*/;
		}
		_ = 0;
		/*Error near IL_0025: stloc 49 (out-of-bounds)*/;
		if (/*Error near IL_0029: Stack underflow*/ < /*Error near IL_0029: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0029: Invalid metadata token*/;
	}

	public void LPGHBBNLIFA()
	{
		if (GGPCNLGBNII)
		{
			return;
		}
		GGPCNLGBNII = true;
		BKLNOBHICGJ();
		LKPKEOCIFAI.CGOIELNFHFL.ForcePreLoadAll();
		LKPKEOCIFAI.GHGMBNAOLMC.ForcePreLoadAll();
		foreach (EOGNKJGOLKP item2 in LKPKEOCIFAI.GHGMBNAOLMC.GetList())
		{
			PGLEPDPAEFN item = new PGLEPDPAEFN(item2);
			if (item2.PAPJDGEPNMB == 1)
			{
				ANGGDABIGGP.Add(item);
			}
			else
			{
				HOFKDLODKME.Add(item);
			}
		}
	}

	public static void GFBLANFBDCP(List<LPNFGIFOKLH.ONMNEJFKIOG> JPFCMHEDDEJ)
	{
		BFNGAIJDAAE bFNGAIJDAAE = new BFNGAIJDAAE();
		LPNFGIFOKLH.ONMNEJFKIOG oNMNEJFKIOG = JPFCMHEDDEJ.get_Item(0);
		bFNGAIJDAAE.BPFEPODOAGF = (uint)oNMNEJFKIOG.CBLHHMLLKCE;
		bFNGAIJDAAE.JGPLIONLMGG = HBDLCJFLECG.GetTypeNone;
		KOBCEEDIILF kOBCEEDIILF = new KOBCEEDIILF();
		uint[] aAEFJDFEPPA = oNMNEJFKIOG.AAEFJDFEPPA;
		foreach (uint item in aAEFJDFEPPA)
		{
			kOBCEEDIILF.MOMJPJODJGC.Add(item);
		}
		if (oNMNEJFKIOG.BAGOAGCKDPI)
		{
			bFNGAIJDAAE.KDLDDGGLGFI = OEGLCICNAOB.Normal;
			bFNGAIJDAAE.DJNBHOBFNNP.Add((uint)oNMNEJFKIOG.CBLHHMLLKCE, kOBCEEDIILF);
		}
		else
		{
			bFNGAIJDAAE.KDLDDGGLGFI = OEGLCICNAOB.Advance;
			bFNGAIJDAAE.MGLGBMPGPFO.Add((uint)oNMNEJFKIOG.CBLHHMLLKCE, kOBCEEDIILF);
		}
		Singleton<CNDEDCDMLAG>.Instance.PFLNGHNENDM(bFNGAIJDAAE);
	}

	public void PFLNGHNENDM(OEGLCICNAOB PAPJDGEPNMB, uint EDNOKBOKMFC, HBDLCJFLECG AKBHANODDHK)
	{
		BFNGAIJDAAE bFNGAIJDAAE = new BFNGAIJDAAE();
		bFNGAIJDAAE.KDLDDGGLGFI = PAPJDGEPNMB;
		bFNGAIJDAAE.BPFEPODOAGF = EDNOKBOKMFC;
		bFNGAIJDAAE.JGPLIONLMGG = AKBHANODDHK;
		PFLNGHNENDM(bFNGAIJDAAE);
	}

	private void OCFNCMBCKPH(HHBLIEAEAEO IHIJNGMLPPK)
	{
		MOOFNPKNHHK = IHIJNGMLPPK.MOOFNPKNHHK;
		DIKOPEHJJJN = IHIJNGMLPPK.DIKOPEHJJJN;
	}

	private unsafe bool KCCMPMGDHHC(uint JJDBINEHHEK, RepeatedField<uint> MKEOLDGOINF)
	{
		//IL_002c: Expected Obj, but got F4
		//IL_0016: Invalid comparison between Unknown and I4
		//IL_0026: Invalid comparison between Unknown and I4
		if (/*Error near IL_0005: Stack underflow*/ >= /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ <= /*Error near IL_0007: Stack underflow*/)
		{
			_ = (double)/*Error near IL_0008: Stack underflow*/;
			if ((int)(float)null != 0)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_0015: Stack underflow*/ == 0)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_0018: Stack underflow*/ < 5)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_001f: Stack underflow*/ <= /*Error near IL_0018: ldloca 49 (out-of-bounds)*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0024: Stack underflow*/ < /*Error near IL_0024: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_0028: Stack underflow*/ != (short)2)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_002b: Stack underflow*/ == 0)
			{
				/*Error: Invalid branch target*/;
			}
			Unsafe.Write((void*)(nint)/*Error near IL_002c: Stack underflow*/, /*Error near IL_002c: Stack underflow*/);
			if (/*Error near IL_002e: Stack underflow*/ == /*Error near IL_002e: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_002e: Read out of bounds.*/;
		}
		Unsafe.Write((void*)(nint)/*Error near IL_002c: Stack underflow*/, (object)(float)/*Error near IL_002b: Stack underflow*/);
		if (/*Error near IL_002e: Stack underflow*/ == /*Error near IL_002e: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_002e: Read out of bounds.*/;
	}

	private bool LGFOFLHBBGN(PGLEPDPAEFN NLLPBEFALMP)
	{
		return Singleton<JIOGEJPBIEP>.Instance.PFFEHNLGLAG(NLLPBEFALMP.NLCEOGLCJCH, NLLPBEFALMP.BJHIGAPDGBP);
	}

	public int CCBMGALAJEO()
	{
		int num = 0;
		if (ANGGDABIGGP != null)
		{
			for (int i = 0; i < ANGGDABIGGP.Count; i++)
			{
				if (ANGGDABIGGP.get_Item(i).PNPKGJGDIMB && !ANGGDABIGGP.get_Item(i).CEBFNMDHFAA)
				{
					num++;
				}
			}
		}
		return num;
	}

	private void KEINCBFOPLF(ALKKPEDONEI IHIJNGMLPPK)
	{
		OCJNIGJJBJF = IHIJNGMLPPK.KDLDDGGLGFI;
	}

	public int PAADBPIMBJK()
	{
		if (!CEACAKHIHKN)
		{
			return 0;
		}
		return 1;
	}

	public List<PGLEPDPAEFN> FJOGCONCJJI()
	{
		List<PGLEPDPAEFN> list = new List<PGLEPDPAEFN>();
		HFMGGFMIALG(list);
		GPIMNOPIILN(list);
		return list;
	}

	public bool JFOHCHJKKKG(bool BPLAIKECKJD, uint JJDBINEHHEK)
	{
		if (BPLAIKECKJD)
		{
			return !KCCMPMGDHHC(JJDBINEHHEK, MOOFNPKNHHK);
		}
		return !KCCMPMGDHHC(JJDBINEHHEK, DIKOPEHJJJN);
	}

	private void JPGJFALILII(IJEGIKNOHPF IHIJNGMLPPK)
	{
		EDBNANBBGJC.LDGIGHCJCIM = IHIJNGMLPPK.LDGIGHCJCIM;
		EDBNANBBGJC.CBLHHMLLKCE = IHIJNGMLPPK.CBLHHMLLKCE;
	}

	private void PBBCBNHOBMM(OAJBOCNGKKP IHIJNGMLPPK)
	{
	}

	public bool FLAKMCGMODO(bool BPLAIKECKJD, uint JJDBINEHHEK)
	{
		if (JJDBINEHHEK > IAJPMJFHICB)
		{
			return false;
		}
		if (!BPLAIKECKJD && OCJNIGJJBJF == OEGLCICNAOB.Normal)
		{
			return false;
		}
		return true;
	}

	private void HFMGGFMIALG(List<PGLEPDPAEFN> DMLAAAJAFLL)
	{
		if (ANGGDABIGGP == null)
		{
			return;
		}
		for (int i = 0; i < ANGGDABIGGP.Count; i++)
		{
			if (ANGGDABIGGP.get_Item(i).PNPKGJGDIMB && !ANGGDABIGGP.get_Item(i).CEBFNMDHFAA && !DMLAAAJAFLL.Contains(ANGGDABIGGP.get_Item(i)))
			{
				DMLAAAJAFLL.Add(ANGGDABIGGP.get_Item(i));
			}
		}
	}

	public int FJKLJOLMFJL()
	{
		return ECHMDEJMKLG() + CCBMGALAJEO();
	}

	public void PLCPPGPAJOP(uint IHCHOJFOAAJ, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		Singleton<JIOGEJPBIEP>.Instance.KJPKCHKOFOC(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.BackBattlePass, IHCHOJFOAAJ, JJKNCOLEFOO);
		Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL();
	}

	public void PNNPDAAPELG(FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		int mJBHKKOHIMM = LKPKEOCIFAI.NFHGNKKDPII.OPGFIEKIKLK;
		Singleton<OILGONAIODM>.Instance.ADCMFCCAMJK((uint)mJBHKKOHIMM, JJKNCOLEFOO);
	}

	public static void MPOCKPGKCOG(List<LPNFGIFOKLH.ONMNEJFKIOG> JPFCMHEDDEJ)
	{
		BFNGAIJDAAE bFNGAIJDAAE = new BFNGAIJDAAE();
		bFNGAIJDAAE.BPFEPODOAGF = Singleton<CNDEDCDMLAG>.Instance.IAJPMJFHICB;
		bFNGAIJDAAE.JGPLIONLMGG = HBDLCJFLECG.GetTypeAll;
		foreach (LPNFGIFOKLH.ONMNEJFKIOG item2 in JPFCMHEDDEJ)
		{
			KOBCEEDIILF kOBCEEDIILF = new KOBCEEDIILF();
			uint[] aAEFJDFEPPA = item2.AAEFJDFEPPA;
			foreach (uint item in aAEFJDFEPPA)
			{
				kOBCEEDIILF.MOMJPJODJGC.Add(item);
			}
			if (item2.BAGOAGCKDPI)
			{
				bFNGAIJDAAE.DJNBHOBFNNP.Add((uint)item2.CBLHHMLLKCE, kOBCEEDIILF);
			}
			else
			{
				bFNGAIJDAAE.MGLGBMPGPFO.Add((uint)item2.CBLHHMLLKCE, kOBCEEDIILF);
			}
		}
		Singleton<CNDEDCDMLAG>.Instance.PFLNGHNENDM(bFNGAIJDAAE);
	}

	public void IEFFJBFOMHA(FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		List<PGLEPDPAEFN> list = FJOGCONCJJI();
		uint[] array = new uint[list.Count];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = list.get_Item(i).BJHIGAPDGBP;
		}
		Singleton<JIOGEJPBIEP>.Instance.KJPKCHKOFOC(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.BackBattlePass, array, JJKNCOLEFOO);
		Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL();
	}
}
