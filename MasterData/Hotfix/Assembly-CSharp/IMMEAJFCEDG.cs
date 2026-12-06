using System;
using System.Collections.Generic;
using CommonFrameWork;
using LogEngine;
using UnityEngine;

public class IMMEAJFCEDG : Singleton<IMMEAJFCEDG>
{
	private class BCFGIIOMDDC
	{
		private Renderer HIIALMJGPIK;

		private Material[] EABHBKCNIBG;

		private Material BAPMKAPABPB;

		private Material[] HGGCOLNDMNB;

		private Material EDHLFNLOIDK;

		private Material[] AIKMBAEMMBH;

		private Material DGHEHDMNHHM;

		private float GKAMCCNLDGH;

		private float IPCGPPBALPM;

		private Color MCEDEAMLBJG;

		private bool PGEAEPNMPIC;

		private float BHFHPHCNEML;

		private float FHCHOAEIGKD;

		private float LBPGCNDHBOG;

		private float OAFGLDJGDEA;

		public static int ABHBBNLFACB = Shader.PropertyToID("_Transparent");

		public static int MOGLGJKKILF = Shader.PropertyToID("_LerpColor");

		public static int NPLHHLIBFIC = Shader.PropertyToID("_LerpWeight");

		public static int CBGAKCHPAKN = Shader.PropertyToID("_FadeHeightProgress");

		private EIHDBNODNHE PBCKFIGIMNK;

		private EIHDBNODNHE LOHOCMJLEAC;

		private EIHDBNODNHE EDCCOKJGNLO;

		public static int JMEOIGBOGOJ = Shader.PropertyToID("_AoeSelectColor");

		public static int FGPLPEGMPJF = Shader.PropertyToID("_AoeSelect");

		private void BFOBOFGGDAA(float NCAKKBGLALN)
		{
			GKAMCCNLDGH = NCAKKBGLALN;
			DBADKECMINL();
			if (DGHEHDMNHHM != null)
			{
				DGHEHDMNHHM.SetFloat(ABHBBNLFACB, NCAKKBGLALN);
			}
		}

		private void FLNMACGANLM(float PBJNMIALFIJ)
		{
			if (EDCCOKJGNLO != null)
			{
				EDCCOKJGNLO.Update(PBJNMIALFIJ);
				JJDPKDMAOBD(EDCCOKJGNLO.IMBDBDFDNLH);
			}
		}

