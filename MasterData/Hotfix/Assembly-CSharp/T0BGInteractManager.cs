using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using Framework.Model;
using GF2.Message;
using GF2.Timeline;
using Sirenix.Utilities;
using UI._3DModel.FacilityBarrack.FacilityLoungeModelInteract;
using UniRx;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Playables;
using UnityEngine.Timeline;
using UnityEngine.UI;

public class T0BGInteractManager : MonoBehaviour
{
	public class HKFJAMHGKOF
	{
		[CompilerGenerated]
		private sealed class JCJLDHANGGP
		{
			public ReplaceableModel replaceableModel;

			public HKFJAMHGKOF _003C_003E4__this;

			public JCJLDHANGGP()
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

			internal void GHBMCDFHCGP()
			{
				_003C_003E4__this.IPNPBENABOJ = true;
				if (replaceableModel != null)
				{
					replaceableModel.BNIOFKDKPDG(_003C_003E4__this.OEGLBDKGBPP);
				}
				if (T0BGHelper.IMEHFOJFKKB.isGachaModel)
				{
					T0BGHelper.NGEGBPHNAND.GHJFMBBELKG();
				}
			}
		}

		private OGICBECHJNO ENIIOPMPDCL;

		private GameObject JPPCHAGOINM;

		private bool IPNPBENABOJ;

		private GNJOFDCNIGG BGAGNCEGKPN;

		private GNJOFDCNIGG MPCHCHOBNJH;

		private List<GNJOFDCNIGG> DHIAPCLLELE;

		private string FPFCOOPCMAB;

		private bool OEGLBDKGBPP;

		private IDisposable DGMGFLBKJKH;

		private float MNHCEPPNDMD = 0.5f;

		public void GCOIBHGFMOC()
		{
			DGMGFLBKJKH?.Dispose();
			if (null != JPPCHAGOINM)
			{
				Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(JPPCHAGOINM);
			}
			IPNPBENABOJ = false;
			BGAGNCEGKPN?.GCOIBHGFMOC();
			if (DHIAPCLLELE == null)
			{
				return;
			}
			foreach (GNJOFDCNIGG item in DHIAPCLLELE)
			{
				item?.GCOIBHGFMOC();
			}
		}

		public HKFJAMHGKOF(uint EIFIHFOMFMN)
		{
			ENIIOPMPDCL = LKPKEOCIFAI.MMHALPADLPJ.GetDataById(EIFIHFOMFMN);
			OEGLBDKGBPP = false;
			PKHMKFFEIDF();
			JFLPMMLFICA();
		}

		public void ELGNMIKOJMF(int JFDBEBMJNEE)
		{
			JPPCHAGOINM.KJKHOEOBEPE(JLDANEKNAAH: true);
			T0BGHelper.BADPPCHNNMM.BDFHPABDAFO();
			MPCHCHOBNJH?.FANBMNGPLKC();
			GNJOFDCNIGG gNJOFDCNIGG = DHIAPCLLELE.get_Item(JFDBEBMJNEE);
			gNJOFDCNIGG.PADJHECFOCO();
			MPCHCHOBNJH = gNJOFDCNIGG;
		}

		public void LGJAOMCNGHL()
		{
			if (null == JPPCHAGOINM)
			{
				return;
			}
			LODCustomGroup component = JPPCHAGOINM.GetComponent<LODCustomGroup>();
			if (JPPCHAGOINM.GetComponent<ReplaceableModel>() != null && null != component && T0BGHelper.T0BGClothesData != null)
			{
				uint bOJJGFHKMGJ = T0BGHelper.T0BGClothesData.BJHIGAPDGBP;
				bool pKADNNLDGKN = false;
				if (EPCKMJBLJAD(out var DMLAAAJAFLL))
				{
					pKADNNLDGKN = DMLAAAJAFLL.ShowShoe;
				}
				OCPKOJOMJJE.AABFLHBICFC(JPPCHAGOINM, 0, DPAAPGDMIKK.HOHCDIKOPPK(bOJJGFHKMGJ, 0u, pKADNNLDGKN));
			}
		}

