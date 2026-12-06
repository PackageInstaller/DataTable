using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using CriWare;
using GF2.Message;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.SceneManagement;

public class ONEHDAKBKHM : IMHOCDOPHBO
{
	[CompilerGenerated]
	private sealed class PBINKPNAIMI
	{
		public ONEHDAKBKHM _003C_003E4__this;

		public int type;

		public Action<object> _003C_003E9__1;

		internal void AEABNAMBPJH(string path, UnityEngine.Object obj, object userData)
		{
			if (!(obj != null) || !(_003C_003E4__this.DGHDEHALJAN != null))
			{
				return;
			}
			GameObject gameObject = obj as GameObject;
			LODCustomGroup lODCustomGroup = gameObject.GGIKAPJFCNL<LODCustomGroup>();
			lODCustomGroup.MLMEEEDKBPA(DEGIKJNDPNE: true);
			lODCustomGroup.FMIGCLBEFLP(0, BOGLNCMNGGG: false);
			lODCustomGroup.FOILKELLMPC(0, EEHMCOEDBDI: true, COCPLDFPOOD: true);
			Transform[] componentsInChildren = gameObject.GetComponentsInChildren<Transform>(includeInactive: true);
			foreach (Transform transform in componentsInChildren)
			{
				if (transform.name.EndsWith("lod1"))
				{
					transform.gameObject.SetActive(value: false);
				}
			}
			KBEBLHEANKM.CKHENGIOEJI(gameObject.transform, LayerMask.NameToLayer("Friend"));
			if (type == 1)
			{
				gameObject.transform.SetParent(_003C_003E4__this.KLAEMKKOGHH.transform.Find("A/A_Ani"));
			}
			else if (type == 3 || type == 5)
			{
				gameObject.transform.SetParent(_003C_003E4__this.KLAEMKKOGHH.transform.Find("C/C_Ani"));
			}
			else
			{
				gameObject.transform.SetParent(_003C_003E4__this.KLAEMKKOGHH.transform.Find("B/B_Ani"));
			}
			Transform transform2 = gameObject.transform.Find("lgp_axis");
			_003C_003E4__this.BNJHMPKLOAL = gameObject;
			gameObject.transform.localPosition = ((transform2 == null) ? Vector3.zero : (-transform2.localPosition));
			_003C_003E4__this.DGHDEHALJAN.Play();
			_003C_003E4__this.IGGJIGCDGHA = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL((float)_003C_003E4__this.DGHDEHALJAN.duration, (object o) =>
			{
				_003C_003E4__this.DHBGLLGMPDB = false;
				if (_003C_003E4__this.BNJHMPKLOAL != null)
				{
					Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(_003C_003E4__this.BNJHMPKLOAL);
				}
				_003C_003E4__this.DGHDEHALJAN.gameObject.SetActive(value: false);
				Singleton<MessageSystemEx>.Instance.SendMessage(1215u, null);
			});
		}

		public PBINKPNAIMI()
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

		internal void DPLCHJMCPLO(object o)
		{
			_003C_003E4__this.DHBGLLGMPDB = false;
			if (_003C_003E4__this.BNJHMPKLOAL != null)
			{
				Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(_003C_003E4__this.BNJHMPKLOAL);
			}
			_003C_003E4__this.DGHDEHALJAN.gameObject.SetActive(value: false);
			Singleton<MessageSystemEx>.Instance.SendMessage(1215u, null);
		}
	}

	[CompilerGenerated]
	private Scene HHJAOOEGMGI__BackingField;

	[CompilerGenerated]
	private GameObject FHPMBPIAJCH__BackingField;

	private GameObject MHHHJGPHONL;

	private GameObject KLAEMKKOGHH;

	private PlayableDirector DGHDEHALJAN;

	private uint EICKOKPLAJM;

	private LGKMAACCKOO CDIPFANGEPI = LGKMAACCKOO.GunWeapon;

	private bool DHBGLLGMPDB;

	private bool ILGPBMOEOEA;

	private List<GameObject> IABJFEHMKOB = new List<GameObject>();

	private AJKNCHEJGEA IGGJIGCDGHA;

	private GameObject BNJHMPKLOAL;

	public Scene OGPDPKFDOBB
	{
		[CompilerGenerated]
		get
		{
			return HHJAOOEGMGI__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			HHJAOOEGMGI__BackingField = value;
		}
	}

	public GameObject HIKBJIPOPDG
	{
		[CompilerGenerated]
		get
		{
			return FHPMBPIAJCH__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			FHPMBPIAJCH__BackingField = value;
		}
	}

