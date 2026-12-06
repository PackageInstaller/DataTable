using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using CommonFrameWork;
using LogEngine;
using UnityEngine;

public class GKOADLMBFME : ECGDKMJNLOP, KHGLMFEDMKD, MLOCLDHOPAO, DDDODHLADEK
{
	public enum AFMNHHPKPNN
	{
		Gun,
		Projectile,
		Skill,
		SkillSelf
	}

	internal sealed class IECAOHANCMF : NLCEEFABNJI
	{
		public void Update(JGKDGILDCHL JDNMKPCKAOB, float PHLIBECGKMO)
		{
			GKOADLMBFME gKOADLMBFME = JDNMKPCKAOB.GIHKAGKCKEL;
			if (LBKIEKEGODH.KAKGOBDGHCI() && gKOADLMBFME.JBLHBAIMEIP == AFMNHHPKPNN.Gun)
			{
				JDNMKPCKAOB.DFAMKFJHJPN = Mathf.Max(0f, JDNMKPCKAOB.DFAMKFJHJPN - PHLIBECGKMO);
				if (JDNMKPCKAOB.DFAMKFJHJPN > 0f && gKOADLMBFME.FMANMANFEJL())
				{
					gKOADLMBFME.IDFDBHGFFID.JODINOIJJAI();
				}
			}
			if (!gKOADLMBFME.LNGFNOODJNE.NFHDIHDLEGL(out gKOADLMBFME.JALIIFFOLJB, PHLIBECGKMO))
			{
				gKOADLMBFME.NEHKBPPCPOF(gKOADLMBFME.JALIIFFOLJB);
			}
			JDNMKPCKAOB.MHHPGBNNEKJ = gKOADLMBFME.JALIIFFOLJB;
			JDNMKPCKAOB.KCKIDBPCFFC.MFNIMLPMJMJ = gKOADLMBFME.JALIIFFOLJB;
			JDNMKPCKAOB.ENFOBGKFGID = (gKOADLMBFME.JALIIFFOLJB - gKOADLMBFME.FCNHELEDFFF / 2f).normalized;
		}

		public IECAOHANCMF()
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

	internal sealed class BADHBDPIBOE : NLCEEFABNJI
	{
		public void Update(JGKDGILDCHL JDNMKPCKAOB, float PHLIBECGKMO)
		{
			GKOADLMBFME gKOADLMBFME = JDNMKPCKAOB.GIHKAGKCKEL;
			if (gKOADLMBFME.AAPKBMODFOP && (gKOADLMBFME.JALIIFFOLJB - gKOADLMBFME.CEGHFBOKLJK).sqrMagnitude > 25f && JDNMKPCKAOB.OFDFKEHDBCL)
			{
				Vector2 vector = gKOADLMBFME.JALIIFFOLJB - gKOADLMBFME.CEGHFBOKLJK;
				Vector2 vector2 = gKOADLMBFME.CEGHFBOKLJK + JDNMKPCKAOB.HKIFIDMOGKL + vector;
				JDNMKPCKAOB.KCKIDBPCFFC.MFNIMLPMJMJ = vector2;
				gKOADLMBFME.JALIIFFOLJB = vector2;
				gKOADLMBFME.LNGFNOODJNE?.IBMGHJNFBEJ(gKOADLMBFME.JALIIFFOLJB);
				if (JDNMKPCKAOB.CMKHMPDPHPP)
				{
					JDNMKPCKAOB.HHLCIFABFOM = Vector2.zero;
					JDNMKPCKAOB.HKIFIDMOGKL = Vector2.zero;
				}
				else
				{
					JDNMKPCKAOB.HHLCIFABFOM -= JDNMKPCKAOB.HKIFIDMOGKL;
					JDNMKPCKAOB.HKIFIDMOGKL = Vector2.zero;
				}
			}
		}

		public BADHBDPIBOE()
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

	internal sealed class BJLIHOGFKLN : NLCEEFABNJI
	{
		public void Update(JGKDGILDCHL JDNMKPCKAOB, float PHLIBECGKMO)
		{
			GKOADLMBFME gKOADLMBFME = JDNMKPCKAOB.GIHKAGKCKEL;
			if (!DMAIBPDOCDD.LCCKJLDEKND.PGOIGIPOGLB)
			{
				gKOADLMBFME.MNAKDKPBOME();
				return;
			}
			gKOADLMBFME.BBNAAHEPDAL();
			HGIGBHJJKPH(JDNMKPCKAOB, PHLIBECGKMO);
			JDNMKPCKAOB.ENFOBGKFGID = (gKOADLMBFME.JALIIFFOLJB - gKOADLMBFME.FCNHELEDFFF / 2f).normalized;
		}

		private void HGIGBHJJKPH(JGKDGILDCHL JDNMKPCKAOB, float PHLIBECGKMO)
		{
			JDNMKPCKAOB.HIBOPCFEJPH = Mathf.Max(0f, JDNMKPCKAOB.HIBOPCFEJPH - PHLIBECGKMO);
			bool flag = Singleton<MHJIIPMGNOD>.Instance.MGPELAKFHJD(56u) == 19;
			if (!flag)
			{
				JDNMKPCKAOB.LFANJABLAFB = false;
				JDNMKPCKAOB.DFAMKFJHJPN = 0f;
				JDNMKPCKAOB.HIBOPCFEJPH = 0f;
			}
			if (!JDNMKPCKAOB.JOFJAIEFNOB)
			{
				JDNMKPCKAOB.OLKHINAJNAP = Mathf.Max(0f, JDNMKPCKAOB.OLKHINAJNAP - PHLIBECGKMO);
				if (JDNMKPCKAOB.OLKHINAJNAP <= 0f && !JDNMKPCKAOB.GIHKAGKCKEL.FMANMANFEJL())
				{
					JDNMKPCKAOB.AIJNKJKHBNM = null;
					JDNMKPCKAOB.LFANJABLAFB = false;
					JDNMKPCKAOB.DFAMKFJHJPN = 0f;
					JDNMKPCKAOB.HIBOPCFEJPH = 0f;
					return;
				}
			}
			LPJAHLFOKKI lPJAHLFOKKI = JDNMKPCKAOB.GIHKAGKCKEL.IDFDBHGFFID;
			float num = (float)Screen.height * NOPECNBKLGJ.IMEHFOJFKKB.FMAHNEGEAFH;
			if (JDNMKPCKAOB.HIBOPCFEJPH > 0f || (!JDNMKPCKAOB.JOFJAIEFNOB && !JDNMKPCKAOB.GIHKAGKCKEL.FMANMANFEJL() && lPJAHLFOKKI.DODMLHDFPMJ && lPJAHLFOKKI.LPPLBFNMPFE < num))
			{
				return;
			}
			Camera camera = DMAIBPDOCDD.GOCAFCKIFMO.BABHLDFLEFC;
			if (camera == null)
			{
				return;
			}
			GKOADLMBFME gKOADLMBFME = JDNMKPCKAOB.GIHKAGKCKEL;
			NOIBENINIII nOIBENINIII = JDNMKPCKAOB.AIJNKJKHBNM;
			Vector3 OKEJNPGHLKM = Vector3.zero;
			Vector3 CKGHCEKCCJG = Vector3.zero;
			bool flag2 = nOIBENINIII != null && !nOIBENINIII.OOKDOHDEFMC && nOIBENINIII.MNBPAODDDJG != null && nOIBENINIII.MNBPAODDDJG.AEDJMLFFOEH != null && IMDCAJAMPMP(camera, nOIBENINIII, out OKEJNPGHLKM, out CKGHCEKCCJG);
			Vector2 lhs = lPJAHLFOKKI.EHBEDJCDHMO;
			bool flag3 = lPJAHLFOKKI.DODMLHDFPMJ && lPJAHLFOKKI.LPPLBFNMPFE > num;
			if (flag && lhs.sqrMagnitude > 0f && (flag3 & flag2) && JDNMKPCKAOB.DFAMKFJHJPN <= 0f && Vector2.Dot(lhs, KOHMHMGJKCC(JDNMKPCKAOB, camera, OKEJNPGHLKM, CKGHCEKCCJG) - gKOADLMBFME.JALIIFFOLJB) < 0f)
			{
				JDNMKPCKAOB.AIJNKJKHBNM = null;
				nOIBENINIII = null;
				flag2 = false;
				JDNMKPCKAOB.LFANJABLAFB = true;
				JDNMKPCKAOB.DFAMKFJHJPN = 0f;
				JDNMKPCKAOB.HIBOPCFEJPH = Mathf.Max(0f, NOPECNBKLGJ.IMEHFOJFKKB.OKGNNBFONLB);
				if (JDNMKPCKAOB.HIBOPCFEJPH > 0f)
				{
					return;
				}
			}
			if (!flag2 && (JDNMKPCKAOB.JOFJAIEFNOB || JDNMKPCKAOB.LFANJABLAFB))
			{
				gKOADLMBFME.CMFCHAMIFOE(JDNMKPCKAOB.JOFJAIEFNOB);
				nOIBENINIII = JDNMKPCKAOB.AIJNKJKHBNM;
				flag2 = nOIBENINIII != null && IMDCAJAMPMP(camera, nOIBENINIII, out OKEJNPGHLKM, out CKGHCEKCCJG);
			}
			if (!flag2)
			{
				if (IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.AimTurnProbe))
				{
					LoggerHelper.Info(IHJGOENKPHH() + $" stage=magnet drop=targetUnavailable tgt={MHFCLMFCJOI(nOIBENINIII)} dead={nOIBENINIII?.OOKDOHDEFMC}");
				}
				if (!JDNMKPCKAOB.JOFJAIEFNOB)
				{
					JDNMKPCKAOB.LFANJABLAFB = false;
				}
				JDNMKPCKAOB.AIJNKJKHBNM = null;
				JDNMKPCKAOB.DFAMKFJHJPN = 0f;
				JDNMKPCKAOB.HIBOPCFEJPH = 0f;
				JDNMKPCKAOB.OLKHINAJNAP = 0f;
				return;
			}
			Vector2 vector = KOHMHMGJKCC(JDNMKPCKAOB, camera, OKEJNPGHLKM, CKGHCEKCCJG);
			bool flag4 = (vector - gKOADLMBFME.JALIIFFOLJB).magnitude > 0.0001f;
			Vector2 vector2 = NOFIGMHOMCK(gKOADLMBFME.JALIIFFOLJB, vector, PHLIBECGKMO);
			if (IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.AimTurnProbe))
			{
				Vector3 gLMFLEDLPEK = nOIBENINIII.MNBPAODDDJG.AEDJMLFFOEH.position - gKOADLMBFME.KFPGBENBMNM.COAJIAIFHLN.NNIKPDKALCI;
				float magnitude = (vector - gKOADLMBFME.JALIIFFOLJB).magnitude;
				LoggerHelper.Info(IHJGOENKPHH() + " stage=magnet" + $" holding={JDNMKPCKAOB.JOFJAIEFNOB} timer={JDNMKPCKAOB.OLKHINAJNAP:F3} dt={PHLIBECGKMO:F3} tgt={MHFCLMFCJOI(nOIBENINIII)} tgtDistM={new Vector2(gLMFLEDLPEK.x, gLMFLEDLPEK.z).magnitude:F2} tgtDy={gLMFLEDLPEK.y:F2}" + $" tgtBearing={BELLMNDHCFN(gLMFLEDLPEK)} aimScr={IHBJPHGAGGP((Vector2)CKGHCEKCCJG)} aimOnChest={OKEJNPGHLKM == nOIBENINIII.MNBPAODDDJG.AEDJMLFFOEH.position} recoilCur={IHBJPHGAGGP(JDNMKPCKAOB.HKIFIDMOGKL)}" + $" goal={IHBJPHGAGGP(vector)} compPx={((Vector2)CKGHCEKCCJG - vector).magnitude:F0} reloading={gKOADLMBFME.KFPGBENBMNM.HBGBMHBDPGK?.JHALHJAIKAG}" + $" from={IHBJPHGAGGP(gKOADLMBFME.JALIIFFOLJB)} to={IHBJPHGAGGP(vector2)} step={(vector2 - gKOADLMBFME.JALIIFFOLJB).magnitude:F1} distPx={magnitude:F0}" + string.Format(" speedMode={0} moved={1}", (magnitude < NOPECNBKLGJ.IMEHFOJFKKB.POIKIELCIJP) ? "in" : "out", flag4));
			}
			if (flag4)
			{
				gKOADLMBFME.JALIIFFOLJB = vector2;
				JDNMKPCKAOB.KCKIDBPCFFC.MFNIMLPMJMJ = vector2;
				gKOADLMBFME.LNGFNOODJNE?.IBMGHJNFBEJ(gKOADLMBFME.JALIIFFOLJB);
			}
		}

		public BJLIHOGFKLN()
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

	internal sealed class FMBGABLPBHK : NLCEEFABNJI
	{
		public void Update(JGKDGILDCHL JDNMKPCKAOB, float PHLIBECGKMO)
		{
			JDNMKPCKAOB.GIHKAGKCKEL.CEGHFBOKLJK = JDNMKPCKAOB.GIHKAGKCKEL.JALIIFFOLJB;
		}

		public FMBGABLPBHK()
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

	internal sealed class EHIMIJHPHMK : NLCEEFABNJI
	{
		private void PIELLBKHFBJ(JGKDGILDCHL JDNMKPCKAOB, float PHLIBECGKMO)
		{
			if (!JDNMKPCKAOB.OFDFKEHDBCL)
			{
				return;
			}
			NOIBENINIII nOIBENINIII = JDNMKPCKAOB.GIHKAGKCKEL.KFPGBENBMNM;
			float num = (nOIBENINIII.ENGDCHEGLNE.LMAEKFMJLKA ? 1f : ((float)nOIBENINIII.MFIOGNJJLCB.JOKJKBCBJAG(7022) / 1000f));
			float num2 = (nOIBENINIII.ENGDCHEGLNE.LMAEKFMJLKA ? 1f : ((float)nOIBENINIII.MFIOGNJJLCB.JOKJKBCBJAG(7021) / 1000f));
			float num3 = ((float)nOIBENINIII.MFIOGNJJLCB.JOKJKBCBJAG(7025) * num2 + (float)nOIBENINIII.MFIOGNJJLCB.JOKJKBCBJAG(7024) * num) / 2f;
			if (JDNMKPCKAOB.CMKHMPDPHPP)
			{
				float num4 = num3 * (float)nOIBENINIII.MFIOGNJJLCB.JOKJKBCBJAG(7029) / (float)NOPECNBKLGJ.IMEHFOJFKKB.OEOKOIIJHPA * PHLIBECGKMO;
				float magnitude = JDNMKPCKAOB.HHLCIFABFOM.magnitude;
				if (magnitude <= 0f)
				{
					JDNMKPCKAOB.OFDFKEHDBCL = false;
					JDNMKPCKAOB.HHLCIFABFOM = Vector2.zero;
					JDNMKPCKAOB.HKIFIDMOGKL = Vector2.zero;
					return;
				}
				float num5 = num4 / magnitude;
				if (num5 >= 1f)
				{
					JDNMKPCKAOB.OFDFKEHDBCL = false;
					JDNMKPCKAOB.HHLCIFABFOM = Vector2.zero;
					JDNMKPCKAOB.HKIFIDMOGKL = Vector2.zero;
				}
				else
				{
					JDNMKPCKAOB.HHLCIFABFOM = Vector2.Lerp(JDNMKPCKAOB.HHLCIFABFOM, Vector2.zero, num5);
					JDNMKPCKAOB.HKIFIDMOGKL = JDNMKPCKAOB.HHLCIFABFOM;
				}
			}
			else
			{
				float num6 = num3 * (float)nOIBENINIII.MFIOGNJJLCB.JOKJKBCBJAG(7028) / (float)NOPECNBKLGJ.IMEHFOJFKKB.OEOKOIIJHPA * PHLIBECGKMO;
				float magnitude2 = (JDNMKPCKAOB.HHLCIFABFOM - JDNMKPCKAOB.HKIFIDMOGKL).magnitude;
				float num7 = ((magnitude2 > 0f) ? (num6 / magnitude2) : 1f);
				if (num7 >= 1f && !JDNMKPCKAOB.GIHKAGKCKEL.BMGAPCKPIMC())
				{
					JDNMKPCKAOB.CMKHMPDPHPP = true;
					JDNMKPCKAOB.HKIFIDMOGKL = JDNMKPCKAOB.HHLCIFABFOM;
				}
				else
				{
					JDNMKPCKAOB.HKIFIDMOGKL = Vector2.Lerp(JDNMKPCKAOB.HKIFIDMOGKL, JDNMKPCKAOB.HHLCIFABFOM, num7);
				}
			}
		}

		public EHIMIJHPHMK()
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

		public void Update(JGKDGILDCHL JDNMKPCKAOB, float PHLIBECGKMO)
		{
			GKOADLMBFME gKOADLMBFME = JDNMKPCKAOB.GIHKAGKCKEL;
			PIELLBKHFBJ(JDNMKPCKAOB, PHLIBECGKMO);
			Vector2 mHHPGBNNEKJ = gKOADLMBFME.JALIIFFOLJB + JDNMKPCKAOB.HKIFIDMOGKL;
			mHHPGBNNEKJ.x = Mathf.Clamp(mHHPGBNNEKJ.x, 0f, Screen.width);
			mHHPGBNNEKJ.y = Mathf.Clamp(mHHPGBNNEKJ.y, 0f, Screen.height);
			mHHPGBNNEKJ *= gKOADLMBFME.LBIEEGEOJHP;
			JDNMKPCKAOB.MHHPGBNNEKJ = mHHPGBNNEKJ;
		}
	}

	internal sealed class ILMBMDNCJJI : NLCEEFABNJI
	{
		public void Update(JGKDGILDCHL JDNMKPCKAOB, float PHLIBECGKMO)
		{
			GKOADLMBFME gKOADLMBFME = JDNMKPCKAOB.GIHKAGKCKEL;
			gKOADLMBFME.LNGFNOODJNE.HEKBAKDOBKC(gKOADLMBFME.HDONANJCNKN());
			gKOADLMBFME.LNGFNOODJNE.KNBCMBOICEN((uint)gKOADLMBFME.KFPGBENBMNM.MFIOGNJJLCB.JOKJKBCBJAG(7031), (uint)gKOADLMBFME.KFPGBENBMNM.MFIOGNJJLCB.JOKJKBCBJAG(7032));
			gKOADLMBFME.LNGFNOODJNE.FCIHMKJGOLL(gKOADLMBFME.KFPGBENBMNM.HBGBMHBDPGK.JHALHJAIKAG, gKOADLMBFME.KFPGBENBMNM.HBGBMHBDPGK.LJBAELEIPBM);
			gKOADLMBFME.LNGFNOODJNE.GJCLGOGBEKO(gKOADLMBFME.KFPGBENBMNM.LJLGPNJMHOH.EGGGHJBPPBC(MBEJKDHHKPO.ForbiddenAttack));
			gKOADLMBFME.LNGFNOODJNE.FFJJCDJMIDG(!gKOADLMBFME.KFPGBENBMNM.ENGDCHEGLNE.DCIAANEDMHN && !JDNMKPCKAOB.OFDFKEHDBCL && !gKOADLMBFME.KFPGBENBMNM.ENGDCHEGLNE.LMAEKFMJLKA && !gKOADLMBFME.BEKPHOIBKBJ);
		}

		public ILMBMDNCJJI()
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

	internal sealed class APPPLKAIFAA : NLCEEFABNJI
	{
		public void Update(JGKDGILDCHL JDNMKPCKAOB, float PHLIBECGKMO)
		{
			GKOADLMBFME gKOADLMBFME = JDNMKPCKAOB.GIHKAGKCKEL;
			gKOADLMBFME.LNGFNOODJNE.HEKBAKDOBKC(gKOADLMBFME.HDONANJCNKN());
		}

		public APPPLKAIFAA()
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

	internal sealed class KMMGENPHNAK : NLCEEFABNJI
	{
		private static readonly uint[] JKHLPKCICKM = new uint[1] { 8u };

		private static readonly uint[] BABJOBLELOJ = new uint[1] { 1u };

		private static bool MPIPDCCICNC(JGKDGILDCHL JDNMKPCKAOB, Vector2 OPADFCOKLIM, out Ray PFBDLDGDKLI, out Vector3 JGOCIDCGEHC)
		{
			NOIBENINIII nOIBENINIII = JDNMKPCKAOB.GIHKAGKCKEL.KFPGBENBMNM;
			JGOCIDCGEHC = Vector3.zero;
			if (!CILFLPPNKOB(JDNMKPCKAOB, OPADFCOKLIM, out PFBDLDGDKLI))
			{
				return false;
			}
			Transform transform = nOIBENINIII.MNBPAODDDJG.AEDJMLFFOEH;
			Vector3 aNOAOHPBCCI = ((transform != null) ? transform.position : nOIBENINIII.COAJIAIFHLN.NNIKPDKALCI);
			Vector3 nEJOGHFLELD = nOIBENINIII.DIMLPEDMIBI.FMFKPIGFEJD.up;
			Vector3 gPMAJFNPDIC = ((transform != null) ? transform.forward : Vector3.forward);
			if (DHGAJOFIMPD(JDNMKPCKAOB))
			{
				aNOAOHPBCCI = JDNMKPCKAOB.NCGFKKAFEBE;
				nEJOGHFLELD = JDNMKPCKAOB.JNGCPDJCEGP;
				gPMAJFNPDIC = JDNMKPCKAOB.NHLLFMNAGDM;
			}
			JGOCIDCGEHC = NLFHLJHPLAB(PFBDLDGDKLI, nEJOGHFLELD, aNOAOHPBCCI, gPMAJFNPDIC);
			return true;
		}

