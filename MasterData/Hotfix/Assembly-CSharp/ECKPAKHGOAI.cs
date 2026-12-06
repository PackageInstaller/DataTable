using System;
using CommonFrameWork;
using Lobby.World;
using LogEngine;
using UnityEngine;

public class ECKPAKHGOAI
{
	private global::KNKMJFCBJNF<ECKPAKHGOAI> ONCNABFOCCI;

	private int PPHPBLJOJPD;

	private Type DDOAOGOOJMH;

	private Type FPKEDPKDOKF;

	private object GIFAEPMLCEJ;

	private object EPPCPOEIBIK;

	private void JIGNAMHBHHK<T>(object LCHDHKPOFMB = null) where T : global::LKIEDBJHDOG<ECKPAKHGOAI>
	{
		if (ONCNABFOCCI == null)
		{
			global::LKIEDBJHDOG<ECKPAKHGOAI>[] bJFADKFHDDO = new global::LKIEDBJHDOG<ECKPAKHGOAI>[13]
			{
				new EOIOKNBHKAF(),
				new HDOBCHJAKAO(),
				new DIHHPLJBMMC(),
				new MMACELLHDNP(),
				new OHJIPMJECDE(),
				new DJLJEDGAODF(),
				new JPGOBIKPHML(),
				new JBMPEAODOLC(),
				new HHCMIKJJFEK(),
				new BBJEENELNNB(),
				new IFEIMJLBKOF(),
				new OCNFGIPJLIE(),
				new CEFCAHJJAIO()
			};
			ONCNABFOCCI = global::KNKMJFCBJNF<ECKPAKHGOAI>.CPHAJOBJLKL("LobbyCameraFSM", this, new BDLBKINNHHM(), bJFADKFHDDO);
			ONCNABFOCCI.Start<T>(LCHDHKPOFMB);
			DDOAOGOOJMH = typeof(T);
			GIFAEPMLCEJ = LCHDHKPOFMB;
		}
	}

	public bool HMFAGAIFKNI<T>()
	{
		if (ONCNABFOCCI == null)
		{
			return false;
		}
		return ONCNABFOCCI.LNIBOOHEIAD is T;
	}

	public void OBOONDNMPED<T>(object LCHDHKPOFMB = null, bool OLNCIOJLKNH = false) where T : global::LKIEDBJHDOG<ECKPAKHGOAI>
	{
		if (ONCNABFOCCI != null && (!HMFAGAIFKNI<T>() || PNOCKLAKNIH()))
		{
			if (OLNCIOJLKNH)
			{
				OBKOMPFPPHN();
			}
			ONCNABFOCCI.OBOONDNMPED<T>(LCHDHKPOFMB);
			LoggerHelper.Info("ChangeCameraState = " + typeof(T).Name);
			DDOAOGOOJMH = typeof(T);
			GIFAEPMLCEJ = LCHDHKPOFMB;
		}
	}

	private bool PNOCKLAKNIH()
	{
		if (ONCNABFOCCI == null)
		{
			return false;
		}
		if (ONCNABFOCCI.LNIBOOHEIAD is DIHHPLJBMMC || ONCNABFOCCI.LNIBOOHEIAD is JPGOBIKPHML || ONCNABFOCCI.LNIBOOHEIAD is IFEIMJLBKOF || ONCNABFOCCI.LNIBOOHEIAD is CEFCAHJJAIO || ONCNABFOCCI.LNIBOOHEIAD is MMACELLHDNP)
		{
			return true;
		}
		return false;
	}

	public void HDHBPLBCFEH(Camera NBKOHMKKJII)
	{
		Transform transform = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.PPGEMFFIDEL("lgp_Chest");
		if (transform != null && NBKOHMKKJII != null)
		{
			NBKOHMKKJII.transform.position = transform.transform.position;
			NBKOHMKKJII.transform.rotation = transform.transform.rotation;
			NBKOHMKKJII.transform.Translate(Vector3.back * 4f, Space.Self);
		}
		KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF mCCHHLJGDBF = Singleton<KOOODOBOGBA>.Instance.LLBFHOCCPKL();
		if (mCCHHLJGDBF != null && mCCHHLJGDBF.LLODOHKONNJ.NHKPCEKHMKG == 40000)
		{
			JIGNAMHBHHK<HDOBCHJAKAO>(NBKOHMKKJII);
		}
		else
		{
			JIGNAMHBHHK<JBMPEAODOLC>();
		}
	}

	public void LILKAOHPNOM()
	{
		if (ONCNABFOCCI != null && FPKEDPKDOKF != null)
		{
			ONCNABFOCCI.OBOONDNMPED(FPKEDPKDOKF, EPPCPOEIBIK);
			LoggerHelper.Info("ChangeCameraState = " + FPKEDPKDOKF.Name);
			DDOAOGOOJMH = FPKEDPKDOKF;
			GIFAEPMLCEJ = EPPCPOEIBIK;
			FPKEDPKDOKF = null;
			EPPCPOEIBIK = null;
		}
		else
		{
			OBOONDNMPED<HDOBCHJAKAO>(true);
		}
	}

	public void GCOIBHGFMOC()
	{
		if (ONCNABFOCCI != null)
		{
			ONCNABFOCCI.KDJGOAOGOLM();
			ONCNABFOCCI = null;
		}
	}

	public void Update()
	{
		float aANEOANGHGB = ((PPHPBLJOJPD == Time.frameCount) ? 0f : Time.unscaledDeltaTime);
		if (ONCNABFOCCI != null)
		{
			ONCNABFOCCI.Update(Time.deltaTime, aANEOANGHGB);
		}
		if (PPHPBLJOJPD != Time.frameCount)
		{
			PPHPBLJOJPD = Time.frameCount;
		}
	}

	public global::LKIEDBJHDOG<ECKPAKHGOAI> OBAJNFKKENH()
	{
		if (ONCNABFOCCI == null)
		{
			return null;
		}
		return ONCNABFOCCI.LNIBOOHEIAD;
	}

	public ECKPAKHGOAI()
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

	public void OBKOMPFPPHN()
	{
		FPKEDPKDOKF = DDOAOGOOJMH;
		EPPCPOEIBIK = GIFAEPMLCEJ;
	}
}
