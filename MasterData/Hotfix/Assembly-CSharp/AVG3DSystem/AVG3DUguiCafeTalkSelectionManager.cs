using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;

namespace AVG3DSystem;

public class AVG3DUguiCafeTalkSelectionManager : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class ANEEDGLGLAM
	{
		public ScrollListChild btnChild;

		public GDLAKOLCFKA data;

		public BIGONOHMBCD selection;

		public GLFIPHIGALL selectionData;

		public AVG3DUguiCafeTalkSelectionManager _003C_003E4__this;

		public ANEEDGLGLAM()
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

		internal void KFAKLPFLGKM(object o)
		{
			btnChild.transform.KJKHOEOBEPE(JLDANEKNAAH: true);
			if (_003C_003E4__this.AFCNKFAELJK.DKNAPGFFHBI.ODNNGFIBLJO.Contains(data.JEGNINLBILA) || _003C_003E4__this.AFCNKFAELJK.IBLHFEPPAHI.MetaData.BJHNEMNIFEK.Contains((uint)(data.JEGNINLBILA + 1)))
			{
				selection.OCJHPGDFPFE();
			}
			selection.LPGHBBNLIFA(selectionData, _003C_003E4__this.EEADMCGNGEA);
			_003C_003E4__this.OLDCFFCHHMK.Add(selection);
		}
	}

	[CompilerGenerated]
	private sealed class LMJOAGJJBHK
	{
		public BIGONOHMBCD selection;

		internal void IHKJABDHELI(object o)
		{
			selection.FMLOJIJGJJI();
		}

		public LMJOAGJJBHK()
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

	private const AVG3DSelectionManager.LHPPDBPLIOO GHNNIOJALGH = AVG3DSelectionManager.LHPPDBPLIOO.CafeTalk;

	[SerializeField]
	protected AVG3DEngine engine;

	[SerializeField]
	protected GameObject inputManager;

	[SerializeField]
	private Transform rootTrans;

	public List<ScrollListChild> TalkBtnList = new List<ScrollListChild>();

	private List<BIGONOHMBCD> FJCKKPPFOEF = new List<BIGONOHMBCD>();

	private AJKNCHEJGEA CKKJLOJBDEM;

	private float JPPGPKNMLCP = 0.2f;

	public AVG3DEngine AFCNKFAELJK
	{
		get
		{
			if (!(this != null))
			{
				return null;
			}
			return JGEJNDODHIP.MCJFCCOOKJM(this, ref engine);
		}
	}

	public GameObject BDIHCPNKFOO
	{
		get
		{
			if (!(this != null))
			{
				return null;
			}
			return JGEJNDODHIP.MCJFCCOOKJM(this, ref inputManager);
		}
	}

	protected Transform PPAMMFCNFMN => rootTrans;

	protected AVG3DSelectionManager DKNAPGFFHBI => engine.DKNAPGFFHBI;

	public List<BIGONOHMBCD> OLDCFFCHHMK => FJCKKPPFOEF;

	protected virtual void OKPBBFCEMIP()
	{
		foreach (BIGONOHMBCD item in OLDCFFCHHMK)
		{
			item.MHEEICBDOEE();
		}
		OLDCFFCHHMK.Clear();
		foreach (ScrollListChild talkBtn in TalkBtnList)
		{
			talkBtn.transform.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		for (int i = 0; i < DKNAPGFFHBI.JKNJHLCKBDN.Count; i++)
		{
			ANEEDGLGLAM CS_0024_003C_003E8__locals23 = new ANEEDGLGLAM();
			CS_0024_003C_003E8__locals23._003C_003E4__this = this;
			CS_0024_003C_003E8__locals23.data = DKNAPGFFHBI.JKNJHLCKBDN.get_Item(i);
			if (CS_0024_003C_003E8__locals23.data.JEGNINLBILA >= TalkBtnList.Count)
			{
				break;
			}
			CS_0024_003C_003E8__locals23.btnChild = TalkBtnList.get_Item(CS_0024_003C_003E8__locals23.data.JEGNINLBILA);
			Transform transform = null;
			transform = ((CS_0024_003C_003E8__locals23.btnChild.transform.childCount <= 0) ? CS_0024_003C_003E8__locals23.btnChild.GHHMGPGKEBD() : CS_0024_003C_003E8__locals23.btnChild.transform.GetChild(0));
			CS_0024_003C_003E8__locals23.selection = new BIGONOHMBCD(transform);
			CS_0024_003C_003E8__locals23.selectionData = CS_0024_003C_003E8__locals23.data as GLFIPHIGALL;
			if (CS_0024_003C_003E8__locals23.selection == null)
			{
				continue;
			}
			Singleton<GIFAMAJJIJH>.Instance.EAAAMKGNDAB(3, (object o) =>
			{
				CS_0024_003C_003E8__locals23.btnChild.transform.KJKHOEOBEPE(JLDANEKNAAH: true);
				if (CS_0024_003C_003E8__locals23._003C_003E4__this.AFCNKFAELJK.DKNAPGFFHBI.ODNNGFIBLJO.Contains(CS_0024_003C_003E8__locals23.data.JEGNINLBILA) || CS_0024_003C_003E8__locals23._003C_003E4__this.AFCNKFAELJK.IBLHFEPPAHI.MetaData.BJHNEMNIFEK.Contains((uint)(CS_0024_003C_003E8__locals23.data.JEGNINLBILA + 1)))
				{
					CS_0024_003C_003E8__locals23.selection.OCJHPGDFPFE();
				}
				CS_0024_003C_003E8__locals23.selection.LPGHBBNLIFA(CS_0024_003C_003E8__locals23.selectionData, CS_0024_003C_003E8__locals23._003C_003E4__this.EEADMCGNGEA);
				CS_0024_003C_003E8__locals23._003C_003E4__this.OLDCFFCHHMK.Add(CS_0024_003C_003E8__locals23.selection);
			});
		}
	}

	public virtual void CKFIHEGDMDL(AVG3DSelectionManager BCLHOEEIHEF, AVG3DSelectionManager.LHPPDBPLIOO LHMPEPNHLIH)
	{
		_ = 3;
	}

	private void KGMDBNNJBJO()
	{
		using List<BIGONOHMBCD>.Enumerator enumerator = OLDCFFCHHMK.GetEnumerator();
		while (enumerator.MoveNext())
		{
			LMJOAGJJBHK CS_0024_003C_003E8__locals4 = new LMJOAGJJBHK();
			CS_0024_003C_003E8__locals4.selection = enumerator.Current;
			if (CS_0024_003C_003E8__locals4.selection != null)
			{
				CS_0024_003C_003E8__locals4.selection.AACOAIMFPIK = true;
				Singleton<GIFAMAJJIJH>.Instance.EAAAMKGNDAB(3, (object o) =>
				{
					CS_0024_003C_003E8__locals4.selection.FMLOJIJGJJI();
				});
			}
		}
	}

	protected virtual void KGMHJINBNED()
	{
		foreach (BIGONOHMBCD item in OLDCFFCHHMK)
		{
			item.MHEEICBDOEE();
		}
		OLDCFFCHHMK.Clear();
		foreach (ScrollListChild talkBtn in TalkBtnList)
		{
			talkBtn.transform.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		rootTrans.gameObject.SetActive(value: false);
		BDIHCPNKFOO.SetActive(value: true);
	}

	[CompilerGenerated]
	private void LIKOEKAANJA(object BPHHALPPCME)
	{
		foreach (BIGONOHMBCD item in OLDCFFCHHMK)
		{
			item.MHEEICBDOEE();
		}
		OLDCFFCHHMK.Clear();
		foreach (ScrollListChild talkBtn in TalkBtnList)
		{
			if (talkBtn != null)
			{
				talkBtn.transform.KJKHOEOBEPE(JLDANEKNAAH: false);
			}
		}
		if (rootTrans != null)
		{
			rootTrans.gameObject.SetActive(value: false);
		}
		BDIHCPNKFOO?.SetActive(value: true);
	}

	public virtual void JFDGPGHLCKL()
	{
		foreach (BIGONOHMBCD item in OLDCFFCHHMK)
		{
			item.AACOAIMFPIK = false;
			item.AKPGFBCHOBE();
		}
	}

	public virtual void NGJKKOCHMFP(AVG3DSelectionManager BCLHOEEIHEF, AVG3DSelectionManager.LHPPDBPLIOO LHMPEPNHLIH)
	{
		if (LHMPEPNHLIH == AVG3DSelectionManager.LHPPDBPLIOO.CafeTalk)
		{
			if (CKKJLOJBDEM != null)
			{
				CKKJLOJBDEM.OFCHJEBIIKP();
				CKKJLOJBDEM = null;
			}
			rootTrans.gameObject.SetActive(value: true);
			OKPBBFCEMIP();
		}
	}

	protected virtual void EEADMCGNGEA(HNKNNPGHGEH OIAPNLFMIFI)
	{
		string text = (OIAPNLFMIFI.MDOEPDEILIN as GLFIPHIGALL).ODABMLGKIBL;
		if (JGEJNDODHIP.FNGCCMMKDEK(text))
		{
			text = OIAPNLFMIFI.MDOEPDEILIN.JEGNINLBILA.ToString();
		}
		AFCNKFAELJK.JNPKJNOJHMP.FPAAPFGMIGH(new JAGEOLPKACM.KPDKNBKNDDK(text));
		DKNAPGFFHBI.MLOGMAKDOEA(OIAPNLFMIFI.MDOEPDEILIN);
	}

	public unsafe virtual void ENGADFKMDHK()
	{
		//IL_0009: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((sbyte[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (sbyte)/*Error near IL_0003: Stack underflow*/;
		if (/*Error near IL_0005: Stack underflow*/ != /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ < /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		*(_003F*)(nint)/*Error near IL_0008: Stack underflow*/ = /*Error near IL_0008: Stack underflow*/;
		if ((int)/*Error near IL_000b: Stack underflow*/ <= (int)((short[])/*Error near IL_0009: Stack underflow*/)[/*Error near IL_0009: Stack underflow*/])
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000c: Stack underflow*/ <= /*Error near IL_000c: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 2;
		/*Error: End of method reached without returning.*/;
	}

	protected virtual void Awake()
	{
		DKNAPGFFHBI.BOOANDLFHCI.AddListener(BOOANDLFHCI);
		DKNAPGFFHBI.NGJKKOCHMFP.AddListener(NGJKKOCHMFP);
		DKNAPGFFHBI.CKFIHEGDMDL.AddListener(CKFIHEGDMDL);
		KGMHJINBNED();
	}

	public virtual void BOOANDLFHCI(AVG3DSelectionManager BCLHOEEIHEF, AVG3DSelectionManager.LHPPDBPLIOO LHMPEPNHLIH)
	{
		foreach (BIGONOHMBCD item in OLDCFFCHHMK)
		{
			item.AACOAIMFPIK = false;
			item.AKPGFBCHOBE();
		}
		if (CKKJLOJBDEM != null)
		{
			CKKJLOJBDEM.OFCHJEBIIKP();
			CKKJLOJBDEM = null;
		}
		CKKJLOJBDEM = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(JPPGPKNMLCP, (object BPHHALPPCME) =>
		{
			foreach (BIGONOHMBCD item2 in OLDCFFCHHMK)
			{
				item2.MHEEICBDOEE();
			}
			OLDCFFCHHMK.Clear();
			foreach (ScrollListChild talkBtn in TalkBtnList)
			{
				if (talkBtn != null)
				{
					talkBtn.transform.KJKHOEOBEPE(JLDANEKNAAH: false);
				}
			}
			if (rootTrans != null)
			{
				rootTrans.gameObject.SetActive(value: false);
			}
			BDIHCPNKFOO?.SetActive(value: true);
		});
	}

	public virtual void PGGIPMNNIKI()
	{
		gameObject.SetActive(value: true);
		KGMDBNNJBJO();
	}
}