		private bool BBHDGKJOIKK(JGKDGILDCHL JDNMKPCKAOB, Vector2 ACCPPFCJFKG, ref Vector3 IEELGIJIDAL, bool NKEDDEKGPCA = false)
		{
			NOIBENINIII nOIBENINIII = JDNMKPCKAOB.GIHKAGKCKEL.KFPGBENBMNM;
			List<NOIBENINIII> PLDNADKNAIA = (NKEDDEKGPCA ? JDNMKPCKAOB.KCKIDBPCFFC.IHBBCFGAKCH : JDNMKPCKAOB.CJMNKOPNMGO);
			GNIIDJHGINI gNIIDJHGINI = (NKEDDEKGPCA ? JDNMKPCKAOB.KCKIDBPCFFC.GLDHGAINPAK : JDNMKPCKAOB.FGLJLJKDDML);
			gNIIDJHGINI.BGHNPKBINEE = NKEDDEKGPCA || JDNMKPCKAOB.GIHKAGKCKEL.JBLHBAIMEIP == AFMNHHPKPNN.Gun;
			PLDNADKNAIA.Clear();
			gNIIDJHGINI.FMGBEOFMIDM = nOIBENINIII.COAJIAIFHLN.NNIKPDKALCI;
			gNIIDJHGINI.NLNIOFKGBOH = ACCPPFCJFKG;
			gNIIDJHGINI.EFOFNHDAKPN();
			JDNMKPCKAOB.IDNDCMENDDG.LKOGPJGLDIF(GAOIAFMJJNA.EnemyEntity, ref PLDNADKNAIA, gNIIDJHGINI);
			if (PLDNADKNAIA.Count == 1)
			{
				IEELGIJIDAL = PLDNADKNAIA.get_Item(0).MNBPAODDDJG.AEDJMLFFOEH.position;
				if (!NKEDDEKGPCA)
				{
					JDNMKPCKAOB.CAPPJHCJELF = "search";
				}
				return true;
			}
			if (PLDNADKNAIA.Count > 1)
			{
				float num = float.MaxValue;
				foreach (NOIBENINIII item in PLDNADKNAIA)
				{
					float sqrMagnitude = (item.COAJIAIFHLN.NNIKPDKALCI - nOIBENINIII.COAJIAIFHLN.NNIKPDKALCI).sqrMagnitude;
					if (sqrMagnitude < num)
					{
						num = sqrMagnitude;
						IEELGIJIDAL = item.MNBPAODDDJG.AEDJMLFFOEH.position;
					}
				}
				if (!NKEDDEKGPCA)
				{
					JDNMKPCKAOB.CAPPJHCJELF = "search";
				}
				return true;
			}
			return false;
		}

		private static bool DJLIEEOOFGE(JGKDGILDCHL JDNMKPCKAOB, GBKHGKCNLLH.ICBOBKCDFBF ODKPJDPIGOE, Vector3 JGOCIDCGEHC, Vector3 MAFGBGEHLBJ, bool GNNNDOEBKNB, out GBKHGKCNLLH.MOPJFGBPHHK IEELGIJIDAL, out bool HCAMKFEPJJI, out Vector3 PLBJLNMMDCI)
		{
			ODKPJDPIGOE.LLNFIDOBHCG = MAFGBGEHLBJ * -10f;
			ODKPJDPIGOE.OCIPEFDNGOB = MAFGBGEHLBJ * 10f;
			IEELGIJIDAL = null;
			Debug.DrawLine(JGOCIDCGEHC + ODKPJDPIGOE.LLNFIDOBHCG, JGOCIDCGEHC + ODKPJDPIGOE.OCIPEFDNGOB, Color.cyan);
			HCAMKFEPJJI = JDNMKPCKAOB.HLIPHBIPNJE.LKOKHMGFBLB(ODKPJDPIGOE, JGOCIDCGEHC, Quaternion.identity, ref IEELGIJIDAL, GNNNDOEBKNB ? JKHLPKCICKM : BABJOBLELOJ);
			bool flag = HCAMKFEPJJI && IEELGIJIDAL?.EGPOKHLBGIN != null && !IEELGIJIDAL.EGPOKHLBGIN.OOKDOHDEFMC && (!GNNNDOEBKNB || IEELGIJIDAL.EGPOKHLBGIN.EOOGFICNNAN == GAOIAFMJJNA.EnemyEntity);
			Vector3 vector;
			if (flag)
			{
				vector = (GNNNDOEBKNB ? IEELGIJIDAL.BMPKMJAHGJB : (IEELGIJIDAL.EGPOKHLBGIN.MNBPAODDDJG?.AEDJMLFFOEH?.position ?? IEELGIJIDAL.BMPKMJAHGJB));
			}
			else
			{
				vector = Vector3.zero;
			}
			PLBJLNMMDCI = vector;
			return flag;
		}

		private Vector3 PHPOENDEPJH(JGKDGILDCHL JDNMKPCKAOB, Vector3 HOCCILHDMBC, Vector3 FLCHFMLAKHE)
		{
			if (!CILFLPPNKOB(JDNMKPCKAOB, HOCCILHDMBC, out var PFBDLDGDKLI))
			{
				return JDNMKPCKAOB.AENIELAKGBG;
			}
			if (new Plane(Vector3.up, FLCHFMLAKHE).Raycast(PFBDLDGDKLI, out var enter) && enter > 0f && !float.IsNaN(enter) && !float.IsInfinity(enter))
			{
				return PFBDLDGDKLI.GetPoint(enter);
			}
			return JDNMKPCKAOB.AENIELAKGBG;
		}

		private bool BLHNHIINENH(JGKDGILDCHL JDNMKPCKAOB, ref Vector3 PLBJLNMMDCI)
		{
			JDNMKPCKAOB.KNPLLOCMBHF = DJLIEEOOFGE(JDNMKPCKAOB, JDNMKPCKAOB.JNOHHECMCPE, JDNMKPCKAOB.AENIELAKGBG, JDNMKPCKAOB.JMGNOMDKIBA, GNNNDOEBKNB: false, out var IEELGIJIDAL, out var _, out PLBJLNMMDCI);
			if (JDNMKPCKAOB.KNPLLOCMBHF)
			{
				JDNMKPCKAOB.CAPPJHCJELF = "body";
			}
			if (JDNMKPCKAOB.KNPLLOCMBHF)
			{
				PLBJLNMMDCI = IEELGIJIDAL.EGPOKHLBGIN.MNBPAODDDJG?.AEDJMLFFOEH?.position ?? IEELGIJIDAL.BMPKMJAHGJB;
			}
			else
			{
				PLBJLNMMDCI = Vector3.zero;
			}
			return JDNMKPCKAOB.KNPLLOCMBHF;
		}

		public KMMGENPHNAK()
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

		internal static bool OJPDPHHPDHM(JGKDGILDCHL JDNMKPCKAOB, Vector2 OPADFCOKLIM)
		{
			if (!MPIPDCCICNC(JDNMKPCKAOB, OPADFCOKLIM, out var PFBDLDGDKLI, out var JGOCIDCGEHC))
			{
				return false;
			}
			if (!DJLIEEOOFGE(JDNMKPCKAOB, JDNMKPCKAOB.JNOHHECMCPE, JGOCIDCGEHC, PFBDLDGDKLI.direction, GNNNDOEBKNB: true, out var IEELGIJIDAL, out var HCAMKFEPJJI, out var PLBJLNMMDCI))
			{
				return DJLIEEOOFGE(JDNMKPCKAOB, JDNMKPCKAOB.JNOHHECMCPE, JGOCIDCGEHC, PFBDLDGDKLI.direction, GNNNDOEBKNB: false, out IEELGIJIDAL, out HCAMKFEPJJI, out PLBJLNMMDCI);
			}
			return true;
		}

		private void PNHCLNBEHMM(JGKDGILDCHL JDNMKPCKAOB, float PHLIBECGKMO)
		{
			JGKDGILDCHL.EEHKMDOMBAO kCKIDBPCFFC = JDNMKPCKAOB.KCKIDBPCFFC;
			GKOADLMBFME gKOADLMBFME = JDNMKPCKAOB.GIHKAGKCKEL;
			Vector2 vector = MFCLDPJHJLH(JDNMKPCKAOB);
			if (!DMAIBPDOCDD.GOCAFCKIFMO.ECJDPOIENHE(vector, out var PFBDLDGDKLI))
			{
				return;
			}
			Transform transform = gKOADLMBFME.KFPGBENBMNM.MNBPAODDDJG.AEDJMLFFOEH;
			Vector3 aNOAOHPBCCI = (DHGAJOFIMPD(JDNMKPCKAOB) ? JDNMKPCKAOB.NCGFKKAFEBE : transform.position);
			Vector3 nEJOGHFLELD = (DHGAJOFIMPD(JDNMKPCKAOB) ? JDNMKPCKAOB.JNGCPDJCEGP : gKOADLMBFME.KFPGBENBMNM.DIMLPEDMIBI.FMFKPIGFEJD.up);
			Vector3 vector2 = (DHGAJOFIMPD(JDNMKPCKAOB) ? JDNMKPCKAOB.NHLLFMNAGDM : transform.forward);
			Vector3 vector3 = NLFHLJHPLAB(PFBDLDGDKLI, nEJOGHFLELD, aNOAOHPBCCI, vector2);
			bool flag = DJLIEEOOFGE(JDNMKPCKAOB, kCKIDBPCFFC.OLEACPBGPIB, vector3, PFBDLDGDKLI.direction, GNNNDOEBKNB: true, out var IEELGIJIDAL, out var HCAMKFEPJJI, out var PLBJLNMMDCI);
			bool flag2 = false;
			if (!flag)
			{
				flag2 = DJLIEEOOFGE(JDNMKPCKAOB, kCKIDBPCFFC.OLEACPBGPIB, vector3, PFBDLDGDKLI.direction, GNNNDOEBKNB: false, out IEELGIJIDAL, out HCAMKFEPJJI, out PLBJLNMMDCI);
			}
			kCKIDBPCFFC.GFFBGKHHHMO = ((flag | flag2) ? IEELGIJIDAL.EGPOKHLBGIN : null);
			bool flag3 = (flag | flag2) || BBHDGKJOIKK(JDNMKPCKAOB, (kCKIDBPCFFC.MFNIMLPMJMJ - gKOADLMBFME.FCNHELEDFFF / 2f).normalized, ref PLBJLNMMDCI, NKEDDEKGPCA: true);
			float num = 0f;
			if (flag3)
			{
				Vector3 vector4 = PLBJLNMMDCI - transform.position;
				num = Mathf.Atan2(vector4.y, new Vector2(vector4.x, vector4.z).magnitude);
				if (new Plane(Vector3.up, PLBJLNMMDCI).Raycast(PFBDLDGDKLI, out var enter) && enter > 0f && !float.IsNaN(enter) && !float.IsInfinity(enter))
				{
					vector3 = PFBDLDGDKLI.GetPoint(enter);
				}
			}
			Vector3 vector5 = vector3 - GIEJKHMMEKN(JDNMKPCKAOB);
			vector5.y = 0f;
			float magnitude = new Vector2(vector3.x - aNOAOHPBCCI.x, vector3.z - aNOAOHPBCCI.z).magnitude;
			bool flag4 = magnitude < 0.2f;
			if (!flag4 && LAAJGIMJFAC.KHJMECKLPGG(vector5) && vector5.sqrMagnitude > 1E-10f)
			{
				kCKIDBPCFFC.CHFJPDJNOMC = vector5.normalized;
			}
			else if (!LAAJGIMJFAC.HCDJGOPBEKF(kCKIDBPCFFC.CHFJPDJNOMC))
			{
				kCKIDBPCFFC.CHFJPDJNOMC = Vector3.ProjectOnPlane(vector2, Vector3.up).normalized;
				if (!LAAJGIMJFAC.HCDJGOPBEKF(kCKIDBPCFFC.CHFJPDJNOMC))
				{
					kCKIDBPCFFC.CHFJPDJNOMC = Vector3.forward;
				}
			}
			GBGPNHGAJNN gBGPNHGAJNN = gKOADLMBFME.KFPGBENBMNM.GOOJKACKHMK.NBMIGHOOAMB?.KENGEEAMMAN;
			float num2 = kCKIDBPCFFC.MHNLELMDLHI.NNANHFAGKBI(kCKIDBPCFFC.CHFJPDJNOMC.BEEPFIMPCAO(), gBGPNHGAJNN?.NFNEOAFHFHI ?? 0, gKOADLMBFME.KFPGBENBMNM.HPMHAMDGPII.JMPFMEIHELG.HMJGALHBBFB("TacStateKey"), PHLIBECGKMO);
			Vector3 vector6 = new Vector3(Mathf.Cos(num2 * ((float)Math.PI / 180f)), 0f, Mathf.Sin(num2 * ((float)Math.PI / 180f)));
			kCKIDBPCFFC.NCNGNGHEPCO = kCKIDBPCFFC.CHFJPDJNOMC * Mathf.Abs(Mathf.Cos(num)) + Vector3.up * Mathf.Sin(num);
			kCKIDBPCFFC.NLNIOFKGBOH = vector6 * Mathf.Abs(Mathf.Cos(num)) + Vector3.up * Mathf.Sin(num);
			kCKIDBPCFFC.KKGEHCPMFDC = (flag3 ? new Vector3?(PLBJLNMMDCI) : ((Vector3?)null));
			kCKIDBPCFFC.OJOIHFLKHJF = vector3;
			kCKIDBPCFFC.KHDOHAOPMGH = true;
			kCKIDBPCFFC.JBKOCGAADFA = Time.frameCount;
			if (IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.AimTurnProbe))
			{
				Vector3 vector7 = GIEJKHMMEKN(JDNMKPCKAOB);
				Vector3 gLMFLEDLPEK = PLBJLNMMDCI - vector7;
				float num3 = ((flag3 && new Vector2(gLMFLEDLPEK.x, gLMFLEDLPEK.z).sqrMagnitude > 1E-08f) ? Mathf.DeltaAngle(JJGIDFDPAHO(gLMFLEDLPEK), JJGIDFDPAHO(vector5)) : 0f);
				LoggerHelper.Info(IHJGOENKPHH() + " stage=stable src=" + (flag ? "head" : (flag2 ? "body" : (flag3 ? "search" : "none"))) + " screen=" + IHBJPHGAGGP(vector) + " rayDir=" + IHBJPHGAGGP(PFBDLDGDKLI.direction) + " target=" + (flag3 ? IHBJPHGAGGP(PLBJLNMMDCI) : "-") + " tgtDy=" + (flag3 ? (PLBJLNMMDCI.y - transform.position.y).ToString("F2") : "-") + " tgtHz=" + (flag3 ? new Vector2(PLBJLNMMDCI.x - transform.position.x, PLBJLNMMDCI.z - transform.position.z).magnitude.ToString("F2") : "-") + $" pitch={num * 57.29578f:F1} proj={IHBJPHGAGGP(vector3)} root={IHBJPHGAGGP(vector7)}" + $" inputDist={magnitude:F2} deadzone={flag4} rawYaw={BELLMNDHCFN(vector5)} horizYaw={BELLMNDHCFN(kCKIDBPCFFC.CHFJPDJNOMC)}" + string.Format(" tgtBearing={0} bearingErr={1:F1}", flag3 ? BELLMNDHCFN(gLMFLEDLPEK) : "-", num3) + $" delayedYaw={BELLMNDHCFN(vector6)} delayMs={gBGPNHGAJNN?.NFNEOAFHFHI ?? 0}");
			}
		}

		private static bool CILFLPPNKOB(JGKDGILDCHL JDNMKPCKAOB, Vector2 CKGHCEKCCJG, out Ray PFBDLDGDKLI)
		{
			if (JDNMKPCKAOB.GIHKAGKCKEL.JBLHBAIMEIP != AFMNHHPKPNN.Gun)
			{
				return DHEDFHGPKNK(CKGHCEKCCJG, out PFBDLDGDKLI);
			}
			return DMAIBPDOCDD.GOCAFCKIFMO.ECJDPOIENHE(CKGHCEKCCJG, out PFBDLDGDKLI);
		}

		public void Update(JGKDGILDCHL JDNMKPCKAOB, float PHLIBECGKMO)
		{
			GKOADLMBFME gKOADLMBFME = JDNMKPCKAOB.GIHKAGKCKEL;
			JDNMKPCKAOB.KNPLLOCMBHF = false;
			JDNMKPCKAOB.CAPPJHCJELF = "miss";
			if (gKOADLMBFME.JBLHBAIMEIP == AFMNHHPKPNN.Gun)
			{
				JDNMKPCKAOB.KNPPFJDMCMI = false;
				JDNMKPCKAOB.ACMIPPJGMKE = Vector3.zero;
				gKOADLMBFME.KFPGBENBMNM.ENGDCHEGLNE.PAMPDOGABBI(LOKIKBMJLHO: false);
			}
			if (!MPIPDCCICNC(JDNMKPCKAOB, JDNMKPCKAOB.MHHPGBNNEKJ, out var PFBDLDGDKLI, out var JGOCIDCGEHC))
			{
				JDNMKPCKAOB.CAPPJHCJELF = "noray";
				JDNMKPCKAOB.ACMIPPJGMKE = Vector3.zero;
				JDNMKPCKAOB.BPPODMDBOPH = 0f;
				gKOADLMBFME.KFPGBENBMNM.ENGDCHEGLNE.PAMPDOGABBI(LOKIKBMJLHO: false);
				return;
			}
			JDNMKPCKAOB.JMGNOMDKIBA = PFBDLDGDKLI.direction;
			JDNMKPCKAOB.AENIELAKGBG = JGOCIDCGEHC;
			JDNMKPCKAOB.KNPPFJDMCMI = DKNLDBADFEC(JDNMKPCKAOB, ref JDNMKPCKAOB.ACMIPPJGMKE) || BLHNHIINENH(JDNMKPCKAOB, ref JDNMKPCKAOB.ACMIPPJGMKE) || BBHDGKJOIKK(JDNMKPCKAOB, JDNMKPCKAOB.ENFOBGKFGID, ref JDNMKPCKAOB.ACMIPPJGMKE);
			if (JDNMKPCKAOB.KNPPFJDMCMI)
			{
				Vector3 position = gKOADLMBFME.KFPGBENBMNM.MNBPAODDDJG.AEDJMLFFOEH.position;
				Vector3 vector = JDNMKPCKAOB.ACMIPPJGMKE - position;
				float magnitude = new Vector2(vector.x, vector.z).magnitude;
				JDNMKPCKAOB.BPPODMDBOPH = Mathf.Atan2(vector.y, magnitude);
				JDNMKPCKAOB.AENIELAKGBG = PHPOENDEPJH(JDNMKPCKAOB, JDNMKPCKAOB.MHHPGBNNEKJ, JDNMKPCKAOB.ACMIPPJGMKE);
			}
			else
			{
				JDNMKPCKAOB.BPPODMDBOPH = 0f;
			}
			PNHCLNBEHMM(JDNMKPCKAOB, PHLIBECGKMO);
		}

		private bool DKNLDBADFEC(JGKDGILDCHL JDNMKPCKAOB, ref Vector3 PLBJLNMMDCI)
		{
			NOIBENINIII nOIBENINIII = JDNMKPCKAOB.GIHKAGKCKEL.KFPGBENBMNM;
			JDNMKPCKAOB.KNPLLOCMBHF = DJLIEEOOFGE(JDNMKPCKAOB, JDNMKPCKAOB.JNOHHECMCPE, JDNMKPCKAOB.AENIELAKGBG, JDNMKPCKAOB.JMGNOMDKIBA, GNNNDOEBKNB: true, out var IEELGIJIDAL, out var _, out PLBJLNMMDCI);
			nOIBENINIII.ENGDCHEGLNE.PAMPDOGABBI(JDNMKPCKAOB.KNPLLOCMBHF);
			if (JDNMKPCKAOB.KNPLLOCMBHF)
			{
				JDNMKPCKAOB.CAPPJHCJELF = "head";
			}
			PLBJLNMMDCI = (JDNMKPCKAOB.KNPLLOCMBHF ? IEELGIJIDAL.BMPKMJAHGJB : Vector3.zero);
			return JDNMKPCKAOB.KNPLLOCMBHF;
		}
	}

	internal sealed class OMAHBGADCHM : NLCEEFABNJI, LIJGIMLCPOL
	{
		private enum JCPHGOMNBAK
		{
			Idle,
			ContinuousFire,
			SingleShotPending,
			WaitingCooldown
		}

