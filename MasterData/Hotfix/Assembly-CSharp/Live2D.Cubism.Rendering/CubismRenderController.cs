using System;
using System.Runtime.CompilerServices;
using Live2D.Cubism.Core;
using Live2D.Cubism.Framework;
using UnityEngine;

namespace Live2D.Cubism.Rendering;

[ExecuteInEditMode]
[NLAINGLDMNF]
public sealed class CubismRenderController : MonoBehaviour, KKAGGKILCDO, MFIGAOFMPGC
{
	[HideInInspector]
	[SerializeField]
	public float Opacity = 1f;

	[SerializeField]
	[HideInInspector]
	private float _lastOpacity;

	[HideInInspector]
	[SerializeField]
	private int _sortingLayerId;

	[SerializeField]
	[HideInInspector]
	private NHNJGNNINBE _sortingMode;

	[SerializeField]
	[HideInInspector]
	private int _sortingOrder;

	[SerializeField]
	public Camera CameraToFace;

	[SerializeField]
	[HideInInspector]
	private UnityEngine.Object _drawOrderHandler;

	[NonSerialized]
	private GHCMHHFGMJO LBIHEHMCOAE;

	[HideInInspector]
	[SerializeField]
	private UnityEngine.Object _opacityHandler;

	private BFJEOPNKJKJ MPMDGPBCFHE;

	[HideInInspector]
	[SerializeField]
	public float _depthOffset = 1E-05f;

	private Transform CCCNGKINNJG;

	[NonSerialized]
	private CubismRenderer[] BKALDFGNOGO;

	[CompilerGenerated]
	private bool PCIOIJKAEAN__BackingField;

	private float LBDANIHPLNF
	{
		get
		{
			return _lastOpacity;
		}
		set
		{
			_lastOpacity = value;
		}
	}

	public string LIFCOAGKFPF
	{
		get
		{
			return SortingLayer.IDToName(CBCCLJGAMBO);
		}
		set
		{
			CBCCLJGAMBO = SortingLayer.NameToID(value);
		}
	}

	public int CBCCLJGAMBO
	{
		get
		{
			return _sortingLayerId;
		}
		set
		{
			if (value != _sortingLayerId)
			{
				_sortingLayerId = value;
				CubismRenderer[] array = KOGDDPLFAPL;
				for (int i = 0; i < array.Length; i++)
				{
					array[i].PDNAOFJAHPA(_sortingLayerId);
				}
			}
		}
	}

	public NHNJGNNINBE NOFLGMNDGJN
	{
		get
		{
			return _sortingMode;
		}
		set
		{
			if (value != _sortingMode)
			{
				_sortingMode = value;
				CubismRenderer[] array = KOGDDPLFAPL;
				for (int i = 0; i < array.Length; i++)
				{
					array[i].LLBCBBPMBCC(_sortingMode);
				}
			}
		}
	}

	public int GGGMNGFNPJH
	{
		get
		{
			return _sortingOrder;
		}
		set
		{
			if (value != _sortingOrder)
			{
				_sortingOrder = value;
				CubismRenderer[] array = KOGDDPLFAPL;
				for (int i = 0; i < array.Length; i++)
				{
					array[i].JJKOPCIDPKK(GGGMNGFNPJH);
				}
			}
		}
	}

	public UnityEngine.Object PGEHNOIPAPJ
	{
		get
		{
			return _drawOrderHandler;
		}
		set
		{
			_drawOrderHandler = value.JAGOHOALAKM<GHCMHHFGMJO>();
		}
	}

	private GHCMHHFGMJO OHBGDJNEENF
	{
		get
		{
			if (LBIHEHMCOAE == null)
			{
				LBIHEHMCOAE = PGEHNOIPAPJ.NMHHGLIINFJ<GHCMHHFGMJO>();
			}
			return LBIHEHMCOAE;
		}
	}

	public UnityEngine.Object BIELGENPAPP
	{
		get
		{
			return _opacityHandler;
		}
		set
		{
			_opacityHandler = value.JAGOHOALAKM<BFJEOPNKJKJ>();
		}
	}