		public bool GHJFMBBELKG()
		{
			if (T0BGHelper.IMEHFOJFKKB.isGachaModel)
			{
				if (null == JPPCHAGOINM)
				{
					return false;
				}
				if (!IPNPBENABOJ)
				{
					return false;
				}
				if (DHIAPCLLELE == null || DHIAPCLLELE.Count == 0)
				{
					return false;
				}
				foreach (GNJOFDCNIGG item in DHIAPCLLELE)
				{
					if (!item.HKIAHPPIIPP())
					{
						return false;
					}
				}
				NAPEBHPKMDG();
				return true;
			}
			if (null == JPPCHAGOINM)
			{
				return false;
			}
			if (BGAGNCEGKPN == null)
			{
				return false;
			}
			if (DHIAPCLLELE == null || DHIAPCLLELE.Count == 0)
			{
				return false;
			}
			if (!BGAGNCEGKPN.HKIAHPPIIPP())
			{
				return false;
			}
			foreach (GNJOFDCNIGG item2 in DHIAPCLLELE)
			{
				if (!item2.HKIAHPPIIPP())
				{
					return false;
				}
			}
			NAPEBHPKMDG();
			return true;
		}

		public void NDOKAFPIALO()
		{
			BGAGNCEGKPN?.FANBMNGPLKC();
			if (DHIAPCLLELE != null)
			{
				foreach (GNJOFDCNIGG item in DHIAPCLLELE)
				{
					item.FANBMNGPLKC();
				}
			}
			MDKBODKNBCN();
		}

		private void NEFDKBPDPIG(int JFDBEBMJNEE)
		{
			GNJOFDCNIGG mPCHCHOBNJH = MPCHCHOBNJH;
			GNJOFDCNIGG gNJOFDCNIGG = DHIAPCLLELE.get_Item(JFDBEBMJNEE);
			gNJOFDCNIGG.PADJHECFOCO();
			T0BGHelper.BADPPCHNNMM.BDFHPABDAFO();
			T0BGHelper.BADPPCHNNMM.PPCBHCDODMI(mPCHCHOBNJH.OPOELKGCFDB, gNJOFDCNIGG.OPOELKGCFDB, MNHCEPPNDMD);
			mPCHCHOBNJH.FANBMNGPLKC();
			MPCHCHOBNJH = gNJOFDCNIGG;
			CNPMPAFCHIG();
		}

		public void NAPEBHPKMDG()
		{
			BGAGNCEGKPN?.NAPEBHPKMDG(this);
			foreach (GNJOFDCNIGG item in DHIAPCLLELE)
			{
				item.NAPEBHPKMDG(this);
			}
			MDKBODKNBCN();
		}

		[CompilerGenerated]
		private void MPNHHFDMAJP(long EPKAPFGDHLC)
		{
			LJODHJGCBIC(PFGMEKLGMNF: true);
		}

		public void PEGMCKKFPEO(bool ALGHBMGKHLO)
		{
			OEGLBDKGBPP = ALGHBMGKHLO;
		}

		[CompilerGenerated]
		private void DMGLPLPMKDL(string LJOKKHADJFE, UnityEngine.Object BPNAMLNEDMJ, object LCHDHKPOFMB)
		{
			JCJLDHANGGP CS_0024_003C_003E8__locals7 = new JCJLDHANGGP();
			CS_0024_003C_003E8__locals7._003C_003E4__this = this;
			if (BPNAMLNEDMJ != null)
			{
				JPPCHAGOINM = BPNAMLNEDMJ as GameObject;
				if (null == JPPCHAGOINM)
				{
					return;
				}
				if (!(null != JPPCHAGOINM.transform.parent))
				{
					Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(JPPCHAGOINM);
					return;
				}
			}
			JPPCHAGOINM.KJKHOEOBEPE(BGAGNCEGKPN != null && BGAGNCEGKPN.HKIAHPPIIPP() && BGAGNCEGKPN.GCKEKIHDCJN());
			T0BGHelper.NGEGBPHNAND.GHJFMBBELKG();
			CS_0024_003C_003E8__locals7.replaceableModel = JPPCHAGOINM.GetComponent<ReplaceableModel>();
			if (CS_0024_003C_003E8__locals7.replaceableModel != null && T0BGHelper.T0BGClothesData != null)
			{
				uint bOJJGFHKMGJ = T0BGHelper.T0BGClothesData.BJHIGAPDGBP;
				OCPKOJOMJJE.AABFLHBICFC(JPPCHAGOINM, 0, DPAAPGDMIKK.HOHCDIKOPPK(bOJJGFHKMGJ, 0u));
			}
			LODCustomGroup component = JPPCHAGOINM.GetComponent<LODCustomGroup>();
			if (null != component)
			{
				component.FMIGCLBEFLP(0, BOGLNCMNGGG: false, EEDDFJCHJJD: false, () =>
				{
					CS_0024_003C_003E8__locals7._003C_003E4__this.IPNPBENABOJ = true;
					if (CS_0024_003C_003E8__locals7.replaceableModel != null)
					{
						CS_0024_003C_003E8__locals7.replaceableModel.BNIOFKDKPDG(CS_0024_003C_003E8__locals7._003C_003E4__this.OEGLBDKGBPP);
					}
					if (T0BGHelper.IMEHFOJFKKB.isGachaModel)
					{
						T0BGHelper.NGEGBPHNAND.GHJFMBBELKG();
					}
				});
				component.FOILKELLMPC(0);
			}
			OCPKOJOMJJE.IBHLNCGFODE(JPPCHAGOINM, KBEBLHEANKM.HFBHJCMDEBI, DEGIKJNDPNE: true);
		}

