using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace AVG3DSystem;

public class AVG3DSelectionManager : MonoBehaviour
{
	public enum LHPPDBPLIOO
	{
		Interactive,
		SideOption,
		KeyChoice,
		CafeTalk
	}

	public enum KPGEJGIDBGC
	{
		None,
		Click,
		LongPress,
		ContinuousClick,
		Slide
	}

	private AVG3DEngine KABEFJGNOMD;

	private List<GDLAKOLCFKA> KIBAJBJAOOC = new List<GDLAKOLCFKA>();

	private List<int> CNPFIIPMFFN = new List<int>();

	[CompilerGenerated]
	private bool DFPLDGHMBHB__BackingField;

	[SerializeField]
	private SelectionEvent onClear = new SelectionEvent();

	[SerializeField]
	private SelectionEvent onAVG3DStartClear = new SelectionEvent();

	[SerializeField]
	private SelectionEvent onBeginShow = new SelectionEvent();

	[SerializeField]
	private SelectionEvent onBeginWaitInput = new SelectionEvent();

	[SerializeField]
	private SelectionEvent onUpdateWaitInput = new SelectionEvent();

	[SerializeField]
	private SelectionEvent onSelected = new SelectionEvent();

	public GDLAKOLCFKA Selected;

	[CompilerGenerated]
	private bool CKHIKKMDBIM__BackingField;

	private LHPPDBPLIOO FOJGOCODJHD = LHPPDBPLIOO.KeyChoice;

	public AVG3DEngine AFCNKFAELJK => JGEJNDODHIP.MCJFCCOOKJM(this, ref KABEFJGNOMD);

	public List<GDLAKOLCFKA> JKNJHLCKBDN => KIBAJBJAOOC;

	public List<int> ODNNGFIBLJO => CNPFIIPMFFN;

	public bool LNHBGBEAHIP => Selected != null;

	public bool CLBCBMHCDLA
	{
		[CompilerGenerated]
		get
		{
			return DFPLDGHMBHB__BackingField;
		}
		[CompilerGenerated]
		set
		{
			DFPLDGHMBHB__BackingField = value;
		}
	}

	public SelectionEvent BOOANDLFHCI => onClear;

	public SelectionEvent APFGDHFLNFE => onAVG3DStartClear;

	public SelectionEvent NGJKKOCHMFP => onBeginShow;

	public SelectionEvent CKFIHEGDMDL => onBeginWaitInput;

	public SelectionEvent FLDDPOKAIJO => onUpdateWaitInput;

	public SelectionEvent LDIGECBNBIM => onSelected;

	public bool LKICGFNEPOE
	{
		[CompilerGenerated]
		get
		{
			return CKHIKKMDBIM__BackingField;
		}
		[CompilerGenerated]
		set
		{
			CKHIKKMDBIM__BackingField = value;
		}
	}

	public int IMFMKLGPHBM => JKNJHLCKBDN.Count;

	public void LCEACKJKFJM()
	{
		KIBAJBJAOOC.Clear();
	}

	private void Update()
	{
		if (LKICGFNEPOE)
		{
			FLDDPOKAIJO.Invoke(this, FOJGOCODJHD);
		}
	}

	public void PEHPPFLMAMF()
	{
		APFGDHFLNFE.Invoke(this, FOJGOCODJHD);
	}

	public virtual void MLOGMAKDOEA(int JFDBEBMJNEE)
	{
		MLOGMAKDOEA(KIBAJBJAOOC.get_Item(JFDBEBMJNEE));
	}

	public void MGCNGFLJMGD(int NKBLLIDEIHL)
	{
		CNPFIIPMFFN.Add(NKBLLIDEIHL);
	}

	public void BDBOFIBPHPH(List<GDLAKOLCFKA.CAFDPJGAALG> HEGOONEIOBP, LHPPDBPLIOO LHMPEPNHLIH)
	{
		if (AFCNKFAELJK.IBLHFEPPAHI.MetaData != null && AFCNKFAELJK.IBLHFEPPAHI.MetaData.AGPEGCKLHFK != 0 && KIBAJBJAOOC.Count >= AFCNKFAELJK.IBLHFEPPAHI.MetaData.AGPEGCKLHFK)
		{
			return;
		}
		foreach (GDLAKOLCFKA.CAFDPJGAALG item in HEGOONEIOBP)
		{
			switch (LHMPEPNHLIH)
			{
			case LHPPDBPLIOO.Interactive:
				KIBAJBJAOOC.Add(new LLAJBEBEJAP(item as LLAJBEBEJAP.GFBJPLFIAEI));
				break;
			case LHPPDBPLIOO.KeyChoice:
				KIBAJBJAOOC.Add(new JCDIBFCJHKA(item as JCDIBFCJHKA.PAPAEAHBNMD));
				break;
			case LHPPDBPLIOO.SideOption:
				KIBAJBJAOOC.Add(new CAANIMCHMAK(item as CAANIMCHMAK.POGHCOJHGON));
				break;
			case LHPPDBPLIOO.CafeTalk:
				KIBAJBJAOOC.Add(new GLFIPHIGALL(item as GLFIPHIGALL.KHMFLDPIFCN));
				break;
			}
		}
	}

