using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class KDNNJIOCHMJ : PEMNHHHFNIK
{
	[CompilerGenerated]
	private sealed class PNOLDNANLOM
	{
		public int ret;

		public KDNNJIOCHMJ _003C_003E4__this;

		internal void ODFFPNBJCGD()
		{
			_003C_003E4__this.LIMDFHLKMCB = 0uL;
			_003C_003E4__this.LPDEFIOCFIM.Clear();
			_003C_003E4__this.JBPGBCLFFPG();
			_003C_003E4__this.OOBMAFNFHCM();
		}

		internal void GEPLFMKEGAG()
		{
			if (ret == -1000001)
			{
				Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL(new PBAGCMJFFDJ(null, () =>
				{
					_003C_003E4__this.LIMDFHLKMCB = 0uL;
					_003C_003E4__this.LPDEFIOCFIM.Clear();
					_003C_003E4__this.JBPGBCLFFPG();
					_003C_003E4__this.OOBMAFNFHCM();
				}));
			}
		}

		public PNOLDNANLOM()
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

	[CompilerGenerated]
	private sealed class DLBIOBEBBHD
	{
		public KDNNJIOCHMJ _003C_003E4__this;

		public int index;

		public DLBIOBEBBHD()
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

		internal void BICOMKGPMGH()
		{
			_003C_003E4__this.CFHIPHDPNFF(index);
		}
	}

	[CompilerGenerated]
	private sealed class PECGJJDCJFL
	{
		public bool isOn;

		public KDNNJIOCHMJ _003C_003E4__this;

		internal void BNMCNFAGAAJ(int o)
		{
			if (o != -1000001)
			{
				return;
			}
			PDOCNHDPILG.DBMKKEFBMDF(isOn ? HOMJKCMHFCE.OEFJKLGKDEC(220007) : HOMJKCMHFCE.OEFJKLGKDEC(220008));
			_003C_003E4__this.CIKOMNEDFOD.ENIMMENFHCH.NEKENOLFAJM(isOn);
			_003C_003E4__this.EHFCNGIMJKB.get_Item(_003C_003E4__this.LIMDFHLKMCB).NEKENOLFAJM(isOn);
			for (int i = 0; i < _003C_003E4__this.LPDEFIOCFIM.Count; i++)
			{
				if (_003C_003E4__this.LPDEFIOCFIM.get_Item(i).IHCHOJFOAAJ == _003C_003E4__this.LIMDFHLKMCB)
				{
					_003C_003E4__this.LPDEFIOCFIM.RemoveAt(i);
					_003C_003E4__this.EHFCNGIMJKB.get_Item(_003C_003E4__this.LIMDFHLKMCB).NKKEJDKGIKJ(JJBLGHEKMCD: false);
					break;
				}
			}
			_003C_003E4__this.DMGLLIDENOI();
		}

		public PECGJJDCJFL()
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

	private GFButton OJAAPIFPFOH;

	private RectTransform ADCDNICLHAB;

	private GFButton GDAFPBPJKPG;

	private RectTransform HHMNLBPNFGL;

	private ComScreenItemV2RemouldPluginBase DEHEFBAMMLN;

	private List<FKLGDKPLALF> MOLLBAIAKEA = new List<FKLGDKPLALF>();

	private Dictionary<ulong, FKLGDKPLALF> DABDNAIDGKD = new Dictionary<ulong, FKLGDKPLALF>();

	private Dictionary<int, int> PEMBHIEOAOF;

	private Dictionary<ulong, MJHJCPICCOD> EHFCNGIMJKB;

	private List<PAPEPPJNLGC> LPDEFIOCFIM = new List<PAPEPPJNLGC>();

	private ulong LIMDFHLKMCB;

	private Dictionary<uint, uint> EOHHFANOCMP = new Dictionary<uint, uint>();

	private Dictionary<MFIBNDNAIKP, uint> LFIILIEABIJ = new Dictionary<MFIBNDNAIKP, uint>();

	private void DMGLLIDENOI()
	{
		EOHHFANOCMP.Clear();
		for (int i = 0; i < LPDEFIOCFIM.Count; i++)
		{
			FKLGDKPLALF fKLGDKPLALF = DABDNAIDGKD.get_Item(LPDEFIOCFIM.get_Item(i).IHCHOJFOAAJ);
			string[] array = LKPKEOCIFAI.LDMGCJOJDPA.GetDataById(fKLGDKPLALF.EEIHHPDOLBF).KELCKCNKEKC.Split(':');
			if (array.Length == 2)
			{
				uint.TryParse(array[0], out var result);
				uint.TryParse(array[1], out var result2);
				EOHHFANOCMP.TryGetValue(result, out var value);
				EOHHFANOCMP.set_Item(result, value + result2);
			}
		}
		CIKOMNEDFOD.IPJPAEIELIM(LPDEFIOCFIM, EOHHFANOCMP);
	}

	public override void GKNNKFOHCAP()
	{
		List<ulong> list = new List<ulong>();
		foreach (PAPEPPJNLGC item in LPDEFIOCFIM)
		{
			FKLGDKPLALF fKLGDKPLALF = MOLLBAIAKEA.get_Item(item.JFDBEBMJNEE);
			list.Add(fKLGDKPLALF.EJNJEKKMDMC);
		}
		CIKOMNEDFOD.DLODMMBEMDK(NGADOECMJMP: false);
		Singleton<LIKELBFEHGG>.Instance.OGDCLHLGNBG(list, OPFAIELGIBF);
	}

	public override void JBPGBCLFFPG()
	{
		MOLLBAIAKEA.Clear();
		DABDNAIDGKD.Clear();
		List<FKLGDKPLALF> source = Singleton<LIKELBFEHGG>.Instance.JFBEMOLGKOO();
		source = source.OrderByDescending((FKLGDKPLALF d) => d.IILPPJKCLIO).ToList();
		for (int num = source.Count - 1; num >= 0; num--)
		{
			FKLGDKPLALF fKLGDKPLALF = source.get_Item(num);
			if (fKLGDKPLALF != null && fKLGDKPLALF.AAFADPIBLFO == 0 && !FKLGDKPLALF.LEHBEBCMBCK(fKLGDKPLALF.EJNJEKKMDMC))
			{
				MOLLBAIAKEA.Add(source.get_Item(num));
				DABDNAIDGKD.Add(source.get_Item(num).EJNJEKKMDMC, source.get_Item(num));
			}
		}
		if (DEHEFBAMMLN != null)
		{
			DEHEFBAMMLN.ELJBEGGFCNM(MOLLBAIAKEA);
			DEHEFBAMMLN.LGCNDICBEGJ();
			MOLLBAIAKEA = DEHEFBAMMLN.FNOOFEDENDP() as List<FKLGDKPLALF>;
		}
	}

	public KDNNJIOCHMJ(BBALBCGLJED NMMILDIJDLE, int HNDJFLMBJMI)
		: base(NMMILDIJDLE, HNDJFLMBJMI)
	{
	}

	private void KAPNJKHBDNH(FKLGDKPLALF BDHOBJKENEE, ScrollListChild FPHDKBLFAPJ)
	{
		FPHDKBLFAPJ.PNIJEOPHBEE();
		LFIILIEABIJ.Clear();
		foreach (KeyValuePair<uint, uint> item in BDHOBJKENEE.MFBLBECMLFK)
		{
			MFIBNDNAIKP nLCEOGLCJCH = Singleton<LIKELBFEHGG>.Instance.OINCPNPMFED(item.Key).NLCEOGLCJCH;
			LFIILIEABIJ.TryGetValue(nLCEOGLCJCH, out var value);
			value += item.Value;
			LFIILIEABIJ.set_Item(nLCEOGLCJCH, value);
		}
		foreach (KeyValuePair<MFIBNDNAIKP, uint> item2 in LFIILIEABIJ)
		{
			ONMLNDAMDLL.PFIIFNHHGAE(item2.Key, item2.Value.ToString(), FPHDKBLFAPJ, Color.white);
		}
	}

	public override void EBIBKPOBOEP(params object[] IIMDABNHAKL)
	{
		OJAAPIFPFOH = IIMDABNHAKL[0] as GFButton;
		ADCDNICLHAB = IIMDABNHAKL[1] as RectTransform;
		GDAFPBPJKPG = IIMDABNHAKL[2] as GFButton;
		HHMNLBPNFGL = IIMDABNHAKL[3] as RectTransform;
	}

	public override void OOBMAFNFHCM()
	{
		HLJGLJDHNLF();
		CIKOMNEDFOD.DALBAEIBJGM(MOLLBAIAKEA.Count);
		DMGLLIDENOI();
		HNPDKPBBNJF.BOCNBCKMHOI(CIKOMNEDFOD.EDFIILIJPFM, DABDNAIDGKD.Count > 0);
	}

	public override void FOPFFBDOCHG(bool JNFINIOCLBP)
	{
		PECGJJDCJFL CS_0024_003C_003E8__locals16 = new PECGJJDCJFL();
		CS_0024_003C_003E8__locals16.isOn = JNFINIOCLBP;
		CS_0024_003C_003E8__locals16._003C_003E4__this = this;
		base.FOPFFBDOCHG(CS_0024_003C_003E8__locals16.isOn);
		Singleton<LIKELBFEHGG>.Instance.BCLCLBGGLNM(LIMDFHLKMCB, (int o) =>
		{
			if (o == -1000001)
			{
				PDOCNHDPILG.DBMKKEFBMDF(CS_0024_003C_003E8__locals16.isOn ? HOMJKCMHFCE.OEFJKLGKDEC(220007) : HOMJKCMHFCE.OEFJKLGKDEC(220008));
				CS_0024_003C_003E8__locals16._003C_003E4__this.CIKOMNEDFOD.ENIMMENFHCH.NEKENOLFAJM(CS_0024_003C_003E8__locals16.isOn);
				CS_0024_003C_003E8__locals16._003C_003E4__this.EHFCNGIMJKB.get_Item(CS_0024_003C_003E8__locals16._003C_003E4__this.LIMDFHLKMCB).NEKENOLFAJM(CS_0024_003C_003E8__locals16.isOn);
				for (int i = 0; i < CS_0024_003C_003E8__locals16._003C_003E4__this.LPDEFIOCFIM.Count; i++)
				{
					if (CS_0024_003C_003E8__locals16._003C_003E4__this.LPDEFIOCFIM.get_Item(i).IHCHOJFOAAJ == CS_0024_003C_003E8__locals16._003C_003E4__this.LIMDFHLKMCB)
					{
						CS_0024_003C_003E8__locals16._003C_003E4__this.LPDEFIOCFIM.RemoveAt(i);
						CS_0024_003C_003E8__locals16._003C_003E4__this.EHFCNGIMJKB.get_Item(CS_0024_003C_003E8__locals16._003C_003E4__this.LIMDFHLKMCB).NKKEJDKGIKJ(JJBLGHEKMCD: false);
						break;
					}
				}
				CS_0024_003C_003E8__locals16._003C_003E4__this.DMGLLIDENOI();
			}
		});
	}

	private void GMKPOJMFCHD(int JFDBEBMJNEE, MJHJCPICCOD OIAPNLFMIFI, bool MDGMOALONOI)
	{
		if (MDGMOALONOI)
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(398057));
		}
		bool flag = true;
		FKLGDKPLALF fKLGDKPLALF = MOLLBAIAKEA.get_Item(JFDBEBMJNEE);
		for (int i = 0; i < LPDEFIOCFIM.Count; i++)
		{
			if (LPDEFIOCFIM.get_Item(i).IHCHOJFOAAJ == fKLGDKPLALF.EJNJEKKMDMC)
			{
				LPDEFIOCFIM.RemoveAt(i);
				flag = false;
				OIAPNLFMIFI.NKKEJDKGIKJ(JJBLGHEKMCD: false);
				break;
			}
		}
		if (flag && !MDGMOALONOI)
		{
			if (LPDEFIOCFIM.Count >= CIKOMNEDFOD.DKGOJOBGHMO())
			{
				PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(398057));
				flag = false;
				OIAPNLFMIFI.NKKEJDKGIKJ(JJBLGHEKMCD: false);
			}
			else
			{
				LPDEFIOCFIM.Add(new PAPEPPJNLGC(fKLGDKPLALF.EJNJEKKMDMC, 1, JFDBEBMJNEE));
				OIAPNLFMIFI.NKKEJDKGIKJ(JJBLGHEKMCD: true);
			}
		}
		OIAPNLFMIFI.KAEKFEPMOGF(JMIBAFKJDJF: true);
	}

	protected override void IBKHNIKNMJB(int JFDBEBMJNEE, LoopGridViewItem FDMMKGKDJHI)
	{
		DLBIOBEBBHD CS_0024_003C_003E8__locals8 = new DLBIOBEBBHD();
		CS_0024_003C_003E8__locals8._003C_003E4__this = this;
		CS_0024_003C_003E8__locals8.index = JFDBEBMJNEE;
		if (CS_0024_003C_003E8__locals8.index >= MOLLBAIAKEA.Count)
		{
			return;
		}
		FKLGDKPLALF fKLGDKPLALF = MOLLBAIAKEA.get_Item(CS_0024_003C_003E8__locals8.index);
		MJHJCPICCOD mJHJCPICCOD = FDMMKGKDJHI.DMLAAAJAFLL as MJHJCPICCOD;
		int instanceID = FDMMKGKDJHI.gameObject.GetInstanceID();
		if (PEMBHIEOAOF == null)
		{
			PEMBHIEOAOF = new Dictionary<int, int>();
			EHFCNGIMJKB = new Dictionary<ulong, MJHJCPICCOD>();
		}
		if (PEMBHIEOAOF.ContainsKey(instanceID))
		{
			PEMBHIEOAOF.set_Item(instanceID, CS_0024_003C_003E8__locals8.index);
		}
		else
		{
			PEMBHIEOAOF.Add(instanceID, CS_0024_003C_003E8__locals8.index);
		}
		ulong num = fKLGDKPLALF.EJNJEKKMDMC;
		if (EHFCNGIMJKB.ContainsKey(num))
		{
			EHFCNGIMJKB.set_Item(num, mJHJCPICCOD);
		}
		else
		{
			EHFCNGIMJKB.Add(num, mJHJCPICCOD);
		}
		mJHJCPICCOD.ANNIBBKJHLA(fKLGDKPLALF.EJNJEKKMDMC, fKLGDKPLALF.EEIHHPDOLBF, fKLGDKPLALF.NLCEOGLCJCH, fKLGDKPLALF.AAFADPIBLFO, fKLGDKPLALF.CJDBGAAANPA, () =>
		{
			CS_0024_003C_003E8__locals8._003C_003E4__this.CFHIPHDPNFF(CS_0024_003C_003E8__locals8.index);
		});
		EOKNLCFCHHI(mJHJCPICCOD, 0);
		for (int num2 = 0; num2 < LPDEFIOCFIM.Count; num2++)
		{
			if (LPDEFIOCFIM.get_Item(num2).IHCHOJFOAAJ == fKLGDKPLALF.EJNJEKKMDMC)
			{
				mJHJCPICCOD.KAEKFEPMOGF(JMIBAFKJDJF: true);
				mJHJCPICCOD.NKKEJDKGIKJ(JJBLGHEKMCD: true);
				break;
			}
		}
		mJHJCPICCOD.KAEKFEPMOGF(LIMDFHLKMCB == num);
	}

	public override void IAECACHJLLL()
	{
		base.IAECACHJLLL();
		ComScreenItemV2RemouldPluginBase.GGDFCPEDKEG sortId = (ComScreenItemV2RemouldPluginBase.GGDFCPEDKEG)DEHEFBAMMLN.SortId;
		int num = 5;
		switch (sortId)
		{
		case ComScreenItemV2RemouldPluginBase.GGDFCPEDKEG.Rank3:
			num = 3;
			break;
		case ComScreenItemV2RemouldPluginBase.GGDFCPEDKEG.Rank4:
			num = 4;
			break;
		}
		for (int i = 0; i < MOLLBAIAKEA.Count; i++)
		{
			if (LPDEFIOCFIM.Count >= CIKOMNEDFOD.DKGOJOBGHMO())
			{
				break;
			}
			if (MOLLBAIAKEA.get_Item(i).CJDBGAAANPA || MOLLBAIAKEA.get_Item(i).IILPPJKCLIO > num)
			{
				continue;
			}
			bool flag = false;
			for (int j = 0; j < LPDEFIOCFIM.Count; j++)
			{
				if (LPDEFIOCFIM.get_Item(j).JFDBEBMJNEE == i)
				{
					LPDEFIOCFIM.get_Item(j).CCFNJIAIHMB = 1;
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				LPDEFIOCFIM.Add(new PAPEPPJNLGC(MOLLBAIAKEA.get_Item(i).EJNJEKKMDMC, 1, i));
			}
		}
		if (LPDEFIOCFIM.Count != 0)
		{
			int num2 = -1;
			for (int num3 = LPDEFIOCFIM.Count - 1; num3 >= 0; num3--)
			{
				PAPEPPJNLGC pAPEPPJNLGC = LPDEFIOCFIM.get_Item(num3);
				if (num2 == -1 || pAPEPPJNLGC.JFDBEBMJNEE < num2)
				{
					num2 = pAPEPPJNLGC.JFDBEBMJNEE;
					CFHIPHDPNFF(num2, NBPMOABNJGI: true);
				}
			}
			PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(220077));
			DMGLLIDENOI();
		}
		else
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(1094));
		}
		CIKOMNEDFOD.GOHHAFLNAGG.OOBMAFNFHCM();
	}

	[CompilerGenerated]
	private void PBGDICAHDBG()
	{
		if (DEHEFBAMMLN != null)
		{
			MOLLBAIAKEA = DEHEFBAMMLN.FNOOFEDENDP() as List<FKLGDKPLALF>;
		}
		ELFJCCBCDAL();
		OOBMAFNFHCM();
	}

	private void ELFJCCBCDAL()
	{
		LPDEFIOCFIM.Clear();
	}

	private void DEEEDGKBPMB(FKLGDKPLALF DCGFHPJOBND)
	{
		LuaBindingNew kHPHKEFOMJM = CIKOMNEDFOD.KHPHKEFOMJM;
		CIKOMNEDFOD.KHPHKEFOMJM.KJKHOEOBEPE(JLDANEKNAAH: true);
		CIKOMNEDFOD.HCJKFFGDCLH.KJKHOEOBEPE(JLDANEKNAAH: true);
		CIKOMNEDFOD.NJDIDEEGJFJ.KJKHOEOBEPE(JLDANEKNAAH: false);
		CIKOMNEDFOD.NFEDMCDKLOO.KJKHOEOBEPE(JLDANEKNAAH: true);
		CIKOMNEDFOD.ENIMMENFHCH.NEKENOLFAJM(DCGFHPJOBND.CJDBGAAANPA);
		Text text = kHPHKEFOMJM.GMBACJEEACH<Text>("mText_Name");
		Text text2 = kHPHKEFOMJM.GMBACJEEACH<Text>("mText_Type");
		Image image = kHPHKEFOMJM.GMBACJEEACH<Image>("mImg_QualityLine");
		ScrollListChild fPHDKBLFAPJ = kHPHKEFOMJM.GMBACJEEACH<ScrollListChild>("mScrollListChild_FeaturesEntry");
		ScrollListChild fPHDKBLFAPJ2 = kHPHKEFOMJM.GMBACJEEACH<ScrollListChild>("mScrollListChild_MasterPoint");
		text2.text = HOMJKCMHFCE.OEFJKLGKDEC(398035);
		text.text = DCGFHPJOBND.MOLMKCBPIAH;
		image.color = HOMJKCMHFCE.BNKHNBLJLLJ((int)DCGFHPJOBND.IILPPJKCLIO);
		OELKHCLLPOM(DCGFHPJOBND, fPHDKBLFAPJ);
		KAPNJKHBDNH(DCGFHPJOBND, fPHDKBLFAPJ2);
	}

	private void CFHIPHDPNFF(int JFDBEBMJNEE, bool NBPMOABNJGI = false)
	{
		FKLGDKPLALF fKLGDKPLALF = MOLLBAIAKEA.get_Item(JFDBEBMJNEE);
		if (EHFCNGIMJKB.TryGetValue(fKLGDKPLALF.EJNJEKKMDMC, out var value) && value != null)
		{
			if (LIMDFHLKMCB != 0)
			{
				EHFCNGIMJKB.get_Item(LIMDFHLKMCB).KAEKFEPMOGF(JMIBAFKJDJF: false);
			}
			if (!NBPMOABNJGI)
			{
				GMKPOJMFCHD(JFDBEBMJNEE, value, fKLGDKPLALF.CJDBGAAANPA);
			}
			LIMDFHLKMCB = fKLGDKPLALF.EJNJEKKMDMC;
			DEEEDGKBPMB(fKLGDKPLALF);
			DMGLLIDENOI();
		}
	}

	private void OELKHCLLPOM(FKLGDKPLALF BDHOBJKENEE, ScrollListChild FPHDKBLFAPJ)
	{
		FPHDKBLFAPJ.PNIJEOPHBEE();
		foreach (KeyValuePair<uint, uint> item in BDHOBJKENEE.MFBLBECMLFK)
		{
			new HBOKDKMIKMM(FPHDKBLFAPJ.JBJILGPFMHJ()).FLALNIJDPHE(item.Key, item.Value);
		}
		FPHDKBLFAPJ.GetComponent<GridLayoutGroup>().enabled = true;
	}

	public override void FJCKNDEFDKB()
	{
		JBPGBCLFFPG();
		DEHEFBAMMLN = Singleton<NNHAJKKJGGJ>.Instance.JDNOEGGCKMC(CIKOMNEDFOD.NGMJOHOBICL(), MOLLBAIAKEA, () =>
		{
			if (DEHEFBAMMLN != null)
			{
				MOLLBAIAKEA = DEHEFBAMMLN.FNOOFEDENDP() as List<FKLGDKPLALF>;
			}
			ELFJCCBCDAL();
			OOBMAFNFHCM();
		}, null, true, OJAAPIFPFOH, GDAFPBPJKPG, ADCDNICLHAB, HHMNLBPNFGL);
		DEHEFBAMMLN.mBtn_TypeScreen.KJKHOEOBEPE(JLDANEKNAAH: true);
		DEHEFBAMMLN.IsDown = false;
		CIKOMNEDFOD.IIMFPKIAFNL(KFPHNKPNIPP, IBKHNIKNMJB);
		if (DEHEFBAMMLN != null)
		{
			DEHEFBAMMLN.ELJBEGGFCNM(MOLLBAIAKEA);
			DEHEFBAMMLN.LGCNDICBEGJ();
			MOLLBAIAKEA = DEHEFBAMMLN.FNOOFEDENDP() as List<FKLGDKPLALF>;
		}
	}

	public override void ENGADFKMDHK()
	{
		base.ENGADFKMDHK();
		CIKOMNEDFOD.GNKHACPHJAH(0);
		DEHEFBAMMLN.mBtn_TypeScreen.KJKHOEOBEPE(JLDANEKNAAH: false);
		DEHEFBAMMLN.mBtn_Close.onClick.Invoke();
		if (DEHEFBAMMLN != null)
		{
			DEHEFBAMMLN.MHEEICBDOEE();
		}
		DEHEFBAMMLN = null;
	}

	private void OPFAIELGIBF(int FBALCCPOKGO)
	{
		PNOLDNANLOM CS_0024_003C_003E8__locals7 = new PNOLDNANLOM();
		CS_0024_003C_003E8__locals7.ret = FBALCCPOKGO;
		CS_0024_003C_003E8__locals7._003C_003E4__this = this;
		CIKOMNEDFOD.DLODMMBEMDK(NGADOECMJMP: true);
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIRepositoryDecomposingDialog, (Action)(() =>
		{
			if (CS_0024_003C_003E8__locals7.ret == -1000001)
			{
				Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL(new PBAGCMJFFDJ(null, () =>
				{
					CS_0024_003C_003E8__locals7._003C_003E4__this.LIMDFHLKMCB = 0uL;
					CS_0024_003C_003E8__locals7._003C_003E4__this.LPDEFIOCFIM.Clear();
					CS_0024_003C_003E8__locals7._003C_003E4__this.JBPGBCLFFPG();
					CS_0024_003C_003E8__locals7._003C_003E4__this.OOBMAFNFHCM();
				}));
			}
		}));
	}

	public override void HLJGLJDHNLF()
	{
		CIKOMNEDFOD.GNKHACPHJAH(MOLLBAIAKEA.Count);
	}
}