		private readonly List<IHOLFPCHAGL> OFFIIEPHGHO = new List<IHOLFPCHAGL>(0);

		private JGKDGILDCHL BFALFNLKLDL;

		private NOIBENINIII DOELOLPEPAN;

		private JBODJLHCNFH NOGAEKLMEIK;

		private KKDIJOBHDDC JABENKEJIPO;

		private IEFEMBDAAII EADMCMDHCOH;

		private JCPHGOMNBAK AGJGCDIDOIH;

		private int BKIKNLALFMH = -1;

		private int BKGECAEMHDN = -1;

		private bool GNJCJLNLABM;

		private bool GDFNMIPLPHM;

		private bool CBGPHKNKHGC;

		public bool JMPMDLNJKKJ => AGJGCDIDOIH != JCPHGOMNBAK.Idle;

		private bool KNNNHONJJOO
		{
			get
			{
				if (AGJGCDIDOIH != JCPHGOMNBAK.ContinuousFire)
				{
					return AGJGCDIDOIH == JCPHGOMNBAK.SingleShotPending;
				}
				return true;
			}
		}

		public void KHLCDNLOBBG()
		{
			if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = 2;
			/*Error near IL_0003: Unknown opcode: 0xF4*/;
		}

		private void IJCINCPBPOP(bool GJALMEEPINC)
		{
			if (AGJGCDIDOIH == JCPHGOMNBAK.SingleShotPending)
			{
				AGJGCDIDOIH = JCPHGOMNBAK.WaitingCooldown;
			}
		}

		private bool LLPALLCKPEB()
		{
			if (BFALFNLKLDL == null || DOELOLPEPAN == null || NOGAEKLMEIK == null)
			{
				return false;
			}
			if (EADMCMDHCOH == null || !EADMCMDHCOH.HPCDKOOPMHD)
			{
				return false;
			}
			if (BKIKNLALFMH != Time.frameCount)
			{
				return false;
			}
			if (!GDFNMIPLPHM && !CBGPHKNKHGC)
			{
				return false;
			}
			if (BFALFNLKLDL.GIHKAGKCKEL.KFPGBENBMNM != DOELOLPEPAN)
			{
				return false;
			}
			if (BFALFNLKLDL.GIHKAGKCKEL.LGNMAMABKEF != HKELMGOHKCH.Gun)
			{
				return false;
			}
			if (BFALFNLKLDL.GIHKAGKCKEL.LNGFNOODJNE == null || DOELOLPEPAN.OOKDOHDEFMC)
			{
				return false;
			}
			JKIPIOGFIEK fEFHBDAHJNK = DOELOLPEPAN.FEFHBDAHJNK;
			if (fEFHBDAHJNK != null && fEFHBDAHJNK.FOBPJKHOMBP)
			{
				return false;
			}
			if (DOELOLPEPAN.HPMHAMDGPII == null || DOELOLPEPAN.ENGDCHEGLNE == null || DOELOLPEPAN.HBGBMHBDPGK == null)
			{
				return false;
			}
			if (Singleton<MHJIIPMGNOD>.Instance.MGPELAKFHJD(41u) != 5)
			{
				return false;
			}
			if (EADMCMDHCOH.LAPPEDDDPGD(AMGPMBCLBIO.Shoot, out var CLPIBAHMDDP) && EADMCMDHCOH.NKGAJNAHHDA(CLPIBAHMDDP))
			{
				return false;
			}
			if (DOELOLPEPAN.LJLGPNJMHOH.EGGGHJBPPBC(MBEJKDHHKPO.ForbiddenAttack))
			{
				return false;
			}
			EFFCMIEDMJA eFFCMIEDMJA = DOELOLPEPAN.HBGBMHBDPGK.GLOMHAMKELC();
			if (eFFCMIEDMJA != EFFCMIEDMJA.Success && !DOELOLPEPAN.ENGDCHEGLNE.LMFMMOFDEAK(eFFCMIEDMJA))
			{
				return false;
			}
			AIIIDGEAPCF aIIIDGEAPCF = DOELOLPEPAN.HPMHAMDGPII.EKECCBHMBDD;
			if (aIIIDGEAPCF == null)
			{
				return true;
			}
			uint num = aIIIDGEAPCF.BINEPHJJIBM;
			if (KNNNHONJJOO)
			{
				num &= 0xFFFFFF7Fu;
			}
			MLOPDAPGEGH BEBJAKLBNOM;
			return aIIIDGEAPCF.ECKGNKLKFPL(num, NHMIALIMBEH.Shoot, out BEBJAKLBNOM);
		}

		private void ENKAMEOKKKL()
		{
			if (DOELOLPEPAN?.ENGDCHEGLNE != null)
			{
				DOELOLPEPAN.ENGDCHEGLNE.IJCINCPBPOP.MODICEEOPPK(IJCINCPBPOP);
				DOELOLPEPAN.ENGDCHEGLNE.IIPGCNHPIKJ.MODICEEOPPK(IIPGCNHPIKJ);
			}
		}

		public void NIJJGAKDMOE(ALOGCAPCNGF IMJEPJKHLDA)
		{
			if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = 2;
			/*Error near IL_0003: Unknown opcode: 0xF4*/;
		}

		private bool JBNIMNHJCAC(JGKDGILDCHL JDNMKPCKAOB)
		{
			if (!CBGPHKNKHGC)
			{
				return GDFNMIPLPHM;
			}
			CBGPHKNKHGC = false;
			JGKDGILDCHL.EEHKMDOMBAO kCKIDBPCFFC = JDNMKPCKAOB.KCKIDBPCFFC;
			if (kCKIDBPCFFC.KHDOHAOPMGH && kCKIDBPCFFC.JBKOCGAADFA == Time.frameCount && JDNMKPCKAOB.FBPJALKHEBO == MFCLDPJHJLH(JDNMKPCKAOB))
			{
				GDFNMIPLPHM = kCKIDBPCFFC.GFFBGKHHHMO != null && !kCKIDBPCFFC.GFFBGKHHHMO.OOKDOHDEFMC;
			}
			else
			{
				GDFNMIPLPHM = KMMGENPHNAK.OJPDPHHPDHM(JDNMKPCKAOB, JDNMKPCKAOB.FBPJALKHEBO);
			}
			return GDFNMIPLPHM;
		}

		public void FKBEHNIDJED()
		{
			FLKHFKCODLD();
			ENKAMEOKKKL();
			EADMCMDHCOH?.PEIGKHMIGHN(this);
			EADMCMDHCOH = null;
			BFALFNLKLDL = null;
			DOELOLPEPAN = null;
			NOGAEKLMEIK = null;
			JABENKEJIPO = null;
		}

		public void FMCMKNOCGBK()
		{
			if (!LLPALLCKPEB())
			{
				FLKHFKCODLD(NGLMPPAGHGF: true);
				return;
			}
			KKDIJOBHDDC kKDIJOBHDDC = DOELOLPEPAN.GOOJKACKHMK.NBMIGHOOAMB;
			if (JABENKEJIPO != kKDIJOBHDDC)
			{
				FLKHFKCODLD();
				JABENKEJIPO = kKDIJOBHDDC;
			}
			else
			{
				if (FCIGPKCLNBF.HDLNEBJJEMJ || Time.frameCount <= BKGECAEMHDN)
				{
					return;
				}
				IKGIAKKDHIC iKGIAKKDHIC = DOELOLPEPAN.HPMHAMDGPII.JMPFMEIHELG;
				bool flag = iKGIAKKDHIC.HMJGALHBBFB("ShootHold");
				if (!KNNNHONJJOO & flag)
				{
					return;
				}
				bool flag2 = DOELOLPEPAN.MFIOGNJJLCB.JOKJKBCBJAG(7001) != 0;
				if (GNJCJLNLABM || (AGJGCDIDOIH == JCPHGOMNBAK.ContinuousFire && !flag2) || ((AGJGCDIDOIH == JCPHGOMNBAK.SingleShotPending || AGJGCDIDOIH == JCPHGOMNBAK.WaitingCooldown) & flag2))
				{
					FLKHFKCODLD(NGLMPPAGHGF: true);
				}
				else if (KNNNHONJJOO)
				{
					if (!flag)
					{
						FLKHFKCODLD(NGLMPPAGHGF: true);
					}
				}
				else
				{
					if (!DOELOLPEPAN.ENGDCHEGLNE.ADHIHKMPBKN)
					{
						return;
					}
					if (!JBNIMNHJCAC(BFALFNLKLDL))
					{
						FLKHFKCODLD(NGLMPPAGHGF: true);
						return;
					}
					AGJGCDIDOIH = (flag2 ? JCPHGOMNBAK.ContinuousFire : JCPHGOMNBAK.SingleShotPending);
					BFALFNLKLDL.GIHKAGKCKEL.IBEPCIFPGHN.BLMJNLLLNMN.NDMEBCCFOFL.NBIPMHACBMG<MBFIOIGFCDP>();
					NOGAEKLMEIK.LMLJCKHHONP(new BEJFNMADAMM(MGBAFGJJBJE: true, !flag2));
					if (KNNNHONJJOO && !iKGIAKKDHIC.HMJGALHBBFB("ShootHold"))
					{
						FLKHFKCODLD(NGLMPPAGHGF: true);
					}
				}
			}
		}

		public void Update(JGKDGILDCHL JDNMKPCKAOB, float PHLIBECGKMO)
		{
			BKIKNLALFMH = Time.frameCount;
			GDFNMIPLPHM = JDNMKPCKAOB.KNPLLOCMBHF;
			CBGPHKNKHGC = JDNMKPCKAOB.MMFGBKIODFC == BKIKNLALFMH && JDNMKPCKAOB.FBPJALKHEBO != JDNMKPCKAOB.MHHPGBNNEKJ;
			if ((!CBGPHKNKHGC || JMPMDLNJKKJ) && !JBNIMNHJCAC(JDNMKPCKAOB))
			{
				FLKHFKCODLD(NGLMPPAGHGF: true);
			}
		}

		public List<IHOLFPCHAGL> JKKGALGKGDB()
		{
			return OFFIIEPHGHO;
		}

		public void FLKHFKCODLD(bool NGLMPPAGHGF = false)
		{
			bool flag = JMPMDLNJKKJ;
			bool flag2 = KNNNHONJJOO;
			bool flag3 = (flag & NGLMPPAGHGF) && BFALFNLKLDL != null && BFALFNLKLDL.GIHKAGKCKEL.FMANMANFEJL();
			AGJGCDIDOIH = JCPHGOMNBAK.Idle;
			BKIKNLALFMH = -1;
			GDFNMIPLPHM = false;
			CBGPHKNKHGC = false;
			GNJCJLNLABM = false;
			if (flag && !flag3)
			{
				BFALFNLKLDL?.GIHKAGKCKEL.MNAKDKPBOME();
			}
			if (flag2 && DOELOLPEPAN?.HPMHAMDGPII != null)
			{
				NOGAEKLMEIK?.LMLJCKHHONP<MALLPOLEHNJ>(default);
			}
			if (flag3)
			{
				BFALFNLKLDL.GIHKAGKCKEL.BBNAAHEPDAL();
			}
		}

		public void DNGOOEBKGBL(JGKDGILDCHL JDNMKPCKAOB)
		{
			FLKHFKCODLD();
			ENKAMEOKKKL();
			BFALFNLKLDL = JDNMKPCKAOB;
			DOELOLPEPAN = JDNMKPCKAOB.GIHKAGKCKEL.KFPGBENBMNM;
			NOGAEKLMEIK = DOELOLPEPAN?.JCOLNIOJDID;
			JABENKEJIPO = DOELOLPEPAN?.GOOJKACKHMK?.NBMIGHOOAMB;
			BKGECAEMHDN = -1;
			if (DOELOLPEPAN?.ENGDCHEGLNE != null)
			{
				DOELOLPEPAN.ENGDCHEGLNE.IJCINCPBPOP.BKLNOBHICGJ(IJCINCPBPOP);
				DOELOLPEPAN.ENGDCHEGLNE.IIPGCNHPIKJ.BKLNOBHICGJ(IIPGCNHPIKJ);
			}
			if (EADMCMDHCOH != DMAIBPDOCDD.LCCKJLDEKND)
			{
				EADMCMDHCOH?.PEIGKHMIGHN(this);
				EADMCMDHCOH = DMAIBPDOCDD.LCCKJLDEKND;
			}
			EADMCMDHCOH?.DKMDNHCELLM(this);
		}

		private void IIPGCNHPIKJ(bool GJALMEEPINC)
		{
			if (KNNNHONJJOO)
			{
				GNJCJLNLABM = true;
			}
		}
	}

	internal sealed class JJDNNAOJOLN
	{
		private const int NMHAMCFFFAN = 128;

		private const float AGFOEJIJPKL = 36000f;

		private readonly float[] NFDHGDLNIPK = new float[128];

		private readonly float[] PJMIKEDMFCA = new float[128];

		private int HPCCDFLCBFN;

		private int JIOBNKMOABI;

		private float LPMOAAANFJP;

		private float NEKHKFEEBKF;

		private float DIDMFBMNKEJ;

		private bool KLPIGJDMAME;

		private bool HOGBAOAOJAH;

		private float BMMDIIOKDMG;

		private float PHLGMJIIAOA;

		private void NHIDMPGFCPN(float FIIIIBAMDHD)
		{
			if (!KLPIGJDMAME)
			{
				KLPIGJDMAME = true;
				DIDMFBMNKEJ = FIIIIBAMDHD;
			}
			else
			{
				DIDMFBMNKEJ += Mathf.DeltaAngle(NEKHKFEEBKF, FIIIIBAMDHD);
			}
			NEKHKFEEBKF = FIIIIBAMDHD;
			if (Mathf.Abs(DIDMFBMNKEJ) > 36000f)
			{
				float num = Mathf.Floor(DIDMFBMNKEJ / 360f) * 360f;
				DIDMFBMNKEJ -= num;
				for (int i = 0; i < JIOBNKMOABI; i++)
				{
					int num2 = (HPCCDFLCBFN - 1 - i + 128 + 128) % 128;
					PJMIKEDMFCA[num2] -= num;
				}
			}
			NFDHGDLNIPK[HPCCDFLCBFN] = LPMOAAANFJP;
			PJMIKEDMFCA[HPCCDFLCBFN] = DIDMFBMNKEJ;
			HPCCDFLCBFN = (HPCCDFLCBFN + 1) % 128;
			if (JIOBNKMOABI < 128)
			{
				JIOBNKMOABI++;
			}
		}

		internal void GGMBBFPLMHH()
		{
			KLPIGJDMAME = false;
			JIOBNKMOABI = 0;
			HOGBAOAOJAH = false;
			PHLGMJIIAOA = 0f;
		}

		private float DPOFJEEKAEC(float PBEONGHCMCG)
		{
			int num = (HPCCDFLCBFN - JIOBNKMOABI + 128) % 128;
			float num2 = NFDHGDLNIPK[num];
			float num3 = PJMIKEDMFCA[num];
			if (JIOBNKMOABI == 1 || PBEONGHCMCG <= num2)
			{
				return Mathf.DeltaAngle(0f, num3);
			}
			for (int i = 1; i < JIOBNKMOABI; i++)
			{
				int num4 = (num + i) % 128;
				float num5 = NFDHGDLNIPK[num4];
				if (PBEONGHCMCG <= num5)
				{
					float t = Mathf.InverseLerp(num2, num5, PBEONGHCMCG);
					return Mathf.DeltaAngle(0f, Mathf.Lerp(num3, PJMIKEDMFCA[num4], t));
				}
				num2 = num5;
				num3 = PJMIKEDMFCA[num4];
			}
			return Mathf.DeltaAngle(0f, num3);
		}

		internal float NNANHFAGKBI(float FIIIIBAMDHD, float EOBBCPIDDOG, bool CECGHPKKLOC, float PHLIBECGKMO)
		{
			if (EOBBCPIDDOG <= 0f)
			{
				GGMBBFPLMHH();
				return FIIIIBAMDHD;
			}
			LPMOAAANFJP += PHLIBECGKMO * 1000f;
			NHIDMPGFCPN(FIIIIBAMDHD);
			float result = FIIIIBAMDHD;
			if (CECGHPKKLOC)
			{
				result = DPOFJEEKAEC(LPMOAAANFJP - EOBBCPIDDOG);
				HOGBAOAOJAH = true;
				PHLGMJIIAOA = 0f;
			}
			else
			{
				if (HOGBAOAOJAH)
				{
					HOGBAOAOJAH = false;
					float target = DPOFJEEKAEC(LPMOAAANFJP - EOBBCPIDDOG);
					BMMDIIOKDMG = Mathf.DeltaAngle(FIIIIBAMDHD, target);
					PHLGMJIIAOA = EOBBCPIDDOG;
				}
				if (PHLGMJIIAOA > 0f)
				{
					PHLGMJIIAOA -= PHLIBECGKMO * 1000f;
					if (PHLGMJIIAOA < 0f)
					{
						PHLGMJIIAOA = 0f;
					}
					result = FIIIIBAMDHD + BMMDIIOKDMG * (PHLGMJIIAOA / EOBBCPIDDOG);
				}
			}
			return result;
		}
	}

	internal sealed class NEFEIELEECI : NLCEEFABNJI
	{
		public void Update(JGKDGILDCHL JDNMKPCKAOB, float PHLIBECGKMO)
		{
			JDNMKPCKAOB.IFMFNGMPKBG = true;
			NOIBENINIII nOIBENINIII = JDNMKPCKAOB.GIHKAGKCKEL.KFPGBENBMNM;
			JGKDGILDCHL.EEHKMDOMBAO kCKIDBPCFFC = JDNMKPCKAOB.KCKIDBPCFFC;
			if (nOIBENINIII.ENGDCHEGLNE == null || !kCKIDBPCFFC.KHDOHAOPMGH || kCKIDBPCFFC.JBKOCGAADFA != Time.frameCount)
			{
				kCKIDBPCFFC.GGMBBFPLMHH();
				nOIBENINIII.OONPPDDLLNL.PGGAICEFDOK();
				return;
			}
			Vector2 vector = MFCLDPJHJLH(JDNMKPCKAOB);
			DMAIBPDOCDD.GOCAFCKIFMO.DOCALNLCMND(vector, JDNMKPCKAOB.MHHPGBNNEKJ, nOIBENINIII.OONPPDDLLNL.PDPJEBNNALI(), kCKIDBPCFFC.NCNGNGHEPCO, out var DKJGEFDLLGC);
			Vector3 vector2 = new Vector3(DKJGEFDLLGC.x, 0f, DKJGEFDLLGC.z);
			float magnitude = vector2.magnitude;
			float num = ((magnitude > 0f) ? (vector2 / magnitude) : kCKIDBPCFFC.CHFJPDJNOMC).BEEPFIMPCAO();
			GBGPNHGAJNN gBGPNHGAJNN = nOIBENINIII.GOOJKACKHMK.NBMIGHOOAMB?.KENGEEAMMAN;
			float num2 = kCKIDBPCFFC.LHADGPKPEOI.NNANHFAGKBI(num, gBGPNHGAJNN?.NFNEOAFHFHI ?? 0, nOIBENINIII.HPMHAMDGPII.JMPFMEIHELG.HMJGALHBBFB("TacStateKey"), PHLIBECGKMO);
			JDNMKPCKAOB.GEFHHMKDLBI = new Vector3(Mathf.Cos(num2 * ((float)Math.PI / 180f)), 0f, Mathf.Sin(num2 * ((float)Math.PI / 180f)));
			JDNMKPCKAOB.BPPODMDBOPH = Mathf.Atan2(DKJGEFDLLGC.y, magnitude);
			JDNMKPCKAOB.PGAFODAGKGE = num2;
			JDNMKPCKAOB.DPJKGOBIJPG = num;
			JDNMKPCKAOB.IIEPPKDOHCM = "stable";
			if (IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.AimTurnProbe))
			{
				LoggerHelper.Info(IHJGOENKPHH() + " stage=shot screen=" + IHBJPHGAGGP(vector) + " xhair=" + IHBJPHGAGGP(JDNMKPCKAOB.MHHPGBNNEKJ) + $" recoilCur={IHBJPHGAGGP(JDNMKPCKAOB.HKIFIDMOGKL)} recoilTgt={IHBJPHGAGGP(JDNMKPCKAOB.HHLCIFABFOM)} recenter={JDNMKPCKAOB.CMKHMPDPHPP}" + " undYaw=" + BELLMNDHCFN(kCKIDBPCFFC.NCNGNGHEPCO) + " undPitch=" + CODNLIJOGAC(kCKIDBPCFFC.NCNGNGHEPCO) + " shotYaw=" + BELLMNDHCFN(DKJGEFDLLGC) + " shotPitch=" + CODNLIJOGAC(DKJGEFDLLGC) + $" outYaw={BELLMNDHCFN(JDNMKPCKAOB.GEFHHMKDLBI)} delayMs={gBGPNHGAJNN?.NFNEOAFHFHI ?? 0}");
			}
			CJAKDAPDHEL(JDNMKPCKAOB);
		}

