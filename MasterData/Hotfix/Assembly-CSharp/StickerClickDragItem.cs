using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;

public class StickerClickDragItem : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class LOMJMGDMILM
	{
		public StickerClickDragItem _003C_003E4__this;

		public int loadVersion;

		public string commanderName;

		public PGCFGCPGOCP emojiData;

		public string spineName;

		internal void NNNFOGGECEN(string path, UnityEngine.Object o, object u)
		{
			GameObject gameObject = _003C_003E4__this.MOEKJCNDBOG(o as GameObject, "RightSpine", loadVersion);
			if (!(gameObject == null))
			{
				_003C_003E4__this.PDMOCOKJKKG = gameObject;
				_003C_003E4__this.PDMOCOKJKKG.transform.localPosition = Vector3.zero;
				_003C_003E4__this.PDMOCOKJKKG.layer = KBEBLHEANKM.HFBHJCMDEBI;
				GFSpine component = _003C_003E4__this.PDMOCOKJKKG.GetComponent<GFSpine>();
				component.DFGBMGNIAOB(NMBFAHLNFFF: true);
				component.PBEDHJLFBHF(commanderName);
				component.PADJHECFOCO(0, "idle", EIJJJNEBLLN: true);
				component.PADJHECFOCO(1, emojiData.EILNLHFLFDP, EIJJJNEBLLN: true);
				_003C_003E4__this.OJGBGBJAKBO?.Invoke(_003C_003E4__this);
			}
		}

		internal void BEPBOPCLOKK(string path, UnityEngine.Object o, object u)
		{
			GameObject gameObject = _003C_003E4__this.MOEKJCNDBOG(o as GameObject, "LeftSpine", loadVersion);
			if (!(gameObject == null))
			{
				_003C_003E4__this.DIPJLHKOCDK = gameObject;
				_003C_003E4__this.DIPJLHKOCDK.transform.localPosition = Vector3.zero;
				_003C_003E4__this.DIPJLHKOCDK.layer = KBEBLHEANKM.HFBHJCMDEBI;
				GFSpine component = _003C_003E4__this.DIPJLHKOCDK.GetComponent<GFSpine>();
				component.DFGBMGNIAOB(NMBFAHLNFFF: true);
				component.PBEDHJLFBHF(spineName);
				component.PADJHECFOCO("idle", EIJJJNEBLLN: true);
				component.GCOMOJDHOPL(IGFSpine.PPLAIOHHFIO.Left);
				_003C_003E4__this.OJGBGBJAKBO?.Invoke(_003C_003E4__this);
			}
		}

		internal void ALFFMFDGOCD(string path, UnityEngine.Object o, object u)
		{
			GameObject gameObject = _003C_003E4__this.MOEKJCNDBOG(o as GameObject, "FG", loadVersion);
			if (!(gameObject == null))
			{
				_003C_003E4__this.EHCGJABCDFK = gameObject;
				_003C_003E4__this.OJGBGBJAKBO?.Invoke(_003C_003E4__this);
			}
		}

		public LOMJMGDMILM()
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

	private int PAOJBKNDLED = 3;

	private uint OIMPOGDBPMC;

	[CompilerGenerated]
	private uint JBKDGALNAIC__BackingField;

	[CompilerGenerated]
	private IHLIMPKMAMA APDLHLFCEPH__BackingField;

	[CompilerGenerated]
	private bool AHDJJEPIINA__BackingField;

	[CompilerGenerated]
	private uint LNNPIKJLKEN__BackingField;

	[CompilerGenerated]
	private uint JDAODFLAJMF__BackingField;

	[CompilerGenerated]
	private uint HAKBDCMNKDG__BackingField;

	[CompilerGenerated]
	private bool DPMGADKBGAP__BackingField;

	private GameObject PDMOCOKJKKG;

	private GameObject DIPJLHKOCDK;

	private GameObject EHCGJABCDFK;

	private GameObject KBBIIPAAPDL;

	private int NKLHCFAIDED;

	private static readonly int GLHNEPOLBIB = Shader.PropertyToID("_BaseMap");

	public uint EEIHHPDOLBF => EFGLCGLPMEC.DMIEJBNMABN(FHIOIPCEOKC);

	public uint FHIOIPCEOKC
	{
		[CompilerGenerated]
		get
		{
			return JBKDGALNAIC__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			JBKDGALNAIC__BackingField = value;
		}
	}

	public IHLIMPKMAMA IKFKMEDHPLI
	{
		[CompilerGenerated]
		get
		{
			return APDLHLFCEPH__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			APDLHLFCEPH__BackingField = value;
		}
	}

	public bool OKLIOBFOMNI
	{
		[CompilerGenerated]
		get
		{
			return AHDJJEPIINA__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			AHDJJEPIINA__BackingField = value;
		}
	}

	public uint GCOIMLPPGIH
	{
		[CompilerGenerated]
		get
		{
			return LNNPIKJLKEN__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			LNNPIKJLKEN__BackingField = value;
		}
	}

	public uint KIOGICOKJEK
	{
		[CompilerGenerated]
		get
		{
			return JDAODFLAJMF__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			JDAODFLAJMF__BackingField = value;
		}
	}

	public uint OKDGMCINKEF
	{
		[CompilerGenerated]
		get
		{
			return HAKBDCMNKDG__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			HAKBDCMNKDG__BackingField = value;
		}
	}

	public bool BKEDOBFKPHP
	{
		[CompilerGenerated]
		get
		{
			return DPMGADKBGAP__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			DPMGADKBGAP__BackingField = value;
		}
	}

	public event Action<StickerClickDragItem> OJGBGBJAKBO;

	public void EOOHPGIEAPG(float LLKOLAIIBDB)
	{
		List<Transform> list = OEBJBOMIOFF();
		foreach (Transform item in list)
		{
			item.SetParent(transform.parent);
		}
		LLKOLAIIBDB -= LLKOLAIIBDB % 90f;
		transform.localRotation = Quaternion.Euler(new Vector3(0f, 0f, LLKOLAIIBDB));
		uint num = OKDGMCINKEF;
		uint num2 = KIOGICOKJEK;
		uint num3 = (KIOGICOKJEK = num);
		num3 = (OKDGMCINKEF = num2);
		foreach (Transform item2 in list)
		{
			item2.SetParent(transform);
		}
	}

	public StickerClickDragItem(Transform AFJHICHHJHH)
	{
	}

	private List<Transform> OEBJBOMIOFF()
	{
		List<Transform> list = GMCPLFDMMKO("light_proble_refe");
		foreach (Transform item in list)
		{
			item.rotation = Quaternion.identity;
		}
		return list;
	}

	public void LPGHBBNLIFA(IHLIMPKMAMA NKMIPLNKFGC, bool KFKFBMIJCDI = false, bool LIHKPFGEKCB = false, uint FODFCDFMHCG = 0u)
	{
		IJDLJALCAIJ();
		IKFKMEDHPLI = NKMIPLNKFGC;
		OKLIOBFOMNI = FODFCDFMHCG != 0;
		if (OKLIOBFOMNI)
		{
			GCOIMLPPGIH = NKMIPLNKFGC.HGPIFEECAEE;
		}
		FHIOIPCEOKC = (OKLIOBFOMNI ? FODFCDFMHCG : EFGLCGLPMEC.NJEBHJLFHLA(NKMIPLNKFGC.HGPIFEECAEE));
		if (NKMIPLNKFGC.PAPJDGEPNMB == 1 || NKMIPLNKFGC.PAPJDGEPNMB == 3)
		{
			KIOGICOKJEK = ((!KFKFBMIJCDI) ? NKMIPLNKFGC.LGANBHGNEGN : 3u);
			OKDGMCINKEF = ((!KFKFBMIJCDI) ? NKMIPLNKFGC.LGANBHGNEGN : 3u);
		}
		else
		{
			KIOGICOKJEK = NKMIPLNKFGC.IBMHMOOPJKL[0];
			OKDGMCINKEF = NKMIPLNKFGC.IBMHMOOPJKL[1];
		}
	}

	public void LDDAGPILMGO(float LLKOLAIIBDB)
	{
		transform.localRotation = Quaternion.Euler(new Vector3(0f, 0f, LLKOLAIIBDB));
	}

	public void JCDBOJLIDBB()
	{
		if (IKFKMEDHPLI.PAPJDGEPNMB == 2)
		{
			return;
		}
		Sprite sprite = null;
		if (IKFKMEDHPLI.PAPJDGEPNMB == 3)
		{
			OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(IKFKMEDHPLI.CICBJAGANKJ, ignoreEmpty: true);
			if (dataById != null)
			{
				sprite = APCFNMEIDEM.NKNPPPJIJLH(dataById.GPCAEFFCAME);
			}
		}
		else
		{
			HDFKLJFDGLD dataById2 = LKPKEOCIFAI.DMHANJNNHHD.GetDataById(IKFKMEDHPLI.BACOJOHKJMD, ignoreEmpty: true);
			if (dataById2 != null)
			{
				sprite = APCFNMEIDEM.NPPBJCMDLCL(dataById2.GPCAEFFCAME);
			}
		}
		MeshRenderer meshRenderer = transform.GetComponentsInChildren<MeshRenderer>().Last();
		if (sprite != null)
		{
			meshRenderer.material.mainTexture = sprite.texture;
		}
		if (meshRenderer.material.HasProperty(GLHNEPOLBIB))
		{
			meshRenderer.material.SetTextureScale(GLHNEPOLBIB, Vector2.one);
		}
	}

	public void ONBGKENIMBD()
	{
		LOMJMGDMILM CS_0024_003C_003E8__locals31 = new LOMJMGDMILM();
		CS_0024_003C_003E8__locals31._003C_003E4__this = this;
		if (!OKLIOBFOMNI)
		{
			return;
		}
		IJDLJALCAIJ();
		CS_0024_003C_003E8__locals31.loadVersion = NKLHCFAIDED;
		NIEGLFOPNPO nIEGLFOPNPO = Singleton<EFGLCGLPMEC>.Instance.ECNAEJFBLOH(FHIOIPCEOKC);
		if (nIEGLFOPNPO == null)
		{
			return;
		}
		PGCFGCPGOCP dataById = LKPKEOCIFAI.PLFAJKCKDAA.GetDataById(nIEGLFOPNPO.DLNKGDOLBNG.DDFILLABJKL[1]);
		MeshRenderer meshRenderer = transform.Find("BG")?.GetComponent<MeshRenderer>();
		if (dataById != null && meshRenderer != null)
		{
			Material sharedMaterial = Singleton<JIHMNDGPNMF>.Instance.CJBMOAEAKCN(dataById.OCFKANJMKOG);
			meshRenderer.sharedMaterial = sharedMaterial;
		}
		PGCFGCPGOCP dataById2 = LKPKEOCIFAI.PLFAJKCKDAA.GetDataById(nIEGLFOPNPO.DLNKGDOLBNG.DDFILLABJKL[3]);
		if (dataById2 != null)
		{
			if (GCOIMLPPGIH == 20022)
			{
				Singleton<JIHMNDGPNMF>.Instance.BKBJOJBOPPC(dataById2.OCFKANJMKOG, (string path, UnityEngine.Object o, object u) =>
				{
					GameObject gameObject = CS_0024_003C_003E8__locals31._003C_003E4__this.MOEKJCNDBOG(o as GameObject, "FG", CS_0024_003C_003E8__locals31.loadVersion);
					if (!(gameObject == null))
					{
						CS_0024_003C_003E8__locals31._003C_003E4__this.EHCGJABCDFK = gameObject;
						CS_0024_003C_003E8__locals31._003C_003E4__this.OJGBGBJAKBO?.Invoke(CS_0024_003C_003E8__locals31._003C_003E4__this);
					}
				});
			}
			else
			{
				MeshRenderer meshRenderer2 = transform.Find("FG")?.GetComponent<MeshRenderer>();
				if (meshRenderer2 != null)
				{
					Material sharedMaterial2 = Singleton<JIHMNDGPNMF>.Instance.CJBMOAEAKCN(dataById2.OCFKANJMKOG);
					meshRenderer2.sharedMaterial = sharedMaterial2;
				}
			}
		}
		CS_0024_003C_003E8__locals31.emojiData = LKPKEOCIFAI.PLFAJKCKDAA.GetDataById(nIEGLFOPNPO.DLNKGDOLBNG.DDFILLABJKL[2]);
		CS_0024_003C_003E8__locals31.commanderName = ((Singleton<AccountNetCmdHandler>.Instance.INKHHLBJPNH() == CKAPHICAFCE.Male) ? "Player_M" : "Player_F");
		Singleton<JIHMNDGPNMF>.Instance.HDJBHLLKGNP(CS_0024_003C_003E8__locals31.commanderName, (string path, UnityEngine.Object o, object u) =>
		{
			GameObject gameObject = CS_0024_003C_003E8__locals31._003C_003E4__this.MOEKJCNDBOG(o as GameObject, "RightSpine", CS_0024_003C_003E8__locals31.loadVersion);
			if (!(gameObject == null))
			{
				CS_0024_003C_003E8__locals31._003C_003E4__this.PDMOCOKJKKG = gameObject;
				CS_0024_003C_003E8__locals31._003C_003E4__this.PDMOCOKJKKG.transform.localPosition = Vector3.zero;
				CS_0024_003C_003E8__locals31._003C_003E4__this.PDMOCOKJKKG.layer = KBEBLHEANKM.HFBHJCMDEBI;
				GFSpine component = CS_0024_003C_003E8__locals31._003C_003E4__this.PDMOCOKJKKG.GetComponent<GFSpine>();
				component.DFGBMGNIAOB(NMBFAHLNFFF: true);
				component.PBEDHJLFBHF(CS_0024_003C_003E8__locals31.commanderName);
				component.PADJHECFOCO(0, "idle", EIJJJNEBLLN: true);
				component.PADJHECFOCO(1, CS_0024_003C_003E8__locals31.emojiData.EILNLHFLFDP, EIJJJNEBLLN: true);
				CS_0024_003C_003E8__locals31._003C_003E4__this.OJGBGBJAKBO?.Invoke(CS_0024_003C_003E8__locals31._003C_003E4__this);
			}
		});
		uint num = LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(nIEGLFOPNPO.DLNKGDOLBNG.DDFILLABJKL[0]).HFEHAIICHFN;
		CS_0024_003C_003E8__locals31.spineName = LKPKEOCIFAI.DBHBPOIKAPB.GetDataById(num).ENLMGGLOEFO;
		Singleton<JIHMNDGPNMF>.Instance.HDJBHLLKGNP(CS_0024_003C_003E8__locals31.spineName, (string path, UnityEngine.Object o, object u) =>
		{
			GameObject gameObject = CS_0024_003C_003E8__locals31._003C_003E4__this.MOEKJCNDBOG(o as GameObject, "LeftSpine", CS_0024_003C_003E8__locals31.loadVersion);
			if (!(gameObject == null))
			{
				CS_0024_003C_003E8__locals31._003C_003E4__this.DIPJLHKOCDK = gameObject;
				CS_0024_003C_003E8__locals31._003C_003E4__this.DIPJLHKOCDK.transform.localPosition = Vector3.zero;
				CS_0024_003C_003E8__locals31._003C_003E4__this.DIPJLHKOCDK.layer = KBEBLHEANKM.HFBHJCMDEBI;
				GFSpine component = CS_0024_003C_003E8__locals31._003C_003E4__this.DIPJLHKOCDK.GetComponent<GFSpine>();
				component.DFGBMGNIAOB(NMBFAHLNFFF: true);
				component.PBEDHJLFBHF(CS_0024_003C_003E8__locals31.spineName);
				component.PADJHECFOCO("idle", EIJJJNEBLLN: true);
				component.GCOMOJDHOPL(IGFSpine.PPLAIOHHFIO.Left);
				CS_0024_003C_003E8__locals31._003C_003E4__this.OJGBGBJAKBO?.Invoke(CS_0024_003C_003E8__locals31._003C_003E4__this);
			}
		});
	}

	private GameObject MOEKJCNDBOG(GameObject BJNGHCLFJAL, string IDCDGIOHPGO, int DHBKGIAMPPE)
	{
		if (BJNGHCLFJAL == null)
		{
			return null;
		}
		Transform transform = ((this != null && DHBKGIAMPPE == NKLHCFAIDED) ? base.transform.Find(IDCDGIOHPGO) : null);
		if (transform == null)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(BJNGHCLFJAL);
			return null;
		}
		BJNGHCLFJAL.transform.SetParent(transform, worldPositionStays: false);
		return BJNGHCLFJAL;
	}

	public void LLEMFCMBEJC()
	{
		Vector3 localScale = transform.localScale;
		if (IKFKMEDHPLI.PAPJDGEPNMB == 2 && transform.localEulerAngles.z % 180f != 0f)
		{
			transform.localScale = new Vector3(localScale.x, -1f * localScale.y, localScale.z);
		}
		else
		{
			transform.localScale = new Vector3(-1f * localScale.x, localScale.y, localScale.z);
		}
	}

	public void IJDLJALCAIJ()
	{
		NKLHCFAIDED++;
		if (PDMOCOKJKKG != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(PDMOCOKJKKG);
			PDMOCOKJKKG = null;
		}
		if (DIPJLHKOCDK != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(DIPJLHKOCDK);
			DIPJLHKOCDK = null;
		}
		if (EHCGJABCDFK != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(EHCGJABCDFK);
			EHCGJABCDFK = null;
		}
	}

	public void NKKEJDKGIKJ(bool GFDABLKFBKG)
	{
	}

	public void AOJJHIILIGN(bool JLDANEKNAAH)
	{
		BoxCollider component = transform.GetComponent<BoxCollider>();
		if (component != null)
		{
			component.enabled = JLDANEKNAAH;
		}
	}

	public void MCLOAIMNGJG()
	{
		BKEDOBFKPHP = true;
	}

	public bool NCMCLFHLBLP()
	{
		return transform.localScale.x < 0f;
	}

	public void KBJPFDFPJAE(float LLKOLAIIBDB)
	{
		int num = Mathf.CeilToInt(LLKOLAIIBDB);
		List<Transform> list = OEBJBOMIOFF();
		foreach (Transform item in list)
		{
			item.SetParent(transform.parent);
		}
		num -= num % 90;
		transform.localRotation = Quaternion.Euler(new Vector3(0f, 0f, num));
		if (num % 180 != 0)
		{
			uint num2 = OKDGMCINKEF;
			uint num3 = KIOGICOKJEK;
			uint num4 = (KIOGICOKJEK = num2);
			num4 = (OKDGMCINKEF = num3);
		}
		foreach (Transform item2 in list)
		{
			item2.SetParent(transform);
		}
	}

	public List<Transform> GMCPLFDMMKO(string DOBECFGDNCH)
	{
		List<Transform> list = new List<Transform>();
		for (int i = 0; i < transform.childCount; i++)
		{
			Transform child = transform.GetChild(i);
			if (child.name.StartsWith(DOBECFGDNCH))
			{
				list.Add(child);
			}
		}
		return list;
	}

	public int OMPDNEFANPI()
	{
		return (int)(transform.rotation.eulerAngles.z / 3f);
	}
}
