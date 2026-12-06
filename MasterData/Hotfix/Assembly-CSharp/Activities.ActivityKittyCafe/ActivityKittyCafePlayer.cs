using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using Spine;
using UnityEngine;

namespace Activities.ActivityKittyCafe;

public class ActivityKittyCafePlayer : MonoBehaviour
{
	private enum BMBNLBMOIDI
	{
		None,
		Walk,
		Run
	}

	protected BDCLPAOIKGP OGAAIKAOKJM;

	protected string IELMFHBLJPM;

	private MFACDEPEBID.BBFHLPAOOGK AKNJKOFMJOE;

	private MFACDEPEBID.BAKJDKGDFNI HHAJDPBDGOI = MFACDEPEBID.BAKJDKGDFNI.Right;

	public bool IsLoaded;

	public const uint ConfigID = 99999u;

	private BMBNLBMOIDI IEIEKAIKHMB;

	private AJKNCHEJGEA AAPACCPHGGK;

	public string LOFOELMBDBM => IELMFHBLJPM;

	public void PHELMPIFJOB(string IFJKIICMFLO, bool ABIFNFEAIOP = true, Spine.AnimationState.TrackEntryDelegate HNLPNIFPNNG = null)
	{
		OGAAIKAOKJM.PHELMPIFJOB(IFJKIICMFLO, ABIFNFEAIOP, HNLPNIFPNNG);
	}

	public void NLCMKBKGNCI()
	{
		if (!IsLoaded)
		{
			IsLoaded = true;
			gameObject.SetActive(value: true);
			Vector3 kittyCafeBirthPointSceneData = MonoSingleton<ActivityKittyCafeHelper>.IMEHFOJFKKB.ModelManager.KittyCafeBirthPointSceneData;
			ENAOHNBNLNG(kittyCafeBirthPointSceneData.x, kittyCafeBirthPointSceneData.y, kittyCafeBirthPointSceneData.z, CAIHPBAGPOP: false, (bool FMDHHEJLPML) =>
			{
				gameObject.SetActive(value: true);
				JCAGGFOAOOJ("idle");
			});
			Singleton<MessageSystemEx>.Instance.SendMessage(IHNIGKKFKBL.ModelLoadEnd, 99999u, null);
		}
	}

	public void BGEOHDGJPOC()
	{
		Singleton<MessageSystemEx>.Instance.SendMessage(IHNIGKKFKBL.DestroyModelUI, this, null);
		AAPACCPHGGK?.OFCHJEBIIKP();
		OGAAIKAOKJM?.GCOIBHGFMOC();
	}

	public void IKFEKJOELCN(Vector3 IGPEAMDAAAF)
	{
		OGAAIKAOKJM.IKFEKJOELCN(IGPEAMDAAAF);
	}

	public void ENAOHNBNLNG(Vector3 IGPEAMDAAAF, bool CAIHPBAGPOP = true, Action<bool> IIEIHNFDAEC = null)
	{
		ENAOHNBNLNG(IGPEAMDAAAF.x, IGPEAMDAAAF.y, IGPEAMDAAAF.z, CAIHPBAGPOP, IIEIHNFDAEC);
	}

	public Vector3 JOAJJJMMHIC()
	{
		return OGAAIKAOKJM.JOAJJJMMHIC();
	}

	public void GCOMOJDHOPL(MFACDEPEBID.BAKJDKGDFNI PAPJDGEPNMB)
	{
		HHAJDPBDGOI = PAPJDGEPNMB;
		OGAAIKAOKJM.GCOMOJDHOPL(PAPJDGEPNMB);
	}

	public float AAMMBGGAHPB()
	{
		return OGAAIKAOKJM.AAMMBGGAHPB();
	}

