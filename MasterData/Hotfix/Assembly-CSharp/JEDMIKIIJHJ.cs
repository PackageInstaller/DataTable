using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

internal abstract class JEDMIKIIJHJ
{
	public const string GMIBPFILJAC = "code-load";

	private readonly Dictionary<string, string> FEKIBIFCADP = new Dictionary<string, string>(1000);

	public abstract AHLDGDCHIPA.NMEBCHNIBHO GAJCAICABIB<T>(string LJOKKHADJFE, Action<string, UnityEngine.Object, object> JJKNCOLEFOO, object LCHDHKPOFMB, string BLGBDLJPMIG = "code-load") where T : UnityEngine.Object;

	public virtual void MLLBGACNEFM(string LJOKKHADJFE)
	{
	}

	public abstract void Update();

	public abstract void CGIHIPMLBFG();

	internal abstract AHLDGDCHIPA.JJNCFDMAGDE AJPPHAJLNOA(string AIAFJJENNMK);

	public abstract void CEFACMAMGJM(string LJOKKHADJFE);

	public abstract void BEOAPPDEEOK();

	public abstract IEnumerator ANFBOMEDNPK();

	protected string GCCGMFIFPAB(string LJOKKHADJFE)
	{
		if (!FEKIBIFCADP.ContainsKey(LJOKKHADJFE))
		{
			FEKIBIFCADP.Add(LJOKKHADJFE, LJOKKHADJFE.ToLower());
		}
		return FEKIBIFCADP.get_Item(LJOKKHADJFE);
	}

	public abstract void DEAGFOOGAHP(string AIAFJJENNMK, Type PAPJDGEPNMB, string KAGLNKBCLFA = "code-load");

	public virtual Dictionary<string, List<string>> DPKEHBDKJCC()
	{
		/*Error: Read out of bounds.*/;
	}

	internal abstract AHLDGDCHIPA.JJNCFDMAGDE IIPKJCDBLJD(string IEIFLFMLMGD);

	public abstract void IGPEACJJBBH(string LJOKKHADJFE, LoadSceneMode AFEGDGALILF, object LCHDHKPOFMB, Action<float> HCOOIDAADAF, Action<object> MPKADOCJKHE);

	public virtual void PEACBBMMGAL(string LJOKKHADJFE)
	{
	}

	public abstract bool GOLMNENDKEE(string LJOKKHADJFE);

	public abstract T EOOJPPCBNLE<T>(string LJOKKHADJFE, string BLGBDLJPMIG = "code-load") where T : UnityEngine.Object;

	public abstract void GGMBBFPLMHH();

	public virtual int MAMEKDOENNE()
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	public virtual int EKMKPPIDLOB()
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	public abstract void EMINPLGLKOL(ref Dictionary<string, Dictionary<string, int>> PLDNADKNAIA);
}
