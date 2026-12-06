using System.Runtime.CompilerServices;
using UnityEngine;

public class FOBLDKDDFDH
{
	[CompilerGenerated]
	private uint KLGABDGINCO__BackingField;

	[CompilerGenerated]
	private uint HIEJENOPKBE__BackingField;

	[CompilerGenerated]
	private int FBDPCJAGNAH__BackingField;

	[CompilerGenerated]
	private int AIPAEKIIMJD__BackingField;

	[CompilerGenerated]
	private ulong DMNPEIBJLKB__BackingField;

	[CompilerGenerated]
	private uint NHGHHOGJFDC__BackingField;

	[CompilerGenerated]
	private PACDLCIAFCK FDLJBPPNFGK__BackingField;

	[CompilerGenerated]
	private bool FHKECHLKFNI__BackingField;

	private uint DHOHMBAGFIH;

	public uint DOIGOCDGIPI
	{
		[CompilerGenerated]
		get
		{
			return KLGABDGINCO__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			KLGABDGINCO__BackingField = value;
		}
	}

	public uint INBEPFFJIJG
	{
		[CompilerGenerated]
		get
		{
			return HIEJENOPKBE__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			HIEJENOPKBE__BackingField = value;
		}
	}

	public int CDIPFANGEPI
	{
		[CompilerGenerated]
		get
		{
			return FBDPCJAGNAH__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			FBDPCJAGNAH__BackingField = value;
		}
	}

	public int NLICIHAFMDA
	{
		[CompilerGenerated]
		get
		{
			return AIPAEKIIMJD__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			AIPAEKIIMJD__BackingField = value;
		}
	}

	public ulong NJPMDAPHGNJ
	{
		[CompilerGenerated]
		get
		{
			return DMNPEIBJLKB__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			DMNPEIBJLKB__BackingField = value;
		}
	}

	public bool AJDEIELLOLG => NJPMDAPHGNJ != 0;

	public uint IDNDECCMBDA
	{
		[CompilerGenerated]
		get
		{
			return NHGHHOGJFDC__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			NHGHHOGJFDC__BackingField = value;
		}
	}

	public PACDLCIAFCK DONPEJMPFFA
	{
		[CompilerGenerated]
		get
		{
			return FDLJBPPNFGK__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			FDLJBPPNFGK__BackingField = value;
		}
	}

	public bool OPFOHFOCANE
	{
		[CompilerGenerated]
		get
		{
			return FHKECHLKFNI__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			FHKECHLKFNI__BackingField = value;
		}
	}

	public uint MEGFLJPPJMC
	{
		get
		{
			if (!OPFOHFOCANE)
			{
				return 0u;
			}
			return INBEPFFJIJG;
		}
	}

	public void CBHNBBGNINH(uint IMBDBDFDNLH)
	{
		NLICIHAFMDA = (int)(IMBDBDFDNLH - INBEPFFJIJG);
		INBEPFFJIJG = IMBDBDFDNLH;
	}

	public FOBLDKDDFDH(uint IHCHOJFOAAJ, uint INBEPFFJIJG)
	{
		DOIGOCDGIPI = IHCHOJFOAAJ;
		this.INBEPFFJIJG = INBEPFFJIJG;
		NJPMDAPHGNJ = 0uL;
		NLICIHAFMDA = 0;
		OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(DOIGOCDGIPI);
		CDIPFANGEPI = dataById.PAPJDGEPNMB;
		IDNDECCMBDA = LAEHANKJHCB(dataById);
		if (IDNDECCMBDA == 0)
		{
			Debug.LogError($"计算出id:{DOIGOCDGIPI}的道具堆叠数量为0，请检查配置!!!");
		}
		if (DEGBPPOGGFE.IJGAOEKLJHK())
		{
			NIBDDEKOMCL dataById2 = LKPKEOCIFAI.IJPCIMBHPLN.GetDataById(DOIGOCDGIPI, ignoreEmpty: true);
			OPFOHFOCANE = dataById2 != null;
			DHOHMBAGFIH = dataById2?.PJCHDPNHGFL ?? 0;
		}
		else
		{
			OPFOHFOCANE = false;
		}
	}

