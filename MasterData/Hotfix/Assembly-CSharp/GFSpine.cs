using System;
using System.Runtime.CompilerServices;
using DG.Tweening;
using Spine;
using Spine.Unity;
using UnityEngine;
using UnityEngine.Rendering;

public class GFSpine : IGFSpine
{
	[CompilerGenerated]
	private sealed class AMMHENLHPIK
	{
		public Action<GFSpine> onComplete;

		public GFSpine _003C_003E4__this;

		internal void FOGCHLKBEIP()
		{
			onComplete.OIGDDKFNLFK(_003C_003E4__this);
		}

		public AMMHENLHPIK()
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

	public SkeletonAnimation spine;

	private MeshRenderer NKFMAPHMCGE;

	private MaterialPropertyBlock MOAJKDIGAKD;

	private BoxCollider JNHFBMJEEAF;

	private SpineEffectController OOBMHCFMFIF;

	public object userData;

	public SortingGroup mOutlineSortingGroup;

	private static int DNNLCHEACDB = Shader.PropertyToID("_MainColor");

	private JFCBHDFDPPC MLPFJGLOKFE;

	public int CJGPGBEDFBF
	{
		get
		{
			return NKFMAPHMCGE.sortingOrder;
		}
		set
		{
			NKFMAPHMCGE.sortingOrder = value;
			if (mOutlineSortingGroup != null)
			{
				mOutlineSortingGroup.sortingOrder = value - 1;
			}
		}
	}

	public int NIKLIKPEOJH
	{
		get
		{
			return NKFMAPHMCGE.sortingLayerID;
		}
		set
		{
			NKFMAPHMCGE.sortingLayerID = value;
		}
	}

	public bool GAGBGJDJPFM
	{
		get
		{
			return NKFMAPHMCGE.shadowCastingMode == ShadowCastingMode.On;
		}
		set
		{
			NKFMAPHMCGE.shadowCastingMode = (value ? ShadowCastingMode.On : ShadowCastingMode.Off);
		}
	}

	public Vector3 MICLJJNHJEA => JNHFBMJEEAF.size;

	public Bounds OIIJCLGOLKF => JNHFBMJEEAF.bounds;

	public Vector3 LLNFIDOBHCG => JNHFBMJEEAF.center;

	public SpineEffectController AEGBKIDCNEK
	{
		get
		{
			if (OOBMHCFMFIF == null)
			{
				OOBMHCFMFIF = gameObject.AddComponent<SpineEffectController>();
			}
			return OOBMHCFMFIF;
		}
	}

	public override Skeleton KNGLGBNKODF => spine.Skeleton;

	private void IAKHIFGELJH(float IFLGNMKNIPP, float GBIFILEKGOC, float MKLGCENPBKL, Action<GFSpine> NBMEINEPCOJ = null)
	{
		AMMHENLHPIK CS_0024_003C_003E8__locals5 = new AMMHENLHPIK();
		CS_0024_003C_003E8__locals5.onComplete = NBMEINEPCOJ;
		CS_0024_003C_003E8__locals5._003C_003E4__this = this;
		DGGKOILCEBJ(IFLGNMKNIPP);
		Tweener tweener = DOTween.To(DGGKOILCEBJ, IFLGNMKNIPP, GBIFILEKGOC, MKLGCENPBKL);
		tweener.SetTarget(gameObject);
		if (CS_0024_003C_003E8__locals5.onComplete != null)
		{
			tweener.onComplete = () =>
			{
				CS_0024_003C_003E8__locals5.onComplete.OIGDDKFNLFK(CS_0024_003C_003E8__locals5._003C_003E4__this);
			};
		}
	}

	public void DGGKOILCEBJ(float NCAKKBGLALN)
	{
		if (!(NKFMAPHMCGE == null))
		{
			Color color = NKFMAPHMCGE.material.GetColor(DNNLCHEACDB);
			color.a = NCAKKBGLALN;
			NKFMAPHMCGE.material.SetColor(DNNLCHEACDB, color);
		}
	}

	private void OnDestroy()
	{
		DOTween.Kill(gameObject);
		MLPFJGLOKFE = null;
		if (PGDLEPENCMN != null)
		{
			PGDLEPENCMN.Event -= AONJLLKEJJH;
		}
	}

