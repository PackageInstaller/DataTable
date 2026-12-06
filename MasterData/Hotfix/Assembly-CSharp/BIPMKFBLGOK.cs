using System.Runtime.CompilerServices;
using UnityEngine;

public abstract class BIPMKFBLGOK<T>
{
	[CompilerGenerated]
	private T BPHEJOFIELH__BackingField;

	[CompilerGenerated]
	private T FINLFAIIPCD__BackingField;

	[CompilerGenerated]
	private float PLMINEJACMI__BackingField;

	[CompilerGenerated]
	private float NGGKJAABIIG__BackingField;

	[CompilerGenerated]
	private DLKCFCPAFPC KIPGACHACCE__BackingField;

	[CompilerGenerated]
	private bool MPGLEMIPMDJ__BackingField;

	[CompilerGenerated]
	private AnimationCurve KNDFPOELAEM__BackingField;

	[CompilerGenerated]
	private T MIDPCEKIIDB__BackingField;

	public T FEJNILNCPEL
	{
		[CompilerGenerated]
		get
		{
			return BPHEJOFIELH__BackingField;
		}
		[CompilerGenerated]
		protected set
		{
			BPHEJOFIELH__BackingField = value;
		}
	}

	public T BHPNAHLMIHE
	{
		[CompilerGenerated]
		get
		{
			return FINLFAIIPCD__BackingField;
		}
		[CompilerGenerated]
		protected set
		{
			FINLFAIIPCD__BackingField = value;
		}
	}

	public float MKLGCENPBKL
	{
		[CompilerGenerated]
		get
		{
			return PLMINEJACMI__BackingField;
		}
		[CompilerGenerated]
		protected set
		{
			PLMINEJACMI__BackingField = value;
		}
	}

	public float GFALIFMFPKC
	{
		[CompilerGenerated]
		get
		{
			return NGGKJAABIIG__BackingField;
		}
		[CompilerGenerated]
		protected set
		{
			NGGKJAABIIG__BackingField = value;
		}
	}

	public DLKCFCPAFPC HNPGOLMJMEE
	{
		[CompilerGenerated]
		get
		{
			return KIPGACHACCE__BackingField;
		}
		[CompilerGenerated]
		protected set
		{
			KIPGACHACCE__BackingField = value;
		}
	}

	public bool OGLKPEKPCIA
	{
		[CompilerGenerated]
		get
		{
			return MPGLEMIPMDJ__BackingField;
		}
		[CompilerGenerated]
		protected set
		{
			MPGLEMIPMDJ__BackingField = value;
		}
	}

	public AnimationCurve LEBBKKLKPMK
	{
		[CompilerGenerated]
		get
		{
			return KNDFPOELAEM__BackingField;
		}
		[CompilerGenerated]
		protected set
		{
			KNDFPOELAEM__BackingField = value;
		}
	}

	public T IMBDBDFDNLH
	{
		[CompilerGenerated]
		get
		{
			return MIDPCEKIIDB__BackingField;
		}
		[CompilerGenerated]
		protected set
		{
			MIDPCEKIIDB__BackingField = value;
		}
	}

	private void HLFCDMIJIEO(T FEJNILNCPEL, T BHPNAHLMIHE, float MKLGCENPBKL)
	{
		this.FEJNILNCPEL = FEJNILNCPEL;
		this.BHPNAHLMIHE = BHPNAHLMIHE;
		this.MKLGCENPBKL = MKLGCENPBKL;
		GFALIFMFPKC = 0f;
		OGLKPEKPCIA = MKLGCENPBKL <= 0f || GMBOJHFPILC(FEJNILNCPEL, BHPNAHLMIHE);
		if (OGLKPEKPCIA)
		{
			IMBDBDFDNLH = AFNKAFAGNIB(FEJNILNCPEL, BHPNAHLMIHE, 1f);
		}
		else
		{
			IMBDBDFDNLH = FEJNILNCPEL;
		}
	}

	protected abstract T AFNKAFAGNIB(T FEJNILNCPEL, T BHPNAHLMIHE, float NLEPJEHDPIN);

	public BIPMKFBLGOK(T FEJNILNCPEL, T BHPNAHLMIHE, float MKLGCENPBKL, AnimationCurve LEBBKKLKPMK)
	{
		HBGHGKJEBNF(FEJNILNCPEL, BHPNAHLMIHE, MKLGCENPBKL, LEBBKKLKPMK);
	}

	protected virtual bool GMBOJHFPILC(T ACCGGGPIHAM, T FMDHHEJLPML)
	{
		//IL_0010: Invalid comparison between Unknown and F8
		if (/*Error near IL_0005: Stack underflow*/ >= /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ < /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((double)/*Error near IL_0011: Stack underflow*/ > 5.6066978603248546E+88)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0013: Stack underflow*/ < /*Error near IL_0013: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0013: Read out of bounds.*/;
	}

	public void Update(float PBJNMIALFIJ)
	{
		if (!OGLKPEKPCIA)
		{
			GFALIFMFPKC += PBJNMIALFIJ;
			float num = Mathf.Clamp01(GFALIFMFPKC / MKLGCENPBKL);
			if (HNPGOLMJMEE == DLKCFCPAFPC.custom && LEBBKKLKPMK != null)
			{
				IMBDBDFDNLH = AFNKAFAGNIB(FEJNILNCPEL, BHPNAHLMIHE, LEBBKKLKPMK.Evaluate(num));
			}
			else
			{
				IMBDBDFDNLH = AFNKAFAGNIB(FEJNILNCPEL, BHPNAHLMIHE, NMOGGJMEPDP.MDPAEEALCPA(HNPGOLMJMEE, num));
			}
			OGLKPEKPCIA = GFALIFMFPKC >= MKLGCENPBKL;
		}
	}

	public void HBGHGKJEBNF(T FEJNILNCPEL, T BHPNAHLMIHE, float MKLGCENPBKL, AnimationCurve LEBBKKLKPMK)
	{
		this.LEBBKKLKPMK = LEBBKKLKPMK;
		HNPGOLMJMEE = DLKCFCPAFPC.custom;
		HLFCDMIJIEO(FEJNILNCPEL, BHPNAHLMIHE, MKLGCENPBKL);
	}

	public void HBGHGKJEBNF(T FEJNILNCPEL, T BHPNAHLMIHE, float MKLGCENPBKL, DLKCFCPAFPC PAPJDGEPNMB = DLKCFCPAFPC.linear)
	{
		HNPGOLMJMEE = PAPJDGEPNMB;
		LEBBKKLKPMK = null;
		HLFCDMIJIEO(FEJNILNCPEL, BHPNAHLMIHE, MKLGCENPBKL);
	}

	public void OFCHJEBIIKP()
	{
		OGLKPEKPCIA = true;
	}

	protected BIPMKFBLGOK(T FEJNILNCPEL, T BHPNAHLMIHE, float MKLGCENPBKL, DLKCFCPAFPC PAPJDGEPNMB = DLKCFCPAFPC.linear)
	{
		HBGHGKJEBNF(FEJNILNCPEL, BHPNAHLMIHE, MKLGCENPBKL, PAPJDGEPNMB);
	}
}