		public NEFEIELEECI()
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

	internal sealed class HKINEGEJFEL : NLCEEFABNJI
	{
		public HKINEGEJFEL()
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

		private static bool KGEGDDLKPBL(JGKDGILDCHL JDNMKPCKAOB, out Vector2 MPAEEPBKAFK)
		{
			MPAEEPBKAFK = Vector2.zero;
			JGKDGILDCHL.EEHKMDOMBAO kCKIDBPCFFC = JDNMKPCKAOB.KCKIDBPCFFC;
			IMMHIBFHAOP iMMHIBFHAOP = DMAIBPDOCDD.GOCAFCKIFMO;
			if (JDNMKPCKAOB.HKIFIDMOGKL.sqrMagnitude <= 0f || iMMHIBFHAOP == null || !kCKIDBPCFFC.KHDOHAOPMGH || kCKIDBPCFFC.JBKOCGAADFA != Time.frameCount)
			{
				return false;
			}
			Vector3 vector = JDNMKPCKAOB.GIHKAGKCKEL.KFPGBENBMNM.OONPPDDLLNL.PDPJEBNNALI();
			Vector3 vector2 = kCKIDBPCFFC.KKGEHCPMFDC ?? kCKIDBPCFFC.OJOIHFLKHJF;
			float magnitude = (vector2 - vector).magnitude;
			Vector2 vector3 = MFCLDPJHJLH(JDNMKPCKAOB);
			if (magnitude <= 0.0001f || !iMMHIBFHAOP.DOCALNLCMND(vector3, JDNMKPCKAOB.MHHPGBNNEKJ, vector, (vector2 - vector) / magnitude, out var DKJGEFDLLGC))
			{
				return false;
			}
			Vector3 vector4 = iMMHIBFHAOP.DFAPCLIGAFP(vector2);
			Vector3 vector5 = iMMHIBFHAOP.DFAPCLIGAFP(vector + DKJGEFDLLGC * magnitude);
			if (vector4.z <= 0f || vector5.z <= 0f)
			{
				return false;
			}
			MPAEEPBKAFK = vector3 + (Vector2)(vector5 - vector4);
			MPAEEPBKAFK.x = Mathf.Clamp(MPAEEPBKAFK.x, 0f, Screen.width);
			MPAEEPBKAFK.y = Mathf.Clamp(MPAEEPBKAFK.y, 0f, Screen.height);
			return true;
		}

		public void Update(JGKDGILDCHL JDNMKPCKAOB, float PHLIBECGKMO)
		{
			Vector2 vector = (JDNMKPCKAOB.FBPJALKHEBO = (KGEGDDLKPBL(JDNMKPCKAOB, out var MPAEEPBKAFK) ? MPAEEPBKAFK : JDNMKPCKAOB.MHHPGBNNEKJ));
			JDNMKPCKAOB.MMFGBKIODFC = Time.frameCount;
			if (IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.AimTurnProbe))
			{
				LoggerHelper.Info(IHJGOENKPHH() + " stage=view view=" + IHBJPHGAGGP(vector) + " xhair=" + IHBJPHGAGGP(JDNMKPCKAOB.MHHPGBNNEKJ) + $" input={IHBJPHGAGGP(JDNMKPCKAOB.KCKIDBPCFFC.MFNIMLPMJMJ)} viewOffPx={(vector - MFCLDPJHJLH(JDNMKPCKAOB)).magnitude:F0}");
			}
			JDNMKPCKAOB.GIHKAGKCKEL.NEHKBPPCPOF(vector);
		}
	}

	internal sealed class ENLPHLCGCHO : LEEABOJEFFF, NLCEEFABNJI
	{
		private const float HPLCGDLLNMC = 200f;

		private const float JPKDEDPINIC = 1.2f;

		private const float AJCFLODDKNG = 1f;

		private const float BDKOLODAAMD = 0.1f;

		private const int BJCLCFNFHHM = 128;

		private const float JPJFHLJAHLO = 8f;

		private const float FCAGNMJHJHC = 15f;

		private const int NAIPHDPILCH = 2;

		public void Update(JGKDGILDCHL JDNMKPCKAOB, float PHLIBECGKMO)
		{
			ADGFIHFIHPF(JDNMKPCKAOB, JDNMKPCKAOB.GIHKAGKCKEL.JALIIFFOLJB);
			JDNMKPCKAOB.BPPODMDBOPH = 0f;
		}

		public ENLPHLCGCHO()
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

		private void ADGFIHFIHPF(JGKDGILDCHL JDNMKPCKAOB, Vector2 OPADFCOKLIM)
		{
			NOIBENINIII nOIBENINIII = JDNMKPCKAOB.GIHKAGKCKEL.KFPGBENBMNM;
			MCANLJOHDIM mCANLJOHDIM = nOIBENINIII.IANCPPGHFHE.NFEMJMOJIEP as MCANLJOHDIM;
			if (DHEDFHGPKNK(OPADFCOKLIM, out var PFBDLDGDKLI))
			{
				JDNMKPCKAOB.JMGNOMDKIBA = PFBDLDGDKLI.direction;
				Vector3 gPMAJFNPDIC = ((nOIBENINIII.MNBPAODDDJG.AEDJMLFFOEH != null) ? nOIBENINIII.MNBPAODDDJG.AEDJMLFFOEH.forward : Vector3.forward);
				if ((!AILFGOOGDAF(PFBDLDGDKLI, 200f, nOIBENINIII.COAJIAIFHLN.NNIKPDKALCI.y, out var FEJNILNCPEL, out var BHPNAHLMIHE) || !GFMDEBFPCPL(FEJNILNCPEL, BHPNAHLMIHE, nOIBENINIII.COAJIAIFHLN.NNIKPDKALCI.y, out var CDDENBGIPKG)) && !ENCAHCDECGJ.DEBKMKKPKNO(FEJNILNCPEL, BHPNAHLMIHE, out CDDENBGIPKG, out var _, nOIBENINIII))
				{
					CDDENBGIPKG = NLFHLJHPLAB(PFBDLDGDKLI, Vector3.up, nOIBENINIII.COAJIAIFHLN.NNIKPDKALCI, gPMAJFNPDIC);
				}
				if (mCANLJOHDIM != null)
				{
					CDDENBGIPKG = OHACFKCOGAG(CDDENBGIPKG, nOIBENINIII.COAJIAIFHLN.NNIKPDKALCI, mCANLJOHDIM.ENGEDMIMLPD, nOIBENINIII);
				}
				Vector3 aENIELAKGBG = ((mCANLJOHDIM != null) ? CDDENBGIPKG : HIBMOFBHNIF(CDDENBGIPKG, PFBDLDGDKLI.direction));
				JDNMKPCKAOB.AENIELAKGBG = aENIELAKGBG;
			}
		}

		private static bool AILFGOOGDAF(Ray PFBDLDGDKLI, float JKGKBGCPPDN, float MBMJGOBBOEF, out Vector3 FEJNILNCPEL, out Vector3 BHPNAHLMIHE)
		{
			FEJNILNCPEL = PFBDLDGDKLI.origin;
			BHPNAHLMIHE = PFBDLDGDKLI.origin + PFBDLDGDKLI.direction * JKGKBGCPPDN;
			float y = PFBDLDGDKLI.direction.y;
			if (y >= -0.0001f)
			{
				return false;
			}
			float num = MBMJGOBBOEF + 8f;
			float num2 = MBMJGOBBOEF - 15f;
			float num3 = Mathf.Max(0f, (PFBDLDGDKLI.origin.y - num) / (0f - y));
			float num4 = Mathf.Min(JKGKBGCPPDN, (PFBDLDGDKLI.origin.y - num2) / (0f - y));
			if (num4 <= num3)
			{
				return false;
			}
			FEJNILNCPEL = PFBDLDGDKLI.origin + PFBDLDGDKLI.direction * num3;
			BHPNAHLMIHE = PFBDLDGDKLI.origin + PFBDLDGDKLI.direction * num4;
			return true;
		}

		private static bool GFMDEBFPCPL(Vector3 FEJNILNCPEL, Vector3 BHPNAHLMIHE, float IPMJDLGHFKD, out Vector3 LGPOOLNCPPH)
		{
			LGPOOLNCPPH = BHPNAHLMIHE;
			Vector3 vector = BHPNAHLMIHE - FEJNILNCPEL;
			if (vector.y >= 0f)
			{
				return false;
			}
			float magnitude = new Vector2(vector.x, vector.z).magnitude;
			int num = Mathf.Max(1, Mathf.CeilToInt(Mathf.Max((0f - vector.y) / 1.2f, magnitude / 1f)));
			int num2 = Mathf.Min(num, 128);
			bool flag = false;
			float num3 = float.MaxValue;
			Vector3 aCCGGGPIHAM = FEJNILNCPEL;
			for (int i = 1; i <= num2; i++)
			{
				Vector3 vector2 = FEJNILNCPEL + vector * ((float)i / (float)num);
				Vector3 iDKHCOFMHOL = new Vector3(vector2.x, (aCCGGGPIHAM.y + vector2.y) * 0.5f, vector2.z);
				float num4 = (aCCGGGPIHAM.y - vector2.y) * 0.5f + 0.1f;
				if (MLJGOCMEKNM.NKDEPGFLBOL(iDKHCOFMHOL, num4, -1, out var KLCPEBDGJAM) && KLCPEBDGJAM <= aCCGGGPIHAM.y && KLCPEBDGJAM >= vector2.y - 0.1f)
				{
					Vector3 vector3 = NJEBIGNKJDF(aCCGGGPIHAM, vector2, KLCPEBDGJAM, num4);
					float num5 = Mathf.Abs(vector3.y - IPMJDLGHFKD);
					if (!flag || num5 < num3)
					{
						LGPOOLNCPPH = vector3;
						num3 = num5;
						flag = true;
					}
				}
				aCCGGGPIHAM = vector2;
			}
			return flag;
		}

		private static Vector3 NJEBIGNKJDF(Vector3 ACCGGGPIHAM, Vector3 FMDHHEJLPML, float KLCPEBDGJAM, float AINEMJIGBIC)
		{
			Vector3 result = new Vector3(FMDHHEJLPML.x, KLCPEBDGJAM, FMDHHEJLPML.z);
			for (int i = 0; i < 2; i++)
			{
				float t = Mathf.Clamp01((ACCGGGPIHAM.y - KLCPEBDGJAM) / (ACCGGGPIHAM.y - FMDHHEJLPML.y));
				Vector3 vector = Vector3.Lerp(ACCGGGPIHAM, FMDHHEJLPML, t);
				if (!MLJGOCMEKNM.NKDEPGFLBOL(new Vector3(vector.x, (ACCGGGPIHAM.y + FMDHHEJLPML.y) * 0.5f, vector.z), AINEMJIGBIC, -1, out var KLCPEBDGJAM2))
				{
					break;
				}
				KLCPEBDGJAM = KLCPEBDGJAM2;
				result = new Vector3(vector.x, KLCPEBDGJAM, vector.z);
			}
			return result;
		}

		private Vector3 OHACFKCOGAG(Vector3 GDHHOGODFHK, Vector3 FPCBBCBABEO, float NACMDBJEOIM, NOIBENINIII IMJEPJKHLDA)
		{
			float num = NACMDBJEOIM / 100f;
			Vector3 vector = GDHHOGODFHK - FPCBBCBABEO;
			Vector2 vector2 = new Vector2(vector.x, vector.z);
			if (vector2.sqrMagnitude <= num * num)
			{
				return GDHHOGODFHK;
			}
			vector2 = vector2.normalized * num;
			Vector3 vector3 = new Vector3(FPCBBCBABEO.x + vector2.x, GDHHOGODFHK.y, FPCBBCBABEO.z + vector2.y);
			Vector3 vector4 = vector3 + Vector3.up * 8f;
			Vector3 vector5 = vector3 - Vector3.up * 15f;
			if (GFMDEBFPCPL(vector4, vector5, FPCBBCBABEO.y, out var LGPOOLNCPPH))
			{
				return LGPOOLNCPPH;
			}
			if (ENCAHCDECGJ.DEBKMKKPKNO(vector4, vector5, out var CDDENBGIPKG, out var _, IMJEPJKHLDA))
			{
				return CDDENBGIPKG;
			}
			return vector3;
		}
	}

	internal sealed class PNEFHKBIJFO : LEEABOJEFFF, NLCEEFABNJI
	{
		public void Update(JGKDGILDCHL JDNMKPCKAOB, float PHLIBECGKMO)
		{
			JDNMKPCKAOB.GIHKAGKCKEL.KFPGBENBMNM?.JCOLNIOJDID?.LMLJCKHHONP(new OKHOOPKBFJE(JDNMKPCKAOB.AENIELAKGBG));
		}

		public PNEFHKBIJFO()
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

	internal sealed class MBBAEKFPHGK : NLCEEFABNJI
	{
		public void Update(JGKDGILDCHL JDNMKPCKAOB, float PHLIBECGKMO)
		{
			JDNMKPCKAOB.GIHKAGKCKEL.NEHKBPPCPOF(JDNMKPCKAOB.MHHPGBNNEKJ);
		}

		public MBBAEKFPHGK()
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

	internal sealed class KEEBHNKBBNP : NLCEEFABNJI
	{
		public void Update(JGKDGILDCHL JDNMKPCKAOB, float PHLIBECGKMO)
		{
			GKOADLMBFME gKOADLMBFME = JDNMKPCKAOB.GIHKAGKCKEL;
			NOIBENINIII nOIBENINIII = gKOADLMBFME.KFPGBENBMNM;
			float magnitude = (JDNMKPCKAOB.GIHKAGKCKEL.JALIIFFOLJB - gKOADLMBFME.FCNHELEDFFF / 2f).magnitude;
			JDNMKPCKAOB.BKJGOKEFPGK = Quaternion.Euler(0f, 45f, 0f) * new Vector3(JDNMKPCKAOB.ENFOBGKFGID.x, 0f, JDNMKPCKAOB.ENFOBGKFGID.y);
			if (nOIBENINIII.GOOJKACKHMK.NBMIGHOOAMB != null)
			{
				Vector2 vector = (Vector2)NOPECNBKLGJ.IMEHFOJFKKB.CBKDHOKDKOC * (float)Screen.height / 2f / 1000f;
				magnitude = Mathf.Clamp(magnitude, vector.x, vector.y);
				float num = vector.y - vector.x;
				float t = (magnitude - vector.x) / num;
				float num2 = NOPECNBKLGJ.IMEHFOJFKKB.OJBHBIFDFGF;
				num2 *= 1f + nOIBENINIII.ENGDCHEGLNE.DBKAGANIMBE * (float)nOIBENINIII.MFIOGNJJLCB.JOKJKBCBJAG(7023) / 1000f;
				JDNMKPCKAOB.OMNCFAOOJIB = Mathf.Lerp(0f, num2, t);
			}
			else
			{
				JDNMKPCKAOB.OMNCFAOOJIB = 0f;
			}
		}

		public KEEBHNKBBNP()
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

	internal sealed class GGAJJJGABCG : NLCEEFABNJI
	{
		public void Update(JGKDGILDCHL JDNMKPCKAOB, float PHLIBECGKMO)
		{
			Vector3 LHGJBGIMICH;
			if (JDNMKPCKAOB.IFMFNGMPKBG)
			{
				JDNMKPCKAOB.IFMFNGMPKBG = false;
			}
			else if (JDNMKPCKAOB.GIHKAGKCKEL.KFPGBENBMNM.ENGDCHEGLNE != null && GNJPBCOEPJA(JDNMKPCKAOB, out LHGJBGIMICH))
			{
				JDNMKPCKAOB.GEFHHMKDLBI = LHGJBGIMICH;
				JDNMKPCKAOB.PGAFODAGKGE = JDNMKPCKAOB.GEFHHMKDLBI.BEEPFIMPCAO();
				CJAKDAPDHEL(JDNMKPCKAOB);
			}
		}

		public GGAJJJGABCG()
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

	internal sealed class EGEOJBOBKDJ : NLCEEFABNJI
	{
		public void Update(JGKDGILDCHL JDNMKPCKAOB, float PHLIBECGKMO)
		{
			GKOADLMBFME gKOADLMBFME = JDNMKPCKAOB.GIHKAGKCKEL;
			JDNMKPCKAOB.ENFOBGKFGID = (gKOADLMBFME.JALIIFFOLJB - gKOADLMBFME.FCNHELEDFFF / 2f).normalized;
		}

		public EGEOJBOBKDJ()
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

	internal sealed class NEMOFMBIBIE : NLCEEFABNJI
	{
		public void Update(JGKDGILDCHL JDNMKPCKAOB, float PHLIBECGKMO)
		{
			JDNMKPCKAOB.NMPADGGNHED.Clear();
			KKNLEHECDDI kKNLEHECDDI = BOPGMOADCOO(JDNMKPCKAOB);
			if (kKNLEHECDDI != null && NLGDNJIIJPB(JDNMKPCKAOB.GIHKAGKCKEL.KFPGBENBMNM, kKNLEHECDDI, JDNMKPCKAOB.GIHKAGKCKEL.JALIIFFOLJB, out var PLBJLNMMDCI, out var PDMJDBLAMGI, JDNMKPCKAOB.NMPADGGNHED))
			{
				JDNMKPCKAOB.JMGNOMDKIBA = PDMJDBLAMGI;
				JDNMKPCKAOB.AENIELAKGBG = PLBJLNMMDCI;
			}
			JDNMKPCKAOB.BPPODMDBOPH = 0f;
		}

		public NEMOFMBIBIE()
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

	internal sealed class EPEOJEJPAMP : NLCEEFABNJI
	{
		public void Update(JGKDGILDCHL JDNMKPCKAOB, float PHLIBECGKMO)
		{
			NOIBENINIII nOIBENINIII = JDNMKPCKAOB.GIHKAGKCKEL.KFPGBENBMNM;
			if (BOPGMOADCOO(JDNMKPCKAOB) != null)
			{
				nOIBENINIII.JCOLNIOJDID.LMLJCKHHONP(new PKFHFKAJLGN(JDNMKPCKAOB.AENIELAKGBG));
			}
		}

		public EPEOJEJPAMP()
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

	internal sealed class GONPHPJAGKI : NLCEEFABNJI
	{
		public void Update(JGKDGILDCHL JDNMKPCKAOB, float PHLIBECGKMO)
		{
			NOIBENINIII nOIBENINIII = JDNMKPCKAOB.GIHKAGKCKEL.KFPGBENBMNM;
			KKNLEHECDDI kKNLEHECDDI = BOPGMOADCOO(JDNMKPCKAOB);
			if (kKNLEHECDDI == null)
			{
				return;
			}
			NBADJKHKOBL nBADJKHKOBL = nOIBENINIII.DIMLPEDMIBI?.GNJAEJBHCEL;
			if (nBADJKHKOBL == null)
			{
				return;
			}
			if (kKNLEHECDDI.OHPDLAHCJOC == DPKLNJOEOHC.Self)
			{
				nBADJKHKOBL.NLKFLDNECCG();
				if (kKNLEHECDDI.OJCCLPHJJGB == DPKLNJOEOHC.Enemies)
				{
					nBADJKHKOBL.MEDFPIJOALI(nOIBENINIII.COAJIAIFHLN.NNIKPDKALCI, kKNLEHECDDI.GNFLAKLOADJ);
				}
			}
			else if (kKNLEHECDDI.AMJHCLECJOJ == 1)
			{
				nBADJKHKOBL.EKKIOKDLELO(kKNLEHECDDI.ENGEDMIMLPD);
				if (JDNMKPCKAOB.NMPADGGNHED.Count >= 2)
				{
					nBADJKHKOBL.COGLINOMGKM(JDNMKPCKAOB.NMPADGGNHED, kKNLEHECDDI.GNFLAKLOADJ);
				}
				else
				{
					nBADJKHKOBL.EGFDNOOKMMF();
				}
			}
			else
			{
				nBADJKHKOBL.EKKIOKDLELO(kKNLEHECDDI.ENGEDMIMLPD);
				nBADJKHKOBL.MEDFPIJOALI(JDNMKPCKAOB.AENIELAKGBG, kKNLEHECDDI.GNFLAKLOADJ);
			}
		}

		public GONPHPJAGKI()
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

	private Vector2 LBIEEGEOJHP = Vector2.one;

	private ADBHJMOGEGP LNGFNOODJNE;

	private float PKGILPLICJA;

	private bool AAPKBMODFOP = true;

	private Vector2 JALIIFFOLJB = Vector2.zero;

	private Vector2 CEGHFBOKLJK = Vector2.zero;

	private Vector2 FGFLCFHHMOB = Vector2.zero;

	private bool BEKPHOIBKBJ;

	private AFMNHHPKPNN JBLHBAIMEIP;

	private readonly List<NOIBENINIII> PKHFCDADDFH = new List<NOIBENINIII>(8);

	private JGKDGILDCHL PIOJEIKGIFL;

	private Dictionary<AFMNHHPKPNN, IReadOnlyList<NLCEEFABNJI>> PDACGFGCGLH;

