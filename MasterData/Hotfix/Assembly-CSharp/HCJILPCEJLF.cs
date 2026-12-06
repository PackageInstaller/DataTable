using System;
using System.Collections.Generic;
using System.IO;
using CriWare;
using LogEngine;
using UnityEngine;

public class HCJILPCEJLF : IDisposable
{
	private class MBNLMPNFOML : IDisposable
	{
		public readonly CriAtomExPlayer FOKCCMBPPMC;

		public readonly CriAtomEx3dSource KPCKKOKHBFC;

		private Vector3? JBMLGDMNKAH;

		private bool GEINPHBFHEO;

		public void AMCODGFHJHH(Vector3 HIBJHKBGELE, Vector3 KJHBGFCCFCE, Vector3 PDOJHIHOJKC, float PHLIBECGKMO)
		{
			KPCKKOKHBFC.SetPosition(HIBJHKBGELE.x, HIBJHKBGELE.y, HIBJHKBGELE.z);
			if (!JBMLGDMNKAH.HasValue)
			{
				JBMLGDMNKAH = HIBJHKBGELE;
			}
			else if (PHLIBECGKMO > 0f)
			{
				Vector3 vector = (HIBJHKBGELE - JBMLGDMNKAH.Value) / PHLIBECGKMO;
				KPCKKOKHBFC.SetVelocity(vector.x, vector.y, vector.z);
				JBMLGDMNKAH = HIBJHKBGELE;
			}
			KPCKKOKHBFC.SetOrientation(KJHBGFCCFCE, PDOJHIHOJKC);
			KPCKKOKHBFC.Update();
		}

		private void JPIHBGEJINI()
		{
			if (!GEINPHBFHEO)
			{
				FOKCCMBPPMC.Dispose();
				KPCKKOKHBFC.Dispose();
			}
			GEINPHBFHEO = true;
		}

		public void Dispose()
		{
			JPIHBGEJINI();
			GC.SuppressFinalize(this);
		}

		~MBNLMPNFOML()
		{
			JPIHBGEJINI();
		}

		public MBNLMPNFOML()
		{
			FOKCCMBPPMC = new CriAtomExPlayer();
			KPCKKOKHBFC = new CriAtomEx3dSource();
			JBMLGDMNKAH = null;
			FOKCCMBPPMC.Set3dSource(KPCKKOKHBFC);
			FOKCCMBPPMC.UpdateAll();
		}

		public void LIPMDGEFDHJ()
		{
			JBMLGDMNKAH = null;
		}
	}

	private class MAEOOALJMIF : IDisposable
	{
		public readonly CriAtomEx3dListener FGNENDIPBHM;

		public readonly CriAtomListener DHJCFKAENLJ;

		private Vector3? JBMLGDMNKAH;

		private bool GEINPHBFHEO;

		public void EGMAHKDOIPI()
		{
			FGNENDIPBHM.SetPosition(float.MaxValue, float.MaxValue, float.MaxValue);
			FGNENDIPBHM.Update();
		}

		private void JPIHBGEJINI()
		{
			if (!GEINPHBFHEO)
			{
				FGNENDIPBHM.Dispose();
			}
			GEINPHBFHEO = true;
		}

		~MAEOOALJMIF()
		{
			JPIHBGEJINI();
		}

		public void AMCODGFHJHH(float PHLIBECGKMO)
		{
			if (FGNENDIPBHM != null && !(DHJCFKAENLJ == null))
			{
				Transform transform = DHJCFKAENLJ.transform;
				FGNENDIPBHM.SetPosition(transform.position.x, transform.position.y, transform.position.z);
				if (!JBMLGDMNKAH.HasValue)
				{
					JBMLGDMNKAH = transform.position;
				}
				else if (PHLIBECGKMO > 0f)
				{
					Vector3 vector = (transform.position - JBMLGDMNKAH.Value) / PHLIBECGKMO;
					FGNENDIPBHM.SetVelocity(vector.x, vector.y, vector.z);
					JBMLGDMNKAH = transform.position;
				}
				FGNENDIPBHM.SetOrientation(transform.forward.x, transform.forward.y, transform.forward.z, transform.up.x, transform.up.y, transform.up.z);
				FGNENDIPBHM.Update();
			}
		}