		public void DGGKOILCEBJ(float NCAKKBGLALN, float MKLGCENPBKL = 0f, DLKCFCPAFPC HNPGOLMJMEE = DLKCFCPAFPC.linear, float BDPEIKPKEAL = 0f, float PHMGLOHPCNN = 0f, float KLPEEJHJKCI = 0f, float JCABJMNEBFJ = 0f)
		{
			if (PHMGLOHPCNN > 0f && !Mathf.Approximately(BDPEIKPKEAL, IPCGPPBALPM))
			{
				float mKLGCENPBKL = PHMGLOHPCNN * Mathf.Abs(IPCGPPBALPM - BDPEIKPKEAL);
				if (PBCKFIGIMNK == null)
				{
					PBCKFIGIMNK = new EIHDBNODNHE(IPCGPPBALPM, BDPEIKPKEAL, mKLGCENPBKL, HNPGOLMJMEE);
				}
				else if (!Mathf.Approximately(LBPGCNDHBOG, BDPEIKPKEAL))
				{
					PBCKFIGIMNK.HBGHGKJEBNF(IPCGPPBALPM, BDPEIKPKEAL, mKLGCENPBKL, HNPGOLMJMEE);
				}
			}
			else
			{
				PBCKFIGIMNK?.OFCHJEBIIKP();
				KHBANOLBOPL(BDPEIKPKEAL);
			}
			if (MKLGCENPBKL > 0f && !Mathf.Approximately(NCAKKBGLALN, GKAMCCNLDGH))
			{
				float mKLGCENPBKL2 = MKLGCENPBKL * Mathf.Abs(GKAMCCNLDGH - NCAKKBGLALN);
				if (LOHOCMJLEAC == null)
				{
					LOHOCMJLEAC = new EIHDBNODNHE(GKAMCCNLDGH, NCAKKBGLALN, mKLGCENPBKL2, HNPGOLMJMEE);
				}
				else if (!Mathf.Approximately(FHCHOAEIGKD, NCAKKBGLALN))
				{
					LOHOCMJLEAC.HBGHGKJEBNF(GKAMCCNLDGH, NCAKKBGLALN, mKLGCENPBKL2, HNPGOLMJMEE);
				}
			}
			else
			{
				LOHOCMJLEAC?.OFCHJEBIIKP();
				BFOBOFGGDAA(NCAKKBGLALN);
			}
			if (JCABJMNEBFJ > 0f && !Mathf.Approximately(KLPEEJHJKCI, BHFHPHCNEML))
			{
				float mKLGCENPBKL3 = JCABJMNEBFJ * Mathf.Abs(BHFHPHCNEML - KLPEEJHJKCI);
				if (EDCCOKJGNLO == null)
				{
					EDCCOKJGNLO = new EIHDBNODNHE(BHFHPHCNEML, KLPEEJHJKCI, mKLGCENPBKL3, HNPGOLMJMEE);
				}
				else if (!Mathf.Approximately(OAFGLDJGDEA, KLPEEJHJKCI))
				{
					EDCCOKJGNLO.HBGHGKJEBNF(BHFHPHCNEML, KLPEEJHJKCI, mKLGCENPBKL3, HNPGOLMJMEE);
				}
			}
			else
			{
				EDCCOKJGNLO?.OFCHJEBIIKP();
				JJDPKDMAOBD(KLPEEJHJKCI);
			}
			if (PHMGLOHPCNN > 0f)
			{
				PGEAEPNMPIC = BDPEIKPKEAL > 0.5f;
			}
			else
			{
				PGEAEPNMPIC = GKAMCCNLDGH > NCAKKBGLALN;
			}
			FHCHOAEIGKD = NCAKKBGLALN;
			LBPGCNDHBOG = BDPEIKPKEAL;
			OAFGLDJGDEA = KLPEEJHJKCI;
		}

		private void AOLMAMLCLLP(float PBJNMIALFIJ)
		{
			if (LOHOCMJLEAC != null)
			{
				LOHOCMJLEAC.Update(PBJNMIALFIJ);
				BFOBOFGGDAA(LOHOCMJLEAC.IMBDBDFDNLH);
			}
		}

		public void MPCNKJNKGOL(Renderer CLIFEGJBLGN)
		{
			HIIALMJGPIK = CLIFEGJBLGN;
			BAPMKAPABPB = HIIALMJGPIK.sharedMaterial;
			HGGCOLNDMNB = HIIALMJGPIK.sharedMaterials;
			EDHLFNLOIDK = HIIALMJGPIK.material;
			AIKMBAEMMBH = HIIALMJGPIK.materials;
			EABHBKCNIBG = new Material[HGGCOLNDMNB.Length];
			GKAMCCNLDGH = 1f;
			ColorUtility.TryParseHtmlString("#" + LKPKEOCIFAI.CAHFMCNKGKL.PDNOCKNMPLE, out var color);
			MCEDEAMLBJG = color;
		}

		public void DBADKECMINL()
		{
			if (EABHBKCNIBG == null)
			{
				LoggerHelper.Error("StaticObjectManager CheckMaterial is null");
			}
			else
			{
				if (HGGCOLNDMNB.Length == 0)
				{
					return;
				}
				if (IPCGPPBALPM > 0.99f)
				{
					if (GKAMCCNLDGH > 0.99f && BHFHPHCNEML < 0.02f)
					{
						BOAJPLGJBJI(KPMCDAFHDMH: false);
					}
					else
					{
						BOAJPLGJBJI(KPMCDAFHDMH: true);
					}
				}
				else
				{
					BOAJPLGJBJI(KPMCDAFHDMH: false);
				}
			}
		}