	private BFJEOPNKJKJ GIBMJDOPFND
	{
		get
		{
			if (MPMDGPBCFHE == null)
			{
				MPMDGPBCFHE = BIELGENPAPP.NMHHGLIINFJ<BFJEOPNKJKJ>();
			}
			return MPMDGPBCFHE;
		}
	}

	public float ELAHPNLBCDO
	{
		get
		{
			return _depthOffset;
		}
		set
		{
			if (!(Mathf.Abs(value - _depthOffset) < Mathf.Epsilon))
			{
				_depthOffset = value;
				CubismRenderer[] array = KOGDDPLFAPL;
				for (int i = 0; i < array.Length; i++)
				{
					array[i].DCGGGGGCKFO(_depthOffset);
				}
			}
		}
	}

	private CubismModel AEMIODFJKKJ => this.EJMBEPBDDBH();

	private Transform KHGLLBNACIN
	{
		get
		{
			if (CCCNGKINNJG == null)
			{
				CCCNGKINNJG = AEMIODFJKKJ.IEDCKKJPOEK[0].transform.parent;
			}
			return CCCNGKINNJG;
		}
	}

	public CubismRenderer[] KOGDDPLFAPL
	{
		get
		{
			if (BKALDFGNOGO == null)
			{
				Component[] oCFPBMHKNFO = AEMIODFJKKJ.IEDCKKJPOEK;
				BKALDFGNOGO = oCFPBMHKNFO.EFAPEMFCKID<CubismRenderer>();
			}
			return BKALDFGNOGO;
		}
		private set
		{
			BKALDFGNOGO = value;
		}
	}

	[HideInInspector]
	public bool PFPLDNCNEGB
	{
		[CompilerGenerated]
		get
		{
			return PCIOIJKAEAN__BackingField;
		}
		[CompilerGenerated]
		set
		{
			PCIOIJKAEAN__BackingField = value;
		}
	}

	public int FHLFFMNNOAP => GLLHDGPCJGC.GGCOBPCFMFI;

	public bool CHNIADMGAJM => true;

	public int MNNDECMOKMC => FHLFFMNNOAP;

	private void OGALNGKDDGL(CubismModel KLEKEKBHFIK, LGCOOONLEED[] DMLAAAJAFLL)
	{
		CubismDrawable[] array = KLEKEKBHFIK.IEDCKKJPOEK;
		CubismRenderer[] array2 = KOGDDPLFAPL;
		for (int i = 0; i < DMLAAAJAFLL.Length && i < array2.Length; i++)
		{
			array2[i].BPHKHLIPFPP(DMLAAAJAFLL[i]);
		}
		GHCMHHFGMJO gHCMHHFGMJO = OHBGDJNEENF;
		if (gHCMHHFGMJO == null)
		{
			return;
		}
		for (int j = 0; j < DMLAAAJAFLL.Length; j++)
		{
			if (DMLAAAJAFLL[j].IANKLLLJLEJ)
			{
				gHCMHHFGMJO.ALLOHKHKANB(this, array[j], DMLAAAJAFLL[j].GLGAPBLMBGG);
			}
		}
	}

	public void OAGPFHBGKLJ()
	{
		if (!(AEMIODFJKKJ == null))
		{
			FLIDOFCBNOA();
			AEMIODFJKKJ.NLKBAKOHHAL += OGALNGKDDGL;
		}
	}

	public void EADLCGFOODK()
	{
		IFEOEGOLKAI();
	}

	public void IFEOEGOLKAI()
	{
		if (enabled)
		{
			HCOGBNKDBMC();
			if (!(CameraToFace == null))
			{
				KHGLLBNACIN.rotation = Quaternion.LookRotation(CameraToFace.transform.forward, Vector3.up);
			}
		}
	}

	private void LateUpdate()
	{
		if (!IGAJMMDJDLK.MAKMDPJLIOB() && !PFPLDNCNEGB)
		{
			IFEOEGOLKAI();
		}
	}

