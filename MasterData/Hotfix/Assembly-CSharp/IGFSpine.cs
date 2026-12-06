using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Spine;
using Spine.Unity;
using UnityEngine;

public abstract class IGFSpine : MonoBehaviour
{
	public enum PPLAIOHHFIO
	{
		Left,
		Right
	}

	[CompilerGenerated]
	private sealed class PAGOFAOEGNO
	{
		public IGFSpine _003C_003E4__this;

		public int trackIndex;

		public string animationName;

		public PAGOFAOEGNO()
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

		internal void EBPPODBMPEP(TrackEntry trackEntry)
		{
			_003C_003E4__this.LDCBIHFPLKK(trackIndex, animationName, LDIKKALICGJ: false);
		}
	}

	private float BDJGIAOEMHN = 1f;

	private Spine.AnimationState HIHMALADIIL;

	private Action<string> MIGBCPBMNAK;

	private bool BCGKPEGOOBE;

	private Dictionary<string, SkeletonUtilityBone> GOONLIPKLLA;

	private static List<SkeletonUtilityBone> NDOEHDCNLNK = new List<SkeletonUtilityBone>();

	private bool MCEBFBCGCDK = true;

	private Skin EHAHDCBDFNJ;

	private Skin LNAJICGDHLB;

	protected GFSpineParticle APFJKKAKICA;

	public Spine.AnimationState PGDLEPENCMN
	{
		get
		{
			if (HIHMALADIIL == null)
			{
				HIHMALADIIL = PKBODBFGJLD();
			}
			return HIHMALADIIL;
		}
	}

	public float GMLNMKJCLGK
	{
		get
		{
			return KPHLGPELAPL();
		}
		set
		{
			BOCLKFPEKMF(value);
		}
	}

	public bool HACOGMHEFEM
	{
		get
		{
			if (KNGLGBNKODF != null)
			{
				return KNGLGBNKODF.ScaleX == -1f;
			}
			return false;
		}
		set
		{
			if (KNGLGBNKODF != null)
			{
				KNGLGBNKODF.ScaleX = ((!value) ? 1 : (-1));
			}
		}
	}

	public bool BHOFPALOONK
	{
		get
		{
			if (KNGLGBNKODF != null)
			{
				return KNGLGBNKODF.ScaleY == -1f;
			}
			return false;
		}
		set
		{
			if (KNGLGBNKODF != null)
			{
				KNGLGBNKODF.ScaleY = ((!value) ? 1 : (-1));
			}
		}
	}

	public Vector2 NLEPJEHDPIN
	{
		get
		{
			return new Vector2(KNGLGBNKODF.ScaleX, KNGLGBNKODF.ScaleY);
		}
		set
		{
			KNGLGBNKODF.ScaleX = value.x;
			KNGLGBNKODF.ScaleX = value.y;
		}
	}

	public abstract Skeleton KNGLGBNKODF { get; }

	public void DFGBMGNIAOB(bool NMBFAHLNFFF)
	{
		if (KNGLGBNKODF != null)
		{
			MCEBFBCGCDK = NMBFAHLNFFF;
			ILIAFGBJKCO();
		}
	}

	public abstract void PNNBBKOJALF(Color DEMILDDLMBN);

	public Spine.Animation LDLIOMMPMLA(string LFGOCJJOAIB)
	{
		if (KNGLGBNKODF == null)
		{
			return null;
		}
		if (string.IsNullOrEmpty(LFGOCJJOAIB))
		{
			return null;
		}
		Spine.Animation animation = KNGLGBNKODF.Data.FindAnimation(LFGOCJJOAIB);
		if (animation != null)
		{
			return animation;
		}
		Debug.LogError("Animation not found: " + LFGOCJJOAIB);
		return null;
	}

	public void FANBMNGPLKC()
	{
		BDJGIAOEMHN = GMLNMKJCLGK;
		BOCLKFPEKMF(0f);
	}

	private void ILIAFGBJKCO()
	{
		if (KNGLGBNKODF != null)
		{
			if (LNAJICGDHLB == null)
			{
				LNAJICGDHLB = new Skin("custom-skin");
			}
			LNAJICGDHLB.Clear();
			Skin skin = KNGLGBNKODF.Data.FindSkin(MCEBFBCGCDK ? "Open_Shadow" : "Close_Shadow");
			if (skin != null)
			{
				LNAJICGDHLB.AddSkin(skin);
			}
			if (EHAHDCBDFNJ != null)
			{
				LNAJICGDHLB.AddSkin(EHAHDCBDFNJ);
			}
			else if (KNGLGBNKODF.Data.Skins != null && KNGLGBNKODF.Data.Skins.Count > 0)
			{
				LNAJICGDHLB.AddSkin(KNGLGBNKODF.Data.Skins.Items[0]);
			}
			KNGLGBNKODF.SetSkin(LNAJICGDHLB);
			KNGLGBNKODF.SetSlotsToSetupPose();
		}
	}

