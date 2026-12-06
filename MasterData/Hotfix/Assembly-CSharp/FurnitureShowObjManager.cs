using System.Runtime.CompilerServices;
using CommonFrameWork;
using DG.Tweening;
using UI._3DModel.FurnitureShowScene;
using UnityEngine;

public class FurnitureShowObjManager : MonoBehaviour
{
	public enum ELJJMHKNFBB
	{
		None,
		Standard,
		Big,
		Handmade
	}

	private GameObject DPENNDNAPNE;

	private GameObject IPFMEBDDOHO;

	private GameObject IDFFOAGHDAP;

	private uint FEKCKEKHMDC;

	[SerializeField]
	public Transform FurnitureRoot;

	[SerializeField]
	public Transform HandmadeRoot;

	public float RotateSpeed = 0.5f;

	public Vector2 HorizontalRotateAngleRange = new Vector2(-360f, 360f);

	private Tweener KPLDCLNNHJF;

	private Tweener HLAAIKOEKNH;

	[CompilerGenerated]
	private ELJJMHKNFBB PPOGCFPLNNP__BackingField;

	public ELJJMHKNFBB EPKHBCEFKNB
	{
		[CompilerGenerated]
		get
		{
			return PPOGCFPLNNP__BackingField;
		}
		[CompilerGenerated]
		set
		{
			PPOGCFPLNNP__BackingField = value;
		}
	}

	public void FHCJGOEPELM(uint ANMNDKFBGLL)
	{
		CONDFODNIPL dataById = LKPKEOCIFAI.HENHKMNDKJH.GetDataById(ANMNDKFBGLL);
		IJHNOLJBPLC(dataById.MICLJJNHJEA);
		JIAMDPOKBPE();
		MonoSingleton<FurnitureShowHelper>.IMEHFOJFKKB.GMOEDEAPDJM.CNJOFLLGABE.active = false;
		FurnitureRoot.KJKHOEOBEPE(JLDANEKNAAH: true);
		HandmadeRoot.KJKHOEOBEPE(JLDANEKNAAH: false);
		MonoSingleton<FurnitureShowHelper>.IMEHFOJFKKB.FurnitureShowCameraManager.OGAOOIPPDGI();
		MJKGILDKGDH dataById2 = LKPKEOCIFAI.DNLBEKCAKKN.GetDataById(dataById.LAFAKKGLMGN);
		if (dataById2.HGDCIDANMCL.Count <= 0)
		{
			Debug.LogError("未找见指定家具的OutfitGroupId = " + dataById.LAFAKKGLMGN);
			return;
		}
		LEHLFIHMDPK dataById3 = LKPKEOCIFAI.AKFPNKIJMND.GetDataById(dataById2.HGDCIDANMCL[0]);
		string text = dataById3.ECCNCBGCAHO;
		KAPNICAHNCG();
		string lJOKKHADJFE = "Assets/ArtsResource/Scene/Aimo_room/" + text + ".prefab";
		if (dataById3.JIMDBCLOPNC == 2 || dataById3.ICHENGEAMGJ != 0)
		{
			lJOKKHADJFE = "Assets/ArtsResource/Scene/InteractItem/Aimo_room/Furniture/" + text + ".prefab";
		}
		DPENNDNAPNE = Singleton<AHLDGDCHIPA>.Instance.OFAKLPKEPBD(lJOKKHADJFE);
		DPENNDNAPNE.transform.SetParent(FurnitureRoot, worldPositionStays: false);
		DPENNDNAPNE.transform.localEulerAngles = new Vector3(0f, 180f, 0f);
		DPENNDNAPNE = HJFIHDFHLNM.CAEKIPKPGBH(DPENNDNAPNE, dataById3.ONFNKGIOIAH, ANMNDKFBGLL);
		if (!string.IsNullOrEmpty(dataById.FHIBFKPEFOG))
		{
			IPFMEBDDOHO = Singleton<JIHMNDGPNMF>.Instance.EPAPLELECAJ(dataById.FHIBFKPEFOG);
			if (IPFMEBDDOHO != null)
			{
				IPFMEBDDOHO.transform.SetParent(DPENNDNAPNE.transform, worldPositionStays: false);
			}
		}
		if (!string.IsNullOrEmpty(dataById.HOMCBAJLLJF))
		{
			IDFFOAGHDAP = Singleton<JIHMNDGPNMF>.Instance.DEBLBKMAFNE(dataById.HOMCBAJLLJF);
			if (IDFFOAGHDAP != null)
			{
				IDFFOAGHDAP.transform.SetParent(DPENNDNAPNE.transform, worldPositionStays: false);
			}
		}
		ODKLGJBFFIA(DPENNDNAPNE.transform, 2);
		Transform transform = DPENNDNAPNE.transform.Find("StorePoint");
		if (transform != null)
		{
			DPENNDNAPNE.transform.position = transform.position;
			DPENNDNAPNE.transform.localScale = transform.localScale;
			if (transform.localEulerAngles != Vector3.zero)
			{
				DPENNDNAPNE.transform.localEulerAngles = transform.localEulerAngles;
			}
		}
	}