	public virtual void MLOGMAKDOEA(GDLAKOLCFKA AEGBDPPNNHC)
	{
		Selected = AEGBDPPNNHC;
		int num = AEGBDPPNNHC.JEGNINLBILA;
		LDIGECBNBIM.Invoke(this, FOJGOCODJHD);
		if (AEGBDPPNNHC.BBMHGKBPPKG && AEGBDPPNNHC.FFLNAHPLBCJ)
		{
			CNPFIIPMFFN.Add(num);
			KABEFJGNOMD.IBLHFEPPAHI.MetaData.OLBGFPPNGOG.Add(num);
		}
		if (AEGBDPPNNHC.FFLNAHPLBCJ)
		{
			AFCNKFAELJK.BAECKMHJHKB.KMBPEBMHKDL.DJOKLNEAKIH(num, HKAJEOIJAAI: false);
			PMGMOKILEPI();
		}
		else
		{
			AFCNKFAELJK.BAECKMHJHKB.KMBPEBMHKDL.DJOKLNEAKIH(num, HKAJEOIJAAI: true);
		}
	}

	public void FJCKNDEFDKB(LHPPDBPLIOO LHMPEPNHLIH)
	{
		Selected = null;
		CLBCBMHCDLA = true;
		FOJGOCODJHD = LHMPEPNHLIH;
		NGJKKOCHMFP.Invoke(this, FOJGOCODJHD);
	}

	public void NIJCKENBIHJ()
	{
		JFKGEEFBJHI();
		CNPFIIPMFFN.Clear();
		BOOANDLFHCI.Invoke(this, FOJGOCODJHD);
	}

	internal bool OADHMKJJIFN()
	{
		if (KIBAJBJAOOC.Count > 0)
		{
			LKICGFNEPOE = true;
			CKFIHEGDMDL.Invoke(this, FOJGOCODJHD);
			return true;
		}
		return false;
	}

	public void PMGMOKILEPI()
	{
		JFKGEEFBJHI();
		BOOANDLFHCI.Invoke(this, FOJGOCODJHD);
	}

	private void JFKGEEFBJHI()
	{
		Selected = null;
		KIBAJBJAOOC.Clear();
		CLBCBMHCDLA = false;
		LKICGFNEPOE = false;
		FOJGOCODJHD = LHPPDBPLIOO.KeyChoice;
	}

	public void CKBOKHNDKOO(GDLAKOLCFKA.CAFDPJGAALG IAJIOBNKFPO, LHPPDBPLIOO LHMPEPNHLIH)
	{
		if (AFCNKFAELJK.IBLHFEPPAHI.MetaData == null || AFCNKFAELJK.IBLHFEPPAHI.MetaData.AGPEGCKLHFK == 0 || KIBAJBJAOOC.Count < AFCNKFAELJK.IBLHFEPPAHI.MetaData.AGPEGCKLHFK)
		{
			switch (LHMPEPNHLIH)
			{
			case LHPPDBPLIOO.Interactive:
				KIBAJBJAOOC.Add(new LLAJBEBEJAP(IAJIOBNKFPO as LLAJBEBEJAP.GFBJPLFIAEI));
				break;
			case LHPPDBPLIOO.KeyChoice:
				KIBAJBJAOOC.Add(new JCDIBFCJHKA(IAJIOBNKFPO as JCDIBFCJHKA.PAPAEAHBNMD));
				break;
			case LHPPDBPLIOO.SideOption:
				KIBAJBJAOOC.Add(new CAANIMCHMAK(IAJIOBNKFPO as CAANIMCHMAK.POGHCOJHGON));
				break;
			case LHPPDBPLIOO.CafeTalk:
				KIBAJBJAOOC.Add(new GLFIPHIGALL(IAJIOBNKFPO as GLFIPHIGALL.KHMFLDPIFCN));
				break;
			}
		}
	}
}