	private void FLIDOFCBNOA()
	{
		CubismRenderer[] array = KOGDDPLFAPL;
		if (array == null || array.Length == 0)
		{
			CubismModel cubismModel = this.EJMBEPBDDBH();
			if (cubismModel == null || cubismModel.MAKGJEKONKP == null)
			{
				Debug.LogError("CubismModel组件 Moc 引用为空！立绘对象：" + gameObject.name + "，可先尝试[方法]：选中相关 prefab，右键菜单 reimport，看引用是否挂载上了。\n如果还是引用为空，则请检查该立绘的 moc 资源是否存在。", gameObject);
				return;
			}
			Component[] oCFPBMHKNFO = cubismModel.IEDCKKJPOEK;
			array = (KOGDDPLFAPL = oCFPBMHKNFO.LHBMBMGGOCP<CubismRenderer>());
		}
		for (int i = 0; i < array.Length; i++)
		{
			array[i].AODPJCLNLKF();
		}
		_sortingLayerId = array[0].BGPKOKAPLMK.sortingLayerID;
	}

	private void Start()
	{
		PFPLDNCNEGB = GetComponent<CubismUpdateController>() != null;
	}

	private void NLKBAKOHHAL(CubismModel KLEKEKBHFIK, LGCOOONLEED[] DMLAAAJAFLL)
	{
		CubismDrawable[] array = KLEKEKBHFIK.IEDCKKJPOEK;
		CubismRenderer[] array2 = KOGDDPLFAPL;
		for (int i = 0; i < DMLAAAJAFLL.Length; i++)
		{
			bool flag = false;
			if (i >= array2.Length)
			{
				break;
			}
			array2[i].LHBEKPPOLJE();
			array2[i].MOPOMKCGNIK();
			if (DMLAAAJAFLL[i].OCLAMNGGFDO)
			{
				if (DMLAAAJAFLL[i].FGAPPFFKMOK)
				{
					array2[i].NMNDLCJFFLA(DMLAAAJAFLL[i].NFPCBJLKFBL);
					flag = true;
				}
				if (DMLAAAJAFLL[i].IAKGHFHDKIM)
				{
					array2[i].GAHMFBMCJMH(DMLAAAJAFLL[i].DGCDJNJGJAC);
					flag = true;
				}
				if (DMLAAAJAFLL[i].DOPGNGCNDJH)
				{
					array2[i].FCIBMHMDMIH(DMLAAAJAFLL[i].KMMKDFGCGLI);
					flag = true;
				}
				if (DMLAAAJAFLL[i].HLMBAFOGBEE)
				{
					array2[i].MKOKDOMLOCB(DMLAAAJAFLL[i].NILBILDENEF);
					flag = true;
				}
				if (flag)
				{
					array2[i].BMFAKABJJKF();
				}
			}
		}
		GHCMHHFGMJO gHCMHHFGMJO = OHBGDJNEENF;
		if (gHCMHHFGMJO == null)
		{
			return;
		}
		for (int j = 0; j < DMLAAAJAFLL.Length; j++)
		{
			if (DMLAAAJAFLL[j].IANKLLLJLEJ)
			{
				gHCMHHFGMJO.ALLOHKHKANB(this, array[j], DMLAAAJAFLL[j].GLGAPBLMBGG);
			}
		}
	}

	private void OnDisable()
	{
		if (!IGAJMMDJDLK.MAKMDPJLIOB() && !(AEMIODFJKKJ == null))
		{
			AEMIODFJKKJ.NLKBAKOHHAL -= NLKBAKOHHAL;
		}
	}

	public void BPHKHLIPFPP()
	{
	}

	private void HCOGBNKDBMC()
	{
		if (Mathf.Abs(Opacity - LBDANIHPLNF) < Mathf.Epsilon)
		{
			return;
		}
		Opacity = Mathf.Clamp(Opacity, 0f, 1f);
		LBDANIHPLNF = Opacity;
		if (GIBMJDOPFND == null || Opacity > 1f - Mathf.Epsilon)
		{
			CubismRenderer[] array = KOGDDPLFAPL;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].LNNEPMEBDJG(Opacity);
			}
		}
		if (GIBMJDOPFND != null)
		{
			GIBMJDOPFND.JMHOJNJPBFC(this, Opacity);
		}
	}

	private void OnEnable()
	{
		if (!IGAJMMDJDLK.MAKMDPJLIOB() && !(AEMIODFJKKJ == null))
		{
			FLIDOFCBNOA();
			AEMIODFJKKJ.NLKBAKOHHAL += NLKBAKOHHAL;
		}
	}
}