	private bool CHGEGFMPDME(Transform AKGFJPOGHIF)
	{
		if ((int)/*Error near IL_0005: Stack underflow*/ != 0)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0005: Invalid branch target*/;
	}

	public void MPKFMMPFGBK(Vector2 CPJHPDGGNJK)
	{
		if (FurnitureRoot.gameObject.activeSelf && FurnitureRoot.rotation != Quaternion.identity)
		{
			KPLDCLNNHJF?.Kill();
			KPLDCLNNHJF = FurnitureRoot.DOLocalRotateQuaternion(Quaternion.identity, 0.8f).SetEase(Ease.OutQuad).Play();
		}
		if (HandmadeRoot.gameObject.activeSelf && HandmadeRoot.rotation != Quaternion.identity)
		{
			HLAAIKOEKNH?.Kill();
			HLAAIKOEKNH = HandmadeRoot.DOLocalRotateQuaternion(Quaternion.identity, 0.8f).SetEase(Ease.OutQuad).Play();
		}
	}

	private void ODKLGJBFFIA(Transform NMMILDIJDLE, int NAKFAFBGGBL)
	{
		if (NAKFAFBGGBL <= 0 || NMMILDIJDLE == null)
		{
			return;
		}
		for (int i = 0; i < NMMILDIJDLE.childCount; i++)
		{
			Transform child = NMMILDIJDLE.GetChild(i);
			if (child != null && !CHGEGFMPDME(child))
			{
				ODKLGJBFFIA(child, NAKFAFBGGBL - 1);
			}
		}
	}

	public void KGLHMCCOGDP()
	{
		FurnitureRoot.KJKHOEOBEPE(JLDANEKNAAH: false);
		HandmadeRoot.KJKHOEOBEPE(JLDANEKNAAH: false);
	}

	public void CNNGLMDBOHO(uint JFCGKEFCKOH)
	{
		AIGPGMOFHLN dataById = LKPKEOCIFAI.DAMPFBEGHME.GetDataById(JFCGKEFCKOH);
		EPKHBCEFKNB = ELJJMHKNFBB.Handmade;
		JIAMDPOKBPE();
		FurnitureRoot.KJKHOEOBEPE(JLDANEKNAAH: false);
		HandmadeRoot.KJKHOEOBEPE(JLDANEKNAAH: true);
		MonoSingleton<FurnitureShowHelper>.IMEHFOJFKKB.GMOEDEAPDJM.CNJOFLLGABE.active = true;
		MonoSingleton<FurnitureShowHelper>.IMEHFOJFKKB.FurnitureShowCameraManager.OGAOOIPPDGI();
		if (dataById == null)
		{
			return;
		}
		KAPNICAHNCG();
		DPENNDNAPNE = Singleton<JIHMNDGPNMF>.Instance.MNIKJNGBCJJ(dataById.DMLMEKCKICG);
		if (DPENNDNAPNE == null)
		{
			return;
		}
		DPENNDNAPNE.transform.SetParent(HandmadeRoot, worldPositionStays: false);
		Transform transform = DPENNDNAPNE.transform.Find("StorePoint");
		if (transform != null)
		{
			DPENNDNAPNE.transform.position = transform.position;
			DPENNDNAPNE.transform.localScale = transform.localScale;
			if (transform.localEulerAngles != Vector3.zero)
			{
				DPENNDNAPNE.transform.localEulerAngles = transform.localEulerAngles;
			}
		}
	}

	public void NNLHDFNIOBC(Vector2 IGMLPMEPABC, Vector2 CMHNBBFFCJL)
	{
		if (MonoSingleton<FurnitureShowHelper>.IMEHFOJFKKB.showMode == FurnitureShowHelper.PKFNINLHNOI.Free && !(Mathf.Abs(CMHNBBFFCJL.x) < Mathf.Abs(CMHNBBFFCJL.y)))
		{
			float num = (0f - CMHNBBFFCJL.x) * RotateSpeed;
			if (FurnitureRoot.gameObject.activeSelf)
			{
				KPLDCLNNHJF?.Kill();
				float y = Mathf.Clamp(FurnitureRoot.eulerAngles.y + num, HorizontalRotateAngleRange.x, HorizontalRotateAngleRange.y);
				FurnitureRoot.rotation = Quaternion.Euler(0f, y, 0f);
			}
			if (HandmadeRoot.gameObject.activeSelf)
			{
				HLAAIKOEKNH?.Kill();
				float y2 = Mathf.Clamp(HandmadeRoot.eulerAngles.y + num, HorizontalRotateAngleRange.x, HorizontalRotateAngleRange.y);
				HandmadeRoot.rotation = Quaternion.Euler(0f, y2, 0f);
			}
		}
	}