	private OMAHBGADCHM APNMCGMHLCM;

	private IKGIAKKDHIC MNECJEACEAK;

	private IReadOnlyList<NLCEEFABNJI> NONAPINFLBH;

	private int CFNBIOEHPNH = -1;

	private float AEKNDCJLPHM;

	private INFLCLFKHBA CIMLCFHBBNJ;

	[CompilerGenerated]
	private LPJAHLFOKKI IDHKEBHAFJL__BackingField;

	public static readonly object NOPFLPNGAED = new object();

	public static readonly object GNLLPPJPLIH = new object();

	public static readonly object FLIHDENIMID = new object();

	public static readonly object DBGNCHIOPAJ = new object();

	public static readonly object AALKJFDGGDJ = new object();

	private static readonly Dictionary<object, HKELMGOHKCH> LDMMPCGNOEM = new Dictionary<object, HKELMGOHKCH>(8);

	private HKELMGOHKCH HAMFKOJNCFB;

	private bool NHMPIJJHDCP;

	private Vector2? OAOOLGHKDJO;

	public static GKOADLMBFME IMEHFOJFKKB => PHLALMOHEID.NJDAHKKCOKB.GNFKCACBMDO;

	private Vector2 FCNHELEDFFF => new Vector2(Screen.width, Screen.height);

	public Vector3 NGDLKKIIDNE
	{
		get
		{
			if (PIOJEIKGIFL == null)
			{
				return Vector3.zero;
			}
			return PIOJEIKGIFL.GEFHHMKDLBI;
		}
	}

	public Vector2 HHEJPFBKEEO
	{
		get
		{
			if (PIOJEIKGIFL == null)
			{
				return JALIIFFOLJB;
			}
			return PIOJEIKGIFL.MHHPGBNNEKJ;
		}
	}

	public Vector3 FOJAGMHAMKP
	{
		get
		{
			if (PIOJEIKGIFL == null)
			{
				return Vector3.zero;
			}
			return PIOJEIKGIFL.AENIELAKGBG;
		}
	}

	public Vector3 NJFKCGCKDAE
	{
		get
		{
			if (PIOJEIKGIFL == null)
			{
				return Vector3.zero;
			}
			return PIOJEIKGIFL.BKJGOKEFPGK;
		}
	}

	public float DFOEMCHDPMB
	{
		get
		{
			if (PIOJEIKGIFL == null)
			{
				return 0f;
			}
			return PIOJEIKGIFL.OMNCFAOOJIB;
		}
	}

	public LPJAHLFOKKI IDFDBHGFFID
	{
		[CompilerGenerated]
		get
		{
			return IDHKEBHAFJL__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			IDHKEBHAFJL__BackingField = value;
		}
	}

	public bool JLDANEKNAAH => OBPMCNAKECA(HAMFKOJNCFB);

	public HKELMGOHKCH LGNMAMABKEF => HAMFKOJNCFB;

	private bool HBLBEKKMIJH(List<NOIBENINIII> PLDNADKNAIA)
	{
		PLDNADKNAIA.Clear();
		Camera camera = DMAIBPDOCDD.GOCAFCKIFMO.BABHLDFLEFC;
		if (camera == null)
		{
			return false;
		}
		PIOJEIKGIFL.IDNDCMENDDG.LKOGPJGLDIF(GAOIAFMJJNA.EnemyEntity, ref PLDNADKNAIA);
		for (int num = PLDNADKNAIA.Count - 1; num >= 0; num--)
		{
			NOIBENINIII nOIBENINIII = PLDNADKNAIA.get_Item(num);
			Vector3 OKEJNPGHLKM;
			Vector3 CKGHCEKCCJG;
			if (nOIBENINIII == null || nOIBENINIII.OOKDOHDEFMC || nOIBENINIII.MNBPAODDDJG == null || nOIBENINIII.MNBPAODDDJG.AEDJMLFFOEH == null)
			{
				PLDNADKNAIA.RemoveAt(num);
			}
			else if (!IMDCAJAMPMP(camera, nOIBENINIII, out OKEJNPGHLKM, out CKGHCEKCCJG))
			{
				PLDNADKNAIA.RemoveAt(num);
			}
		}
		return PLDNADKNAIA.Count > 0;
	}

	private static Vector3 DLEGNFKMOCN(NOIBENINIII PEGKPGKABMP)
	{
		if (!(PEGKPGKABMP.MNBPAODDDJG.AEDJMLFFOEH != null))
		{
			return Vector3.forward;
		}
		return PEGKPGKABMP.MNBPAODDDJG.AEDJMLFFOEH.forward;
	}

	private Vector2 KNLNHPIJHHG(Vector2 LNMBPJHDCHD)
	{
		Vector2 vector = JALIIFFOLJB + PIOJEIKGIFL.HHLCIFABFOM + LNMBPJHDCHD;
		if (vector.x < 0f)
		{
			LNMBPJHDCHD.x = 0f - (JALIIFFOLJB.x + PIOJEIKGIFL.HHLCIFABFOM.x);
		}
		else if (vector.x > FCNHELEDFFF.x)
		{
			LNMBPJHDCHD.x = FCNHELEDFFF.x - (JALIIFFOLJB.x + PIOJEIKGIFL.HHLCIFABFOM.x);
		}
		if (vector.y < 0f)
		{
			LNMBPJHDCHD.y = 0f - (JALIIFFOLJB.y + PIOJEIKGIFL.HHLCIFABFOM.y);
		}
		else if (vector.y > FCNHELEDFFF.y)
		{
			LNMBPJHDCHD.y = FCNHELEDFFF.y - (JALIIFFOLJB.y + PIOJEIKGIFL.HHLCIFABFOM.y);
		}
		PIOJEIKGIFL.HHLCIFABFOM += LNMBPJHDCHD;
		return LNMBPJHDCHD;
	}

	protected override void DNPIGGOHBAF()
	{
		KOBBPFCALFJ();
		MNAKDKPBOME();
		base.DNPIGGOHBAF();
		GDKCMAGNDDD();
		PIOJEIKGIFL.KNPLLOCMBHF = false;
		PIOJEIKGIFL.JIBHHJAEALL = false;
		APNMCGMHLCM?.DNGOOEBKGBL(PIOJEIKGIFL);
		PKGILPLICJA = (float)NOPECNBKLGJ.IMEHFOJFKKB.PAHDLMLPLMI / (float)NOPECNBKLGJ.IMEHFOJFKKB.OEOKOIIJHPA;
		KFPGBENBMNM.ENGDCHEGLNE.IJCINCPBPOP.BKLNOBHICGJ(IJCINCPBPOP);
		KFPGBENBMNM.ENGDCHEGLNE.EDCJNMPLOFG.BKLNOBHICGJ(ECEAKFACHAO);
		KFPGBENBMNM.ENGDCHEGLNE.NLMEFONGDNL.BKLNOBHICGJ(LCLPMFJFMPE);
		KFPGBENBMNM.HBGBMHBDPGK.ECKHLBIBMLC.BKLNOBHICGJ(PDKJABMJJBL);
		KFPGBENBMNM.GOOJKACKHMK.MFNKCOEEIFH.BKLNOBHICGJ(MFNKCOEEIFH);
		KFPGBENBMNM.MFIOGNJJLCB.BKLNOBHICGJ(7034, OKOIABLHNGK);
		KFPGBENBMNM.MFIOGNJJLCB.BKLNOBHICGJ(7004, POOAOEIAPKI);
		DLHGCFKCKLL();
		PHBAHGNOBBA();
	}

	private void POOAOEIAPKI(int JOCLPKEJGPM, int NHLLDNKMFMG)
	{
		BCFJKBHDIBM();
	}

	public static void GDBOANMOOJE()
	{
		LDMMPCGNOEM.Clear();
	}

	public void AAKEPEEFLNP(Vector2 MAFGBGEHLBJ)
	{
		if (KFPGBENBMNM != null)
		{
			LGACKBLNHEP(MAFGBGEHLBJ, KFPGBENBMNM.EMNDFIBKDBE(KPNIDJECOML.FireRange) / 1000f);
		}
	}

	private void BNHEIGNEJCF(string JJHIEGJDPCP)
	{
		BBNAAHEPDAL();
	}

	private static string IHBJPHGAGGP(Vector2 NECKPKCEBJM)
	{
		return $"({NECKPKCEBJM.x:F0},{NECKPKCEBJM.y:F0})";
	}

	private static bool DGMAHHPGEOP(Vector3 FPCBBCBABEO, Vector2 MAFGBGEHLBJ, float IMBGHNGAEPK, out Vector2 HBNPAMGDNCB)
	{
		HBNPAMGDNCB = default;
		Camera camera = DMAIBPDOCDD.GOCAFCKIFMO.BABHLDFLEFC;
		if (camera == null)
		{
			return false;
		}
		float num = Mathf.Clamp01(MAFGBGEHLBJ.magnitude);
		Vector3 vector = new Vector3(MAFGBGEHLBJ.x, 0f, MAFGBGEHLBJ.y);
		if (vector.sqrMagnitude > 1E-06f)
		{
			vector.Normalize();
		}
		Vector3 position = FPCBBCBABEO + vector * (IMBGHNGAEPK * num);
		Vector3 vector2 = camera.WorldToScreenPoint(position);
		HBNPAMGDNCB = new Vector2(vector2.x, vector2.y);
		return true;
	}

	private void DPLJBMDBEPK()
	{
		HKELMGOHKCH hKELMGOHKCH = HKELMGOHKCH.None;
		foreach (HKELMGOHKCH value in LDMMPCGNOEM.Values)
		{
			if (value > hKELMGOHKCH)
			{
				hKELMGOHKCH = value;
			}
		}
		AHFDAIKGOHE(hKELMGOHKCH);
	}

	private static Vector2 KOHMHMGJKCC(JGKDGILDCHL JDNMKPCKAOB, Camera NBKOHMKKJII, Vector3 GDHHOGODFHK, Vector3 KDICFNNDJGF)
	{
		Vector2 result = new Vector2(KDICFNNDJGF.x, KDICFNNDJGF.y);
		if (JDNMKPCKAOB.HKIFIDMOGKL.sqrMagnitude <= 0f)
		{
			return result;
		}
		GKOADLMBFME gKOADLMBFME = JDNMKPCKAOB.GIHKAGKCKEL;
		Vector3 vector = gKOADLMBFME.KFPGBENBMNM.OONPPDDLLNL.PDPJEBNNALI();
		Vector3 vector2 = GDHHOGODFHK - vector;
		float magnitude = vector2.magnitude;
		Vector2 iBJDEIIKFAP = KEGLPLBGBDJ(gKOADLMBFME, gKOADLMBFME.JALIIFFOLJB);
		Vector2 dDKPGIJFLAN = KEGLPLBGBDJ(gKOADLMBFME, gKOADLMBFME.JALIIFFOLJB + JDNMKPCKAOB.HKIFIDMOGKL);
		if (magnitude <= 0.0001f || !DMAIBPDOCDD.GOCAFCKIFMO.DOCALNLCMND(dDKPGIJFLAN, iBJDEIIKFAP, vector, vector2 / magnitude, out var DKJGEFDLLGC))
		{
			return result;
		}
		Vector3 vector3 = JJNFDBNHGCF(NBKOHMKKJII, vector + DKJGEFDLLGC * magnitude);
		if (!(vector3.z > 0f))
		{
			return result;
		}
		return new Vector2(vector3.x, vector3.y);
	}

	public void HHKKFLGHPAF()
	{
		if (LDMMPCGNOEM.Count != 0)
		{
			LDMMPCGNOEM.Clear();
			DPLJBMDBEPK();
		}
	}

	private void HFLKAAKJPKN()
	{
		if (KFPGBENBMNM?.GPOLBJDHLIF != null && KFPGBENBMNM.GPOLBJDHLIF.ACLPJFKKOGJ)
		{
			OCFCFLOIGBC(FLIHDENIMID, HKELMGOHKCH.SkillCasting);
		}
		else
		{
			DPFEIGDGFFM(FLIHDENIMID);
		}
	}

	private static Vector2 BFOEGKCEHFD(Vector3 DMDBHKDPMMO, float FMDDONDECMJ)
	{
		DMDBHKDPMMO.Normalize();
		float num = Mathf.Clamp01(OBBEBPICOBA.BPLJPPEPIOA / FMDDONDECMJ);
		return new Vector2(DMDBHKDPMMO.x, DMDBHKDPMMO.z) * num;
	}

	public static bool KDCLKAEOKOF(object AGFOOEIJDHF)
	{
		if (AGFOOEIJDHF != null)
		{
			return LDMMPCGNOEM.ContainsKey(AGFOOEIJDHF);
		}
		return false;
	}

	public void EKKCDFECDOE()
	{
		if (CFNBIOEHPNH != Time.frameCount || NONAPINFLBH == null)
		{
			return;
		}
		IReadOnlyList<NLCEEFABNJI> nONAPINFLBH = NONAPINFLBH;
		for (int i = 0; i < nONAPINFLBH.Count; i++)
		{
			if (nONAPINFLBH.get_Item(i) is LEEABOJEFFF)
			{
				nONAPINFLBH.get_Item(i).Update(PIOJEIKGIFL, AEKNDCJLPHM);
			}
		}
	}

	private float HDONANJCNKN()
	{
		float num2;
		if (LBKIEKEGODH.KAKGOBDGHCI())
		{
			KKDIJOBHDDC kKDIJOBHDDC = KFPGBENBMNM.GOOJKACKHMK?.NBMIGHOOAMB;
			int num = KFPGBENBMNM.MFIOGNJJLCB.JOKJKBCBJAG(7034) >> 8;
			num2 = (((kKDIJOBHDDC?.JJJGGHICLLA != null && kKDIJOBHDDC.JJJGGHICLLA.PAPJDGEPNMB == 3) || num == 11) ? KFPGBENBMNM.ENGDCHEGLNE.NNEPBAMPOPA : ((float)KFPGBENBMNM.MFIOGNJJLCB.JOKJKBCBJAG(7015) / 20f));
		}
		else
		{
			num2 = KFPGBENBMNM.ENGDCHEGLNE.LGDNGKPEGEJ;
		}
		return PKGILPLICJA * num2;
	}

	public void DAJHBEKEHFN(object AGFOOEIJDHF)
	{
		if (AGFOOEIJDHF != null)
		{
			LDMMPCGNOEM.set_Item(AGFOOEIJDHF, HKELMGOHKCH.Gun);
		}
		NHMPIJJHDCP = false;
		DPLJBMDBEPK();
	}

	public GKOADLMBFME(PMNDGJJMIOH NMMILDIJDLE)
		: base(NMMILDIJDLE)
	{
		LBIEEGEOJHP.x = (float)Screen.width / FCNHELEDFFF.x;
		LBIEEGEOJHP.y = (float)Screen.height / FCNHELEDFFF.y;
		IDFDBHGFFID = new LPJAHLFOKKI();
		IAKFDCAMLIE();
	}

	private void PDKJABMJJBL(int AJHOHMNKFJH, uint MHKAFCPGLBK, uint KBPOAHCNKOE)
	{
		BCFJKBHDIBM();
	}

	private static bool IMDCAJAMPMP(Camera NBKOHMKKJII, NOIBENINIII DKCCIKDMMLJ, out Vector3 OKEJNPGHLKM, out Vector3 CKGHCEKCCJG)
	{
		OKEJNPGHLKM = DKCCIKDMMLJ.MNBPAODDDJG.AEDJMLFFOEH.position;
		CKGHCEKCCJG = JJNFDBNHGCF(NBKOHMKKJII, OKEJNPGHLKM);
		if (BIKELAIJIOL(CKGHCEKCCJG))
		{
			return true;
		}
		Vector3 vector = DKCCIKDMMLJ.COAJIAIFHLN.NNIKPDKALCI;
		if (!BIKELAIJIOL(JJNFDBNHGCF(NBKOHMKKJII, vector)))
		{
			return false;
		}
		Vector3 b = OKEJNPGHLKM;
		float num = 0f;
		float num2 = 1f;
		for (int i = 0; i < 10; i++)
		{
			float num3 = (num + num2) * 0.5f;
			if (BIKELAIJIOL(JJNFDBNHGCF(NBKOHMKKJII, Vector3.Lerp(vector, b, num3))))
			{
				num = num3;
			}
			else
			{
				num2 = num3;
			}
		}
		OKEJNPGHLKM = Vector3.Lerp(vector, b, num);
		CKGHCEKCCJG = JJNFDBNHGCF(NBKOHMKKJII, OKEJNPGHLKM);
		return true;
	}

	private static string IHJGOENKPHH()
	{
		return $"[AimTurnProbe] t={DateTime.Now:HH:mm:ss.fff} f={Time.frameCount}";
	}

	public void GICOAIFKGJM(in FNGGKNFPLFG JDNMKPCKAOB)
	{
		GDKCMAGNDDD();
		PIOJEIKGIFL.HKIFIDMOGKL = Vector2.zero;
		PIOJEIKGIFL.HHLCIFABFOM = Vector2.zero;
		PIOJEIKGIFL.OFDFKEHDBCL = false;
		PIOJEIKGIFL.CMKHMPDPHPP = false;
		MNAKDKPBOME();
		DLHGCFKCKLL();
	}

	private static bool DJJOPFBMIOM(JGKDGILDCHL JDNMKPCKAOB, out Vector3 MAFGBGEHLBJ)
	{
		NOIBENINIII nOIBENINIII = JDNMKPCKAOB.GIHKAGKCKEL.KFPGBENBMNM;
		MAFGBGEHLBJ = nOIBENINIII.PMHMKIEHCNO.GJOAOJHJLOP;
		MAFGBGEHLBJ.y = 0f;
		if (CFIKFPKNLDD(ref MAFGBGEHLBJ))
		{
			return true;
		}
		MAFGBGEHLBJ = JDNMKPCKAOB.GEFHHMKDLBI;
		MAFGBGEHLBJ.y = 0f;
		if (CFIKFPKNLDD(ref MAFGBGEHLBJ))
		{
			return true;
		}
		MAFGBGEHLBJ = nOIBENINIII.COAJIAIFHLN.GMBACJEEACH(IDPCGPNFNAE.Client).KJHBGFCCFCE;
		MAFGBGEHLBJ.y = 0f;
		return CFIKFPKNLDD(ref MAFGBGEHLBJ);
	}

	private KKNLEHECDDI BOPGMOADCOO()
	{
		List<KKNLEHECDDI> list = KFPGBENBMNM?.GPOLBJDHLIF?.MAGMCNKMKJF;
		if (list == null || list.Count <= 0)
		{
			return null;
		}
		return list.get_Item(0);
	}

	public void MBLHAPCCKAD(bool ECACABAAFDJ)
	{
		BEKPHOIBKBJ = ECACABAAFDJ;
	}

	private void IAKFDCAMLIE()
	{
		CIMLCFHBBNJ = FMPHODMCEHP.CPHAJOBJLKL();
		PIOJEIKGIFL = new JGKDGILDCHL(this);
		PDACGFGCGLH = CIMLCFHBBNJ.MEAAENBMNKN();
		if (!PDACGFGCGLH.TryGetValue(AFMNHHPKPNN.Gun, out var value))
		{
			return;
		}
		for (int i = 0; i < value.Count; i++)
		{
			if (value.get_Item(i) is OMAHBGADCHM aPNMCGMHLCM)
			{
				APNMCGMHLCM = aPNMCGMHLCM;
				break;
			}
		}
	}

	private void BCFJKBHDIBM()
	{
		KKDIJOBHDDC kKDIJOBHDDC = KFPGBENBMNM.GOOJKACKHMK.NBMIGHOOAMB;
		if (kKDIJOBHDDC != null)
		{
			LNGFNOODJNE?.BCFJKBHDIBM((int)kKDIJOBHDDC.EJDPDLJHBNN, KFPGBENBMNM.MFIOGNJJLCB.JOKJKBCBJAG(7004), JCFBEKBMEJI.AFHDFIAFOOI.HPLADNICFDB(kKDIJOBHDDC.NJDOHPDMNOG));
		}
		else
		{
			LNGFNOODJNE?.BCFJKBHDIBM(0, 0, 0);
		}
	}

	public void HIIHJLINEFP()
	{
		ENEHKNJDOMC();
	}

	private static bool GAIFGGEOLOD(JGKDGILDCHL JDNMKPCKAOB, out Vector3 MAFGBGEHLBJ)
	{
		Vector3 vector = GIEJKHMMEKN(JDNMKPCKAOB);
		MAFGBGEHLBJ = JDNMKPCKAOB.AENIELAKGBG - vector;
		MAFGBGEHLBJ.y = 0f;
		bool flag = CFIKFPKNLDD(ref MAFGBGEHLBJ);
		JDNMKPCKAOB.IIEPPKDOHCM = (flag ? "proj" : "tiny");
		return flag;
	}

	public void IMHJOPIMPGF(Vector2 HBNPAMGDNCB)
	{
		NIEPBAHFJHB(HBNPAMGDNCB);
		LNGFNOODJNE?.IBMGHJNFBEJ(HBNPAMGDNCB);
	}

