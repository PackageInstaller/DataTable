using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Data;
using ProtoObject;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class LFHMJIMFMLG : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private class HGNCNAOFEFC : global::IEHFMHJIOKH<DevelopProperty>
	{
		private readonly Text MKNDCMOKACI;

		private readonly InputField GPGCPCMAAML;

		private int HEHLEIJBOGO;

		public override void OOBMAFNFHCM()
		{
			DevelopProperty jPCDKDEOKMG = JPCDKDEOKMG;
			string text = jPCDKDEOKMG.ToString();
			DOJMNCEFIOO dOJMNCEFIOO = HOMJKCMHFCE.JPIJOIMLAHE(text);
			MKNDCMOKACI.text = ((dOJMNCEFIOO != null) ? dOJMNCEFIOO.JCKKEMPFJOB.EFBNCCHMFCE : text);
			GPGCPCMAAML.text = HEHLEIJBOGO.ToString();
		}

		public HGNCNAOFEFC(RectTransform IIHMKDNGOAA)
			: base(IIHMKDNGOAA)
		{
			MKNDCMOKACI = IIHMKDNGOAA.Find("Name").GetComponent<Text>();
			GPGCPCMAAML = IIHMKDNGOAA.Find("InputField").GetComponent<InputField>();
			GPGCPCMAAML.onValueChanged.AddListener(LADOFMILBKC);
			MKNDCMOKACI.text = string.Empty;
		}

		protected override void IBFLLHDMMKE()
		{
			GPGCPCMAAML.onValueChanged.RemoveListener(LADOFMILBKC);
			UnityEngine.Object.Destroy(OCJJGAOBAFC.gameObject);
		}

		public void HEFNMPNECFI(int IMBDBDFDNLH)
		{
			HEHLEIJBOGO = IMBDBDFDNLH;
		}

		private void LADOFMILBKC(string EFAOABPGIJN)
		{
			int hEHLEIJBOGO = HEHLEIJBOGO;
			if (!int.TryParse(EFAOABPGIJN, out HEHLEIJBOGO))
			{
				GPGCPCMAAML.text = hEHLEIJBOGO.ToString();
			}
		}

		public int BDCJABPHONE()
		{
			return HEHLEIJBOGO;
		}
	}

	[CompilerGenerated]
	private sealed class JPHCECDDMOG
	{
		public uint id;

		public LFHMJIMFMLG _003C_003E4__this;

		public JPHCECDDMOG()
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

		internal void MGIBDCMGNOO()
		{
			_003C_003E4__this.HOAMLEAKJEM.Remove(id);
			_003C_003E4__this.PNLJMEKMODP();
		}
	}

	[CompilerGenerated]
	private sealed class JNFMHBNOCFD
	{
		public uint id;

		public LFHMJIMFMLG _003C_003E4__this;

		public JNFMHBNOCFD()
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

		internal void DAIEALBJEDG()
		{
			_003C_003E4__this.FKNLCPCKHJJ.Remove(id);
			_003C_003E4__this.PNLJMEKMODP();
		}
	}

	[CompilerGenerated]
	private sealed class JJANEFLNBGL
	{
		public uint skillId;

		public LFHMJIMFMLG _003C_003E4__this;

		public JJANEFLNBGL()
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

		internal void FECLOMDCGOG()
		{
			_003C_003E4__this.HOAMLEAKJEM.Remove(skillId);
			_003C_003E4__this.PNLJMEKMODP();
		}
	}

	[CompilerGenerated]
	private sealed class ACBBLBPGHAE
	{
		public uint skillId;

		public LFHMJIMFMLG _003C_003E4__this;

		internal void CFDALOPONPB()
		{
			_003C_003E4__this.FKNLCPCKHJJ.Remove(skillId);
			_003C_003E4__this.PNLJMEKMODP();
		}

		public ACBBLBPGHAE()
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
	private sealed class KAEEJHEFKMG
	{
		public uint skillId;

		public LFHMJIMFMLG _003C_003E4__this;

		public KAEEJHEFKMG()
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

		internal void LONEGPEOJIL()
		{
			_003C_003E4__this.FKNLCPCKHJJ.Remove(skillId);
			_003C_003E4__this.PNLJMEKMODP();
		}
	}

	[CompilerGenerated]
	private sealed class IGIFOKCGPEH
	{
		public uint skillId;

		public LFHMJIMFMLG _003C_003E4__this;

		public IGIFOKCGPEH()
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

		internal void AOBGHGOKIPC()
		{
			_003C_003E4__this.GGBBDMGKHOE.Remove(skillId);
			_003C_003E4__this.PNLJMEKMODP();
		}
	}

	private Text LDIMAGLOLCN;

	private Text BIGBFHADIKG;

	private Text GAOKJFNMCKA;

	private Text OMEABNGAPNJ;

	private Text BDLDDBOMOHF;

	private RectTransform ENGGGEHLJPM;

	private RectTransform NIGLMHPMEGG;

	private RectTransform KJMKOMCAAMJ;

	private Button BBFLFFAIFLJ;

	private Button FDAJBDADMMM;

	private Button MMOMDIJLKLG;

	private Button AIJDDAFLAFA;

	private InputField PDJBIEIGMOK;

	private InputField OABEOBNCEIP;

	private InputField FNAIIMAAKIK;

	private InputField LBLLMGLMDGJ;

	private Button GDAFPBPJKPG;

	private Button FEMLMBNDBHM;

	private EANOBKBEAIO MKKCALIFAAH;

	private uint MHNEDBJJAJC;

	private KIGIFPPMDJM MHOMGIADNBB;

	private readonly HFMDMMDOOMO EIIFEPIOOIN;

	private RectTransform FGKAHNPFLMJ;

	private RectTransform MDNNIOCMMPL;

	private readonly List<HGNCNAOFEFC> JBFFEMDBHID = new List<HGNCNAOFEFC>();

	private List<GameObject> OFEKGGIANFE = new List<GameObject>();

	private List<GameObject> EHCCHLKOGFO = new List<GameObject>();

	private List<uint> HOAMLEAKJEM = new List<uint>();

	private List<uint> FKNLCPCKHJJ = new List<uint>();

	private List<uint> GGBBDMGKHOE = new List<uint>();

	private List<uint> OOKHCKMJCII = new List<uint>();

	private readonly List<DevelopProperty> APAJBGPJNOC = new List<DevelopProperty>
	{
		DevelopProperty.Pow,
		DevelopProperty.ShieldArmor,
		DevelopProperty.Crit,
		DevelopProperty.CritMult,
		DevelopProperty.MaxAp,
		DevelopProperty.MaxHp,
		DevelopProperty.MaxWillValue
	};

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		if (MKKCALIFAAH != null)
		{
			OABEOBNCEIP.text = string.Join(",", MKKCALIFAAH.GJMGAIDGFAA);
			List<uint> list = MKKCALIFAAH.DOHHHKIDDEJ.AFALBEJNOGK.GOKKPHDNOII.PJOFGPJCPND.ToList();
			for (int i = 0; i < list.Count; i++)
			{
				JJANEFLNBGL CS_0024_003C_003E8__locals26 = new JJANEFLNBGL();
				CS_0024_003C_003E8__locals26._003C_003E4__this = this;
				CS_0024_003C_003E8__locals26.skillId = list.get_Item(i);
				GameObject gameObject = KPJNNKPMHIG();
				GameObject gameObject2 = EDBOODJKABI();
				Text componentInChildren = gameObject.GetComponentInChildren<Text>();
				Text componentInChildren2 = gameObject2.GetComponentInChildren<Text>();
				if (componentInChildren != null)
				{
					componentInChildren.text = CS_0024_003C_003E8__locals26.skillId.ToString();
				}
				if (componentInChildren2 != null)
				{
					componentInChildren2.text = CS_0024_003C_003E8__locals26.skillId.ToString();
				}
				gameObject2.GetComponentInChildren<Button>().onClick.AddListener(() =>
				{
					CS_0024_003C_003E8__locals26._003C_003E4__this.HOAMLEAKJEM.Remove(CS_0024_003C_003E8__locals26.skillId);
					CS_0024_003C_003E8__locals26._003C_003E4__this.PNLJMEKMODP();
				});
				OFEKGGIANFE.Add(gameObject);
				EHCCHLKOGFO.Add(gameObject2);
				HOAMLEAKJEM.Add(CS_0024_003C_003E8__locals26.skillId);
			}
			list = MKKCALIFAAH.CFHEFFFFADK.ToList();
			for (int num = 0; num < list.Count; num++)
			{
				ACBBLBPGHAE CS_0024_003C_003E8__locals29 = new ACBBLBPGHAE();
				CS_0024_003C_003E8__locals29._003C_003E4__this = this;
				CS_0024_003C_003E8__locals29.skillId = list.get_Item(num);
				GameObject gameObject = KPJNNKPMHIG();
				GameObject gameObject2 = EDBOODJKABI();
				Text componentInChildren = gameObject.GetComponentInChildren<Text>();
				Text componentInChildren2 = gameObject2.GetComponentInChildren<Text>();
				if (componentInChildren != null)
				{
					componentInChildren.text = CS_0024_003C_003E8__locals29.skillId.ToString();
				}
				if (componentInChildren2 != null)
				{
					componentInChildren2.text = CS_0024_003C_003E8__locals29.skillId.ToString();
				}
				gameObject2.GetComponentInChildren<Button>().onClick.AddListener(() =>
				{
					CS_0024_003C_003E8__locals29._003C_003E4__this.FKNLCPCKHJJ.Remove(CS_0024_003C_003E8__locals29.skillId);
					CS_0024_003C_003E8__locals29._003C_003E4__this.PNLJMEKMODP();
				});
				OFEKGGIANFE.Add(gameObject);
				EHCCHLKOGFO.Add(gameObject2);
				FKNLCPCKHJJ.Add(CS_0024_003C_003E8__locals29.skillId);
			}
		}
		else
		{
			OABEOBNCEIP.text = string.Join(",", MHOMGIADNBB.GPCLGILBBBI);
			List<uint> list2 = new List<uint>();
			list2.Add(MHOMGIADNBB.KOPGIMBDJJB);
			list2.Add(MHOMGIADNBB.ODPBAFHHPOP);
			list2.Add(MHOMGIADNBB.FKNJFMALPBJ);
			list2.Add(MHOMGIADNBB.CJLMGGHBLBA);
			list2.Add(MHOMGIADNBB.CGGEECAOBGO);
			list2.Add(MHOMGIADNBB.GCPLFFLKGMH);
			for (int num2 = 0; num2 < list2.Count; num2++)
			{
				uint num3 = list2.get_Item(num2);
				GameObject gameObject = KPJNNKPMHIG();
				GameObject gameObject2 = EDBOODJKABI();
				Text componentInChildren = gameObject.GetComponentInChildren<Text>();
				Text componentInChildren2 = gameObject2.GetComponentInChildren<Text>();
				gameObject2.GetComponentInChildren<Button>().gameObject.SetActive(value: false);
				if (componentInChildren != null)
				{
					componentInChildren.text = num3.ToString();
				}
				if (componentInChildren2 != null)
				{
					componentInChildren2.text = num3.ToString();
				}
				OFEKGGIANFE.Add(gameObject);
				EHCCHLKOGFO.Add(gameObject2);
			}
			for (int num4 = 0; num4 < MHOMGIADNBB.CHAAGEDMMAE.Count; num4++)
			{
				KAEEJHEFKMG CS_0024_003C_003E8__locals32 = new KAEEJHEFKMG();
				CS_0024_003C_003E8__locals32._003C_003E4__this = this;
				CS_0024_003C_003E8__locals32.skillId = MHOMGIADNBB.CHAAGEDMMAE[num4];
				GameObject gameObject = KPJNNKPMHIG();
				GameObject gameObject2 = EDBOODJKABI();
				Text componentInChildren = gameObject.GetComponentInChildren<Text>();
				Text componentInChildren2 = gameObject2.GetComponentInChildren<Text>();
				gameObject2.GetComponentInChildren<Button>().onClick.AddListener(() =>
				{
					CS_0024_003C_003E8__locals32._003C_003E4__this.FKNLCPCKHJJ.Remove(CS_0024_003C_003E8__locals32.skillId);
					CS_0024_003C_003E8__locals32._003C_003E4__this.PNLJMEKMODP();
				});
				if (componentInChildren != null)
				{
					componentInChildren.text = CS_0024_003C_003E8__locals32.skillId.ToString();
				}
				if (componentInChildren2 != null)
				{
					componentInChildren2.text = CS_0024_003C_003E8__locals32.skillId.ToString();
				}
				OFEKGGIANFE.Add(gameObject);
				EHCCHLKOGFO.Add(gameObject2);
				FKNLCPCKHJJ.Add(CS_0024_003C_003E8__locals32.skillId);
			}
			for (int num5 = 0; num5 < MHOMGIADNBB.ODBKPMEJLCO.Count; num5++)
			{
				IGIFOKCGPEH CS_0024_003C_003E8__locals35 = new IGIFOKCGPEH();
				CS_0024_003C_003E8__locals35._003C_003E4__this = this;
				CS_0024_003C_003E8__locals35.skillId = MHOMGIADNBB.ODBKPMEJLCO[num5];
				GameObject gameObject = KPJNNKPMHIG();
				GameObject gameObject2 = EDBOODJKABI();
				Text componentInChildren = gameObject.GetComponentInChildren<Text>();
				Text componentInChildren2 = gameObject2.GetComponentInChildren<Text>();
				gameObject2.GetComponentInChildren<Button>().onClick.AddListener(() =>
				{
					CS_0024_003C_003E8__locals35._003C_003E4__this.GGBBDMGKHOE.Remove(CS_0024_003C_003E8__locals35.skillId);
					CS_0024_003C_003E8__locals35._003C_003E4__this.PNLJMEKMODP();
				});
				if (componentInChildren != null)
				{
					componentInChildren.text = CS_0024_003C_003E8__locals35.skillId.ToString();
				}
				if (componentInChildren2 != null)
				{
					componentInChildren2.text = CS_0024_003C_003E8__locals35.skillId.ToString();
				}
				OFEKGGIANFE.Add(gameObject);
				EHCCHLKOGFO.Add(gameObject2);
				GGBBDMGKHOE.Add(CS_0024_003C_003E8__locals35.skillId);
			}
		}
		HGECEJGPPMB();
	}

	protected override void FAGHHFMMNLH()
	{
		_ = MLLNNPOCEDM.transform;
		LuaBindingNew component = MLLNNPOCEDM.GetComponent<LuaBindingNew>();
		ENGGGEHLJPM = component.GMBACJEEACH<RectTransform>("mTrans_InitHolder");
		KJMKOMCAAMJ = component.GMBACJEEACH<RectTransform>("mTrans_FinalHolder");
		BBFLFFAIFLJ = component.GMBACJEEACH<Button>("mBtn_Add");
		BBFLFFAIFLJ.onClick.AddListener(JINGAMMNEPB);
		FDAJBDADMMM = component.GMBACJEEACH<Button>("mBtn_Remove");
		FDAJBDADMMM.onClick.AddListener(FEIKLIPGEEG);
		GDAFPBPJKPG = component.GMBACJEEACH<Button>("mBtn_Close");
		GDAFPBPJKPG.onClick.AddListener(FMJCAONMDDD);
		FEMLMBNDBHM = component.GMBACJEEACH<Button>("mBtn_Save");
		FEMLMBNDBHM.onClick.AddListener(BHPBLDNGLLD);
		FNAIIMAAKIK = component.GMBACJEEACH<InputField>("mInputField_Skill");
		LBLLMGLMDGJ = component.GMBACJEEACH<InputField>("mInputField_PassiveSkill");
		MMOMDIJLKLG = component.GMBACJEEACH<Button>("mBtn_PassiveAdd");
		MMOMDIJLKLG.onClick.AddListener(JJPOJLEBEEH);
		AIJDDAFLAFA = component.GMBACJEEACH<Button>("mBtn_PassiveRemove");
		AIJDDAFLAFA.onClick.AddListener(GBHHBDLBOAK);
		PDJBIEIGMOK = component.GMBACJEEACH<InputField>("mInputField_AI");
		OABEOBNCEIP = component.GMBACJEEACH<InputField>("mInputField_NowAI");
		NIGLMHPMEGG = component.GMBACJEEACH<RectTransform>("mTrans_Passive");
		NIGLMHPMEGG.gameObject.SetActive(MKKCALIFAAH == null);
		FGKAHNPFLMJ = component.GMBACJEEACH<RectTransform>("mTrans_PropertyContent");
		MDNNIOCMMPL = component.GMBACJEEACH<RectTransform>("mTrans_PropertyBar");
		IDDBIAHDCJM();
	}

	private GameObject EDBOODJKABI()
	{
		GameObject gameObject = Singleton<JIHMNDGPNMF>.Instance.EDLCGCOJHEO("LevelSelect/SkillItem.prefab");
		gameObject.transform.SetParent(KJMKOMCAAMJ);
		gameObject.transform.localScale = Vector3.one;
		gameObject.transform.localPosition = Vector3.zero;
		return gameObject;
	}

	protected override void FALCDMCOLAO()
	{
		HOAMLEAKJEM.Clear();
		FKNLCPCKHJJ.Clear();
		GGBBDMGKHOE.Clear();
		foreach (GameObject item in EHCCHLKOGFO)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(item);
		}
		foreach (GameObject item2 in OFEKGGIANFE)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(item2);
		}
		OFEKGGIANFE.Clear();
		EHCCHLKOGFO.Clear();
		BBFLFFAIFLJ.onClick.RemoveListener(JINGAMMNEPB);
		FDAJBDADMMM.onClick.RemoveListener(FEIKLIPGEEG);
		MMOMDIJLKLG.onClick.RemoveListener(JJPOJLEBEEH);
		AIJDDAFLAFA.onClick.RemoveListener(GBHHBDLBOAK);
		GDAFPBPJKPG.onClick.RemoveListener(FMJCAONMDDD);
		FEMLMBNDBHM.onClick.RemoveListener(BHPBLDNGLLD);
		MKKCALIFAAH = null;
		MHOMGIADNBB = null;
		PDJBIEIGMOK.text = string.Empty;
		FNAIIMAAKIK.text = string.Empty;
		LBLLMGLMDGJ.text = string.Empty;
		foreach (HGNCNAOFEFC item3 in JBFFEMDBHID)
		{
			item3.GCOIBHGFMOC();
		}
		JBFFEMDBHID.Clear();
	}

	private void JINGAMMNEPB()
	{
		if (uint.TryParse(FNAIIMAAKIK.text, out var result) && !FKNLCPCKHJJ.Contains(result))
		{
			FKNLCPCKHJJ.Add(result);
		}
		PNLJMEKMODP();
	}

	private void HGECEJGPPMB()
	{
		if (MKKCALIFAAH != null)
		{
			foreach (HGNCNAOFEFC item in JBFFEMDBHID)
			{
				DevelopProperty key = item.MDOEPDEILIN;
				MKKCALIFAAH.DOHHHKIDDEJ.AFALBEJNOGK.FIBJGOPMPBK.OPPJLAANDMD.TryGetValue((int)key, out var value);
				item.HEFNMPNECFI(value);
				item.OOBMAFNFHCM();
			}
		}
		if (EIIFEPIOOIN == null)
		{
			return;
		}
		uint nLNIODAMACF = MHOMGIADNBB.CNKAPIOBDKI;
		int jJDBINEHHEK = MHOMGIADNBB.DNODFMAFGGN + 1;
		JDKDNHKCDMF jDKDNHKCDMF = LKPKEOCIFAI.DMEFAEJNMPN(nLNIODAMACF, jJDBINEHHEK);
		if (jDKDNHKCDMF == null)
		{
			foreach (HGNCNAOFEFC item2 in JBFFEMDBHID)
			{
				item2.OOBMAFNFHCM();
			}
			return;
		}
		if (LKPKEOCIFAI.HKCMNDLFBLG.GetDataById(jDKDNHKCDMF.FOFDDIEMHCJ) == null)
		{
			foreach (HGNCNAOFEFC item3 in JBFFEMDBHID)
			{
				item3.OOBMAFNFHCM();
			}
			return;
		}
		foreach (HGNCNAOFEFC item4 in JBFFEMDBHID)
		{
			DevelopProperty developProperty = item4.MDOEPDEILIN;
			foreach (HFMDMMDOOMO.IFACELONOPO.AIMHJKLJOGG item5 in EIIFEPIOOIN.MHHLPMPBCDJ)
			{
				if ((ulong)item5.BJHIGAPDGBP == (ulong)developProperty)
				{
					item4.HEFNMPNECFI(item5.DNKINNAGKKE);
				}
			}
			item4.OOBMAFNFHCM();
		}
	}

	private void IDDBIAHDCJM()
	{
		foreach (DevelopProperty item in APAJBGPJNOC)
		{
			HGNCNAOFEFC hGNCNAOFEFC = new HGNCNAOFEFC(UnityEngine.Object.Instantiate(MDNNIOCMMPL, FGKAHNPFLMJ));
			hGNCNAOFEFC.PKBKGFGNFBL(item);
			hGNCNAOFEFC.FCHGPGONDMM(KGLHBNLBMMA: true);
			JBFFEMDBHID.Add(hGNCNAOFEFC);
		}
	}

	private void FEIKLIPGEEG()
	{
		if (uint.TryParse(FNAIIMAAKIK.text, out var result))
		{
			FKNLCPCKHJJ.Remove(result);
		}
		PNLJMEKMODP();
	}

	private void JJPOJLEBEEH()
	{
		if (uint.TryParse(LBLLMGLMDGJ.text, out var result) && !GGBBDMGKHOE.Contains(result))
		{
			GGBBDMGKHOE.Add(result);
		}
		PNLJMEKMODP();
	}

	private void PNLJMEKMODP()
	{
		for (int i = 0; i < EHCCHLKOGFO.Count; i++)
		{
			EHCCHLKOGFO.get_Item(i).SetActive(value: false);
		}
		if (MKKCALIFAAH != null)
		{
			List<uint> hOAMLEAKJEM = HOAMLEAKJEM;
			int num = 0;
			for (int j = 0; j < hOAMLEAKJEM.Count; j++)
			{
				JPHCECDDMOG CS_0024_003C_003E8__locals10 = new JPHCECDDMOG();
				CS_0024_003C_003E8__locals10._003C_003E4__this = this;
				CS_0024_003C_003E8__locals10.id = hOAMLEAKJEM.get_Item(j);
				GameObject gameObject;
				if (EHCCHLKOGFO.Count <= j)
				{
					gameObject = EDBOODJKABI();
					EHCCHLKOGFO.Add(gameObject);
				}
				else
				{
					gameObject = EHCCHLKOGFO.get_Item(j);
					gameObject.SetActive(value: true);
				}
				Button componentInChildren = gameObject.GetComponentInChildren<Button>();
				componentInChildren.onClick.RemoveAllListeners();
				componentInChildren.onClick.AddListener(() =>
				{
					CS_0024_003C_003E8__locals10._003C_003E4__this.HOAMLEAKJEM.Remove(CS_0024_003C_003E8__locals10.id);
					CS_0024_003C_003E8__locals10._003C_003E4__this.PNLJMEKMODP();
				});
				gameObject.GetComponentInChildren<Text>().text = CS_0024_003C_003E8__locals10.id.ToString();
			}
			num += MKKCALIFAAH.DOHHHKIDDEJ.AFALBEJNOGK.GOKKPHDNOII.PJOFGPJCPND.Count;
			hOAMLEAKJEM = FKNLCPCKHJJ;
			for (int num2 = 0; num2 < hOAMLEAKJEM.Count; num2++)
			{
				JNFMHBNOCFD CS_0024_003C_003E8__locals13 = new JNFMHBNOCFD();
				CS_0024_003C_003E8__locals13._003C_003E4__this = this;
				CS_0024_003C_003E8__locals13.id = hOAMLEAKJEM.get_Item(num2);
				GameObject gameObject2;
				if (EHCCHLKOGFO.Count <= num + num2)
				{
					gameObject2 = EDBOODJKABI();
					EHCCHLKOGFO.Add(gameObject2);
				}
				else
				{
					gameObject2 = EHCCHLKOGFO.get_Item(num + num2);
					gameObject2.SetActive(value: true);
				}
				Button componentInChildren2 = gameObject2.GetComponentInChildren<Button>();
				componentInChildren2.onClick.RemoveAllListeners();
				componentInChildren2.onClick.AddListener(() =>
				{
					CS_0024_003C_003E8__locals13._003C_003E4__this.FKNLCPCKHJJ.Remove(CS_0024_003C_003E8__locals13.id);
					CS_0024_003C_003E8__locals13._003C_003E4__this.PNLJMEKMODP();
				});
				gameObject2.GetComponentInChildren<Text>().text = CS_0024_003C_003E8__locals13.id.ToString();
			}
			return;
		}
		List<uint> list = new List<uint>();
		list.Add(MHOMGIADNBB.KOPGIMBDJJB);
		list.Add(MHOMGIADNBB.ODPBAFHHPOP);
		list.Add(MHOMGIADNBB.FKNJFMALPBJ);
		list.Add(MHOMGIADNBB.CJLMGGHBLBA);
		list.Add(MHOMGIADNBB.CGGEECAOBGO);
		list.Add(MHOMGIADNBB.GCPLFFLKGMH);
		list.AddRange(HOAMLEAKJEM);
		list.AddRange(GGBBDMGKHOE);
		for (int num3 = 0; num3 < list.Count; num3++)
		{
			uint num4 = list.get_Item(num3);
			if (EHCCHLKOGFO.Count <= num3)
			{
				GameObject item = EDBOODJKABI();
				EHCCHLKOGFO.Add(item);
			}
			else
			{
				EHCCHLKOGFO.get_Item(num3).SetActive(value: true);
			}
			EHCCHLKOGFO.get_Item(num3).GetComponentInChildren<Text>().text = num4.ToString();
		}
	}

	private GameObject KPJNNKPMHIG()
	{
		GameObject gameObject = Singleton<JIHMNDGPNMF>.Instance.EDLCGCOJHEO("LevelSelect/SkillItem.prefab");
		gameObject.transform.SetParent(ENGGGEHLJPM);
		gameObject.transform.localScale = Vector3.one;
		gameObject.transform.localPosition = Vector3.zero;
		return gameObject;
	}

	private void GBHHBDLBOAK()
	{
		if (uint.TryParse(LBLLMGLMDGJ.text, out var result))
		{
			GGBBDMGKHOE.Remove(result);
		}
		PNLJMEKMODP();
	}

	private void BHPBLDNGLLD()
	{
		if (MKKCALIFAAH != null)
		{
			MKKCALIFAAH.DOHHHKIDDEJ.AFALBEJNOGK.GOKKPHDNOII.PJOFGPJCPND.Clear();
			MKKCALIFAAH.DOHHHKIDDEJ.AFALBEJNOGK.GOKKPHDNOII.PJOFGPJCPND.AddRange(HOAMLEAKJEM);
			MKKCALIFAAH.CFHEFFFFADK = FKNLCPCKHJJ.ToList();
			if (!string.IsNullOrEmpty(PDJBIEIGMOK.text))
			{
				try
				{
					MKKCALIFAAH.GJMGAIDGFAA = ((IEnumerable<string>)PDJBIEIGMOK.text.Split(FOLNGIKNDAM.DLOCGCPIOLD)).Select((Func<string, int>)((string i) =>
					{
						//IL_0003: Invalid comparison between Unknown and I4
						if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
						{
							/*Error: Invalid branch target*/;
						}
						if ((int)/*Error near IL_0005: Stack underflow*/ > 2)
						{
							/*Error: Invalid branch target*/;
						}
						if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
						{
							/*Error: Invalid branch target*/;
						}
						/*Error: End of method reached without returning.*/;
					})).ToList();
				}
				catch (Exception)
				{
					Debug.LogError("解析出错！");
					return;
				}
				EOICOPLMKAL eOICOPLMKAL = Singleton<JPNCPBHPNLA>.Instance.PKBHFINDGGO((int)MKKCALIFAAH.DOHHHKIDDEJ.AFALBEJNOGK.JKOHLEAJKCF.BJHIGAPDGBP);
				if (eOICOPLMKAL != null && eOICOPLMKAL.KHPNDKKKENF != null && MKKCALIFAAH.GJMGAIDGFAA.Count > 0)
				{
					eOICOPLMKAL.KHPNDKKKENF.GPCLGILBBBI.Clear();
					eOICOPLMKAL.KHPNDKKKENF.GPCLGILBBBI.AddRange(MKKCALIFAAH.GJMGAIDGFAA);
				}
			}
			MKKCALIFAAH.DOHHHKIDDEJ.AFALBEJNOGK.OPPJLAANDMD = new Property();
			foreach (HGNCNAOFEFC item3 in JBFFEMDBHID)
			{
				DevelopProperty key = item3.MDOEPDEILIN;
				int num = item3.BDCJABPHONE();
				if (num != 0)
				{
					if (MKKCALIFAAH.DOHHHKIDDEJ.AFALBEJNOGK.FIBJGOPMPBK.OPPJLAANDMD.ContainsKey((int)key))
					{
						MKKCALIFAAH.DOHHHKIDDEJ.AFALBEJNOGK.FIBJGOPMPBK.OPPJLAANDMD[(int)key] = num;
					}
					else
					{
						MKKCALIFAAH.DOHHHKIDDEJ.AFALBEJNOGK.FIBJGOPMPBK.OPPJLAANDMD.Add((int)key, num);
					}
				}
			}
		}
		else
		{
			EIIFEPIOOIN.MHHLPMPBCDJ.Clear();
			foreach (HGNCNAOFEFC item4 in JBFFEMDBHID)
			{
				DevelopProperty developProperty = item4.MDOEPDEILIN;
				int num2 = item4.BDCJABPHONE();
				if (num2 != 0)
				{
					HFMDMMDOOMO.IFACELONOPO.AIMHJKLJOGG item = new HFMDMMDOOMO.IFACELONOPO.AIMHJKLJOGG
					{
						BJHIGAPDGBP = (uint)developProperty,
						DNKINNAGKKE = num2
					};
					EIIFEPIOOIN.MHHLPMPBCDJ.Add(item);
					DevelopProperty developProperty2 = developProperty.HLGMFMIOKEB();
					if (developProperty2 != DevelopProperty.None)
					{
						HFMDMMDOOMO.IFACELONOPO.AIMHJKLJOGG item2 = new HFMDMMDOOMO.IFACELONOPO.AIMHJKLJOGG
						{
							BJHIGAPDGBP = (uint)developProperty2,
							DNKINNAGKKE = num2
						};
						EIIFEPIOOIN.MHHLPMPBCDJ.Add(item2);
					}
				}
			}
			MHOMGIADNBB.FLJPPJJNHMC.Clear();
			MHOMGIADNBB.FLJPPJJNHMC.AddRange(FKNLCPCKHJJ);
			MHOMGIADNBB.CEOEGBGOGGB.Clear();
			MHOMGIADNBB.CEOEGBGOGGB.AddRange(GGBBDMGKHOE);
			if (!string.IsNullOrEmpty(PDJBIEIGMOK.text))
			{
				List<int> list = null;
				try
				{
					list = ((IEnumerable<string>)PDJBIEIGMOK.text.Split(FOLNGIKNDAM.DLOCGCPIOLD)).Select((Func<string, int>)((string i) =>
					{
						//IL_0003: Invalid comparison between Unknown and I4
						if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
						{
							/*Error: Invalid branch target*/;
						}
						if ((int)/*Error near IL_0005: Stack underflow*/ > 2)
						{
							/*Error: Invalid branch target*/;
						}
						if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
						{
							/*Error: Invalid branch target*/;
						}
						/*Error: End of method reached without returning.*/;
					})).ToList();
				}
				catch (Exception)
				{
					Debug.LogError("解析出错！");
					return;
				}
				if (list.Count > 0)
				{
					MHOMGIADNBB.GPCLGILBBBI.Clear();
					MHOMGIADNBB.GPCLGILBBBI.AddRange(list);
				}
			}
		}
		PDOCNHDPILG.DLPJCGHFIBL("保存成功！");
	}

	public LFHMJIMFMLG(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		if (BLBAOLKJKLI.CEGOMBCLFEM is EANOBKBEAIO)
		{
			MKKCALIFAAH = (EANOBKBEAIO)BLBAOLKJKLI.CEGOMBCLFEM;
		}
		else if (BLBAOLKJKLI.CEGOMBCLFEM is HFMDMMDOOMO hFMDMMDOOMO)
		{
			EIIFEPIOOIN = hFMDMMDOOMO;
			MHOMGIADNBB = LKPKEOCIFAI.BFMCMPGPCLP.GetDataById(hFMDMMDOOMO.BJHIGAPDGBP);
		}
	}

	private void FMJCAONMDDD()
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UISkillEdit, KOOODOBOGBA.OFPKOLFGBEM.BattleUI);
	}
}