		private void JPIANGCNOCH()
		{
			if (DGHEHDMNHHM != null)
			{
				Singleton<IMMEAJFCEDG>.Instance.HDLGDAFCEIP(DGHEHDMNHHM);
				DGHEHDMNHHM = null;
				for (int i = 0; i < EABHBKCNIBG.Length; i++)
				{
					EABHBKCNIBG[i] = null;
				}
			}
		}

		public bool Update(float PBJNMIALFIJ)
		{
			bool flag = PBCKFIGIMNK != null && !PBCKFIGIMNK.OGLKPEKPCIA && HIIALMJGPIK != null;
			bool flag2 = LOHOCMJLEAC != null && !LOHOCMJLEAC.OGLKPEKPCIA && HIIALMJGPIK != null;
			bool flag3 = EDCCOKJGNLO != null && !EDCCOKJGNLO.OGLKPEKPCIA && HIIALMJGPIK != null;
			if (flag | flag2 | flag3)
			{
				if (PGEAEPNMPIC)
				{
					if (flag)
					{
						IGGBAEPIDKA(PBJNMIALFIJ);
					}
					else
					{
						AOLMAMLCLLP(PBJNMIALFIJ);
						FLNMACGANLM(PBJNMIALFIJ);
					}
				}
				else if (flag2 | flag3)
				{
					AOLMAMLCLLP(PBJNMIALFIJ);
					FLNMACGANLM(PBJNMIALFIJ);
				}
				else
				{
					IGGBAEPIDKA(PBJNMIALFIJ);
				}
				return false;
			}
			return true;
		}

		public BCFGIIOMDDC()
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

		public void IGGBAEPIDKA(float PBJNMIALFIJ)
		{
			if (PBCKFIGIMNK != null)
			{
				PBCKFIGIMNK.Update(PBJNMIALFIJ);
				KHBANOLBOPL(PBCKFIGIMNK.IMBDBDFDNLH);
			}
		}

		private void BOAJPLGJBJI(bool KPMCDAFHDMH)
		{
			if (KPMCDAFHDMH)
			{
				HHCPGOCAHAE();
				HIIALMJGPIK.material = EABHBKCNIBG[0];
				HIIALMJGPIK.materials = EABHBKCNIBG;
			}
			else
			{
				JPIANGCNOCH();
				HIIALMJGPIK.material = EDHLFNLOIDK;
				HIIALMJGPIK.materials = AIKMBAEMMBH;
			}
		}

		public void KAOHEJJDPAB(Color DEMILDDLMBN, bool LIGNEHLDCCF)
		{
			if (HIIALMJGPIK.material.HasProperty(FGPLPEGMPJF))
			{
				HIIALMJGPIK.material.SetFloat(FGPLPEGMPJF, LIGNEHLDCCF ? 1 : 0);
			}
			if (HIIALMJGPIK.material.HasProperty(JMEOIGBOGOJ))
			{
				HIIALMJGPIK.material.SetColor(JMEOIGBOGOJ, DEMILDDLMBN);
			}
		}

		private void JJDPKDMAOBD(float IMBDBDFDNLH)
		{
			BHFHPHCNEML = IMBDBDFDNLH;
			DBADKECMINL();
			if (DGHEHDMNHHM != null)
			{
				DGHEHDMNHHM.SetFloat(CBGAKCHPAKN, IMBDBDFDNLH);
			}
		}

		private void HHCPGOCAHAE()
		{
			if (DGHEHDMNHHM == null)
			{
				DGHEHDMNHHM = Singleton<IMMEAJFCEDG>.Instance.CDBKBEOANKH();
				for (int i = 0; i < EABHBKCNIBG.Length; i++)
				{
					EABHBKCNIBG[i] = DGHEHDMNHHM;
				}
			}
		}

