using System;
using System.Collections.Generic;
using CommonFrameWork;
using GF2.Message;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class MJHHFFNOCOA
{
	private FDCHPMPNOCK HBODPNLBBFI;

	private List<uint> HPOCHILKAND = new List<uint>();

	private Dictionary<uint, uint[]> OIEJIIIOHEO = new Dictionary<uint, uint[]>();

	private List<uint> JOJFFJKCIIA = new List<uint>();

	private GameObject HKHNLOMKDMN;

	private Transform NLHHIIAEBDJ;

	private Image OBHCELMDBLN;

	private Transform CJJJGOOKPJE;

	private ScrollListChild FLBKPHGLIJN;

	private GFButton NIALENCKBPJ;

	private Animator GIPKBFKCNHN;

	private Animation OAKKMJLCGOH;

	private List<uint> DLCJEOEHIME = new List<uint>();

	private List<KOCKFBMCMIJ> DNOMAGANFOF = new List<KOCKFBMCMIJ>();

	private List<KOCKFBMCMIJ> EDHPGNFKCIJ = new List<KOCKFBMCMIJ>();

	public void OHFINPJHGHO()
	{
		GIPKBFKCNHN.Rebind();
	}

	public void PLDEKPHBOJM()
	{
		OLODFDAJOEN();
		Singleton<MessageSystemEx>.Instance.SendMessage(101187u, null);
	}

	public void FIOFHCLCOBG()
	{
		AKPAGPLMFJM();
	}

	public void LACIKEFPEMN(HOOKCBGHHLC PAICNDDONKG)
	{
		bool flag = StageSide.Player2 == Singleton<OGNDAJIEOHA>.Instance.GBMIEDHBDOM;
		int num = ((PAICNDDONKG != null) ? JGEMBOCMGPN(PAICNDDONKG.BJHIGAPDGBP) : (-1));
		foreach (KOCKFBMCMIJ item in DNOMAGANFOF)
		{
			if (num >= 0)
			{
				bool flag2 = item.LEBLNKIAIOG == num;
				if (flag2)
				{
					item.OJMJFDIHBOD(AJNJHLJLDPI: false);
					item.HGEAEKIEAMJ(flag2 & flag);
					DLCJEOEHIME.Add(PAICNDDONKG.BJHIGAPDGBP);
				}
			}
		}
		foreach (KOCKFBMCMIJ item2 in EDHPGNFKCIJ)
		{
			if (num >= 0)
			{
				bool flag3 = item2.LEBLNKIAIOG == num;
				if (flag3)
				{
					item2.OJMJFDIHBOD(AJNJHLJLDPI: false);
					item2.HGEAEKIEAMJ(flag3 & flag);
				}
			}
		}
	}

	private int JGEMBOCMGPN(uint CMIJCFHPPEM)
	{
		foreach (KeyValuePair<uint, uint[]> item in OIEJIIIOHEO)
		{
			if (item.Value != null && item.Value.IFJABGMAMOB(CMIJCFHPPEM))
			{
				return (int)item.Key;
			}
		}
		return -1;
	}

	public void EKLCHAELLFL(DNJBEJGCEKM IHIJNGMLPPK)
	{
		HOOKCBGHHLC hOOKCBGHHLC = IHIJNGMLPPK.NGKDJOAJPGD as HOOKCBGHHLC;
		foreach (KOCKFBMCMIJ item in DNOMAGANFOF)
		{
			int num = ((hOOKCBGHHLC != null) ? JGEMBOCMGPN(hOOKCBGHHLC.BJHIGAPDGBP) : (-1));
			if (num >= 0)
			{
				item.OJMJFDIHBOD(item.LEBLNKIAIOG == num);
			}
		}
	}

	public void FPNPPHIPMGF(bool IMBDBDFDNLH)
	{
		NLHHIIAEBDJ.gameObject.SetActive(IMBDBDFDNLH);
		if (IMBDBDFDNLH)
		{
			GIPKBFKCNHN.ResetTrigger("FadeOut");
			GIPKBFKCNHN.ResetTrigger("FadeIn");
		}
		else
		{
			GIPKBFKCNHN.ResetTrigger("FadeOut");
			GIPKBFKCNHN.ResetTrigger("FadeIn");
			GIPKBFKCNHN.SetTrigger("FadeOut");
		}
	}

	private KOCKFBMCMIJ BOAAHLMEKDO(int JFDBEBMJNEE)
	{
		KOCKFBMCMIJ kOCKFBMCMIJ = null;
		if (DNOMAGANFOF.Count > JFDBEBMJNEE)
		{
			kOCKFBMCMIJ = DNOMAGANFOF.get_Item(JFDBEBMJNEE);
		}
		else
		{
			kOCKFBMCMIJ = new KOCKFBMCMIJ(CJJJGOOKPJE, FLBKPHGLIJN.childItem);
			DNOMAGANFOF.Add(kOCKFBMCMIJ);
		}
		return kOCKFBMCMIJ;
	}

	protected void DOGFLFEJJOL()
	{
		Singleton<MessageSystemEx>.Instance.SendMessage(101182u, HBODPNLBBFI.IHCHOJFOAAJ, HPOCHILKAND);
	}

	public void ECKGHIPLOKK()
	{
		OBHCELMDBLN.sprite = APCFNMEIDEM.HNDNEMKGFFC(HBODPNLBBFI.IHBDJHHONPI);
	}

	public MJHHFFNOCOA(Transform PNGFJOHJAFP, Transform NMMILDIJDLE)
	{
		HKHNLOMKDMN = UnityEngine.Object.Instantiate(PNGFJOHJAFP.gameObject, NMMILDIJDLE, worldPositionStays: false);
		LuaBindingNew component = HKHNLOMKDMN.GetComponent<LuaBindingNew>();
		NLHHIIAEBDJ = component.GMBACJEEACH<Transform>("mTransRoot");
		OBHCELMDBLN = component.GMBACJEEACH<Image>("mImgAvatar");
		CJJJGOOKPJE = component.GMBACJEEACH<Transform>("mTransSkillCon");
		FLBKPHGLIJN = component.GMBACJEEACH<ScrollListChild>("mScrollListChildSkillCon");
		NIALENCKBPJ = component.GMBACJEEACH<GFButton>("mBtnRoot");
		GIPKBFKCNHN = component.GMBACJEEACH<Animator>("mAnimatorRoot");
		OAKKMJLCGOH = component.GMBACJEEACH<Animation>("mAnimationArrow");
		component.GMBACJEEACH<Transform>("mPSBind1").KJKHOEOBEPE(JLDANEKNAAH: true);
		NIALENCKBPJ.onClick.AddListener(DOGFLFEJJOL);
	}

	public void MLCBIPNBJLE(int ELODLOBGDGE)
	{
		HBODPNLBBFI = LKPKEOCIFAI.FENDFBJMMPJ.GetDataById(ELODLOBGDGE);
		string[] array = HBODPNLBBFI.KJACIECDDKC.Split(FOLNGIKNDAM.DLOCGCPIOLD);
		JOJFFJKCIIA.Clear();
		string[] array2 = array;
		for (int i = 0; i < array2.Length; i++)
		{
			if (uint.TryParse(array2[i], out var result))
			{
				JOJFFJKCIIA.Add(result);
			}
		}
		ECKGHIPLOKK();
		PLDEKPHBOJM();
		FPNPPHIPMGF(IMBDBDFDNLH: true);
		AKPAGPLMFJM();
	}

	public void ABDJHMBFMBN(bool IMBDBDFDNLH)
	{
		NIALENCKBPJ.interactable = IMBDBDFDNLH;
	}

	public void OLODFDAJOEN()
	{
		OAKKMJLCGOH.enabled = Singleton<OGNDAJIEOHA>.Instance.GBMIEDHBDOM == StageSide.Player2;
	}

	public void AKPAGPLMFJM()
	{
		if (HBODPNLBBFI == null)
		{
			return;
		}
		int fHHHHHIMABG = Singleton<OGNDAJIEOHA>.Instance.PLIAKPIMEOB.NLCEOGLCJCH;
		foreach (KOCKFBMCMIJ item in DNOMAGANFOF)
		{
			item.GHFBIPNAGJM(LIGNLLAANKI: true);
			item.NKKEJDKGIKJ(LIGNLLAANKI: false);
		}
		foreach (KOCKFBMCMIJ item2 in EDHPGNFKCIJ)
		{
			item2.GHFBIPNAGJM(LIGNLLAANKI: true);
			item2.NKKEJDKGIKJ(LIGNLLAANKI: false);
		}
		foreach (KOCKFBMCMIJ item3 in DNOMAGANFOF)
		{
			item3.FPNPPHIPMGF(JLDANEKNAAH: false, GJNONNLBMBE: true);
		}
		foreach (KOCKFBMCMIJ item4 in EDHPGNFKCIJ)
		{
			item4.FPNPPHIPMGF(JLDANEKNAAH: false, GJNONNLBMBE: true);
		}
		uint num = 0u;
		int num2 = 0;
		HPOCHILKAND.Clear();
		OIEJIIIOHEO.Clear();
		List<GEDOJPFMCMG> list = global::CBJBMMNFNCJ<List<GEDOJPFMCMG>>.BPNNBLKPKGL();
		Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI?.MKHHAIJJNNG(Singleton<OGNDAJIEOHA>.Instance.PLPMIMIMGCB, list, BLPBOJNOLBM: true);
		foreach (uint jOJFFJKCIIum in JOJFFJKCIIA)
		{
			FDCHPMPNOCK dataById = LKPKEOCIFAI.FENDFBJMMPJ.GetDataById(jOJFFJKCIIum);
			if (dataById == null)
			{
				continue;
			}
			MMAGDKMKLKC dataById2 = LKPKEOCIFAI.HBOIENIDKDF.GetDataById(dataById.CEHDLIFIBBH);
			if (dataById2 == null)
			{
				continue;
			}
			foreach (GEDOJPFMCMG item5 in list)
			{
				if (item5.LADOMFNPHAO || !(item5 is HPHKNEEAIHA hPHKNEEAIHA) || !(hPHKNEEAIHA.HHKDFLPHHAJ.MDOEPDEILIN is KIGIFPPMDJM kIGIFPPMDJM) || !kIGIFPPMDJM.PNBHJNPDBFH.Contains((int)jOJFFJKCIIum))
				{
					continue;
				}
				int key = Math.Max(0, Singleton<OGNDAJIEOHA>.Instance.FLELAEACHCH - item5.OFIBNACJNFH) % dataById2.EINICLIIEID.Count;
				if (!dataById2.EINICLIIEID.TryGetValue((uint)key, out var value))
				{
					continue;
				}
				foreach (MMAGDKMKLKC.ENINPFPBIKA item6 in value)
				{
					if (item6.PJOFGPJCPND != null && item6.PJOFGPJCPND.Length != 0)
					{
						OIEJIIIOHEO.set_Item(num, item6.PJOFGPJCPND);
						num++;
						HPOCHILKAND.Add(item6.PJOFGPJCPND[0]);
					}
				}
			}
		}
		global::CBJBMMNFNCJ<List<GEDOJPFMCMG>>.ReleaseGlobal(list);
		foreach (uint item7 in HPOCHILKAND)
		{
			HOOKCBGHHLC dataById3 = LKPKEOCIFAI.LIHJCAMGELB.GetDataById(item7);
			if (dataById3 != null)
			{
				KOCKFBMCMIJ kOCKFBMCMIJ = BOAAHLMEKDO(num2);
				kOCKFBMCMIJ.PKBKGFGNFBL(dataById3, num2);
				kOCKFBMCMIJ.HGEAEKIEAMJ(DLCJEOEHIME.Contains(item7));
				if (!string.IsNullOrEmpty(dataById3.OOIALDOLBOF(new HOOKCBGHHLC.EFINDNGGCDC(fHHHHHIMABG, 0))))
				{
					kOCKFBMCMIJ.EHINKEJEODJ.transform.SetSiblingIndex(num2);
					num2++;
				}
				else
				{
					kOCKFBMCMIJ.FPNPPHIPMGF(JLDANEKNAAH: false, GJNONNLBMBE: true);
				}
			}
		}
		if (num2 < 6)
		{
			for (int i = num2; i < 6; i++)
			{
				BOAAHLMEKDO(i).CDKPFJILDNC();
			}
		}
	}

	public void LKBLNBOGICP(DNJBEJGCEKM IHIJNGMLPPK)
	{
		if ((StageSide)IHIJNGMLPPK.PGLIFEADPLM == Singleton<OGNDAJIEOHA>.Instance.PLPMIMIMGCB)
		{
			DLCJEOEHIME.Clear();
			AKPAGPLMFJM();
		}
	}

	public void MHEEICBDOEE()
	{
		DLCJEOEHIME.Clear();
		foreach (KOCKFBMCMIJ item in DNOMAGANFOF)
		{
			item.MHEEICBDOEE();
		}
		DNOMAGANFOF.Clear();
		DNOMAGANFOF = null;
		foreach (KOCKFBMCMIJ item2 in EDHPGNFKCIJ)
		{
			item2.MHEEICBDOEE();
		}
		EDHPGNFKCIJ.Clear();
		EDHPGNFKCIJ = null;
		if (HKHNLOMKDMN != null)
		{
			UnityEngine.Object.Destroy(HKHNLOMKDMN);
		}
		HKHNLOMKDMN = null;
	}

	public void BKDJKDFBCPO()
	{
		DLCJEOEHIME.Clear();
	}
}
