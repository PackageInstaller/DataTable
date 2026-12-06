using System;
using System.Collections.Generic;
using Spine;
using Spine.Unity;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class GFSpineUI : IGFSpine, IBeginDragHandler, IEventSystemHandler, IDragHandler, IEndDragHandler
{
	public SkeletonGraphic spine;

	public Material materialWithoutOutLine;

	public Material materialWithOutLine;

	public Action<PointerEventData> onBeginDrag;

	public Action<PointerEventData> onDrag;

	public Action<PointerEventData> onEndDrag;

	private static List<RawImage> OOPJNMNHPBH = new List<RawImage>();

	private int DEKHKEGDMLP;

	private JFCBHDFDPPC MLPFJGLOKFE;

	public bool DJIOLGHPPHJ
	{
		get
		{
			return spine.raycastTarget;
		}
		set
		{
			spine.raycastTarget = value;
		}
	}

	public override Skeleton KNGLGBNKODF => spine.Skeleton;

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

	public float KLMEHADCIFF()
	{
		return spine.color.a;
	}

	public void OnEndDrag(PointerEventData IKDKPBFGCLO)
	{
		onEndDrag?.Invoke(IKDKPBFGCLO);
	}

	public void OnBeginDrag(PointerEventData IKDKPBFGCLO)
	{
		onBeginDrag?.Invoke(IKDKPBFGCLO);
	}

	public GFSpineUI()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((double[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (double)/*Error near IL_0003: Stack underflow*/;
		/*Error near IL_0003: Unknown opcode: 0xBD*/;
	}

	public void EJAFPONFMIG(Material OBJNEANBNOE)
	{
		materialWithOutLine = OBJNEANBNOE;
	}

	public void DGGKOILCEBJ(float NCAKKBGLALN)
	{
		Color color = spine.color;
		color.a = NCAKKBGLALN;
		spine.color = color;
	}

	protected override float KPHLGPELAPL()
	{
		return spine.timeScale;
	}

	private void LateUpdate()
	{
		if (transform == null || transform.childCount == DEKHKEGDMLP)
		{
			return;
		}
		DEKHKEGDMLP = transform.childCount;
		Color white = Color.white;
		white.a = 0f;
		OOPJNMNHPBH.Clear();
		gameObject.GetComponentsInChildren(OOPJNMNHPBH);
		foreach (RawImage item in OOPJNMNHPBH)
		{
			item.color = white;
		}
	}

	private void OnDestroy()
	{
		MLPFJGLOKFE = null;
		if (PGDLEPENCMN != null)
		{
			PGDLEPENCMN.Event -= AONJLLKEJJH;
		}
	}

	public void LOGBDIAKJOA()
	{
		spine.MatchRectTransformWithBounds();
	}

	private void Start()
	{
		if (PGDLEPENCMN != null)
		{
			PGDLEPENCMN.Event += AONJLLKEJJH;
		}
	}

	public override void PNNBBKOJALF(Color DEMILDDLMBN)
	{
		spine.material = materialWithOutLine;
	}

	public void OnDrag(PointerEventData IKDKPBFGCLO)
	{
		onDrag?.Invoke(IKDKPBFGCLO);
	}

	public override void HAAIFIPANFC()
	{
		spine.material = materialWithoutOutLine;
	}

	protected override Spine.AnimationState PKBODBFGJLD()
	{
		return spine.AnimationState;
	}

	protected override void BOCLKFPEKMF(float GMLNMKJCLGK)
	{
		spine.timeScale = GMLNMKJCLGK;
	}
}
