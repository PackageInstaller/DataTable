using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class EJLEAEDAMNJ
{
	public class JHGCJJAJLGO
	{
		protected Transform JKGCGJEILDL;

		protected RectTransform GAGGIDFCICG;

		protected Image KFMEAFOECCK;

		protected Text DNLIJLNAOAG;

		protected Text HGKDCKCBALA;

		protected Button GKALHOKINIG;

		protected RectTransform CBOFNAABABC;

		protected RectTransform OKKEGANKLLA;

		protected TextImgColor BEJMBCDOENI;

		protected Action<int, JHGCJJAJLGO> JKEHPFJFLLO;

		protected int GBFDGLCHEBG;

		[CompilerGenerated]
		private COMLNNHHBFH IGFACIHNPMN__BackingField;

		[CompilerGenerated]
		private bool KAEPMBNIEPC__BackingField;

		public COMLNNHHBFH MDOEPDEILIN
		{
			[CompilerGenerated]
			get
			{
				return IGFACIHNPMN__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				IGFACIHNPMN__BackingField = value;
			}
		}

		public bool LNHBGBEAHIP
		{
			[CompilerGenerated]
			get
			{
				return KAEPMBNIEPC__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				KAEPMBNIEPC__BackingField = value;
			}
		}

		public virtual void PKBKGFGNFBL(COMLNNHHBFH DMLAAAJAFLL)
		{
			MDOEPDEILIN = DMLAAAJAFLL;
			if (MDOEPDEILIN != null)
			{
				MHCBHMHCEJC(MDOEPDEILIN.MOLMKCBPIAH);
				HACMGHNIMIE(MDOEPDEILIN.GPCAEFFCAME);
			}
		}

		public void FJCKNDEFDKB(bool IDJOLHPECMD)
		{
			JKGCGJEILDL.gameObject.SetActive(IDJOLHPECMD);
		}

		public void CDGBJPIFIIN(Transform NMMILDIJDLE)
		{
			if (JKGCGJEILDL.parent != NMMILDIJDLE)
			{
				JKGCGJEILDL.SetParent(NMMILDIJDLE);
			}
		}

		private void LFOBCGNGCPB(GameObject PJIBLJBPEAO)
		{
			JKEHPFJFLLO?.Invoke(GBFDGLCHEBG, this);
		}

		public void MPJLIKCKPBC(Action<int, JHGCJJAJLGO> CFDNLPJPICF)
		{
			JKEHPFJFLLO = CFDNLPJPICF;
		}

		public void PHOAAGHLDAN(bool IDJOLHPECMD)
		{
			if (HGKDCKCBALA != null)
			{
				HGKDCKCBALA.gameObject.SetActive(IDJOLHPECMD);
			}
		}

		public void GAMHCHLKMLK(bool IDJOLHPECMD)
		{
			if (GAGGIDFCICG != null)
			{
				GAGGIDFCICG.gameObject.SetActive(IDJOLHPECMD);
			}
		}

		public virtual void OCJHPGDFPFE(bool JGOFOKFGDKI)
		{
			if (LNHBGBEAHIP == JGOFOKFGDKI)
			{
				return;
			}
			LNHBGBEAHIP = JGOFOKFGDKI;
			if (CBOFNAABABC != null)
			{
				CBOFNAABABC.gameObject.SetActive(LNHBGBEAHIP);
			}
			if (BEJMBCDOENI != null)
			{
				if (DNLIJLNAOAG != null)
				{
					DNLIJLNAOAG.color = (LNHBGBEAHIP ? BEJMBCDOENI.AfterSelected : BEJMBCDOENI.BeforeSelected);
				}
				if (HGKDCKCBALA != null)
				{
					HGKDCKCBALA.color = (LNHBGBEAHIP ? BEJMBCDOENI.AfterSelected : BEJMBCDOENI.BeforeSelected);
				}
				if (KFMEAFOECCK != null)
				{
					KFMEAFOECCK.color = (LNHBGBEAHIP ? BEJMBCDOENI.ImgAfterSelected : BEJMBCDOENI.ImgBeforeSelected);
				}
			}
		}

		public void CBHNBBGNINH(string INBEPFFJIJG)
		{
			if (HGKDCKCBALA != null)
			{
				HGKDCKCBALA.text = INBEPFFJIJG;
			}
		}

		public virtual void GGMBBFPLMHH()
		{
			PKBKGFGNFBL(null);
			MHCBHMHCEJC("");
			CBHNBBGNINH("");
			HACMGHNIMIE(null);
			GAMHCHLKMLK(IDJOLHPECMD: false);
			OCJHPGDFPFE(JGOFOKFGDKI: false);
			BDNPFLNEABM(IDJOLHPECMD: false);
		}

		public void MHCBHMHCEJC(string LOFOELMBDBM)
		{
			if (DNLIJLNAOAG != null)
			{
				DNLIJLNAOAG.text = LOFOELMBDBM;
			}
		}

		public void HACMGHNIMIE(Sprite IFECOKPIPNB)
		{
			if (KFMEAFOECCK != null)
			{
				KFMEAFOECCK.sprite = IFECOKPIPNB;
			}
		}

		public void BDNPFLNEABM(bool IDJOLHPECMD)
		{
			if (OKKEGANKLLA != null)
			{
				OKKEGANKLLA.gameObject.SetActive(IDJOLHPECMD);
			}
		}

		public virtual void GCOIBHGFMOC()
		{
			if (JKGCGJEILDL != null)
			{
				UnityEngine.Object.Destroy(JKGCGJEILDL.gameObject);
			}
		}

		public void PFCMEJCNCJO(int JFDBEBMJNEE)
		{
			GBFDGLCHEBG = JFDBEBMJNEE;
		}

		public JHGCJJAJLGO(Transform IIHMKDNGOAA)
		{
			JKGCGJEILDL = IIHMKDNGOAA;
			LuaBindingNew component = JKGCGJEILDL.GetComponent<LuaBindingNew>();
			component.DEEGNNPPAOH<RectTransform>("mTrans_Icon", out GAGGIDFCICG);
			component.DEEGNNPPAOH<Image>("mImg_Icon", out KFMEAFOECCK);
			component.DEEGNNPPAOH<Text>("mText_SuitName", out DNLIJLNAOAG);
			component.DEEGNNPPAOH<Text>("mText_SuitNum", out HGKDCKCBALA);
			component.DEEGNNPPAOH<Button>("mBtn_Select", out GKALHOKINIG);
			component.DEEGNNPPAOH<RectTransform>("mTrans_GrpSel", out CBOFNAABABC);
			component.DEEGNNPPAOH<RectTransform>("mTrans_SplitLine", out OKKEGANKLLA, GFNKLLBLKLK: false);
			BEJMBCDOENI = component.GetComponent<TextImgColor>();
			if (GKALHOKINIG != null)
			{
				MHCKECCEIAH.DCCGIKDBLPO(GKALHOKINIG).onClick = LFOBCGNGCPB;
			}
		}
	}

	public class COMLNNHHBFH
	{
		public int DNKINNAGKKE;

		public string MOLMKCBPIAH;

		public Sprite GPCAEFFCAME;

		public COMLNNHHBFH()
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

	public bool MFJCKELOPNA;

	public Action<int, COMLNNHHBFH> BDKNOKGCHKB;

	protected Transform JKGCGJEILDL;

	protected ScrollListChild JGCNIIECKBK;

	protected RectTransform JMOLLGHCGEM;

	private bool FJKMFNNNBGG;

	private Queue<JHGCJJAJLGO> BIDAOKJLHHC = new Queue<JHGCJJAJLGO>();

	private Transform HKNFKNKOAFG;

	protected COMLNNHHBFH[] JGAIJEIFEPJ;

	protected List<JHGCJJAJLGO> NJCPAAGCFIA = new List<JHGCJJAJLGO>();

	protected int FJJIFKAHPJI = -1;

	public EJLEAEDAMNJ(Transform IIHMKDNGOAA)
	{
		JKGCGJEILDL = IIHMKDNGOAA;
		LuaBindingNew component = JKGCGJEILDL.GetComponent<LuaBindingNew>();
		component.DEEGNNPPAOH<ScrollListChild>("mScrollListChild_Content", out JGCNIIECKBK);
		component.DEEGNNPPAOH<RectTransform>("mTrans_Content", out JMOLLGHCGEM);
		HKNFKNKOAFG = JMOLLGHCGEM.Find("PoolRoot");
		if (HKNFKNKOAFG == null)
		{
			GameObject gameObject = new GameObject("PoolRoot");
			HKNFKNKOAFG = gameObject.transform;
			HKNFKNKOAFG.SetParent(IIHMKDNGOAA);
			HKNFKNKOAFG.localPosition = Vector3.zero;
			HKNFKNKOAFG.localRotation = Quaternion.identity;
			HKNFKNKOAFG.localScale = Vector3.one;
			HKNFKNKOAFG.gameObject.SetActive(value: false);
		}
	}

	private void OnSelect(int JFDBEBMJNEE, JHGCJJAJLGO OIAPNLFMIFI)
	{
		FJJIFKAHPJI = JFDBEBMJNEE;
		FMLOJIJGJJI();
		BDKNOKGCHKB?.Invoke(JFDBEBMJNEE, OIAPNLFMIFI.MDOEPDEILIN);
		DLJBHKHHFLG(IDJOLHPECMD: false);
	}

	private JHGCJJAJLGO HECIANNKDEB()
	{
		JHGCJJAJLGO jHGCJJAJLGO = null;
		if (BIDAOKJLHHC.Count > 0)
		{
			jHGCJJAJLGO = BIDAOKJLHHC.Dequeue();
		}
		else
		{
			jHGCJJAJLGO = new JHGCJJAJLGO(JGCNIIECKBK.JBJILGPFMHJ());
			jHGCJJAJLGO.MPJLIKCKPBC(OnSelect);
		}
		jHGCJJAJLGO.CDGBJPIFIIN(JMOLLGHCGEM);
		return jHGCJJAJLGO;
	}

	public void MLOGMAKDOEA(int JFDBEBMJNEE)
	{
		FJJIFKAHPJI = JFDBEBMJNEE;
		FMLOJIJGJJI();
	}

	public void NLIODEOLIOF(List<COMLNNHHBFH> LNGNHBBKAFI)
	{
		JGAIJEIFEPJ = LNGNHBBKAFI?.ToArray();
		if (!MFJCKELOPNA)
		{
			BOCBAJHBAHI();
		}
	}

	public void DLJBHKHHFLG(bool IDJOLHPECMD)
	{
		if (MFJCKELOPNA)
		{
			if (IDJOLHPECMD)
			{
				BOCBAJHBAHI();
			}
			else
			{
				DGLAFNOEFPJ();
			}
		}
		else
		{
			JKGCGJEILDL.gameObject.SetActive(IDJOLHPECMD);
			FMLOJIJGJJI();
		}
	}

	public COMLNNHHBFH PLAJKKHEAJN()
	{
		if (JGAIJEIFEPJ == null)
		{
			return null;
		}
		if (FJJIFKAHPJI < 0 || FJJIFKAHPJI >= JGAIJEIFEPJ.Length)
		{
			return null;
		}
		return JGAIJEIFEPJ[FJJIFKAHPJI];
	}

	private void NALMLFBHNBK(JHGCJJAJLGO OIAPNLFMIFI)
	{
		if (FJKMFNNNBGG)
		{
			OIAPNLFMIFI.GGMBBFPLMHH();
			OIAPNLFMIFI.CDGBJPIFIIN(HKNFKNKOAFG);
			BIDAOKJLHHC.Enqueue(OIAPNLFMIFI);
		}
		else
		{
			OIAPNLFMIFI.GCOIBHGFMOC();
		}
	}

	public void FMLOJIJGJJI()
	{
		for (int i = 0; i < NJCPAAGCFIA.Count; i++)
		{
			NJCPAAGCFIA.get_Item(i).OCJHPGDFPFE(i == FJJIFKAHPJI);
		}
	}

	public void CMDMJLALOIG(int IMBDBDFDNLH)
	{
		if (JGAIJEIFEPJ == null)
		{
			return;
		}
		for (int i = 0; i < JGAIJEIFEPJ.Length; i++)
		{
			if (JGAIJEIFEPJ[i].DNKINNAGKKE == IMBDBDFDNLH)
			{
				MLOGMAKDOEA(i);
			}
		}
	}

	private void DGLAFNOEFPJ()
	{
		if (NJCPAAGCFIA.Count <= 0)
		{
			return;
		}
		foreach (JHGCJJAJLGO nJCPAAGCFIum in NJCPAAGCFIA)
		{
			NALMLFBHNBK(nJCPAAGCFIum);
		}
		NJCPAAGCFIA.Clear();
	}

	public void NLIODEOLIOF(COMLNNHHBFH[] LNGNHBBKAFI)
	{
		JGAIJEIFEPJ = LNGNHBBKAFI;
		if (!MFJCKELOPNA)
		{
			BOCBAJHBAHI();
		}
	}

	public virtual void GCOIBHGFMOC()
	{
		if (NJCPAAGCFIA.Count > 0)
		{
			foreach (JHGCJJAJLGO nJCPAAGCFIum in NJCPAAGCFIA)
			{
				NALMLFBHNBK(nJCPAAGCFIum);
			}
			NJCPAAGCFIA.Clear();
		}
		if (BIDAOKJLHHC.Count > 0)
		{
			int count = BIDAOKJLHHC.Count;
			for (int i = 0; i < count; i++)
			{
				BIDAOKJLHHC.Dequeue().GCOIBHGFMOC();
			}
		}
		JGCNIIECKBK.GCOIBHGFMOC();
	}

	private void BOCBAJHBAHI()
	{
		DGLAFNOEFPJ();
		if (JGAIJEIFEPJ != null)
		{
			for (int i = 0; i < JGAIJEIFEPJ.Length; i++)
			{
				JHGCJJAJLGO jHGCJJAJLGO = HECIANNKDEB();
				jHGCJJAJLGO.PFCMEJCNCJO(i);
				jHGCJJAJLGO.PKBKGFGNFBL(JGAIJEIFEPJ[i]);
				jHGCJJAJLGO.OCJHPGDFPFE(i == FJJIFKAHPJI);
				jHGCJJAJLGO.BDNPFLNEABM(i < JGAIJEIFEPJ.Length - 1);
				NJCPAAGCFIA.Add(jHGCJJAJLGO);
			}
		}
	}
}