	public void ONPFOOLAIIL()
	{
		AAPACCPHGGK?.OFCHJEBIIKP();
		AAPACCPHGGK = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.15f, (object BPHHALPPCME) =>
		{
			HEACNOKMKDG(BMBNLBMOIDI.None);
		});
	}

	[CompilerGenerated]
	private void DJPDDPLFOJJ(object BPHHALPPCME)
	{
		HEACNOKMKDG(BMBNLBMOIDI.None);
	}

	public void JCAGGFOAOOJ(string IFJKIICMFLO, bool ABIFNFEAIOP = true, Spine.AnimationState.TrackEntryDelegate HNLPNIFPNNG = null)
	{
		OGAAIKAOKJM.JCAGGFOAOOJ(IFJKIICMFLO, ABIFNFEAIOP, HNLPNIFPNNG);
	}

	public void LPGJJLFBFHO(Transform NMMILDIJDLE)
	{
		IELMFHBLJPM = MonoSingleton<ActivityKittyCafeHelper>.IMEHFOJFKKB.ModelManager.KFCHNKNGHCO;
		OGAAIKAOKJM = new AMICJKGKDFO(this, IELMFHBLJPM, NMMILDIJDLE);
	}

	public void FPNPPHIPMGF(bool JLDANEKNAAH)
	{
		gameObject.KJKHOEOBEPE(JLDANEKNAAH);
	}

	[CompilerGenerated]
	private void MDNADNHBGNI(bool FMDHHEJLPML)
	{
		gameObject.SetActive(value: true);
		JCAGGFOAOOJ("idle");
	}

	public void PAHKIGOFAGM()
	{
		transform.localScale = new Vector3(1.45f, 1.45f, 1.45f);
		gameObject.SetActive(value: false);
		Singleton<MessageSystemEx>.Instance.SendMessage(IHNIGKKFKBL.LoadModelUI, this, null);
		Singleton<MessageSystemEx>.Instance.SendMessage(IHNIGKKFKBL.ModeFirstlLoadEnd, 99999u, null);
	}

	private void HEACNOKMKDG(BMBNLBMOIDI DCNCKLOKFJM)
	{
		if (!IEIEKAIKHMB.Equals(DCNCKLOKFJM))
		{
			switch (DCNCKLOKFJM)
			{
			case BMBNLBMOIDI.None:
				JCAGGFOAOOJ("idle");
				break;
			case BMBNLBMOIDI.Walk:
				JCAGGFOAOOJ("walk");
				break;
			case BMBNLBMOIDI.Run:
				JCAGGFOAOOJ("walk");
				break;
			}
			IEIEKAIKHMB = DCNCKLOKFJM;
		}
	}

	public void ENAOHNBNLNG(double ONGOCIIFDHH, double JCAIANEHFOD, double BEDDOOOLFAG, bool CAIHPBAGPOP = true, Action<bool> IIEIHNFDAEC = null, bool HHDAJADNEMG = false)
	{
		float num = (float)ONGOCIIFDHH;
		float jCAIANEHFOD = (float)JCAIANEHFOD;
		float bEDDOOOLFAG = (float)BEDDOOOLFAG;
		Vector3 oPADFCOKLIM = MonoSingleton<ActivityKittyCafeHelper>.IMEHFOJFKKB.ModelManager.GCNGFIMPMDE(num, jCAIANEHFOD, bEDDOOOLFAG);
		if (Mathf.Abs(num - DIGBPALPCIE().x) > 0.001f)
		{
			bool flag = num > DIGBPALPCIE().x;
			GCOMOJDHOPL(flag ? MFACDEPEBID.BAKJDKGDFNI.Right : MFACDEPEBID.BAKJDKGDFNI.Left);
		}
		if (CAIHPBAGPOP)
		{
			AAPACCPHGGK?.OFCHJEBIIKP();
			OGAAIKAOKJM.ENAOHNBNLNG(oPADFCOKLIM, IIEIHNFDAEC, HHDAJADNEMG);
			if (HHDAJADNEMG)
			{
				HEACNOKMKDG(BMBNLBMOIDI.Run);
			}
			else
			{
				HEACNOKMKDG(BMBNLBMOIDI.Walk);
			}
		}
		else
		{
			OGAAIKAOKJM.IKFEKJOELCN(oPADFCOKLIM);
			IIEIHNFDAEC?.Invoke(obj: true);
		}
	}

	public Vector3 DIGBPALPCIE()
	{
		return OGAAIKAOKJM.DIGBPALPCIE();
	}
}