	private void PJECNGFKFIL(Vector2 OPADFCOKLIM)
	{
		NIEPBAHFJHB(OPADFCOKLIM);
		IDFDBHGFFID.HIGCGLIAOEN(OPADFCOKLIM);
		PIOJEIKGIFL.MHHPGBNNEKJ = OPADFCOKLIM;
		PIOJEIKGIFL.ENFOBGKFGID = (OPADFCOKLIM - FCNHELEDFFF / 2f).normalized;
		LNGFNOODJNE?.JGPKILCIBIG(OPADFCOKLIM);
		NONAPINFLBH = null;
		CFNBIOEHPNH = -1;
	}

	private void NEHKBPPCPOF(Vector2 OPADFCOKLIM)
	{
		LNGFNOODJNE.JGPKILCIBIG(OPADFCOKLIM);
	}

	public static void KHBAFBKBHAH(object AGFOOEIJDHF)
	{
		if (AGFOOEIJDHF != null)
		{
			LDMMPCGNOEM.Remove(AGFOOEIJDHF);
		}
	}

	private static string CODNLIJOGAC(Vector3 GLMFLEDLPEK)
	{
		return (Mathf.Atan2(GLMFLEDLPEK.y, new Vector2(GLMFLEDLPEK.x, GLMFLEDLPEK.z).magnitude) * 57.29578f).ToString("F1");
	}

	private static void CJAKDAPDHEL(JGKDGILDCHL JDNMKPCKAOB)
	{
		NOIBENINIII nOIBENINIII = JDNMKPCKAOB.GIHKAGKCKEL.KFPGBENBMNM;
		Vector3 vector = ((JDNMKPCKAOB.BPPODMDBOPH == 0f) ? JDNMKPCKAOB.GEFHHMKDLBI : (JDNMKPCKAOB.GEFHHMKDLBI * Mathf.Abs(Mathf.Cos(JDNMKPCKAOB.BPPODMDBOPH)) + Vector3.up * Mathf.Sin(JDNMKPCKAOB.BPPODMDBOPH)));
		if (IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.AimTurnProbe))
		{
			KDKOFJMILEL(JDNMKPCKAOB, vector);
		}
		nOIBENINIII.OONPPDDLLNL.LAJJFAHLDBI(vector, BEDJEKGHIAN.PlayerCrosshair, JDNMKPCKAOB.KNPPFJDMCMI ? new Vector3?(JDNMKPCKAOB.ACMIPPJGMKE) : ((Vector3?)null), (JDNMKPCKAOB.KCKIDBPCFFC.KHDOHAOPMGH && JDNMKPCKAOB.KCKIDBPCFFC.JBKOCGAADFA == Time.frameCount) ? new CLHGOJFLNIE?(new CLHGOJFLNIE
		{
			NLNIOFKGBOH = JDNMKPCKAOB.KCKIDBPCFFC.NLNIOFKGBOH,
			KKGEHCPMFDC = JDNMKPCKAOB.KCKIDBPCFFC.KKGEHCPMFDC
		}) : ((CLHGOJFLNIE?)null), JDNMKPCKAOB.AENIELAKGBG);
	}

	public static void CAMHBHIJANK(object AGFOOEIJDHF, HKELMGOHKCH DCNCKLOKFJM)
	{
		if (AGFOOEIJDHF != null)
		{
			LDMMPCGNOEM.set_Item(AGFOOEIJDHF, DCNCKLOKFJM);
		}
	}

	protected override void OONPKLNIDAK()
	{
		KOBBPFCALFJ();
		MNAKDKPBOME();
		GDKCMAGNDDD();
		MAAOFGFAENM();
		APNMCGMHLCM?.FKBEHNIDJED();
		base.OONPKLNIDAK();
		LDMMPCGNOEM.Clear();
	}

	private void PHBAHGNOBBA()
	{
		if (LBKIEKEGODH.KAKGOBDGHCI())
		{
			MNECJEACEAK = KFPGBENBMNM?.HPMHAMDGPII?.JMPFMEIHELG;
			MNECJEACEAK?.BKLNOBHICGJ("ShootHold", BNHEIGNEJCF);
			BBNAAHEPDAL();
		}
	}

	private static float JJGIDFDPAHO(Vector3 GLMFLEDLPEK)
	{
		return Mathf.Atan2(GLMFLEDLPEK.x, GLMFLEDLPEK.z) * 57.29578f;
	}

	public void KGEFPAGKNDO()
	{
		APNMCGMHLCM?.KHLCDNLOBBG();
	}

	private static Vector3 JJNFDBNHGCF(Camera NBKOHMKKJII, Vector3 PLBJLNMMDCI)
	{
		if (!LBKIEKEGODH.KAKGOBDGHCI())
		{
			return NBKOHMKKJII.WorldToScreenPoint(PLBJLNMMDCI);
		}
		return DMAIBPDOCDD.GOCAFCKIFMO.DFAPCLIGAFP(PLBJLNMMDCI);
	}

	private void KFGCFECCCDK()
	{
		if (LBKIEKEGODH.KAKGOBDGHCI())
		{
			if (KFPGBENBMNM?.HBGBMHBDPGK != null && KFPGBENBMNM.HBGBMHBDPGK.JHALHJAIKAG)
			{
				IDFDBHGFFID.CBGDHLBGMIP();
			}
			if (KFPGBENBMNM?.ENGDCHEGLNE != null && KFPGBENBMNM.ENGDCHEGLNE.LMAEKFMJLKA)
			{
				IDFDBHGFFID.CBGDHLBGMIP();
			}
			if (IDFDBHGFFID.KKNGBKKCPIP)
			{
				OCFCFLOIGBC(AALKJFDGGDJ, HKELMGOHKCH.Gun);
			}
			else
			{
				DPFEIGDGFFM(AALKJFDGGDJ);
			}
		}
	}

	private NOIBENINIII PAOFCAOJGLP(bool EPAPBGGLPJH)
	{
		if (!HBLBEKKMIJH(PKHFCDADDFH))
		{
			return null;
		}
		Camera nBKOHMKKJII = DMAIBPDOCDD.GOCAFCKIFMO.BABHLDFLEFC;
		bool flag = Singleton<MHJIIPMGNOD>.Instance.MGPELAKFHJD(56u) == 20;
		Vector3 vector = KFPGBENBMNM.COAJIAIFHLN.NNIKPDKALCI;
		float num = KFPGBENBMNM.EMNDFIBKDBE(KPNIDJECOML.FireRange) / 1000f;
		NOIBENINIII nOIBENINIII = null;
		int num2 = int.MaxValue;
		float num3 = float.MaxValue;
		for (int i = 0; i < PKHFCDADDFH.Count; i++)
		{
			NOIBENINIII nOIBENINIII2 = PKHFCDADDFH.get_Item(i);
			Vector3 vector2 = nOIBENINIII2.COAJIAIFHLN.NNIKPDKALCI - vector;
			if (EPAPBGGLPJH && new Vector2(vector2.x, vector2.z).sqrMagnitude > num * num)
			{
				continue;
			}
			float sqrMagnitude = ((Vector2)JJNFDBNHGCF(nBKOHMKKJII, nOIBENINIII2.MNBPAODDDJG.AEDJMLFFOEH.position) - JALIIFFOLJB).sqrMagnitude;
			int num4 = nOIBENINIII2.MFIOGNJJLCB.JOKJKBCBJAG(1001);
			if (nOIBENINIII != null)
			{
				bool num5;
				if (!flag)
				{
					num5 = sqrMagnitude < num3;
				}
				else
				{
					if (num4 < num2)
					{
						goto IL_0126;
					}
					if (num4 != num2)
					{
						continue;
					}
					num5 = sqrMagnitude < num3;
				}
				if (!num5)
				{
					continue;
				}
			}
			goto IL_0126;
			IL_0126:
			nOIBENINIII = nOIBENINIII2;
			num2 = num4;
			num3 = sqrMagnitude;
		}
		return nOIBENINIII;
	}

	private bool FMANMANFEJL()
	{
		if (LBKIEKEGODH.KAKGOBDGHCI() && DMAIBPDOCDD.LCCKJLDEKND.PGOIGIPOGLB && Singleton<MHJIIPMGNOD>.Instance.MGPELAKFHJD(56u) == 19)
		{
			if (!PIOJEIKGIFL.LFANJABLAFB && !(PIOJEIKGIFL.HIBOPCFEJPH > 0f))
			{
				return PIOJEIKGIFL.DFAMKFJHJPN > 0f;
			}
			return true;
		}
		return false;
	}

	private static Vector2 KEGLPLBGBDJ(GKOADLMBFME BPHHALPPCME, Vector2 OPADFCOKLIM)
	{
		return new Vector2(Mathf.Clamp(OPADFCOKLIM.x, 0f, Screen.width), Mathf.Clamp(OPADFCOKLIM.y, 0f, Screen.height)) * BPHHALPPCME.LBIEEGEOJHP;
	}

	public void DPFEIGDGFFM(object AGFOOEIJDHF)
	{
		if (AGFOOEIJDHF != null && LDMMPCGNOEM.Remove(AGFOOEIJDHF))
		{
			DPLJBMDBEPK();
		}
	}

	private void MAAOFGFAENM()
	{
		PIOJEIKGIFL.KNPLLOCMBHF = false;
		APNMCGMHLCM?.FLKHFKCODLD();
	}

	public void ENDCGNLEMLP(ADBHJMOGEGP FNBJOKPPJFN)
	{
		LNGFNOODJNE = FNBJOKPPJFN;
		LNGFNOODJNE.IKCCPMIOMGK.BKLNOBHICGJ(NIEPBAHFJHB);
		BJNGAECLHGD();
		DLHGCFKCKLL();
	}

	private void OKOIABLHNGK(int JOCLPKEJGPM, int NHLLDNKMFMG)
	{
		LNGFNOODJNE?.NLINLEJALCP(JOCLPKEJGPM);
	}

	public void LMKHDOLGIFD(Vector2 MAFGBGEHLBJ)
	{
		if (KFPGBENBMNM?.IANCPPGHFHE?.NFEMJMOJIEP is MCANLJOHDIM mCANLJOHDIM)
		{
			LGACKBLNHEP(MAFGBGEHLBJ, (float)mCANLJOHDIM.ENGEDMIMLPD / 100f);
		}
	}

	public bool FPNMLGCNAON(out Vector2 MAFGBGEHLBJ)
	{
		MAFGBGEHLBJ = Vector2.zero;
		if (!(KFPGBENBMNM?.IANCPPGHFHE?.NFEMJMOJIEP is MCANLJOHDIM mCANLJOHDIM) || (float)mCANLJOHDIM.ENGEDMIMLPD <= 0f || !DHEDFHGPKNK(JALIIFFOLJB, out var PFBDLDGDKLI))
		{
			return false;
		}
		Vector3 vector = KFPGBENBMNM.COAJIAIFHLN.NNIKPDKALCI;
		Vector3 gPMAJFNPDIC = ((KFPGBENBMNM.MNBPAODDDJG.AEDJMLFFOEH != null) ? KFPGBENBMNM.MNBPAODDDJG.AEDJMLFFOEH.forward : Vector3.forward);
		Vector3 vector2 = NLFHLJHPLAB(PFBDLDGDKLI, Vector3.up, vector, gPMAJFNPDIC) - vector;
		MAFGBGEHLBJ = Vector2.ClampMagnitude(new Vector2(vector2.x, vector2.z) / ((float)mCANLJOHDIM.ENGEDMIMLPD / 100f), 1f);
		return true;
	}

	public void IDHOGFBIDJM(AFMNHHPKPNN PAPJDGEPNMB)
	{
		if (PAPJDGEPNMB != AFMNHHPKPNN.Gun)
		{
			MAAOFGFAENM();
		}
		JBLHBAIMEIP = PAPJDGEPNMB;
		switch (JBLHBAIMEIP)
		{
		case AFMNHHPKPNN.Gun:
			LNGFNOODJNE?.HNFPJBCIPPO();
			KFPGBENBMNM?.DIMLPEDMIBI?.GNJAEJBHCEL?.EGFDNOOKMMF();
			KFPGBENBMNM?.DIMLPEDMIBI?.GNJAEJBHCEL?.AJHIEDGCGNP();
			KFPGBENBMNM?.DIMLPEDMIBI?.GNJAEJBHCEL?.PLGIFOACGKE();
			break;
		case AFMNHHPKPNN.Projectile:
			LNGFNOODJNE?.ECFHNPBFJCJ(KFLBGIEKMAP: false);
			LNGFNOODJNE?.FOPLHPKBKMH();
			break;
		case AFMNHHPKPNN.Skill:
		{
			KKNLEHECDDI kKNLEHECDDI = ((KFPGBENBMNM?.GPOLBJDHLIF != null && KFPGBENBMNM.GPOLBJDHLIF.MAGMCNKMKJF.Count > 0) ? KFPGBENBMNM.GPOLBJDHLIF.MAGMCNKMKJF.get_Item(0) : null);
			if (kKNLEHECDDI != null && kKNLEHECDDI.OHPDLAHCJOC == DPKLNJOEOHC.Self)
			{
				LNGFNOODJNE?.HNFPJBCIPPO();
			}
			else
			{
				LNGFNOODJNE?.ECFHNPBFJCJ(KFLBGIEKMAP: false);
			}
			LNGFNOODJNE?.FOPLHPKBKMH();
			break;
		}
		}
	}

	public void COEDANMBFLH()
	{
		NBADJKHKOBL nBADJKHKOBL = KFPGBENBMNM.DIMLPEDMIBI?.GNJAEJBHCEL;
		if (nBADJKHKOBL != null)
		{
			nBADJKHKOBL.PLGIFOACGKE();
			nBADJKHKOBL.AJHIEDGCGNP();
			nBADJKHKOBL.EGFDNOOKMMF();
		}
	}

	private Vector2 HDBPLPIMPIL()
	{
		float num = (KFPGBENBMNM.ENGDCHEGLNE.LMAEKFMJLKA ? ((float)KFPGBENBMNM.MFIOGNJJLCB.JOKJKBCBJAG(7022) / 1000f) : 1f);
		float num2 = (KFPGBENBMNM.ENGDCHEGLNE.LMAEKFMJLKA ? ((float)KFPGBENBMNM.MFIOGNJJLCB.JOKJKBCBJAG(7021) / 1000f) : 1f);
		int num3 = UnityEngine.Random.Range(NOPECNBKLGJ.IMEHFOJFKKB.LJLMIKEPOLK.x, NOPECNBKLGJ.IMEHFOJFKKB.LJLMIKEPOLK.y);
		int num4 = UnityEngine.Random.Range(NOPECNBKLGJ.IMEHFOJFKKB.FPKJHEGMINA.x, NOPECNBKLGJ.IMEHFOJFKKB.FPKJHEGMINA.y);
		return new Vector2((float)(KFPGBENBMNM.MFIOGNJJLCB.JOKJKBCBJAG(7025) * num3) * num2, (float)(KFPGBENBMNM.MFIOGNJJLCB.JOKJKBCBJAG(7024) * num4) * num) / 1000f * FCNHELEDFFF.x / 1920f;
	}

	private void CMFCHAMIFOE(bool LIGBPBJNGJA = true)
	{
		if (!DMAIBPDOCDD.LCCKJLDEKND.PGOIGIPOGLB || !LBKIEKEGODH.KAKGOBDGHCI())
		{
			PIOJEIKGIFL.LFANJABLAFB = false;
			PIOJEIKGIFL.DFAMKFJHJPN = 0f;
			PIOJEIKGIFL.HIBOPCFEJPH = 0f;
			PIOJEIKGIFL.AIJNKJKHBNM = null;
			PIOJEIKGIFL.OLKHINAJNAP = 0f;
		}
		else
		{
			if (PIOJEIKGIFL.HIBOPCFEJPH > 0f)
			{
				return;
			}
			bool lFANJABLAFB = PIOJEIKGIFL.LFANJABLAFB;
			NOIBENINIII nOIBENINIII = PAOFCAOJGLP(EPAPBGGLPJH: false);
			if (IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.AimTurnProbe))
			{
				HLKPKHLIOFC(nOIBENINIII);
			}
			PIOJEIKGIFL.AIJNKJKHBNM = nOIBENINIII;
			if (nOIBENINIII == null)
			{
				PIOJEIKGIFL.DFAMKFJHJPN = 0f;
				PIOJEIKGIFL.HIBOPCFEJPH = 0f;
				PIOJEIKGIFL.OLKHINAJNAP = 0f;
				return;
			}
			PIOJEIKGIFL.HIBOPCFEJPH = 0f;
			PIOJEIKGIFL.DFAMKFJHJPN = (lFANJABLAFB ? Mathf.Max(0f, NOPECNBKLGJ.IMEHFOJFKKB.DHBKIMFIPGK) : 0f);
			PIOJEIKGIFL.LFANJABLAFB = false;
			if (LIGBPBJNGJA)
			{
				PIOJEIKGIFL.OLKHINAJNAP = NOPECNBKLGJ.IMEHFOJFKKB.KBENBNKIBBD;
			}
		}
	}

	private void DLHGCFKCKLL()
	{
		MAAOFGFAENM();
		LNGFNOODJNE?.NLINLEJALCP(KFPGBENBMNM.MFIOGNJJLCB.JOKJKBCBJAG(7034));
		if (KFPGBENBMNM.GOOJKACKHMK.NBMIGHOOAMB != null)
		{
			LNGFNOODJNE?.BDECDKOIEJO(KFPGBENBMNM.GOOJKACKHMK.NBMIGHOOAMB.JJJGGHICLLA.PAPJDGEPNMB);
		}
		BCFJKBHDIBM();
	}

	private void BBNAAHEPDAL()
	{
		if (!LBKIEKEGODH.KAKGOBDGHCI() || MNECJEACEAK == null)
		{
			return;
		}
		bool flag = MNECJEACEAK.HMJGALHBBFB("ShootHold") || (APNMCGMHLCM != null && APNMCGMHLCM.JMPMDLNJKKJ);
		if (PIOJEIKGIFL.JOFJAIEFNOB == flag)
		{
			return;
		}
		PIOJEIKGIFL.JOFJAIEFNOB = flag;
		if (flag)
		{
			if (!FMANMANFEJL())
			{
				PIOJEIKGIFL.LFANJABLAFB = false;
				PIOJEIKGIFL.DFAMKFJHJPN = 0f;
				PIOJEIKGIFL.HIBOPCFEJPH = 0f;
				CMFCHAMIFOE();
			}
		}
		else
		{
			PIOJEIKGIFL.OLKHINAJNAP = ((PIOJEIKGIFL.AIJNKJKHBNM != null) ? NOPECNBKLGJ.IMEHFOJFKKB.KBENBNKIBBD : 0f);
		}
	}

	public void OCFCFLOIGBC(object AGFOOEIJDHF, HKELMGOHKCH DCNCKLOKFJM)
	{
		if (AGFOOEIJDHF != null && (!LDMMPCGNOEM.TryGetValue(AGFOOEIJDHF, out var value) || value != DCNCKLOKFJM))
		{
			LDMMPCGNOEM.set_Item(AGFOOEIJDHF, DCNCKLOKFJM);
			DPLJBMDBEPK();
		}
	}

	public void MLCGIMNDFIA(Vector2 MAFGBGEHLBJ)
	{
		if (KFPGBENBMNM?.GPOLBJDHLIF != null && KFPGBENBMNM.GPOLBJDHLIF.MAGMCNKMKJF.Count != 0)
		{
			KKNLEHECDDI kKNLEHECDDI = KFPGBENBMNM.GPOLBJDHLIF.MAGMCNKMKJF.get_Item(0);
			LGACKBLNHEP(MAFGBGEHLBJ, (float)kKNLEHECDDI.ENGEDMIMLPD / 100f);
		}
	}

	private static bool BIKELAIJIOL(Vector3 IGMLPMEPABC)
	{
		if (!(IGMLPMEPABC.z <= 0f) && !(IGMLPMEPABC.x < 0f) && !(IGMLPMEPABC.x > (float)Screen.width) && !(IGMLPMEPABC.y < 0f))
		{
			return !(IGMLPMEPABC.y > (float)Screen.height);
		}
		return false;
	}

	public bool DCFPIOOAEJK(bool CCMIINBJEOE, out Vector3 PLBJLNMMDCI)
	{
		PLBJLNMMDCI = default;
		KKNLEHECDDI kKNLEHECDDI = BOPGMOADCOO();
		if (kKNLEHECDDI == null || KFPGBENBMNM == null)
		{
			return false;
		}
		Vector3 vector = KFPGBENBMNM.COAJIAIFHLN.NNIKPDKALCI;
		Vector2 mAFGBGEHLBJ = IIPFCPIAPAG(kKNLEHECDDI);
		Vector2 HBNPAMGDNCB = JALIIFFOLJB;
		if ((!CCMIINBJEOE || DGMAHHPGEOP(vector, mAFGBGEHLBJ, (float)kKNLEHECDDI.ENGEDMIMLPD / 100f, out HBNPAMGDNCB)) && NLGDNJIIJPB(KFPGBENBMNM, kKNLEHECDDI, HBNPAMGDNCB, out PLBJLNMMDCI, out var _))
		{
			return true;
		}
		PLBJLNMMDCI = HKIKIGJKLFE(vector + new Vector3(mAFGBGEHLBJ.x, 0f, mAFGBGEHLBJ.y) * ((float)kKNLEHECDDI.ENGEDMIMLPD / 100f), vector, kKNLEHECDDI.ENGEDMIMLPD);
		PLBJLNMMDCI = LJEIIBPLFMP(KFPGBENBMNM, kKNLEHECDDI, PLBJLNMMDCI);
		return true;
	}