		public void LIPMDGEFDHJ()
		{
			JBMLGDMNKAH = null;
		}

		public MAEOOALJMIF(CriAtomListener JLBBIEIJHOE)
		{
			FGNENDIPBHM = new CriAtomEx3dListener();
			DHJCFKAENLJ = JLBBIEIJHOE;
			JBMLGDMNKAH = null;
		}

		public void Dispose()
		{
			JPIHBGEJINI();
			GC.SuppressFinalize(this);
		}
	}

	private static HCJILPCEJLF BJNGHCLFJAL;

	private CriAtom KAAAMDHAMLP;

	private string GHABCFGFEGD = "";

	private Dictionary<string, CriAtomExAcb> LMGKOPNNEOD;

	private Dictionary<Guid, MBNLMPNFOML> CCGJAOLCEON;

	private Dictionary<Guid, MAEOOALJMIF> OJABPGEEPOC;

	private List<KeyValuePair<Guid, MAEOOALJMIF>> LDFAJLHEDAD;

	private Guid? JCDLEGOKIAP;

	public static HCJILPCEJLF IMEHFOJFKKB
	{
		get
		{
			if (BJNGHCLFJAL == null)
			{
				BJNGHCLFJAL = new HCJILPCEJLF();
			}
			return BJNGHCLFJAL;
		}
	}

	public static bool IIIIEDEGGIB
	{
		get
		{
			if (BJNGHCLFJAL == null)
			{
				return false;
			}
			return true;
		}
	}

	public static void ECAHOHJMFBH()
	{
		if (BJNGHCLFJAL != null)
		{
			BJNGHCLFJAL.Dispose();
			BJNGHCLFJAL = null;
		}
	}

	private MBNLMPNFOML NAICIBBJFEF(Guid NMDPPMBMFOP)
	{
		if (CCGJAOLCEON.ContainsKey(NMDPPMBMFOP))
		{
			return CCGJAOLCEON.get_Item(NMDPPMBMFOP);
		}
		MBNLMPNFOML mBNLMPNFOML = new MBNLMPNFOML();
		try
		{
			CCGJAOLCEON.Add(NMDPPMBMFOP, mBNLMPNFOML);
		}
		catch (Exception ex)
		{
			LoggerHelper.Error("[CRIWARE] Timeline Previewer: Failed adding preview player (" + ex.Message + ")");
		}
		return mBNLMPNFOML;
	}

	public HCJILPCEJLF()
	{
		LMGKOPNNEOD = new Dictionary<string, CriAtomExAcb>();
		CCGJAOLCEON = new Dictionary<Guid, MBNLMPNFOML>();
		OJABPGEEPOC = new Dictionary<Guid, MAEOOALJMIF>();
		LDFAJLHEDAD = new List<KeyValuePair<Guid, MAEOOALJMIF>>();
	}

	~HCJILPCEJLF()
	{
		FKBEHNIDJED(IHBJCAIGINM: false);
	}

	public void CBDJJOKGKHC(Guid NMDPPMBMFOP, float NGIIIJKBPKB)
	{
		NAICIBBJFEF(NMDPPMBMFOP).FOKCCMBPPMC.SetVolume(NGIIIJKBPKB);
	}

	public void DCHHELKHBCI(Guid NMDPPMBMFOP, string BEFHOJLAKLN, float IMBDBDFDNLH)
	{
		NAICIBBJFEF(NMDPPMBMFOP).FOKCCMBPPMC.SetAisacControl(BEFHOJLAKLN, IMBDBDFDNLH);
	}

	public void FHPIIEHCGHG(Guid NMDPPMBMFOP, bool PLMIMIKOJCG)
	{
		NAICIBBJFEF(NMDPPMBMFOP).FOKCCMBPPMC.Loop(PLMIMIKOJCG);
	}

