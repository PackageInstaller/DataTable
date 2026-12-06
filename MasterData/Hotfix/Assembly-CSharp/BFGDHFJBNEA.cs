using System.Collections.Generic;

public class BFGDHFJBNEA
{
	private object DFGGJBHICMK;

	public int LOPBNPGHNOJ()
	{
		return LOPBNPGHNOJ(0);
	}

	public BFGDHFJBNEA GMBACJEEACH(string JJHIEGJDPCP)
	{
		if (DFGGJBHICMK is Dictionary<string, BFGDHFJBNEA> && ((Dictionary<string, BFGDHFJBNEA>)DFGGJBHICMK).ContainsKey(JJHIEGJDPCP))
		{
			return ((Dictionary<string, BFGDHFJBNEA>)DFGGJBHICMK).get_Item(JJHIEGJDPCP);
		}
		return null;
	}

	public float PEJFEFKAJNC(float ILCDJPJKMIA)
	{
		if (!(DFGGJBHICMK is double))
		{
			return ILCDJPJKMIA;
		}
		return (float)(double)DFGGJBHICMK;
	}

	public List<string> DMCGJPNFABL()
	{
		if (!(DFGGJBHICMK is Dictionary<string, BFGDHFJBNEA>))
		{
			return null;
		}
		return new List<string>(((Dictionary<string, BFGDHFJBNEA>)DFGGJBHICMK).Keys);
	}

	public double DENOFDGHJFD()
	{
		return DENOFDGHJFD(0.0);
	}

	public bool IEEGMAAPCMC()
	{
		return DFGGJBHICMK is List<BFGDHFJBNEA>;
	}

	public BFGDHFJBNEA GMBACJEEACH(int JFDBEBMJNEE)
	{
		if (!(DFGGJBHICMK is List<BFGDHFJBNEA>))
		{
			return null;
		}
		return ((List<BFGDHFJBNEA>)DFGGJBHICMK).get_Item(JFDBEBMJNEE);
	}

	public Dictionary<string, BFGDHFJBNEA> CJEMIGBHJPO()
	{
		if (!(DFGGJBHICMK is Dictionary<string, BFGDHFJBNEA>))
		{
			return null;
		}
		return (Dictionary<string, BFGDHFJBNEA>)DFGGJBHICMK;
	}

	public bool MCJOAOKLFGA()
	{
		return DFGGJBHICMK is Dictionary<string, BFGDHFJBNEA>;
	}

	public int LOPBNPGHNOJ(int ILCDJPJKMIA)
	{
		if (!(DFGGJBHICMK is double))
		{
			return ILCDJPJKMIA;
		}
		return (int)(double)DFGGJBHICMK;
	}

	public Dictionary<string, BFGDHFJBNEA> HEKPCLACADD(Dictionary<string, BFGDHFJBNEA> CKOJFPOGDJG)
	{
		if (!(DFGGJBHICMK is Dictionary<string, BFGDHFJBNEA>))
		{
			return CKOJFPOGDJG;
		}
		return (Dictionary<string, BFGDHFJBNEA>)DFGGJBHICMK;
	}

	public bool FBPABFPKHPA()
	{
		return DFGGJBHICMK is string;
	}

	public List<BFGDHFJBNEA> OEDODBGHECJ(List<BFGDHFJBNEA> CKOJFPOGDJG)
	{
		if (!(DFGGJBHICMK is List<BFGDHFJBNEA>))
		{
			return CKOJFPOGDJG;
		}
		return (List<BFGDHFJBNEA>)DFGGJBHICMK;
	}

	public double DENOFDGHJFD(double ILCDJPJKMIA)
	{
		if (!(DFGGJBHICMK is double))
		{
			return ILCDJPJKMIA;
		}
		return (double)DFGGJBHICMK;
	}

	public bool CKHIOBBFPFB()
	{
		return DFGGJBHICMK is bool;
	}

	public bool HBFIOEDMGFI()
	{
		return DFGGJBHICMK is double;
	}

	public BFGDHFJBNEA(object BPNAMLNEDMJ)
	{
		DFGGJBHICMK = BPNAMLNEDMJ;
	}

	public bool MAINAAMANEM()
	{
		return DFGGJBHICMK == null;
	}

	public string BAMKDPCGDHE()
	{
		return BAMKDPCGDHE("");
	}

	public float PEJFEFKAJNC()
	{
		return PEJFEFKAJNC(0f);
	}

	public string BAMKDPCGDHE(string EMFNIKDGKHG)
	{
		if (DFGGJBHICMK is string)
		{
			return (string)DFGGJBHICMK;
		}
		if (DFGGJBHICMK is List<BFGDHFJBNEA>)
		{
			string text = EMFNIKDGKHG + "[\n";
			foreach (BFGDHFJBNEA item in (List<BFGDHFJBNEA>)DFGGJBHICMK)
			{
				text = text + EMFNIKDGKHG + "    " + item.BAMKDPCGDHE(EMFNIKDGKHG + "    ") + "\n";
			}
			return text + EMFNIKDGKHG + "]\n";
		}
		if (DFGGJBHICMK is Dictionary<string, BFGDHFJBNEA>)
		{
			string text2 = EMFNIKDGKHG + "{\n";
			foreach (KeyValuePair<string, BFGDHFJBNEA> item2 in (Dictionary<string, BFGDHFJBNEA>)DFGGJBHICMK)
			{
				BFGDHFJBNEA value = item2.Value;
				text2 = text2 + EMFNIKDGKHG + "    " + item2.Key + " : " + value.BAMKDPCGDHE(EMFNIKDGKHG + "    ") + "\n";
			}
			return text2 + EMFNIKDGKHG + "}\n";
		}
		return string.Concat(DFGGJBHICMK);
	}
}