	private void KOBBPFCALFJ()
	{
		MNECJEACEAK?.MODICEEOPPK("ShootHold", BNHEIGNEJCF);
		MNECJEACEAK = null;
	}

	public Vector2 KIEKBFCINBM()
	{
		if (KFPGBENBMNM == null)
		{
			return Vector2.zero;
		}
		Vector3 vector = PIOJEIKGIFL.AENIELAKGBG - KFPGBENBMNM.COAJIAIFHLN.NNIKPDKALCI;
		vector.y = 0f;
		float value = vector.magnitude / KFPGBENBMNM.EMNDFIBKDBE(KPNIDJECOML.FireRange) * 1000f;
		value = Mathf.Clamp(value, 0f, 1f);
		Vector2 vector2 = new Vector2(PIOJEIKGIFL.GEFHHMKDLBI.x, PIOJEIKGIFL.GEFHHMKDLBI.z);
		vector2.Normalize();
		return vector2 * value;
	}

	private static bool OBPMCNAKECA(HKELMGOHKCH ILNNHDBMNMF)
	{
		//IL_0003: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0008: Stack underflow*/ < 3)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000a: Stack underflow*/ > /*Error near IL_000a: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_000a: Unknown opcode: 0xCC*/;
	}

	private static string MHFCLMFCJOI(NOIBENINIII ILCDDLDDHCM)
	{
		if (ILCDDLDDHCM != null)
		{
			return ILCDDLDDHCM.DECAHODEMEC.ToString();
		}
		return "-";
	}

	private void GINAFPMJCDI(HKELMGOHKCH IEELGIJIDAL)
	{
		if (!LBKIEKEGODH.KAKGOBDGHCI())
		{
			return;
		}
		if (OAOOLGHKDJO.HasValue)
		{
			if (!KDCLKAEOKOF(NOPFLPNGAED))
			{
				Vector2 value = OAOOLGHKDJO.Value;
				OAOOLGHKDJO = null;
				FGFLCFHHMOB = Vector2.zero;
				PJECNGFKFIL(value);
			}
			return;
		}
		Camera camera = DMAIBPDOCDD.GOCAFCKIFMO?.BABHLDFLEFC;
		if (IEELGIJIDAL == HKELMGOHKCH.Projectile && KDCLKAEOKOF(NOPFLPNGAED) && KFPGBENBMNM != null && !(camera == null))
		{
			Vector2 vector = camera.WorldToScreenPoint(KFPGBENBMNM.COAJIAIFHLN.NNIKPDKALCI);
			OAOOLGHKDJO = (IDFDBHGFFID.CGDPAIKEONP ? JALIIFFOLJB : vector);
			FGFLCFHHMOB = Vector2.zero;
			PJECNGFKFIL(OAOOLGHKDJO.Value);
		}
	}

	private static bool CFIKFPKNLDD(ref Vector3 MAFGBGEHLBJ)
	{
		float sqrMagnitude = MAFGBGEHLBJ.sqrMagnitude;
		if (!(sqrMagnitude >= 0.0001f) || float.IsInfinity(sqrMagnitude))
		{
			return false;
		}
		MAFGBGEHLBJ.Normalize();
		return true;
	}

	private Vector2 FAHOOOBPMPG()
	{
		KLELDLJCBHC kLELDLJCBHC = IBEPCIFPGHN.CCCCIFLEDCH?.GMAICDBKAAG ?? KLELDLJCBHC.KFEPNBEHGIC;
		Vector2 BGAIJFMBHHM = Vector2.zero;
		if (kLELDLJCBHC.JBKOCGAADFA >= 0 && kLELDLJCBHC.JBKOCGAADFA >= Time.frameCount - 1 && DMAIBPDOCDD.GOCAFCKIFMO != null && DMAIBPDOCDD.GOCAFCKIFMO.BMOEDJDONPF(kLELDLJCBHC.EPAKOPAEEKK, kLELDLJCBHC.NLNIOFKGBOH, out BGAIJFMBHHM))
		{
			return BGAIJFMBHHM;
		}
		if (!(PIOJEIKGIFL.ENFOBGKFGID.sqrMagnitude > 0f))
		{
			return Vector2.up;
		}
		return PIOJEIKGIFL.ENFOBGKFGID;
	}

	private static string IHBJPHGAGGP(Vector3 NECKPKCEBJM)
	{
		return $"({NECKPKCEBJM.x:F2},{NECKPKCEBJM.y:F2},{NECKPKCEBJM.z:F2})";
	}

	private static bool DHGAJOFIMPD(JGKDGILDCHL JDNMKPCKAOB)
	{
		if (!JDNMKPCKAOB.JIBHHJAEALL || JDNMKPCKAOB.PBOJLCFFANB != Time.frameCount - 1 || JDNMKPCKAOB.GGMLPBEDLNB == null || JDNMKPCKAOB.GGMLPBEDLNB != DMAIBPDOCDD.GOCAFCKIFMO?.BABHLDFLEFC || JDNMKPCKAOB.GKJCAAEHOHE != JDNMKPCKAOB.GIHKAGKCKEL.KFPGBENBMNM.MNBPAODDDJG?.AEDJMLFFOEH)
		{
			return false;
		}
		return (JDNMKPCKAOB.GIHKAGKCKEL.KFPGBENBMNM.COAJIAIFHLN.NNIKPDKALCI - JDNMKPCKAOB.KKDGMJIEMAL).sqrMagnitude <= 1f;
	}

	private void LCLPMFJFMPE(NOIBENINIII IEELGIJIDAL, bool DFOHHLDOJHC, bool JAEMMAMECAP, bool LHONLGLADFD)
	{
		if (IEELGIJIDAL == null || !(IEELGIJIDAL.MFIOGNJJLCB?.JOKJKBCBJAG(8024) > 0))
		{
			LNGFNOODJNE.LOLAONKJDPD(DFOHHLDOJHC, LHONLGLADFD);
		}
	}

	public void LCBEAELOEKH()
	{
		if (!JLDANEKNAAH && DMAIBPDOCDD.LCCKJLDEKND.PGOIGIPOGLB && PAOFCAOJGLP(EPAPBGGLPJH: true) != null)
		{
			IDFDBHGFFID.CBGDHLBGMIP();
		}
	}

	private void MFNKCOEEIFH(GLMNOCAOGNG MOCNOCHBIGD)
	{
		BCFJKBHDIBM();
	}

	private static Vector3 NLFHLJHPLAB(Ray PFBDLDGDKLI, Vector3 NEJOGHFLELD, Vector3 ANOAOHPBCCI, Vector3 GPMAJFNPDIC)
	{
		if (new Plane(NEJOGHFLELD, ANOAOHPBCCI).Raycast(PFBDLDGDKLI, out var enter) && enter > 0f && !float.IsNaN(enter) && !float.IsInfinity(enter))
		{
			return PFBDLDGDKLI.GetPoint(enter);
		}
		Vector3 vector = Vector3.ProjectOnPlane(PFBDLDGDKLI.direction, NEJOGHFLELD);
		if (vector.sqrMagnitude < 1E-06f)
		{
			vector = Vector3.ProjectOnPlane(GPMAJFNPDIC, NEJOGHFLELD);
		}
		return ANOAOHPBCCI + vector.normalized * 100f;
	}

	private void GDKCMAGNDDD()
	{
		PIOJEIKGIFL.KCKIDBPCFFC.GGMBBFPLMHH();
		KFPGBENBMNM?.OONPPDDLLNL?.PGGAICEFDOK();
	}

	private static KKNLEHECDDI BOPGMOADCOO(JGKDGILDCHL JDNMKPCKAOB)
	{
		List<KKNLEHECDDI> list = JDNMKPCKAOB.GIHKAGKCKEL.KFPGBENBMNM.GPOLBJDHLIF.MAGMCNKMKJF;
		if (list.Count <= 0)
		{
			return null;
		}
		return list.get_Item(0);
	}

	private bool NLDKJPFEPHK(KKNLEHECDDI PAICNDDONKG, out Vector2 MAFGBGEHLBJ)
	{
		MAFGBGEHLBJ = default;
		float num = (float)PAICNDDONKG.ENGEDMIMLPD / 100f;
		if (num <= 0f)
		{
			return false;
		}
		Vector3 dMDBHKDPMMO = ((IBEPCIFPGHN?.CCCCIFLEDCH != null) ? IBEPCIFPGHN.CCCCIFLEDCH.GMAICDBKAAG.NLNIOFKGBOH : Vector3.zero);
		dMDBHKDPMMO.y = 0f;
		if (dMDBHKDPMMO.sqrMagnitude < 0.0001f)
		{
			return false;
		}
		MAFGBGEHLBJ = BFOEGKCEHFD(dMDBHKDPMMO, num);
		return true;
	}

	private void PFFKKDLKICL(CAMLJHLLIGJ GDOKHMHOCKH)
	{
		PHLALMOHEID.NJDAHKKCOKB?.BLMJNLLLNMN?.PFFKKDLKICL(GDOKHMHOCKH);
	}

	private static Vector3 HKIKIGJKLFE(Vector3 PLBJLNMMDCI, Vector3 FPCBBCBABEO, float NACMDBJEOIM)
	{
		Vector3 vector = PLBJLNMMDCI - FPCBBCBABEO;
		if (vector.sqrMagnitude > NACMDBJEOIM * NACMDBJEOIM / 10000f)
		{
			return FPCBBCBABEO + vector.normalized * NACMDBJEOIM / 100f;
		}
		return PLBJLNMMDCI;
	}

	private void MLOFCMCKPAO(in FNGGKNFPLFG JDNMKPCKAOB)
	{
		GICOAIFKGJM(in JDNMKPCKAOB);
	}

	void DDDODHLADEK.GICOAIFKGJM(in FNGGKNFPLFG JDNMKPCKAOB)
	{
		//ILSpy generated this explicit interface implementation from .override directive in MLOFCMCKPAO
		this.MLOFCMCKPAO(in JDNMKPCKAOB);
	}

	public bool PGLEJDOCPCA(out Vector2 MAFGBGEHLBJ)
	{
		MAFGBGEHLBJ = default;
		KKNLEHECDDI kKNLEHECDDI = BOPGMOADCOO();
		if (kKNLEHECDDI == null || !NLDKJPFEPHK(kKNLEHECDDI, out MAFGBGEHLBJ))
		{
			return false;
		}
		MLCGIMNDFIA(MAFGBGEHLBJ);
		return true;
	}

	private static Vector2 NOFIGMHOMCK(Vector2 NJLELAOLJLP, Vector2 IEELGIJIDAL, float PHLIBECGKMO)
	{
		Vector2 vector = IEELGIJIDAL - NJLELAOLJLP;
		float magnitude = vector.magnitude;
		if (magnitude <= 0.0001f)
		{
			return NJLELAOLJLP;
		}
		float num = Mathf.Min(((magnitude < NOPECNBKLGJ.IMEHFOJFKKB.POIKIELCIJP) ? NOPECNBKLGJ.IMEHFOJFKKB.IAKDKKFDHNE : NOPECNBKLGJ.IMEHFOJFKKB.ADGFKIFIIGB) * DMAIBPDOCDD.LCCKJLDEKND.DAPLJLJOFGM * PHLIBECGKMO, magnitude);
		return NJLELAOLJLP + vector / magnitude * num;
	}

	private void HLKPKHLIOFC(NOIBENINIII BMJJHKDLPOF)
	{
		HBLBEKKMIJH(PKHFCDADDFH);
		Camera camera = DMAIBPDOCDD.GOCAFCKIFMO.BABHLDFLEFC;
		Vector3 vector = KFPGBENBMNM.COAJIAIFHLN.NNIKPDKALCI;
		StringBuilder stringBuilder = new StringBuilder();
		for (int i = 0; i < PKHFCDADDFH.Count; i++)
		{
			if (!(camera != null))
			{
				break;
			}
			NOIBENINIII nOIBENINIII = PKHFCDADDFH.get_Item(i);
			Vector3 position = nOIBENINIII.MNBPAODDDJG.AEDJMLFFOEH.position;
			Vector2 vector2 = JJNFDBNHGCF(camera, position);
			Vector3 vector3 = position - vector;
			stringBuilder.Append((i == 0) ? "" : ",").Append(nOIBENINIII.DECAHODEMEC).Append(':')
				.Append((vector2 - JALIIFFOLJB).magnitude.ToString("F0"))
				.Append("px/")
				.Append(new Vector2(vector3.x, vector3.z).magnitude.ToString("F2"))
				.Append("m/")
				.Append(vector3.y.ToString("F2"));
		}
		NOIBENINIII aIJNKJKHBNM = PIOJEIKGIFL.AIJNKJKHBNM;
		LoggerHelper.Info(IHJGOENKPHH() + " stage=magnetPick" + $" old={MHFCLMFCJOI(aIJNKJKHBNM)} new={MHFCLMFCJOI(BMJJHKDLPOF)} changed={aIJNKJKHBNM != BMJJHKDLPOF}" + $" oldTimer={PIOJEIKGIFL.OLKHINAJNAP:F3} xhair={IHBJPHGAGGP(JALIIFFOLJB)} stableHit={MHFCLMFCJOI(PIOJEIKGIFL.KCKIDBPCFFC.GFFBGKHHHMO)}" + $" fireRange={KFPGBENBMNM.EMNDFIBKDBE(KPNIDJECOML.FireRange) / 1000f:F1} cands=[{stringBuilder}]");
	}

	private static string BELLMNDHCFN(Vector3 GLMFLEDLPEK)
	{
		if (!(new Vector2(GLMFLEDLPEK.x, GLMFLEDLPEK.z).sqrMagnitude > 1E-08f))
		{
			return "-";
		}
		return JJGIDFDPAHO(GLMFLEDLPEK).ToString("F1");
	}

	private static Vector2 MFCLDPJHJLH(JGKDGILDCHL JDNMKPCKAOB)
	{
		Vector2 mFNIMLPMJMJ = JDNMKPCKAOB.KCKIDBPCFFC.MFNIMLPMJMJ;
		return new Vector2(Mathf.Clamp(mFNIMLPMJMJ.x, 0f, Screen.width), Mathf.Clamp(mFNIMLPMJMJ.y, 0f, Screen.height)) * JDNMKPCKAOB.GIHKAGKCKEL.LBIEEGEOJHP;
	}

	private void AHFDAIKGOHE(HKELMGOHKCH IEELGIJIDAL)
	{
		GINAFPMJCDI(IEELGIJIDAL);
		if (IEELGIJIDAL != HAMFKOJNCFB || !NHMPIJJHDCP)
		{
			bool flag = NHMPIJJHDCP && OBPMCNAKECA(HAMFKOJNCFB);
			bool flag2 = OBPMCNAKECA(IEELGIJIDAL);
			bool flag3 = HAMFKOJNCFB == HKELMGOHKCH.Gun;
			HAMFKOJNCFB = IEELGIJIDAL;
			NHMPIJJHDCP = true;
			if (flag && !flag2)
			{
				FGFLCFHHMOB = (flag3 ? JALIIFFOLJB : Vector2.zero);
			}
			if (KFPGBENBMNM != null)
			{
				COEDANMBFLH();
				KFPGBENBMNM.DIMLPEDMIBI?.GNJAEJBHCEL?.EGFDNOOKMMF();
			}
			switch (IEELGIJIDAL)
			{
			case HKELMGOHKCH.Gun:
				IDHOGFBIDJM(AFMNHHPKPNN.Gun);
				PFFKKDLKICL(CAMLJHLLIGJ.Gun);
				break;
			case HKELMGOHKCH.Projectile:
				IDHOGFBIDJM(AFMNHHPKPNN.Projectile);
				PFFKKDLKICL(CAMLJHLLIGJ.Projectile);
				break;
			case HKELMGOHKCH.Skill:
				IDHOGFBIDJM(AFMNHHPKPNN.Skill);
				PFFKKDLKICL(CAMLJHLLIGJ.Skill);
				break;
			case HKELMGOHKCH.SkillCasting:
				LNGFNOODJNE?.ECFHNPBFJCJ(KFLBGIEKMAP: false);
				break;
			case HKELMGOHKCH.RadialMenu:
				LNGFNOODJNE?.ECFHNPBFJCJ(KFLBGIEKMAP: false);
				PFFKKDLKICL(CAMLJHLLIGJ.RadialMenu);
				break;
			case HKELMGOHKCH.UI:
				LNGFNOODJNE?.ECFHNPBFJCJ();
				break;
			case HKELMGOHKCH.Cinematic:
				LNGFNOODJNE?.ECFHNPBFJCJ(KFLBGIEKMAP: false);
				break;
			case HKELMGOHKCH.None:
				LNGFNOODJNE?.ECFHNPBFJCJ(!LBKIEKEGODH.KAKGOBDGHCI());
				break;
			}
			if ((!flag & flag2) && IEELGIJIDAL == HKELMGOHKCH.Gun && FGFLCFHHMOB != Vector2.zero)
			{
				JALIIFFOLJB = FGFLCFHHMOB;
				LNGFNOODJNE?.IBMGHJNFBEJ(JALIIFFOLJB);
				FGFLCFHHMOB = Vector2.zero;
			}
		}
	}

	public void FGEMEAAKNNJ(float PHLIBECGKMO)
	{
		PIOJEIKGIFL.KCKIDBPCFFC.KHDOHAOPMGH = false;
		PIOJEIKGIFL.KNPPFJDMCMI = false;
		PIOJEIKGIFL.KNPLLOCMBHF = false;
		HFLKAAKJPKN();
		KFGCFECCCDK();
		if (JLDANEKNAAH && LNGFNOODJNE != null && KFPGBENBMNM != null)
		{
			JKIPIOGFIEK fEFHBDAHJNK = KFPGBENBMNM.FEFHBDAHJNK;
			if (fEFHBDAHJNK == null || !fEFHBDAHJNK.FOBPJKHOMBP)
			{
				if (JBLHBAIMEIP != AFMNHHPKPNN.Gun)
				{
					GDKCMAGNDDD();
					MAAOFGFAENM();
					MNAKDKPBOME();
				}
				AFMNHHPKPNN key = ((JBLHBAIMEIP == AFMNHHPKPNN.Skill && FGENKJANDDP()) ? AFMNHHPKPNN.SkillSelf : JBLHBAIMEIP);
				if (PDACGFGCGLH == null || !PDACGFGCGLH.TryGetValue(key, out var value) || value == null)
				{
					return;
				}
				for (int i = 0; i < value.Count; i++)
				{
					if (!(value.get_Item(i) is LEEABOJEFFF))
					{
						value.get_Item(i).Update(PIOJEIKGIFL, PHLIBECGKMO);
					}
				}
				NONAPINFLBH = value;
				CFNBIOEHPNH = Time.frameCount;
				AEKNDCJLPHM = PHLIBECGKMO;
				return;
			}
		}
		GDKCMAGNDDD();
		MAAOFGFAENM();
		MNAKDKPBOME();
	}

	private static Vector3 GIEJKHMMEKN(JGKDGILDCHL JDNMKPCKAOB)
	{
		if (!DHGAJOFIMPD(JDNMKPCKAOB))
		{
			return JDNMKPCKAOB.GIHKAGKCKEL.KFPGBENBMNM.COAJIAIFHLN.NNIKPDKALCI;
		}
		return JDNMKPCKAOB.KKDGMJIEMAL;
	}

	private static bool DHEDFHGPKNK(Vector2 HBNPAMGDNCB, out Ray PFBDLDGDKLI)
	{
		Camera camera = DMAIBPDOCDD.GOCAFCKIFMO.BABHLDFLEFC;
		if (camera == null)
		{
			PFBDLDGDKLI = default;
			return false;
		}
		PFBDLDGDKLI = camera.ScreenPointToRay(HBNPAMGDNCB);
		return true;
	}

	private Vector2 IIPFCPIAPAG(KKNLEHECDDI PAICNDDONKG)
	{
		if (NLDKJPFEPHK(PAICNDDONKG, out var MAFGBGEHLBJ))
		{
			return MAFGBGEHLBJ;
		}
		float num = (float)PAICNDDONKG.ENGEDMIMLPD / 100f;
		if (num <= 0f)
		{
			return Vector2.zero;
		}
		Vector3 dMDBHKDPMMO = DLEGNFKMOCN(KFPGBENBMNM);
		dMDBHKDPMMO.y = 0f;
		if (dMDBHKDPMMO.sqrMagnitude < 0.0001f)
		{
			dMDBHKDPMMO = Vector3.forward;
		}
		return BFOEGKCEHFD(dMDBHKDPMMO, num);
	}