		private void KHBANOLBOPL(float IMBDBDFDNLH)
		{
			IPCGPPBALPM = IMBDBDFDNLH;
			DBADKECMINL();
			if (EDHLFNLOIDK == null || AIKMBAEMMBH == null)
			{
				return;
			}
			EDHLFNLOIDK.SetColor(MOGLGJKKILF, MCEDEAMLBJG);
			EDHLFNLOIDK.SetFloat(NPLHHLIBFIC, IPCGPPBALPM);
			if (AIKMBAEMMBH.Length > 1)
			{
				Material[] aIKMBAEMMBH = AIKMBAEMMBH;
				foreach (Material obj in aIKMBAEMMBH)
				{
					obj.SetColor(MOGLGJKKILF, MCEDEAMLBJG);
					obj.SetFloat(NPLHHLIBFIC, IPCGPPBALPM);
				}
			}
		}

		public void NIJCKENBIHJ()
		{
			if (HIIALMJGPIK != null)
			{
				HIIALMJGPIK.material = BAPMKAPABPB;
				HIIALMJGPIK.materials = HGGCOLNDMNB;
			}
			if (EDHLFNLOIDK != null)
			{
				UnityEngine.Object.Destroy(EDHLFNLOIDK);
			}
			if (AIKMBAEMMBH != null)
			{
				Material[] aIKMBAEMMBH = AIKMBAEMMBH;
				for (int i = 0; i < aIKMBAEMMBH.Length; i++)
				{
					UnityEngine.Object.Destroy(aIKMBAEMMBH[i]);
				}
			}
			EABHBKCNIBG = null;
			if (DGHEHDMNHHM != null)
			{
				UnityEngine.Object.Destroy(DGHEHDMNHHM);
			}
			DGHEHDMNHHM = null;
			LOHOCMJLEAC = null;
			PBCKFIGIMNK = null;
			EDCCOKJGNLO = null;
			EDHLFNLOIDK = null;
			AIKMBAEMMBH = null;
		}
	}

	private class JHAIIBIEGGN
	{
		private GameObject ADEEMNGBBNB;

		private Renderer[] GHALIFMEJBO;

		private GameObject[] ENBMBPCJNML;

		protected List<BCFGIIOMDDC> EEHDDDMMJEN;

		public GameObject LLJMDMEOLKJ => ADEEMNGBBNB;

		public void NIJCKENBIHJ()
		{
			if (EEHDDDMMJEN != null)
			{
				for (int i = 0; i < EEHDDDMMJEN.Count; i++)
				{
					Singleton<IMMEAJFCEDG>.Instance.ELBDDCMALLO(EEHDDDMMJEN.get_Item(i));
					EEHDDDMMJEN.get_Item(i).NIJCKENBIHJ();
				}
				for (int j = 0; j < GHALIFMEJBO.Length; j++)
				{
					Singleton<IMMEAJFCEDG>.Instance.EPBPDELNBDA.Remove(GHALIFMEJBO[j].GetInstanceID());
				}
				EEHDDDMMJEN.Clear();
				EEHDDDMMJEN = null;
				GHALIFMEJBO = null;
				ADEEMNGBBNB = null;
				ENBMBPCJNML = null;
			}
		}

		public JHAIIBIEGGN(GameObject GPELAKCHOFG)
		{
			ADEEMNGBBNB = GPELAKCHOFG;
			GHALIFMEJBO = ADEEMNGBBNB.GetComponentsInChildren<Renderer>();
			ParticleSystem[] componentsInChildren = ADEEMNGBBNB.GetComponentsInChildren<ParticleSystem>();
			if (componentsInChildren.Length == 0)
			{
				return;
			}
			List<GameObject> list = global::CBJBMMNFNCJ<List<GameObject>>.BPNNBLKPKGL();
			list.Clear();
			ParticleSystem[] array = componentsInChildren;
			foreach (ParticleSystem particleSystem in array)
			{
				list.Add(particleSystem.gameObject);
			}
			for (int num = list.Count - 1; num >= 0; num--)
			{
				GameObject gameObject = list.get_Item(num);
				bool flag = false;
				for (int j = 0; j < list.Count; j++)
				{
					if (j != num && gameObject.transform.IsChildOf(list.get_Item(j).transform))
					{
						flag = true;
						break;
					}
				}
				if (flag)
				{
					list.RemoveAt(num);
				}
			}
			ENBMBPCJNML = ((list.Count > 0) ? list.ToArray() : Array.Empty<GameObject>());
			global::CBJBMMNFNCJ<List<GameObject>>.ReleaseGlobal(list);
		}

