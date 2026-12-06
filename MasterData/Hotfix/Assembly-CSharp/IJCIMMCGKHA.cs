using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using DG.Tweening;
using GF2.Message;
using GF2.UI;
using Google.Protobuf.Collections;
using ProtoCsmsg;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;

public class IJCIMMCGKHA : MDGFLBGGDFO
{
	[CompilerGenerated]
	private sealed class PCIHMCNGDPC
	{
		public IJCIMMCGKHA _003C_003E4__this;

		public uint oldScore;

		public uint deltaScore;

		public uint maxScore;

		public float newScore;

		internal void GGFHFJHDHHN(float value)
		{
			int num = Mathf.RoundToInt(value);
			if (num > 0)
			{
				CGBMGEDJEOK.HOJGFFBKCPA(1020073);
			}
			_003C_003E4__this.GLDHKMKGHGF.APANKFHIIFA.text = "+" + num;
			long num2 = oldScore + (deltaScore - num);
			if (num2 >= maxScore)
			{
				_003C_003E4__this.GLDHKMKGHGF.AMFPGGLMNAH.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(3300130), num2, maxScore);
			}
			else
			{
				_003C_003E4__this.GLDHKMKGHGF.AMFPGGLMNAH.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(112016), num2, maxScore);
			}
			float fillAmount = 1f * (float)num2 / (float)maxScore;
			_003C_003E4__this.FOGEMKLELEO(1f * (float)num2, maxScore);
			_003C_003E4__this.GLDHKMKGHGF.DFPALKFMADL.fillAmount = fillAmount;
		}

		public PCIHMCNGDPC()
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

		internal void JAFCFNDLPIL(object o)
		{
			MCCGKICBDPM();
		}

		internal void MCCGKICBDPM()
		{
			_003C_003E4__this.IFNADJHOELM = DOTween.To((float value) =>
			{
				int num = Mathf.RoundToInt(value);
				if (num > 0)
				{
					CGBMGEDJEOK.HOJGFFBKCPA(1020073);
				}
				_003C_003E4__this.GLDHKMKGHGF.APANKFHIIFA.text = "+" + num;
				long num2 = oldScore + (deltaScore - num);
				if (num2 >= maxScore)
				{
					_003C_003E4__this.GLDHKMKGHGF.AMFPGGLMNAH.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(3300130), num2, maxScore);
				}
				else
				{
					_003C_003E4__this.GLDHKMKGHGF.AMFPGGLMNAH.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(112016), num2, maxScore);
				}
				float fillAmount = 1f * (float)num2 / (float)maxScore;
				_003C_003E4__this.FOGEMKLELEO(1f * (float)num2, maxScore);
				_003C_003E4__this.GLDHKMKGHGF.DFPALKFMADL.fillAmount = fillAmount;
			}, deltaScore, 0f, 1.5f).SetAutoKill(autoKillOnCompletion: true).Play()
				.OnComplete(() =>
				{
					_003C_003E4__this.FOGEMKLELEO(newScore, maxScore);
					_003C_003E4__this.GLDHKMKGHGF.DFPALKFMADL.fillAmount = 1f * newScore / (float)maxScore;
					_003C_003E4__this.GLDHKMKGHGF.APANKFHIIFA.gameObject.SetActive(value: false);
					if (newScore >= (float)maxScore)
					{
						_003C_003E4__this.GLDHKMKGHGF.AMFPGGLMNAH.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(3300130), maxScore, maxScore);
					}
					else
					{
						_003C_003E4__this.GLDHKMKGHGF.AMFPGGLMNAH.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(112016), newScore, maxScore);
					}
				});
		}

		internal void BJGKAIABCIO()
		{
			_003C_003E4__this.FOGEMKLELEO(newScore, maxScore);
			_003C_003E4__this.GLDHKMKGHGF.DFPALKFMADL.fillAmount = 1f * newScore / (float)maxScore;
			_003C_003E4__this.GLDHKMKGHGF.APANKFHIIFA.gameObject.SetActive(value: false);
			if (newScore >= (float)maxScore)
			{
				_003C_003E4__this.GLDHKMKGHGF.AMFPGGLMNAH.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(3300130), maxScore, maxScore);
			}
			else
			{
				_003C_003E4__this.GLDHKMKGHGF.AMFPGGLMNAH.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(112016), newScore, maxScore);
			}
		}
	}

	private FKOGKLABKLM GLDHKMKGHGF;

	private LCDPPDDNNMK JLCICGGIDIK;

	private AJKNCHEJGEA LHEMMIIIIAI;

	private MKKFBLBNOOI LDMHLEHKLMD;

	private JMFPODHBGBC PLPDIPIILAA;

	private Tweener IFNADJHOELM;

	private HJFEJIAOIBL ENNMBFMOGDJ;

	private HJFEJIAOIBL.KICBNCCJMBF GJGHCBJJOJK;

	private HJFEJIAOIBL.JGBILIJAMDJ? MCJHJKHKFPA;

	private RepeatedField<uint> FPKGIDCJEOK;

	private uint IAKGCPIIGDE;

	private uint KOGEDNIBIGD;

	private uint PNCABKDACKB;

	private uint FHFDDPKCEOL;

	private int HJDFHBBKIDE;

	private int JGMMPDGOAAC;

	private StcTableDataMap<HNOIJIAPLAD> GBGOIDOIKLE;

	private Dictionary<uint, uint> CJJEJJMFHBK = new Dictionary<uint, uint>();

	private HPPHKKKPFKF PAEIHMCNEEL;

	private Dictionary<string, uint> HMPFFGFNEAJ = new Dictionary<string, uint>();

	private List<HMPJHAJHCPL> KBHCCOMHBNJ = new List<HMPJHAJHCPL>();

	private List<uint> APIAALLFAMG;

	private bool PIOFPIDABIC;

	private bool EIHHCHEFGEB;

	private bool LMBNCGPOFFE;

	private void BOHIPHHGHMD()
	{
		NNCHGENPMFO(GLDHKMKGHGF.BJHMPLONKEM, JLDANEKNAAH: false);
		NNCHGENPMFO(GLDHKMKGHGF.PKFDNBHHLNA, JLDANEKNAAH: false);
		NNCHGENPMFO(GLDHKMKGHGF.OFOPHCKBDBP, JLDANEKNAAH: false);
		NNCHGENPMFO(GLDHKMKGHGF.IOHDGICBDMA, JLDANEKNAAH: false);
		NNCHGENPMFO(GLDHKMKGHGF.MDOKDHOMPNJ, JLDANEKNAAH: false);
		if (GJGHCBJJOJK != HJFEJIAOIBL.KICBNCCJMBF.Settlement)
		{
			NNCHGENPMFO(GLDHKMKGHGF.BJHMPLONKEM, JLDANEKNAAH: false);
			NNCHGENPMFO(GLDHKMKGHGF.PKFDNBHHLNA, JLDANEKNAAH: false);
			NNCHGENPMFO(GLDHKMKGHGF.OFOPHCKBDBP, JLDANEKNAAH: false);
			NNCHGENPMFO(GLDHKMKGHGF.IOHDGICBDMA, JLDANEKNAAH: false);
			NNCHGENPMFO(GLDHKMKGHGF.MDOKDHOMPNJ, JLDANEKNAAH: true);
		}
		else if (LMBNCGPOFFE || JGMMPDGOAAC == HJDFHBBKIDE)
		{
			NNCHGENPMFO(GLDHKMKGHGF.PKFDNBHHLNA, JLDANEKNAAH: true);
			NNCHGENPMFO(GLDHKMKGHGF.IOHDGICBDMA, JLDANEKNAAH: true);
		}
		else
		{
			NNCHGENPMFO(GLDHKMKGHGF.BJHMPLONKEM, JLDANEKNAAH: true);
			NNCHGENPMFO(GLDHKMKGHGF.PKFDNBHHLNA, JLDANEKNAAH: true);
			NNCHGENPMFO(GLDHKMKGHGF.OFOPHCKBDBP, JLDANEKNAAH: true);
			NNCHGENPMFO(GLDHKMKGHGF.IOHDGICBDMA, JLDANEKNAAH: true);
		}
	}

	private void CLGHDIPHPNJ(uint BAKDNDAAMGE)
	{
		GLDHKMKGHGF.APANKFHIIFA.gameObject.SetActive(BAKDNDAAMGE != 0);
		if (BAKDNDAAMGE != 0)
		{
			GLDHKMKGHGF.APANKFHIIFA.text = "+" + BAKDNDAAMGE;
		}
	}

	private object[] NOAKKNEKPGJ()
	{
		if (FPKGIDCJEOK.Count <= JGMMPDGOAAC)
		{
			return null;
		}
		uint num = FPKGIDCJEOK[JGMMPDGOAAC];
		uint num2 = LKPKEOCIFAI.CNEKLCJJDKK.GetDataById(num).BJHIGAPDGBP[0];
		HNOIJIAPLAD dataById = GBGOIDOIKLE.GetDataById(num2);
		OJKLJBHFLLF oJKLJBHFLLF = Singleton<APJIDFBGOHG>.Instance.DLAJGCFLCAK(dataById.IHCHOJFOAAJ);
		StageOther stageOther = new StageOther();
		stageOther.ControlFight = new LCDPPDDNNMK();
		stageOther.ControlFight.NIGNAOPNOIE = IAKGCPIIGDE;
		stageOther.ControlFight.AABOHNOOMCM = num2;
		return new object[4] { dataById, oJKLJBHFLLF, num, stageOther };
	}

	[CompilerGenerated]
	private void DIBNAOCDAIE(object BPNAMLNEDMJ)
	{
		OJPLPJFFHPI();
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		LIGJMEELLJJ dataById = LKPKEOCIFAI.CAKJJCLJCAF.GetDataById(IAKGCPIIGDE, ignoreEmpty: true);
		if (dataById != null)
		{
			APIAALLFAMG = dataById.BJHIGAPDGBP.ToList();
		}
		foreach (uint item in APIAALLFAMG)
		{
			MOODOJDJEEL dataById2 = LKPKEOCIFAI.JCNDBCDOOBC.GetDataById(item);
			HMPFFGFNEAJ.set_Item(dataById2.NIGNAOPNOIE.ToString() + dataById2.CIBOJMJBJNJ, item);
			KBHCCOMHBNJ.Add(new HMPJHAJHCPL(item, dataById2));
		}
		BOHIPHHGHMD();
		FPGKJBBFEIE();
		NADOIGKLCJO();
		HLCAOIBBLEK();
		KJNBODCPJCF();
	}

	private void KJNBODCPJCF()
	{
		(MapField<ulong, uint>, MapField<ulong, uint>) tuple = PLPDIPIILAA.DNFFKDKAJKB();
		MapField<ulong, uint> item = tuple.Item1;
		MapField<ulong, uint> item2 = tuple.Item2;
		Dictionary<uint, uint> dictionary = FDHLAHEOKPN.NMOEJPCPDPL(IAKGCPIIGDE, item);
		Dictionary<uint, uint> dictionary2 = FDHLAHEOKPN.NMOEJPCPDPL(IAKGCPIIGDE, item2);
		foreach (KeyValuePair<uint, uint> item3 in dictionary)
		{
			if (!CJJEJJMFHBK.ContainsKey(item3.Key))
			{
				CJJEJJMFHBK.set_Item(item3.Key, 0u);
			}
			CJJEJJMFHBK.get_Item(item3.Key) += item3.Value;
		}
		foreach (KeyValuePair<uint, uint> item4 in dictionary2)
		{
			if (!CJJEJJMFHBK.ContainsKey(item4.Key))
			{
				CJJEJJMFHBK.set_Item(item4.Key, 0u);
			}
			CJJEJJMFHBK.get_Item(item4.Key) += item4.Value;
		}
		GLDHKMKGHGF.HCJADDNCAFI.FHFAPLPACHG(APIAALLFAMG.Count);
		GLDHKMKGHGF.HCJADDNCAFI.OOBMAFNFHCM();
	}

	private void NNCHGENPMFO(Button FOIAONANFCH, bool JLDANEKNAAH)
	{
		if ((bool)FOIAONANFCH && (bool)FOIAONANFCH.transform.parent)
		{
			FOIAONANFCH.transform.parent.KJKHOEOBEPE(JLDANEKNAAH);
		}
	}

	private void BKECGOBDNAM(uint BICEIBHAAEK, uint BAKDNDAAMGE, uint PBGEODHFMDG)
	{
		PCIHMCNGDPC CS_0024_003C_003E8__locals9 = new PCIHMCNGDPC();
		CS_0024_003C_003E8__locals9._003C_003E4__this = this;
		CS_0024_003C_003E8__locals9.oldScore = BICEIBHAAEK;
		CS_0024_003C_003E8__locals9.deltaScore = BAKDNDAAMGE;
		CS_0024_003C_003E8__locals9.maxScore = PBGEODHFMDG;
		if (CS_0024_003C_003E8__locals9.deltaScore == 0)
		{
			return;
		}
		CS_0024_003C_003E8__locals9.newScore = 1f * (float)(CS_0024_003C_003E8__locals9.oldScore + CS_0024_003C_003E8__locals9.deltaScore);
		if (GJGHCBJJOJK == HJFEJIAOIBL.KICBNCCJMBF.Settlement)
		{
			LHEMMIIIIAI = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(1f, (object o) =>
			{
				CS_0024_003C_003E8__locals9.MCCGKICBDPM();
			});
		}
	}

	protected unsafe override void DLMJPLHAHOP(bool LFAFCNAEHPO = true, object[] NOKFLIKKJAF = null)
	{
		//IL_0002: Invalid comparison between Unknown and I8
		if ((long)/*Error near IL_0004: Stack underflow*/ <= *(long*)4)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0009: Stack underflow*/ == /*Error near IL_0009: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*OpCode not supported: DebugBreak*/;
		if (/*Error near IL_000c: Stack underflow*/ < /*Error near IL_000c: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = null;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	private void BOFFDBMDNBA()
	{
		MessageBox.FJCKNDEFDKB(HOMJKCMHFCE.OEFJKLGKDEC(64), HOMJKCMHFCE.OEFJKLGKDEC(3300047), null, (object BPNAMLNEDMJ) =>
		{
			BGJLADJDPDA();
		}, null, KOOODOBOGBA.OFPKOLFGBEM.SystemPopMessage);
	}

	private void PLPAJEHLGFB(int JFDBEBMJNEE, LoopGridViewItem FJBGLHBOJJI)
	{
		LIFPOHOJJMN lIFPOHOJJMN = (LIFPOHOJJMN)FJBGLHBOJJI.DMLAAAJAFLL;
		lIFPOHOJJMN.PEFPIKNIMCM();
		if (MCJHJKHKFPA.HasValue)
		{
			HJFEJIAOIBL.JGBILIJAMDJ value = MCJHJKHKFPA.Value;
			lIFPOHOJJMN.PKBKGFGNFBL(JPAPDACHEFJ, PJGHDCBAPCJ, APIAALLFAMG.get_Item(JFDBEBMJNEE), value.EDJPIHLJLOO, value.BOCLMPOPODO);
			return;
		}
		if (GJGHCBJJOJK == HJFEJIAOIBL.KICBNCCJMBF.Settlement)
		{
			uint num = APIAALLFAMG.get_Item(JFDBEBMJNEE);
			uint num2 = Singleton<JIOGEJPBIEP>.Instance.MFFAEPKEHON(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.ControlFight, num);
			if (CJJEJJMFHBK.ContainsKey(num))
			{
				CJJEJJMFHBK.get_Item(num) += num2;
			}
			else
			{
				CJJEJJMFHBK.set_Item(num, num2);
			}
		}
		lIFPOHOJJMN.PKBKGFGNFBL(JPAPDACHEFJ, PJGHDCBAPCJ, APIAALLFAMG.get_Item(JFDBEBMJNEE), CJJEJJMFHBK);
	}

	private void FPGKJBBFEIE()
	{
		if (GJGHCBJJOJK == HJFEJIAOIBL.KICBNCCJMBF.InBattle)
		{
			GLDHKMKGHGF.HFNPHAELKID.text = HOMJKCMHFCE.OEFJKLGKDEC(82035);
		}
		else if (GJGHCBJJOJK == HJFEJIAOIBL.KICBNCCJMBF.OutBattle)
		{
			GLDHKMKGHGF.HFNPHAELKID.text = HOMJKCMHFCE.OEFJKLGKDEC(82035);
		}
		else if (EIHHCHEFGEB)
		{
			GLDHKMKGHGF.HFNPHAELKID.text = HOMJKCMHFCE.OEFJKLGKDEC(3300080);
		}
		else
		{
			GLDHKMKGHGF.HFNPHAELKID.text = HOMJKCMHFCE.OEFJKLGKDEC(3300081);
		}
	}

	protected override void FALCDMCOLAO()
	{
		GLDHKMKGHGF.BJHMPLONKEM.onClick.RemoveListener(OBMCABNMLHC);
		GLDHKMKGHGF.PKFDNBHHLNA.onClick.RemoveListener(BOFFDBMDNBA);
		GLDHKMKGHGF.OFOPHCKBDBP.onClick.RemoveListener(PFKBLDGECIB);
		GLDHKMKGHGF.IOHDGICBDMA.onClick.RemoveListener(PNCEOLMLEGJ);
		GLDHKMKGHGF.MDOKDHOMPNJ.onClick.RemoveListener(OBMCABNMLHC);
		SuperGridScrollerController hCJADDNCAFI = GLDHKMKGHGF.HCJADDNCAFI;
		hCJADDNCAFI.FNDPOPNPFMI = (Action<LoopGridViewItem>)Delegate.Remove(hCJADDNCAFI.FNDPOPNPFMI, new Action<LoopGridViewItem>(FNDPOPNPFMI));
		SuperGridScrollerController hCJADDNCAFI2 = GLDHKMKGHGF.HCJADDNCAFI;
		hCJADDNCAFI2.PLPAJEHLGFB = (Action<int, LoopGridViewItem>)Delegate.Remove(hCJADDNCAFI2.PLPAJEHLGFB, new Action<int, LoopGridViewItem>(PLPAJEHLGFB));
		GLDHKMKGHGF.HCJADDNCAFI.NBMOCKPCHGI();
		if (LHEMMIIIIAI != null)
		{
			LHEMMIIIIAI.OFCHJEBIIKP();
			LHEMMIIIIAI = null;
		}
		if (IFNADJHOELM != null)
		{
			IFNADJHOELM.Kill();
			IFNADJHOELM = null;
		}
		Singleton<MessageSystemEx>.Instance.SendMessage(101202u, true);
		base.FALCDMCOLAO();
	}

	private void FOGEMKLELEO(float KJLEOPFFEMF, uint PBGEODHFMDG)
	{
		if (KJLEOPFFEMF >= (float)PBGEODHFMDG)
		{
			ColorUtility.TryParseHtmlString("#f26c1c", out var color);
			GLDHKMKGHGF.DFPALKFMADL.color = color;
		}
		else
		{
			GLDHKMKGHGF.DFPALKFMADL.color = Color.white;
		}
	}

	private void HLCAOIBBLEK()
	{
		uint num = 0u;
		foreach (HMPJHAJHCPL item in KBHCCOMHBNJ)
		{
			if (Singleton<JIOGEJPBIEP>.Instance.LEALLLBDBLN(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.ControlFight, item.NCJEBBJBGDG) == PNJFNFMIEAA.Received)
			{
				num += item.KMJELMJOPGD.ICGIOOANFAI;
			}
		}
		uint num2 = PAEIHMCNEEL.JNMBCMFDCOD - num;
		uint num3 = 0u;
		uint bAKDNDAAMGE = 0u;
		if (GJGHCBJJOJK == HJFEJIAOIBL.KICBNCCJMBF.Settlement)
		{
			(num3, bAKDNDAAMGE) = PLPDIPIILAA.LGFADDDPOPB();
		}
		else
		{
			PLPDIPIILAA.JHPBAEMGMDL.TryGetValue(IAKGCPIIGDE, out var value);
			PLPDIPIILAA.DOPPIAMEPKA.TryGetValue(IAKGCPIIGDE, out var value2);
			num3 = value + value2;
		}
		num3 += num2;
		uint pBGEODHFMDG = ((LDMHLEHKLMD != null) ? LDMHLEHKLMD.BMHEJHPANMB : 0u);
		if (MCJHJKHKFPA.HasValue)
		{
			bAKDNDAAMGE = MCJHJKHKFPA.Value.BAKDNDAAMGE;
		}
		IEKDBIFCBMC(num3, bAKDNDAAMGE, pBGEODHFMDG);
		CLGHDIPHPNJ(bAKDNDAAMGE);
		BKECGOBDNAM(num3, bAKDNDAAMGE, pBGEODHFMDG);
	}

	[CompilerGenerated]
	private void HPCOODMODOG(object BPNAMLNEDMJ)
	{
		BGJLADJDPDA();
	}

	private void OJPLPJFFHPI()
	{
		PLPDIPIILAA?.HACHKIGGMJN(IAKGCPIIGDE);
		PLPDIPIILAA?.ABAAAFJALHL();
		BPCKNBCBGCL();
	}

	private void FNDPOPNPFMI(LoopGridViewItem FJBGLHBOJJI)
	{
		LIFPOHOJJMN iMBDBDFDNLH = new LIFPOHOJJMN(FJBGLHBOJJI.HEBBAPGFALO);
		FJBGLHBOJJI.DMLAAAJAFLL = iMBDBDFDNLH;
	}

	private void PNCEOLMLEGJ()
	{
		MessageBox.FJCKNDEFDKB(HOMJKCMHFCE.OEFJKLGKDEC(208), HOMJKCMHFCE.OEFJKLGKDEC(3300128), null, (object BPNAMLNEDMJ) =>
		{
			OJPLPJFFHPI();
		}, null, KOOODOBOGBA.OFPKOLFGBEM.SystemPopMessage);
	}

	private void IEKDBIFCBMC(uint BICEIBHAAEK, uint BAKDNDAAMGE, uint PBGEODHFMDG)
	{
		FOGEMKLELEO(1f * (float)BICEIBHAAEK, PBGEODHFMDG);
		float num = 1f * (float)(BICEIBHAAEK + BAKDNDAAMGE);
		GLDHKMKGHGF.DIFJJGJIGCD.fillAmount = num / (float)PBGEODHFMDG;
		GLDHKMKGHGF.DFPALKFMADL.fillAmount = 1f * (float)BICEIBHAAEK / (float)PBGEODHFMDG;
		if (PBGEODHFMDG == 0)
		{
			GLDHKMKGHGF.AMFPGGLMNAH.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(112016), "-", "-");
		}
		else
		{
			GLDHKMKGHGF.AMFPGGLMNAH.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(112016), BICEIBHAAEK, PBGEODHFMDG);
		}
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		if (MMDHPEANCCK != null)
		{
			object obj = ((MMDHPEANCCK.Length > 5) ? MMDHPEANCCK[5] : null);
			ENNMBFMOGDJ = obj as HJFEJIAOIBL;
			GJGHCBJJOJK = ENNMBFMOGDJ.GJGHCBJJOJK;
			MCJHJKHKFPA = ENNMBFMOGDJ.MCJHJKHKFPA;
			IAKGCPIIGDE = ENNMBFMOGDJ.IAKGCPIIGDE;
			KOGEDNIBIGD = ENNMBFMOGDJ.KOGEDNIBIGD;
			PNCABKDACKB = ENNMBFMOGDJ.PNCABKDACKB;
			LDMHLEHKLMD = LKPKEOCIFAI.MGNLJAPJEDH.GetDataById(IAKGCPIIGDE);
			FPKGIDCJEOK = LDMHLEHKLMD.KEIIHOGOKAI;
			FHFDDPKCEOL = LDMHLEHKLMD.IILPPJKCLIO;
			HJDFHBBKIDE = FPKGIDCJEOK.Count;
			JGMMPDGOAAC = FPKGIDCJEOK.IndexOf(KOGEDNIBIGD) + 1;
		}
		else
		{
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
		}
		GBGOIDOIKLE = LKPKEOCIFAI.KDDGNMEDEIO;
		GLDHKMKGHGF = new FKOGKLABKLM(KMJIHGABOMM);
		PLPDIPIILAA = Singleton<JMFPODHBGBC>.Instance;
		PAEIHMCNEEL = PLPDIPIILAA.AFEFBLCNOHI(IAKGCPIIGDE);
		SuperGridScrollerController hCJADDNCAFI = GLDHKMKGHGF.HCJADDNCAFI;
		hCJADDNCAFI.FNDPOPNPFMI = (Action<LoopGridViewItem>)Delegate.Combine(hCJADDNCAFI.FNDPOPNPFMI, new Action<LoopGridViewItem>(FNDPOPNPFMI));
		SuperGridScrollerController hCJADDNCAFI2 = GLDHKMKGHGF.HCJADDNCAFI;
		hCJADDNCAFI2.PLPAJEHLGFB = (Action<int, LoopGridViewItem>)Delegate.Combine(hCJADDNCAFI2.PLPAJEHLGFB, new Action<int, LoopGridViewItem>(PLPAJEHLGFB));
		IFNADJHOELM = null;
		PIOFPIDABIC = FDHLAHEOKPN.OHANFJMBBFB(PJGHDCBAPCJ, JPAPDACHEFJ);
		EIHHCHEFGEB = FDHLAHEOKPN.KCLBFJAADFJ(PJGHDCBAPCJ, JPAPDACHEFJ);
		LMBNCGPOFFE = FDHLAHEOKPN.BBOBDMOBBFM(PJGHDCBAPCJ, JPAPDACHEFJ);
		GLDHKMKGHGF.BJHMPLONKEM.onClick.AddListener(OBMCABNMLHC);
		GLDHKMKGHGF.PKFDNBHHLNA.onClick.AddListener(BOFFDBMDNBA);
		GLDHKMKGHGF.OFOPHCKBDBP.onClick.AddListener(PFKBLDGECIB);
		GLDHKMKGHGF.IOHDGICBDMA.onClick.AddListener(PNCEOLMLEGJ);
		GLDHKMKGHGF.MDOKDHOMPNJ.onClick.AddListener(OBMCABNMLHC);
	}

	protected override void KNMGLPIPNFA()
	{
		if (CECJHNFPEKF == IPJEBGDPLAL.InfiniteStage)
		{
			PLPDIPIILAA?.DFKLFIPJLPC(IAKGCPIIGDE);
			object[] array = HJGKHEJAADL();
			Singleton<MFLIDGNAOFD>.Instance.LHJKNIMFKBL(JPAPDACHEFJ, new object[3]
			{
				array[1],
				array[2],
				array[3]
			});
		}
	}

	private void NADOIGKLCJO()
	{
		int num = JGMMPDGOAAC - 1;
		HJDFHBBKIDE = PAEIHMCNEEL.NAFMLNDGLNP.Count;
		if (HJDFHBBKIDE == 1)
		{
			GLDHKMKGHGF.ALECGJNLLNK.transform.parent.KJKHOEOBEPE(JLDANEKNAAH: false);
			GLDHKMKGHGF.MIFDJNKHAEC.transform.parent.KJKHOEOBEPE(JLDANEKNAAH: true);
			GLDHKMKGHGF.MIFDJNKHAEC.text = GBGOIDOIKLE.GetDataById(PNCABKDACKB).FKDGELDHGHP;
			GLDHKMKGHGF.PHFCKFEONJG.transform.parent.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		else if (JGMMPDGOAAC == 1)
		{
			GLDHKMKGHGF.ALECGJNLLNK.transform.parent.KJKHOEOBEPE(JLDANEKNAAH: false);
			GLDHKMKGHGF.MIFDJNKHAEC.transform.parent.KJKHOEOBEPE(JLDANEKNAAH: true);
			GLDHKMKGHGF.MIFDJNKHAEC.text = GBGOIDOIKLE.GetDataById(PNCABKDACKB).FKDGELDHGHP;
			GLDHKMKGHGF.PHFCKFEONJG.transform.parent.KJKHOEOBEPE(JLDANEKNAAH: true);
			GLDHKMKGHGF.PHFCKFEONJG.text = GBGOIDOIKLE.GetDataById(PAEIHMCNEEL.NAFMLNDGLNP[num + 1].ODMAPFKNDAO).FKDGELDHGHP;
		}
		else if (JGMMPDGOAAC == HJDFHBBKIDE)
		{
			GLDHKMKGHGF.ALECGJNLLNK.transform.parent.KJKHOEOBEPE(JLDANEKNAAH: true);
			GLDHKMKGHGF.ALECGJNLLNK.text = GBGOIDOIKLE.GetDataById(PAEIHMCNEEL.NAFMLNDGLNP[num - 1].ODMAPFKNDAO).FKDGELDHGHP;
			GLDHKMKGHGF.MIFDJNKHAEC.transform.parent.KJKHOEOBEPE(JLDANEKNAAH: true);
			GLDHKMKGHGF.MIFDJNKHAEC.text = GBGOIDOIKLE.GetDataById(PNCABKDACKB).FKDGELDHGHP;
			GLDHKMKGHGF.PHFCKFEONJG.transform.parent.KJKHOEOBEPE(JLDANEKNAAH: false);
			GLDHKMKGHGF.OFOPHCKBDBP.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		else
		{
			GLDHKMKGHGF.ALECGJNLLNK.transform.parent.KJKHOEOBEPE(JLDANEKNAAH: true);
			GLDHKMKGHGF.ALECGJNLLNK.text = GBGOIDOIKLE.GetDataById(PAEIHMCNEEL.NAFMLNDGLNP[num - 1].ODMAPFKNDAO).FKDGELDHGHP;
			GLDHKMKGHGF.MIFDJNKHAEC.transform.parent.KJKHOEOBEPE(JLDANEKNAAH: true);
			GLDHKMKGHGF.MIFDJNKHAEC.text = GBGOIDOIKLE.GetDataById(PNCABKDACKB).FKDGELDHGHP;
			GLDHKMKGHGF.PHFCKFEONJG.transform.parent.KJKHOEOBEPE(JLDANEKNAAH: true);
			GLDHKMKGHGF.PHFCKFEONJG.text = GBGOIDOIKLE.GetDataById(PAEIHMCNEEL.NAFMLNDGLNP[num + 1].ODMAPFKNDAO).FKDGELDHGHP;
		}
	}

	private void OBMCABNMLHC()
	{
		if (GJGHCBJJOJK == HJFEJIAOIBL.KICBNCCJMBF.Settlement)
		{
			BPCKNBCBGCL();
		}
		else
		{
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
		}
		Singleton<MessageSystemEx>.Instance.SendMessage(GHJFOOCMCDJ.BattleDialogRefresh, this, null);
	}

	private void PFKBLDGECIB()
	{
		CriWareAudioController.AHLADIMICNF();
		object[] array = NOAKKNEKPGJ();
		if (array == null)
		{
			BPCKNBCBGCL();
		}
		else
		{
			Singleton<FBMILMFLJFI>.Instance.ONCKNGPJIOG((HNOIJIAPLAD)array[0], (OJKLJBHFLLF)array[1], (uint)array[2], GOLHHIBEAII: false, (StageOther)array[3]);
		}
	}

	private object[] HJGKHEJAADL()
	{
		HNOIJIAPLAD dataById = GBGOIDOIKLE.GetDataById(PNCABKDACKB);
		OJKLJBHFLLF oJKLJBHFLLF = Singleton<APJIDFBGOHG>.Instance.DLAJGCFLCAK(JPAPDACHEFJ.IHCHOJFOAAJ);
		StageOther stageOther = new StageOther();
		stageOther.ControlFight = new LCDPPDDNNMK();
		stageOther.ControlFight.NIGNAOPNOIE = IAKGCPIIGDE;
		stageOther.ControlFight.AABOHNOOMCM = PNCABKDACKB;
		return new object[4] { dataById, oJKLJBHFLLF, PNCABKDACKB, stageOther };
	}

	public IJCIMMCGKHA(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
	}
}