		private void MDKBODKNBCN()
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(1397u, null);
			if (T0BGHelper.IMEHFOJFKKB.isGachaModel)
			{
				ELGNMIKOJMF(0);
			}
			else if (T0BGHelper.KHPDGIENGMN)
			{
				DGMGFLBKJKH?.Dispose();
				if (MPCHCHOBNJH != null)
				{
					MPCHCHOBNJH.FANBMNGPLKC();
					MPCHCHOBNJH = null;
				}
				MPCHCHOBNJH = BGAGNCEGKPN;
				JPPCHAGOINM.KJKHOEOBEPE(JLDANEKNAAH: true);
				BGAGNCEGKPN.PADJHECFOCO();
				CNPMPAFCHIG();
			}
		}

		public GameObject MJGDCGLIBFF()
		{
			return JPPCHAGOINM;
		}

		public bool EPCKMJBLJAD(out FacilityLoungeModelShoe DMLAAAJAFLL)
		{
			if (MPCHCHOBNJH == null || !MPCHCHOBNJH.OPOELKGCFDB)
			{
				DMLAAAJAFLL = null;
				return false;
			}
			DMLAAAJAFLL = MPCHCHOBNJH.OPOELKGCFDB.GetComponent<FacilityLoungeModelShoe>();
			return DMLAAAJAFLL;
		}

		private void JFLPMMLFICA()
		{
			if (ENIIOPMPDCL == null || ENIIOPMPDCL.CJLDFLGBEMG.IsNullOrWhitespace() || ENIIOPMPDCL.DOHENJNBHGB == null || ENIIOPMPDCL.DOHENJNBHGB.Length == 0)
			{
				return;
			}
			if (T0BGHelper.IMEHFOJFKKB.isGachaModel)
			{
				DHIAPCLLELE = new List<GNJOFDCNIGG>();
				DHIAPCLLELE.Add(new GNJOFDCNIGG(FPFCOOPCMAB, ENIIOPMPDCL.DOHENJNBHGB[0], 0));
				return;
			}
			BGAGNCEGKPN = new GNJOFDCNIGG(FPFCOOPCMAB, ENIIOPMPDCL.CJLDFLGBEMG, -1);
			DHIAPCLLELE = new List<GNJOFDCNIGG>();
			for (int i = 0; i < ENIIOPMPDCL.DOHENJNBHGB.Count; i++)
			{
				string hDMDHPJBBHP = ENIIOPMPDCL.DOHENJNBHGB[i];
				DHIAPCLLELE.Add(new GNJOFDCNIGG(FPFCOOPCMAB, hDMDHPJBBHP, i));
			}
		}

		public void LJODHJGCBIC(bool PFGMEKLGMNF)
		{
			if (MPCHCHOBNJH != null)
			{
				bool flag = PFGMEKLGMNF && !MPCHCHOBNJH.IJNCFLMAJLB;
				if (MPCHCHOBNJH.JPAKLGJACLA() | flag)
				{
					int jFDBEBMJNEE = (MPCHCHOBNJH.JGHOMMNALCB + 1) % DHIAPCLLELE.Count;
					NEFDKBPDPIG(jFDBEBMJNEE);
				}
			}
		}

