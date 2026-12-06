using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using LogEngine;

public class EMBCLCCNIJC : ANMBJPNCFOB
{
	[CompilerGenerated]
	private List<OKEHCODINGJ> KDJLCHAHFLM__BackingField;

	private Dictionary<uint, List<string>> CGPJAODPAND = new Dictionary<uint, List<string>>();

	public List<OKEHCODINGJ> BHNMCKJEKOB
	{
		[CompilerGenerated]
		get
		{
			return KDJLCHAHFLM__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			KDJLCHAHFLM__BackingField = value;
		}
	}

	public List<string> BDIIJLNKHFH()
	{
		List<string> list = new List<string>();
		foreach (OKEHCODINGJ item in BHNMCKJEKOB)
		{
			List<string> list2 = new List<string>();
			if (!string.IsNullOrEmpty(item.OFEDDAGDKCK))
			{
				List<string> list3 = HJKEJOAHJMN.FAKPCBHHFKF(item.OFEDDAGDKCK);
				if (list3 != null)
				{
					foreach (string item2 in list3)
					{
						string[] array = item2.Split(';');
						if (array.Length >= 2 && IKAMEDEKLPP(array[0]))
						{
							list.Add(array[0]);
							list2.Add(array[0]);
						}
					}
				}
			}
			if (!string.IsNullOrEmpty(item.DOBALGKGNCM))
			{
				List<string> list4 = HJKEJOAHJMN.FAKPCBHHFKF(item.DOBALGKGNCM);
				if (list4 != null)
				{
					foreach (string item3 in list4)
					{
						string[] array2 = item3.Split(';');
						if (IKAMEDEKLPP(array2[0]))
						{
							list.Add(array2[0]);
							list2.Add(array2[0]);
						}
					}
				}
			}
			CGPJAODPAND.Add(item.IHCHOJFOAAJ, list2);
		}
		foreach (string item4 in list)
		{
			LoggerHelper.Info("StoryChapter ready DownloadFile : " + item4);
		}
		return list;
	}

	private bool IKAMEDEKLPP(string OICLNGFHCKK)
	{
		if (!OICLNGFHCKK.EndsWith(".gf"))
		{
			return false;
		}
		List<string> list = ResUtils.LPCHPJABBJC();
		bool flag = false;
		foreach (string item in list)
		{
			if (OICLNGFHCKK.StartsWith(item))
			{
				flag = true;
				break;
			}
		}
		if (flag)
		{
			return false;
		}
		return true;
	}

	public void LPGHBBNLIFA(List<OKEHCODINGJ> GLPNPEAIEKB)
	{
		GLPNPEAIEKB.Sort((OKEHCODINGJ a, OKEHCODINGJ b) =>
		{
			if (/*Error near IL_0005: Stack underflow*/ == /*Error near IL_0005: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_000a: Stack underflow*/ == 0)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_000c: Stack underflow*/ > /*Error near IL_000c: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0010: Stack underflow*/ < /*Error near IL_000c: ldarg 55 (out-of-bounds)*/)
			{
				if ((int)/*Error near IL_0015: Stack underflow*/ != 0)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_001a: Stack underflow*/ <= /*Error near IL_001a: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_001a: Invalid branch target*/;
			}
			/*Error near IL_0023: Not a type handle*/;
		});
		BHNMCKJEKOB = GLPNPEAIEKB;
		DPCMKELPGFE = DIIJJEMBOJK.DownloadStoryChapter;
		OLEKLGOMEEK.Enqueue(new GGDLPHDOJLF(this));
		OLEKLGOMEEK.Enqueue(new LHBLEHIJOPA(this));
		OLEKLGOMEEK.Enqueue(new DLEPOEDNCIM(this));
		OLEKLGOMEEK.Enqueue(new JEIFEEOBOCC(this));
		OLEKLGOMEEK.Enqueue(new JJCEBKDNIKF(this));
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		EJIBIPPKAAB();
	}

	public override void EBKCLCBFKAL()
	{
		base.EBKCLCBFKAL();
		Singleton<GLPNLDJOLPF>.Instance.ICBAFEPAPAP(BHNMCKJEKOB, null, HOCFLLMOHIJ: false);
	}

	private void EJIBIPPKAAB()
	{
		if (DEBFIBMKAGC == null || DEBFIBMKAGC.Count == 0)
		{
			return;
		}
		foreach (OKEHCODINGJ item in BHNMCKJEKOB)
		{
			if (!CGPJAODPAND.TryGetValue(item.IHCHOJFOAAJ, out var value))
			{
				continue;
			}
			bool flag = true;
			foreach (string item2 in value)
			{
				bool flag2 = false;
				foreach (OBOJLHAINBO item3 in KMHMLNKJACO)
				{
					if (item3.BPOBEPCMNIC.Contains(item2))
					{
						flag2 = true;
						break;
					}
				}
				if (!flag2)
				{
					continue;
				}
				bool flag3 = false;
				foreach (OBOJLHAINBO item4 in DEBFIBMKAGC)
				{
					if (item4.BPOBEPCMNIC.Contains(item2))
					{
						flag3 = true;
					}
				}
				if (!flag3)
				{
					flag = false;
				}
			}
			if (flag)
			{
				ResUtils.CKECBFIMIAE(item, ResUtils.HALJBLCHNNH.None);
			}
		}
	}

	protected override void GMCLLBHDDGA()
	{
		foreach (OKEHCODINGJ item in BHNMCKJEKOB)
		{
			ResUtils.CKECBFIMIAE(item, ResUtils.HALJBLCHNNH.None);
		}
		base.GMCLLBHDDGA();
	}
}