	protected override void BOCLKFPEKMF(float GMLNMKJCLGK)
	{
		spine.timeScale = GMLNMKJCLGK;
	}

	private void Start()
	{
		if (PGDLEPENCMN != null)
		{
			PGDLEPENCMN.Event += AONJLLKEJJH;
		}
	}

	public override void HAAIFIPANFC()
	{
		if (!(OOBMHCFMFIF == null))
		{
			OOBMHCFMFIF.FEGDAPOLGMC();
		}
	}

	protected override void Awake()
	{
		base.Awake();
		NKFMAPHMCGE = GetComponent<MeshRenderer>();
		JNHFBMJEEAF = GetComponent<BoxCollider>();
	}

	public void MFIFILPBCGD(string KABMNOLANPI)
	{
		if (LKPKEOCIFAI.GIFGPDLBDGP == null)
		{
			return;
		}
		LKPKEOCIFAI.GIFGPDLBDGP.ForcePreLoadAll();
		foreach (JFCBHDFDPPC item in LKPKEOCIFAI.GIFGPDLBDGP.GetList())
		{
			if (item.ENLMGGLOEFO == KABMNOLANPI)
			{
				MLPFJGLOKFE = item;
				break;
			}
		}
	}

	public void EKPALGJNNIE(float MKLGCENPBKL, Action<GFSpine> NBMEINEPCOJ = null)
	{
		IAKHIFGELJH(0f, 1f, MKLGCENPBKL, NBMEINEPCOJ);
	}

	protected override float KPHLGPELAPL()
	{
		return spine.timeScale;
	}

	public void JPFIFHHICAB(float NCAKKBGLALN)
	{
		if (!(NKFMAPHMCGE == null))
		{
			for (int i = 0; i < NKFMAPHMCGE.materials.Length; i++)
			{
				Color color = NKFMAPHMCGE.materials[i].GetColor(DNNLCHEACDB);
				color.a = NCAKKBGLALN;
				NKFMAPHMCGE.materials[i].SetColor(DNNLCHEACDB, color);
			}
		}
	}

	public void JFDGPGHLCKL(float MKLGCENPBKL, Action<GFSpine> NBMEINEPCOJ = null)
	{
		IAKHIFGELJH(1f, 0f, MKLGCENPBKL, NBMEINEPCOJ);
	}

	public void IDKJKCOJCHG(Texture AJFJAIAOOCK)
	{
		if (!(NKFMAPHMCGE == null))
		{
			MaterialPropertyBlock materialPropertyBlock = new MaterialPropertyBlock();
			materialPropertyBlock.SetTexture("_MaskTex", AJFJAIAOOCK);
			NKFMAPHMCGE.SetPropertyBlock(materialPropertyBlock);
		}
	}

	public void EBOMBLPIGNE(SpineEffectController.NIAPFFGHNHP PAPJDGEPNMB)
	{
		if (OOBMHCFMFIF == null)
		{
			OOBMHCFMFIF = gameObject.AddComponent<SpineEffectController>();
		}
		OOBMHCFMFIF.LNJKFAHNNBH(PAPJDGEPNMB);
	}

	public void AONJLLKEJJH(TrackEntry DNJCBANEIAH, Spine.Event ILCDDLDDHCM)
	{
		if (MLPFJGLOKFE != null)
		{
			string key = ILCDDLDDHCM.Data.Name;
			if (MLPFJGLOKFE.HDHHLCDLDGK.TryGetValue(key, out var value))
			{
				CGBMGEDJEOK.GIHGGCIHBLK((int)value, gameObject);
			}
		}
	}

	protected override Spine.AnimationState PKBODBFGJLD()
	{
		return spine.state;
	}

	public override void PNNBBKOJALF(Color DEMILDDLMBN)
	{
		if (OOBMHCFMFIF == null)
		{
			OOBMHCFMFIF = gameObject.GGIKAPJFCNL<SpineEffectController>();
		}
		OOBMHCFMFIF.HMEAOPGLGBD(DEMILDDLMBN);
	}

	public GFSpine()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((double[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (double)/*Error near IL_0003: Stack underflow*/;
		/*Error near IL_0003: Unknown opcode: 0xBD*/;
	}
}