	public void CHPFEGCIMAP(uint IHCHOJFOAAJ, LGKMAACCKOO PAPJDGEPNMB = LGKMAACCKOO.GunWeapon)
	{
		EICKOKPLAJM = IHCHOJFOAAJ;
		CDIPFANGEPI = PAPJDGEPNMB;
		MHHHJGPHONL?.gameObject.SetActive(value: false);
		if (KLAEMKKOGHH == null)
		{
			Singleton<AHLDGDCHIPA>.Instance.IJKAHFLAHLG("Assets/Cutscene/3D/Common/Timeline/GunGetShow/WeaponGetShow_Timeline.prefab", DKKJFHFPDGF);
		}
		else
		{
			KPBDCIIHDEA();
		}
	}

	protected override void MHEEICBDOEE()
	{
		IABJFEHMKOB.Clear();
		ILGPBMOEOEA = false;
		base.MHEEICBDOEE();
	}

	public void HKAHLGJKLJF()
	{
		SceneManager.SetActiveScene(OGPDPKFDOBB);
	}

	public void AGICNPHEBMM(bool DFANHDMDPNE)
	{
		ILGPBMOEOEA = DFANHDMDPNE;
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	private void KPBDCIIHDEA()
	{
		PBINKPNAIMI CS_0024_003C_003E8__locals19 = new PBINKPNAIMI();
		CS_0024_003C_003E8__locals19._003C_003E4__this = this;
		if (DHBGLLGMPDB)
		{
			return;
		}
		DHBGLLGMPDB = true;
		DGHDEHALJAN.gameObject.SetActive(value: true);
		string text = "";
		CS_0024_003C_003E8__locals19.type = 0;
		if (CDIPFANGEPI == LGKMAACCKOO.GunWeapon)
		{
			EJNIMGOPKGL dataById = LKPKEOCIFAI.DGINJBPBGEM.GetDataById(EICKOKPLAJM);
			text = dataById.DMLMEKCKICG;
			CS_0024_003C_003E8__locals19.type = (int)dataById.NLCEOGLCJCH;
		}
		else
		{
			if (CDIPFANGEPI != LGKMAACCKOO.WeaponSkin)
			{
				return;
			}
			MKMOGDHAEGO dataById2 = LKPKEOCIFAI.HOPDEKKEICI.GetDataById(EICKOKPLAJM);
			text = dataById2.DMLMEKCKICG;
			CS_0024_003C_003E8__locals19.type = (int)dataById2.NLCEOGLCJCH;
		}
		string lJOKKHADJFE = "Assets/ConfigPrefab/Weapon/" + text + ".prefab";
		Singleton<AHLDGDCHIPA>.Instance.IJKAHFLAHLG(lJOKKHADJFE, (string path, UnityEngine.Object obj, object userData) =>
		{
			if (obj != null && CS_0024_003C_003E8__locals19._003C_003E4__this.DGHDEHALJAN != null)
			{
				GameObject gameObject = obj as GameObject;
				LODCustomGroup lODCustomGroup = gameObject.GGIKAPJFCNL<LODCustomGroup>();
				lODCustomGroup.MLMEEEDKBPA(DEGIKJNDPNE: true);
				lODCustomGroup.FMIGCLBEFLP(0, BOGLNCMNGGG: false);
				lODCustomGroup.FOILKELLMPC(0, EEHMCOEDBDI: true, COCPLDFPOOD: true);
				Transform[] componentsInChildren = gameObject.GetComponentsInChildren<Transform>(includeInactive: true);
				foreach (Transform transform in componentsInChildren)
				{
					if (transform.name.EndsWith("lod1"))
					{
						transform.gameObject.SetActive(value: false);
					}
				}
				KBEBLHEANKM.CKHENGIOEJI(gameObject.transform, LayerMask.NameToLayer("Friend"));
				if (CS_0024_003C_003E8__locals19.type == 1)
				{
					gameObject.transform.SetParent(CS_0024_003C_003E8__locals19._003C_003E4__this.KLAEMKKOGHH.transform.Find("A/A_Ani"));
				}
				else if (CS_0024_003C_003E8__locals19.type == 3 || CS_0024_003C_003E8__locals19.type == 5)
				{
					gameObject.transform.SetParent(CS_0024_003C_003E8__locals19._003C_003E4__this.KLAEMKKOGHH.transform.Find("C/C_Ani"));
				}
				else
				{
					gameObject.transform.SetParent(CS_0024_003C_003E8__locals19._003C_003E4__this.KLAEMKKOGHH.transform.Find("B/B_Ani"));
				}
				Transform transform2 = gameObject.transform.Find("lgp_axis");
				CS_0024_003C_003E8__locals19._003C_003E4__this.BNJHMPKLOAL = gameObject;
				gameObject.transform.localPosition = ((transform2 == null) ? Vector3.zero : (-transform2.localPosition));
				CS_0024_003C_003E8__locals19._003C_003E4__this.DGHDEHALJAN.Play();
				CS_0024_003C_003E8__locals19._003C_003E4__this.IGGJIGCDGHA = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL((float)CS_0024_003C_003E8__locals19._003C_003E4__this.DGHDEHALJAN.duration, (object o) =>
				{
					CS_0024_003C_003E8__locals19._003C_003E4__this.DHBGLLGMPDB = false;
					if (CS_0024_003C_003E8__locals19._003C_003E4__this.BNJHMPKLOAL != null)
					{
						Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(CS_0024_003C_003E8__locals19._003C_003E4__this.BNJHMPKLOAL);
					}
					CS_0024_003C_003E8__locals19._003C_003E4__this.DGHDEHALJAN.gameObject.SetActive(value: false);
					Singleton<MessageSystemEx>.Instance.SendMessage(1215u, null);
				});
			}
		}, null, KLAEMKKOGHH.transform);
	}

	public void BDJHHKGCBNI()
	{
		if (IGGJIGCDGHA != null)
		{
			IGGJIGCDGHA.OFCHJEBIIKP();
			DHBGLLGMPDB = false;
			if (BNJHMPKLOAL != null)
			{
				Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(BNJHMPKLOAL);
			}
			DGHDEHALJAN.gameObject.SetActive(value: false);
			Singleton<MessageSystemEx>.Instance.SendMessage(1215u, null);
			IGGJIGCDGHA = null;
		}
	}

	private void LHIDFBBDLHI(CriAtomSourceBase.Status BPNAMLNEDMJ)
	{
		if (ILGPBMOEOEA && (BPNAMLNEDMJ == CriAtomSourceBase.Status.Stop || BPNAMLNEDMJ == CriAtomSourceBase.Status.PlayEnd))
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(1213u, null);
			ILGPBMOEOEA = false;
		}
	}

