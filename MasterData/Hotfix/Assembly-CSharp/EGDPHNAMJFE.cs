using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.FixedMath;
using GF2.Message;
using UnityEngine;

public class EGDPHNAMJFE : global::OPNHILNJIEI<CBECIGCMOBD>
{
	[CompilerGenerated]
	private sealed class MENIMLALIBO : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public EGDPHNAMJFE _003C_003E4__this;

		private FBEBMCGNPJG _003Cparticipant_003E5__2;

		private bool _003CisSalvo_003E5__3;

		private HKJCODMELDP _003CskillAnimationPerformer_003E5__4;

		private bool _003CbackCoverSetted_003E5__5;

		private bool _003CikSetted_003E5__6;

		private bool _003CIkKeep_003E5__7;

		unsafe object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				//IL_0004: Invalid comparison between Unknown and I4
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_0006: Stack underflow*/ < (int)(*(short*)checked((nint)/*Error near IL_0003: Stack underflow*/)))
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		unsafe object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				//IL_0004: Invalid comparison between Unknown and I4
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_0006: Stack underflow*/ < (int)(*(short*)checked((nint)/*Error near IL_0003: Stack underflow*/)))
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		[DebuggerHidden]
		public MENIMLALIBO(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			int num = _003C_003E1__state;
			EGDPHNAMJFE eGDPHNAMJFE = _003C_003E4__this;
			NKNHEHFKCNL dataById;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				_003Cparticipant_003E5__2 = (eGDPHNAMJFE.GFKBKBMMPCO.GHLHMEDANLJ as ELAPDEDAMPL)?.LDFLGEGOBLD;
				_003CisSalvo_003E5__3 = _003Cparticipant_003E5__2 != null && _003Cparticipant_003E5__2.BJHCINKIEBB.LBHJEBLOOKP;
				Singleton<OGNDAJIEOHA>.Instance.KGNGEJIKNCI.Add(eGDPHNAMJFE.OGAHJJLDFAI.GPNEDNDNELJ);
				Singleton<MessageSystemEx>.Instance.SendMessage(15001u, eGDPHNAMJFE.OGAHJJLDFAI, eGDPHNAMJFE.GFKBKBMMPCO.JJPDIFGCGDP.LLECENAFMBE);
				Singleton<MessageSystemEx>.Instance.SendMessage(59u, eGDPHNAMJFE.OGAHJJLDFAI.GPNEDNDNELJ, eGDPHNAMJFE.GFKBKBMMPCO.JJPDIFGCGDP.LLECENAFMBE.HNOBDDMAMNP);
				Singleton<MessageSystemEx>.Instance.SendMessage(78u, eGDPHNAMJFE.OGAHJJLDFAI, eGDPHNAMJFE.GFKBKBMMPCO);
				if (eGDPHNAMJFE.GFKBKBMMPCO.JJPDIFGCGDP == null)
				{
					break;
				}
				eGDPHNAMJFE.LFPPIPOANDF.Update(0.001f);
				goto IL_013e;
			case 1:
				_003C_003E1__state = -1;
				goto IL_013e;
			case 2:
				_003C_003E1__state = -1;
				goto IL_01e5;
			case 3:
				_003C_003E1__state = -1;
				goto IL_0249;
			case 4:
				_003C_003E1__state = -1;
				goto IL_043e;
			case 5:
				_003C_003E1__state = -1;
				goto IL_0474;
			case 6:
				{
					_003C_003E1__state = -1;
					goto IL_051c;
				}
				IL_0249:
				if (!eGDPHNAMJFE.GFKBKBMMPCO.JJPDIFGCGDP.CFIFHAAJNHE)
				{
					_003C_003E2__current = null;
					_003C_003E1__state = 3;
					return true;
				}
				_003CbackCoverSetted_003E5__5 = false;
				_003CikSetted_003E5__6 = false;
				_003CIkKeep_003E5__7 = false;
				dataById = LKPKEOCIFAI.JAMACLKOLKN.GetDataById(eGDPHNAMJFE.GFKBKBMMPCO.JJPDIFGCGDP.LLECENAFMBE.HNOBDDMAMNP.BJHIGAPDGBP, ignoreEmpty: true);
				if (dataById != null && dataById.JOKHKMGMMEN)
				{
					_003CIkKeep_003E5__7 = true;
				}
				goto IL_043e;
				IL_020e:
				_003CskillAnimationPerformer_003E5__4 = eGDPHNAMJFE.CCJCPBPHIMO<HKJCODMELDP>();
				eGDPHNAMJFE.GFKBKBMMPCO.JJPDIFGCGDP.PADJHECFOCO(_003CskillAnimationPerformer_003E5__4);
				goto IL_0249;
				IL_01e5:
				if (!_003Cparticipant_003E5__2.EMDFNCPPNFH && !_003Cparticipant_003E5__2.NBBCEBBBOCP)
				{
					_003C_003E2__current = null;
					_003C_003E1__state = 2;
					return true;
				}
				if (_003Cparticipant_003E5__2.NBBCEBBBOCP)
				{
					return false;
				}
				goto IL_020e;
				IL_043e:
				if (!eGDPHNAMJFE.GFKBKBMMPCO.JJPDIFGCGDP.CHBHOPHEGHL)
				{
					AnimatorStateInfo animatorStateInfo = eGDPHNAMJFE.LFPPIPOANDF.KANFNBPGIFB();
					if (!_003CisSalvo_003E5__3 && eGDPHNAMJFE.EKMHJFLINGF && animatorStateInfo.IsName(_003CskillAnimationPerformer_003E5__4.IDNLCMNEKCO()) && animatorStateInfo.normalizedTime > 0.8f && !_003CbackCoverSetted_003E5__5)
					{
						_003CbackCoverSetted_003E5__5 = true;
						eGDPHNAMJFE.DMPPMEHAFGE();
					}
					if (eGDPHNAMJFE.GFKBKBMMPCO.FMCEBPEEMEE && !_003CikSetted_003E5__6 && animatorStateInfo.IsName(_003CskillAnimationPerformer_003E5__4.IDNLCMNEKCO()) && animatorStateInfo.normalizedTime > 0.9f && _003CskillAnimationPerformer_003E5__4.IDNLCMNEKCO() != EGKLCIMIGDP.NCKJMBBKBOL.LOutWallUltraSkill.ToString() && _003CskillAnimationPerformer_003E5__4.IDNLCMNEKCO() != EGKLCIMIGDP.NCKJMBBKBOL.ROutWallUltraSkill.ToString() && !_003CIkKeep_003E5__7)
					{
						_003CikSetted_003E5__6 = true;
						eGDPHNAMJFE.JOPHHGNACBO.ACPDBHOHOEF.JAGENCAIHDA(eGDPHNAMJFE.JOPHHGNACBO.KHEOJPKDDPJ.IKWeightTransitionDuration);
					}
					if (eGDPHNAMJFE.GFKBKBMMPCO.FMCEBPEEMEE && !_003CikSetted_003E5__6 && animatorStateInfo.IsName(EGKLCIMIGDP.NCKJMBBKBOL.UltraSkill_God.ToString()) && animatorStateInfo.normalizedTime > 0.9f && !_003CIkKeep_003E5__7)
					{
						_003CikSetted_003E5__6 = true;
						eGDPHNAMJFE.JOPHHGNACBO.ACPDBHOHOEF.JAGENCAIHDA(eGDPHNAMJFE.JOPHHGNACBO.KHEOJPKDDPJ.IKWeightTransitionDuration);
					}
					_003C_003E2__current = null;
					_003C_003E1__state = 4;
					return true;
				}
				if (_003CisSalvo_003E5__3)
				{
					goto IL_0474;
				}
				goto IL_04a2;
				IL_051c:
				if (!eGDPHNAMJFE.ACKMNADEHCE())
				{
					_003C_003E2__current = null;
					_003C_003E1__state = 6;
					return true;
				}
				Singleton<MessageSystemEx>.Instance.SendMessage(15002u, eGDPHNAMJFE.OGAHJJLDFAI, eGDPHNAMJFE.GFKBKBMMPCO.JJPDIFGCGDP.LLECENAFMBE);
				_003CskillAnimationPerformer_003E5__4 = null;
				break;
				IL_04a2:
				if (eGDPHNAMJFE.EKMHJFLINGF && !_003CbackCoverSetted_003E5__5)
				{
					eGDPHNAMJFE.DMPPMEHAFGE();
				}
				if (eGDPHNAMJFE.GFKBKBMMPCO.FMCEBPEEMEE && !_003CikSetted_003E5__6 && !_003CIkKeep_003E5__7)
				{
					eGDPHNAMJFE.JOPHHGNACBO.ACPDBHOHOEF.JAGENCAIHDA(eGDPHNAMJFE.JOPHHGNACBO.KHEOJPKDDPJ.IKWeightTransitionDuration);
				}
				if (eGDPHNAMJFE.EKMHJFLINGF)
				{
					eGDPHNAMJFE.OMBEGPCJIHA();
				}
				goto IL_051c;
				IL_013e:
				if (eGDPHNAMJFE.LFPPIPOANDF.MJHNAKGINED(EGKLCIMIGDP.NCKJMBBKBOL.LCToIdle.ToString()) || eGDPHNAMJFE.LFPPIPOANDF.KFIFKKDFINP(EGKLCIMIGDP.NCKJMBBKBOL.LCToIdle.ToString()) || eGDPHNAMJFE.LFPPIPOANDF.MJHNAKGINED(EGKLCIMIGDP.NCKJMBBKBOL.HCToIdle.ToString()) || eGDPHNAMJFE.LFPPIPOANDF.KFIFKKDFINP(EGKLCIMIGDP.NCKJMBBKBOL.HCToIdle.ToString()))
				{
					_003C_003E2__current = null;
					_003C_003E1__state = 1;
					return true;
				}
				if (_003CisSalvo_003E5__3)
				{
					_003Cparticipant_003E5__2.PHEDOGCMFHH();
					goto IL_01e5;
				}
				goto IL_020e;
				IL_0474:
				if (!_003Cparticipant_003E5__2.BJHCINKIEBB.PDAIIINOLGL && !_003Cparticipant_003E5__2.NBBCEBBBOCP)
				{
					_003C_003E2__current = null;
					_003C_003E1__state = 5;
					return true;
				}
				if (_003Cparticipant_003E5__2.NBBCEBBBOCP)
				{
					return false;
				}
				goto IL_04a2;
			}
			eGDPHNAMJFE.CNNAEGAMEMN(ECACABAAFDJ: false);
			eGDPHNAMJFE.MHIOJJOMPLN();
			eGDPHNAMJFE.EJFLNJNLDIE();
			eGDPHNAMJFE.IANPLPKOKNL();
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new NotSupportedException();
		}
	}

	protected Vector3 LIEGLMLPEIJ;

	protected List<IGKPLGMPOJP> ANDEKDPPPDG = new List<IGKPLGMPOJP>();

	private List<NNACNGMGFBP> CCFAOBDGDKL = new List<NNACNGMGFBP>();

	private GameObject PLAAFOOEJAF;

	private GameObject PGJLPKPONCD;

	private List<GameObject> EDLJPPPEHON = new List<GameObject>();

	private List<GameObject> JAELLFICMFG = new List<GameObject>();

	private List<GameObject> BKBPLICODHI = new List<GameObject>();

	private List<GameObject> DOKDCEOKAEH = new List<GameObject>();

	private List<GameObject> PPMKCMACPMN = new List<GameObject>();

	private List<uint> BLINOFPCOAK = new List<uint>();

	private List<GEDOJPFMCMG> NADMNCBJEIP = new List<GEDOJPFMCMG>();

	private Dictionary<long, int> IHLOLPCEDHP = new Dictionary<long, int>();

	private BFDIGEGDEPK NLEHKAAINHM = new BFDIGEGDEPK();

	private bool EKMHJFLINGF;

	protected override void HEDCNIKFCDC()
	{
		ANDEKDPPPDG.Clear();
		Singleton<MessageSystemEx>.Instance.AddListener(545u, ICAIDGDKIGH);
		Singleton<MessageSystemEx>.Instance.AddListener(712u, EPNPEAOKNIM);
		Singleton<MessageSystemEx>.Instance.SendMessage(700u, null);
		if (GFKBKBMMPCO.JJPDIFGCGDP != null && GFKBKBMMPCO.JJPDIFGCGDP.LLECENAFMBE.HNOBDDMAMNP.MIGCFPLDOCP)
		{
			Singleton<OGNDAJIEOHA>.Instance.NJFDMCHBFHK = true;
		}
		EKMHJFLINGF = GFKBKBMMPCO.BCAIJOKJOAN != BCAIJOKJOAN.kStand && (!GFKBKBMMPCO.DKJMFCMCDAL || GFKBKBMMPCO.BCMPMEJIKCC == GFKBKBMMPCO.KOLJIPGDAKL - 1);
		LFPPIPOANDF.HOFNHGOGACB("OnFight", IMBDBDFDNLH: true);
		ENCNFDNCNNN eNCNFDNCNNN = OGAHJJLDFAI.JILALONNJLE;
		Vector3 vector = GFKBKBMMPCO.JJPDIFGCGDP.LLECENAFMBE.JNJPFNCPPEP.BLHBGEOOKFB();
		CJCAPLFODIM cJCAPLFODIM = GFKBKBMMPCO.JJPDIFGCGDP.EIEELJCBMID;
		Vector3 vector2 = eNCNFDNCNNN.BMPKMJAHGJB;
		if (cJCAPLFODIM == CJCAPLFODIM.FaceTargetFromGird)
		{
			NCNLJOAEJGK nCNLJOAEJGK = OGAHJJLDFAI.BHHDFGNPJGE;
			if (nCNLJOAEJGK != null)
			{
				vector2 = nCNLJOAEJGK.DNDDFBCEICN;
			}
		}
		LIEGLMLPEIJ = vector - vector2;
		LIEGLMLPEIJ.y = 0f;
		if (LIEGLMLPEIJ.magnitude < 0.8f)
		{
			LIEGLMLPEIJ = eNCNFDNCNNN.KEDKDBNFCJF;
		}
		Vector3 vector3 = eNCNFDNCNNN.MPJKALMKEDE(PIMILFHPNJI.ChestNode).OPADFCOKLIM - vector;
		float y = vector3.y;
		vector3.y = 0f;
		float magnitude = vector3.magnitude;
		float iMBDBDFDNLH = Mathf.Atan(y / magnitude) * 57.29578f;
		LFPPIPOANDF.MGHDDJJGMBG("_AimDir_Ver", iMBDBDFDNLH);
		LAKKCNEPMNI();
		CCFAOBDGDKL.Clear();
		foreach (IGKPLGMPOJP item2 in ANDEKDPPPDG)
		{
			if (item2 is NNACNGMGFBP item)
			{
				CCFAOBDGDKL.Add(item);
			}
		}
		IKHAPCFFJFC(AFENMJKEMII());
		NKHLABCOKNA nKHLABCOKNA = GFKBKBMMPCO.JJPDIFGCGDP.LLECENAFMBE;
		if (nKHLABCOKNA.HNOBDDMAMNP.GEGFPOOFMCO != null && (nKHLABCOKNA.HNOBDDMAMNP.GEGFPOOFMCO.INPBCOFFDBE & 1) != 0)
		{
			PGJLPKPONCD = Singleton<BACPBJAAMDE>.Instance.JKGHCGJAIDE.gameObject;
			BHDKIKGPCMP(EDLJPPPEHON, nKHLABCOKNA, nKHLABCOKNA.JNJPFNCPPEP.MIBCJKCDMDG(), PGJLPKPONCD.transform, ref BLINOFPCOAK);
		}
		PLAAFOOEJAF = Singleton<BACPBJAAMDE>.Instance.JKGHCGJAIDE.gameObject;
		NLEHKAAINHM?.ILLACDKIPEO(nKHLABCOKNA);
		GCMJLOGFEFI();
		CNNAEGAMEMN(ECACABAAFDJ: true);
	}

	private bool ACKMNADEHCE()
	{
		foreach (NNACNGMGFBP item in CCFAOBDGDKL)
		{
			if (!item.CHBHOPHEGHL())
			{
				return false;
			}
		}
		return true;
	}

	private void LEJAAABGPII()
	{
		(GFKBKBMMPCO.GHLHMEDANLJ as ELAPDEDAMPL).DKPPLGMNNCH();
	}

	private void IANPLPKOKNL()
	{
		HFHPGDOKJOH hFHPGDOKJOH = Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.LPKIKJLHIMG;
		for (int i = 0; i < EDLJPPPEHON.Count; i++)
		{
			hFHPGDOKJOH.ONENKFNFMDC(EDLJPPPEHON.get_Item(i));
		}
		EDLJPPPEHON.Clear();
	}

	public void GCMJLOGFEFI()
	{
		NKHLABCOKNA nKHLABCOKNA = GFKBKBMMPCO.JJPDIFGCGDP.LLECENAFMBE;
		if ((nKHLABCOKNA.HNOBDDMAMNP.JBIKOJNGKIP == 1 || nKHLABCOKNA.HNOBDDMAMNP.JBIKOJNGKIP == 15 || nKHLABCOKNA.HNOBDDMAMNP.JBIKOJNGKIP == 20 || nKHLABCOKNA.HNOBDDMAMNP.JBIKOJNGKIP == 30 || nKHLABCOKNA.HNOBDDMAMNP.JBIKOJNGKIP == 40) && nKHLABCOKNA.HNOBDDMAMNP.NDGCIJLPDHM == 10000)
		{
			return;
		}
		GEDOJPFMCMG gEDOJPFMCMG = Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.FCEHIPINJJN(nKHLABCOKNA.OLGAMPAGFCE);
		OGNDAJIEOHA oGNDAJIEOHA = Singleton<OGNDAJIEOHA>.Instance;
		if (((oGNDAJIEOHA != null && oGNDAJIEOHA.MKFKIGOPDGB?.PIIILPPHICJ?.MOAJPNJBOCC == BBBBFBEABIE.TPS) || (gEDOJPFMCMG.HPMLIOLJFFH == StageSide.Player1 && DOIAAKIFOEE.HGIFCJABNKJ == JEDDCELOEPH.JEEDBIGHHOM.Performance)) && nKHLABCOKNA.HNOBDDMAMNP.IDICMKIKCGB == 1)
		{
			return;
		}
		HFJGCOAAHHK dataById = LKPKEOCIFAI.MJJMACOEBCN.GetDataById(gEDOJPFMCMG.MCGAGLHLLPG, ignoreEmpty: true);
		if (dataById != null && gEDOJPFMCMG is BALGKLDJEIK && !dataById.BKHMLMMENPG)
		{
			return;
		}
		GEDOJPFMCMG gEDOJPFMCMG2 = Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.PICEMFNAOGB(nKHLABCOKNA.OLGAMPAGFCE) as GEDOJPFMCMG;
		if (FKMFKJHEBJL.LAMGAPAFOLM(nKHLABCOKNA.FOJAPDMNOAP))
		{
			GEDOJPFMCMG gEDOJPFMCMG3 = Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.FCEHIPINJJN(nKHLABCOKNA.FCHCMHMHPPJ);
			if (gEDOJPFMCMG3 == null)
			{
				NKPCJIMOOLG.HCACLDKOOCC($"找不到战斗物件 buffId:{nKHLABCOKNA.FOJAPDMNOAP}");
			}
			else
			{
				gEDOJPFMCMG2 = gEDOJPFMCMG3;
			}
		}
		if (gEDOJPFMCMG2 == null)
		{
			return;
		}
		NADMNCBJEIP.Clear();
		NADMNCBJEIP.Add(gEDOJPFMCMG2);
		if (gEDOJPFMCMG2.HPMLIOLJFFH == StageSide.Player1)
		{
			GameObject gameObject = null;
			if (BKBPLICODHI.Count == 0)
			{
				gameObject = (GameObject)Singleton<JIHMNDGPNMF>.Instance.ADJKJMFNNEE("GridSfx/NormalAttackGrid");
				gameObject.transform.SetParent(Singleton<BACPBJAAMDE>.Instance.JKGHCGJAIDE);
				JAELLFICMFG.Add(gameObject);
				gameObject.SetActive(value: true);
			}
			else
			{
				gameObject = BKBPLICODHI.get_Item(BKBPLICODHI.Count - 1);
				JAELLFICMFG.Add(gameObject);
				BKBPLICODHI.RemoveAt(BKBPLICODHI.Count - 1);
				gameObject.SetActive(value: true);
			}
			gameObject.transform.localEulerAngles = new Vector3(270f, 0f, 0f);
			gameObject.transform.position = gEDOJPFMCMG2.HCPKAHOHHNO.DNDDFBCEICN + new Vector3(0f, 0.1f, 0f);
			gameObject.transform.parent = PLAAFOOEJAF.transform;
		}
		else
		{
			GameObject gameObject2 = null;
			if (PPMKCMACPMN.Count == 0)
			{
				gameObject2 = (GameObject)Singleton<JIHMNDGPNMF>.Instance.ADJKJMFNNEE("GridSfx/EnemyAttackGrid");
				gameObject2.transform.SetParent(Singleton<BACPBJAAMDE>.Instance.JKGHCGJAIDE);
				DOKDCEOKAEH.Add(gameObject2);
				gameObject2.SetActive(value: true);
			}
			else
			{
				gameObject2 = PPMKCMACPMN.get_Item(PPMKCMACPMN.Count - 1);
				DOKDCEOKAEH.Add(gameObject2);
				PPMKCMACPMN.RemoveAt(PPMKCMACPMN.Count - 1);
				gameObject2.SetActive(value: true);
			}
			gameObject2.transform.localEulerAngles = new Vector3(270f, 0f, 0f);
			gameObject2.transform.position = gEDOJPFMCMG2.HCPKAHOHHNO.DNDDFBCEICN + new Vector3(0f, 0.1f, 0f);
			gameObject2.transform.parent = PLAAFOOEJAF.transform;
		}
		foreach (HBLOAPNMMHD item in nKHLABCOKNA.GADMABPMALH.NBCBCLEGCAN())
		{
			if (item.NLCEOGLCJCH != KJJGJOKJEMG.eRole)
			{
				continue;
			}
			HCMEGELGGDA hCMEGELGGDA = Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.EPNMLFLMPJF(item.GPNEDNDNELJ);
			if (!hCMEGELGGDA.ABNKINHJJGO || hCMEGELGGDA.KHJNDMJFLDB)
			{
				continue;
			}
			NADMNCBJEIP.Add(hCMEGELGGDA);
			if ((nKHLABCOKNA.HNOBDDMAMNP.IGPFKLFJLLB & 0x10) != 0)
			{
				continue;
			}
			GameObject gameObject3 = null;
			if (hCMEGELGGDA.HPMLIOLJFFH == StageSide.Player1)
			{
				if (BKBPLICODHI.Count == 0)
				{
					gameObject3 = (GameObject)Singleton<JIHMNDGPNMF>.Instance.ADJKJMFNNEE("GridSfx/NormalAttackGrid");
					gameObject3.transform.SetParent(Singleton<BACPBJAAMDE>.Instance.JKGHCGJAIDE);
					JAELLFICMFG.Add(gameObject3);
					gameObject3.SetActive(value: true);
				}
				else
				{
					gameObject3 = BKBPLICODHI.get_Item(BKBPLICODHI.Count - 1);
					JAELLFICMFG.Add(gameObject3);
					BKBPLICODHI.RemoveAt(BKBPLICODHI.Count - 1);
					gameObject3.SetActive(value: true);
				}
			}
			else if (PPMKCMACPMN.Count == 0)
			{
				gameObject3 = (GameObject)Singleton<JIHMNDGPNMF>.Instance.ADJKJMFNNEE("GridSfx/EnemyAttackGrid");
				gameObject3.transform.SetParent(Singleton<BACPBJAAMDE>.Instance.JKGHCGJAIDE);
				DOKDCEOKAEH.Add(gameObject3);
				gameObject3.SetActive(value: true);
			}
			else
			{
				gameObject3 = PPMKCMACPMN.get_Item(PPMKCMACPMN.Count - 1);
				DOKDCEOKAEH.Add(gameObject3);
				PPMKCMACPMN.RemoveAt(PPMKCMACPMN.Count - 1);
				gameObject3.SetActive(value: true);
			}
			gameObject3.transform.localEulerAngles = new Vector3(270f, 0f, 0f);
			gameObject3.transform.position = hCMEGELGGDA.HCPKAHOHHNO.DNDDFBCEICN + new Vector3(0f, 0.1f, 0f);
			gameObject3.transform.parent = PLAAFOOEJAF.transform;
		}
	}

	private void DMPPMEHAFGE()
	{
		LFPPIPOANDF.MGHDDJJGMBG("_OutWallDir", (GFKBKBMMPCO.BCAIJOKJOAN == BCAIJOKJOAN.kOutLeft || GFKBKBMMPCO.BCAIJOKJOAN == BCAIJOKJOAN.kStandLeft) ? 1 : 2);
		OGAHJJLDFAI.NHPOFICHDFB(OGAHJJLDFAI.NJMJLBIKAMD() ? GFKBKBMMPCO.GLIINMBDFHA : null);
		LFPPIPOANDF.CIAEDPEJOJI("OutWallEnd");
	}

	private void LAKKCNEPMNI()
	{
		bool dJHJGLKFJNF = GFKBKBMMPCO.BCAIJOKJOAN == BCAIJOKJOAN.kOutLeft || GFKBKBMMPCO.BCAIJOKJOAN == BCAIJOKJOAN.kOutRight;
		bool kLHEPILPGDE = GFKBKBMMPCO.JJPDIFGCGDP.LLECENAFMBE.JNJPFNCPPEP.OMJJNPEFEEO(GFKBKBMMPCO.GIHKAGKCKEL.BHHDFGNPJGE.GPNEDNDNELJ);
		int cECHBIBLHJB = GFKBKBMMPCO.JJPDIFGCGDP.LLECENAFMBE.FOJAPDMNOAP;
		int num = 0;
		List<int> list = GFKBKBMMPCO.JJPDIFGCGDP.IEGDPHANAFN;
		num = ((list == null || list.Count <= 0) ? 1 : GFKBKBMMPCO.JJPDIFGCGDP.IEGDPHANAFN.get_Item(0));
		HKJCODMELDP.PIOFOJOIFEB fJOHFBDLKDH = new HKJCODMELDP.PIOFOJOIFEB
		{
			JILALONNJLE = JOPHHGNACBO,
			BCAIJOKJOAN = GFKBKBMMPCO.BCAIJOKJOAN,
			POKJCIPCKFO = GFKBKBMMPCO.FMCEBPEEMEE,
			DJHJGLKFJNF = dJHJGLKFJNF,
			KLHEPILPGDE = kLHEPILPGDE,
			KGNKCJJPFLB = LIEGLMLPEIJ,
			FEBPCKKCJFN = GFKBKBMMPCO.EAGDOBAAMHM,
			OHJKGHHMONE = (GFKBKBMMPCO.JJPDIFGCGDP.LLECENAFMBE.AMIFEELGCLH != GPHJIJCPCJP.eRoll && !FKMFKJHEBJL.LAMGAPAFOLM(cECHBIBLHJB)),
			NJKOCBDBFND = GFKBKBMMPCO.JJPDIFGCGDP.LLECENAFMBE.OLGAMPAGFCE,
			FCHCMHMHPPJ = GFKBKBMMPCO.JJPDIFGCGDP.LLECENAFMBE.FCHCMHMHPPJ,
			NFDLMEPOJMO = GFKBKBMMPCO.NFDLMEPOJMO,
			NAMLFGPIBPA = GFKBKBMMPCO.JJPDIFGCGDP.NAMLFGPIBPA,
			IEGDPHANAFN = num,
			JDOPGAGHHKH = GFKBKBMMPCO.JJPDIFGCGDP.JDOPGAGHHKH,
			PHGHEEJELJL = GFKBKBMMPCO.PHGHEEJELJL
		};
		ANDEKDPPPDG.Add(new HKJCODMELDP(fJOHFBDLKDH));
		ANDEKDPPPDG.Add(new FBCOBJNPCFJ(GFKBKBMMPCO));
		if (GFKBKBMMPCO.HLLPPNNGJNO)
		{
			ANDEKDPPPDG.Add(new FNFGMDFBECO());
		}
		else if (GFKBKBMMPCO.CGNCFLKNPMA > 0 && !Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.EPNMLFLMPJF(GFKBKBMMPCO.CGNCFLKNPMA).JEMOHMDKCNI.PMMBBFKOCED)
		{
			ANDEKDPPPDG.Add(new PBFBCLDHPNC(GFKBKBMMPCO.CGNCFLKNPMA));
		}
	}

	protected T CCJCPBPHIMO<T>() where T : class, IGKPLGMPOJP
	{
		foreach (IGKPLGMPOJP item in ANDEKDPPPDG)
		{
			if (item is T result)
			{
				return result;
			}
		}
		return null;
	}

	public void EPNPEAOKNIM(DNJBEJGCEKM IHIJNGMLPPK)
	{
		ENCNFDNCNNN eNCNFDNCNNN = OGAHJJLDFAI.JILALONNJLE;
		Vector3 vector = GFKBKBMMPCO.JJPDIFGCGDP.LLECENAFMBE.JNJPFNCPPEP.BLHBGEOOKFB();
		_ = GFKBKBMMPCO.JJPDIFGCGDP.EIEELJCBMID;
		Vector3 vector2 = eNCNFDNCNNN.BMPKMJAHGJB;
		if (GFKBKBMMPCO.JJPDIFGCGDP.LLECENAFMBE.HNOBDDMAMNP.IJIKJPIEEGG == BNHJPKNHGOC.Roll && GFKBKBMMPCO.JJPDIFGCGDP.LLECENAFMBE.AFIGIANPFFD != 0 && GFKBKBMMPCO.JJPDIFGCGDP.LLECENAFMBE.CPKAEMIMMKK.Any())
		{
			vector = GFKBKBMMPCO.JJPDIFGCGDP.LLECENAFMBE.CPKAEMIMMKK.First().BLHBGEOOKFB();
			vector2 = Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.JINMJKMEGOE.EFNOKNLJFLE(GFKBKBMMPCO.JJPDIFGCGDP.LLECENAFMBE.AFIGIANPFFD).DNDDFBCEICN;
		}
		LIEGLMLPEIJ = vector - vector2;
		LIEGLMLPEIJ.y = 0f;
		if (LIEGLMLPEIJ.magnitude < 0.8f)
		{
			LIEGLMLPEIJ = eNCNFDNCNNN.KEDKDBNFCJF;
		}
		foreach (IGKPLGMPOJP item in ANDEKDPPPDG)
		{
			if (item is HKJCODMELDP hKJCODMELDP)
			{
				hKJCODMELDP.KGNKCJJPFLB = LIEGLMLPEIJ;
			}
		}
	}

	private void BHDKIKGPCMP(List<GameObject> KGNMBIOBCLO, NKHLABCOKNA PAICNDDONKG, NCNLJOAEJGK OEKBDIEELED, Transform NMMILDIJDLE, ref List<uint> PLDNADKNAIA)
	{
		HOOKCBGHHLC hOOKCBGHHLC = PAICNDDONKG.HNOBDDMAMNP;
		PLDNADKNAIA.Clear();
		List<NCNLJOAEJGK> PLDNADKNAIA2 = global::CBJBMMNFNCJ<List<NCNLJOAEJGK>>.BPNNBLKPKGL();
		PLDNADKNAIA2.Clear();
		int pFNPEEJGDCC = GFKBKBMMPCO.JJPDIFGCGDP.LLECENAFMBE.BNFMIPDHKBK;
		PJMCJFAEDFP pJMCJFAEDFP = Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.JINMJKMEGOE.HEKPCLACADD(pFNPEEJGDCC);
		float iMBDBDFDNLH = GLOHNDDICHG.JMMDHFCPKEK(Vector3.forward, OEOECJDKKGM.ECODGCKNFCL(PAICNDDONKG.ADAMADEHEIE) - OEOECJDKKGM.ECODGCKNFCL(PAICNDDONKG.FJEGIIJKDDE));
		CNCNIMPHOAM.ELAEOKOONPP(pJMCJFAEDFP, OEKBDIEELED, fix64.MEKONCAOKFG(iMBDBDFDNLH), hOOKCBGHHLC.EFCKECFGBJO, ref PLDNADKNAIA2, (int)hOOKCBGHHLC.ANJJMECMLCM, null, (CNCNIMPHOAM.KIODIPANMDI?)null);
		HFHPGDOKJOH hFHPGDOKJOH = Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.LPKIKJLHIMG;
		foreach (NCNLJOAEJGK item in PLDNADKNAIA2)
		{
			if (pJMCJFAEDFP.BJLHJLFKMMM(item))
			{
				GameObject gameObject = hFHPGDOKJOH.AKDOHIKDENN();
				if (NMMILDIJDLE != null)
				{
					gameObject.transform.parent = NMMILDIJDLE;
					KGNMBIOBCLO.Add(gameObject);
				}
				gameObject.transform.localScale = 1.8f * Vector3.one;
				gameObject.transform.position = item.DNDDFBCEICN;
				gameObject.GetComponent<MeshRenderer>().material.SetColor("_TintColor", Color.red);
				PLDNADKNAIA.Add(item.GPNEDNDNELJ);
			}
		}
		PLDNADKNAIA2.Clear();
		global::CBJBMMNFNCJ<List<NCNLJOAEJGK>>.ReleaseGlobal(PLDNADKNAIA2);
	}

	[IteratorStateMachine(typeof(MENIMLALIBO))]
	private IEnumerator AFENMJKEMII()
	{
		//yield-return decompiler failed: Could not find currentField
		return new MENIMLALIBO(0)
		{
			_003C_003E4__this = this
		};
	}

	private void NIJCKENBIHJ()
	{
		GFKBKBMMPCO.JJPDIFGCGDP.GCOIBHGFMOC();
		foreach (IGKPLGMPOJP item in ANDEKDPPPDG)
		{
			item.CBBMKKMGCCE();
		}
		ANDEKDPPPDG.Clear();
		CCFAOBDGDKL.Clear();
		NADMNCBJEIP.Clear();
		NLEHKAAINHM?.NIJCKENBIHJ();
		for (int num = JAELLFICMFG.Count - 1; num >= 0; num--)
		{
			GameObject bJNGHCLFJAL = JAELLFICMFG.get_Item(num);
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(bJNGHCLFJAL);
		}
		JAELLFICMFG.Clear();
		for (int num2 = BKBPLICODHI.Count - 1; num2 >= 0; num2--)
		{
			GameObject bJNGHCLFJAL2 = BKBPLICODHI.get_Item(num2);
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(bJNGHCLFJAL2);
		}
		BKBPLICODHI.Clear();
		for (int num3 = DOKDCEOKAEH.Count - 1; num3 >= 0; num3--)
		{
			GameObject bJNGHCLFJAL3 = DOKDCEOKAEH.get_Item(num3);
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(bJNGHCLFJAL3);
		}
		DOKDCEOKAEH.Clear();
		for (int num4 = PPMKCMACPMN.Count - 1; num4 >= 0; num4--)
		{
			GameObject bJNGHCLFJAL4 = PPMKCMACPMN.get_Item(num4);
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(bJNGHCLFJAL4);
		}
		PPMKCMACPMN.Clear();
		Singleton<MessageSystemEx>.Instance.RemoveListener(545u, ICAIDGDKIGH);
		Singleton<MessageSystemEx>.Instance.RemoveListener(712u, EPNPEAOKNIM);
	}

	protected override void CPBMNOHGBKN()
	{
		if (GFKBKBMMPCO.JJPDIFGCGDP != null && GFKBKBMMPCO.JJPDIFGCGDP.LLECENAFMBE.HNOBDDMAMNP.MIGCFPLDOCP)
		{
			Singleton<OGNDAJIEOHA>.Instance.NJFDMCHBFHK = false;
		}
		LEJAAABGPII();
		NIJCKENBIHJ();
		Singleton<OGNDAJIEOHA>.Instance.KGNGEJIKNCI.Remove(OGAHJJLDFAI.GPNEDNDNELJ);
		Singleton<MessageSystemEx>.Instance.SendMessage(41u, OGAHJJLDFAI, GFKBKBMMPCO);
	}

	public void CNNAEGAMEMN(bool ECACABAAFDJ)
	{
		NKHLABCOKNA nKHLABCOKNA = GFKBKBMMPCO.JJPDIFGCGDP.LLECENAFMBE;
		if (nKHLABCOKNA == null || nKHLABCOKNA.HNOBDDMAMNP.NDGCIJLPDHM == 10000 || (!ECACABAAFDJ && !NLEHKAAINHM.CNPDGLLDIGD))
		{
			return;
		}
		GEDOJPFMCMG gEDOJPFMCMG = Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.FCEHIPINJJN(nKHLABCOKNA.OLGAMPAGFCE);
		HFJGCOAAHHK dataById = LKPKEOCIFAI.MJJMACOEBCN.GetDataById(gEDOJPFMCMG.MCGAGLHLLPG, ignoreEmpty: true);
		if ((dataById != null && gEDOJPFMCMG is BALGKLDJEIK && !dataById.BKHMLMMENPG) || !(Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.PICEMFNAOGB(nKHLABCOKNA.OLGAMPAGFCE) is GEDOJPFMCMG gEDOJPFMCMG2))
		{
			return;
		}
		if (ECACABAAFDJ)
		{
			NADMNCBJEIP.Clear();
			IHLOLPCEDHP.Clear();
			NLEHKAAINHM?.BPOGLMLNLPD(gEDOJPFMCMG2);
			NLEHKAAINHM?.GHOAJALKEBJ(IMBDBDFDNLH: true);
			foreach (HBLOAPNMMHD item in nKHLABCOKNA.GADMABPMALH.NBCBCLEGCAN())
			{
				if (!item.PMNBAHFIOLA())
				{
					continue;
				}
				GEDOJPFMCMG gEDOJPFMCMG3 = Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.FCEHIPINJJN(item.GPNEDNDNELJ);
				if (gEDOJPFMCMG3 != null)
				{
					NADMNCBJEIP.Add(gEDOJPFMCMG3);
					if (!IHLOLPCEDHP.ContainsKey(gEDOJPFMCMG3.GPNEDNDNELJ) && Singleton<OGNDAJIEOHA>.Instance.KGDOBEAFEIE == null)
					{
						IHLOLPCEDHP.Add(gEDOJPFMCMG3.GPNEDNDNELJ, CNCNIMPHOAM.AHOMGOLBIJJ(Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM, gEDOJPFMCMG2, gEDOJPFMCMG3, nKHLABCOKNA.HNOBDDMAMNP.BJHIGAPDGBP));
					}
				}
			}
			foreach (JAJPAGIEILM item2 in nKHLABCOKNA.ALBEAGNEHHG)
			{
				foreach (HBLOAPNMMHD item3 in item2.NBCBCLEGCAN())
				{
					if (!item3.PMNBAHFIOLA())
					{
						continue;
					}
					GEDOJPFMCMG gEDOJPFMCMG4 = Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.FCEHIPINJJN(item3.GPNEDNDNELJ);
					if (gEDOJPFMCMG4 != null)
					{
						NADMNCBJEIP.Add(gEDOJPFMCMG4);
						if (!IHLOLPCEDHP.ContainsKey(gEDOJPFMCMG4.GPNEDNDNELJ) && Singleton<OGNDAJIEOHA>.Instance.KGDOBEAFEIE == null)
						{
							IHLOLPCEDHP.Add(gEDOJPFMCMG4.GPNEDNDNELJ, CNCNIMPHOAM.AHOMGOLBIJJ(Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM, gEDOJPFMCMG2, gEDOJPFMCMG4, nKHLABCOKNA.HNOBDDMAMNP.BJHIGAPDGBP));
						}
					}
				}
			}
			if (Singleton<OGNDAJIEOHA>.Instance.KGDOBEAFEIE != null)
			{
				BHJKFCLIGPC bHJKFCLIGPC = Singleton<OGNDAJIEOHA>.Instance.KGDOBEAFEIE;
				Dictionary<long, LGKCHFJHBCM> dictionary = global::CBJBMMNFNCJ<Dictionary<long, LGKCHFJHBCM>>.BPNNBLKPKGL();
				bHJKFCLIGPC.FMBIAADNHFC(dictionary);
				foreach (KeyValuePair<long, LGKCHFJHBCM> item4 in dictionary)
				{
					LGKCHFJHBCM value = item4.Value;
					if (IHLOLPCEDHP.ContainsKey(item4.Key))
					{
						int num = IHLOLPCEDHP.get_Item(item4.Key);
						IHLOLPCEDHP.set_Item(item4.Key, (num == 0) ? value.BGNGHDPGLFL : num);
					}
					else
					{
						IHLOLPCEDHP.Add(item4.Key, value.BGNGHDPGLFL);
					}
				}
				global::CBJBMMNFNCJ<Dictionary<long, LGKCHFJHBCM>>.ReleaseGlobal(dictionary);
			}
			NLEHKAAINHM?.NNOHDDPNKEF(NADMNCBJEIP);
			NLEHKAAINHM?.BKBKNAAOGCN(IHLOLPCEDHP);
			NLEHKAAINHM?.DMHFIEBOGAL(nKHLABCOKNA.KGAPNBNMOLH);
			if (NADMNCBJEIP.Count != 0)
			{
				Singleton<MessageSystemEx>.Instance.SendMessage(101103u, gEDOJPFMCMG2, NLEHKAAINHM);
			}
		}
		else if (NADMNCBJEIP.Count != 0)
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(101104u, gEDOJPFMCMG2, NLEHKAAINHM);
		}
	}

	private void ICAIDGDKIGH(DNJBEJGCEKM IHIJNGMLPPK)
	{
		ELAPDEDAMPL obj = GFKBKBMMPCO.GHLHMEDANLJ as ELAPDEDAMPL;
		if (obj != null && obj.LDFLGEGOBLD?.BJHCINKIEBB.LBHJEBLOOKP == true)
		{
			return;
		}
		GEDOJPFMCMG gEDOJPFMCMG = IHIJNGMLPPK.JOKJKBCBJAG("SkillAttacker") as GEDOJPFMCMG;
		if (gEDOJPFMCMG.GPNEDNDNELJ != GFKBKBMMPCO.GIHKAGKCKEL.GPNEDNDNELJ && (!(gEDOJPFMCMG is OAPGPFCGHPA value) || !(GFKBKBMMPCO.GIHKAGKCKEL is JLHMKBPLDGB jLHMKBPLDGB) || !jLHMKBPLDGB.BONNJGHCNBD.Contains(value)))
		{
			return;
		}
		DNJBEJGCEKM dNJBEJGCEKM = DNJBEJGCEKM.CPHAJOBJLKL((uint)IHIJNGMLPPK.JOKJKBCBJAG("TargetSkillCameraEvent"), IHIJNGMLPPK);
		dNJBEJGCEKM.HPBNKJPDKIC("SkillOutCoverState", (object)GFKBKBMMPCO.BCAIJOKJOAN);
		List<long> list = new List<long>(GFKBKBMMPCO.IPEFPLGEMII.Count);
		List<HBLOAPNMMHD> list2 = new List<HBLOAPNMMHD>(GFKBKBMMPCO.IPEFPLGEMII.Count * 2);
		foreach (NKHLABCOKNA item in GFKBKBMMPCO.IPEFPLGEMII)
		{
			GEDOJPFMCMG gEDOJPFMCMG2 = Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.FCEHIPINJJN(item.OLGAMPAGFCE);
			if (gEDOJPFMCMG2 != null)
			{
				list.Add(item.OLGAMPAGFCE);
				list2.Add(new HBLOAPNMMHD(gEDOJPFMCMG2.GPNEDNDNELJ, KJJGJOKJEMG.eRole));
				list2.AddRange(item.GADMABPMALH.NBCBCLEGCAN());
			}
		}
		if ((bool)IHIJNGMLPPK.JOKJKBCBJAG("ModifyAttackerByBattleObject"))
		{
			NKHLABCOKNA nKHLABCOKNA = GFKBKBMMPCO.JJPDIFGCGDP.LLECENAFMBE;
			if (nKHLABCOKNA != null && FKMFKJHEBJL.LAMGAPAFOLM(nKHLABCOKNA.FOJAPDMNOAP))
			{
				GEDOJPFMCMG gEDOJPFMCMG3 = Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.FCEHIPINJJN(nKHLABCOKNA.FCHCMHMHPPJ);
				if (gEDOJPFMCMG3 == null)
				{
					NKPCJIMOOLG.HCACLDKOOCC($"找不到战斗物件 buffId:{nKHLABCOKNA.FOJAPDMNOAP}");
				}
				else
				{
					dNJBEJGCEKM.HPBNKJPDKIC("SkillAttacker", (object)gEDOJPFMCMG3);
				}
			}
		}
		dNJBEJGCEKM.HPBNKJPDKIC("SkillCameraBatch", (object)list);
		dNJBEJGCEKM.HPBNKJPDKIC("SkillCameraBatchTargets", (object)list2);
		dNJBEJGCEKM.HPBNKJPDKIC("ForceCompatibleMode", (object)GFKBKBMMPCO.GPPEAKFEKBB);
		dNJBEJGCEKM.LOICCCNFFCA();
	}

	protected override void HPEMFOAJBLD()
	{
		base.HPEMFOAJBLD();
		foreach (IGKPLGMPOJP item in ANDEKDPPPDG)
		{
			item.Update();
		}
		GFKBKBMMPCO.JJPDIFGCGDP.Update(Time.deltaTime, Time.unscaledTime);
	}

	public override void KBIEPEIGKDF()
	{
		base.KBIEPEIGKDF();
		foreach (IGKPLGMPOJP item in ANDEKDPPPDG)
		{
			item.KBIEPEIGKDF();
		}
	}

	public void EJFLNJNLDIE()
	{
		for (int num = JAELLFICMFG.Count - 1; num >= 0; num--)
		{
			JAELLFICMFG.get_Item(num).SetActive(value: false);
			BKBPLICODHI.Add(JAELLFICMFG.get_Item(num));
			JAELLFICMFG.RemoveAt(num);
		}
		for (int num2 = DOKDCEOKAEH.Count - 1; num2 >= 0; num2--)
		{
			DOKDCEOKAEH.get_Item(num2).SetActive(value: false);
			PPMKCMACPMN.Add(DOKDCEOKAEH.get_Item(num2));
			DOKDCEOKAEH.RemoveAt(num2);
		}
	}

	public override void PGOBNPCMNHA()
	{
		base.PGOBNPCMNHA();
		NIJCKENBIHJ();
		EJFLNJNLDIE();
		IANPLPKOKNL();
		FBEBMCGNPJG fBEBMCGNPJG = (GFKBKBMMPCO.GHLHMEDANLJ as ELAPDEDAMPL)?.LDFLGEGOBLD;
		if (fBEBMCGNPJG != null && fBEBMCGNPJG.BJHCINKIEBB.LBHJEBLOOKP)
		{
			Singleton<OGNDAJIEOHA>.Instance.KGNGEJIKNCI.Remove(OGAHJJLDFAI.GPNEDNDNELJ);
		}
	}
}