	public FOBLDKDDFDH(KJJMGKGAOAK KHGDDAEAMJJ)
	{
		DOIGOCDGIPI = KHGDDAEAMJJ.MCGAGLHLLPG;
		INBEPFFJIJG = 1u;
		NJPMDAPHGNJ = KHGDDAEAMJJ.BJHIGAPDGBP;
		NLICIHAFMDA = 0;
		OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(DOIGOCDGIPI);
		CDIPFANGEPI = dataById.PAPJDGEPNMB;
		IDNDECCMBDA = LAEHANKJHCB(dataById);
		if (IDNDECCMBDA == 0)
		{
			Debug.LogError($"计算出id:{DOIGOCDGIPI}的道具堆叠数量为0，请检查配置!!!");
		}
		if (DEGBPPOGGFE.IJGAOEKLJHK())
		{
			NIBDDEKOMCL dataById2 = LKPKEOCIFAI.IJPCIMBHPLN.GetDataById(DOIGOCDGIPI, ignoreEmpty: true);
			OPFOHFOCANE = dataById2 != null;
		}
		else
		{
			OPFOHFOCANE = false;
		}
		DONPEJMPFFA = new PACDLCIAFCK(KHGDDAEAMJJ);
	}

	public uint FKJADLLFECC()
	{
		if (OPFOHFOCANE)
		{
			return DHOHMBAGFIH * INBEPFFJIJG;
		}
		return 0u;
	}

	public int MLHNGINNNPC()
	{
		return CDIPFANGEPI;
	}

	public uint COBPIJPHPMC()
	{
		if (DEGBPPOGGFE.IJGAOEKLJHK() && !OPFOHFOCANE)
		{
			return 0u;
		}
		if (LBEALJMLKEJ(CDIPFANGEPI))
		{
			return (uint)Mathf.CeilToInt((float)INBEPFFJIJG / (float)IDNDECCMBDA);
		}
		return 0u;
	}

	public bool GCHPOGABPMD()
	{
		return INBEPFFJIJG < IDNDECCMBDA * COBPIJPHPMC();
	}

	public static uint LAEHANKJHCB(uint KOKKEMABOMA)
	{
		return LAEHANKJHCB(HOMJKCMHFCE.OMFPOKKFHHO(KOKKEMABOMA));
	}

	public static uint LAEHANKJHCB(OIJFLKHENML OEDJAIAEONJ)
	{
		GPJHOIEDJGH dataById = LKPKEOCIFAI.KLPCFEOOLAF.GetDataById(OEDJAIAEONJ.PAPJDGEPNMB);
		if (dataById.HIOLAOAHEHF == 0)
		{
			return 1u;
		}
		DDEFKNEELJK dataById2 = LKPKEOCIFAI.LBNNIDEPGFK.GetDataById(OEDJAIAEONJ.IHCHOJFOAAJ, ignoreEmpty: true);
		if (dataById2 != null && dataById2.GPOMDCDLLJJ != 0)
		{
			return dataById2.GPOMDCDLLJJ;
		}
		if (dataById.GPOMDCDLLJJ == 0)
		{
			ICGIBJMKKJL.HCACLDKOOCC("id:{0}的道具堆叠上限配置有问题，请检查配置!!!", OEDJAIAEONJ.IHCHOJFOAAJ);
			return 1u;
		}
		return dataById.GPOMDCDLLJJ;
	}

	public static bool LBEALJMLKEJ(int CDIPFANGEPI)
	{
		return LKPKEOCIFAI.KLPCFEOOLAF.GetDataById(CDIPFANGEPI).POKPCLFGBKM;
	}
}