	public void FGGOEIJDHAB(uint DIFPDBHBDAA)
	{
		CNMMKFNGAMN dataById = LKPKEOCIFAI.AKBPJDNDBLC.GetDataById(DIFPDBHBDAA);
		EPKHBCEFKNB = ELJJMHKNFBB.Handmade;
		JIAMDPOKBPE();
		FurnitureRoot.KJKHOEOBEPE(JLDANEKNAAH: false);
		HandmadeRoot.KJKHOEOBEPE(JLDANEKNAAH: true);
		MonoSingleton<FurnitureShowHelper>.IMEHFOJFKKB.GMOEDEAPDJM.CNJOFLLGABE.active = true;
		MonoSingleton<FurnitureShowHelper>.IMEHFOJFKKB.FurnitureShowCameraManager.OGAOOIPPDGI();
		if (dataById == null)
		{
			return;
		}
		KAPNICAHNCG();
		if (dataById.PAPJDGEPNMB == 1)
		{
			DPENNDNAPNE = Singleton<JIHMNDGPNMF>.Instance.NHPFPPALJGE(dataById.DMLMEKCKICG);
		}
		else if (dataById.PAPJDGEPNMB == 2)
		{
			DPENNDNAPNE = Singleton<JIHMNDGPNMF>.Instance.MNIKJNGBCJJ(dataById.DMLMEKCKICG);
		}
		if (DPENNDNAPNE == null)
		{
			return;
		}
		DPENNDNAPNE.transform.SetParent(HandmadeRoot, worldPositionStays: false);
		Transform transform = DPENNDNAPNE.transform.Find("StorePoint");
		if (transform != null)
		{
			DPENNDNAPNE.transform.position = transform.position;
			DPENNDNAPNE.transform.localScale = transform.localScale;
			if (transform.localEulerAngles != Vector3.zero)
			{
				DPENNDNAPNE.transform.localEulerAngles = transform.localEulerAngles;
			}
		}
	}

	public void IJHNOLJBPLC(uint MICLJJNHJEA)
	{
		switch (MICLJJNHJEA)
		{
		case 1u:
		case 2u:
			EPKHBCEFKNB = ELJJMHKNFBB.Standard;
			break;
		case 3u:
		case 4u:
			EPKHBCEFKNB = ELJJMHKNFBB.Big;
			break;
		default:
			EPKHBCEFKNB = ELJJMHKNFBB.Standard;
			break;
		}
	}

	private void JIAMDPOKBPE()
	{
		KPLDCLNNHJF?.Kill();
		HLAAIKOEKNH?.Kill();
		FurnitureRoot.rotation = Quaternion.identity;
		HandmadeRoot.rotation = Quaternion.identity;
	}

	public void MBOIPANNNOA(uint FCPGFIFHLFO)
	{
		LEHLFIHMDPK dataById = LKPKEOCIFAI.AKFPNKIJMND.GetDataById(FCPGFIFHLFO);
		IJHNOLJBPLC(dataById.CPLLNANJDFN);
		JIAMDPOKBPE();
		MonoSingleton<FurnitureShowHelper>.IMEHFOJFKKB.GMOEDEAPDJM.CNJOFLLGABE.active = false;
		FurnitureRoot.KJKHOEOBEPE(JLDANEKNAAH: true);
		HandmadeRoot.KJKHOEOBEPE(JLDANEKNAAH: false);
		MonoSingleton<FurnitureShowHelper>.IMEHFOJFKKB.FurnitureShowCameraManager.OGAOOIPPDGI();
		string text = dataById.ECCNCBGCAHO;
		KAPNICAHNCG();
		string lJOKKHADJFE = "Assets/ArtsResource/Scene/Aimo_room/" + text + ".prefab";
		if (dataById.JIMDBCLOPNC == 2)
		{
			lJOKKHADJFE = "Assets/ArtsResource/Scene/InteractItem/Aimo_room/Furniture/" + text + ".prefab";
		}
		if (dataById.ICHENGEAMGJ != 0)
		{
			lJOKKHADJFE = "Assets/ArtsResource/Scene/InteractItem/Aimo_room/Furniture/" + text + ".prefab";
		}
		DPENNDNAPNE = Singleton<AHLDGDCHIPA>.Instance.OFAKLPKEPBD(lJOKKHADJFE);
		DPENNDNAPNE.transform.SetParent(FurnitureRoot, worldPositionStays: false);
		DPENNDNAPNE.transform.localEulerAngles = new Vector3(0f, 180f, 0f);
		DPENNDNAPNE = HJFIHDFHLNM.CAEKIPKPGBH(DPENNDNAPNE, dataById.ONFNKGIOIAH, 0u);
		ODKLGJBFFIA(DPENNDNAPNE.transform, 2);
		Transform transform = DPENNDNAPNE.transform.Find("StorePoint");
		if (transform != null)
		{
			DPENNDNAPNE.transform.position = transform.position;
			DPENNDNAPNE.transform.localScale = transform.localScale;
			if (transform.localEulerAngles != Vector3.zero)
			{
				DPENNDNAPNE.transform.localEulerAngles = transform.localEulerAngles;
			}
		}
	}

	public void KAPNICAHNCG()
	{
		if (IPFMEBDDOHO != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(IPFMEBDDOHO);
			IPFMEBDDOHO = null;
		}
		if (IDFFOAGHDAP != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(IDFFOAGHDAP);
			IDFFOAGHDAP = null;
		}
		if (DPENNDNAPNE != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(DPENNDNAPNE);
			DPENNDNAPNE = null;
		}
	}
}
