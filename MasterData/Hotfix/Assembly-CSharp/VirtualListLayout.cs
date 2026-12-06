using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class VirtualListLayout : UIBehaviour, GPMMKEIEHNJ, BDKIMGAMFOB
{
	private NADIHEJGMBF BGPPGOBCEHC;

	public ScrollRect scrollRect;

	private RectTransform CCLGGJGMFPJ;

	[CompilerGenerated]
	private readonly Vector2 IIPAGPBEHGN__BackingField;

	[CompilerGenerated]
	private readonly Vector2 KLEKLODLHNI__BackingField;

	[CompilerGenerated]
	private readonly RectOffset EILEEFJLCGA__BackingField;

	[CompilerGenerated]
	private readonly bool EPGNILIMHDA__BackingField;

	[CompilerGenerated]
	private readonly bool LBJEMBMMGPD__BackingField;

	[CompilerGenerated]
	private AHDMOIJOMLJ CAEFEOKAEDP__BackingField;

	[CompilerGenerated]
	private NMIPLHPADGB ICEFJFCEGJG__BackingField;

	[SerializeField]
	protected float m_PaddingWidth;

	[SerializeField]
	protected float m_PaddingHeight;

	[CompilerGenerated]
	private readonly bool BKHMFKNMEHF__BackingField;

	public bool JMPMDLNJKKJ
	{
		get
		{
			//IL_0003: Invalid comparison between Unknown and F8
			//IL_0008: Invalid comparison between Unknown and I4
			if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((double)/*Error near IL_0005: Stack underflow*/ <= ((double[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/])
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ < /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_000a: Stack underflow*/ < (int)/*Error near IL_0008: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_000b: Stack underflow*/ < /*Error near IL_000b: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = 6;
			/*Error: End of method reached without returning.*/;
		}
	}

	public RectTransform FCMKJABEDAA
	{
		get
		{
			if (CCLGGJGMFPJ == null)
			{
				CCLGGJGMFPJ = GetComponent<RectTransform>();
			}
			return CCLGGJGMFPJ;
		}
	}

	public RectTransform KFDHPCJLIPL => scrollRect.viewport;

	public Vector2 GNPBLFGJKDM
	{
		[CompilerGenerated]
		get
		{
			return IIPAGPBEHGN__BackingField;
		}
	}

	public Vector2 BIOCKGJNEOP
	{
		[CompilerGenerated]
		get
		{
			return KLEKLODLHNI__BackingField;
		}
	}

	public RectOffset LIAJHOKAFPH
	{
		[CompilerGenerated]
		get
		{
			return EILEEFJLCGA__BackingField;
		}
	}

	public bool EBIJOMFBNKF
	{
		[CompilerGenerated]
		get
		{
			return EPGNILIMHDA__BackingField;
		}
	}

	public bool LOAIICGOGCJ
	{
		[CompilerGenerated]
		get
		{
			return LBJEMBMMGPD__BackingField;
		}
	}

	public AHDMOIJOMLJ PLPAJEHLGFB
	{
		[CompilerGenerated]
		get
		{
			return CAEFEOKAEDP__BackingField;
		}
		[CompilerGenerated]
		set
		{
			CAEFEOKAEDP__BackingField = value;
		}
	}

	public NMIPLHPADGB ABEOKLHACPO
	{
		[CompilerGenerated]
		get
		{
			return ICEFJFCEGJG__BackingField;
		}
		[CompilerGenerated]
		set
		{
			ICEFJFCEGJG__BackingField = value;
		}
	}

	public float CBHFAMFACPF
	{
		get
		{
			return m_PaddingWidth;
		}
		set
		{
			if (value != m_PaddingWidth)
			{
				m_PaddingWidth = value;
				BGPPGOBCEHC.EOGOLICEBPL();
			}
		}
	}

	public float EGAIIGKDDDK
	{
		get
		{
			return m_PaddingHeight;
		}
		set
		{
			if (value != m_PaddingHeight)
			{
				m_PaddingHeight = value;
				BGPPGOBCEHC.EOGOLICEBPL();
			}
		}
	}

	public int NDHGHLJMJKB
	{
		get
		{
			return BGPPGOBCEHC.NDHGHLJMJKB;
		}
		set
		{
			BGPPGOBCEHC.NDHGHLJMJKB = value;
		}
	}

	public bool FGFMFMBIPKO
	{
		[CompilerGenerated]
		get
		{
			return BKHMFKNMEHF__BackingField;
		}
	}

	public int PLOJGEPEHHL
	{
		get
		{
			/*Error: Stack underflow*/;
			_ = 8;
			/*Error: End of method reached without returning.*/;
		}
	}

	public event Action<bool> FECMGNGFLIP;

	public event Action BKCPODLAPDI;

	public event Action MJBAMECAPLM;

	public event Action<GameObject[]> PJLNOJGLAJF;

	public event Action<GameObject, int> DADDPJKJCBI;

	public void CHMBEHKCGJE(int JFDBEBMJNEE, bool IBNEEGGFFAD = false, Action ECEEOMFCHKE = null, KKGKDMCGNMO LCBOIIFIONF = KKGKDMCGNMO.Start)
	{
		if (/*Error near IL_0005: Stack underflow*/ > /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ <= /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public void OOBMAFNFHCM()
	{
		BGPPGOBCEHC.OOBMAFNFHCM();
		BKCPODLAPDI?.Invoke();
	}

	public void GKHIABNLNHG(int JFDBEBMJNEE)
	{
		BGPPGOBCEHC.GKHIABNLNHG(JFDBEBMJNEE);
	}

	public bool EAKLJEEKHFE()
	{
		return PJLNOJGLAJF != null;
	}

	public void JCEBBJPEHAI()
	{
		BKCPODLAPDI?.Invoke();
	}

	public void NMAMFNCMCIL(GameObject[] FJCKKPPFOEF)
	{
		PJLNOJGLAJF?.Invoke(FJCKKPPFOEF);
	}

	public void FAIHKKEGFJB(bool IGPEHFOJPBB)
	{
		FECMGNGFLIP?.Invoke(IGPEHFOJPBB);
	}

	public void MCGPKGOGJGJ()
	{
		MJBAMECAPLM?.Invoke();
	}

	public GameObject NBLENEFDOAL(int JFDBEBMJNEE)
	{
		if (/*Error near IL_0005: Stack underflow*/ > /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ <= /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	private void BDKNOKGCHKB(Vector2 LNMBPJHDCHD)
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xBD*/;
	}

	public void EOGOLICEBPL()
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xBD*/;
	}

	protected void LateUpdate()
	{
		BGPPGOBCEHC.KBIEPEIGKDF();
	}

	public void OBMNFHECBON(GameObject BPNAMLNEDMJ, int JFDBEBMJNEE)
	{
		DADDPJKJCBI?.Invoke(BPNAMLNEDMJ, JFDBEBMJNEE);
	}

	public void EIIEDBELKHI(IList<uint> IMMMFJKCAHE)
	{
		if (/*Error near IL_0005: Stack underflow*/ > /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ <= /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public VirtualListLayout()
	{
		BGPPGOBCEHC = new NADIHEJGMBF(this);
	}

	public bool NFPCBJLKFBL(int JFDBEBMJNEE)
	{
		if (/*Error near IL_0005: Stack underflow*/ > /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ <= /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	protected override void Awake()
	{
		scrollRect.onValueChanged.AddListener(BDKNOKGCHKB);
	}

	public int FOFDJMEODGG(uint KOKKEMABOMA)
	{
		if (/*Error near IL_0005: Stack underflow*/ > /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ <= /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public void CHMBEHKCGJE(GameObject PJIBLJBPEAO, bool IBNEEGGFFAD = false, Action ECEEOMFCHKE = null, KKGKDMCGNMO LCBOIIFIONF = KKGKDMCGNMO.Start)
	{
		int jFDBEBMJNEE = -1;
		RectTransform component = PJIBLJBPEAO.GetComponent<RectTransform>();
		for (int i = 0; i < BGPPGOBCEHC.OLDCFFCHHMK.Count; i++)
		{
			if (BGPPGOBCEHC.OLDCFFCHHMK.get_Item(i).AJCPPGBMDJO == component)
			{
				jFDBEBMJNEE = i;
			}
		}
		CHMBEHKCGJE(jFDBEBMJNEE, IBNEEGGFFAD, ECEEOMFCHKE, LCBOIIFIONF);
	}
}