		private void FFJHNEAGPAK()
		{
			if (EEHDDDMMJEN != null)
			{
				return;
			}
			EEHDDDMMJEN = new List<BCFGIIOMDDC>();
			for (int i = 0; i < GHALIFMEJBO.Length; i++)
			{
				Renderer renderer = GHALIFMEJBO[i];
				if (renderer is ParticleSystemRenderer)
				{
					continue;
				}
				if (renderer.sharedMaterials.Length != 0)
				{
					int instanceID = renderer.GetInstanceID();
					if (!Singleton<IMMEAJFCEDG>.Instance.EPBPDELNBDA.TryGetValue(instanceID, out var value))
					{
						value = new BCFGIIOMDDC();
						Singleton<IMMEAJFCEDG>.Instance.EPBPDELNBDA.Add(instanceID, value);
						value.MPCNKJNKGOL(renderer);
					}
					EEHDDDMMJEN.Add(value);
				}
				else
				{
					Debug.LogError("检测到异常的材质节点" + GHALIFMEJBO[i].name, GHALIFMEJBO[i].transform);
				}
			}
		}

		public void DGGKOILCEBJ(float NCAKKBGLALN, float MKLGCENPBKL = 0f, DLKCFCPAFPC HNPGOLMJMEE = DLKCFCPAFPC.linear, float BDPEIKPKEAL = 0f, float PHMGLOHPCNN = 0f, float KLPEEJHJKCI = 0f, float JCABJMNEBFJ = 0f)
		{
			BHFFJFMEHCK(NCAKKBGLALN);
			if (GHALIFMEJBO == null)
			{
				return;
			}
			FFJHNEAGPAK();
			if (LLJMDMEOLKJ == null || EEHDDDMMJEN == null)
			{
				return;
			}
			for (int i = 0; i < EEHDDDMMJEN.Count; i++)
			{
				EEHDDDMMJEN.get_Item(i).DGGKOILCEBJ(NCAKKBGLALN, MKLGCENPBKL, HNPGOLMJMEE, BDPEIKPKEAL, PHMGLOHPCNN, KLPEEJHJKCI, JCABJMNEBFJ);
				if (MKLGCENPBKL > 0f)
				{
					Singleton<IMMEAJFCEDG>.Instance.BBOFPKAFCCF(EEHDDDMMJEN.get_Item(i));
				}
			}
		}

		public void KAOHEJJDPAB(Color DEMILDDLMBN, bool LIGNEHLDCCF)
		{
			if (GHALIFMEJBO == null)
			{
				return;
			}
			FFJHNEAGPAK();
			if (!(LLJMDMEOLKJ == null) && EEHDDDMMJEN != null)
			{
				for (int i = 0; i < EEHDDDMMJEN.Count; i++)
				{
					EEHDDDMMJEN.get_Item(i).KAOHEJJDPAB(DEMILDDLMBN, LIGNEHLDCCF);
				}
			}
		}

		private void BHFFJFMEHCK(float NCAKKBGLALN)
		{
			if (ENBMBPCJNML != null)
			{
				GameObject[] eNBMBPCJNML = ENBMBPCJNML;
				for (int i = 0; i < eNBMBPCJNML.Length; i++)
				{
					eNBMBPCJNML[i].SetActive(NCAKKBGLALN > 0.99f);
				}
			}
		}
	}

	private Dictionary<GameObject, JHAIIBIEGGN> ONCKDALNJHO = new Dictionary<GameObject, JHAIIBIEGGN>();

	private Dictionary<int, BCFGIIOMDDC> EPBPDELNBDA = new Dictionary<int, BCFGIIOMDDC>();

	private List<BCFGIIOMDDC> AODNJFJADNE = new List<BCFGIIOMDDC>();

	private List<BCFGIIOMDDC> BHBPEKMNPLM = new List<BCFGIIOMDDC>();

	public Material CDBKBEOANKH()
	{
		return PDHKJLCNAIB();
	}