		public bool GCKEKIHDCJN()
		{
			if (BGAGNCEGKPN != null && BGAGNCEGKPN.HKIAHPPIIPP() && BGAGNCEGKPN.GCKEKIHDCJN())
			{
				return true;
			}
			foreach (GNJOFDCNIGG item in DHIAPCLLELE)
			{
				if (item != null && item.HKIAHPPIIPP() && item.GCKEKIHDCJN())
				{
					return true;
				}
			}
			return false;
		}

		private void PKHMKFFEIDF()
		{
			if (ENIIOPMPDCL == null)
			{
				return;
			}
			FPFCOOPCMAB = ENIIOPMPDCL.DOBECFGDNCH;
			if (FPFCOOPCMAB.IsNullOrWhitespace())
			{
				return;
			}
			Singleton<JIHMNDGPNMF>.Instance.EOHFFFHFAKI(FPFCOOPCMAB, (string LJOKKHADJFE, UnityEngine.Object BPNAMLNEDMJ, object LCHDHKPOFMB) =>
			{
				JCJLDHANGGP CS_0024_003C_003E8__locals7 = new JCJLDHANGGP();
				CS_0024_003C_003E8__locals7._003C_003E4__this = this;
				if (BPNAMLNEDMJ != null)
				{
					JPPCHAGOINM = BPNAMLNEDMJ as GameObject;
					if (null == JPPCHAGOINM)
					{
						return;
					}
					if (!(null != JPPCHAGOINM.transform.parent))
					{
						Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(JPPCHAGOINM);
						return;
					}
				}
				JPPCHAGOINM.KJKHOEOBEPE(BGAGNCEGKPN != null && BGAGNCEGKPN.HKIAHPPIIPP() && BGAGNCEGKPN.GCKEKIHDCJN());
				T0BGHelper.NGEGBPHNAND.GHJFMBBELKG();
				CS_0024_003C_003E8__locals7.replaceableModel = JPPCHAGOINM.GetComponent<ReplaceableModel>();
				if (CS_0024_003C_003E8__locals7.replaceableModel != null && T0BGHelper.T0BGClothesData != null)
				{
					uint bOJJGFHKMGJ = T0BGHelper.T0BGClothesData.BJHIGAPDGBP;
					OCPKOJOMJJE.AABFLHBICFC(JPPCHAGOINM, 0, DPAAPGDMIKK.HOHCDIKOPPK(bOJJGFHKMGJ, 0u));
				}
				LODCustomGroup component = JPPCHAGOINM.GetComponent<LODCustomGroup>();
				if (null != component)
				{
					component.FMIGCLBEFLP(0, BOGLNCMNGGG: false, EEDDFJCHJJD: false, () =>
					{
						CS_0024_003C_003E8__locals7._003C_003E4__this.IPNPBENABOJ = true;
						if (CS_0024_003C_003E8__locals7.replaceableModel != null)
						{
							CS_0024_003C_003E8__locals7.replaceableModel.BNIOFKDKPDG(CS_0024_003C_003E8__locals7._003C_003E4__this.OEGLBDKGBPP);
						}
						if (T0BGHelper.IMEHFOJFKKB.isGachaModel)
						{
							T0BGHelper.NGEGBPHNAND.GHJFMBBELKG();
						}
					});
					component.FOILKELLMPC(0);
				}
				OCPKOJOMJJE.IBHLNCGFODE(JPPCHAGOINM, KBEBLHEANKM.HFBHJCMDEBI, DEGIKJNDPNE: true);
			}, null, T0BGHelper.NGEGBPHNAND.OIKJKOAJIEK.transform);
		}