	public void GCOMOJDHOPL(PPLAIOHHFIO PLCFFDLGPCK)
	{
		transform.localScale = new Vector3((PLCFFDLGPCK == PPLAIOHHFIO.Right) ? 1 : (-1), 1f, 1f);
	}

	public SkeletonUtilityBone AIJDBFHKCBJ(string KKNFIACAEKE)
	{
		if (GOONLIPKLLA == null)
		{
			NDOEHDCNLNK.Clear();
			GetComponentsInChildren(includeInactive: true, NDOEHDCNLNK);
			GOONLIPKLLA = new Dictionary<string, SkeletonUtilityBone>(NDOEHDCNLNK.Count);
			foreach (SkeletonUtilityBone item in NDOEHDCNLNK)
			{
				GOONLIPKLLA.set_Item(item.name, item);
			}
		}
		if (!GOONLIPKLLA.TryGetValue(KKNFIACAEKE, out var value))
		{
			return null;
		}
		return value;
	}

	public abstract void HAAIFIPANFC();

	public void HGALPMHFOJL(Action<string> EHOPGDOEALH)
	{
		MIGBCPBMNAK = EHOPGDOEALH;
		if (!BCGKPEGOOBE && PGDLEPENCMN != null)
		{
			PGDLEPENCMN.End += JIFALNCMGLH;
			BCGKPEGOOBE = true;
		}
	}

	protected abstract Spine.AnimationState PKBODBFGJLD();

	private void JIFALNCMGLH(TrackEntry AKOPIEPIMGE)
	{
		if (MIGBCPBMNAK != null && AKOPIEPIMGE != null && AKOPIEPIMGE.Animation != null)
		{
			MIGBCPBMNAK(AKOPIEPIMGE.Animation.Name);
		}
	}

	public TrackEntry PADJHECFOCO(string LFGOCJJOAIB, bool EIJJJNEBLLN)
	{
		return PADJHECFOCO(0, LFGOCJJOAIB, EIJJJNEBLLN);
	}

	public TrackEntry PADJHECFOCO(int MAPPOCOBJGK, string LFGOCJJOAIB, bool EIJJJNEBLLN)
	{
		if (PGDLEPENCMN == null)
		{
			return null;
		}
		TrackEntry result = PGDLEPENCMN.SetAnimation(MAPPOCOBJGK, LFGOCJJOAIB, EIJJJNEBLLN);
		if (null != APFJKKAKICA)
		{
			APFJKKAKICA.CBHKEHBLAAN(LFGOCJJOAIB);
		}
		return result;
	}

	public void EKELMLFAEFL()
	{
		BOCLKFPEKMF(BDJGIAOEMHN);
	}

	public void PBEDHJLFBHF(string OAJMKJOAHPO)
	{
		EHAHDCBDFNJ = null;
		if (KNGLGBNKODF != null && !string.IsNullOrEmpty(OAJMKJOAHPO))
		{
			EHAHDCBDFNJ = KNGLGBNKODF.Data.FindSkin(OAJMKJOAHPO);
			ILIAFGBJKCO();
		}
	}

	protected virtual void Awake()
	{
		APFJKKAKICA = gameObject.GetComponent<GFSpineParticle>();
	}

	protected abstract float KPHLGPELAPL();

	public TrackEntry DJIKJFKEIFF(int MAPPOCOBJGK, float BLCEBEKMNPF)
	{
		if (PGDLEPENCMN == null)
		{
			return null;
		}
		return PGDLEPENCMN.SetEmptyAnimation(MAPPOCOBJGK, BLCEBEKMNPF);
	}

	protected abstract void BOCLKFPEKMF(float GMLNMKJCLGK);

	public void LDCBIHFPLKK(int MAPPOCOBJGK, string LFGOCJJOAIB, bool LDIKKALICGJ = true)
	{
		PAGOFAOEGNO CS_0024_003C_003E8__locals8 = new PAGOFAOEGNO();
		CS_0024_003C_003E8__locals8._003C_003E4__this = this;
		CS_0024_003C_003E8__locals8.trackIndex = MAPPOCOBJGK;
		CS_0024_003C_003E8__locals8.animationName = LFGOCJJOAIB;
		TrackEntry trackEntry = PGDLEPENCMN.SetAnimation(CS_0024_003C_003E8__locals8.trackIndex, CS_0024_003C_003E8__locals8.animationName, loop: false);
		float animationEnd = trackEntry.AnimationEnd;
		float num = 6.66667f;
		float num2 = animationEnd - num;
		if (num2 < 0f)
		{
			num2 = animationEnd - 1.66667f;
		}
		if (!LDIKKALICGJ)
		{
			trackEntry.TrackTime = num2;
		}
		trackEntry.Complete += (TrackEntry trackEntry2) =>
		{
			CS_0024_003C_003E8__locals8._003C_003E4__this.LDCBIHFPLKK(CS_0024_003C_003E8__locals8.trackIndex, CS_0024_003C_003E8__locals8.animationName, LDIKKALICGJ: false);
		};
	}
}