	public void FENEBMDFJIP(Guid NMDPPMBMFOP, long PGCHIDHDOHF)
	{
		NAICIBBJFEF(NMDPPMBMFOP).FOKCCMBPPMC.SetStartTime(PGCHIDHDOHF);
	}

	public void JKGNIOMBKLD(Guid NMDPPMBMFOP, CriAtomExPlayback EHKNKBDGHLM)
	{
		NAICIBBJFEF(NMDPPMBMFOP).FOKCCMBPPMC.Update(EHKNKBDGHLM);
	}

	private void FKBEHNIDJED(bool IHBJCAIGINM)
	{
		foreach (MBNLMPNFOML value in CCGJAOLCEON.Values)
		{
			value.Dispose();
		}
		CCGJAOLCEON.Clear();
		foreach (CriAtomExAcb value2 in LMGKOPNNEOD.Values)
		{
			value2.Dispose();
		}
		LMGKOPNNEOD.Clear();
		foreach (MAEOOALJMIF value3 in OJABPGEEPOC.Values)
		{
			value3.Dispose();
		}
		OJABPGEEPOC.Clear();
		LDFAJLHEDAD.Clear();
	}

	public void JKLLIJIJCDC(CriAtomSourceBase EOHBHADIIED, Guid CHMKFHBCNIN)
	{
		_ = NAICIBBJFEF(CHMKFHBCNIN).FOKCCMBPPMC;
	}

	public void KNALEFKBHIC(bool EOMCDOLNMNO = true)
	{
		foreach (KeyValuePair<Guid, MBNLMPNFOML> item in CCGJAOLCEON)
		{
			if (EOMCDOLNMNO)
			{
				item.Value.FOKCCMBPPMC.StopWithoutReleaseTime();
			}
			else
			{
				item.Value.FOKCCMBPPMC.Stop();
			}
		}
	}

	public void FJIEKAACCDI(Guid NMDPPMBMFOP, CriAtomExAcb BFDGEMGOFLE, string KAILFNFONHF)
	{
		if (BFDGEMGOFLE != null && !string.IsNullOrEmpty(KAILFNFONHF))
		{
			NAICIBBJFEF(NMDPPMBMFOP).FOKCCMBPPMC.SetCue(BFDGEMGOFLE, KAILFNFONHF);
		}
	}

	public CriAtomExAcb HIIEAKMGAFJ(string PBFDNCCIAGO, string HOGJNNOEOJA)
	{
		if (string.IsNullOrEmpty(PBFDNCCIAGO))
		{
			return null;
		}
		KAAAMDHAMLP = UnityEngine.Object.FindObjectOfType<CriAtom>();
		if (KAAAMDHAMLP != null && GHABCFGFEGD != KAAAMDHAMLP.acfFile)
		{
			CriAtomEx.UnregisterAcf();
			CriAtomEx.RegisterAcf(null, Path.Combine(CriWare.Common.streamingAssetsPath, KAAAMDHAMLP.acfFile));
			GHABCFGFEGD = KAAAMDHAMLP.acfFile;
		}
		if (LMGKOPNNEOD.ContainsKey(PBFDNCCIAGO))
		{
			return LMGKOPNNEOD.get_Item(PBFDNCCIAGO);
		}
		CriAtomExAcb criAtomExAcb = CriAtomExAcb.LoadAcbFile(null, PBFDNCCIAGO, HOGJNNOEOJA);
		if (criAtomExAcb != null)
		{
			try
			{
				LMGKOPNNEOD.Add(PBFDNCCIAGO, criAtomExAcb);
			}
			catch (Exception ex)
			{
				_ = ex is ArgumentException;
			}
		}
		return criAtomExAcb;
	}