	private void ELBDDCMALLO(BCFGIIOMDDC PJKHNBALGDI)
	{
		AODNJFJADNE.Remove(PJKHNBALGDI);
	}

	public void KAOHEJJDPAB(GameObject LLJMDMEOLKJ, Color DEMILDDLMBN, bool LIGNEHLDCCF)
	{
		if (!(LLJMDMEOLKJ == null))
		{
			OCHILLEJNJI(LLJMDMEOLKJ).KAOHEJJDPAB(DEMILDDLMBN, LIGNEHLDCCF);
		}
	}

	private void BBOFPKAFCCF(BCFGIIOMDDC PJKHNBALGDI)
	{
		if (!AODNJFJADNE.Contains(PJKHNBALGDI))
		{
			AODNJFJADNE.Add(PJKHNBALGDI);
		}
	}

	private JHAIIBIEGGN OCHILLEJNJI(GameObject JKMODABLHPC)
	{
		if (ONCKDALNJHO.ContainsKey(JKMODABLHPC))
		{
			return ONCKDALNJHO.get_Item(JKMODABLHPC);
		}
		JHAIIBIEGGN jHAIIBIEGGN = new JHAIIBIEGGN(JKMODABLHPC);
		ONCKDALNJHO.Add(JKMODABLHPC, jHAIIBIEGGN);
		return jHAIIBIEGGN;
	}

	private Material PDHKJLCNAIB()
	{
		return new Material(APEBDBONLFN.OJBEACEOCJG(HNLEPPBJLBO.eEnvTransparent));
	}

	public void JDBOBCBBAIE(GameObject JKMODABLHPC)
	{
		if (ONCKDALNJHO.ContainsKey(JKMODABLHPC))
		{
			ONCKDALNJHO.get_Item(JKMODABLHPC).NIJCKENBIHJ();
			ONCKDALNJHO.Remove(JKMODABLHPC);
		}
	}

	public void CKJMPBMDOBD()
	{
	}

	public void KFOIOMMGMCH(GameObject JKMODABLHPC, float NCAKKBGLALN, float MKLGCENPBKL, DLKCFCPAFPC HNPGOLMJMEE = DLKCFCPAFPC.linear, float BDPEIKPKEAL = 0f, float PHMGLOHPCNN = 0f, float KLPEEJHJKCI = 0f, float JCABJMNEBFJ = 0f)
	{
		if (!(JKMODABLHPC == null))
		{
			OCHILLEJNJI(JKMODABLHPC).DGGKOILCEBJ(NCAKKBGLALN, MKLGCENPBKL, HNPGOLMJMEE, BDPEIKPKEAL, PHMGLOHPCNN, KLPEEJHJKCI, JCABJMNEBFJ);
		}
	}

	public void HDLGDAFCEIP(Material GBHHJDCNCLH)
	{
	}

	public void CKIPFBIEOBL(float PBJNMIALFIJ)
	{
		if (AODNJFJADNE.Count <= 0)
		{
			return;
		}
		BHBPEKMNPLM.Clear();
		foreach (BCFGIIOMDDC item in AODNJFJADNE)
		{
			if (item.Update(PBJNMIALFIJ))
			{
				BHBPEKMNPLM.Add(item);
			}
		}
		foreach (BCFGIIOMDDC item2 in BHBPEKMNPLM)
		{
			AODNJFJADNE.Remove(item2);
		}
	}

	public void NIJCKENBIHJ()
	{
		AODNJFJADNE.Clear();
		foreach (KeyValuePair<GameObject, JHAIIBIEGGN> item in ONCKDALNJHO)
		{
			item.Value.NIJCKENBIHJ();
		}
		ONCKDALNJHO.Clear();
		EPBPDELNBDA.Clear();
	}

	public void PHKHGCDGAPM(GameObject JKMODABLHPC, float NCAKKBGLALN)
	{
		if (!(JKMODABLHPC == null))
		{
			OCHILLEJNJI(JKMODABLHPC).DGGKOILCEBJ(NCAKKBGLALN);
		}
	}
}