		private void CNPMPAFCHIG()
		{
			if (MPCHCHOBNJH.IJNCFLMAJLB || !MPCHCHOBNJH.HKIAHPPIIPP())
			{
				DGMGFLBKJKH?.Dispose();
				return;
			}
			double num = MPCHCHOBNJH.OBLHCKDDDBP();
			DGMGFLBKJKH?.Dispose();
			DGMGFLBKJKH = Observable.Timer(TimeSpan.FromSeconds(num - (double)MNHCEPPNDMD)).Subscribe((long EPKAPFGDHLC) =>
			{
				LJODHJGCBIC(PFGMEKLGMNF: true);
			});
		}
	}

	public class GNJOFDCNIGG
	{
		private PlayableDirector PNHOJDIPEBI;

		[CompilerGenerated]
		private int KIDODLABFEO__BackingField;

		private bool MIDMLNFKFHG;

		private string GIFCBPJGECN = "Assets/Cutscene/3D/Common/Timeline/CommandCenterBack/{0}/{1}.prefab";

		private HKFJAMHGKOF CJAIJDCBFGK;

		public PlayableDirector OPOELKGCFDB => PNHOJDIPEBI;

		public int JGHOMMNALCB
		{
			[CompilerGenerated]
			get
			{
				return KIDODLABFEO__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				KIDODLABFEO__BackingField = value;
			}
		}

		public bool IJNCFLMAJLB => MIDMLNFKFHG;

		public bool GCKEKIHDCJN()
		{
			if (null == PNHOJDIPEBI)
			{
				return false;
			}
			if (!PNHOJDIPEBI.gameObject.activeSelf)
			{
				return false;
			}
			return PNHOJDIPEBI.state == PlayState.Playing;
		}

		public void PADJHECFOCO(float LMPKNNDBFFF = 0f)
		{
			if (null == PNHOJDIPEBI)
			{
				return;
			}
			PNHOJDIPEBI.gameObject.KJKHOEOBEPE(JLDANEKNAAH: true);
			if (LMPKNNDBFFF >= 0f)
			{
				PNHOJDIPEBI.time = LMPKNNDBFFF;
			}
			PNHOJDIPEBI.Play();
			if (CJAIJDCBFGK != null)
			{
				FacilityLoungeModelShoe component = PNHOJDIPEBI.GetComponent<FacilityLoungeModelShoe>();
				if (component != null)
				{
					CJAIJDCBFGK.PEGMCKKFPEO(component.ShowShoe);
				}
				BNBIEELLEML.PEGMCKKFPEO(CJAIJDCBFGK.MJGDCGLIBFF(), DKBJPIPBDLG.Fight, component, GNCJPHAPFOE: true);
				BNBIEELLEML.JHCNOAHBGPO(CJAIJDCBFGK.MJGDCGLIBFF(), LABOCOANOLJ: true, component);
			}
		}

		public void FANBMNGPLKC()
		{
			if (!(null == PNHOJDIPEBI))
			{
				PNHOJDIPEBI.gameObject.KJKHOEOBEPE(JLDANEKNAAH: false);
			}
		}

		public double OBLHCKDDDBP()
		{
			return PNHOJDIPEBI.playableAsset.duration;
		}

		public void GCOIBHGFMOC()
		{
			if (null != PNHOJDIPEBI)
			{
				Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(PNHOJDIPEBI.gameObject);
			}
		}

		public GNJOFDCNIGG(string KEPFOCNKMLC, string HDMDHPJBBHP, int JFDBEBMJNEE)
		{
			JGHOMMNALCB = JFDBEBMJNEE;
			string lJOKKHADJFE = string.Format(GIFCBPJGECN, KEPFOCNKMLC, HDMDHPJBBHP);
			Singleton<AHLDGDCHIPA>.Instance.IJKAHFLAHLG(lJOKKHADJFE, (string LJOKKHADJFE, UnityEngine.Object BPNAMLNEDMJ, object LCHDHKPOFMB) =>
			{
				if (BPNAMLNEDMJ != null)
				{
					GameObject gameObject = BPNAMLNEDMJ as GameObject;
					if (!(gameObject == null))
					{
						if (!(null != gameObject.transform.parent))
						{
							Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(gameObject);
						}
						else
						{
							T0BGHelper.NGEGBPHNAND.EEACFPBAJJP(gameObject);
							gameObject.KJKHOEOBEPE(JLDANEKNAAH: false);
							if (T0BGHelper.T0BGClothesData != null)
							{
								BMMDFPOMILL.EAFKFOIONPD(gameObject, T0BGHelper.T0BGClothesData.BJHIGAPDGBP, Singleton<KDNAIFILDIH>.Instance.PLJBOAFEJDA(T0BGHelper.T0BGClothesData.IHCHOJFOAAJ, 2u));
							}
							PNHOJDIPEBI = gameObject.GetComponent<PlayableDirector>();
							MIDMLNFKFHG = PNHOJDIPEBI.extrapolationMode == DirectorWrapMode.Loop;
							T0BGHelper.NGEGBPHNAND.GHJFMBBELKG();
						}
					}
				}
			}, null, T0BGHelper.NGEGBPHNAND.OIKJKOAJIEK.transform);
		}

		public bool JPAKLGJACLA()
		{
			if (MIDMLNFKFHG)
			{
				return true;
			}
			return !GCKEKIHDCJN();
		}

		public void NAPEBHPKMDG(HKFJAMHGKOF FPGEFLMBLHH)
		{
			CJAIJDCBFGK = FPGEFLMBLHH;
			foreach (PlayableBinding output in PNHOJDIPEBI.playableAsset.outputs)
			{
				if (null == output.sourceObject)
				{
					continue;
				}
				if (output.sourceObject.GetType() == typeof(AnimationTrack))
				{
					if (output.streamName == "Character" && FPGEFLMBLHH.MJGDCGLIBFF() != null)
					{
						PNHOJDIPEBI.SetGenericBinding(output.sourceObject, FPGEFLMBLHH.MJGDCGLIBFF().GetComponent<Animator>());
					}
				}
				else
				{
					if (!(output.sourceObject.GetType() == typeof(LoadEffectTrack)))
					{
						continue;
					}
					if (PNHOJDIPEBI.GetGenericBinding(output.sourceObject) == null && FPGEFLMBLHH.MJGDCGLIBFF() != null)
					{
						PNHOJDIPEBI.SetGenericBinding(output.sourceObject, FPGEFLMBLHH.MJGDCGLIBFF().GetComponent<ModelLgpBehaviour>());
					}
					LoadEffectTrack loadEffectTrack = output.sourceObject as LoadEffectTrack;
					if (!(loadEffectTrack != null))
					{
						continue;
					}
					foreach (TimelineClip clip in loadEffectTrack.GetClips())
					{
						if (clip.asset is LoadEffectClip loadEffectClip)
						{
							loadEffectClip.DLMMFBOMLCK(T0BGHelper.T0BGClothesData.HACANAMJBIG);
						}
					}
				}
			}
		}

		public bool HKIAHPPIIPP()
		{
			return PNHOJDIPEBI != null;
		}

		[CompilerGenerated]
		private void EKAHNKMHIPF(string LJOKKHADJFE, UnityEngine.Object BPNAMLNEDMJ, object LCHDHKPOFMB)
		{
			if (!(BPNAMLNEDMJ != null))
			{
				return;
			}
			GameObject gameObject = BPNAMLNEDMJ as GameObject;
			if (gameObject == null)
			{
				return;
			}
			if (!(null != gameObject.transform.parent))
			{
				Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(gameObject);
				return;
			}
			T0BGHelper.NGEGBPHNAND.EEACFPBAJJP(gameObject);
			gameObject.KJKHOEOBEPE(JLDANEKNAAH: false);
			if (T0BGHelper.T0BGClothesData != null)
			{
				BMMDFPOMILL.EAFKFOIONPD(gameObject, T0BGHelper.T0BGClothesData.BJHIGAPDGBP, Singleton<KDNAIFILDIH>.Instance.PLJBOAFEJDA(T0BGHelper.T0BGClothesData.IHCHOJFOAAJ, 2u));
			}
			PNHOJDIPEBI = gameObject.GetComponent<PlayableDirector>();
			MIDMLNFKFHG = PNHOJDIPEBI.extrapolationMode == DirectorWrapMode.Loop;
			T0BGHelper.NGEGBPHNAND.GHJFMBBELKG();
		}
	}

	private HKFJAMHGKOF ONKIBCCAGFO;

	private GameObject MOFJLKBNILO;

	public GameObject OIKJKOAJIEK
	{
		get
		{
			if (null == MOFJLKBNILO)
			{
				MOFJLKBNILO = new GameObject("[TmpGunModelParentObj]");
				MOFJLKBNILO.transform.SetParent(transform);
			}
			return MOFJLKBNILO;
		}
	}

	public void GCOIBHGFMOC()
	{
		ONKIBCCAGFO?.GCOIBHGFMOC();
	}

	private void Update()
	{
		if (FKPLFIMGOLF())
		{
			ONKIBCCAGFO.LJODHJGCBIC(PFGMEKLGMNF: false);
		}
	}

	private bool FKPLFIMGOLF()
	{
		if (NCLIFGJMABN.HMPIAHGAOHN() && NDLPBGGFIIO.NMEAPNCHJDD(NDLPBGGFIIO.HACJFDKDGEB.Gamepad_DPad_Down) && !T0BGHelper.IMEHFOJFKKB.isGachaModel && NDLPBGGFIIO.FJOCHPDKOKN())
		{
			return true;
		}
		if (!GFInput.GetMouseButtonDown(0) || HOLIHHKBPMA(GFInput.mousePosition))
		{
			return false;
		}
		if (T0BGHelper.IMEHFOJFKKB.isGachaModel)
		{
			return false;
		}
		return true;
	}

	private void ABELEBKCHMK(GameObject BPNAMLNEDMJ)
	{
		if (!(null == BPNAMLNEDMJ))
		{
			NMCDGOKMAKA(BPNAMLNEDMJ.transform);
		}
	}

	public void GHJFMBBELKG()
	{
		if (!(OIKJKOAJIEK == null))
		{
			OIKJKOAJIEK.transform.position = new Vector3(1000f, 0f, 0f);
			if (ONKIBCCAGFO.GHJFMBBELKG())
			{
				OIKJKOAJIEK.transform.position = new Vector3(0f, 0f, 0f);
				T0BGHelper.IMEHFOJFKKB.NHFFLPFCGJD(HAGLNLAFGNA: true);
			}
		}
	}

	public void EEACFPBAJJP(GameObject BPNAMLNEDMJ)
	{
		if (!(null == BPNAMLNEDMJ))
		{
			BPNAMLNEDMJ.transform.SetParent(OIKJKOAJIEK.transform, worldPositionStays: false);
			ABELEBKCHMK(BPNAMLNEDMJ);
		}
	}

	public void BCFBGAJCIKL()
	{
		if (T0BGHelper.T0BGId != 0)
		{
			if (ONKIBCCAGFO != null)
			{
				ONKIBCCAGFO.LGJAOMCNGHL();
				return;
			}
			T0BGHelper.IMEHFOJFKKB.NHFFLPFCGJD(HAGLNLAFGNA: false);
			ONKIBCCAGFO = new HKFJAMHGKOF(T0BGHelper.T0BGId);
		}
	}

	public bool GCKEKIHDCJN()
	{
		if (!BMBHHOBBPPI())
		{
			return false;
		}
		return ONKIBCCAGFO.GCKEKIHDCJN();
	}

	private void NMCDGOKMAKA(Transform NLNGAMAOCKO)
	{
		if (!(null == NLNGAMAOCKO) && !(null != NLNGAMAOCKO.GetComponent<T0BGLayerKeep>()))
		{
			NLNGAMAOCKO.gameObject.layer = KBEBLHEANKM.HFBHJCMDEBI;
			for (int i = 0; i < NLNGAMAOCKO.childCount; i++)
			{
				NMCDGOKMAKA(NLNGAMAOCKO.GetChild(i));
			}
		}
	}

	public void CIGNGAMJMKJ(int JFDBEBMJNEE)
	{
		ONKIBCCAGFO.ELGNMIKOJMF(JFDBEBMJNEE);
	}

	public T0BGInteractManager()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (short)/*Error near IL_0003: Stack underflow*/;
		if (/*Error near IL_0005: Stack underflow*/ < /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public bool BMBHHOBBPPI()
	{
		if (T0BGHelper.T0BGId == 0)
		{
			return false;
		}
		return ONKIBCCAGFO != null;
	}

	public void PPPHDFNNFAB()
	{
		ONKIBCCAGFO.LJODHJGCBIC(PFGMEKLGMNF: false);
	}

	public void NDOKAFPIALO()
	{
		if (BMBHHOBBPPI())
		{
			ONKIBCCAGFO.NDOKAFPIALO();
		}
		else
		{
			BCFBGAJCIKL();
		}
	}

	private bool HOLIHHKBPMA(Vector3 OPADFCOKLIM)
	{
		if (Camera.main == null)
		{
			return true;
		}
		PointerEventData pointerEventData = new PointerEventData(EventSystem.current);
		pointerEventData.position = OPADFCOKLIM;
		List<RaycastResult> list = new List<RaycastResult>();
		EventSystem.current.RaycastAll(pointerEventData, list);
		for (int i = 0; i < list.Count; i++)
		{
			GameObject gameObject = list.get_Item(i).gameObject;
			if (gameObject != null && (gameObject.TryGetComponent<Button>(out var _) || gameObject.TryGetComponent<Image>(out var _) || gameObject.name.Equals("Cast")))
			{
				return true;
			}
		}
		return false;
	}
}