	public void BJNGAECLHGD()
	{
		NHMPIJJHDCP = false;
		DPLJBMDBEPK();
	}

	private static void KDKOFJMILEL(JGKDGILDCHL JDNMKPCKAOB, Vector3 MLGHFDJGIDN)
	{
		GKOADLMBFME gKOADLMBFME = JDNMKPCKAOB.GIHKAGKCKEL;
		NOIBENINIII nOIBENINIII = gKOADLMBFME.KFPGBENBMNM;
		GEGBEOJGOOD gEGBEOJGOOD = nOIBENINIII.COAJIAIFHLN.GMBACJEEACH(IDPCGPNFNAE.Client);
		Vector3 gJOAOJHJLOP = nOIBENINIII.PMHMKIEHCNO.GJOAOJHJLOP;
		float num = Mathf.DeltaAngle(JJGIDFDPAHO(gJOAOJHJLOP), JJGIDFDPAHO(MLGHFDJGIDN));
		float num2 = Mathf.DeltaAngle(JJGIDFDPAHO(gEGBEOJGOOD.KJHBGFCCFCE), JJGIDFDPAHO(MLGHFDJGIDN));
		JGKDGILDCHL.EEHKMDOMBAO kCKIDBPCFFC = JDNMKPCKAOB.KCKIDBPCFFC;
		bool flag = kCKIDBPCFFC.KHDOHAOPMGH && kCKIDBPCFFC.JBKOCGAADFA == Time.frameCount;
		Vector3 vector = nOIBENINIII.COAJIAIFHLN.NNIKPDKALCI;
		IMMHIBFHAOP iMMHIBFHAOP = DMAIBPDOCDD.GOCAFCKIFMO;
		Transform transform = nOIBENINIII.MNBPAODDDJG?.AEDJMLFFOEH;
		Vector3 vector2 = iMMHIBFHAOP?.DFAPCLIGAFP(vector) ?? Vector3.zero;
		Vector3 vector3 = ((iMMHIBFHAOP != null && transform != null) ? iMMHIBFHAOP.DFAPCLIGAFP(transform.position) : Vector3.zero);
		Vector3 nECKPKCEBJM = ((iMMHIBFHAOP?.BABHLDFLEFC != null) ? iMMHIBFHAOP.BABHLDFLEFC.transform.position : Vector3.zero);
		IKGIAKKDHIC iKGIAKKDHIC = nOIBENINIII.HPMHAMDGPII?.JMPFMEIHELG;
		LPJAHLFOKKI lPJAHLFOKKI = gKOADLMBFME.IDFDBHGFFID;
		LoggerHelper.Info(IHJGOENKPHH() + " stage=facing" + string.Format(" mode={0} mobile={1} src={2} dirSrc={3}", gKOADLMBFME.LGNMAMABKEF, LBKIEKEGODH.KAKGOBDGHCI(), JDNMKPCKAOB.CAPPJHCJELF ?? "-", JDNMKPCKAOB.IIEPPKDOHCM ?? "-") + $" yaw={BELLMNDHCFN(MLGHFDJGIDN)} pitch={CODNLIJOGAC(MLGHFDJGIDN)} prevAtkYaw={BELLMNDHCFN(gJOAOJHJLOP)} dYaw={num:F1} flip={((Mathf.Abs(num) > 90f) ? 1 : 0)}" + $" bodyYaw={BELLMNDHCFN(gEGBEOJGOOD.KJHBGFCCFCE)} bodyErr={num2:F1}" + " presYaw=" + (flag ? BELLMNDHCFN(kCKIDBPCFFC.NLNIOFKGBOH) : "-") + " presPitch=" + (flag ? CODNLIJOGAC(kCKIDBPCFFC.NLNIOFKGBOH) : "-") + $" hasAimTarget={JDNMKPCKAOB.KNPPFJDMCMI} targetPt={IHBJPHGAGGP(JDNMKPCKAOB.ACMIPPJGMKE)} projPt={IHBJPHGAGGP(JDNMKPCKAOB.AENIELAKGBG)}" + " root=" + IHBJPHGAGGP(vector) + " rootStep=" + (JDNMKPCKAOB.JIBHHJAEALL ? (vector - JDNMKPCKAOB.KKDGMJIEMAL).magnitude.ToString("F3") : "-") + " moveYaw=" + BELLMNDHCFN(nOIBENINIII.COAJIAIFHLN.NMKKOHAHIJE) + " moveInput=" + ((iKGIAKKDHIC != null) ? IHBJPHGAGGP(iKGIAKKDHIC.CCLNPLIBHLP("MoveDirectionKey") * 100f) : "-") + " xhair=" + IHBJPHGAGGP(JDNMKPCKAOB.MHHPGBNNEKJ) + " input=" + IHBJPHGAGGP(kCKIDBPCFFC.MFNIMLPMJMJ) + " footScr=" + IHBJPHGAGGP((Vector2)vector2) + " chestScr=" + IHBJPHGAGGP((Vector2)vector3) + $" xhairToChestPx={((Vector2)vector3 - kCKIDBPCFFC.MFNIMLPMJMJ).magnitude:F0} camPos={IHBJPHGAGGP(nECKPKCEBJM)}" + string.Format(" stick={0} stickLocked={1}", (lPJAHLFOKKI != null) ? IHBJPHGAGGP(lPJAHLFOKKI.PKIKAJDBNDI * 100f) : "-", lPJAHLFOKKI?.KKNGBKKCPIP) + $" assist={DMAIBPDOCDD.LCCKJLDEKND?.PGOIGIPOGLB} magTimer={JDNMKPCKAOB.OLKHINAJNAP:F3} magTgt={MHFCLMFCJOI(JDNMKPCKAOB.AIJNKJKHBNM)}" + " recoilCur=" + IHBJPHGAGGP(JDNMKPCKAOB.HKIFIDMOGKL) + " recoilTgt=" + IHBJPHGAGGP(JDNMKPCKAOB.HHLCIFABFOM) + string.Format(" keepFiring={0} shootHold={1}", nOIBENINIII.ENGDCHEGLNE?.DCIAANEDMHN, iKGIAKKDHIC?.HMJGALHBBFB("ShootHold")) + string.Format(" tac={0}", iKGIAKKDHIC?.HMJGALHBBFB("TacStateKey")) + string.Format(" reload={0} reloadPct={1}", nOIBENINIII.HBGBMHBDPGK?.JHALHJAIKAG, (nOIBENINIII.HBGBMHBDPGK != null) ? nOIBENINIII.HBGBMHBDPGK.LJBAELEIPBM.ToString("F2") : "-") + $" canFire={nOIBENINIII.GOOJKACKHMK?.EFIKNIMGMJN()}");
		Vector3 nNMMEPDOHAB = gEGBEOJGOOD.KJHBGFCCFCE;
		string text = HILBPGICJLD("mag", JDNMKPCKAOB.AIJNKJKHBNM, vector, iMMHIBFHAOP, MLGHFDJGIDN, nNMMEPDOHAB, out var IGFKPBJPEDH, out var AAIPHKOGGEO);
		Camera camera = iMMHIBFHAOP?.BABHLDFLEFC;
		Vector2 vector4 = ((IGFKPBJPEDH && camera != null && IMDCAJAMPMP(camera, JDNMKPCKAOB.AIJNKJKHBNM, out var OKEJNPGHLKM, out var CKGHCEKCCJG)) ? KOHMHMGJKCC(JDNMKPCKAOB, camera, OKEJNPGHLKM, CKGHCEKCCJG) : AAIPHKOGGEO);
		LoggerHelper.Info(IHJGOENKPHH() + " stage=target" + text + (IGFKPBJPEDH ? ($" magGoal={IHBJPHGAGGP(vector4)} inputToGoalPx={(kCKIDBPCFFC.MFNIMLPMJMJ - vector4).magnitude:F0} goalToSelfPx={(vector4 - (Vector2)vector3).magnitude:F0}" + $" inputToMagPx={(kCKIDBPCFFC.MFNIMLPMJMJ - AAIPHKOGGEO).magnitude:F0} dispToMagPx={(JDNMKPCKAOB.MHHPGBNNEKJ - AAIPHKOGGEO).magnitude:F0}") : string.Empty) + " stbPt=" + ((flag && kCKIDBPCFFC.KKGEHCPMFDC.HasValue) ? IHBJPHGAGGP(kCKIDBPCFFC.KKGEHCPMFDC.Value) : "-"));
	}

	private bool BMGAPCKPIMC()
	{
		if (KFPGBENBMNM.HBGBMHBDPGK.JHALHJAIKAG)
		{
			return false;
		}
		if (!KFPGBENBMNM.GOOJKACKHMK.EFIKNIMGMJN())
		{
			return false;
		}
		return KFPGBENBMNM.ENGDCHEGLNE.DCIAANEDMHN;
	}

	private static Vector3 LJEIIBPLFMP(NOIBENINIII PEGKPGKABMP, KKNLEHECDDI PAICNDDONKG, Vector3 PLBJLNMMDCI, List<Vector3> LJOKKHADJFE = null)
	{
		LJOKKHADJFE?.Clear();
		if (PAICNDDONKG.OHPDLAHCJOC == DPKLNJOEOHC.Self || PAICNDDONKG.AMJHCLECJOJ != 1)
		{
			return PLBJLNMMDCI;
		}
		Transform transform = ((PAICNDDONKG.ELPFEECGDKB != 0) ? PEGKPGKABMP.NKGLAKNLJJM.GNGLOGNENCG(PAICNDDONKG.ELPFEECGDKB) : null);
		Vector3 cONEILLICCH = ((transform != null) ? PEGKPGKABMP.MNBPAODDDJG.PKNPDOIMKPJ(transform.position, PEGKPGKABMP) : PEGKPGKABMP.MNBPAODDDJG.HIEPCEDGLJI(PEGKPGKABMP));
		NOPECNBKLGJ nOPECNBKLGJ = NOPECNBKLGJ.IMEHFOJFKKB;
		return ENCAHCDECGJ.NPDCGEFDDAD(cONEILLICCH, PLBJLNMMDCI, nOPECNBKLGJ.GOPIDLJLKKK, nOPECNBKLGJ.HKMJKEEAFEM, PEGKPGKABMP, LJOKKHADJFE);
	}

	private void NIEPBAHFJHB(Vector2 OPADFCOKLIM)
	{
		GDKCMAGNDDD();
		JALIIFFOLJB = OPADFCOKLIM;
		CEGHFBOKLJK = OPADFCOKLIM;
	}

	private static string HILBPGICJLD(string LCHEENAAGGA, NOIBENINIII ILCDDLDDHCM, Vector3 IIHMKDNGOAA, IMMHIBFHAOP GIBEMJKOOOI, Vector3 MLGHFDJGIDN, Vector3 NNMMEPDOHAB, out bool IGFKPBJPEDH, out Vector2 AAIPHKOGGEO)
	{
		IGFKPBJPEDH = false;
		AAIPHKOGGEO = Vector2.zero;
		if (ILCDDLDDHCM == null || ILCDDLDDHCM.COAJIAIFHLN == null)
		{
			return " " + LCHEENAAGGA + "=-";
		}
		Vector3 vector = ILCDDLDDHCM.COAJIAIFHLN.NNIKPDKALCI;
		Vector3 gLMFLEDLPEK = vector - IIHMKDNGOAA;
		float num = JJGIDFDPAHO(gLMFLEDLPEK);
		Transform transform = ILCDDLDDHCM.MNBPAODDDJG?.AEDJMLFFOEH;
		IGFKPBJPEDH = GIBEMJKOOOI != null && transform != null;
		if (IGFKPBJPEDH)
		{
			AAIPHKOGGEO = GIBEMJKOOOI.DFAPCLIGAFP(transform.position);
		}
		return $" {LCHEENAAGGA}={ILCDDLDDHCM.DECAHODEMEC} {LCHEENAAGGA}Pos={IHBJPHGAGGP(vector)} {LCHEENAAGGA}Hz={new Vector2(gLMFLEDLPEK.x, gLMFLEDLPEK.z).magnitude:F2} {LCHEENAAGGA}Dy={gLMFLEDLPEK.y:F2}" + $" {LCHEENAAGGA}Bearing={num:F1} {LCHEENAAGGA}MoveYaw={BELLMNDHCFN(ILCDDLDDHCM.COAJIAIFHLN.NMKKOHAHIJE)} {LCHEENAAGGA}Dead={ILCDDLDDHCM.OOKDOHDEFMC}" + " " + LCHEENAAGGA + "ChestScr=" + (IGFKPBJPEDH ? IHBJPHGAGGP(AAIPHKOGGEO) : "-") + $" {LCHEENAAGGA}AimErr={Mathf.DeltaAngle(num, JJGIDFDPAHO(MLGHFDJGIDN)):F1} {LCHEENAAGGA}BodyErr={Mathf.DeltaAngle(num, JJGIDFDPAHO(NNMMEPDOHAB)):F1}";
	}

	private void LGACKBLNHEP(Vector2 MAFGBGEHLBJ, float IMBGHNGAEPK)
	{
		if (DGMAHHPGEOP(KFPGBENBMNM.COAJIAIFHLN.NNIKPDKALCI, MAFGBGEHLBJ, IMBGHNGAEPK, out var HBNPAMGDNCB))
		{
			JALIIFFOLJB = HBNPAMGDNCB;
			CEGHFBOKLJK = HBNPAMGDNCB;
			PIOJEIKGIFL.MHHPGBNNEKJ = HBNPAMGDNCB;
			PIOJEIKGIFL.ENFOBGKFGID = (HBNPAMGDNCB - FCNHELEDFFF / 2f).normalized;
			LNGFNOODJNE?.IBMGHJNFBEJ(HBNPAMGDNCB);
		}
	}

	private void LDJELBAJIHF(bool GJALMEEPINC, Vector2 MAFGBGEHLBJ)
	{
		if (GJALMEEPINC)
		{
			LNGFNOODJNE?.NOCJCLHADHL();
		}
		else if (UnityEngine.Random.Range(0, 1001) <= KFPGBENBMNM.MFIOGNJJLCB.JOKJKBCBJAG(7030))
		{
			LNGFNOODJNE?.NOCJCLHADHL();
		}
		DMAIBPDOCDD.GOCAFCKIFMO.HCGLOFLPFAM((float)KFPGBENBMNM.MFIOGNJJLCB.JOKJKBCBJAG(7035) / 1000f, -MAFGBGEHLBJ);
	}

	private static Vector3 HIBMOFBHNIF(Vector3 PLBJLNMMDCI, Vector3 PDMJDBLAMGI)
	{
		if (ENCAHCDECGJ.KAGMKEJJFNH(PLBJLNMMDCI - PDMJDBLAMGI * 2f, PLBJLNMMDCI + PDMJDBLAMGI * 2f, out var CDDENBGIPKG))
		{
			return CDDENBGIPKG;
		}
		return PLBJLNMMDCI;
	}

	private void MNAKDKPBOME()
	{
		PIOJEIKGIFL.JOFJAIEFNOB = false;
		PIOJEIKGIFL.LFANJABLAFB = false;
		PIOJEIKGIFL.DFAMKFJHJPN = 0f;
		PIOJEIKGIFL.HIBOPCFEJPH = 0f;
		PIOJEIKGIFL.AIJNKJKHBNM = null;
		PIOJEIKGIFL.OLKHINAJNAP = 0f;
	}

	private void IJCINCPBPOP(bool GJALMEEPINC)
	{
		Vector2 gNFJJBNFJOL = HDBPLPIMPIL();
		Vector2 mAFGBGEHLBJ = FAHOOOBPMPG();
		Vector2 lNMBPJHDCHD = LAAJGIMJFAC.DJJGKGGGECJ(gNFJJBNFJOL, mAFGBGEHLBJ);
		lNMBPJHDCHD = KNLNHPIJHHG(lNMBPJHDCHD);
		if (IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.AimTurnProbe))
		{
			KLELDLJCBHC kLELDLJCBHC = IBEPCIFPGHN.CCCCIFLEDCH?.GMAICDBKAAG ?? KLELDLJCBHC.KFEPNBEHGIC;
			LoggerHelper.Info(IHJGOENKPHH() + $" stage=fire first={GJALMEEPINC} sample=({gNFJJBNFJOL.x:F1},{gNFJJBNFJOL.y:F1})" + $" dir=({mAFGBGEHLBJ.x:F2},{mAFGBGEHLBJ.y:F2}) dirAng={Mathf.Atan2(mAFGBGEHLBJ.x, mAFGBGEHLBJ.y) * 57.29578f:F1} delta=({lNMBPJHDCHD.x:F1},{lNMBPJHDCHD.y:F1})" + " recoilTgt=" + IHBJPHGAGGP(PIOJEIKGIFL.HHLCIFABFOM) + " recoilCur=" + IHBJPHGAGGP(PIOJEIKGIFL.HKIFIDMOGKL) + " aimLineYaw=" + (kLELDLJCBHC.AFFJPPPMDLD ? BELLMNDHCFN(kLELDLJCBHC.NLNIOFKGBOH) : "-"));
		}
		LDJELBAJIHF(GJALMEEPINC, mAFGBGEHLBJ);
		PIOJEIKGIFL.OFDFKEHDBCL = true;
		PIOJEIKGIFL.CMKHMPDPHPP = false;
	}

	private void ECEAKFACHAO(bool HFLLJOMODIO)
	{
		LNGFNOODJNE.EPOCFEKLAGI(HFLLJOMODIO);
	}

	private void ENEHKNJDOMC()
	{
		Camera camera = DMAIBPDOCDD.GOCAFCKIFMO?.BABHLDFLEFC;
		Transform transform = KFPGBENBMNM?.DIMLPEDMIBI?.FMFKPIGFEJD;
		if (KFPGBENBMNM?.COAJIAIFHLN == null || transform == null || camera == null)
		{
			PIOJEIKGIFL.JIBHHJAEALL = false;
			return;
		}
		Vector3 vector = KFPGBENBMNM.COAJIAIFHLN.NNIKPDKALCI;
		Transform transform2 = KFPGBENBMNM.MNBPAODDDJG?.AEDJMLFFOEH;
		PIOJEIKGIFL.KKDGMJIEMAL = vector;
		PIOJEIKGIFL.NCGFKKAFEBE = ((transform2 != null) ? transform2.position : vector);
		PIOJEIKGIFL.JNGCPDJCEGP = transform.up;
		PIOJEIKGIFL.NHLLFMNAGDM = ((transform2 != null) ? transform2.forward : Vector3.forward);
		PIOJEIKGIFL.GKJCAAEHOHE = transform2;
		PIOJEIKGIFL.GGMLPBEDLNB = camera;
		PIOJEIKGIFL.PBOJLCFFANB = Time.frameCount;
		PIOJEIKGIFL.JIBHHJAEALL = true;
	}

	private static bool GNJPBCOEPJA(JGKDGILDCHL JDNMKPCKAOB, out Vector3 LHGJBGIMICH)
	{
		if (GAIFGGEOLOD(JDNMKPCKAOB, out LHGJBGIMICH))
		{
			return true;
		}
		return DJJOPFBMIOM(JDNMKPCKAOB, out LHGJBGIMICH);
	}

	private bool FGENKJANDDP()
	{
		ALEKCAELCAI aLEKCAELCAI = KFPGBENBMNM?.GPOLBJDHLIF;
		if (aLEKCAELCAI != null && aLEKCAELCAI.MAGMCNKMKJF.Count > 0)
		{
			return aLEKCAELCAI.MAGMCNKMKJF.get_Item(0).OHPDLAHCJOC == DPKLNJOEOHC.Self;
		}
		return false;
	}

	private static bool NLGDNJIIJPB(NOIBENINIII PEGKPGKABMP, KKNLEHECDDI PAICNDDONKG, Vector2 OPADFCOKLIM, out Vector3 PLBJLNMMDCI, out Vector3 PDMJDBLAMGI, List<Vector3> LJOKKHADJFE = null)
	{
		LJOKKHADJFE?.Clear();
		PLBJLNMMDCI = default;
		PDMJDBLAMGI = default;
		if (!DHEDFHGPKNK(OPADFCOKLIM, out var PFBDLDGDKLI))
		{
			return false;
		}
		PDMJDBLAMGI = PFBDLDGDKLI.direction;
		PLBJLNMMDCI = NLFHLJHPLAB(PFBDLDGDKLI, Vector3.up, PEGKPGKABMP.COAJIAIFHLN.NNIKPDKALCI, DLEGNFKMOCN(PEGKPGKABMP));
		PLBJLNMMDCI = HIBMOFBHNIF(PLBJLNMMDCI, PFBDLDGDKLI.direction);
		PLBJLNMMDCI = HKIKIGJKLFE(PLBJLNMMDCI, PEGKPGKABMP.COAJIAIFHLN.NNIKPDKALCI, PAICNDDONKG.ENGEDMIMLPD);
		PLBJLNMMDCI = LJEIIBPLFMP(PEGKPGKABMP, PAICNDDONKG, PLBJLNMMDCI, LJOKKHADJFE);
		return true;
	}
}