	public void MHHAIEKFFEC(bool NMBFAHLNFFF)
	{
		foreach (GameObject item in IABJFEHMKOB)
		{
			if (item != null)
			{
				item?.SetActive(NMBFAHLNFFF);
			}
		}
	}

	private void DKKJFHFPDGF(string LJOKKHADJFE, UnityEngine.Object PDPDNNHGBML, object KADMGCKFHND)
	{
		KLAEMKKOGHH = PDPDNNHGBML as GameObject;
		KLAEMKKOGHH.transform.localPosition = new Vector3(0f, 1000f, 0f);
		DGHDEHALJAN = KLAEMKKOGHH.GetComponent<PlayableDirector>();
		KPBDCIIHDEA();
	}

	protected override void GDFIIIIBNKO()
	{
		string name = DMLAAAJAFLL.LOFOELMBDBM.Split(FOLNGIKNDAM.CKOIMEADDLI).Last().Split(FOLNGIKNDAM.NPALCHGPCEG)
			.FirstOrDefault();
		OGPDPKFDOBB = SceneManager.GetSceneByName(name);
		GameObject[] rootGameObjects = OGPDPKFDOBB.GetRootGameObjects();
		foreach (GameObject gameObject in rootGameObjects)
		{
			switch (gameObject.name)
			{
			case "WeaponGetShow_Timeline":
				KLAEMKKOGHH = gameObject;
				DGHDEHALJAN = KLAEMKKOGHH.GetComponent<PlayableDirector>();
				KLAEMKKOGHH.gameObject.SetActive(value: false);
				break;
			case "_LightSetting":
				MHHHJGPHONL = gameObject;
				break;
			case "GunGetShow":
				HIKBJIPOPDG = gameObject;
				break;
			default:
				IABJFEHMKOB.Add(gameObject);
				break;
			case "Skybox-Panoramic Light":
				break;
			}
		}
		base.GDFIIIIBNKO();
		((Action<GameObject>)DMLAAAJAFLL.JOKJKBCBJAG("OnComplete"))?.Invoke(HIKBJIPOPDG);
		if (Singleton<FBMILMFLJFI>.Instance.LOADBBADNNB.OCBKAFDGGAJ() == OPAIOHOAACK.Gacha)
		{
			HKAHLGJKLJF();
		}
		CriWareAudioController.BJHMPLCMDPP(LHIDFBBDLHI);
	}

	protected override void DHEEPDDFIEI(bool KGLHBNLBMMA)
	{
		base.DHEEPDDFIEI(KGLHBNLBMMA);
		if (Singleton<FBMILMFLJFI>.Instance.LOADBBADNNB is JPNOPJHMLHB jPNOPJHMLHB)
		{
			jPNOPJHMLHB.IEHELNOGDLE();
			jPNOPJHMLHB.HKGNPFGDEPK(NMBFAHLNFFF: true);
			jPNOPJHMLHB.EBMGPLEJGEA(NMBFAHLNFFF: true);
		}
	}
}
