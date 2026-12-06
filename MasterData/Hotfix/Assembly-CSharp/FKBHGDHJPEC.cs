using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using Google.Protobuf.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class FKBHGDHJPEC
{
	public class KFLHMAMKMHF
	{
		[CompilerGenerated]
		private uint OLONKKPICFJ__BackingField;

		private MHHCFGLPHEA NJNNJKJPNBP;

		public uint OKODHMAMGCD
		{
			[CompilerGenerated]
			get
			{
				return OLONKKPICFJ__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				OLONKKPICFJ__BackingField = value;
			}
		}

		public void CECAOCAIAOJ(MMCLLACCFPO OIAPNLFMIFI)
		{
			OKODHMAMGCD = OIAPNLFMIFI.APCNAFAIDNN;
			NJNNJKJPNBP?.GHFBIPNAGJM(NGADOECMJMP: true);
			OIAPNLFMIFI.GHFBIPNAGJM(NGADOECMJMP: false);
			NJNNJKJPNBP = OIAPNLFMIFI;
		}

		public void APKLGJMNMPB(MMCLLACCFPO GFGFJBJDOPL)
		{
			if (GFGFJBJDOPL.JMPMDLNJKKJ())
			{
				CECAOCAIAOJ(GFGFJBJDOPL);
			}
			else
			{
				PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(903718));
			}
		}

		public KFLHMAMKMHF()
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

	public interface MHHCFGLPHEA
	{
		void GHFBIPNAGJM(bool NGADOECMJMP);

		void IKFEKJOELCN(float MDLJCPCEJCM, float JNMGEKPDOCF);

		void HACMGHNIMIE(IAJJCPPMILO MAIPMEGAOOP);

		void BGEOHDGJPOC();

		void BBMFFFNGJKJ(UnityAction FAPMMFAGJFE);
	}

	public class JKEIDMGJLPF : MHHCFGLPHEA
	{
		public Transform OHFHGEIBEFP;

		public Image GBHFPPDNAOC;

		public Button LPBLNIKJHIF;

		public IAJJCPPMILO INNMEIDPAPA;

		public void BGEOHDGJPOC()
		{
			Object.DestroyImmediate(OHFHGEIBEFP.gameObject);
		}

		public void IKFEKJOELCN(float MDLJCPCEJCM, float JNMGEKPDOCF)
		{
			OHFHGEIBEFP.GetComponent<RectTransform>().anchoredPosition = new Vector2(MDLJCPCEJCM, JNMGEKPDOCF);
		}

		public void GHFBIPNAGJM(bool NGADOECMJMP)
		{
			LPBLNIKJHIF.interactable = NGADOECMJMP;
		}

		public void HACMGHNIMIE(IAJJCPPMILO MAIPMEGAOOP)
		{
			MGDKDFAOOAG dataById = LKPKEOCIFAI.PNJLKOGILBG.GetDataById((long)MAIPMEGAOOP);
			GBHFPPDNAOC.sprite = APCFNMEIDEM.IIIPKEMOKOD(dataById.HJANMMINPGN);
		}

		public JKEIDMGJLPF(Transform IIOABMACGMK, IAJJCPPMILO OLHENONLIMO)
		{
			OHFHGEIBEFP = IIOABMACGMK;
			GBHFPPDNAOC = OHFHGEIBEFP.Find("Img_MapPoint").GetComponent<Image>();
			LPBLNIKJHIF = MHCKECCEIAH.JMMBMPEOOIA(OHFHGEIBEFP);
			INNMEIDPAPA = OLHENONLIMO;
		}

		public void BBMFFFNGJKJ(UnityAction FAPMMFAGJFE)
		{
			LPBLNIKJHIF.enabled = true;
			LPBLNIKJHIF.onClick.AddListener(FAPMMFAGJFE);
		}
	}

	public class DCFFJIMBIGA : MMCLLACCFPO
	{
		public DCFFJIMBIGA(Transform IIOABMACGMK, IAJJCPPMILO OLHENONLIMO)
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0004: Stack underflow*/ > /*Error near IL_0004: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0004: Unknown opcode: 0x78*/;
		}

		protected override bool MDFFEMJJCOA(uint JIIPEPEMJPO, uint CKINCKFCNIB)
		{
			return Singleton<MHKKEJFMAOI>.Instance.LBNJLGONDME(JIIPEPEMJPO, CKINCKFCNIB);
		}
	}

	public class PNLFDFOPCML : MMCLLACCFPO
	{
		public PNLFDFOPCML(Transform IIOABMACGMK, IAJJCPPMILO OLHENONLIMO)
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0004: Stack underflow*/ > /*Error near IL_0004: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0004: Unknown opcode: 0x78*/;
		}

		protected override bool MDFFEMJJCOA(uint JIIPEPEMJPO, uint OPKGGMEDAML)
		{
			return true;
		}
	}

	public abstract class MMCLLACCFPO : JKEIDMGJLPF
	{
		[CompilerGenerated]
		private uint OLEELLDODDB__BackingField;

		private bool PJNEOMIAOBP;

		public uint APCNAFAIDNN
		{
			[CompilerGenerated]
			get
			{
				return OLEELLDODDB__BackingField;
			}
			[CompilerGenerated]
			set
			{
				OLEELLDODDB__BackingField = value;
			}
		}

		public bool JMPMDLNJKKJ()
		{
			return PJNEOMIAOBP;
		}

		protected abstract bool MDFFEMJJCOA(uint JIIPEPEMJPO, uint OPKGGMEDAML);

		public void LPGHBBNLIFA(uint JIIPEPEMJPO, uint CKINCKFCNIB)
		{
			PJNEOMIAOBP = MDFFEMJJCOA(JIIPEPEMJPO, CKINCKFCNIB);
			UIGray.HANLDOKMLNO(GBHFPPDNAOC.transform, !PJNEOMIAOBP);
			APCNAFAIDNN = CKINCKFCNIB;
		}

		public MMCLLACCFPO(Transform IIOABMACGMK, IAJJCPPMILO OLHENONLIMO)
			: base(IIOABMACGMK, OLHENONLIMO)
		{
		}
	}

	public interface LCDIJMEGAGK
	{
		MHHCFGLPHEA KLLOIMLCNBF(IAJJCPPMILO OLHENONLIMO);
	}

	public class MKHGDFOFPJJ : LCDIJMEGAGK
	{
		private readonly Transform FPEAKHJBLJP;

		private readonly GameObject CDJLLDPJIFH;

		public MHHCFGLPHEA KLLOIMLCNBF(IAJJCPPMILO OLHENONLIMO)
		{
			GameObject gameObject = Object.Instantiate(CDJLLDPJIFH, FPEAKHJBLJP);
			gameObject.SetActive(value: true);
			MHHCFGLPHEA mHHCFGLPHEA = null;
			return OLHENONLIMO switch
			{
				IAJJCPPMILO.BornPoint => (MHHCFGLPHEA)new PNLFDFOPCML(gameObject.transform, OLHENONLIMO), 
				IAJJCPPMILO.Teleport => new DCFFJIMBIGA(gameObject.transform, OLHENONLIMO), 
				_ => new JKEIDMGJLPF(gameObject.transform, OLHENONLIMO), 
			};
		}

		public MKHGDFOFPJJ(Transform DFBEODDCOAG, GameObject HDDKDIKDCDM)
		{
			FPEAKHJBLJP = DFBEODDCOAG;
			CDJLLDPJIFH = HDDKDIKDCDM;
		}
	}

	[CompilerGenerated]
	private sealed class HNKHDGJFDDF
	{
		public FKBHGDHJPEC _003C_003E4__this;

		public MMCLLACCFPO baseTeleportMapIconItem;

		internal void GKCKKEPGKCC()
		{
			_003C_003E4__this.KKJPIHMCDLF.APKLGJMNMPB(baseTeleportMapIconItem);
		}

		public HNKHDGJFDDF()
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

	private readonly List<MHHCFGLPHEA> LKIAJCCHJFL = new List<MHHCFGLPHEA>();

	private LCDIJMEGAGK DDIEOHIOEMD;

	private KFLHMAMKMHF KKJPIHMCDLF;

	private uint EHKLPABCFFI;

	private RepeatedField<string> KCCGFEDLGBL;

	private GameObject CDJLLDPJIFH;

	private Transform FPEAKHJBLJP;

	private Image NIGKCEOMOKA;

	public uint OKODHMAMGCD => KKJPIHMCDLF.OKODHMAMGCD;

	public FKBHGDHJPEC(Transform IIHMKDNGOAA, long PHOAAJHHDCI, uint JIIPEPEMJPO, RepeatedField<string> KJPIMPBNGOE)
	{
		EHKLPABCFFI = JIIPEPEMJPO;
		KCCGFEDLGBL = KJPIMPBNGOE;
		KKJPIHMCDLF = new KFLHMAMKMHF();
		KDBCKAELDPO(IIHMKDNGOAA);
		NOLIAMGJDJL(PHOAAJHHDCI);
		OGFKHPKIOBN();
	}

	private void OGFKHPKIOBN()
	{
		Vector2 referenceResolution = Singleton<KOOODOBOGBA>.Instance.PKOABFKOMGC.GetComponent<CanvasScaler>().referenceResolution;
		float cCCPHIJPBEE = referenceResolution.x / 1280f;
		float fGGABKJECIM = referenceResolution.y / 720f;
		for (int i = 0; i < KCCGFEDLGBL.Count; i++)
		{
			string[] array = KCCGFEDLGBL[i].Split(':');
			float pLMGEHDBGHL = float.Parse(array[0]);
			float dICDPMKDPDN = float.Parse(array[1]);
			IAJJCPPMILO iAJJCPPMILO = (IAJJCPPMILO)int.Parse(array[2]);
			MHHCFGLPHEA mHHCFGLPHEA = DDIEOHIOEMD.KLLOIMLCNBF(iAJJCPPMILO);
			LKIAJCCHJFL.Add(mHHCFGLPHEA);
			BJIPEBJEINP(mHHCFGLPHEA, pLMGEHDBGHL, dICDPMKDPDN, cCCPHIJPBEE, fGGABKJECIM);
			mHHCFGLPHEA.HACMGHNIMIE(iAJJCPPMILO);
			EOEMBCNMDCB(mHHCFGLPHEA, array, EHKLPABCFFI);
		}
	}

	public void GCOIBHGFMOC()
	{
		foreach (MHHCFGLPHEA item in LKIAJCCHJFL)
		{
			item.BGEOHDGJPOC();
		}
		LKIAJCCHJFL.Clear();
	}

	private void NOLIAMGJDJL(long PHOAAJHHDCI)
	{
		IMDCFPIGEAC dataById = LKPKEOCIFAI.MIABDCEIIIF.GetDataById(PHOAAJHHDCI);
		NIGKCEOMOKA.sprite = APCFNMEIDEM.AHPLGKIEBKA("DarkzoneMapPic", dataById.GMMOMGEMNBG);
	}

	private void BJIPEBJEINP(MHHCFGLPHEA OIAPNLFMIFI, float PLMGEHDBGHL, float DICDPMKDPDN, float CCCPHIJPBEE, float FGGABKJECIM)
	{
		float mDLJCPCEJCM = CCCPHIJPBEE * PLMGEHDBGHL / 2f;
		float jNMGEKPDOCF = FGGABKJECIM * DICDPMKDPDN / 2f;
		OIAPNLFMIFI.IKFEKJOELCN(mDLJCPCEJCM, jNMGEKPDOCF);
	}

	private void KDBCKAELDPO(Transform IIHMKDNGOAA)
	{
		LuaBindingNew component = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		component.DEEGNNPPAOH<Transform>("mImg_MapDot", out var LFMBGFBHEBI);
		component.DEEGNNPPAOH<Transform>("mTrans_Dot", out FPEAKHJBLJP);
		component.DEEGNNPPAOH<Image>("mImg_MapBg", out NIGKCEOMOKA);
		CDJLLDPJIFH = LFMBGFBHEBI.gameObject;
		DDIEOHIOEMD = new MKHGDFOFPJJ(FPEAKHJBLJP, CDJLLDPJIFH);
	}

	private void EOEMBCNMDCB(MHHCFGLPHEA OIAPNLFMIFI, string[] DMLAAAJAFLL, uint JIIPEPEMJPO)
	{
		HNKHDGJFDDF CS_0024_003C_003E8__locals6 = new HNKHDGJFDDF();
		CS_0024_003C_003E8__locals6._003C_003E4__this = this;
		uint oPKGGMEDAML = 0u;
		if (OIAPNLFMIFI is PNLFDFOPCML pNLFDFOPCML)
		{
			pNLFDFOPCML.LPGHBBNLIFA(JIIPEPEMJPO, 0u);
		}
		else if (OIAPNLFMIFI is DCFFJIMBIGA dCFFJIMBIGA)
		{
			string text = DMLAAAJAFLL[3];
			if (!MFOJJCADFLK.FNGCCMMKDEK(text))
			{
				uint num = uint.Parse(text);
				dCFFJIMBIGA.LPGHBBNLIFA(EHKLPABCFFI, num);
				oPKGGMEDAML = num;
			}
		}
		if ((CS_0024_003C_003E8__locals6.baseTeleportMapIconItem = OIAPNLFMIFI as MMCLLACCFPO) != null)
		{
			if (Singleton<MHKKEJFMAOI>.Instance.NAMMGMGIDAC(JIIPEPEMJPO, oPKGGMEDAML))
			{
				KKJPIHMCDLF.CECAOCAIAOJ(CS_0024_003C_003E8__locals6.baseTeleportMapIconItem);
			}
			CS_0024_003C_003E8__locals6.baseTeleportMapIconItem.BBMFFFNGJKJ(() =>
			{
				CS_0024_003C_003E8__locals6._003C_003E4__this.KKJPIHMCDLF.APKLGJMNMPB(CS_0024_003C_003E8__locals6.baseTeleportMapIconItem);
			});
		}
	}
}