	public void OCKPHLILIGO(CriAtomListener[] HJOCGNMCCAM)
	{
		foreach (MAEOOALJMIF value in OJABPGEEPOC.Values)
		{
			value.Dispose();
		}
		OJABPGEEPOC.Clear();
		if (HJOCGNMCCAM == null || HJOCGNMCCAM.Length == 0)
		{
			return;
		}
		CriAtomListener.DummyNativeListener?.SetPosition(float.MaxValue, float.MaxValue, float.MaxValue);
		CriAtomListener.DummyNativeListener?.Update();
		for (int i = 0; i < HJOCGNMCCAM.Length; i++)
		{
			if (!OJABPGEEPOC.ContainsKey(HJOCGNMCCAM[i].guid))
			{
				OJABPGEEPOC.Add(HJOCGNMCCAM[i].guid, new MAEOOALJMIF(HJOCGNMCCAM[i]));
			}
		}
	}

	public void DJJKKPBFMLM(Guid NMDPPMBMFOP, float PHLIBECGKMO, CriAtomListener KGCECEKOMHD)
	{
		if (!JCDLEGOKIAP.HasValue)
		{
			JCDLEGOKIAP = NMDPPMBMFOP;
		}
		else if (JCDLEGOKIAP != NMDPPMBMFOP)
		{
			return;
		}
		if (KGCECEKOMHD != null && !OJABPGEEPOC.ContainsKey(KGCECEKOMHD.guid))
		{
			OJABPGEEPOC.Add(KGCECEKOMHD.guid, new MAEOOALJMIF(KGCECEKOMHD));
		}
		LDFAJLHEDAD.Clear();
		foreach (KeyValuePair<Guid, MAEOOALJMIF> item in OJABPGEEPOC)
		{
			if (item.Value.DHJCFKAENLJ == null)
			{
				LDFAJLHEDAD.Add(item);
			}
			else if (KGCECEKOMHD != null)
			{
				if (item.Key == KGCECEKOMHD.guid)
				{
					item.Value.AMCODGFHJHH(PHLIBECGKMO);
				}
				else
				{
					item.Value.EGMAHKDOIPI();
				}
			}
			else
			{
				item.Value.AMCODGFHJHH(PHLIBECGKMO);
			}
		}
		foreach (KeyValuePair<Guid, MAEOOALJMIF> item2 in LDFAJLHEDAD)
		{
			item2.Value.Dispose();
			OJABPGEEPOC.Remove(item2.Key);
		}
		if (OJABPGEEPOC.Count <= 0)
		{
			CriAtomListener.DummyNativeListener?.SetPosition(0f, 0f, 0f);
			CriAtomListener.DummyNativeListener?.Update();
		}
		else
		{
			CriAtomListener.DummyNativeListener?.SetPosition(float.MaxValue, float.MaxValue, float.MaxValue);
			CriAtomListener.DummyNativeListener?.Update();
		}
	}

	public void Dispose()
	{
		FKBEHNIDJED(IHBJCAIGINM: true);
		GC.SuppressFinalize(this);
	}

	public CriAtomExPlayback PADJHECFOCO(Guid NMDPPMBMFOP)
	{
		MBNLMPNFOML mBNLMPNFOML = NAICIBBJFEF(NMDPPMBMFOP);
		mBNLMPNFOML.LIPMDGEFDHJ();
		return mBNLMPNFOML.FOKCCMBPPMC.Start();
	}

	public void GMOHIAKOJEA(Guid NMDPPMBMFOP, float GHHANENOJKD)
	{
		NAICIBBJFEF(NMDPPMBMFOP).FOKCCMBPPMC.SetPitch(GHHANENOJKD);
	}

	public void HODOPAHHJIA(Guid NMDPPMBMFOP, bool EOMCDOLNMNO = true)
	{
		if (EOMCDOLNMNO)
		{
			NAICIBBJFEF(NMDPPMBMFOP).FOKCCMBPPMC.StopWithoutReleaseTime();
		}
		else
		{
			NAICIBBJFEF(NMDPPMBMFOP).FOKCCMBPPMC.Stop();
		}
	}

	public void OOBGHBFBBNM(Guid NMDPPMBMFOP, Transform PPJGFEAOAKE, float PHLIBECGKMO)
	{
		NAICIBBJFEF(NMDPPMBMFOP).AMCODGFHJHH(PPJGFEAOAKE.position, PPJGFEAOAKE.forward, PPJGFEAOAKE.up, PHLIBECGKMO);
	}
}
