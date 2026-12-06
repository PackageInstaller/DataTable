using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

public class JAGEOLPKACM
{
	public enum LDKKHJJFLMH
	{
		Text,
		Selection
	}

	public class KPDKNBKNDDK
	{
		[CompilerGenerated]
		private bool KHJEABAEGFO__BackingField;

		[CompilerGenerated]
		private string NPDNDEODLFE__BackingField;

		[CompilerGenerated]
		private string HAAAEFHOGOD__BackingField;

		[CompilerGenerated]
		private string IOGLGOIALEN__BackingField;

		[CompilerGenerated]
		private List<string> PDHPABLGAMG__BackingField;

		[CompilerGenerated]
		private LDKKHJJFLMH PJKCBMGMODB__BackingField;

		public bool ANLEPONDEMF
		{
			[CompilerGenerated]
			get
			{
				return KHJEABAEGFO__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				KHJEABAEGFO__BackingField = value;
			}
		}

		public string INBLNGHFFMO
		{
			[CompilerGenerated]
			get
			{
				return NPDNDEODLFE__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				NPDNDEODLFE__BackingField = value;
			}
		}

		public string OINELOOAHGF
		{
			[CompilerGenerated]
			get
			{
				return HAAAEFHOGOD__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				HAAAEFHOGOD__BackingField = value;
			}
		}

		public string EMGFEMFJGCG
		{
			[CompilerGenerated]
			get
			{
				return IOGLGOIALEN__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				IOGLGOIALEN__BackingField = value;
			}
		}

		public List<string> PMODPKLLDCA
		{
			[CompilerGenerated]
			get
			{
				return PDHPABLGAMG__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				PDHPABLGAMG__BackingField = value;
			}
		}

		public LDKKHJJFLMH PLGMAJGIDGG
		{
			[CompilerGenerated]
			get
			{
				return PJKCBMGMODB__BackingField;
			}
			[CompilerGenerated]
			set
			{
				PJKCBMGMODB__BackingField = value;
			}
		}

		public KPDKNBKNDDK(EANCBNDDOBC KHANCEHNAEE)
		{
			int num = KHANCEHNAEE.ODABMLGKIBL.IndexOf("：</color>");
			if (num != -1)
			{
				OINELOOAHGF = KHANCEHNAEE.ODABMLGKIBL.Substring(num + 1);
			}
			else
			{
				OINELOOAHGF = KHANCEHNAEE.ODABMLGKIBL;
			}
			EMGFEMFJGCG = KHANCEHNAEE.EMGFEMFJGCG;
			PMODPKLLDCA = new List<string>(KHANCEHNAEE.PMODPKLLDCA);
			if (KHANCEHNAEE.FODBJDFHHJC)
			{
				INBLNGHFFMO = KHANCEHNAEE.KGFLFNHIFGJ;
			}
			else
			{
				INBLNGHFFMO = "";
			}
		}

		public KPDKNBKNDDK(string LGGPFJBKMEN = " ", bool CGHPPHEPHGK = false)
		{
			OINELOOAHGF = LGGPFJBKMEN;
			INBLNGHFFMO = "";
			EMGFEMFJGCG = "";
			PMODPKLLDCA = new List<string>();
			ANLEPONDEMF = CGHPPHEPHGK;
			PLGMAJGIDGG = LDKKHJJFLMH.Text;
		}
	}

	private List<KPDKNBKNDDK> BBDDJFOGABC = new List<KPDKNBKNDDK>();

	public bool CFIJIPDBBDK
	{
		get
		{
			if (BBDDJFOGABC.Count <= 0)
			{
				return false;
			}
			foreach (KPDKNBKNDDK item in BBDDJFOGABC)
			{
				if (item.PLGMAJGIDGG == LDKKHJJFLMH.Selection)
				{
					return true;
				}
			}
			return false;
		}
	}

	public bool ACICCCDGLIF
	{
		get
		{
			if (BBDDJFOGABC.Count <= 0)
			{
				return true;
			}
			foreach (KPDKNBKNDDK item in BBDDJFOGABC)
			{
				if (!string.IsNullOrEmpty(item.OINELOOAHGF))
				{
					return false;
				}
			}
			return true;
		}
	}

	public bool ANLEPONDEMF
	{
		get
		{
			new StringBuilder();
			foreach (KPDKNBKNDDK item in BBDDJFOGABC)
			{
				if (item.ANLEPONDEMF)
				{
					return true;
				}
			}
			return false;
		}
	}

	public string ODABMLGKIBL
	{
		get
		{
			StringBuilder stringBuilder = new StringBuilder();
			foreach (KPDKNBKNDDK item in BBDDJFOGABC)
			{
				stringBuilder.Append(item.OINELOOAHGF);
			}
			return stringBuilder.ToString().TrimEnd('\n');
		}
	}

	public string EIDKEHBHDLE
	{
		get
		{
			foreach (KPDKNBKNDDK item in BBDDJFOGABC)
			{
				if (!string.IsNullOrEmpty(item.INBLNGHFFMO))
				{
					return item.INBLNGHFFMO;
				}
			}
			return "";
		}
	}

	public string EMGFEMFJGCG
	{
		get
		{
			foreach (KPDKNBKNDDK item in BBDDJFOGABC)
			{
				if (!string.IsNullOrEmpty(item.EMGFEMFJGCG))
				{
					return item.EMGFEMFJGCG;
				}
			}
			return "";
		}
	}

	internal int INALPFALKJN
	{
		get
		{
			int num = 0;
			foreach (KPDKNBKNDDK item in BBDDJFOGABC)
			{
				if (item.PMODPKLLDCA != null && item.PMODPKLLDCA.Count > 0)
				{
					num += item.PMODPKLLDCA.Count;
				}
				else if (!string.IsNullOrEmpty(item.EMGFEMFJGCG))
				{
					num++;
				}
			}
			return num;
		}
	}

	public void AKHINCPIMIJ(KPDKNBKNDDK NACEJAFNOJL)
	{
		BBDDJFOGABC.Add(NACEJAFNOJL);
	}

	internal void AKHINCPIMIJ(EANCBNDDOBC GFNKLLBLKLK)
	{
		BBDDJFOGABC.Add(new KPDKNBKNDDK(GFNKLLBLKLK));
	}
}
