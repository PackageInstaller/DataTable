using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using GF2.UI;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class EMCEKBNHDFA : LJHCHBPDCDA
{
	[CompilerGenerated]
	private sealed class IIIJMFJFOAH
	{
		public MKHFHBDDPGC data;

		public EMCEKBNHDFA _003C_003E4__this;

		public int index;

		internal void CGCECHBFEII(int error)
		{
			if (error == -1000001)
			{
				Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.OnCleanliness_RemoveCLEventData, null, null);
				GKCBAPJODHF dataById = LKPKEOCIFAI.DKNCNJIBOGH.GetDataById(data.MCLEDFNPEPE.get_Item(0));
				Singleton<BKEHAFOPMIA>.Instance.KGNAIHHKFDI(EECCAIEJDDD.Cleanliness, data.EGMMPPMFOHG, data.MCLEDFNPEPE.get_Item(0), dataById.FDDMBOMMIPI);
				Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.OnCleanliness_CloseMainUI, null, null);
				Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.OnCleanliness_EventStart, null, null);
			}
		}

		public IIIJMFJFOAH()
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

		internal void AIJANBICBLM(int error)
		{
			if (error == -1000001)
			{
				data.ANBLLJCOING = false;
				_003C_003E4__this.IGBLNABFKPG.GDHKJHHKLAN(index);
			}
		}
	}

	private AMJPACCBAGP GNILJCLHFOP;

	private List<Transform> GMJKOPMOOMJ = new List<Transform>();

	private List<uint> JEPPBLAPJGC = new List<uint>();

	private List<LPMBBFCGKLI> PKDPKENBAHE = new List<LPMBBFCGKLI>();

	private List<LNHECHIEIEM> HHLCEBKHLNK = new List<LNHECHIEIEM>();

	private List<MKHFHBDDPGC> FOKABPECLGP;

	private uint NGCPGDBBLPG;

	private List<int> JKKMPFMHNKE = new List<int> { 0, 2, 4, 6 };

	private List<int> KPHHNCIDPMH = new List<int> { 1, 3, 5 };

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Button CLGCPGOHAND;

	private RectTransform OBEDBLNBJHK;

	private RectTransform ANMNLFBICLE;

	private RectTransform MFDDEBEBBDE;

	private RectTransform KBKAJAOALDE;

	private ScrollListChild FAALMOIFKAC;

	private Button HHLCCPMCHCB;

	private GFButton KFGNJDOPHKP;

	private ScrollListChild ECPCOGMFEPE;

	private Text AEAEMNGPIFA;

	private RectTransform ABDALNLHEPI;

	private SuperGridScrollerController IGBLNABFKPG;

	private RectTransform BJAOKMIPNJA;

	private GFButton FKJANOHPLPC;

	private GFButton OAEKBCBLOJL;

	private GFButton FNIBMFBIMGE;

	private GFButton ILKFELIMPIM;

	private Button AMEIGPOMFDE;

	private Animator CFMHMHCHEBE;

	private void NFDDLKFMOCG(GameObject PJIBLJBPEAO)
	{
		GNILJCLHFOP.FOEAPGNGJAG();
		AMEIGPOMFDE.KJKHOEOBEPE(JLDANEKNAAH: false);
	}

	private void IEIJMLEOECL(GameObject PJIBLJBPEAO)
	{
		MessageBox.GDIJNFPJOMH(HOMJKCMHFCE.OEFJKLGKDEC(805056), HOMJKCMHFCE.OEFJKLGKDEC(805057));
	}

	public bool LHPABCIBBJJ()
	{
		return true;
	}

	private void PDHFIKIMJCG(GameObject PJIBLJBPEAO)
	{
		if (CPCHHGOFGPK.NADKMOPHAHO())
		{
			return;
		}
		CPCHHGOFGPK.HLOBHDPCLOL();
		Singleton<BKEHAFOPMIA>.Instance.OHGJHBFFJOD((int error) =>
		{
			if (error == -1000001)
			{
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UILobbyCleanlinessReportDialog);
			}
		});
	}

	private void MODICEEOPPK()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(BEPKGMHGKDF.OnCleanliness_RefreshCleanlinessUI, ECBHDHPLEGC);
	}

	private void CFHIPHDPNFF(int JFDBEBMJNEE, MKHFHBDDPGC DMLAAAJAFLL)
	{
		IIIJMFJFOAH CS_0024_003C_003E8__locals14 = new IIIJMFJFOAH();
		CS_0024_003C_003E8__locals14.data = DMLAAAJAFLL;
		CS_0024_003C_003E8__locals14._003C_003E4__this = this;
		CS_0024_003C_003E8__locals14.index = JFDBEBMJNEE;
		switch (Singleton<BKEHAFOPMIA>.Instance.NJANNGFLOCI(CS_0024_003C_003E8__locals14.data))
		{
		case LJJEAEFGPCO.CanReceive:
			Singleton<BKEHAFOPMIA>.Instance.ANOFDNHMIDE(CS_0024_003C_003E8__locals14.data.EGMMPPMFOHG, (int error) =>
			{
				if (error == -1000001)
				{
					PBAGCMJFFDJ hEOHPEAKKPJ = new PBAGCMJFFDJ(() =>
					{
						Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.OnCleanliness_RefreshMainUI, null, null);
					});
					Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL(hEOHPEAKKPJ);
				}
			});
			break;
		case LJJEAEFGPCO.None:
			Singleton<BKEHAFOPMIA>.Instance.DICGJPDJEME(CS_0024_003C_003E8__locals14.data.EGMMPPMFOHG, (int error) =>
			{
				if (error == -1000001)
				{
					Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.OnCleanliness_RemoveCLEventData, null, null);
					GKCBAPJODHF dataById = LKPKEOCIFAI.DKNCNJIBOGH.GetDataById(CS_0024_003C_003E8__locals14.data.MCLEDFNPEPE.get_Item(0));
					Singleton<BKEHAFOPMIA>.Instance.KGNAIHHKFDI(EECCAIEJDDD.Cleanliness, CS_0024_003C_003E8__locals14.data.EGMMPPMFOHG, CS_0024_003C_003E8__locals14.data.MCLEDFNPEPE.get_Item(0), dataById.FDDMBOMMIPI);
					Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.OnCleanliness_CloseMainUI, null, null);
					Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.OnCleanliness_EventStart, null, null);
				}
			});
			break;
		}
		if (!CS_0024_003C_003E8__locals14.data.ANBLLJCOING)
		{
			return;
		}
		Singleton<INJOENDPKPA>.Instance.HGAJAFKIFIM(BCJFMOOFIGA.LobbyDurabilityEvent, new List<uint> { CS_0024_003C_003E8__locals14.data.EGMMPPMFOHG }, (int error) =>
		{
			if (error == -1000001)
			{
				CS_0024_003C_003E8__locals14.data.ANBLLJCOING = false;
				CS_0024_003C_003E8__locals14._003C_003E4__this.IGBLNABFKPG.GDHKJHHKLAN(CS_0024_003C_003E8__locals14.index);
			}
		});
	}

	[CompilerGenerated]
	private void FJAOOGBCKNL(int CLPIBAHMDDP)
	{
		if (CLPIBAHMDDP == -1000001)
		{
			for (int i = 0; i < FOKABPECLGP.Count; i++)
			{
				FOKABPECLGP.get_Item(i).ANBLLJCOING = false;
			}
		}
	}

	private void NCIMPDJPAEE(GameObject PJIBLJBPEAO)
	{
		_ = 5;
		/*Error near IL_0001: Unknown opcode: 0xED*/;
	}

	private void OGBEOLDLIHI(GameObject PJIBLJBPEAO)
	{
		GNILJCLHFOP.CIEBPENFJHC();
		GNILJCLHFOP.AGHHMENBCAK(IDJOLHPECMD: true);
		AMEIGPOMFDE.KJKHOEOBEPE(JLDANEKNAAH: true);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private void ECBHDHPLEGC(DNJBEJGCEKM DKMPBDOFJNA)
	{
		IPPHGLHMOEI();
	}

	private void GKLOCCJHCMN(LoopGridViewItem BPNAMLNEDMJ)
	{
		BPNAMLNEDMJ.DMLAAAJAFLL = new EFMOCJGBDLJ(BPNAMLNEDMJ.HEBBAPGFALO);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		CLGCPGOHAND = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Detail");
		OBEDBLNBJHK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_First");
		ANMNLFBICLE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Second");
		MFDDEBEBBDE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Third");
		KBKAJAOALDE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Fourth");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		HHLCCPMCHCB = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Receive");
		KFGNJDOPHKP = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mTrans_Go");
		ECPCOGMFEPE = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content1");
		AEAEMNGPIFA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Time");
		ABDALNLHEPI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Empty");
		IGBLNABFKPG = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mSuperGridScrollerController_List");
		BJAOKMIPNJA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_PopupLevel");
		FKJANOHPLPC = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Emotion");
		OAEKBCBLOJL = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Emotion1");
		FNIBMFBIMGE = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Emotion2");
		ILKFELIMPIM = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Emotion3");
		AMEIGPOMFDE = EBPOFLJGDIC.GMBACJEEACH<Button>("mTrans_ClosePopup");
		CFMHMHCHEBE = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Emotion");
	}

	public EMCEKBNHDFA(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		MHCKECCEIAH.DCCGIKDBLPO(CLGCPGOHAND).onClick = IEIJMLEOECL;
		MHCKECCEIAH.DCCGIKDBLPO(AMEIGPOMFDE).onClick = NFDDLKFMOCG;
		MHCKECCEIAH.DCCGIKDBLPO(FKJANOHPLPC).onClick = OGBEOLDLIHI;
		MHCKECCEIAH.DCCGIKDBLPO(OAEKBCBLOJL).onClick = OGBEOLDLIHI;
		MHCKECCEIAH.DCCGIKDBLPO(FNIBMFBIMGE).onClick = OGBEOLDLIHI;
		MHCKECCEIAH.DCCGIKDBLPO(ILKFELIMPIM).onClick = OGBEOLDLIHI;
		MHCKECCEIAH.DCCGIKDBLPO(HHLCCPMCHCB).onClick = PDHFIKIMJCG;
		MHCKECCEIAH.DCCGIKDBLPO(KFGNJDOPHKP).onClick = NCIMPDJPAEE;
		IGBLNABFKPG.FNDPOPNPFMI = GKLOCCJHCMN;
		IGBLNABFKPG.PLPAJEHLGFB = LONFKADMIAH;
		JEPPBLAPJGC = Singleton<BKEHAFOPMIA>.Instance.BGONHFEBAKF();
		GMJKOPMOOMJ.Add(OBEDBLNBJHK);
		GMJKOPMOOMJ.Add(ANMNLFBICLE);
		GMJKOPMOOMJ.Add(MFDDEBEBBDE);
		GMJKOPMOOMJ.Add(KBKAJAOALDE);
		GNILJCLHFOP = new AMJPACCBAGP(BJAOKMIPNJA);
		GNILJCLHFOP.AGHHMENBCAK(IDJOLHPECMD: false);
		Singleton<MessageSystemEx>.Instance.AddListener(BEPKGMHGKDF.OnCleanliness_RefreshCleanlinessUI, ECBHDHPLEGC);
	}

	public void IPPHGLHMOEI()
	{
		int num = JEPPBLAPJGC.IndexOf(Singleton<BKEHAFOPMIA>.Instance.EBKFIDGMLLM);
		if (num < 0)
		{
			num = 0;
		}
		if (NGCPGDBBLPG == 0)
		{
			CFMHMHCHEBE.SetInteger("Emotion", JKKMPFMHNKE.get_Item(num));
		}
		else if (Singleton<BKEHAFOPMIA>.Instance.EBKFIDGMLLM > NGCPGDBBLPG)
		{
			CFMHMHCHEBE.SetInteger("Emotion", (int)(Singleton<BKEHAFOPMIA>.Instance.EBKFIDGMLLM * 2 - 3));
		}
		else
		{
			CFMHMHCHEBE.SetInteger("Emotion", JKKMPFMHNKE.get_Item(num));
		}
		NGCPGDBBLPG = Singleton<BKEHAFOPMIA>.Instance.EBKFIDGMLLM;
		for (int i = 0; i < 3; i++)
		{
			if (PKDPKENBAHE.Count <= i)
			{
				PKDPKENBAHE.Add(new LPMBBFCGKLI(FAALMOIFKAC.GHHMGPGKEBD()));
			}
			PKDPKENBAHE.get_Item(i).PKBKGFGNFBL(i);
		}
		for (int j = 0; j < Singleton<FHBNACNALEO>.Instance.IHGCCNLODPF.Count; j++)
		{
			if (j < FHBNACNALEO.HMLAALELLIB)
			{
				if (j >= HHLCEBKHLNK.Count)
				{
					HHLCEBKHLNK.Add(new LNHECHIEIEM(ECPCOGMFEPE.GHHMGPGKEBD()));
				}
				if (Singleton<FHBNACNALEO>.Instance.IHGCCNLODPF.get_Item(j) == null)
				{
					HHLCEBKHLNK.get_Item(j).NBOILJEKBNC(null);
				}
				else
				{
					HHLCEBKHLNK.get_Item(j).KBAKEFCFKAF(IDJOLHPECMD: true);
					HHLCEBKHLNK.get_Item(j).PPKPAOCJDDE(ENJJOABNCPO: true);
					HHLCEBKHLNK.get_Item(j).NOCOECGLCHM(IDJOLHPECMD: true);
					HHLCEBKHLNK.get_Item(j).MJIJOLHFLIB(Singleton<FHBNACNALEO>.Instance.IHGCCNLODPF.get_Item(j).EOICOPLMKAL, null);
				}
				HHLCEBKHLNK.get_Item(j).OLMPNMAHAEE(ENJJOABNCPO: false);
			}
		}
		string text = NJLJGIPKOMP.DPNHHMCGAOC(Singleton<BKEHAFOPMIA>.Instance.IAOOMKHPKAL);
		AEAEMNGPIFA.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(805030), text);
		AEAEMNGPIFA.KJKHOEOBEPE(text.Length > 0);
		FOKABPECLGP = Singleton<BKEHAFOPMIA>.Instance.DCFDFGIIGIN;
		if (FOKABPECLGP.Count > 0)
		{
			IGBLNABFKPG.NDHGHLJMJKB = FOKABPECLGP.Count;
			IGBLNABFKPG.OOBMAFNFHCM();
			List<uint> list = new List<uint>();
			for (int k = 0; k < FOKABPECLGP.Count; k++)
			{
				if (FOKABPECLGP.get_Item(k).ANBLLJCOING)
				{
					list.Add(FOKABPECLGP.get_Item(k).EGMMPPMFOHG);
				}
			}
			if (list.Count > 0)
			{
				Singleton<INJOENDPKPA>.Instance.HGAJAFKIFIM(BCJFMOOFIGA.LobbyDurabilityEvent, list, (int CLPIBAHMDDP) =>
				{
					if (CLPIBAHMDDP == -1000001)
					{
						for (int l = 0; l < FOKABPECLGP.Count; l++)
						{
							FOKABPECLGP.get_Item(l).ANBLLJCOING = false;
						}
					}
				});
			}
		}
		IGBLNABFKPG.transform.KJKHOEOBEPE(FOKABPECLGP.Count > 0);
		ABDALNLHEPI.KJKHOEOBEPE(FOKABPECLGP.Count <= 0);
	}

	private void LONFKADMIAH(int JFDBEBMJNEE, LoopGridViewItem BPNAMLNEDMJ)
	{
		(BPNAMLNEDMJ.DMLAAAJAFLL as EFMOCJGBDLJ).PKBKGFGNFBL(JFDBEBMJNEE, FOKABPECLGP.get_Item(JFDBEBMJNEE), CFHIPHDPNFF);
	}

	public void MHEEICBDOEE()
	{
		MODICEEOPPK();
	}
}
